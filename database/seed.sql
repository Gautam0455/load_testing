-- ============================================================================
-- Webosphere Business Operations Suite - Sample Seed Data (SQL Server)
-- Run schema.sql first, then run seed.sql in SSMS.
-- Default Admin Login: admin@coreops.local / Admin@123
-- ============================================================================

USE [load_testing];
GO

-- ----------------------------------------------------------------------------
-- 1. Users (all seeded users share password: Admin@123)
-- ----------------------------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM dbo.users WHERE email = N'admin@coreops.local')
    INSERT INTO dbo.users (full_name, email, password_hash, role, phone, status)
    VALUES (N'Aarav Mehta', N'admin@coreops.local', N'100000.Q29yZU9wc1NlZWRTYWx0MDE=.Cf2sEZ4g+z3sIWFgwEoHLRQomK8l9AFJxRKd147jeAY=', N'Admin', N'+91-9820010001', N'Active');

IF NOT EXISTS (SELECT 1 FROM dbo.users WHERE email = N'priya@coreops.local')
    INSERT INTO dbo.users (full_name, email, password_hash, role, phone, status)
    VALUES (N'Priya Sharma', N'priya@coreops.local', N'100000.Q29yZU9wc1NlZWRTYWx0MDE=.Cf2sEZ4g+z3sIWFgwEoHLRQomK8l9AFJxRKd147jeAY=', N'Manager', N'+91-9820010002', N'Active');

IF NOT EXISTS (SELECT 1 FROM dbo.users WHERE email = N'rohan@coreops.local')
    INSERT INTO dbo.users (full_name, email, password_hash, role, phone, status)
    VALUES (N'Rohan Desai', N'rohan@coreops.local', N'100000.Q29yZU9wc1NlZWRTYWx0MDE=.Cf2sEZ4g+z3sIWFgwEoHLRQomK8l9AFJxRKd147jeAY=', N'Staff', N'+91-9820010003', N'Active');

IF NOT EXISTS (SELECT 1 FROM dbo.users WHERE email = N'neha@coreops.local')
    INSERT INTO dbo.users (full_name, email, password_hash, role, phone, status)
    VALUES (N'Neha Kapoor', N'neha@coreops.local', N'100000.Q29yZU9wc1NlZWRTYWx0MDE=.Cf2sEZ4g+z3sIWFgwEoHLRQomK8l9AFJxRKd147jeAY=', N'Manager', N'+91-9820010004', N'Active');

IF NOT EXISTS (SELECT 1 FROM dbo.users WHERE email = N'vikram@coreops.local')
    INSERT INTO dbo.users (full_name, email, password_hash, role, phone, status)
    VALUES (N'Vikram Patel', N'vikram@coreops.local', N'100000.Q29yZU9wc1NlZWRTYWx0MDE=.Cf2sEZ4g+z3sIWFgwEoHLRQomK8l9AFJxRKd147jeAY=', N'Staff', N'+91-9820010005', N'Inactive');
GO

-- ----------------------------------------------------------------------------
-- 2. Departments
-- ----------------------------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM dbo.departments WHERE code = N'ENG')
    INSERT INTO dbo.departments (code, name, head_name, location, budget, status, description)
    VALUES (N'ENG', N'Engineering', N'Aarav Mehta', N'Bengaluru - Tower A', 1850000.00, N'Active', N'Product engineering, cloud infrastructure, and QA');

IF NOT EXISTS (SELECT 1 FROM dbo.departments WHERE code = N'SLS')
    INSERT INTO dbo.departments (code, name, head_name, location, budget, status, description)
    VALUES (N'SLS', N'Sales & Growth', N'Priya Sharma', N'Mumbai - BKC', 920000.00, N'Active', N'Enterprise sales, partnerships, and revenue ops');

IF NOT EXISTS (SELECT 1 FROM dbo.departments WHERE code = N'OPS')
    INSERT INTO dbo.departments (code, name, head_name, location, budget, status, description)
    VALUES (N'OPS', N'Operations', N'Neha Kapoor', N'Pune - Hinjewadi', 640000.00, N'Active', N'Supply chain, procurement, and fulfillment');

