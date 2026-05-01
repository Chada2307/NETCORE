using Microsoft.EntityFrameworkCore;

namespace NETCORE.DataContext
{
    public class CoreStudentsContext : DbContext
    {
        public CoreStudentsContext(DbContextOptions<CoreStudentsContext> options)
        : base(options)
        {
        }
        public virtual DbSet<NETCORE.EFModels.Group> Group { get; set;  }
        public virtual DbSet<NETCORE.EFModels.Student> Student { get; set;  }
    }
}