using System.ComponentModel.DataAnnotations;

namespace Application.DTO;

public class UpdateEmployeeDTO
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Falta agregar nombre")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar 100 caracteres")]
    public string FullName { get; set; } = null!;
    
    [Required(ErrorMessage = "Falta agregar email")]
    [EmailAddress(ErrorMessage = "El email no es válido")]
    public string Email { get; set; } = null!;


    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una categoría")]
    public int CategoryId { get; set; }
}