IF NOT EXISTS (SELECT 1 FROM dbo.departments WHERE code = N'FIN')
    INSERT INTO dbo.departments (code, name, head_name, location, budget, status, description)
    VALUES (N'FIN', N'Finance & Legal', N'Karan Joshi', N'Mumbai - Nariman Pt', 480000.00, N'Active', N'Accounting, billing, compliance, and audit');

IF NOT EXISTS (SELECT 1 FROM dbo.departments WHERE code = N'SUP')
    INSERT INTO dbo.departments (code, name, head_name, location, budget, status, description)
    VALUES (N'SUP', N'Customer Success', N'Sneha Iyer', N'Hyderabad - HITEC', 560000.00, N'Active', N'Onboarding, technical support, and retention');

IF NOT EXISTS (SELECT 1 FROM dbo.departments WHERE code = N'MKT')
    INSERT INTO dbo.departments (code, name, head_name, location, budget, status, description)
    VALUES (N'MKT', N'Marketing', N'Divya Nair', N'Delhi NCR - Gurugram', 410000.00, N'Active', N'Brand, demand generation, and content');
GO

-- ----------------------------------------------------------------------------
-- 3. Employees
-- ----------------------------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM dbo.employees WHERE employee_code = N'EMP-101')
    INSERT INTO dbo.employees (employee_code, full_name, email, phone, department_id, designation, salary, hire_date, status)
    VALUES (N'EMP-101', N'Aarav Mehta', N'aarav.mehta@coreops.local', N'+91-9811100101', (SELECT id FROM dbo.departments WHERE code = N'ENG'), N'VP of Engineering', 145000.00, '2021-03-15', N'Active');

IF NOT EXISTS (SELECT 1 FROM dbo.employees WHERE employee_code = N'EMP-102')
    INSERT INTO dbo.employees (employee_code, full_name, email, phone, department_id, designation, salary, hire_date, status)
    VALUES (N'EMP-102', N'Priya Sharma', N'priya.sharma@coreops.local', N'+91-9811100102', (SELECT id FROM dbo.departments WHERE code = N'SLS'), N'Sales Director', 122000.00, '2021-07-01', N'Active');

IF NOT EXISTS (SELECT 1 FROM dbo.employees WHERE employee_code = N'EMP-103')
    INSERT INTO dbo.employees (employee_code, full_name, email, phone, department_id, designation, salary, hire_date, status)
    VALUES (N'EMP-103', N'Rohan Desai', N'rohan.desai@coreops.local', N'+91-9811100103', (SELECT id FROM dbo.departments WHERE code = N'ENG'), N'Senior .NET Engineer', 98000.00, '2022-01-10', N'Active');

IF NOT EXISTS (SELECT 1 FROM dbo.employees WHERE employee_code = N'EMP-104')
    INSERT INTO dbo.employees (employee_code, full_name, email, phone, department_id, designation, salary, hire_date, status)
    VALUES (N'EMP-104', N'Neha Kapoor', N'neha.kapoor@coreops.local', N'+91-9811100104', (SELECT id FROM dbo.departments WHERE code = N'OPS'), N'Operations Manager', 105000.00, '2022-05-20', N'Active');

IF NOT EXISTS (SELECT 1 FROM dbo.employees WHERE employee_code = N'EMP-105')
    INSERT INTO dbo.employees (employee_code, full_name, email, phone, department_id, designation, salary, hire_date, status)
    VALUES (N'EMP-105', N'Karan Joshi', N'karan.joshi@coreops.local', N'+91-9811100105', (SELECT id FROM dbo.departments WHERE code = N'FIN'), N'Finance Controller', 110000.00, '2020-11-12', N'Active');

