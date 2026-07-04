# Hướng Dẫn Nắm Bắt Nhanh Hệ Thống Đặt Lịch Khám Bệnh (MedCare)

Chào bạn, tài liệu này sẽ giúp bạn hiểu rõ cách toàn bộ hệ thống web hoạt động từ đầu đến cuối một cách dễ hiểu nhất, dù bạn mới tiếp cận mã nguồn. Chúng ta sẽ ví hệ thống này như một **Nhà hàng phục vụ món ăn**.

Hệ thống được chia làm 2 phần chính: **Front-end** (Phía khách hàng) và **Backend** (Phía nhà bếp).

---

## 1. Hướng Dẫn Chạy Hệ Thống

Trước khi tìm hiểu sâu, đây là cách bạn khởi động "nhà hàng" của mình:

### Chạy Backend (Nhà Bếp)
1. Mở thư mục `backend` bằng Visual Studio hoặc VS Code.
2. Đảm bảo bạn đã cài đặt .NET SDK (phiên bản phù hợp với dự án).
3. Chạy lệnh `dotnet run` trong Terminal (hoặc nhấn nút Run trong Visual Studio).
4. Hệ thống thường sẽ chạy ở cổng `http://localhost:5261` (như được cấu hình trong file `front-end/assets/js/config.js`).

### Chạy Front-end (Mặt Tiền Nhà Hàng)
1. Sử dụng tính năng **Live Server** của VS Code.
2. Mở file `front-end/index.html` và chọn *Open with Live Server*.
3. Trình duyệt sẽ tự động mở trang chủ tại `http://127.0.0.1:5500/front-end/index.html`.

---

## 2. Front-end (Mặt Tiền & Phục Vụ Khách Hàng)

Nằm trong thư mục `front-end` (chứa các file HTML, CSS, JS).

- **Nhiệm vụ:** Đây là phần giao diện mà người dùng trực tiếp thao tác (Bệnh nhân, Bác sĩ, Admin). Nó đóng vai trò như **Cuốn Menu và Bàn ăn**.
- **Cách hoạt động:** Khi người dùng tương tác (nhấn nút, điền form), Front-end sẽ dùng JavaScript (hàm `fetch()`) để gửi yêu cầu (Request) về Backend.
- **Các trang chính:**
  - `index.html`: Trang chủ giới thiệu hệ thống.
  - `login.html` / `register.html`: Đăng nhập, đăng ký.
  - `UserBooking.html`: Nơi bệnh nhân tìm bác sĩ và đặt lịch.
  - `DoctorManage.html`: Dành cho bác sĩ xem lịch hẹn của mình.
  - `AdminDashboard.html`: Dành cho Quản trị viên xem thống kê và quản lý toàn bộ hệ thống.

---

## 3. Backend (Nhà Bếp Chuyên Nghiệp)

