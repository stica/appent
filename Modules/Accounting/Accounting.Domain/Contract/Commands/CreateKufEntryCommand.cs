namespace Accounting.Domain.Contract.Commands
{
    public class CreateKufEntryCommand
    {
        public int InvoiceId { get; set; }
        public int UserId { get; set; }
        public DateTime EntryDate { get; set; }
        public string? Notes { get; set; }
    }
}
