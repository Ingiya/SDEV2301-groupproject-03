using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Group3ProjectSystem.DAL;
using Group3ProjectSystem.Entities;
using Microsoft.EntityFrameworkCore;

namespace Group3ProjectSystem.BLL
{
    public class PositionService
    {
        private readonly IDbContextFactory<StarTEDContext> _contextFactory;

        public PositionService(IDbContextFactory<StarTEDContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<List<Position>> GetPositionsAsync()
        {
            using var context = _contextFactory.CreateDbContext();

            return await context.Positions
                .AsNoTracking()
                .OrderBy(p => p.Description)
                .ToListAsync();
        }
    }
}