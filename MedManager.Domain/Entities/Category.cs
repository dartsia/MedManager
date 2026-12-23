namespace MedManager.Domain.Entities
{
    public class Category
    {
        public Guid CategoryId { get; init; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public bool IsPrivate { get; set; }

        public Guid? ParentCategoryId { get; set; }

        public Category? ParentCategory { get; set; }
    }
}
