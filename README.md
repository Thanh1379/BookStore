# 📚 BookStore - Nền Tảng Thương Mại Điện Tử Bán Sách

Chào mừng bạn đến với dự án **BookStore**! Đây là một hệ thống Website thương mại điện tử chuyên cung cấp và quản lý sách trực tuyến. Dự án được phát triển bằng công nghệ **.NET 8 MVC** kết hợp với kiến trúc hiện đại, hỗ trợ nhiều tính năng nâng cao như tìm kiếm toàn văn, phân quyền động và quản lý giỏ hàng linh hoạt.

---

## 🌟 Các Tính Năng Nổi Bật

### 🛒 Dành cho Khách Hàng (Customer)
- **Duyệt và Tìm kiếm sách:** Tích hợp **Elasticsearch** giúp tìm kiếm sách siêu tốc theo tên, tác giả, danh mục.
- **Giỏ hàng thông minh:** Khách vãng lai (Guest) có thể thêm sách vào giỏ hàng (lưu qua Cookie). Khi đăng nhập, giỏ hàng tự động đồng bộ vào Cơ sở dữ liệu.
- **Thanh toán & Theo dõi đơn hàng:** Luồng Checkout mượt mà, theo dõi trạng thái đơn hàng qua timeline trực quan. Hỗ trợ khách hàng tự hủy đơn khi đơn đang ở trạng thái *Chờ xử lý*.
- **Tài khoản & Bảo mật:** Đăng ký, đăng nhập, Quên mật khẩu qua mã OTP gửi tới Email.

### 🛡️ Dành cho Quản Trị Viên (Admin)
- **Hệ thống Phân Quyền Nâng Cao (PBAC):** Phân quyền dựa trên từng chức năng nhỏ gọn (Permission-Based Access Control) thay vì Role tĩnh. Token sử dụng JWT bảo mật cao.
- **Quản lý Sản phẩm (Books & Categories):** Thêm/Sửa/Xóa sách. Hỗ trợ **Import hàng loạt sách qua file CSV**.
- **Quản lý Đơn hàng (Orders):** Xem danh sách đơn hàng, thay đổi trạng thái giao hàng (Chờ xử lý ➜ Đang chuẩn bị ➜ Đang giao ➜ Đã giao).
- **Quản lý Người dùng & Vai trò:** Quản trị viên cấp cao có thể thêm nhân viên mới, tạo vai trò mới và gán các nhóm quyền cụ thể.

---

## 🛠️ Công Nghệ Sử Dụng (Tech Stack)

### Backend
- **Framework:** ASP.NET Core 8 MVC
- **ORM:** Entity Framework Core
- **Bảo mật:** JWT (JSON Web Token), Cookie Authentication, BCrypt.
- **Gửi Email:** MailKit & MimeKit (Gửi OTP, Thông báo mật khẩu).

### Database & Caching & Search
- **Cơ sở dữ liệu chính:** Microsoft SQL Server 2022
- **Caching:** Redis (Lưu trữ Session, Cache truy vấn).
- **Tìm kiếm nâng cao:** Elasticsearch 8.17

### Frontend
- **Giao diện (UI):** Razor Views kết hợp với **Tailwind CSS**.
- **Tính năng:** Responsive Design, thiết kế hiện đại, micro-animations.

---

## 🚀 Hướng Dẫn Cài Đặt & Chạy Dự Án

Dự án được đóng gói hoàn toàn bằng **Docker**, giúp bạn khởi chạy tất cả các dịch vụ (Database, Cache, Search Engine, Web API, Image Store) chỉ với 1 câu lệnh duy nhất mà không cần cài đặt rườm rà.

### Yêu cầu hệ thống
- Máy tính đã cài đặt **Docker Desktop** (Đảm bảo đang ở chế độ *Linux Containers*).

### Các bước khởi chạy

**Bước 1:** Clone hoặc tải dự án về máy.

**Bước 2:** Mở Terminal (PowerShell/CMD) tại thư mục gốc của dự án (thư mục chứa file `docker-compose.yml`).

**Bước 3:** Khởi chạy toàn bộ hệ thống bằng lệnh:
```bash
docker-compose up -d --build
```

**Bước 4:** Chờ khoảng 15-30 giây để các container (SQL Server, Redis, Elasticsearch...) khởi động và thiết lập dữ liệu ban đầu.

**Bước 5:** Truy cập trang web tại trình duyệt:
- **Trang chủ:** [http://localhost:5000](http://localhost:5000)

---

## ⚙️ Cấu Hình Biến Môi Trường (Environment Variables)

Hệ thống lưu trữ các cấu hình nhạy cảm (Chuỗi kết nối DB, Cấu hình Gửi Mail, Key JWT...) bên trong file `appsettings.Local.json` nằm tại thư mục `BookStore/appsettings.Local.json`. Bạn cần kiểm tra và chỉnh sửa file này trước khi chạy nếu cấu hình máy bạn có sự thay đổi.

**1. Cấu hình Database (SQL Server)**
Mặc định hệ thống kết nối với SQL Server bên trong Docker thông qua host `sqlserver`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=sqlserver;Initial Catalog=BookStore;User ID=sa;Password=TanKiet@3110;Encrypt=False;TrustServerCertificate=True"
}
```
*(Nếu bạn muốn chạy SQL Server ở máy local thay vì Docker, hãy đổi `Data Source=sqlserver` thành `Data Source=host.docker.internal`).*

**2. Cấu hình Gửi Email (SMTP)**
Hệ thống cần tài khoản Gmail (có mật khẩu ứng dụng - App Password) để gửi mã OTP:
```json
"EmailSettings:Mail": "email_cua_ban@gmail.com",
"EmailSettings:Password": "mat_khau_ung_dung_cua_ban",
"EmailSettings:Host": "smtp.gmail.com"
```

**3. Cấu hình JWT, Redis và Elasticsearch**
- **JWT Key:** Bạn nên đổi chuỗi ngẫu nhiên dài hơn 32 ký tự để tăng cường bảo mật.
- **Redis:** Mặc định chạy ở cổng 6379, host `redis`.
- **Elasticsearch:** Mặc định chạy ở cổng 9200, host `elasticsearch`.

---

## 🔑 Thông Tin Đăng Nhập Quản Trị (Admin Default)

Trong lần chạy đầu tiên, hệ thống sẽ tự động khởi tạo (Seed) một tài khoản Admin cao nhất để bạn quản lý.
- **Email:** `tankiet3110@gmail.com`
- **Mật khẩu:** `tankiet3110`

> *Lưu ý: Bạn có thể thay đổi thông tin tài khoản mặc định này trong file `appsettings.Local.json`.*

---

## 📂 Cấu Trúc Thư Mục Chính

- `/BookStore`: Mã nguồn chính của ứng dụng ASP.NET Core MVC.
- `/imageStore`: Microservice nhỏ hỗ trợ việc lưu trữ và phân phối file hình ảnh độc lập.
- `/Hướng dẫn sử dụng`: Các file tài liệu chi tiết (Ví dụ: `PhanQuyen.md`, `CSV_Upload_Guide.md`).
- `docker-compose.yml`: File cấu hình Orchestration để chạy toàn bộ hệ thống.

---
*Cảm ơn bạn đã quan tâm đến dự án BookStore! Chúc bạn có trải nghiệm tuyệt vời khi sử dụng và phát triển.*
