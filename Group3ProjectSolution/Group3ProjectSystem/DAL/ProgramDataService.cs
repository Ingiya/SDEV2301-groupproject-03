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
    public async Task<List<Program>> GetProgramsAsync()
    {
        await using var context = await contextFactory.CreateDbContextAsync();

        return await context.Programs
            .AsNoTracking()
            .OrderBy(progran => progran.ProgramName)
            .ToListAsync();
    }
    public async Task AddProgramAsync(Program program)
    {
        await using var context = await contextFactory.CreateDbContextAsync();

        context.Programs.Add(program);
        await context.SaveChangesAsync();
    }
}