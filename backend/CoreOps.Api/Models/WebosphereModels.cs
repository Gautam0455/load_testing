using System;
using System.Collections.Generic;

namespace CoreOps.Api.Models
{
    // --- Sessions ---
    public class SessionDto
    {
        public int Id { get; set; }
        public string Jti { get; set; }
        public string AuthMethod { get; set; }
        public string IpAddress { get; set; }
        public string UserAgent { get; set; }
        public DateTime IssuedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        public DateTime? RevokedAt { get; set; }
        public bool IsActive { get; set; }
        public bool IsCurrent { get; set; }
    }

    // --- Dashboard ---
    public class DashboardSummaryDto
    {
        public DashboardKpisDto Kpis { get; set; }
        public List<ChartPointDto> OrdersByStatus { get; set; }
        public List<ChartPointDto> InvoicesByStatus { get; set; }
        public List<ChartPointDto> TicketsByPriority { get; set; }
        public List<DepartmentBudgetDto> DepartmentBudgets { get; set; }
        public List<MonthlySalesDto> MonthlySales { get; set; }
        public List<TopCustomerDto> TopCustomers { get; set; }
        public List<RecentActivityDto> RecentActivity { get; set; }
        public DateTime GeneratedAt { get; set; }
    }

    public class DashboardKpisDto
    {
        public int TotalUsers { get; set; }
        public int ActiveSessions { get; set; }
        public int TotalDepartments { get; set; }
        public int TotalEmployees { get; set; }
        public int TotalProducts { get; set; }
        public int LowStockProducts { get; set; }
        public decimal InventoryValue { get; set; }
        public int TotalCustomers { get; set; }
        public int TotalOrders { get; set; }
        public int PipelineOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalInvoices { get; set; }
        public decimal PaidInvoiceTotal { get; set; }
        public decimal OutstandingInvoiceTotal { get; set; }
        public int OverdueInvoices { get; set; }
        public int OpenTickets { get; set; }
        public int HighPriorityTickets { get; set; }
        public int TotalDocuments { get; set; }
        public int TotalIntegrationCalls { get; set; }
    }

    public class ChartPointDto
    {
        public string Label { get; set; }
        public int Count { get; set; }
        public decimal Amount { get; set; }
    }

    public class DepartmentBudgetDto
    {
        public string DepartmentCode { get; set; }
        public string DepartmentName { get; set; }
        public decimal Budget { get; set; }
        public int EmployeeCount { get; set; }
        public decimal PayrollTotal { get; set; }
    }

    public class MonthlySalesDto
    {
        public string Month { get; set; }
        public int OrderCount { get; set; }
        public decimal TotalAmount { get; set; }
    }

    public class TopCustomerDto
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string Company { get; set; }
        public string Segment { get; set; }
        public int OrderCount { get; set; }
        public decimal TotalSpent { get; set; }
    }

    public class RecentActivityDto
    {
        public string Type { get; set; }
        public string Reference { get; set; }
        public string Title { get; set; }
        public string Status { get; set; }
        public decimal? Amount { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    // --- Global Search ---
    public class GlobalSearchResponseDto
    {
        public string Query { get; set; }
        public int TotalMatches { get; set; }
        public List<SearchGroupDto> Groups { get; set; }
    }

    public class SearchGroupDto
    {
        public string Module { get; set; }
        public string Label { get; set; }
        public string Route { get; set; }
        public int Count { get; set; }
        public List<SearchResultItemDto> Items { get; set; }
    }

    public class SearchResultItemDto
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public string Status { get; set; }
        public string Route { get; set; }
    }

    // --- Files / Documents ---
    public class DocumentDto
    {
        public int Id { get; set; }
        public string OriginalName { get; set; }
        public string ContentType { get; set; }
        public long FileSize { get; set; }
        public string Category { get; set; }
        public string EntityType { get; set; }
        public int? EntityId { get; set; }
        public string Description { get; set; }
        public int? UploadedBy { get; set; }
        public string UploadedByName { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    // --- Integrations ---
    public class PaymentVerifyRequest
    {
        public string Reference { get; set; }
        public decimal? Amount { get; set; }
    }

    public class ShippingTrackRequest
    {
        public string OrderNumber { get; set; }
    }

    public class IntegrationLogDto
    {
        public int Id { get; set; }
        public string Provider { get; set; }
        public string Operation { get; set; }
        public string ReferenceCode { get; set; }
        public string RequestPayload { get; set; }
        public string ResponsePayload { get; set; }
        public int StatusCode { get; set; }
        public int LatencyMs { get; set; }
        public string Status { get; set; }
        public string CreatedByName { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    // --- Reports ---
    public class ReportResultDto
    {
        public string ReportType { get; set; }
        public string Title { get; set; }
        public DateTime GeneratedAt { get; set; }
        public Dictionary<string, object> Summary { get; set; }
        public List<Dictionary<string, object>> Rows { get; set; }
        public List<string> Columns { get; set; }
    }
}
