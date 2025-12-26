using Microsoft.EntityFrameworkCore;
using ModelLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access_Layer.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        protected ApplicationDbContext()
        {
        }

        public DbSet<User> users { get; set; }
        public DbSet<Note> notes { get; set; }
        public DbSet<Label> Labels { get; set; }
        public DbSet<Collaborator> Collaborators { get; set; }
        public DbSet<NoteLabel> NoteLabels { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            // USER
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.UserId);

                entity.Property(u => u.FirstName)
                      .IsRequired()
                      .HasMaxLength(30);

                entity.Property(u => u.LastName)
                      .IsRequired()
                      .HasMaxLength(30);

                entity.Property(u => u.Email)
                      .IsRequired()
                      .HasMaxLength(50);

                entity.Property(u => u.Password)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(u => u.CreatedAt)
                      .IsRequired()
                      .HasDefaultValueSql("GETDATE()");

                entity.Property(u => u.ChangedAt)
                      .IsRequired()
                      .HasDefaultValueSql("GETDATE()");
            });

            // NOTES
            modelBuilder.Entity<Note>(entity =>
            {
                entity.HasKey(n => n.NotesId);

                entity.Property(n => n.Title)
                      .IsRequired()
                      .HasMaxLength(200);

                entity.Property(n => n.Description)
                      .IsRequired()
                      .HasMaxLength(5000);

                entity.Property(n => n.Reminder)
                      .IsRequired(false);

                entity.Property(n => n.Colour)
                      .IsRequired()
                      .HasMaxLength(7)
                      .HasDefaultValue("#FFFFFF");

                entity.Property(n => n.Image)
                      .IsRequired(false)
                      .HasMaxLength(500);

                entity.Property(n => n.IsArchive)
                      .IsRequired()
                      .HasDefaultValue(false);

                entity.Property(n => n.IsPin)
                      .IsRequired()
                      .HasDefaultValue(false);

                entity.Property(n => n.IsTrash)
                      .IsRequired()
                      .HasDefaultValue(false);

                entity.Property(n => n.CreatedAt)
                      .IsRequired()
                      .HasDefaultValueSql("GETDATE()");

                entity.Property(n => n.UpdatedAt)
                      .IsRequired()
                      .HasDefaultValueSql("GETDATE()");

                entity.Property(n => n.UserId)
                      .IsRequired();

                // User 1:N Notes
                entity.HasOne(n => n.User)
                      .WithMany(u => u.Notes)
                      .HasForeignKey(n => n.UserId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // LABELS
            modelBuilder.Entity<Label>(entity =>
            {
                entity.HasKey(l => l.LabelId);

                entity.Property(l => l.LabelName)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(l => l.CreatedAt)
                      .IsRequired()
                      .HasDefaultValueSql("GETDATE()");

                entity.Property(l => l.UpdatedAt)
                      .IsRequired()
                      .HasDefaultValueSql("GETDATE()");

                entity.Property(l => l.UserId)
                      .IsRequired();

                // User 1:N Labels
                entity.HasOne(l => l.User)
                      .WithMany(u => u.Labels)
                      .HasForeignKey(l => l.UserId)
                      .OnDelete(DeleteBehavior.Restrict);
            });


            // COLLABORATORS
            modelBuilder.Entity<Collaborator>(entity =>
            {
                entity.HasKey(c => c.CollaboratorId);

                entity.Property(c => c.Email)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(c => c.UserId)
                      .IsRequired();

                entity.Property(c => c.NoteId)
                      .IsRequired();

                // Users 1:N Collaborators
                entity.HasOne(c => c.User)
                      .WithMany(u => u.Collaborators)
                      .HasForeignKey(c => c.UserId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Notes 1:N Collaborators
                entity.HasOne(c => c.Note)
                      .WithMany(n => n.Collaborators)
                      .HasForeignKey(c => c.NoteId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Notelabel
            modelBuilder.Entity<NoteLabel>(entity =>
            {
                entity.HasKey(nl => new { nl.NoteId, nl.LabelId });

                entity.HasOne(nl => nl.Note)
                      .WithMany(n => n.NoteLabels)
                      .HasForeignKey(nl => nl.NoteId);

                entity.HasOne(nl => nl.Label)
                      .WithMany(l => l.NoteLabels)
                      .HasForeignKey(nl => nl.LabelId);
            });


        }

    }
}
