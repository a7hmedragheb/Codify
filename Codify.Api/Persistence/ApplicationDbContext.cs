using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using System.Reflection;
using System.Security.Claims;

namespace Codify.Api.Persistence;
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IHttpContextAccessor httpContextAccessor) :
	IdentityDbContext<ApplicationUser, ApplicationRole, string>(options)
{
	public DbSet<VerificationCode> VerificationCodes { get; set; }
	public DbSet<Curriculum> Curriculums { get; set; }
	public DbSet<Unit> Units { get; set; }
    public DbSet<StudentUnitAccess> StudentUnitAccesses { get; set; }
	public DbSet<Lesson> Lessons { get; set; }
	public DbSet<LessonMaterial> LessonMaterials { get; set; }
    public DbSet<Assessment> Assessments { get; set; }
    public DbSet<Question> Questions { get; set; }
    public DbSet<QuestionAnswer> QuestionAnswers { get; set; }
    public DbSet<AssessmentUnit> AssessmentUnits { get; set; }
    public DbSet<AssessmentAttempt> AssessmentAttempts { get; set; }
    public DbSet<AssessmentAttemptAnswer> AssessmentAttemptAnswers { get; set; }


    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

		var cascadeFKs = modelBuilder.Model
		.GetEntityTypes()
		.SelectMany(t => t.GetForeignKeys())
		.Where(fk => fk.DeleteBehavior == DeleteBehavior.Cascade && !fk.IsOwnership);

		foreach (var fk in cascadeFKs) 
			fk.DeleteBehavior = DeleteBehavior.Restrict;

		base.OnModelCreating(modelBuilder);
	}

	public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
	{
		var currentUserId = _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);

		// AuditableEntity
		var entries = ChangeTracker.Entries<AuditableEntity>();
		foreach (var entityEntry in entries)
		{
			if (entityEntry.State == EntityState.Added)
			{
				entityEntry.Property(x => x.CreatedById).CurrentValue = currentUserId!;
				entityEntry.Property(x => x.CreatedOn).CurrentValue = DateTime.UtcNow;
			}
			else if (entityEntry.State == EntityState.Modified)
			{
				entityEntry.Property(x => x.UpdatedById).CurrentValue = currentUserId;
				entityEntry.Property(x => x.UpdatedOn).CurrentValue = DateTime.UtcNow;
			}
		}

		return base.SaveChangesAsync(cancellationToken);
	}
}