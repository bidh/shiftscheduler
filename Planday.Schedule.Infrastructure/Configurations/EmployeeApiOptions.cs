namespace Planday.Schedule.Infrastructure.Configurations;
public class EmployeeApiOptions
{
    public const string SectionName = "EmployeeApi";
    public string BaseUrl { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
}
