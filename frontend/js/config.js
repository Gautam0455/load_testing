(function (window) {
  'use strict';

  window.WEBOSPHERE_CONFIG = {
    appName: 'Webosphere',
    apiUrl: 'http://localhost:51500/api',
    tokenKey: 'webosphere_token',
    userKey: 'webosphere_user'
  };

  window.MODULE_CONFIGS = {
    users: {
      endpoint: 'users',
      title: 'Users',
      singular: 'User',
      subtitle: 'Manage login accounts, access roles, and account statuses.',
      searchPlaceholder: 'Search users by name, email, or role...',
      statusOptions: ['Active', 'Inactive'],
      stats: [
        { key: 'total', label: 'Total Users', tone: 'primary' },
        { key: 'active', label: 'Active Accounts', tone: 'success' },
        { key: 'highlight', label: 'Administrators', tone: 'warning' }
      ],
      columns: [
        { key: 'fullName', label: 'User', subKey: 'email' },
        { key: 'role', label: 'Role', type: 'badge' },
        { key: 'phone', label: 'Phone' },
        { key: 'status', label: 'Status', type: 'badge' },
        { key: 'createdAt', label: 'Created', type: 'datetime' }
      ],
      fields: [
        { key: 'fullName', label: 'Full Name', type: 'text', required: true, placeholder: 'Aarav Mehta' },
        { key: 'email', label: 'Email Address', type: 'email', required: true, placeholder: 'user@webosphere.local' },
        { key: 'password', label: 'Password', type: 'password', requiredOnCreate: true, hint: 'Minimum 6 characters. Leave blank when editing to keep current password.' },
        { key: 'phone', label: 'Phone Number', type: 'text', placeholder: '+91-9820010001' },
        { key: 'role', label: 'Role', type: 'select', required: true, defaultValue: 'Staff', options: ['Admin', 'Manager', 'Staff'] },
        { key: 'status', label: 'Status', type: 'select', required: true, defaultValue: 'Active', options: ['Active', 'Inactive'] }
      ]
    },
    departments: {
      endpoint: 'departments',
      title: 'Departments',
      singular: 'Department',
      subtitle: 'Organize company divisions, department leads, locations, and annual budgets.',
      searchPlaceholder: 'Search by code, name, head, or location...',
      statusOptions: ['Active', 'Inactive'],
      stats: [
        { key: 'total', label: 'Total Departments', tone: 'primary' },
        { key: 'active', label: 'Active Departments', tone: 'success' },
        { key: 'highlight', label: 'Active Employees', tone: 'warning' }
      ],
      columns: [
        { key: 'code', label: 'Code', type: 'code' },
        { key: 'name', label: 'Department', subKey: 'location' },
        { key: 'headName', label: 'Head' },
        { key: 'budget', label: 'Budget', type: 'currency' },
        { key: 'status', label: 'Status', type: 'badge' }
      ],
      fields: [
        { key: 'code', label: 'Department Code', type: 'text', required: true, placeholder: 'ENG' },
        { key: 'name', label: 'Department Name', type: 'text', required: true, placeholder: 'Engineering' },
        { key: 'headName', label: 'Department Head', type: 'text', placeholder: 'Aarav Mehta' },
        { key: 'location', label: 'Location', type: 'text', placeholder: 'Bengaluru - Tower A' },
        { key: 'budget', label: 'Annual Budget (USD)', type: 'number', required: true, defaultValue: 0 },
        { key: 'status', label: 'Status', type: 'select', required: true, defaultValue: 'Active', options: ['Active', 'Inactive'] },
        { key: 'description', label: 'Description', type: 'textarea', colSpan: 2, placeholder: 'Responsibilities and scope...' }
      ]
    },
    employees: {
      endpoint: 'employees',
      title: 'Employees',
      singular: 'Employee',
      subtitle: 'Maintain your staff directory, department assignments, designations, and salaries.',
      searchPlaceholder: 'Search employees by code, name, email, or department...',
      statusOptions: ['Active', 'On Leave', 'Inactive'],
      stats: [
        { key: 'total', label: 'Total Employees', tone: 'primary' },
        { key: 'active', label: 'Active Staff', tone: 'success' },
        { key: 'highlight', label: 'On Leave', tone: 'warning' }
      ],
      columns: [
        { key: 'employeeCode', label: 'Code', type: 'code' },
        { key: 'fullName', label: 'Employee', subKey: 'email' },
        { key: 'departmentName', label: 'Department', subKey: 'designation' },
        { key: 'salary', label: 'Salary', type: 'currency' },
        { key: 'hireDate', label: 'Hire Date', type: 'date' },
        { key: 'status', label: 'Status', type: 'badge' }
      ],
      fields: [
        { key: 'employeeCode', label: 'Employee Code', type: 'text', required: true, placeholder: 'EMP-109' },
        { key: 'fullName', label: 'Full Name', type: 'text', required: true, placeholder: 'Aditi Rao' },
        { key: 'email', label: 'Email Address', type: 'email', required: true, placeholder: 'aditi@webosphere.local' },
        { key: 'phone', label: 'Phone Number', type: 'text', placeholder: '+91-9811100109' },
        { key: 'departmentId', label: 'Department', type: 'lookup', lookupEndpoint: 'departments', required: true },
        { key: 'designation', label: 'Designation', type: 'text', required: true, placeholder: 'Software Engineer' },
        { key: 'salary', label: 'Annual Salary (USD)', type: 'number', required: true, defaultValue: 65000 },
        { key: 'hireDate', label: 'Hire Date', type: 'date', required: true },
        { key: 'status', label: 'Status', type: 'select', required: true, defaultValue: 'Active', options: ['Active', 'On Leave', 'Inactive'], colSpan: 2 }
      ]
    },
    categories: {
      endpoint: 'categories',
      title: 'Categories',
      singular: 'Category',
      subtitle: 'Group products into structured inventory categories.',
      searchPlaceholder: 'Search categories by code, name, or description...',
      statusOptions: ['Active', 'Inactive'],
      stats: [
        { key: 'total', label: 'Total Categories', tone: 'primary' },
        { key: 'active', label: 'Active Categories', tone: 'success' },
        { key: 'highlight', label: 'Catalog Products', tone: 'warning' }
      ],
      columns: [
        { key: 'code', label: 'Code', type: 'code' },
        { key: 'name', label: 'Category Name' },
        { key: 'description', label: 'Description' },
        { key: 'status', label: 'Status', type: 'badge' },
        { key: 'createdAt', label: 'Created', type: 'datetime' }
      ],
      fields: [
        { key: 'code', label: 'Category Code', type: 'text', required: true, placeholder: 'ACC' },
        { key: 'name', label: 'Category Name', type: 'text', required: true, placeholder: 'Accessories' },
        { key: 'status', label: 'Status', type: 'select', required: true, defaultValue: 'Active', options: ['Active', 'Inactive'], colSpan: 2 },
        { key: 'description', label: 'Description', type: 'textarea', colSpan: 2, placeholder: 'Items included in this category...' }
      ]
    },
    suppliers: {
      endpoint: 'suppliers',
      title: 'Suppliers',
      singular: 'Supplier',
      subtitle: 'Track approved vendors, primary contacts, locations, and ratings.',
      searchPlaceholder: 'Search suppliers by company, contact, city, or country...',
      statusOptions: ['Active', 'Inactive'],
      stats: [
        { key: 'total', label: 'Total Suppliers', tone: 'primary' },
        { key: 'active', label: 'Active Vendors', tone: 'success' },
        { key: 'highlight', label: 'Top Rated (4.5+)', tone: 'warning' }
      ],
      columns: [
        { key: 'companyName', label: 'Company', subKey: 'contactPerson' },
        { key: 'email', label: 'Contact', subKey: 'phone' },
        { key: 'city', label: 'City', subKey: 'country' },
        { key: 'rating', label: 'Rating' },
        { key: 'status', label: 'Status', type: 'badge' }
      ],
      fields: [
        { key: 'companyName', label: 'Company Name', type: 'text', required: true, placeholder: 'TechNova Distribution' },
        { key: 'contactPerson', label: 'Contact Person', type: 'text', required: true, placeholder: 'Rajesh Kulkarni' },
        { key: 'email', label: 'Email Address', type: 'email', required: true, placeholder: 'vendor@example.com' },
        { key: 'phone', label: 'Phone Number', type: 'text', placeholder: '+91-22-40011001' },
        { key: 'city', label: 'City', type: 'text', placeholder: 'Mumbai' },
        { key: 'country', label: 'Country', type: 'text', placeholder: 'India' },
        { key: 'rating', label: 'Rating (1 - 5)', type: 'number', required: true, defaultValue: 4.5 },
        { key: 'status', label: 'Status', type: 'select', required: true, defaultValue: 'Active', options: ['Active', 'Inactive'] }
      ]
    },
    products: {
      endpoint: 'products',
      title: 'Products',
      singular: 'Product',
      subtitle: 'Manage SKUs, pricing, inventory levels, categories, and suppliers.',
      searchPlaceholder: 'Search products by SKU, name, category, or supplier...',
      statusOptions: ['Active', 'Low Stock', 'Out of Stock', 'Inactive'],
      stats: [
        { key: 'total', label: 'Total Products', tone: 'primary' },
        { key: 'active', label: 'Active SKUs', tone: 'success' },
        { key: 'highlight', label: 'Low Stock Alerts', tone: 'warning' }
      ],
      columns: [
        { key: 'sku', label: 'SKU', type: 'code' },
        { key: 'name', label: 'Product', subKey: 'categoryName' },
        { key: 'supplierName', label: 'Supplier' },
        { key: 'unitPrice', label: 'Unit Price', type: 'currency' },
        { key: 'stockQty', label: 'Stock' },
        { key: 'status', label: 'Status', type: 'badge' }
      ],
      fields: [
        { key: 'sku', label: 'SKU Code', type: 'text', required: true, placeholder: 'SKU-HW-1009' },
        { key: 'name', label: 'Product Name', type: 'text', required: true, placeholder: 'USB-C Thunderbolt Dock' },
        { key: 'categoryId', label: 'Category', type: 'lookup', lookupEndpoint: 'categories', required: true },
        { key: 'supplierId', label: 'Supplier', type: 'lookup', lookupEndpoint: 'suppliers', required: true },
        { key: 'unitPrice', label: 'Unit Price (USD)', type: 'number', required: true, defaultValue: 0 },
        { key: 'stockQty', label: 'Stock Quantity', type: 'number', required: true, defaultValue: 0 },
        { key: 'reorderLevel', label: 'Reorder Level', type: 'number', required: true, defaultValue: 10 },
        { key: 'status', label: 'Status', type: 'select', required: true, defaultValue: 'Active', options: ['Active', 'Low Stock', 'Out of Stock', 'Inactive'] },
        { key: 'description', label: 'Description', type: 'textarea', colSpan: 2, placeholder: 'Technical specs or notes...' }
      ]
    },
    customers: {
      endpoint: 'customers',
      title: 'Customers',
      singular: 'Customer',
      subtitle: 'Manage client accounts, contacts, segments, and billing addresses.',
      searchPlaceholder: 'Search customers by name, company, email, or city...',
      statusOptions: ['Active', 'Inactive'],
      stats: [
        { key: 'total', label: 'Total Customers', tone: 'primary' },
        { key: 'active', label: 'Active Clients', tone: 'success' },
        { key: 'highlight', label: 'Enterprise Accounts', tone: 'warning' }
      ],
      columns: [
        { key: 'fullName', label: 'Customer', subKey: 'company' },
        { key: 'email', label: 'Contact', subKey: 'phone' },
        { key: 'city', label: 'City' },
        { key: 'segment', label: 'Segment', type: 'badge' },
        { key: 'status', label: 'Status', type: 'badge' }
      ],
      fields: [
        { key: 'fullName', label: 'Full Name', type: 'text', required: true, placeholder: 'Ananya Rao' },
        { key: 'company', label: 'Company', type: 'text', placeholder: 'Orbit Fintech Pvt Ltd' },
        { key: 'email', label: 'Email Address', type: 'email', required: true, placeholder: 'client@example.com' },
        { key: 'phone', label: 'Phone Number', type: 'text', placeholder: '+91-9845011101' },
        { key: 'city', label: 'City', type: 'text', placeholder: 'Bengaluru' },
        { key: 'segment', label: 'Segment', type: 'select', required: true, defaultValue: 'Standard', options: ['Enterprise', 'Mid-Market', 'SMB', 'Standard'] },
        { key: 'status', label: 'Status', type: 'select', required: true, defaultValue: 'Active', options: ['Active', 'Inactive'] },
        { key: 'address', label: 'Address', type: 'textarea', colSpan: 2, placeholder: 'Street address, suite, postal code...' }
      ]
    },
    orders: {
      endpoint: 'orders',
      title: 'Orders',
      singular: 'Order',
      subtitle: 'Track customer sales orders, fulfillment stages, and payment status.',
      searchPlaceholder: 'Search orders by number, customer, or payment status...',
      statusOptions: ['New', 'Processing', 'Shipped', 'Delivered', 'Cancelled'],
      stats: [
        { key: 'total', label: 'Total Orders', tone: 'primary' },
        { key: 'active', label: 'In Pipeline', tone: 'warning' },
        { key: 'highlight', label: 'Delivered', tone: 'success' }
      ],
      columns: [
        { key: 'orderNumber', label: 'Order #', type: 'code' },
        { key: 'customerName', label: 'Customer' },
        { key: 'orderDate', label: 'Order Date', type: 'date' },
        { key: 'totalAmount', label: 'Amount', type: 'currency' },
        { key: 'paymentStatus', label: 'Payment', type: 'badge' },
        { key: 'status', label: 'Status', type: 'badge' }
      ],
      fields: [
        { key: 'orderNumber', label: 'Order Number', type: 'text', required: true, placeholder: 'ORD-2026-1007' },
        { key: 'customerId', label: 'Customer', type: 'lookup', lookupEndpoint: 'customers', required: true },
        { key: 'orderDate', label: 'Order Date', type: 'date', required: true },
        { key: 'totalAmount', label: 'Total Amount (USD)', type: 'number', required: true, defaultValue: 0 },
        { key: 'paymentStatus', label: 'Payment Status', type: 'select', required: true, defaultValue: 'Pending', options: ['Pending', 'Partial', 'Paid', 'Unpaid'] },
        { key: 'status', label: 'Order Status', type: 'select', required: true, defaultValue: 'Processing', options: ['New', 'Processing', 'Shipped', 'Delivered', 'Cancelled'] },
        { key: 'notes', label: 'Notes', type: 'textarea', colSpan: 2, placeholder: 'Delivery instructions or PO reference...' }
      ]
    },
    invoices: {
      endpoint: 'invoices',
      title: 'Invoices',
      singular: 'Invoice',
      subtitle: 'Issue and track customer invoices, due dates, tax amounts, and collections.',
      searchPlaceholder: 'Search invoices by number, order #, or customer...',
      statusOptions: ['Unpaid', 'Partial', 'Paid', 'Overdue'],
      stats: [
        { key: 'total', label: 'Total Invoices', tone: 'primary' },
        { key: 'active', label: 'Paid Invoices', tone: 'success' },
        { key: 'highlight', label: 'Overdue Alerts', tone: 'warning' }
      ],
      columns: [
        { key: 'invoiceNumber', label: 'Invoice #', type: 'code' },
        { key: 'orderNumber', label: 'Order #', type: 'code' },
        { key: 'customerName', label: 'Customer' },
        { key: 'dueDate', label: 'Due Date', type: 'date' },
        { key: 'amount', label: 'Amount', type: 'currency' },
        { key: 'status', label: 'Status', type: 'badge' }
      ],
      fields: [
        { key: 'invoiceNumber', label: 'Invoice Number', type: 'text', required: true, placeholder: 'INV-2026-5006' },
        { key: 'orderId', label: 'Order', type: 'lookup', lookupEndpoint: 'orders', required: true },
        { key: 'customerId', label: 'Customer', type: 'lookup', lookupEndpoint: 'customers', required: true },
        { key: 'issueDate', label: 'Issue Date', type: 'date', required: true },
        { key: 'dueDate', label: 'Due Date', type: 'date', required: true },
        { key: 'amount', label: 'Invoice Amount (USD)', type: 'number', required: true, defaultValue: 0 },
        { key: 'taxAmount', label: 'Tax Amount (USD)', type: 'number', required: true, defaultValue: 0 },
        { key: 'status', label: 'Status', type: 'select', required: true, defaultValue: 'Unpaid', options: ['Unpaid', 'Partial', 'Paid', 'Overdue'] },
        { key: 'notes', label: 'Notes', type: 'textarea', colSpan: 2, placeholder: 'Payment terms or wire reference...' }
      ]
    },
    tickets: {
      endpoint: 'tickets',
      title: 'Support Tickets',
      singular: 'Ticket',
      subtitle: 'Track customer issues, assign engineers, prioritize SLAs, and resolve requests.',
      searchPlaceholder: 'Search tickets by code, subject, customer, or assignee...',
      statusOptions: ['Open', 'In Progress', 'Resolved', 'Closed'],
      stats: [
        { key: 'total', label: 'Total Tickets', tone: 'primary' },
        { key: 'active', label: 'Open / Active', tone: 'warning' },
        { key: 'highlight', label: 'High Priority Open', tone: 'success' }
      ],
      columns: [
        { key: 'ticketCode', label: 'Code', type: 'code' },
        { key: 'subject', label: 'Subject', subKey: 'category' },
        { key: 'customerName', label: 'Customer' },
        { key: 'employeeName', label: 'Assignee' },
        { key: 'priority', label: 'Priority', type: 'badge' },
        { key: 'status', label: 'Status', type: 'badge' }
      ],
      fields: [
        { key: 'ticketCode', label: 'Ticket Code', type: 'text', required: true, placeholder: 'TKT-4007' },
        { key: 'subject', label: 'Subject', type: 'text', required: true, placeholder: 'Short issue summary' },
        { key: 'customerId', label: 'Customer', type: 'lookup', lookupEndpoint: 'customers', required: true },
        { key: 'employeeId', label: 'Assigned Employee', type: 'lookup', lookupEndpoint: 'employees', required: false },
        { key: 'category', label: 'Category', type: 'select', required: true, defaultValue: 'Technical', options: ['Technical', 'Billing', 'Sales', 'Logistics', 'Account', 'General'] },
        { key: 'priority', label: 'Priority', type: 'select', required: true, defaultValue: 'Medium', options: ['Low', 'Medium', 'High'] },
        { key: 'status', label: 'Status', type: 'select', required: true, defaultValue: 'Open', options: ['Open', 'In Progress', 'Resolved', 'Closed'], colSpan: 2 },
        { key: 'description', label: 'Description', type: 'textarea', colSpan: 2, placeholder: 'Detailed description of the issue...' }
      ]
    }
  };
})(window);
