$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Net.Http

$repositoryRoot = Split-Path -Parent $PSScriptRoot
$apiDll = Join-Path $repositoryRoot 'Bai7.Api\bin\Debug\net10.0\Bai7.Api.dll'
if (-not (Test-Path -LiteralPath $apiDll)) {
	throw "API build not found: $apiDll. Build the solution before running this test script."
}

$baseUrl = 'https://localhost:7137'
$testId = [Guid]::NewGuid().ToString('N')
$testDirectory = Join-Path $env:TEMP "Bai7ApiTest-$testId"
$dbPath = Join-Path $testDirectory 'test.db'
$stdoutPath = Join-Path $testDirectory 'server.stdout.log'
$stderrPath = Join-Path $testDirectory 'server.stderr.log'
New-Item -ItemType Directory -Path $testDirectory | Out-Null

$oldEnvironment = @{
	ASPNETCORE_ENVIRONMENT = $env:ASPNETCORE_ENVIRONMENT
	ConnectionStrings__DefaultConnection = $env:ConnectionStrings__DefaultConnection
	Jwt__SigningKey = $env:Jwt__SigningKey
}
$serverProcess = $null
$httpClient = [System.Net.Http.HttpClient]::new()
$httpClient.Timeout = [TimeSpan]::FromSeconds(10)

function Start-TestServer {
	$serverProcess = Start-Process -FilePath 'dotnet.exe' `
		-ArgumentList "`"$apiDll`" --urls $baseUrl" `
		-WorkingDirectory $repositoryRoot `
		-RedirectStandardOutput $stdoutPath `
		-RedirectStandardError $stderrPath `
		-PassThru

	for ($attempt = 0; $attempt -lt 30; $attempt++) {
		if ($serverProcess.HasExited) {
			$logs = @()
			if (Test-Path -LiteralPath $stdoutPath) { $logs += Get-Content -LiteralPath $stdoutPath }
			if (Test-Path -LiteralPath $stderrPath) { $logs += Get-Content -LiteralPath $stderrPath }
			throw "API process exited during startup.`n$($logs -join [Environment]::NewLine)"
		}

		try {
			$health = Invoke-RestMethod -Uri "$baseUrl/health" -TimeoutSec 2
			if ($health.status -eq 'healthy') {
				Write-Host 'PASS: health endpoint and SQLite connection'
				return $serverProcess
			}
		}
		catch {
			Start-Sleep -Seconds 1
		}
	}

	throw "API did not become healthy. Logs: $stdoutPath ; $stderrPath"
}

function Stop-TestServer($process) {
	if ($null -ne $process -and -not $process.HasExited) {
		Stop-Process -Id $process.Id
		$process.WaitForExit(10000) | Out-Null
	}
}

function Send-ApiRequest {
	param(
		[Parameter(Mandatory = $true)][string]$Method,
		[Parameter(Mandatory = $true)][string]$Path,
		[AllowNull()]$Body = $null,
		[string]$Token = '',
		[switch]$Multipart
	)

	$request = [System.Net.Http.HttpRequestMessage]::new(
		[System.Net.Http.HttpMethod]::new($Method),
		"$baseUrl$Path")
	if (-not [string]::IsNullOrWhiteSpace($Token)) {
		$request.Headers.Authorization = [System.Net.Http.Headers.AuthenticationHeaderValue]::new('Bearer', $Token)
	}

	if ($Multipart) {
		$form = [System.Net.Http.MultipartFormDataContent]::new()
		foreach ($field in $Body.GetEnumerator()) {
			$form.Add([System.Net.Http.StringContent]::new([string]$field.Value), [string]$field.Key)
		}
		$request.Content = $form
	}
	elseif ($null -ne $Body) {
		$json = ConvertTo-Json -InputObject $Body -Compress
		$request.Content = [System.Net.Http.StringContent]::new(
			$json,
			[System.Text.Encoding]::UTF8,
			'application/json')
	}

	try {
		$response = $httpClient.SendAsync($request).GetAwaiter().GetResult()
		try {
			$content = $response.Content.ReadAsStringAsync().GetAwaiter().GetResult()
			$jsonBody = $null
			if (-not [string]::IsNullOrWhiteSpace($content)) {
				$jsonBody = ConvertFrom-Json -InputObject $content
			}

			return [pscustomobject]@{
				StatusCode = [int]$response.StatusCode
				Text = $content
				Json = $jsonBody
			}
		}
		finally {
			$response.Dispose()
		}
	}
	finally {
		$request.Dispose()
	}
}

