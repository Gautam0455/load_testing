using System.Collections.Generic;

namespace CoreOps.Api.Infrastructure
{
    public class PagedResult<T>
    {
        public List<T> Items { get; set; } = new List<T>();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public Dictionary<string, int> Stats { get; set; } = new Dictionary<string, int>();
    }

    public class LookupItem
    {
        public int Id { get; set; }
        public string Label { get; set; }
        public string Extra { get; set; }
    }

    public class ApiMessage
    {
        public bool Success { get; set; }
        public string Message { get; set; }

        public static ApiMessage Ok(string message) => new ApiMessage { Success = true, Message = message };
        public static ApiMessage Fail(string message) => new ApiMessage { Success = false, Message = message };
    }
}
