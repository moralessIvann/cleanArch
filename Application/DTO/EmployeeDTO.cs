namespace Application.DTO;

public class EmployeeDTO
{
    public int Id { get; set; }
    public string? FullName { get; set; } // = null!;
    public string? Email { get; set; } //= null!;
    public int CategoryId { get; set; }
    public string? CategoryName { get; set; }// = null!;
}
