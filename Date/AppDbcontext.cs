using Microsoft.EntityFrameworkCore;
using test.Models;

namespace test.Date
{
    public class AppDbcontext : DbContext
    {
        public AppDbcontext(DbContextOptions<AppDbcontext> options) : base(options)
        {
        }
        public DbSet<SubScriptitem> SubScriptitems { get; set; }
    }
}
