namespace Accounting.Domain.Contract.Views
{
    public class KontoView
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public bool IsFrequentlyUsed { get; set; }
        public int UsageCount { get; set; }
    }
}
