using Application.DTO;
using System.Net.Http.Json;

namespace BlazorApp.Services;

public class EmployeeService
{
    private readonly HttpClient _http;

    public EmployeeService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<EmployeeDTO>> GetAllAsync()
        => await _http.GetFromJsonAsync<List<EmployeeDTO>>("api/employee");

    public async Task<EmployeeDTO> GetByIdAsync(int id)
        => await _http.GetFromJsonAsync<EmployeeDTO>($"api/employee/{id}");

    public async Task CreateAsync(CreateEmployeeDTO dto)
        => await _http.PostAsJsonAsync("api/employee", dto);

    public async Task UpdateAsync(UpdateEmployeeDTO dto)
        => await _http.PutAsJsonAsync("api/employee", dto);

    public async Task DeleteAsync(int id)
        => await _http.DeleteAsync($"api/employee/{id}");

}
