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

    public async Task<(List<Program>? Programs, string? ErrorMessage)> GetProgramsAsync(string? schoolCode = null, string? programName = null)
    {
        try
        {
            var programs = await dataService.GetProgramsAsync(schoolCode, programName);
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
    }
    public async Task<(bool Success, string Message)> UpdateProgramAsync(Program program)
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
            bool updated = await dataService.UpdateProgramAsync(program);

            if (!updated)
            {
                return (false, "This program no longer exists. Select another program.");
            }

            return (true, $"Updated {program.ProgramName}.");
        }
        catch (DbUpdateConcurrencyException)
        {
            return (false, "This program changed while you were editing it. Refresh and try again.");
        }
        catch (DbUpdateException)
        {
            return (false, "The program could not be updated. Check the details and try again.");
        }
        catch (SqlException)
        {
            return (false, "Could not connect to the database. Try again.");
        }
    }

    public async Task<(bool Success, string Message)> DeleteProgramAsync(int programId)
    {
        try
        {
            bool deleted = await dataService.DeleteProgramAsync(programId);

            if (!deleted)
            {
                return (false, "This program no longer exists.");
            }

            return (true, "Program deleted.");
        }
        catch (DbUpdateConcurrencyException)
        {
            return (false, "This program was already removed. Refresh the page and try again.");
        }
        catch (DbUpdateException)
        {
            return (false, "The program could not be deleted. Try again.");
        }
        catch (SqlException)
        {
            return (false, "Could not connect to the database. Try again.");
        }
    }
}