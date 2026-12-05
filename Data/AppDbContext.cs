using Microsoft.EntityFrameworkCore;

namespace PhysicsRevision.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Topic> Topics => Set<Topic>();
    public DbSet<Equation> Equations => Set<Equation>();
    public DbSet<Definition> Definitions => Set<Definition>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<QuestionPart> QuestionParts => Set<QuestionPart>();
    public DbSet<MarkPoint> MarkPoints => Set<MarkPoint>();
    public DbSet<QuestionImage> Images => Set<QuestionImage>();
    public DbSet<AppMeta> Meta => Set<AppMeta>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Topic>(e =>
        {
            e.HasIndex(t => t.Slug).IsUnique();
            e.HasIndex(t => t.Number).IsUnique();
        });

        b.Entity<Equation>(e =>
        {
            e.OwnsMany(x => x.Variables, v => v.ToJson());
            e.HasIndex(x => new { x.TopicId, x.SortOrder });
        });

        b.Entity<Definition>().HasIndex(x => new { x.TopicId, x.SortOrder });

        b.Entity<QuestionImage>().HasIndex(i => i.Key).IsUnique();

        b.Entity<Question>(e =>
        {
            e.Property(q => q.Difficulty).HasConversion<int>();
            e.HasIndex(q => new { q.TopicId, q.Paper, q.SortOrder });
            e.HasIndex(q => new { q.TopicId, q.Difficulty });
            e.HasOne(q => q.Image).WithMany().HasForeignKey(q => q.ImageId).OnDelete(DeleteBehavior.SetNull);
        });

        b.Entity<QuestionPart>(e =>
        {
            e.Property(p => p.Kind).HasConversion<int>();
            e.HasIndex(p => new { p.QuestionId, p.SortOrder });
            e.HasOne(p => p.Image).WithMany().HasForeignKey(p => p.ImageId).OnDelete(DeleteBehavior.SetNull);
        });

        b.Entity<MarkPoint>().HasIndex(m => new { m.QuestionPartId, m.SortOrder });
    }
}