function Assert-Status($response, [int]$expected, [string]$testName) {
	if ($response.StatusCode -ne $expected) {
		throw "$testName expected HTTP $expected, got HTTP $($response.StatusCode): $($response.Text)"
	}
}

function Assert-True([bool]$condition, [string]$message) {
	if (-not $condition) { throw $message }
}

try {
	$env:ASPNETCORE_ENVIRONMENT = 'Development'
	$env:ConnectionStrings__DefaultConnection = "Data Source=$dbPath"
	Remove-Item Env:\Jwt__SigningKey -ErrorAction SilentlyContinue

	$serverProcess = Start-TestServer
	$openApi = Send-ApiRequest -Method GET -Path '/swagger/v1/swagger.json'
	Assert-Status $openApi 200 'Swagger OpenAPI document'
	Assert-True ($openApi.Text.Contains('/auth/token') -and $openApi.Text.Contains('/api/v1/foods')) 'Generated OpenAPI document is missing implemented endpoints.'
	Write-Host 'PASS: generated Swagger/OpenAPI document'

	$userA = "a_$testId"
	$userB = "b_$testId"
	$passwordA = "PassA-$testId"
	$passwordB = "PassB-$testId"
	$registerA = @{
		username = $userA
		password = $passwordA
		fullName = 'Test User A'
		email = "a_$testId@example.test"
	}
	$registerB = @{
		username = $userB
		password = $passwordB
		fullName = 'Test User B'
		email = "b_$testId@example.test"
	}

	$createdA = Send-ApiRequest -Method POST -Path '/auth/register' -Body $registerA
	Assert-Status $createdA 201 'register account A'
	Assert-True ($null -eq $createdA.Json.passwordHash) 'Registration response exposed password data.'
	$createdB = Send-ApiRequest -Method POST -Path '/auth/register' -Body $registerB
	Assert-Status $createdB 201 'register account B'
	Write-Host 'PASS: registration for two distinct accounts and no password hash in response'

	$duplicateA = $registerA.Clone()
	$duplicateA.username = $userA.ToUpperInvariant()
	$duplicate = Send-ApiRequest -Method POST -Path '/auth/register' -Body $duplicateA
	Assert-Status $duplicate 409 'case-insensitive duplicate username'
	Write-Host 'PASS: username uniqueness (case-insensitive)'

	$unauthorized = Send-ApiRequest -Method GET -Path '/api/v1/foods'
	Assert-Status $unauthorized 401 'unauthenticated food request'
	$loginA = Send-ApiRequest -Method POST -Path '/auth/token' -Multipart -Body @{ username = $userA; password = $passwordA }
	$loginB = Send-ApiRequest -Method POST -Path '/auth/token' -Multipart -Body @{ username = $userB; password = $passwordB }
	Assert-Status $loginA 200 'login account A'
	Assert-Status $loginB 200 'login account B'
	Assert-True ($loginA.Json.token_type -eq 'Bearer' -and -not [string]::IsNullOrWhiteSpace($loginA.Json.access_token)) 'Login response did not contain a Bearer access token.'
	$tokenA = $loginA.Json.access_token
	$tokenB = $loginB.Json.access_token

	$meA = Send-ApiRequest -Method GET -Path '/api/v1/user/me' -Token $tokenA
	Assert-Status $meA 200 'get current user'
	Assert-True ($meA.Json.username -eq $userA -and $null -eq $meA.Json.passwordHash) 'Current user response is incorrect or contains password data.'
	$invalidLogin = Send-ApiRequest -Method POST -Path '/auth/token' -Multipart -Body @{ username = $userA; password = 'wrong-password' }
	Assert-Status $invalidLogin 401 'reject incorrect password'
	Write-Host 'PASS: multipart login, JWT validation, current-user endpoint, and incorrect-password rejection'

	$noFoodToken = Send-ApiRequest -Method GET -Path '/api/v1/foods/me' -Token $tokenB
	Assert-Status $noFoodToken 200 'empty personal list'
	Assert-True ($noFoodToken.Json.totalCount -eq 0 -and $noFoodToken.Json.items.Count -eq 0 -and $noFoodToken.Json.totalPages -eq 1) 'Empty personal page did not return the expected page shape.'
	$emptyCommunity = Send-ApiRequest -Method GET -Path '/api/v1/foods' -Token $tokenB
	Assert-True ($emptyCommunity.Json.totalCount -eq 0 -and $emptyCommunity.Json.items.Count -eq 0) 'Empty community list did not return an empty page.'
	$emptyCommunityRandom = Send-ApiRequest -Method GET -Path '/api/v1/foods/random' -Token $tokenB
	Assert-Status $emptyCommunityRandom 404 'random item from empty community list'
	$emptyRandom = Send-ApiRequest -Method GET -Path '/api/v1/foods/me/random' -Token $tokenB
	Assert-Status $emptyRandom 404 'random item from empty personal list'
	Write-Host 'PASS: empty personal list and empty random selection'

	$invalidFood = Send-ApiRequest -Method POST -Path '/api/v1/foods' -Body @{
		name = ''
		description = ''
		price = -1
		address = ''
		imageUrl = ''
	} -Token $tokenA
	Assert-Status $invalidFood 400 'invalid food data'
	$invalidImage = Send-ApiRequest -Method POST -Path '/api/v1/foods' -Body @{
		name = 'Invalid image URL test'
		price = 100
		imageUrl = 'file:///local-image.png'
	} -Token $tokenA
	Assert-Status $invalidImage 400 'non-HTTP image URL'
	Write-Host 'PASS: invalid food input is rejected'

	$foodA1 = @{
		name = "Food A1 $testId"
		userId = $createdB.Json.id
		description = 'Created by account A'
		price = 25000
		address = 'Test address'
		imageUrl = ''
	}
	$foodA2 = @{
		name = "Food A2 $testId"
		description = 'Second item for pagination and restart checks'
		price = 30000
		address = 'Test address'
		imageUrl = ''
	}
	$addedA1 = Send-ApiRequest -Method POST -Path '/api/v1/foods' -Body $foodA1 -Token $tokenA
	$addedA2 = Send-ApiRequest -Method POST -Path '/api/v1/foods' -Body $foodA2 -Token $tokenA
	Assert-Status $addedA1 201 'A adds first food'
	Assert-Status $addedA2 201 'A adds second food'
	Assert-True ($addedA1.Json.userId -eq $createdA.Json.id) 'The API trusted a client-supplied UserId instead of the authenticated account.'

	$communityForB = Send-ApiRequest -Method GET -Path '/api/v1/foods?page=1&pageSize=10' -Token $tokenB
	Assert-True ($communityForB.Json.totalCount -eq 2 -and @($communityForB.Json.items | Where-Object { $_.id -eq $addedA1.Json.id }).Count -eq 1) 'Account B cannot see A food in the community list.'
	$pageOne = Send-ApiRequest -Method GET -Path '/api/v1/foods/me?page=1&pageSize=1' -Token $tokenA
	$pageTwo = Send-ApiRequest -Method GET -Path '/api/v1/foods/me?page=2&pageSize=1' -Token $tokenA
	Assert-True ($pageOne.Json.totalCount -eq 2 -and $pageOne.Json.totalPages -eq 2 -and $pageOne.Json.items.Count -eq 1) 'First page metadata is incorrect.'
	Assert-True ($pageTwo.Json.page -eq 2 -and $pageTwo.Json.items.Count -eq 1 -and $pageOne.Json.items[0].id -ne $pageTwo.Json.items[0].id) 'Second page is not stable or distinct.'
	$bPersonal = Send-ApiRequest -Method GET -Path '/api/v1/foods/me' -Token $tokenB
	Assert-True ($bPersonal.Json.totalCount -eq 0) 'Account B personal list included another account food.'
	Write-Host 'PASS: community visibility, owner-filtered list, and server pagination'

	$bDeleteA = Send-ApiRequest -Method DELETE -Path "/api/v1/foods/$($addedA1.Json.id)" -Token $tokenB
	Assert-Status $bDeleteA 403 'B cannot delete A food'
	$randomCommunity = Send-ApiRequest -Method GET -Path '/api/v1/foods/random' -Token $tokenB
	$randomPersonal = Send-ApiRequest -Method GET -Path '/api/v1/foods/me/random' -Token $tokenA
	Assert-True (@($addedA1.Json.id, $addedA2.Json.id) -contains $randomCommunity.Json.id) 'Community random selection returned an item outside the community set.'
	Assert-True (@($addedA1.Json.id, $addedA2.Json.id) -contains $randomPersonal.Json.id) 'Personal random selection returned an item outside the user set.'
	$deletedA1 = Send-ApiRequest -Method DELETE -Path "/api/v1/foods/$($addedA1.Json.id)" -Token $tokenA
	Assert-Status $deletedA1 204 'A deletes own food'
	$notFound = Send-ApiRequest -Method DELETE -Path "/api/v1/foods/$($addedA1.Json.id)" -Token $tokenA
	Assert-Status $notFound 404 'deleted food no longer exists'
	Write-Host 'PASS: random selection, owner-only deletion, and not-found handling'

	Stop-TestServer $serverProcess
	$serverProcess = Start-TestServer
	$oldTokenAfterRestart = Send-ApiRequest -Method GET -Path '/api/v1/foods/me' -Token $tokenA
	Assert-Status $oldTokenAfterRestart 401 'old development token is invalid after restart'
	$loginAfterRestart = Send-ApiRequest -Method POST -Path '/auth/token' -Multipart -Body @{ username = $userA; password = $passwordA }
	Assert-Status $loginAfterRestart 200 'login after API restart'
	$persistedFoods = Send-ApiRequest -Method GET -Path '/api/v1/foods/me' -Token $loginAfterRestart.Json.access_token
	Assert-True ($persistedFoods.Json.totalCount -eq 1 -and $persistedFoods.Json.items[0].id -eq $addedA2.Json.id) 'SQLite data did not persist correctly after restart.'
	Write-Host 'PASS: account and remaining food persist after API restart'

	$invalidPage = Send-ApiRequest -Method GET -Path '/api/v1/foods?page=0' -Token $loginAfterRestart.Json.access_token
	Assert-Status $invalidPage 400 'invalid pagination input'
	Write-Host 'PASS: invalid pagination is rejected'
	Write-Host 'All Bai7.Api integration checks passed.'
}
finally {
	Stop-TestServer $serverProcess
	$httpClient.Dispose()

	foreach ($name in $oldEnvironment.Keys) {
		if ($null -eq $oldEnvironment[$name]) {
			Remove-Item "Env:\$name" -ErrorAction SilentlyContinue
		}
		else {
			Set-Item "Env:\$name" $oldEnvironment[$name]
		}
	}

	$testFiles = @($dbPath, "$dbPath-shm", "$dbPath-wal", $stdoutPath, $stderrPath)
	foreach ($testFile in $testFiles) {
		if (Test-Path -LiteralPath $testFile) {
			Remove-Item -LiteralPath $testFile -Force -ErrorAction SilentlyContinue
		}
	}
	if (Test-Path -LiteralPath $testDirectory) {
		Get-ChildItem -LiteralPath $testDirectory -File | Remove-Item -Force -ErrorAction SilentlyContinue
		Remove-Item -LiteralPath $testDirectory -Force -ErrorAction SilentlyContinue
	}
}
