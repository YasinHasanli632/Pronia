using Microsoft.EntityFrameworkCore;
using Pronia.DAL;

namespace Pronia.Services
{
    public class LayoutService
    {
        readonly AppDbContext _context;

        public LayoutService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Dictionary<string,string>> GetSettings()
        {
            var settings = await _context.Settings.ToDictionaryAsync(x=>x.Key,x=>x.Value);
        
           return settings;
        
        }
    }
}
