# Hướng Dẫn Nắm Bắt Nhanh Hệ Thống Đặt Lịch Khám Bệnh (MedCare)

Chào bạn, tài liệu này sẽ giúp bạn hiểu rõ cách toàn bộ hệ thống web hoạt động từ đầu đến cuối một cách dễ hiểu nhất, dù bạn mới tiếp cận mã nguồn. Chúng ta sẽ ví hệ thống này như một **Nhà hàng phục vụ món ăn**.

Hệ thống được chia làm 2 phần chính: **Front-end** (Phía khách hàng/Giao diện) và **Backend** (Phía nhà bếp/Máy chủ).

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
3. Trình duyệt sẽ tự động mở trang chủ tại `http://127.0.0.1:5500/front-end/index.html` (port có thể là 5500 hoặc 5501 tùy máy).

---

## 2. Cấu Trúc Front-end (Giao Diện)

Nằm trong thư mục `front-end` (chứa các file HTML, CSS, JS).

- **Nhiệm vụ:** Đây là phần giao diện mà người dùng trực tiếp thao tác. Nó đóng vai trò như **Cuốn Menu và Bàn ăn**.
- **Cách hoạt động:** Khi người dùng thao tác, Front-end sẽ dùng JavaScript (`fetch()`) để gọi API về Backend lấy dữ liệu và hiển thị lên màn hình.
- **Các trang chính (Vai trò):**
  - **Khách vãng lai / Bệnh nhân:** `index.html` (Trang chủ), `login.html`, `register.html`, `UserBooking.html` (Tìm bác sĩ, Đặt lịch).
  - **Bác sĩ (Doctor):** `DoctorManage.html` (Xem lịch bệnh nhân đặt, Xin nghỉ phép, Xác nhận khám xong).
  - **Quản trị viên (Admin):** `AdminDashboard.html` (Thống kê doanh thu, Thu tiền hóa đơn, Duyệt nghỉ phép, Quản lý tài khoản/cấp quyền).

---

## 3. Cấu Trúc Backend (Mô Hình 3 Tầng - 3-Tier Architecture)

