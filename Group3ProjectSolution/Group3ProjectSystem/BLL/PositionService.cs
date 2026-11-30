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

        //all positions
        public async Task<List<Position>> GetPositionsAsync()
        {
            using var context = _contextFactory.CreateDbContext();

            return await context.Positions
                .AsNoTracking()
                .OrderBy(p => p.Description)
                .ToListAsync();
        }

        //one position
        public async Task<Position?> GetPositionByIdAsync(int positionId)
        {
            using var context = _contextFactory.CreateDbContext();

            return await context.Positions
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.PositionID == positionId);
        }

        // filter by description
        public async Task<List<Position>> SearchPositionsAsync(string? searchText)
        {
            using var context = _contextFactory.CreateDbContext();

            var query = context.Positions.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                var text = searchText.Trim();
                query = query.Where(p => p.Description.Contains(text));
            }

            return await query
                .OrderBy(p => p.Description)
                .ToListAsync();
        }

        // create
        public async Task<Position> AddPositionAsync(string description)
        {
            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Description is required.");

            using var context = _contextFactory.CreateDbContext();

            var text = description.Trim();

            if (await context.Positions.AnyAsync(p => p.Description == text))
                throw new ArgumentException("That position already exists.");

            var position = new Position { Description = text };
            context.Positions.Add(position);
            await context.SaveChangesAsync();

            return position;
        }

        // update
        public async Task UpdatePositionAsync(int positionId, string description)
        {
            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Description is required.");

            using var context = _contextFactory.CreateDbContext();

            var position = await context.Positions.FindAsync(positionId)
                ?? throw new ArgumentException("Position not found.");

            var text = description.Trim();

            if (await context.Positions.AnyAsync(p => p.Description == text && p.PositionID != positionId))
                throw new ArgumentException("Another position already uses that description.");

            position.Description = text;
            await context.SaveChangesAsync();
        }

        // delete
        public async Task DeletePositionAsync(int positionId)
        {
            using var context = _contextFactory.CreateDbContext();

            var position = await context.Positions.FindAsync(positionId)
                ?? throw new ArgumentException("Position not found.");

            try
            {
                context.Positions.Remove(position);
                await context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                throw new InvalidOperationException(
                    "This position can't be deleted because it is still in use.");
            }
        }
    }
}