
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using PersistenceDbContext = VEOPACE.Infrastructure.Persistence.VEOPACEDbContext;

namespace VEOPACE.Infrastructure.Data;

public class VEOPACEDbContextFactory : IDesignTimeDbContextFactory<PersistenceDbContext>
{
    public PersistenceDbContext CreateDbContext(string[] args)
    {
        var currentDirectory = Directory.GetCurrentDirectory();

        var solutionDirectory = Path.GetFileName(currentDirectory.TrimEnd(
            Path.DirectorySeparatorChar,
            Path.AltDirectorySeparatorChar
        )).Equals("VEOPACE.Api", StringComparison.OrdinalIgnoreCase)
            ? Directory.GetParent(currentDirectory)!.FullName
            : currentDirectory;

        var databasePath = Path.GetFullPath(
            Path.Combine(solutionDirectory, "VEOPACE.Api", "VEOPACE.db")
        );

        var optionsBuilder = new DbContextOptionsBuilder<PersistenceDbContext>();

        optionsBuilder.UseSqlite($"Data Source={databasePath}");

        return new PersistenceDbContext(optionsBuilder.Options);
    }
}
