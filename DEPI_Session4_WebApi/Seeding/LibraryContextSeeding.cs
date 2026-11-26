using DEPI_Session4_WebApi.Infrastructure.Data;
using DEPI_Session4_WebApi.Domain;
using System.Text.Json;

namespace DEPI_Session4_WebApi.Seeding
{
    public static class LibraryContextSeeding
    {
        // relative path so it works on any PC (the json files are copied to the output folder)
        private static readonly string SeedingFolder = Path.Combine(AppContext.BaseDirectory, "Seeding");

        public static async Task SeedAsync(LibraryDbContext dbContext)
        {
            // Authors (with their books inside)
            if (!dbContext.Authors.Any())
            {
                var authorsData = await File.ReadAllTextAsync(Path.Combine(SeedingFolder, "Authors.json"));
                var authors = JsonSerializer.Deserialize<List<Author>>(authorsData);

                if (authors is not null && authors.Count > 0)
                {
                    await dbContext.Authors.AddRangeAsync(authors);
                    await dbContext.SaveChangesAsync();
                }
            }

            // Borrowers
            if (!dbContext.Borrowers.Any())
            {
                var borrowersData = await File.ReadAllTextAsync(Path.Combine(SeedingFolder, "Borrowers.json"));
                var borrowers = JsonSerializer.Deserialize<List<Borrower>>(borrowersData);

                if (borrowers is not null && borrowers.Count > 0)
                {
                    await dbContext.Borrowers.AddRangeAsync(borrowers);
                    await dbContext.SaveChangesAsync();
                }
            }
        }
    }
}