Nằm trong thư mục `backend` (viết bằng C# .NET). Khách hàng không bao giờ được nhìn thấy phần này. Nó nhận yêu cầu từ Front-end, xử lý logic, và trả về dữ liệu.

Đặc biệt, Backend được tổ chức chặt chẽ theo chuẩn **Mô Hình 3 Tầng (3-Tier Architecture)**:

### Tầng 1: Controller (Tổ Trưởng Phục Vụ / Tiếp Tân)
*(Nằm trong thư mục `backend/Controllers`)*
- **Nhiệm vụ:** Đứng ở cửa sổ nhà bếp để nhận "Phiếu yêu cầu" (API Request) từ Front-end.
- **Các bộ phận chính:**
  - `AuthController`: Chuyên lo việc kiểm tra thẻ thành viên (Đăng nhập, Đăng ký).
  - `DoctorsController`: Cung cấp danh sách bác sĩ cho khách chọn.
  - `AppointmentsController`: Tiếp nhận và quản lý các đơn đặt lịch khám.
  - `StatsController`: Tính toán doanh thu, thống kê để báo cáo cho Admin.

### Tầng 2: Service (Bếp Trưởng / Xử Lý Logic Cốt Lõi)
*(Nằm trong thư mục `backend/Services`)*
- **Nhiệm vụ:** Nhận thông tin từ Tiếp Tân, trực tiếp suy nghĩ và "nấu" dữ liệu. Họ nắm giữ **Quy tắc kinh doanh (Business Logic)**.
- **Ví dụ:** Khi bệnh nhân đặt lịch, `AppointmentService` sẽ kiểm tra xem: *"Giờ đó bác sĩ có rảnh không? Thông tin bệnh nhân có hợp lệ không?"* trước khi đồng ý cho đặt. Không tự ý chọc vào kho dữ liệu mà phải nhờ Phụ bếp.

### Tầng 3: Repository (Phụ Bếp / Trưởng Kho)
*(Nằm trong thư mục `backend/Repositories`)*
- **Nhiệm vụ:** Đi xuống kho dữ liệu để lấy nguyên liệu hoặc cất đồ đạc. Phụ bếp không cần biết nấu ăn, chỉ cần biết thao tác Đọc/Ghi/Cập nhật/Xóa (CRUD) dữ liệu thật chuẩn xác.
- **Ví dụ:** `AppointmentRepository` có nhiệm vụ duy nhất là mở file dữ liệu ra, ghi thông tin lịch hẹn mới vào, và đóng lại.

### Kho Dữ Liệu: File JSON (Nhà Kho)
*(Nằm ở `backend/App_Data/data.json`)*
- **Nhiệm vụ:** Đóng vai trò thay thế cho Database (Cơ sở dữ liệu) thật. Chứa toàn bộ người dùng, bác sĩ, và lịch hẹn.

---

## 4. Chuyện Gì Xảy Ra Khi Bấm Nút "Đăng Nhập"? (Quy Trình Hoạt Động)

1. **Khách hàng** vào trang `login.html` (Front-end), nhập "admin" và "123", sau đó bấm nút Đăng nhập.
2. **Trình duyệt (JS)** đóng gói thông tin này gửi đến cổng API `http://localhost:5261/api/login`.
3. **Controller (`AuthController`)** nhận gói thông tin, gõ cửa gọi Bếp trưởng: *"Anh ơi, có khách đăng nhập với tài khoản admin, pass 123"*.
4. **Service (`AuthService`)** nghe vậy liền bảo Phụ bếp: *"Mày xuống kho tìm xem có đúng người này không mang lên đây tao kiểm duyệt"*.
5. **Repository (`UserRepository`)** chạy xuống kho, đọc file `data.json`, tìm thấy đúng người, và mang báo cáo lên trên.
6. **Service** kiểm tra hợp lệ, tạo một thẻ thông hành (phiên đăng nhập/dữ liệu trả về) đưa cho Tiếp tân.
7. **Controller** trả thông báo về cho Front-end (trình duyệt): *"Thành công! Trả về dữ liệu người dùng"*.
8. **Front-end** tự động lưu thông tin (Role, Username) vào `sessionStorage` và `localStorage`, sau đó điều hướng người dùng sang trang `AdminDashboard.html`.

---

## 5. Tại Sao Lại Phân Chia 3 Tầng Phức Tạp Vậy?

*Tại sao Controller không tự chạy xuống đọc file JSON luôn cho nhanh?*

Câu trả lời là **Tính mở rộng (Scalability) và Tính bảo trì (Maintainability)**.
Nếu sau này nhà hàng của bạn lớn lên, bạn muốn vứt bỏ "cuốn sổ tay JSON" để dùng một "Hệ thống kho bãi điện tử khổng lồ" (như SQL Server hay MongoDB). 
Với kiến trúc này, bạn **chỉ cần dạy lại Phụ Bếp (Repository)** cách dùng SQL Server. Còn Bếp trưởng (Service) và Tiếp tân (Controller) vẫn làm việc y như cũ, không cần phải sửa bất cứ dòng code nào của họ. Đó là sức mạnh của thiết kế phần mềm chuẩn mực!
