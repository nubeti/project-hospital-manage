const fs = require('fs');
const path = require('path');

const dataPath = path.join(__dirname, 'App_Data', 'data.json');
const raw = fs.readFileSync(dataPath, 'utf8');
const data = JSON.parse(raw);

const specialties = [
  "Nội khoa", "Ngoại khoa", "Nhi khoa", "Da liễu", 
  "Tim mạch", "Răng Hàm Mặt", "Phụ sản"
];

const ho = ["Nguyễn", "Trần", "Lê", "Phạm", "Hoàng", "Huỳnh", "Phan", "Vũ", "Võ", "Đặng", "Bùi", "Đỗ", "Hồ", "Ngô", "Dương", "Lý"];
const dem = ["Văn", "Thị", "Hữu", "Thanh", "Minh", "Thu", "Ngọc", "Quang", "Đức", "Anh", "Xuân", "Gia", "Bảo", "Hải", "Tuấn"];
const ten = ["Anh", "Bình", "Cường", "Dũng", "Em", "Phong", "Giang", "Hải", "Linh", "Khang", "Lan", "Minh", "Nam", "Oanh", "Phương", "Quân", "Trang", "Sơn", "Thảo", "Uyên", "Việt", "Vy", "Long", "Yến", "Tâm"];

function getRandomName() {
    const h = ho[Math.floor(Math.random() * ho.length)];
    const d = dem[Math.floor(Math.random() * dem.length)];
    const t = ten[Math.floor(Math.random() * ten.length)];
    return `${h} ${d} ${t}`;
}

// Reset mảng Users về 4 user demo cơ bản
data.Users = [
  {
    "Username": "admin",
    "Password": "123",
    "FullName": "Quản trị viên",
    "Role": "Admin",
    "Specialty": null
  },
  {
    "Username": "doctor1",
    "Password": "123",
    "FullName": "Nguyễn Văn A",
    "Role": "Doctor",
    "Specialty": "Nội khoa"
  },
  {
    "Username": "doctor2",
    "Password": "123",
    "FullName": "Trần Thị B",
    "Role": "Doctor",
    "Specialty": "Nhi khoa"
  },
  {
    "Username": "user1",
    "Password": "123",
    "FullName": "Bệnh nhân test",
    "Role": "User",
    "Specialty": null
  }
];


// Thêm 999 bác sĩ
for (let i = 1; i <= 999; i++) {
    data.Users.push({
        Username: `doctor_gen_${i}`,
        Password: "123",
        FullName: `BS. ${getRandomName()}`,
        Role: "Doctor",
        Specialty: specialties[i % specialties.length]
    });
}

// Thêm 1 bệnh nhân
data.Users.push({
    Username: `patient_gen_1`,
    Password: "123",
    FullName: `BN. ${getRandomName()}`,
    Role: "User",
    Specialty: null
});

fs.writeFileSync(dataPath, JSON.stringify(data, null, 2));
console.log(`Đã thêm thành công 999 Bác sĩ và 1 Bệnh nhân. Tổng số User hiện tại: ${data.Users.length}`);
