using Group3ProjectSystem.DAL;
using Group3ProjectSystem.Entities;

namespace Group3ProjectSystem.BLL;

public class ProgramService
{
    private readonly ProgramDataService dataService;

    public ProgramService(ProgramDataService dataService)
    {
        this.dataService = dataService;
    }

    public Task<List<Program>> GetProgramsAsync(string? schoolCode = null)
    {
        return dataService.GetProgramsAsync(schoolCode);
    }

    public Task<List<School>> GetSchoolsAsync()
    {
        return dataService.GetSchoolsAsync();
    }
}