IF NOT EXISTS (SELECT 1 FROM dbo.employees WHERE employee_code = N'EMP-106')
    INSERT INTO dbo.employees (employee_code, full_name, email, phone, department_id, designation, salary, hire_date, status)
    VALUES (N'EMP-106', N'Sneha Iyer', N'sneha.iyer@coreops.local', N'+91-9811100106', (SELECT id FROM dbo.departments WHERE code = N'SUP'), N'Support Lead', 84000.00, '2023-02-01', N'Active');

IF NOT EXISTS (SELECT 1 FROM dbo.employees WHERE employee_code = N'EMP-107')
    INSERT INTO dbo.employees (employee_code, full_name, email, phone, department_id, designation, salary, hire_date, status)
    VALUES (N'EMP-107', N'Arjun Verma', N'arjun.verma@coreops.local', N'+91-9811100107', (SELECT id FROM dbo.departments WHERE code = N'SUP'), N'Technical Support Eng.', 68000.00, '2023-08-14', N'Active');

IF NOT EXISTS (SELECT 1 FROM dbo.employees WHERE employee_code = N'EMP-108')
    INSERT INTO dbo.employees (employee_code, full_name, email, phone, department_id, designation, salary, hire_date, status)
    VALUES (N'EMP-108', N'Divya Nair', N'divya.nair@coreops.local', N'+91-9811100108', (SELECT id FROM dbo.departments WHERE code = N'MKT'), N'Marketing Manager', 92000.00, '2022-09-05', N'Active');
GO

-- ----------------------------------------------------------------------------
-- 4. Categories
-- ----------------------------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM dbo.categories WHERE code = N'HW')
    INSERT INTO dbo.categories (code, name, description, status)
    VALUES (N'HW', N'Hardware & Devices', N'Enterprise laptops, monitors, docking stations, and peripherals', N'Active');

IF NOT EXISTS (SELECT 1 FROM dbo.categories WHERE code = N'NET')
    INSERT INTO dbo.categories (code, name, description, status)
    VALUES (N'NET', N'Networking', N'Switches, enterprise routers, firewalls, and access points', N'Active');

IF NOT EXISTS (SELECT 1 FROM dbo.categories WHERE code = N'SW')
    INSERT INTO dbo.categories (code, name, description, status)
    VALUES (N'SW', N'Software Licenses', N'Annual SaaS seats, developer tools, and security suites', N'Active');

IF NOT EXISTS (SELECT 1 FROM dbo.categories WHERE code = N'CLD')
    INSERT INTO dbo.categories (code, name, description, status)
    VALUES (N'CLD', N'Cloud Infrastructure', N'Compute credits, managed databases, and backup storage', N'Active');

IF NOT EXISTS (SELECT 1 FROM dbo.categories WHERE code = N'OFC')
    INSERT INTO dbo.categories (code, name, description, status)
    VALUES (N'OFC', N'Office Equipment', N'Ergonomic furniture, conferencing gear, and printers', N'Active');

IF NOT EXISTS (SELECT 1 FROM dbo.categories WHERE code = N'SEC')
    INSERT INTO dbo.categories (code, name, description, status)
    VALUES (N'SEC', N'Security Systems', N'Hardware keys, biometric readers, and CCTV appliances', N'Active');
GO

-- ----------------------------------------------------------------------------
-- 5. Suppliers
-- ----------------------------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM dbo.suppliers WHERE email = N'rajesh@technova.example')
    INSERT INTO dbo.suppliers (company_name, contact_person, email, phone, city, country, rating, status)
    VALUES (N'TechNova Distribution', N'Rajesh Kulkarni', N'rajesh@technova.example', N'+91-22-40011001', N'Mumbai', N'India', 4.8, N'Active');

IF NOT EXISTS (SELECT 1 FROM dbo.suppliers WHERE email = N'meera@apexnet.example')
    INSERT INTO dbo.suppliers (company_name, contact_person, email, phone, city, country, rating, status)
    VALUES (N'Apex NetSystems', N'Meera Krishnan', N'meera@apexnet.example', N'+91-80-40022002', N'Bengaluru', N'India', 4.6, N'Active');

