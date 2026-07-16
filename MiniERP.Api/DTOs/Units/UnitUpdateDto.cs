using System.ComponentModel.DataAnnotations;

namespace MiniERP.Api.DTOs.Units;

public class UnitUpdateDto
{
    [Required]
    public string Name { get; set; } = string.Empty;
}
