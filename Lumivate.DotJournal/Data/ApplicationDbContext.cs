using Lumivate.DotJournal.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Lumivate.DotJournal.Data
{
	public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
	{
		// TODO-dotjournal step 2: Add a DbSet for JournalEntry
		//   public DbSet<JournalEntry> JournalEntries { get; set; }
		//
		// Then create a migration. From your IDE's terminal (View > Terminal
		// in Visual Studio or VS Code), run:
		//   dotnet ef migrations add AddJournalEntries
		//   dotnet ef database update
		//
		// IMPORTANT: make sure your terminal is in the Lumivate.DotJournal
		//   project folder (the one containing Lumivate.DotJournal.csproj),
		//   not the Tests project.
		//
		// TODO-dotjournal step 7: After adding UserId to JournalEntry, create
		// another migration. From your IDE's terminal, run:
		//   dotnet ef migrations add AddUserIdToJournalEntry
		//   dotnet ef database update
	}
}