IF NOT EXISTS (SELECT 1 FROM dbo.suppliers WHERE email = N'daniel@cloudbridge.example')
    INSERT INTO dbo.suppliers (company_name, contact_person, email, phone, city, country, rating, status)
    VALUES (N'CloudBridge Partners', N'Daniel Brooks', N'daniel@cloudbridge.example', N'+1-415-555-0148', N'San Jose', N'USA', 4.9, N'Active');

IF NOT EXISTS (SELECT 1 FROM dbo.suppliers WHERE email = N'hannah@nordicoffice.example')
    INSERT INTO dbo.suppliers (company_name, contact_person, email, phone, city, country, rating, status)
    VALUES (N'Nordic Office Solutions', N'Hannah Lind', N'hannah@nordicoffice.example', N'+46-8-555-0192', N'Stockholm', N'Sweden', 4.3, N'Active');

IF NOT EXISTS (SELECT 1 FROM dbo.suppliers WHERE email = N'sameer@shieldcore.example')
    INSERT INTO dbo.suppliers (company_name, contact_person, email, phone, city, country, rating, status)
    VALUES (N'ShieldCore Hardware', N'Sameer Khan', N'sameer@shieldcore.example', N'+91-40-40055005', N'Hyderabad', N'India', 4.5, N'Active');
GO

-- ----------------------------------------------------------------------------
-- 6. Products
-- ----------------------------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM dbo.products WHERE sku = N'SKU-HW-1001')
    INSERT INTO dbo.products (sku, name, category_id, supplier_id, unit_price, stock_qty, reorder_level, status, description)
    VALUES (N'SKU-HW-1001', N'ProBook Ultra 15 Laptop', (SELECT id FROM dbo.categories WHERE code = N'HW'), (SELECT id FROM dbo.suppliers WHERE email = N'rajesh@technova.example'), 1249.00, 42, 10, N'Active', N'15-inch i7 workstation laptop with 32GB RAM');

IF NOT EXISTS (SELECT 1 FROM dbo.products WHERE sku = N'SKU-HW-1002')
    INSERT INTO dbo.products (sku, name, category_id, supplier_id, unit_price, stock_qty, reorder_level, status, description)
    VALUES (N'SKU-HW-1002', N'VisionWide 34" Curved Monitor', (SELECT id FROM dbo.categories WHERE code = N'HW'), (SELECT id FROM dbo.suppliers WHERE email = N'rajesh@technova.example'), 549.00, 28, 8, N'Active', N'UWQHD IPS monitor with USB-C 90W PD');

IF NOT EXISTS (SELECT 1 FROM dbo.products WHERE sku = N'SKU-NET-2001')
    INSERT INTO dbo.products (sku, name, category_id, supplier_id, unit_price, stock_qty, reorder_level, status, description)
    VALUES (N'SKU-NET-2001', N'EdgeSwitch 48-Port PoE+', (SELECT id FROM dbo.categories WHERE code = N'NET'), (SELECT id FROM dbo.suppliers WHERE email = N'meera@apexnet.example'), 890.00, 15, 5, N'Active', N'Layer-3 managed gigabit switch');

IF NOT EXISTS (SELECT 1 FROM dbo.products WHERE sku = N'SKU-NET-2002')
    INSERT INTO dbo.products (sku, name, category_id, supplier_id, unit_price, stock_qty, reorder_level, status, description)
    VALUES (N'SKU-NET-2002', N'WaveAir 6E Access Point', (SELECT id FROM dbo.categories WHERE code = N'NET'), (SELECT id FROM dbo.suppliers WHERE email = N'meera@apexnet.example'), 249.00, 60, 15, N'Active', N'Ceiling-mount Wi-Fi 6E enterprise AP');

