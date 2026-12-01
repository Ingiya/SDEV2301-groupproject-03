using Group3ProjectSystem.Entities;
using Microsoft.EntityFrameworkCore;

namespace Group3ProjectSystem.DAL;

public class ProgramDataService
{

    private readonly IDbContextFactory<StarTEDContext> contextFactory;
    public ProgramDataService(IDbContextFactory<StarTEDContext> contextFactory)
    {
        this.contextFactory = contextFactory;
    }

    public async Task<List<Program>> GetProgramsAsync(string? schoolCode = null, string? programName = null)
    {
        await using var context = await contextFactory.CreateDbContextAsync();

        var query = context.Programs.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(schoolCode))
        {
            query = query.Where(program => program.SchoolCode == schoolCode);
        }

        if (!string.IsNullOrWhiteSpace(programName))
        {
            string searchText = programName.Trim();
            query = query.Where(program => program.ProgramName.Contains(searchText));
        }

        return await query.OrderBy(program => program.ProgramName).ToListAsync();
    }

    public async Task<List<School>> GetSchoolsAsync()
    {
        await using var context = await contextFactory.CreateDbContextAsync();

        return await context.Schools
            .AsNoTracking()
            .OrderBy(school => school.SchoolName)
            .ToListAsync();
    }

    public async Task AddProgramAsync(Program program)
    {
        await using var context = await contextFactory.CreateDbContextAsync();

        context.Programs.Add(program);
        await context.SaveChangesAsync();
    }

    public async Task<bool> UpdateProgramAsync(Program changes)
    {
        await using var context = await contextFactory.CreateDbContextAsync();

        var program = await context.Programs.FindAsync(changes.ProgramID);

        if (program is null)
        {
            return false;
        }

        program.ProgramName = changes.ProgramName;
        program.DiplomaName = changes.DiplomaName;
        program.SchoolCode = changes.SchoolCode;
        program.Tuition = changes.Tuition;
        program.InternationalTuition = changes.InternationalTuition;

        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteProgramAsync(int programId)
    {
        await using var context = await contextFactory.CreateDbContextAsync();

        var program = await context.Programs.FindAsync(programId);

        if (program is null)
        {
            return false;
        }

        context.Programs.Remove(program);
        await context.SaveChangesAsync();
        return true;
    }
}