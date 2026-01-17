namespace Accounting.Api.Contract.Responses
{
    public class KontoResponse
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public bool IsFrequentlyUsed { get; set; }
        public int UsageCount { get; set; }
    }
}