IF NOT EXISTS (SELECT 1 FROM dbo.products WHERE sku = N'SKU-SW-3001')
    INSERT INTO dbo.products (sku, name, category_id, supplier_id, unit_price, stock_qty, reorder_level, status, description)
    VALUES (N'SKU-SW-3001', N'CoreShield EDR (Annual Seat)', (SELECT id FROM dbo.categories WHERE code = N'SW'), (SELECT id FROM dbo.suppliers WHERE email = N'daniel@cloudbridge.example'), 89.00, 250, 50, N'Active', N'Endpoint detection and response license');

IF NOT EXISTS (SELECT 1 FROM dbo.products WHERE sku = N'SKU-CLD-4001')
    INSERT INTO dbo.products (sku, name, category_id, supplier_id, unit_price, stock_qty, reorder_level, status, description)
    VALUES (N'SKU-CLD-4001', N'CloudVault Backup 10TB Pack', (SELECT id FROM dbo.categories WHERE code = N'CLD'), (SELECT id FROM dbo.suppliers WHERE email = N'daniel@cloudbridge.example'), 420.00, 100, 20, N'Active', N'Immutable geo-redundant cloud backup');

IF NOT EXISTS (SELECT 1 FROM dbo.products WHERE sku = N'SKU-OFC-5001')
    INSERT INTO dbo.products (sku, name, category_id, supplier_id, unit_price, stock_qty, reorder_level, status, description)
    VALUES (N'SKU-OFC-5001', N'ErgoMesh Executive Chair', (SELECT id FROM dbo.categories WHERE code = N'OFC'), (SELECT id FROM dbo.suppliers WHERE email = N'hannah@nordicoffice.example'), 380.00, 19, 6, N'Active', N'Adjustable lumbar ergonomic mesh seating');

IF NOT EXISTS (SELECT 1 FROM dbo.products WHERE sku = N'SKU-SEC-6001')
    INSERT INTO dbo.products (sku, name, category_id, supplier_id, unit_price, stock_qty, reorder_level, status, description)
    VALUES (N'SKU-SEC-6001', N'BioGate Smart Access Reader', (SELECT id FROM dbo.categories WHERE code = N'SEC'), (SELECT id FROM dbo.suppliers WHERE email = N'sameer@shieldcore.example'), 310.00, 4, 6, N'Low Stock', N'Fingerprint and NFC door access controller');
GO

-- ----------------------------------------------------------------------------
-- 7. Customers
-- ----------------------------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM dbo.customers WHERE email = N'ananya@orbitfintech.example')
    INSERT INTO dbo.customers (full_name, company, email, phone, city, address, segment, status)
    VALUES (N'Ananya Rao', N'Orbit Fintech Pvt Ltd', N'ananya@orbitfintech.example', N'+91-9845011101', N'Bengaluru', N'12 MG Road, Indiranagar', N'Enterprise', N'Active');

IF NOT EXISTS (SELECT 1 FROM dbo.customers WHERE email = N'siddharth@bluepeak.example')
    INSERT INTO dbo.customers (full_name, company, email, phone, city, address, segment, status)
    VALUES (N'Siddharth Jain', N'BluePeak Logistics', N'siddharth@bluepeak.example', N'+91-9820122202', N'Mumbai', N'404 Lotus Corporate Park', N'Enterprise', N'Active');

IF NOT EXISTS (SELECT 1 FROM dbo.customers WHERE email = N'kavita@brighthealth.example')
    INSERT INTO dbo.customers (full_name, company, email, phone, city, address, segment, status)
    VALUES (N'Kavita Malhotra', N'BrightHealth Clinics', N'kavita@brighthealth.example', N'+91-9811033303', N'New Delhi', N'88 Nehru Place Commercial Hub', N'Mid-Market', N'Active');

IF NOT EXISTS (SELECT 1 FROM dbo.customers WHERE email = N'nikhil@coastalretail.example')
    INSERT INTO dbo.customers (full_name, company, email, phone, city, address, segment, status)
    VALUES (N'Nikhil Menon', N'Coastal Retail Group', N'nikhil@coastalretail.example', N'+91-9840044404', N'Chennai', N'21 Anna Salai, Teynampet', N'Mid-Market', N'Active');

