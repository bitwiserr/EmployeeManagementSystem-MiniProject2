const AuthService = (function () {
    let _loggedIn = false;
    let _token = null;
    let _role = null;
    let _username = null;

    return {
        login: async function (username, password) {
            try {
                console.log('Attempting login...');
                const response = await fetch(`${CONFIG.API_BASE_URL}/auth/login`, {
                    method: 'POST',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify({ username, password })
                });

                const data = await response.json();
                console.log('Login response:', data);

                if (data.success) {
                    _loggedIn = true;
                    _token = data.token;
                    _role = data.role;
                    _username = data.username;
                    return { success: true, role: data.role, username: data.username };
                }
                return { success: false, message: data.message };
            } catch (error) {
                console.error('Login error:', error);
                return { success: false, message: 'Cannot connect to server. Make sure API is running on port 5135' };
            }
        },

        signup: async function (username, password, role) {
            try {
                const response = await fetch(`${CONFIG.API_BASE_URL}/auth/register`, {
                    method: 'POST',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify({ username, password, role })
                });
                const data = await response.json();
                return { success: data.success, message: data.message };
            } catch (error) {
                return { success: false, message: 'Network error' };
            }
        },

        logout: function () {
            _loggedIn = false;
            _token = null;
            _role = null;
            _username = null;
            console.log('Logged out');
        },

        isLoggedIn: function () { return _loggedIn; },
        getToken: function () { return _token; },
        getRole: function () { return _role; },
        getUsername: function () { return _username; },
        isAdmin: function () { return _role === 'Admin'; }
    };
})();