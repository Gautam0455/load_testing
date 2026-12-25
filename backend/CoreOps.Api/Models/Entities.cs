using System;
using System.ComponentModel.DataAnnotations;

namespace CoreOps.Api.Models
{
    // --- Auth ---
    public class LoginRequest
    {
        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }
    }

    public class RegisterRequest
    {
        [Required, StringLength(120, MinimumLength = 2)]
        public string FullName { get; set; }

        [Required, EmailAddress, StringLength(150)]
        public string Email { get; set; }

        [Required, StringLength(100, MinimumLength = 6)]
        public string Password { get; set; }

        [StringLength(30)]
        public string Phone { get; set; }
    }

    public class AuthResponse
    {
        public string Token { get; set; }
        public DateTime ExpiresAt { get; set; }
        public UserDto User { get; set; }
    }

    // --- 1. Users ---
    public class UserDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public string Phone { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class UserWriteRequest
    {
        [Required, StringLength(120)]
        public string FullName { get; set; }

        [Required, EmailAddress, StringLength(150)]
        public string Email { get; set; }

        [StringLength(100)]
        public string Password { get; set; }

        [Required, StringLength(30)]
        public string Role { get; set; } = "Staff";

        [StringLength(30)]
        public string Phone { get; set; }

        [Required, StringLength(20)]
        public string Status { get; set; } = "Active";
    }

    // --- 2. Departments ---
    public class DepartmentDto
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string HeadName { get; set; }
        public string Location { get; set; }
        public decimal Budget { get; set; }
        public string Status { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class DepartmentWriteRequest
    {
        [Required, StringLength(20)]
        public string Code { get; set; }

        [Required, StringLength(120)]
        public string Name { get; set; }

        [StringLength(120)]
        public string HeadName { get; set; }

        [StringLength(120)]
        public string Location { get; set; }

        [Range(0, 999999999999)]
        public decimal Budget { get; set; }

        [Required, StringLength(20)]
        public string Status { get; set; } = "Active";

        [StringLength(500)]
        public string Description { get; set; }
    }

    // --- 3. Employees ---
    public class EmployeeDto
    {
        public int Id { get; set; }
        public string EmployeeCode { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public string Designation { get; set; }
        public decimal Salary { get; set; }
        public string HireDate { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class EmployeeWriteRequest
    {
        [Required, StringLength(30)]
        public string EmployeeCode { get; set; }

        [Required, StringLength(120)]
        public string FullName { get; set; }

        [Required, EmailAddress, StringLength(150)]
        public string Email { get; set; }

        [StringLength(30)]
        public string Phone { get; set; }

        [Range(1, int.MaxValue)]
        public int DepartmentId { get; set; }

        [Required, StringLength(100)]
        public string Designation { get; set; }

        [Range(0, 999999999)]
        public decimal Salary { get; set; }

        [Required]
        public string HireDate { get; set; }

        [Required, StringLength(20)]
        public string Status { get; set; } = "Active";
    }

    // --- 4. Categories ---
    public class CategoryDto
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CategoryWriteRequest
    {
        [Required, StringLength(20)]
        public string Code { get; set; }

        [Required, StringLength(120)]
        public string Name { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [Required, StringLength(20)]
        public string Status { get; set; } = "Active";
    }

    // --- 5. Suppliers ---
    public class SupplierDto
    {
        public int Id { get; set; }
        public string CompanyName { get; set; }
        public string ContactPerson { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public decimal Rating { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class SupplierWriteRequest
    {
        [Required, StringLength(150)]
        public string CompanyName { get; set; }

        [Required, StringLength(120)]
        public string ContactPerson { get; set; }

        [Required, EmailAddress, StringLength(150)]
        public string Email { get; set; }

        [StringLength(30)]
        public string Phone { get; set; }

        [StringLength(80)]
        public string City { get; set; }

        [StringLength(80)]
        public string Country { get; set; }

        [Range(1, 5)]
        public decimal Rating { get; set; } = 4.0m;

        [Required, StringLength(20)]
        public string Status { get; set; } = "Active";
    }

    // --- 6. Products ---
    public class ProductDto
    {
        public int Id { get; set; }
        public string Sku { get; set; }
        public string Name { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        public decimal UnitPrice { get; set; }
        public int StockQty { get; set; }
        public int ReorderLevel { get; set; }
        public string Status { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class ProductWriteRequest
    {
        [Required, StringLength(40)]
        public string Sku { get; set; }

        [Required, StringLength(150)]
        public string Name { get; set; }

        [Range(1, int.MaxValue)]
        public int CategoryId { get; set; }

        [Range(1, int.MaxValue)]
        public int SupplierId { get; set; }

        [Range(0, 999999999)]
        public decimal UnitPrice { get; set; }

        [Range(0, int.MaxValue)]
        public int StockQty { get; set; }

        [Range(0, int.MaxValue)]
        public int ReorderLevel { get; set; } = 10;

        [Required, StringLength(20)]
        public string Status { get; set; } = "Active";

        [StringLength(500)]
        public string Description { get; set; }
    }

    // --- 7. Customers ---
    public class CustomerDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Company { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string City { get; set; }
        public string Address { get; set; }
        public string Segment { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CustomerWriteRequest
    {
        [Required, StringLength(120)]
        public string FullName { get; set; }

        [StringLength(150)]
        public string Company { get; set; }

        [Required, EmailAddress, StringLength(150)]
        public string Email { get; set; }

        [StringLength(30)]
        public string Phone { get; set; }

        [StringLength(80)]
        public string City { get; set; }

        [StringLength(300)]
        public string Address { get; set; }

        [Required, StringLength(40)]
        public string Segment { get; set; } = "Standard";

        [Required, StringLength(20)]
        public string Status { get; set; } = "Active";
    }

    // --- 8. Orders ---
    public class OrderDto
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string PaymentStatus { get; set; }
        public string Status { get; set; }
        public string Notes { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class OrderWriteRequest
    {
        [Required, StringLength(40)]
        public string OrderNumber { get; set; }

        [Range(1, int.MaxValue)]
        public int CustomerId { get; set; }

        [Required]
        public string OrderDate { get; set; }

        [Range(0, 999999999999)]
        public decimal TotalAmount { get; set; }

        [Required, StringLength(20)]
        public string PaymentStatus { get; set; } = "Pending";

        [Required, StringLength(20)]
        public string Status { get; set; } = "Processing";

        [StringLength(500)]
        public string Notes { get; set; }
    }

    // --- 9. Invoices ---
    public class InvoiceDto
    {
        public int Id { get; set; }
        public string InvoiceNumber { get; set; }
        public int OrderId { get; set; }
        public string OrderNumber { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string IssueDate { get; set; }
        public string DueDate { get; set; }
        public decimal Amount { get; set; }
        public decimal TaxAmount { get; set; }
        public string Status { get; set; }
        public string Notes { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class InvoiceWriteRequest
    {
        [Required, StringLength(40)]
        public string InvoiceNumber { get; set; }

        [Range(1, int.MaxValue)]
        public int OrderId { get; set; }

        [Range(1, int.MaxValue)]
        public int CustomerId { get; set; }

        [Required]
        public string IssueDate { get; set; }

        [Required]
        public string DueDate { get; set; }

        [Range(0, 999999999999)]
        public decimal Amount { get; set; }

        [Range(0, 999999999)]
        public decimal TaxAmount { get; set; }

        [Required, StringLength(20)]
        public string Status { get; set; } = "Unpaid";

        [StringLength(500)]
        public string Notes { get; set; }
    }

    // --- 10. Support Tickets ---
    public class TicketDto
    {
        public int Id { get; set; }
        public string TicketCode { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public int? EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string Subject { get; set; }
        public string Category { get; set; }
        public string Priority { get; set; }
        public string Status { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class TicketWriteRequest
    {
        [Required, StringLength(30)]
        public string TicketCode { get; set; }

        [Range(1, int.MaxValue)]
        public int CustomerId { get; set; }

        public int? EmployeeId { get; set; }

        [Required, StringLength(200)]
        public string Subject { get; set; }

        [Required, StringLength(40)]
        public string Category { get; set; } = "General";

        [Required, StringLength(20)]
        public string Priority { get; set; } = "Medium";

        [Required, StringLength(20)]
        public string Status { get; set; } = "Open";

        [StringLength(1000)]
        public string Description { get; set; }
    }
}