IF NOT EXISTS (SELECT 1 FROM dbo.customers WHERE email = N'farah@pixelcraft.example')
    INSERT INTO dbo.customers (full_name, company, email, phone, city, address, segment, status)
    VALUES (N'Farah Qureshi', N'PixelCraft Studio', N'farah@pixelcraft.example', N'+91-9765055505', N'Pune', N'14 Koregaon Park Annexe', N'SMB', N'Active');

IF NOT EXISTS (SELECT 1 FROM dbo.customers WHERE email = N'gaurav@metrobuild.example')
    INSERT INTO dbo.customers (full_name, company, email, phone, city, address, segment, status)
    VALUES (N'Gaurav Bansal', N'MetroBuild Infra', N'gaurav@metrobuild.example', N'+91-9810066606', N'Noida', N'Sector 62 Tech Boulevard', N'Standard', N'Inactive');
GO

-- ----------------------------------------------------------------------------
-- 8. Orders
-- ----------------------------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM dbo.orders WHERE order_number = N'ORD-2026-1001')
    INSERT INTO dbo.orders (order_number, customer_id, order_date, total_amount, payment_status, status, notes)
    VALUES (N'ORD-2026-1001', (SELECT id FROM dbo.customers WHERE email = N'ananya@orbitfintech.example'), '2026-11-05', 14850.00, N'Paid', N'Delivered', N'Q4 laptop refresh batch');

IF NOT EXISTS (SELECT 1 FROM dbo.orders WHERE order_number = N'ORD-2026-1002')
    INSERT INTO dbo.orders (order_number, customer_id, order_date, total_amount, payment_status, status, notes)
    VALUES (N'ORD-2026-1002', (SELECT id FROM dbo.customers WHERE email = N'siddharth@bluepeak.example'), '2026-11-18', 8920.00, N'Paid', N'Shipped', N'Warehouse networking kit');

IF NOT EXISTS (SELECT 1 FROM dbo.orders WHERE order_number = N'ORD-2026-1003')
    INSERT INTO dbo.orders (order_number, customer_id, order_date, total_amount, payment_status, status, notes)
    VALUES (N'ORD-2026-1003', (SELECT id FROM dbo.customers WHERE email = N'kavita@brighthealth.example'), '2026-12-01', 4650.00, N'Pending', N'Processing', N'Clinic workstation monitors');

IF NOT EXISTS (SELECT 1 FROM dbo.orders WHERE order_number = N'ORD-2026-1004')
    INSERT INTO dbo.orders (order_number, customer_id, order_date, total_amount, payment_status, status, notes)
    VALUES (N'ORD-2026-1004', (SELECT id FROM dbo.customers WHERE email = N'nikhil@coastalretail.example'), '2026-12-08', 7120.00, N'Partial', N'Processing', N'Annual security licenses');

IF NOT EXISTS (SELECT 1 FROM dbo.orders WHERE order_number = N'ORD-2026-1005')
    INSERT INTO dbo.orders (order_number, customer_id, order_date, total_amount, payment_status, status, notes)
    VALUES (N'ORD-2026-1005', (SELECT id FROM dbo.customers WHERE email = N'farah@pixelcraft.example'), '2026-12-14', 2280.00, N'Pending', N'New', N'Studio chairs and docking gear');

IF NOT EXISTS (SELECT 1 FROM dbo.orders WHERE order_number = N'ORD-2026-1006')
    INSERT INTO dbo.orders (order_number, customer_id, order_date, total_amount, payment_status, status, notes)
    VALUES (N'ORD-2026-1006', (SELECT id FROM dbo.customers WHERE email = N'ananya@orbitfintech.example'), '2026-12-20', 5400.00, N'Unpaid', N'Cancelled', N'Duplicate PO cancelled by client');
GO

