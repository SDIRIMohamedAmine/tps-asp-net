using Microsoft.EntityFrameworkCore;
using WebApplication4.Models.RestosModel;

namespace RestoManager_X.Models.RestosModel
{
    public class RestosDbContext : DbContext
    {
        public RestosDbContext(DbContextOptions<RestosDbContext> options) : base(options)
        {
        }

        public DbSet<Proprietaire> Proprietaires { get; set; }
        public DbSet<Restaurant> Restaurants { get; set; }

        public DbSet<Avis> Avis { get; set; } // À ajouter en haut avec les autres DbSets
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ============================================================
            // 1. Configuration de l'entité « Proprietaire »
            // ============================================================
            modelBuilder.Entity<Proprietaire>(entity =>
            {
                entity.ToTable("TProprietaire", "resto");
                entity.HasKey(p => p.Numero); // Défini comme clé primaire

                entity.Property(p => p.Nom)
                      .HasColumnName("NomProp")
                      .HasMaxLength(20)
                      .IsRequired();

                entity.Property(p => p.Email)
                      .HasColumnName("EmailProp")
                      .HasMaxLength(50)
                      .IsRequired();

                entity.Property(p => p.Gsm)
                      .HasColumnName("GsmProp")
                      .HasMaxLength(8)
                      .IsRequired();
            });

            // ============================================================
            // 2. Configuration de l'entité « Restaurant »
            // ============================================================
            modelBuilder.Entity<Restaurant>(entity =>
            {
                entity.ToTable("TRestaurant", "resto");
                entity.HasKey(r => r.CodeResto); // Défini comme clé primaire

                // Correction : L'énoncé dit "serait de même nom", donc on force le nom de colonne
                entity.Property(r => r.NomResto)
                      .HasColumnName("NomResto")
                      .HasMaxLength(20)
                      .IsRequired();

                entity.Property(r => r.Specialite)
                      .HasColumnName("SpecResto")
                      .HasMaxLength(20)
                      .IsRequired()
                      .HasDefaultValue("Tunisienne");

                entity.Property(r => r.Ville)
                      .HasColumnName("VilleResto")
                      .HasMaxLength(20)
                      .IsRequired();

                entity.Property(r => r.Tel)
                      .HasColumnName("TelResto")
                      .HasMaxLength(8)
                      .IsRequired();
            });


        // À ajouter à l'intérieur de OnModelCreating :
        modelBuilder.Entity<Avis>(entity =>
{
    entity.ToTable("TAvis", "admin"); // Schéma différent !
    entity.HasKey(a => a.CodeAvis);

    entity.Property(a => a.NomPersonne)
          .HasMaxLength(30)
          .IsRequired();

        entity.Property(a => a.Note)
          .IsRequired();

        entity.Property(a => a.Commentaire)
          .HasMaxLength(256)
          .IsRequired(false); // Optionnel selon l'énoncé page 5

        // Relation Restaurant -> Avis
        entity.HasOne(a => a.LeResto)
          .WithMany(r => r.LesAvis)
          .HasForeignKey(a => a.NumResto)
          .HasConstraintName("Relation_Resto_Avis");
    });

            // ============================================================
            // 3. Configuration de l'association 1-*
            // ============================================================
            modelBuilder.Entity<Restaurant>()
                .HasOne(r => r.LeProprio)
                .WithMany(p => p.LesRestos)
                .HasForeignKey(r => r.NumProp)
                .IsRequired()
                // Très important : l'énoncé demande de nommer la relation explicitement
                .HasConstraintName("Relation_Proprio_Restos");
        }

    }
}