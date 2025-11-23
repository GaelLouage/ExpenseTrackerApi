namespace Infra.Models
{
    public class CategoryEntity
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<ExpenseEntity> Expenses { get; set; } = new();
    }
}
