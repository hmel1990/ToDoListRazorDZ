using Microsoft.EntityFrameworkCore;
using ToDoListRazorDZ.Models;

namespace ToDoListRazorDZ.Data
{
    public class ApplicationContext: DbContext
    {
        public ApplicationContext(DbContextOptions <ApplicationContext>options):base(options)
        {
            //Database.EnsureDeleted();
            //Database.EnsureCreated();
        }
        public DbSet<ToDoTask> Tasks { get; set; }
    }
}