-- ----------------------------------------------------------------------------
-- 9. Invoices
-- ----------------------------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM dbo.invoices WHERE invoice_number = N'INV-2026-5001')
    INSERT INTO dbo.invoices (invoice_number, order_id, customer_id, issue_date, due_date, amount, tax_amount, status, notes)
    VALUES (N'INV-2026-5001', (SELECT id FROM dbo.orders WHERE order_number = N'ORD-2026-1001'), (SELECT id FROM dbo.customers WHERE email = N'ananya@orbitfintech.example'), '2026-11-05', '2026-12-05', 14850.00, 2673.00, N'Paid', N'Settled via NEFT wire');

IF NOT EXISTS (SELECT 1 FROM dbo.invoices WHERE invoice_number = N'INV-2026-5002')
    INSERT INTO dbo.invoices (invoice_number, order_id, customer_id, issue_date, due_date, amount, tax_amount, status, notes)
    VALUES (N'INV-2026-5002', (SELECT id FROM dbo.orders WHERE order_number = N'ORD-2026-1002'), (SELECT id FROM dbo.customers WHERE email = N'siddharth@bluepeak.example'), '2026-11-18', '2026-12-18', 8920.00, 1605.60, N'Paid', N'Auto-debit confirmed');

IF NOT EXISTS (SELECT 1 FROM dbo.invoices WHERE invoice_number = N'INV-2026-5003')
    INSERT INTO dbo.invoices (invoice_number, order_id, customer_id, issue_date, due_date, amount, tax_amount, status, notes)
    VALUES (N'INV-2026-5003', (SELECT id FROM dbo.orders WHERE order_number = N'ORD-2026-1003'), (SELECT id FROM dbo.customers WHERE email = N'kavita@brighthealth.example'), '2026-12-01', '2026-12-31', 4650.00, 837.00, N'Unpaid', N'Net-30 billing terms');

IF NOT EXISTS (SELECT 1 FROM dbo.invoices WHERE invoice_number = N'INV-2026-5004')
    INSERT INTO dbo.invoices (invoice_number, order_id, customer_id, issue_date, due_date, amount, tax_amount, status, notes)
    VALUES (N'INV-2026-5004', (SELECT id FROM dbo.orders WHERE order_number = N'ORD-2026-1004'), (SELECT id FROM dbo.customers WHERE email = N'nikhil@coastalretail.example'), '2026-12-08', '2027-01-07', 7120.00, 1281.60, N'Partial', N'50% advance received');

IF NOT EXISTS (SELECT 1 FROM dbo.invoices WHERE invoice_number = N'INV-2026-5005')
    INSERT INTO dbo.invoices (invoice_number, order_id, customer_id, issue_date, due_date, amount, tax_amount, status, notes)
    VALUES (N'INV-2026-5005', (SELECT id FROM dbo.orders WHERE order_number = N'ORD-2026-1005'), (SELECT id FROM dbo.customers WHERE email = N'farah@pixelcraft.example'), '2026-11-20', '2026-12-10', 2280.00, 410.40, N'Overdue', N'Reminder email sent');
GO

-- ----------------------------------------------------------------------------
-- 10. Support Tickets
-- ----------------------------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM dbo.tickets WHERE ticket_code = N'TKT-4001')
    INSERT INTO dbo.tickets (ticket_code, customer_id, employee_id, subject, category, priority, status, description)
    VALUES (N'TKT-4001', (SELECT id FROM dbo.customers WHERE email = N'ananya@orbitfintech.example'), (SELECT id FROM dbo.employees WHERE employee_code = N'EMP-106'), N'SSO login failing on new laptops', N'Technical', N'High', N'In Progress', N'Two laptops report SAML redirect loop after BIOS update.');

IF NOT EXISTS (SELECT 1 FROM dbo.tickets WHERE ticket_code = N'TKT-4002')
    INSERT INTO dbo.tickets (ticket_code, customer_id, employee_id, subject, category, priority, status, description)
    VALUES (N'TKT-4002', (SELECT id FROM dbo.customers WHERE email = N'siddharth@bluepeak.example'), (SELECT id FROM dbo.employees WHERE employee_code = N'EMP-107'), N'PoE switch firmware upgrade guidance', N'Technical', N'Medium', N'Open', N'Requesting recommended maintenance window and rollback steps.');

