namespace MedManager.Application.DTOs.Categories
{
    public class UpdateCategoryDto
    {
        public required Guid CategoryId { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public bool? IsPrivate { get; set; }

        public Guid? ParentCategoryId { get; set; }
    }
}
