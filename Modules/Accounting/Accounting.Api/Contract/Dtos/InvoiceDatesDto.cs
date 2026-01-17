namespace Accounting.Api.Contract.Requests
{
    public class InvoiceDatesDto
    {
        public DateTime IssueDate { get; set; }
        public DateTime BookingDate { get; set; }
        public DateTime? DueDate { get; set; }
    }
}