IF NOT EXISTS (SELECT 1 FROM dbo.tickets WHERE ticket_code = N'TKT-4003')
    INSERT INTO dbo.tickets (ticket_code, customer_id, employee_id, subject, category, priority, status, description)
    VALUES (N'TKT-4003', (SELECT id FROM dbo.customers WHERE email = N'kavita@brighthealth.example'), (SELECT id FROM dbo.employees WHERE employee_code = N'EMP-105'), N'Update GSTIN on INV-2026-5003', N'Billing', N'Low', N'Resolved', N'Corrected billing entity name and re-sent PDF invoice.');

IF NOT EXISTS (SELECT 1 FROM dbo.tickets WHERE ticket_code = N'TKT-4004')
    INSERT INTO dbo.tickets (ticket_code, customer_id, employee_id, subject, category, priority, status, description)
    VALUES (N'TKT-4004', (SELECT id FROM dbo.customers WHERE email = N'nikhil@coastalretail.example'), (SELECT id FROM dbo.employees WHERE employee_code = N'EMP-106'), N'Add 20 extra CoreShield EDR seats', N'Sales', N'Medium', N'Open', N'Expansion order requested ahead of January store rollout.');

IF NOT EXISTS (SELECT 1 FROM dbo.tickets WHERE ticket_code = N'TKT-4005')
    INSERT INTO dbo.tickets (ticket_code, customer_id, employee_id, subject, category, priority, status, description)
    VALUES (N'TKT-4005', (SELECT id FROM dbo.customers WHERE email = N'farah@pixelcraft.example'), (SELECT id FROM dbo.employees WHERE employee_code = N'EMP-107'), N'Delayed delivery of executive chairs', N'Logistics', N'High', N'Open', N'Carrier tracking has not updated in 48 hours.');

IF NOT EXISTS (SELECT 1 FROM dbo.tickets WHERE ticket_code = N'TKT-4006')
    INSERT INTO dbo.tickets (ticket_code, customer_id, employee_id, subject, category, priority, status, description)
    VALUES (N'TKT-4006', (SELECT id FROM dbo.customers WHERE email = N'gaurav@metrobuild.example'), (SELECT id FROM dbo.employees WHERE employee_code = N'EMP-106'), N'Reactivate suspended customer account', N'Account', N'Low', N'Closed', N'Confirmed contract renewal and account restored.');
GO

-- ----------------------------------------------------------------------------
-- 11. Sample Integration Logs (Mock Third-Party API History)
-- ----------------------------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM dbo.integration_logs WHERE reference_code = N'INV-2026-5001' AND operation = N'payment-verify')
    INSERT INTO dbo.integration_logs (provider, operation, reference_code, request_payload, response_payload, status_code, latency_ms, status, created_by)
    VALUES (N'WebospherePay Gateway', N'payment-verify', N'INV-2026-5001', N'{"reference":"INV-2026-5001","amount":14850.00}', N'{"verified":true,"settlementStatus":"Settled","gatewayRef":"PG-SEED-5001"}', 200, 84, N'Success', (SELECT id FROM dbo.users WHERE email = N'admin@coreops.local'));

IF NOT EXISTS (SELECT 1 FROM dbo.integration_logs WHERE reference_code = N'ORD-2026-1002' AND operation = N'shipping-track')
    INSERT INTO dbo.integration_logs (provider, operation, reference_code, request_payload, response_payload, status_code, latency_ms, status, created_by)
    VALUES (N'SwiftShip Express API', N'shipping-track', N'ORD-2026-1002', N'{"orderNumber":"ORD-2026-1002"}', N'{"carrier":"SwiftShip Express","trackingId":"SSX-1002-IN","checkpoint":"Mumbai Hub - In Transit"}', 200, 62, N'Success', (SELECT id FROM dbo.users WHERE email = N'admin@coreops.local'));
GO
