// Hàm validate form đặt lịch của Bệnh nhân trước khi gửi lên Server
function validateBookingForm() {
    const doctor = document.getElementById('ddlDoctor').value;
    const date = document.getElementById('txtDate').value;
    const time = document.getElementById('txtTime').value;
    const phone = document.getElementById('txtPhone').value;

    if (!doctor || !date || !time || !phone) {
        alert("Vui lòng điền đầy đủ thông tin đặt lịch!");
        return false; // Chặn submit
    }

    // Validate định dạng số điện thoại cơ bản (10 số)
    const phoneRegex = /^[0-9]{10}$/;
    if (!phoneRegex.test(phone)) {
        alert("Số điện thoại không hợp lệ. Vui lòng nhập 10 chữ số.");
        return false;
    }

    // Xác nhận thao tác
    return confirm("Bạn có chắc chắn muốn đặt lịch vào ngày " + date + " lúc " + time + "?");
}

// Xử lý DOM: Ẩn/hiện form đổi mật khẩu cho Admin
function toggleResetPasswordForm() {
    const form = document.getElementById('resetPasswordDiv');
    if (form.style.display === "none") {
        form.style.display = "block";
    } else {
        form.style.display = "none";
    }
}
