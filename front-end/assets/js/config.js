const API_BASE_URL = 'http://localhost:5261/api';

function logout() {
    sessionStorage.clear();
    localStorage.removeItem('Username');
    localStorage.removeItem('FullName');
    localStorage.removeItem('Role');
    window.location.href = 'login.html';
}

function checkAuth(role) {
    let userRole = sessionStorage.getItem('Role');

    // Check localStorage if not in sessionStorage
    if (!userRole && localStorage.getItem('Role')) {
        sessionStorage.setItem('Username', localStorage.getItem('Username'));
        sessionStorage.setItem('FullName', localStorage.getItem('FullName'));
        sessionStorage.setItem('Role', localStorage.getItem('Role'));
        userRole = localStorage.getItem('Role');
    }

    if (!userRole || (role && userRole !== role)) {
        window.location.href = 'login.html';
    }
}
