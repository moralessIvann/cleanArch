namespace Application.DTO;

public class CreateEmployeeDTO
{
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public int CategoryId { get; set; }
}
