using System.ComponentModel.DataAnnotations;

namespace MiniERP.Api.DTOs.Categories;

public class CategoryUpdateDto
{
    [Required]
    public string Name { get; set; } = string.Empty;
}
