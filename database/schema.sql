-- ============================================================================
-- Webosphere Business Operations Suite - SQL Server Database Schema
-- Compatible with SQL Server 2016+ / SQL Server Express
-- Run this file in SQL Server Management Studio (SSMS).
-- ============================================================================

IF DB_ID(N'load_testing') IS NULL
BEGIN
    CREATE DATABASE [load_testing];
END
GO

USE [load_testing];
GO

-- ----------------------------------------------------------------------------
-- 1. Users (Auth + User Management CRUD)
-- ----------------------------------------------------------------------------
IF OBJECT_ID(N'dbo.users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.users (
        id            INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        full_name     NVARCHAR(120) NOT NULL,
        email         NVARCHAR(150) NOT NULL,
        password_hash NVARCHAR(255) NOT NULL,
        role          NVARCHAR(30)  NOT NULL CONSTRAINT DF_users_role DEFAULT N'Staff',
        phone         NVARCHAR(30)  NULL,
        status        NVARCHAR(20)  NOT NULL CONSTRAINT DF_users_status DEFAULT N'Active',
        created_at    DATETIME2     NOT NULL CONSTRAINT DF_users_created_at DEFAULT SYSUTCDATETIME(),
        updated_at    DATETIME2     NOT NULL CONSTRAINT DF_users_updated_at DEFAULT SYSUTCDATETIME(),
        CONSTRAINT uq_users_email UNIQUE (email)
    );
    CREATE INDEX idx_users_status ON dbo.users (status);
    CREATE INDEX idx_users_role ON dbo.users (role);
END
GO

