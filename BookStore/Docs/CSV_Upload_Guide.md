# Hướng dẫn chi tiết: Thêm sách hàng loạt bằng file CSV

Chức năng **Upload CSV** giúp quản trị viên thêm hàng chục, thậm chí hàng trăm quyển sách vào hệ thống chỉ trong vài giây. Để hệ thống có thể đọc hiểu dữ liệu của bạn, file CSV cần tuân thủ một số quy tắc quan trọng dưới đây.

---

## 1. Cấu trúc bắt buộc của file CSV

- **Định dạng file:** Phải là đuôi `.csv`. Không hỗ trợ `.xls` hay `.xlsx`.
- **Bảng mã (Encoding):** Bắt buộc phải là `UTF-8` để đọc được tiếng Việt có dấu.
- **Dòng tiêu đề (Header):** Dòng đầu tiên của file **bắt buộc** phải chứa tên của các cột dữ liệu, viết chính xác bằng tiếng Anh như bảng dưới đây.

### Danh sách các cột (Header)

| Tên cột (Header) | Mô tả | Bắt buộc có dữ liệu? | Kiểu dữ liệu |
| :--- | :--- | :---: | :--- |
| **Title** | Tên của cuốn sách. | Có | Chữ (Text) |
| **Description** | Mô tả nội dung sách. | Không | Chữ (Text) |
| **OldPrice** | Giá niêm yết ban đầu (Giá cũ). | Có | Số nguyên (Ví dụ: 150000) |
| **NewPrice** | Giá bán thực tế (Giá mới). | Có | Số nguyên (Ví dụ: 120000) |
| **Trending** | Đánh dấu sách có đang hot không. | Có | `true` hoặc `false` |

*(Lưu ý: Không cần cột Danh mục hay Ảnh bìa. Bạn sẽ cập nhật 2 trường này sau khi upload xong).*

---

## 2. Cách tạo file CSV chuẩn bằng Excel

Nếu bạn dùng Excel để nhập liệu, hãy làm theo các bước sau để xuất ra file CSV chuẩn nhất:

1. **Nhập dữ liệu:** Dòng 1 (A1 tới E1) điền đúng các chữ: `Title`, `Description`, `OldPrice`, `NewPrice`, `Trending`. Từ dòng số 2 trở đi là dữ liệu sách của bạn.
2. **Lưu file:** Chọn `File` -> `Save As`.
3. **Chọn định dạng:** Ở ô **Save as type**, chọn **CSV UTF-8 (Comma delimited) (*.csv)**.
4. Bấm **Save**.

---

## 3. Các lỗi thường gặp & Cách khắc phục

Hệ thống đã được thiết kế bộ lọc an toàn để từ chối các file lỗi. Dưới đây là ý nghĩa các lỗi bạn có thể gặp:

- ❌ **Lỗi: "Missing field..." hoặc "Header with name ... was not found"**
  - *Nguyên nhân:* Tên cột ở dòng đầu tiên bị sai chính tả (ví dụ: viết `title` thay vì `Title`, hoặc viết nhầm thành tiếng Việt `Tên sách`).
  - *Khắc phục:* Mở file lên và sửa lại dòng tiêu đề cho đúng bảng ở Mục 1.

- ❌ **Lỗi: "Định dạng file CSV không hợp lệ..." do kiểu dữ liệu sai**
  - *Nguyên nhân:* Bạn nhập chữ vào cột `OldPrice` hoặc `NewPrice`. Hoặc nhập chữ khác ngoài `true/false` vào cột `Trending`.
  - *Khắc phục:* Sửa lại cột giá tiền thành số (không ghi chữ "VND" hay ký tự lạ).

---

## 4. Dữ liệu mẫu (Sample Data)

Dưới đây là hình dung về nội dung thực tế bên trong file CSV của bạn khi mở bằng phần mềm Notepad:

```csv
Title,Description,OldPrice,NewPrice,Trending
Đắc Nhân Tâm,Sách kỹ năng sống bán chạy nhất mọi thời đại,150000,110000,true
Tôi Thấy Hoa Vàng Trên Cỏ Xanh,"Truyện dài của Nguyễn Nhật Ánh, có nhiều hình minh họa",120000,95000,false
Nhà Giả Kim,,80000,75000,true
```

*(Lưu ý dòng số 2: Nếu trong mô tả của bạn có chứa dấu phẩy như chữ "Ánh, có", phần mềm Excel sẽ tự động đặt ngoặc kép `"..."` bao quanh đoạn đó. Hệ thống của chúng tôi hoàn toàn có thể hiểu được định dạng này).*
