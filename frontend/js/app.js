$(document).ready(function () {
    console.log(' App started');

    let currentPage = 1;
    let currentFilters = {
        search: '',
        department: '',
        status: '',
        sortBy: '',
        sortDir: ''
    };

    let searchTimeout;

    function showToast(message, type) {
        alert(message);
    }

    // Test API connection
    async function testConnection() {
        try {
            const response = await fetch(`${CONFIG.API_BASE_URL}/Auth/login`, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ username: 'admin', password: 'admin123' })
            });
            if (response.ok) console.log(' API connection successful');
            else console.log('API returned:', response.status);
        } catch (error) {
            console.error(' Cannot connect to API:', error);
        }
    }
    testConnection();

    // Check if already logged in
    if (AuthService.isLoggedIn()) {
        showDashboard();
    }

    // ============ LOGIN ============
    $('#loginBtn').click(async function () {
        const username = $('#loginUsername').val();
        const password = $('#loginPassword').val();

        $('#loginBtn').prop('disabled', true).html('<span class="spinner-border spinner-border-sm"></span>');

        const result = await AuthService.login(username, password);

        $('#loginBtn').prop('disabled', false).html('<i class="bi bi-box-arrow-in-right"></i> Login');

        if (result.success) {
            showToast('Login successful!', 'success');
            showDashboard();
        } else {
            alert(result.message || 'Login failed');
        }
    });

    // ============ SIGNUP ============
    $('#signupBtn').click(async function () {
        const username = $('#signupUsername').val();
        const password = $('#signupPassword').val();
        const confirm = $('#signupConfirmPassword').val();
        const role = $('#signupRole').val();

        if (!username || !password) {
            alert('Please fill all fields');
            return;
        }
        if (password !== confirm) {
            alert('Passwords do not match');
            return;
        }

        const result = await AuthService.signup(username, password, role);
        alert(result.message);
        if (result.success) {
            $('#showLoginLink').click();
        }
    });

    // ============ NAVIGATION ============
    $('#dashboardLink, #brandLink').click(function (e) {
        e.preventDefault();
        showDashboard();
    });

    $('#employeesLink').click(function (e) {
        e.preventDefault();
        showEmployees();
    });

    $('#showSignupLink').click(function (e) {
        e.preventDefault();
        $('#loginView').addClass('d-none');
        $('#signupView').removeClass('d-none');
    });

    $('#showLoginLink').click(function (e) {
        e.preventDefault();
        $('#loginView').removeClass('d-none');
        $('#signupView').addClass('d-none');
    });

    $('#logoutBtn').click(function () {
        AuthService.logout();
        $('#authSection').removeClass('d-none');
        $('#dashboardSection').addClass('d-none');
        $('#employeeSection').addClass('d-none');
        $('#mainNavbar').addClass('d-none');
        $('#loginView').removeClass('d-none');
        $('#signupView').addClass('d-none');
    });

    // ============ FILTER EVENT HANDLERS ============

    // Search with debounce
    $('#searchInput').on('input', function () {
        clearTimeout(searchTimeout);
        searchTimeout = setTimeout(() => {
            currentFilters.search = $(this).val();
            currentPage = 1;
            loadEmployees();
        }, 500);
    });

    // Department filter
    $('#departmentFilter').on('change', function () {
        currentFilters.department = $(this).val();
        currentPage = 1;
        loadEmployees();
    });

    // Status filter
    $('input[name="statusFilter"]').on('change', function () {
        currentFilters.status = $(this).val();
        currentPage = 1;
        loadEmployees();
    });

    // Sort filter
    $('#sortSelect').on('change', function () {
        const val = $(this).val();
        if (val === 'nameAsc') {
            currentFilters.sortBy = 'name';
            currentFilters.sortDir = 'asc';
        } else if (val === 'nameDesc') {
            currentFilters.sortBy = 'name';
            currentFilters.sortDir = 'desc';
        } else if (val === 'salaryAsc') {
            currentFilters.sortBy = 'salary';
            currentFilters.sortDir = 'asc';
        } else if (val === 'salaryDesc') {
            currentFilters.sortBy = 'salary';
            currentFilters.sortDir = 'desc';
        } else {
            currentFilters.sortBy = '';
            currentFilters.sortDir = '';
        }
        currentPage = 1;
        loadEmployees();
    });

    // ============ LOAD FUNCTIONS ============

    async function loadDepartments() {
        try {
            const result = await StorageService.getAll({ pageSize: 100 });
            const departments = [...new Set(result.data.map(emp => emp.department))];
            let options = '<option value="">All Departments</option>';
            departments.forEach(dept => {
                options += `<option value="${dept}">${dept}</option>`;
            });
            $('#departmentFilter').html(options);
            console.log('Departments loaded:', departments);
        } catch (error) {
            console.error('Failed to load departments:', error);
        }
    }

    async function loadDashboard() {
        try {
            const data = await StorageService.getDashboard();
            console.log('Dashboard:', data);
            $('#totalEmployees').text(data.totalEmployees || 0);
            $('#activeEmployees').text(data.activeEmployees || 0);
            $('#inactiveEmployees').text(data.inactiveEmployees || 0);
            $('#totalDepartments').text(data.totalDepartments || 0);
        } catch (error) {
            console.error('Dashboard error:', error);
        }
    }

    async function loadEmployees() {
        console.log('Loading employees with filters:', currentFilters);

        if (!$('#employeeTableBody').length) {
            console.error('Employee table body not found!');
            return;
        }

        const params = {};

        if (currentFilters.search && currentFilters.search.trim() !== '') {
            params.search = currentFilters.search.trim();
        }
        if (currentFilters.department && currentFilters.department !== '') {
            params.department = currentFilters.department;
        }
        if (currentFilters.status && currentFilters.status !== '') {
            params.status = currentFilters.status;
        }
        if (currentFilters.sortBy && currentFilters.sortBy !== '') {
            params.sortBy = currentFilters.sortBy;
            params.sortDir = currentFilters.sortDir;
        }

        params.page = currentPage;
        params.pageSize = CONFIG.PAGE_SIZE;

        console.log('Sending params:', params);

        try {
            const result = await StorageService.getAll(params);
            console.log('Employees loaded:', result);

            if (result && result.data && result.data.length > 0) {
                renderEmployeeTable(result.data);
                renderPagination(result);
            } else {
                $('#employeeTableBody').html('<tr><td colspan="8" class="text-center">No employees found</td</tr>');
                $('#paginationBar').empty();
            }
        } catch (error) {
            console.error('Failed to load employees:', error);
            $('#employeeTableBody').html('<tr><td colspan="8" class="text-center text-danger">Failed to load employees</td</tr>');
        }
    }

    function renderEmployeeTable(employees) {
        console.log('Rendering table with', employees.length, 'employees');

        let html = '';
        employees.forEach(emp => {
            html += `<tr>
                <td>${emp.id}</td>
                <td>${emp.firstName} ${emp.lastName}</td>
                <td>${emp.email}</td>
                <td><span class="dept-badge">${emp.department}</span></td>
                <td>${emp.designation}</td>
                <td>₹${emp.salary.toLocaleString()}</td>
                <td><span class="${emp.status === 'Active' ? 'status-active' : 'status-inactive'}">${emp.status}</span></td>
                <td>
                    <button class="btn btn-sm btn-info view-btn" data-id="${emp.id}">View</button>
                    ${AuthService.isAdmin() ? `
                    <button class="btn btn-sm btn-warning edit-btn" data-id="${emp.id}">Edit</button>
                    <button class="btn btn-sm btn-danger delete-btn" data-id="${emp.id}" data-name="${emp.firstName} ${emp.lastName}">Delete</button>
                    ` : ''}
                </td>
            </tr>`;
        });
        $('#employeeTableBody').html(html);
    }

    function renderPagination(result) {
        const { page, totalPages, hasPrevPage, hasNextPage } = result;
        let html = '';

        html += `<li class="page-item ${!hasPrevPage ? 'disabled' : ''}">
            <a class="page-link" href="#" data-page="${page - 1}">Previous</a>
        </li>`;

        for (let i = 1; i <= totalPages && i <= 5; i++) {
            html += `<li class="page-item ${i === page ? 'active' : ''}">
                <a class="page-link" href="#" data-page="${i}">${i}</a>
            </li>`;
        }

        if (totalPages > 5) {
            html += `<li class="page-item disabled"><span class="page-link">...</span></li>`;
            html += `<li class="page-item"><a class="page-link" href="#" data-page="${totalPages}">${totalPages}</a></li>`;
        }

        html += `<li class="page-item ${!hasNextPage ? 'disabled' : ''}">
            <a class="page-link" href="#" data-page="${page + 1}">Next</a>
        </li>`;

        $('#paginationBar').html(html);

        $('.page-link').off('click').on('click', function (e) {
            e.preventDefault();
            const page = $(this).data('page');
            if (page && page !== currentPage) {
                currentPage = page;
                loadEmployees();
            }
        });
    }

    // ============ UI FUNCTIONS ============

    async function showDashboard() {
        $('#authSection').addClass('d-none');
        $('#dashboardSection').removeClass('d-none');
        $('#employeeSection').addClass('d-none');
        $('#mainNavbar').removeClass('d-none');
        $('#dashboardLink').addClass('active');
        $('#employeesLink').removeClass('active');

        const role = AuthService.getRole();
        $('#roleBadge').text(role).removeClass('d-none');

        if (AuthService.isAdmin()) {
            $('#addEmployeeBtn').show();
        } else {
            $('#addEmployeeBtn').hide();
        }

        await loadDashboard();
    }

    async function showEmployees() {
        console.log('Showing employees section');

        $('#authSection').addClass('d-none');
        $('#dashboardSection').addClass('d-none');
        $('#employeeSection').removeClass('d-none');
        $('#mainNavbar').removeClass('d-none');
        $('#dashboardLink').removeClass('active');
        $('#employeesLink').addClass('active');

        // Reset filters
        currentFilters = {
            search: '',
            department: '',
            status: '',
            sortBy: '',
            sortDir: ''
        };
        currentPage = 1;

        $('#searchInput').val('');
        $('#sortSelect').val('');
        $('input[name="statusFilter"]').prop('checked', false);
        $('#statusAll').prop('checked', true);

        await loadDepartments();
        await loadEmployees();
    }

    // ============ CRUD OPERATIONS ============

    $('#addEmployeeBtn').click(function () {
        console.log('Add Employee button clicked');
        if (!AuthService.isAdmin()) {
            alert('Only Admin can add employees');
            return;
        }
        $('#modalTitle').text('Add Employee');
        $('#employeeId').val('');
        $('#employeeForm')[0].reset();
        $('#employeeModal').modal('show');
    });

    $('#saveEmployeeBtn').click(async function () {
        const employee = {
            firstName: $('#firstName').val(),
            lastName: $('#lastName').val(),
            email: $('#email').val(),
            phone: $('#phone').val(),
            department: $('#department').val(),
            designation: $('#designation').val(),
            salary: parseFloat($('#salary').val()),
            joinDate: $('#joinDate').val(),
            status: $('#status').val()
        };

        if (!employee.firstName || !employee.lastName || !employee.email) {
            alert('Please fill all required fields');
            return;
        }

        try {
            await StorageService.add(employee);
            alert('Employee added successfully!');
            $('#employeeModal').modal('hide');
            loadEmployees();
            loadDashboard();
        } catch (error) {
            alert(error.message || 'Failed to add employee');
        }
    });

    $(document).on('click', '.view-btn', async function () {
        const id = $(this).data('id');
        try {
            const emp = await StorageService.getById(id);
            $('#viewEmployeeDetails').html(`
                <table class="table table-bordered">
                    <tr><th width="40%">ID</th><td>${emp.id}</td</tr>
                    <tr><th>Full Name</th><td>${emp.firstName} ${emp.lastName}</td</tr>
                    <tr><th>Email</th><td>${emp.email}</td</tr>
                    <tr><th>Phone</th><td>${emp.phone}</td</tr>
                    <tr><th>Department</th><td>${emp.department}</td</tr>
                    <tr><th>Designation</th><td>${emp.designation}</td</tr>
                    <tr><th>Salary</th><td>₹${emp.salary.toLocaleString()}</td</tr>
                    <tr><th>Join Date</th><td>${new Date(emp.joinDate).toLocaleDateString()}</td</tr>
                    <tr><th>Status</th><td>${emp.status}</td</tr>
                </table>
            `);
            $('#viewModal').modal('show');
        } catch (error) {
            alert('Failed to load employee details');
        }
    });

    $(document).on('click', '.edit-btn', async function () {
        if (!AuthService.isAdmin()) {
            alert('Only Admin can edit employees');
            return;
        }

        const id = $(this).data('id');
        try {
            const emp = await StorageService.getById(id);
            $('#modalTitle').text('Edit Employee');
            $('#employeeId').val(emp.id);
            $('#firstName').val(emp.firstName);
            $('#lastName').val(emp.lastName);
            $('#email').val(emp.email);
            $('#phone').val(emp.phone);
            $('#department').val(emp.department);
            $('#designation').val(emp.designation);
            $('#salary').val(emp.salary);
            $('#joinDate').val(emp.joinDate.split('T')[0]);
            $('#status').val(emp.status);
            $('#employeeModal').modal('show');
        } catch (error) {
            alert('Failed to load employee data');
        }
    });

    $(document).on('click', '.delete-btn', function () {
        if (!AuthService.isAdmin()) {
            alert('Only Admin can delete employees');
            return;
        }

        const id = $(this).data('id');
        const name = $(this).data('name');
        $('#deleteEmployeeName').text(name);
        $('#confirmDeleteBtn').data('id', id);
        $('#deleteModal').modal('show');
    });

    $('#confirmDeleteBtn').click(async function () {
        const id = $(this).data('id');
        try {
            await StorageService.remove(id);
            alert('Employee deleted successfully!');
            $('#deleteModal').modal('hide');
            loadEmployees();
            loadDashboard();
        } catch (error) {
            alert('Failed to delete employee');
        }
    });
});