using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using OnlineDiary.Front.Models;

namespace OnlineDiary.Front.Services;

public class ApiClient(HttpClient httpClient, IHttpContextAccessor httpContextAccessor)
{
    private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

    private void AttachToken()
    {
        var token = httpContextAccessor.HttpContext?.Session.GetString("jwt");
        httpClient.DefaultRequestHeaders.Authorization = string.IsNullOrWhiteSpace(token)
            ? null
            : new AuthenticationHeaderValue("Bearer", token);
    }

    public async Task<AuthResponseViewModel?> LoginAsync(LoginViewModel model)
    {
        var content = new StringContent(JsonSerializer.Serialize(new { model.Email, model.Password }), Encoding.UTF8, "application/json");
        var response = await httpClient.PostAsync("api/auth/login", content);
        if (!response.IsSuccessStatusCode)
            return null;

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<AuthResponseViewModel>(json, _jsonOptions);
    }

    public async Task<List<GradeViewModel>> GetGradesAsync()
    {
        AttachToken();
        var json = await httpClient.GetStringAsync("api/grades");
        return JsonSerializer.Deserialize<List<GradeViewModel>>(json, _jsonOptions) ?? [];
    }

    public async Task<List<HomeworkViewModel>> GetHomeworkAsync()
    {
        AttachToken();
        var json = await httpClient.GetStringAsync("api/homework");
        return JsonSerializer.Deserialize<List<HomeworkViewModel>>(json, _jsonOptions) ?? [];
    }

    public async Task<List<ScheduleViewModel>> GetScheduleAsync()
    {
        AttachToken();
        var json = await httpClient.GetStringAsync("api/schedule");
        return JsonSerializer.Deserialize<List<ScheduleViewModel>>(json, _jsonOptions) ?? [];
    }

    public async Task<List<UserViewModel>> GetUsersAsync()
    {
        AttachToken();
        var json = await httpClient.GetStringAsync("api/users");
        return JsonSerializer.Deserialize<List<UserViewModel>>(json, _jsonOptions) ?? [];
    }

    public async Task<List<SubjectViewModel>> GetSubjectsAsync()
    {
        AttachToken();
        var json = await httpClient.GetStringAsync("api/subjects");
        return JsonSerializer.Deserialize<List<SubjectViewModel>>(json, _jsonOptions) ?? [];
    }
}
