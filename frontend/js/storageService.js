const StorageService = (function () {

    function getHeaders() {
        const headers = { 'Content-Type': 'application/json' };
        const token = AuthService.getToken();
        if (token) {
            headers['Authorization'] = `Bearer ${token}`;
        }
        return headers;
    }

    async function handleResponse(response, url) {
        if (!response.ok) {
            if (response.status === 401) {
                AuthService.logout();
                window.location.reload();
                throw new Error('Session expired');
            }
            const error = await response.json().catch(() => ({}));
            throw error;
        }
        return response.json();
    }

    return {
        getDashboard: async function () {
            const url = `${CONFIG.API_BASE_URL}/employees/dashboard`;
            console.log('Fetching dashboard:', url);
            const response = await fetch(url, { headers: getHeaders() });
            return handleResponse(response, url);
        },

        getAll: async function (params = {}) {
            const queryParams = new URLSearchParams();
            Object.keys(params).forEach(key => {
                if (params[key]) queryParams.append(key, params[key]);
            });
            const url = `${CONFIG.API_BASE_URL}/employees${queryParams.toString() ? '?' + queryParams.toString() : ''}`;
            console.log('Fetching employees:', url);
            const response = await fetch(url, { headers: getHeaders() });
            return handleResponse(response, url);
        },

        getById: async function (id) {
            const url = `${CONFIG.API_BASE_URL}/employees/${id}`;
            const response = await fetch(url, { headers: getHeaders() });
            return handleResponse(response, url);
        },

        add: async function (data) {
            const url = `${CONFIG.API_BASE_URL}/employees`;
            const response = await fetch(url, {
                method: 'POST',
                headers: getHeaders(),
                body: JSON.stringify(data)
            });
            return handleResponse(response, url);
        },

        update: async function (id, data) {
            const url = `${CONFIG.API_BASE_URL}/employees/${id}`;
            const response = await fetch(url, {
                method: 'PUT',
                headers: getHeaders(),
                body: JSON.stringify(data)
            });
            return handleResponse(response, url);
        },

        remove: async function (id) {
            const url = `${CONFIG.API_BASE_URL}/employees/${id}`;
            const response = await fetch(url, {
                method: 'DELETE',
                headers: getHeaders()
            });
            return handleResponse(response, url);
        }
    };
})();