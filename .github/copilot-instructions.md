# Project Context

- Môn học: NT106 – Lập trình mạng căn bản, UIT.
- Bài thực hành: Lab 4 – Bài 7 – Hôm nay ăn gì? (phiên bản 4).
- Solution: Lab04.
- Project: Bai07.
- Dự án được xây dựng từ đầu, không có source code kế thừa từ Lab 2 hoặc Lab 3.
- Mục tiêu: hoàn thành bài thực hành đúng yêu cầu, đồng thời giúp sinh viên hiểu kiến thức lập trình mạng.

# Functional Requirements

1. Đăng ký tài khoản.
2. Đăng nhập tài khoản.
3. Thêm món ăn mới.
4. Xóa món ăn.
5. Hiển thị tất cả món ăn cộng đồng có phân trang.
6. Hiển thị món ăn do bản thân tạo có phân trang.
7. Chọn ngẫu nhiên một món ăn từ cộng đồng.
8. Chọn ngẫu nhiên một món ăn do bản thân đóng góp.
9. Có form điều hướng để mở các form liên quan.

# Technical Requirements

- Sử dụng C# Windows Forms.
- Giữ nguyên phiên bản .NET hiện tại của project.
- Sử dụng Web API được cung cấp tại https://nt106.uitiot.vn/docs.
- Sử dụng HttpClient để giao tiếp HTTP/HTTPS.
- Sử dụng System.Text.Json để xử lý JSON.
- Sử dụng async/await cho các thao tác gọi mạng.
- Sử dụng access token và Authorization Header theo tài liệu API.
- Không xây dựng TCP Server, Web Server hoặc database riêng.
- Không thực hiện các bài 1–6 của Lab 4.
- Không giả định endpoint, request body, response schema hoặc HTTP method khi chưa xác minh tài liệu API.

# Coding Conventions

- Ưu tiên code đơn giản, dễ hiểu, phù hợp với sinh viên mới học lập trình mạng.
- Đặt tên class, method và property theo PascalCase.
- Đặt tên biến cục bộ và tham số theo camelCase.
- Tách Models, Services và Forms khi phù hợp.
- Tách logic gọi API khỏi logic giao diện.
- Không sử dụng kiến trúc phức tạp khi không cần thiết.
- Không thêm thư viện ngoài nếu chưa giải thích lý do.
- Đảm bảo tương thích WinForms Designer.
- Hỗ trợ tiếng Việt có dấu.
- Xử lý lỗi mạng, lỗi xác thực và dữ liệu đầu vào không hợp lệ.
- Không hardcode mật khẩu, access token hoặc thông tin tài khoản.
- Không ghi thông tin xác thực nhạy cảm vào log hoặc Git.

# Workflow

- Đọc mã nguồn hiện tại trước khi chỉnh sửa.
- Chỉ thực hiện nhiệm vụ được giao.
- Không tự ý mở rộng phạm vi.
- Không xóa hoặc sửa chức năng đang hoạt động nếu không cần thiết.
- Không tự động commit hoặc push Git.
- Không bỏ qua lỗi để báo cáo hoàn thành.
- Build project sau mỗi thay đổi mã nguồn.
- Phân biệt rõ build thành công và kiểm thử chức năng thành công.
- Khi hoàn thành nhiệm vụ, dừng lại và chờ sinh viên xác nhận.

# Learning Requirements

Sinh viên đang học lập trình mạng từ mức cơ bản và sử dụng Vibe Coding để hoàn thành bài thực hành trước deadline.

Sau mỗi nhiệm vụ, hãy báo cáo bằng tiếng Việt:

1. Đã thực hiện công việc gì?
2. Những file nào đã được tạo hoặc chỉnh sửa?
3. Kiến thức lập trình mới nào đã được sử dụng?
4. Giải thích bản chất của đoạn code quan trọng.
5. Dữ liệu di chuyển qua chương trình như thế nào?
6. Hướng dẫn kiểm thử thủ công.
7. Kết quả build và những vấn đề chưa giải quyết.

Giải thích ngắn gọn, trực quan, tránh thuật ngữ phức tạp không cần thiết.
