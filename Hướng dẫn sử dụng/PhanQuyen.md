# Hướng Dẫn Cơ Chế Phân Quyền (PBAC - Permission-Based Access Control)

Tài liệu này giải thích chi tiết cách hệ thống phân quyền của BookStore hoạt động, từ cấu trúc cơ sở dữ liệu cho đến logic xử lý trên mã nguồn (code). 

Hệ thống của chúng ta sử dụng mô hình **PBAC (Permission-Based Access Control)** - tức là Phân quyền dựa trên Từng hành động cụ thể (Quyền hạn), linh hoạt và an toàn hơn so với RBAC (Chỉ dựa trên Vai trò).

---

## 1. Sơ Đồ Cấu Trúc Cơ Sở Dữ Liệu

Mô hình phân quyền được xây dựng dựa trên 5 thực thể chính, được liên kết chặt chẽ với nhau thông qua quan hệ Nhiều-Nhiều (Many-to-Many).

```mermaid
erDiagram
    USER ||--o{ USER_ROLE : "has"
    ROLE ||--o{ USER_ROLE : "assigned to"
    ROLE ||--o{ ROLE_PERMISSION : "contains"
    PERMISSION ||--o{ ROLE_PERMISSION : "granted to"

    USER {
        string Id PK
        string Username
        string Email
    }

    ROLE {
        string Id PK
        string Name
        string DisplayName
    }

    USER_ROLE {
        string UserId FK
        string RoleId FK
    }

    PERMISSION {
        string Id PK
        string Name "e.g., Book.Read"
        string Module "e.g., Sách"
    }

    ROLE_PERMISSION {
        string RoleId FK
        string PermissionId FK
    }
```

### Chi tiết các thực thể:
1. **User (Người dùng)**: Khách hàng hoặc Quản trị viên sử dụng hệ thống.
2. **Role (Vai trò)**: Nhóm chức danh (Ví dụ: `Admin`, `Quản lý`, `Nhân viên chốt đơn`).
3. **Permission (Quyền hạn thao tác)**: Là đơn vị nhỏ nhất để kiểm soát. Ví dụ: `Book.Create` (Thêm sách mới), `Order.Read` (Xem đơn hàng).
4. **UserRole**: Bảng trung gian, 1 User có thể có nhiều Role.
5. **RolePermission**: Bảng trung gian, 1 Role có thể chứa rất nhiều Permission khác nhau.

---

## 2. Cơ Chế Hoạt Động (Flow)

Hệ thống quản lý quyền theo luồng (flow) đi từ lúc Đăng nhập cho đến lúc người dùng click vào một đường link hoặc gọi một API.

### Bước 1: Khi đăng nhập thành công (Sinh JWT Token)
- File xử lý: `TokenService.cs`
- Khi người dùng đăng nhập thành công, hệ thống không chỉ lưu thông tin cá nhân cơ bản mà còn truy vấn DB lấy ra **Tất cả các Permissions** mà người dùng đó đang sở hữu (Thông qua `User -> UserRole -> Role -> RolePermission -> Permission`).
- Tập hợp danh sách các `Permission.Name` (Ví dụ: `Book.Read`, `System.Manage`) sẽ được "nhồi" (embed) vào JWT Token dưới dạng **Claim**.
- *Lợi ích:* Token lưu sẵn quyền giúp hệ thống không phải chọc vào Database liên tục mỗi khi kiểm tra quyền.

### Bước 2: Bảo vệ Controller & Action (Check quyền)
- File xử lý: `HasPermissionAttribute.cs` và `PermissionHandler.cs`.
- Để bảo vệ một hàm (API hoặc View), lập trình viên gắn thẻ (Attribute) lên đầu hàm đó. Ví dụ:
  ```csharp
  [HasPermission("System.Manage")]
  public IActionResult AdminDashboard() { ... }
  ```
- Khi user gọi hàm này, hệ thống bảo mật của ASP.NET (Authorization Filter) sẽ kích hoạt `PermissionHandler`. 
- Handler sẽ mở JWT Token của người dùng ra, lướt qua mảng Claims xem có claim nào mang giá trị `System.Manage` hay không. 
  - Nếu **CÓ**: Cho phép chạy hàm tiếp tục (Truy cập thành công).
  - Nếu **KHÔNG**: Trả về lỗi `403 Forbidden` hoặc điều hướng sang trang `AccessDenied.cshtml`.

---

## 3. Giao Diện Quản Lý Thực Tế (Dành cho Admin)

Trên giao diện Quản trị viên (Admin Dashboard), luồng PBAC được thể hiện qua 2 màn hình quản lý:

### A. Màn hình Quản lý Vai trò (Role Management)
- Hiển thị danh sách các Vai trò. 
- Tại form **Thêm/Sửa Vai trò**, hệ thống sẽ lấy ra toàn bộ các Quyền (`Permission`) có trong DB, nhóm lại theo các `Module` (Ví dụ: Module "Đơn hàng" có 4 quyền Xem, Sửa, Xóa, Tạo). 
- Admin thao tác bằng cách **tích chọn (checkbox)** vào các quyền muốn gán cho Vai trò đó. Khi lưu, các bản ghi sẽ được insert vào bảng `RolePermission`.

### B. Màn hình Quản lý Người dùng (User Management)
- Admin chọn 1 người dùng cụ thể và gán cho họ 1 hoặc nhiều Vai trò (Role) khác nhau thông qua bảng `UserRole`.
- Ví dụ: Gán Vai trò "Nhân viên chốt đơn" cho bạn nhân viên A. Lúc này bạn A tự động sở hữu tất cả các `Permission` nằm trong Vai trò "Nhân viên chốt đơn".

---

## 4. Cách Thêm Quyền Mới Cho Lập Trình Viên

Khi code tính năng mới, nếu muốn thêm một quyền mới:
1. Mở file `DataSeeder.cs` (Hoặc file cấu hình Khởi tạo DB).
2. Viết code Insert cứng một quyền mới vào bảng `Permission`. Ví dụ: `Id = NewGuid, Name = "Voucher.Create", Module = "Mã Giảm Giá"`.
3. Chạy Server để dữ liệu Seed vào trong DB.
4. Gắn thẻ `[HasPermission("Voucher.Create")]` lên trên đỉnh Action tạo mã giảm giá.
5. Cuối cùng, vào giao diện Web Admin, mở màn hình Quản lý Vai trò và tích chọn cấp quyền `Voucher.Create` cho tài khoản của bạn để có thể sử dụng.

> **💡 Lưu ý quan trọng:** Bất kỳ thay đổi nào về Quyền (Xóa quyền, Thêm quyền) của 1 User đang online sẽ **chỉ có tác dụng khi User đó đăng xuất và đăng nhập lại**, do quyền cũ vẫn đang nằm bên trong JWT Token của họ (cho đến khi Token hết hạn).
