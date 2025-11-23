namespace Infra.Models
{
    public class UpdateExpenseRequest
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }
}