Backend nằm trong thư mục `backend` (viết bằng C# .NET). Khách hàng không nhìn thấy phần này. Backend được tổ chức chặt chẽ theo 3 tầng:

### Tầng 1: Controller (Tiếp Tân nhận Yêu cầu)
*(Thư mục `backend/Controllers`)*
- Đứng ở ngoài cùng để nhận "Request" từ Front-end gửi tới.
- Các Controller tiêu biểu: `AuthController` (Đăng nhập/Ký), `DoctorsController` (Quản lý bác sĩ, ngày nghỉ), `AppointmentsController` (Quản lý lịch khám), `UserController` (Quản lý danh sách tài khoản).

### Tầng 2: Service (Bếp Trưởng xử lý Logic)
*(Thư mục `backend/Services`)*
- Nhận thông tin từ Controller, tiến hành kiểm tra nghiệp vụ (Logic).
- Ví dụ: `AppointmentService` sẽ kiểm tra "Giờ này bác sĩ có bận không? Bác sĩ có đang xin nghỉ phép không?" trước khi cho đặt lịch. 

### Tầng 3: Repository (Kho bãi - Thao tác Dữ liệu)
*(Thư mục `backend/Repositories`)*
- Thực hiện công việc nhạt nhẽo nhưng quan trọng: Đọc và Ghi vào Cơ sở dữ liệu.
- Ở dự án này, hệ thống dùng **File JSON** (`backend/App_Data/data.json`) để lưu trữ. Repository sẽ mở file này lên, trích xuất dữ liệu trả về cho Service, hoặc lưu mới dữ liệu.

---

## 4. Giải Thích Các Luồng Xử Lý (Flows) Chính Trong Hệ Thống

Để hiểu toàn bộ bức tranh của dự án, hãy xem cách các tính năng chính kết nối với nhau:

### Flow 1: Luồng Đăng Nhập & Phân Quyền
1. **Người dùng** nhập Username và Password ở trang `login.html`.
2. Gửi API `POST /api/login`.
3. Backend kiểm tra đúng sai. Nếu đúng, trả về thông tin User bao gồm `Role` (Quyền: User, Doctor, hoặc Admin).
4. Front-end lưu `Role` vào `sessionStorage`. Dựa vào `Role` này, hệ thống sẽ điều hướng người dùng sang trang tương ứng:
   - `Role = Admin` -> `AdminDashboard.html`
   - `Role = Doctor` -> `DoctorManage.html`
   - `Role = User` -> `UserBooking.html`

### Flow 2: Luồng Đặt Lịch Khám (User -> Doctor)
1. **Bệnh nhân (User)** vào trang Đặt lịch, chọn Ngày và Bác sĩ. 
2. Hệ thống gọi API lấy **Giờ khám khả dụng** (loại bỏ các giờ đã có người đặt, loại bỏ ngày bác sĩ xin nghỉ phép).
3. User chọn giờ và bấm Đặt. API `POST /api/appointments` được gọi.
4. Lịch khám được lưu vào `data.json` với trạng thái **"Đang chờ xác nhận"**.

### Flow 3: Luồng Khám Bệnh & Thu Tiền (Doctor -> Admin)
Đây là quy trình khép kín vòng đời của một Lịch khám:
1. **Bác sĩ (Doctor)** vào `DoctorManage.html`, thấy lịch hẹn mới. Bác sĩ bấm **Chấp nhận** (Trạng thái chuyển thành *"Đã xác nhận"*).
2. Khi bệnh nhân đến khám xong, bác sĩ bấm **Hoàn thành** (Trạng thái chuyển thành *"Khám xong"*).
3. **Quản trị viên (Admin)** ở trang `AdminDashboard.html` (mục Hóa đơn) sẽ thấy lịch này hiện lên trong danh sách **Chờ thanh toán**.
4. Admin bấm **Xuất hóa đơn** -> Bấm Xác nhận thu tiền. Hệ thống gọi API tính tiền, lưu vào Lịch sử (Trạng thái chuyển thành *"Đã thanh toán"*).
5. Lúc này doanh thu hệ thống được cộng lên, biểu đồ doanh thu ở Dashboard Admin sẽ lập tức được cập nhật.

### Flow 4: Luồng Xin Nghỉ Phép (Doctor -> Admin)
1. **Bác sĩ** vào trang quản lý của mình, chọn ngày muốn nghỉ và gửi yêu cầu (Chỉ được nghỉ tối đa 2 ngày/tháng). Trạng thái ban đầu: *"Chờ duyệt"*.
2. **Admin** vào mục Duyệt Nghỉ Phép, thấy yêu cầu. Admin bấm **Duyệt**.
3. Hệ thống lưu lại. Bệnh nhân lúc này tìm lịch đặt vào ngày đó của bác sĩ sẽ **không thấy tên bác sĩ đó xuất hiện** trên thanh tìm kiếm nữa.

### Flow 5: Luồng Quản Lý Người Dùng & Phân Quyền Bác Sĩ (Admin)
1. Admin vào tab Quản Lý Người Dùng. 
2. Tại đây Admin có thể:
   - **Tìm kiếm bằng tên:** Gõ vào ô tìm kiếm (Front-end dùng thuật toán **Debounce** chờ 0.5s mới gọi API).
   - **Lọc theo Vai trò (Role Filter):** Chọn `User`, `Doctor`, hoặc `Admin` ở Menu thả xuống bên cạnh.
   Hệ thống sẽ gửi tham số `keyword` và `roleFilter` về Backend (`UserController`) để lọc và phân trang dữ liệu siêu tốc.
3. Tính năng **Tùy chỉnh**: Admin bấm nút "Tùy chỉnh" ở một tài khoản bất kỳ.
   - Có thể chủ động **Đổi mật khẩu** cho tài khoản đó.
   - Có thể **Chuyển quyền (Đổi Role)**. Thông minh ở chỗ, khi Admin chọn quyền là `Doctor`, hệ thống tự động hiện ra thêm 2 ô nhập liệu: **Chuyên khoa** và **Giá tiền**.
   - Khi ấn Lưu, Backend vừa đổi Role, lưu Chuyên khoa vào Hồ sơ Bác sĩ, đồng thời cập nhật bảng giá chuyên khoa. Từ lúc đó, Bác sĩ mới này sẽ hiển thị hoàn hảo ở trang tìm kiếm Bác sĩ của Bệnh nhân.

---

## 5. Lý Do Cấu Trúc Như Hiện Tại?

Sự phân chia Front-end gọi API đến Backend và thiết kế 3 Tầng giúp:
1. **Bảo mật:** Khách hàng (Trình duyệt) không bao giờ chạm được vào File dữ liệu, mọi thao tác phải thông qua các quy tắc kiểm tra nghiêm ngặt của Controller & Service.
2. **Tối ưu hiệu năng:** Giải quyết bài toán hàng ngàn người dùng (như việc áp dụng Phân trang - Pagination) tránh để trình duyệt tải khối lượng dữ liệu khổng lồ cùng lúc gây đứng máy.
3. **Mở rộng dễ dàng:** Nếu dự án cần đổi từ lưu File JSON sang Database SQL Server thực thụ, chúng ta chỉ cần sửa đúng 1 chỗ là **Repository**, toàn bộ hệ thống API và Front-end sẽ không cần phải sửa bất cứ mã nguồn nào. Đó là sức mạnh của lập trình!
