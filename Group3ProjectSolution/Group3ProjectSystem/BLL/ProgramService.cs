using Group3ProjectSystem.DAL;
using Group3ProjectSystem.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Group3ProjectSystem.BLL;

public class ProgramService
{
    private readonly ProgramDataService dataService;

    public ProgramService(ProgramDataService dataService)
    {
        this.dataService = dataService;
    }

<<<<<<< Updated upstream
    public Task<List<Program>> GetProgramsAsync()
    {
        return dataService.GetProgramsAsync();
=======
    public async Task<(List<Program>? Programs, string? ErrorMessage)> GetProgramsAsync(
    string? schoolCode = null)
    {
        try
        {
            var programs = await dataService.GetProgramsAsync(schoolCode);
            return (programs, null);
        }
        catch (SqlException)
        {
            return (null, "Could not load programs. Try again.");
        }
    }

    public async Task<(List<School>? Schools, string? ErrorMessage)> GetSchoolsAsync()
    {
        try
        {
            var schools = await dataService.GetSchoolsAsync();
            return (schools, null);
        }
        catch (SqlException)
        {
            return (null, "Could not load schools. Refresh the page to try again.");
        }
    }

    public async Task<(bool Success, string Message)> AddProgramAsync(Program program)
    {
        if (string.IsNullOrWhiteSpace(program.ProgramName))
        {
            return (false, "Enter a program name.");
        }

        if (string.IsNullOrWhiteSpace(program.SchoolCode))
        {
            return (false, "Select a school.");
        }

        try
        {
            await dataService.AddProgramAsync(program);
            return (true, $"Saved {program.ProgramName}.");
        }
        catch (DbUpdateException)
        {
            return (false, "The program could not be saved. Check the details and try again.");
        }
>>>>>>> Stashed changes
    }
}