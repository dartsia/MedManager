namespace MedManager.Application.DTOs.Categories
{
    public class CreateCategoryDto
    {
        public required string Name { get; set; }

        public string? Description { get; set; }

        public bool IsPrivate { get; set; }

        public Guid? ParentCategoryId { get; set; }
    }
}
