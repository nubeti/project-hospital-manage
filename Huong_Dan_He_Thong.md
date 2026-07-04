# Giải Thích Dễ Hiểu Về Hệ Thống Đặt Lịch Khám Bệnh (MedCare)

Chào bạn, nếu bạn chưa từng viết code bao giờ thì đừng lo! Chúng ta sẽ tưởng tượng toàn bộ hệ thống web này giống như một **Nhà hàng phục vụ món ăn**. 

Hệ thống của bạn đang được chia làm 2 phần chính: **Front-end** (Phía khách hàng) và **Backend** (Phía nhà bếp).

---

## 1. Front-end (Khách Hàng và Giao Diện)

Trong mã nguồn, đây là thư mục `front-end` chứa các file HTML.

- **Nhiệm vụ:** Đây chính là **Cuốn Menu** và **Bàn ăn** của khách. Khách hàng (người bệnh, bác sĩ, admin) chỉ nhìn thấy phần này. Họ có thể đọc thông tin, điền vào các "form" (giống như ghi phiếu gọi món) và bấm nút.
- **Ví dụ:** Khi bạn vào trang `login.html`, bạn thấy ô nhập Tài khoản và Mật khẩu. Bạn điền xong và bấm "Đăng nhập" — thao tác này giống như việc bạn gọi người phục vụ tới và đưa phiếu gọi món cho họ.

---

## 2. Backend (Nhà Bếp và Hệ Thống Xử Lý)

Trong mã nguồn, đây là thư mục `backend`. Khách hàng không bao giờ được nhìn thấy phần này.

- **Nhiệm vụ:** Đây là **Khu vực Nhà Bếp**. Nó nhận "Phiếu gọi món" từ Front-end, phân tích xem khách muốn gì, nấu món ăn (xử lý logic), và đưa món ăn đã hoàn thiện (dữ liệu trả về) ra lại cho khách.

Đặc biệt, Nhà bếp của bạn được tổ chức cực kỳ chuyên nghiệp theo chuẩn **Mô Hình 3 Tầng (3-Tier Architecture)**. Hãy xem từng vị trí trong bếp làm gì nhé:

### Tầng 1: Controller (Tổ Trưởng Phục Vụ / Tiếp Tân)
*(Nằm trong thư mục `backend/Controllers`)*
- **Nhiệm vụ:** Người này đứng ở cửa sổ nhà bếp để nhận "Phiếu gọi món" (Request) từ Front-end gửi tới. 
- **Cách hoạt động:** Khi người dùng bấm "Đăng nhập", `AuthController` sẽ chạy ra nhận yêu cầu. Nó xem xét phiếu này ghi cái gì (Tài khoản là gì? Mật khẩu là gì?), sau đó nó cầm thông tin này chuyển vào bên trong cho các đầu bếp.

### Tầng 2: Service (Bếp Trưởng / Logic Nghiệp Vụ)
*(Nằm trong thư mục `backend/Services`)*
- **Nhiệm vụ:** Đây là người trực tiếp suy nghĩ và nấu ăn. Họ biết **công thức** và **quy tắc** của nhà hàng.
- **Cách hoạt động:** Nhận được Tài khoản và Mật khẩu từ Tiếp tân (`Controller`), `AuthService` sẽ thực hiện quy tắc: *"Phải kiểm tra xem người này có phải là khách VIP không, mật khẩu có đúng không?"*. 
- Để biết mật khẩu có đúng không, Bếp trưởng không tự chạy đi tìm sổ sách, mà sai người phụ bếp (Repository) đi tìm.

### Tầng 3: Repository (Phụ Bếp / Người đi tìm nguyên liệu)
*(Nằm trong thư mục `backend/Repositories`)*
- **Nhiệm vụ:** Người này chỉ có một việc duy nhất là đi xuống hầm kho, tìm chính xác món đồ mà Bếp trưởng yêu cầu, sau đó mang lên. Họ không cần biết nấu ăn, chỉ cần biết vị trí đồ đạc.
- **Cách hoạt động:** `UserRepository` sẽ chạy vào Nhà kho, tìm cuốn sổ ghi chép xem có ai tên là "admin" và mật khẩu "123" không. Tìm thấy thì báo lại cho Bếp trưởng.

### Kho Dữ Liệu: File JSON (Nhà Kho / Sổ Sách)
*(Nằm ở `backend/App_Data/data.json`)*
- **Nhiệm vụ:** Đây là cuốn sổ cái chứa toàn bộ danh sách món ăn, danh sách nhân viên, thông tin bệnh nhân, lịch hẹn... 

---

## 3. Chuyện Gì Xảy Ra Khi Bấm Nút "Đăng Nhập"? 
*(Tổng hợp lại cả quy trình)*

1. **Khách hàng** vào trang `login.html` (Front-end), nhập "admin" và "123", sau đó bấm nút Đăng nhập.
2. Trình duyệt đóng gói thông tin này gửi đến cửa sổ bếp.
3. **Controller** (`AuthController`) nhận gói thông tin, gõ cửa gọi Bếp trưởng: *"Anh ơi, có khách muốn đăng nhập, tài khoản admin, pass 123"*.
4. **Bếp trưởng Service** (`AuthService`) nghe vậy liền bảo Phụ bếp: *"Mày xuống kho tìm xem có ai tên admin pass 123 không mang lên đây tao kiểm duyệt"*.
5. **Phụ bếp Repository** (`UserRepository`) chạy xuống kho, lật cuốn sổ `data.json`, tìm thấy đúng người đó, và mang lên báo cáo: *"Dạ có, người này là Quản trị viên"*.
6. **Bếp trưởng Service** kiểm tra đúng người, nói với Tiếp tân: *"Cho ông này vào"*.
7. **Controller** báo ra ngoài cho trình duyệt (Front-end): *"Thành công! Khách hàng là Admin"*.
8. Trình duyệt (Front-end) tự động chuyển khách hàng sang trang `AdminDashboard.html` để sử dụng tiếp.

---

*Với cách phân chia này, nếu sau này nhà hàng đông khách, bạn muốn thay "sổ sách JSON" bằng một cái "Két sắt dữ liệu to hơn" (SQL Database), bạn chỉ việc thay đổi Phụ Bếp (Repository) đi học cách mở két sắt, còn Bếp trưởng (Service) và Tiếp tân (Controller) vẫn làm việc y như cũ, không ảnh hưởng gì cả! Đó là sức mạnh của mô hình 3 tầng.*
