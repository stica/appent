namespace Accounting.Api.Contract.Responses
{
    public class SupplierResponse
    {
        public int Id { get; set; }
        public string JibPib { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
    }
}