-- ----------------------------------------------------------------------------
-- 2. Departments
-- ----------------------------------------------------------------------------
IF OBJECT_ID(N'dbo.departments', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.departments (
        id          INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        code        NVARCHAR(20)   NOT NULL,
        name        NVARCHAR(120)  NOT NULL,
        head_name   NVARCHAR(120)  NULL,
        location    NVARCHAR(120)  NULL,
        budget      DECIMAL(14,2)  NOT NULL CONSTRAINT DF_departments_budget DEFAULT 0.00,
        status      NVARCHAR(20)   NOT NULL CONSTRAINT DF_departments_status DEFAULT N'Active',
        description NVARCHAR(500)  NULL,
        created_at  DATETIME2      NOT NULL CONSTRAINT DF_departments_created_at DEFAULT SYSUTCDATETIME(),
        updated_at  DATETIME2      NOT NULL CONSTRAINT DF_departments_updated_at DEFAULT SYSUTCDATETIME(),
        CONSTRAINT uq_departments_code UNIQUE (code)
    );
    CREATE INDEX idx_departments_status ON dbo.departments (status);
END
GO

-- ----------------------------------------------------------------------------
-- 3. Employees
-- ----------------------------------------------------------------------------
IF OBJECT_ID(N'dbo.employees', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.employees (
        id            INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        employee_code NVARCHAR(30)   NOT NULL,
        full_name     NVARCHAR(120)  NOT NULL,
        email         NVARCHAR(150)  NOT NULL,
        phone         NVARCHAR(30)   NULL,
        department_id INT            NOT NULL,
        designation   NVARCHAR(100)  NOT NULL,
        salary        DECIMAL(12,2)  NOT NULL CONSTRAINT DF_employees_salary DEFAULT 0.00,
        hire_date     DATE           NOT NULL,
        status        NVARCHAR(20)   NOT NULL CONSTRAINT DF_employees_status DEFAULT N'Active',
        created_at    DATETIME2      NOT NULL CONSTRAINT DF_employees_created_at DEFAULT SYSUTCDATETIME(),
        updated_at    DATETIME2      NOT NULL CONSTRAINT DF_employees_updated_at DEFAULT SYSUTCDATETIME(),
        CONSTRAINT uq_employees_code UNIQUE (employee_code),
        CONSTRAINT uq_employees_email UNIQUE (email),
        CONSTRAINT fk_employees_department
            FOREIGN KEY (department_id) REFERENCES dbo.departments (id)
    );
    CREATE INDEX idx_employees_department ON dbo.employees (department_id);
    CREATE INDEX idx_employees_status ON dbo.employees (status);
END
GO

-- ----------------------------------------------------------------------------
-- 4. Categories
-- ----------------------------------------------------------------------------
IF OBJECT_ID(N'dbo.categories', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.categories (
        id          INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        code        NVARCHAR(20)  NOT NULL,
        name        NVARCHAR(120) NOT NULL,
        description NVARCHAR(500) NULL,
        status      NVARCHAR(20)  NOT NULL CONSTRAINT DF_categories_status DEFAULT N'Active',
        created_at  DATETIME2     NOT NULL CONSTRAINT DF_categories_created_at DEFAULT SYSUTCDATETIME(),
        updated_at  DATETIME2     NOT NULL CONSTRAINT DF_categories_updated_at DEFAULT SYSUTCDATETIME(),
        CONSTRAINT uq_categories_code UNIQUE (code)
    );
    CREATE INDEX idx_categories_status ON dbo.categories (status);
END
GO

-- ----------------------------------------------------------------------------
-- 5. Suppliers
-- ----------------------------------------------------------------------------
IF OBJECT_ID(N'dbo.suppliers', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.suppliers (
        id             INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        company_name   NVARCHAR(150) NOT NULL,
        contact_person NVARCHAR(120) NOT NULL,
        email          NVARCHAR(150) NOT NULL,
        phone          NVARCHAR(30)  NULL,
        city           NVARCHAR(80)  NULL,
        country        NVARCHAR(80)  NULL,
        rating         DECIMAL(2,1)  NOT NULL CONSTRAINT DF_suppliers_rating DEFAULT 4.0,
        status         NVARCHAR(20)  NOT NULL CONSTRAINT DF_suppliers_status DEFAULT N'Active',
        created_at     DATETIME2     NOT NULL CONSTRAINT DF_suppliers_created_at DEFAULT SYSUTCDATETIME(),
        updated_at     DATETIME2     NOT NULL CONSTRAINT DF_suppliers_updated_at DEFAULT SYSUTCDATETIME(),
        CONSTRAINT uq_suppliers_email UNIQUE (email)
    );
    CREATE INDEX idx_suppliers_status ON dbo.suppliers (status);
END
GO

-- ----------------------------------------------------------------------------
-- 6. Products
-- ----------------------------------------------------------------------------
IF OBJECT_ID(N'dbo.products', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.products (
        id            INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        sku           NVARCHAR(40)   NOT NULL,
        name          NVARCHAR(150)  NOT NULL,
        category_id   INT            NOT NULL,
        supplier_id   INT            NOT NULL,
        unit_price    DECIMAL(12,2)  NOT NULL CONSTRAINT DF_products_unit_price DEFAULT 0.00,
        stock_qty     INT            NOT NULL CONSTRAINT DF_products_stock_qty DEFAULT 0,
        reorder_level INT            NOT NULL CONSTRAINT DF_products_reorder_level DEFAULT 10,
        status        NVARCHAR(20)   NOT NULL CONSTRAINT DF_products_status DEFAULT N'Active',
        description   NVARCHAR(500)  NULL,
        created_at    DATETIME2      NOT NULL CONSTRAINT DF_products_created_at DEFAULT SYSUTCDATETIME(),
        updated_at    DATETIME2      NOT NULL CONSTRAINT DF_products_updated_at DEFAULT SYSUTCDATETIME(),
        CONSTRAINT uq_products_sku UNIQUE (sku),
        CONSTRAINT fk_products_category
            FOREIGN KEY (category_id) REFERENCES dbo.categories (id),
        CONSTRAINT fk_products_supplier
            FOREIGN KEY (supplier_id) REFERENCES dbo.suppliers (id)
    );
    CREATE INDEX idx_products_category ON dbo.products (category_id);
    CREATE INDEX idx_products_supplier ON dbo.products (supplier_id);
    CREATE INDEX idx_products_status ON dbo.products (status);
END
GO

-- ----------------------------------------------------------------------------
-- 7. Customers
-- ----------------------------------------------------------------------------
IF OBJECT_ID(N'dbo.customers', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.customers (
        id         INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        full_name  NVARCHAR(120) NOT NULL,
        company    NVARCHAR(150) NULL,
        email      NVARCHAR(150) NOT NULL,
        phone      NVARCHAR(30)  NULL,
        city       NVARCHAR(80)  NULL,
        address    NVARCHAR(300) NULL,
        segment    NVARCHAR(40)  NOT NULL CONSTRAINT DF_customers_segment DEFAULT N'Standard',
        status     NVARCHAR(20)  NOT NULL CONSTRAINT DF_customers_status DEFAULT N'Active',
        created_at DATETIME2     NOT NULL CONSTRAINT DF_customers_created_at DEFAULT SYSUTCDATETIME(),
        updated_at DATETIME2     NOT NULL CONSTRAINT DF_customers_updated_at DEFAULT SYSUTCDATETIME(),
        CONSTRAINT uq_customers_email UNIQUE (email)
    );
    CREATE INDEX idx_customers_status ON dbo.customers (status);
    CREATE INDEX idx_customers_segment ON dbo.customers (segment);
END
GO

-- ----------------------------------------------------------------------------
-- 8. Orders
-- ----------------------------------------------------------------------------
IF OBJECT_ID(N'dbo.orders', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.orders (
        id             INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        order_number   NVARCHAR(40)   NOT NULL,
        customer_id    INT            NOT NULL,
        order_date     DATE           NOT NULL,
        total_amount   DECIMAL(14,2)  NOT NULL CONSTRAINT DF_orders_total_amount DEFAULT 0.00,
        payment_status NVARCHAR(20)   NOT NULL CONSTRAINT DF_orders_payment_status DEFAULT N'Pending',
        status         NVARCHAR(20)   NOT NULL CONSTRAINT DF_orders_status DEFAULT N'Processing',
        notes          NVARCHAR(500)  NULL,
        created_at     DATETIME2      NOT NULL CONSTRAINT DF_orders_created_at DEFAULT SYSUTCDATETIME(),
        updated_at     DATETIME2      NOT NULL CONSTRAINT DF_orders_updated_at DEFAULT SYSUTCDATETIME(),
        CONSTRAINT uq_orders_number UNIQUE (order_number),
        CONSTRAINT fk_orders_customer
            FOREIGN KEY (customer_id) REFERENCES dbo.customers (id)
    );
    CREATE INDEX idx_orders_customer ON dbo.orders (customer_id);
    CREATE INDEX idx_orders_status ON dbo.orders (status);
END
GO

-- ----------------------------------------------------------------------------
-- 9. Invoices
-- ----------------------------------------------------------------------------
IF OBJECT_ID(N'dbo.invoices', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.invoices (
        id             INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        invoice_number NVARCHAR(40)   NOT NULL,
        order_id       INT            NOT NULL,
        customer_id    INT            NOT NULL,
        issue_date     DATE           NOT NULL,
        due_date       DATE           NOT NULL,
        amount         DECIMAL(14,2)  NOT NULL CONSTRAINT DF_invoices_amount DEFAULT 0.00,
        tax_amount     DECIMAL(12,2)  NOT NULL CONSTRAINT DF_invoices_tax_amount DEFAULT 0.00,
        status         NVARCHAR(20)   NOT NULL CONSTRAINT DF_invoices_status DEFAULT N'Unpaid',
        notes          NVARCHAR(500)  NULL,
        created_at     DATETIME2      NOT NULL CONSTRAINT DF_invoices_created_at DEFAULT SYSUTCDATETIME(),
        updated_at     DATETIME2      NOT NULL CONSTRAINT DF_invoices_updated_at DEFAULT SYSUTCDATETIME(),
        CONSTRAINT uq_invoices_number UNIQUE (invoice_number),
        CONSTRAINT fk_invoices_order
            FOREIGN KEY (order_id) REFERENCES dbo.orders (id),
        CONSTRAINT fk_invoices_customer
            FOREIGN KEY (customer_id) REFERENCES dbo.customers (id)
    );
    CREATE INDEX idx_invoices_order ON dbo.invoices (order_id);
    CREATE INDEX idx_invoices_customer ON dbo.invoices (customer_id);
    CREATE INDEX idx_invoices_status ON dbo.invoices (status);
END
GO

-- ----------------------------------------------------------------------------
-- 10. Support Tickets
-- ----------------------------------------------------------------------------
IF OBJECT_ID(N'dbo.tickets', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tickets (
        id          INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        ticket_code NVARCHAR(30)   NOT NULL,
        customer_id INT            NOT NULL,
        employee_id INT            NULL,
        subject     NVARCHAR(200)  NOT NULL,
        category    NVARCHAR(40)   NOT NULL CONSTRAINT DF_tickets_category DEFAULT N'General',
        priority    NVARCHAR(20)   NOT NULL CONSTRAINT DF_tickets_priority DEFAULT N'Medium',
        status      NVARCHAR(20)   NOT NULL CONSTRAINT DF_tickets_status DEFAULT N'Open',
        description NVARCHAR(1000) NULL,
        created_at  DATETIME2      NOT NULL CONSTRAINT DF_tickets_created_at DEFAULT SYSUTCDATETIME(),
        updated_at  DATETIME2      NOT NULL CONSTRAINT DF_tickets_updated_at DEFAULT SYSUTCDATETIME(),
        CONSTRAINT uq_tickets_code UNIQUE (ticket_code),
        CONSTRAINT fk_tickets_customer
            FOREIGN KEY (customer_id) REFERENCES dbo.customers (id),
        CONSTRAINT fk_tickets_employee
            FOREIGN KEY (employee_id) REFERENCES dbo.employees (id)
            ON DELETE SET NULL
    );
    CREATE INDEX idx_tickets_customer ON dbo.tickets (customer_id);
    CREATE INDEX idx_tickets_employee ON dbo.tickets (employee_id);
    CREATE INDEX idx_tickets_status ON dbo.tickets (status);
END
GO

-- ----------------------------------------------------------------------------
-- 11. User Sessions (Dynamic Token & Cookie Session Tracking / Logout)
-- ----------------------------------------------------------------------------
IF OBJECT_ID(N'dbo.user_sessions', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.user_sessions (
        id          INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        jti         NVARCHAR(64)  NOT NULL,
        user_id     INT           NOT NULL,
        auth_method NVARCHAR(30)  NOT NULL CONSTRAINT DF_user_sessions_method DEFAULT N'Bearer+Cookie',
        ip_address  NVARCHAR(64)  NULL,
        user_agent  NVARCHAR(300) NULL,
        issued_at   DATETIME2     NOT NULL CONSTRAINT DF_user_sessions_issued_at DEFAULT SYSUTCDATETIME(),
        expires_at  DATETIME2     NOT NULL,
        revoked_at  DATETIME2     NULL,
        is_active   BIT           NOT NULL CONSTRAINT DF_user_sessions_active DEFAULT 1,
        CONSTRAINT uq_user_sessions_jti UNIQUE (jti),
        CONSTRAINT fk_user_sessions_user
            FOREIGN KEY (user_id) REFERENCES dbo.users (id)
            ON DELETE CASCADE
    );
    CREATE INDEX idx_user_sessions_user_active ON dbo.user_sessions (user_id, is_active);
    CREATE INDEX idx_user_sessions_expires ON dbo.user_sessions (expires_at);
END
GO

-- ----------------------------------------------------------------------------
-- 12. Documents (File Upload / Download Metadata)
-- ----------------------------------------------------------------------------
IF OBJECT_ID(N'dbo.documents', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.documents (
        id            INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        original_name NVARCHAR(255) NOT NULL,
        stored_name   NVARCHAR(255) NOT NULL,
        content_type  NVARCHAR(120) NOT NULL,
        file_size     BIGINT        NOT NULL CONSTRAINT DF_documents_size DEFAULT 0,
        category      NVARCHAR(50)  NOT NULL CONSTRAINT DF_documents_category DEFAULT N'General',
        entity_type   NVARCHAR(40)  NULL,
        entity_id     INT           NULL,
        description   NVARCHAR(500) NULL,
        uploaded_by   INT           NULL,
        created_at    DATETIME2     NOT NULL CONSTRAINT DF_documents_created_at DEFAULT SYSUTCDATETIME(),
        CONSTRAINT uq_documents_stored_name UNIQUE (stored_name),
        CONSTRAINT fk_documents_user
            FOREIGN KEY (uploaded_by) REFERENCES dbo.users (id)
            ON DELETE SET NULL
    );
    CREATE INDEX idx_documents_category ON dbo.documents (category);
    CREATE INDEX idx_documents_entity ON dbo.documents (entity_type, entity_id);
END
GO

-- ----------------------------------------------------------------------------
-- 13. Integration Logs (Mock Third-Party API Calls)
-- ----------------------------------------------------------------------------
IF OBJECT_ID(N'dbo.integration_logs', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.integration_logs (
        id               INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        provider         NVARCHAR(80)  NOT NULL,
        operation        NVARCHAR(80)  NOT NULL,
        reference_code   NVARCHAR(80)  NULL,
        request_payload  NVARCHAR(MAX) NULL,
        response_payload NVARCHAR(MAX) NULL,
        status_code      INT           NOT NULL CONSTRAINT DF_integration_logs_code DEFAULT 200,
        latency_ms       INT           NOT NULL CONSTRAINT DF_integration_logs_latency DEFAULT 0,
        status           NVARCHAR(20)  NOT NULL CONSTRAINT DF_integration_logs_status DEFAULT N'Success',
        created_by       INT           NULL,
        created_at       DATETIME2     NOT NULL CONSTRAINT DF_integration_logs_created_at DEFAULT SYSUTCDATETIME(),
        CONSTRAINT fk_integration_logs_user
            FOREIGN KEY (created_by) REFERENCES dbo.users (id)
            ON DELETE SET NULL
    );
    CREATE INDEX idx_integration_logs_provider ON dbo.integration_logs (provider);
    CREATE INDEX idx_integration_logs_created_at ON dbo.integration_logs (created_at);
END
GO
