using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace taskApp.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<AppUser>(options){
    public required DbSet<TaskNode> Tasks {get; set;}

    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        base.OnModelCreating(modelBuilder);
        

        // ~Пользователи
        modelBuilder.Entity<AppUser>(entity => {
            entity.ToTable("users");

            entity.Ignore(u => u.Email);
            entity.Ignore(u => u.NormalizedEmail);
            entity.Ignore(u => u.EmailConfirmed);
            entity.Ignore(u => u.PhoneNumber);
            entity.Ignore(u => u.PhoneNumberConfirmed);
            entity.Ignore(u => u.TwoFactorEnabled);
            entity.Ignore(u => u.LockoutEnd);
            entity.Ignore(u => u.LockoutEnabled);
            entity.Ignore(u => u.AccessFailedCount);

            //Ограничение наименования
            entity.Property(u => u.UserName)
                .IsRequired()
                .HasMaxLength(100);

            //Собственные задачи
            entity
                .HasMany(u => u.OwnedTasks)
                .WithOne(t => t.Owner)
                .HasForeignKey(t => t.OwnerId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });


        //~ Задачи
        modelBuilder.Entity<TaskNode>(entity => {
            entity.ToTable("tasks");

            //Ограничение наименования
            entity.Property(t => t.TaskName)
                .IsRequired()
                .HasMaxLength(300);

            //Значение по умолчанию для статуса
            entity.Property(t => t.Status)
                .HasDefaultValue(TaskNodeStatus.Draft);

            //Дочерние задачи, каскадное удаление
            entity
                .HasOne(t => t.Parent)
                .WithMany(t => t.SubTasks)
                .OnDelete(DeleteBehavior.Cascade);

            //Назначенные пользователи
            entity
                .HasMany(t => t.AssignedUsers)
                .WithMany(u => u.Tasks)
                .UsingEntity(j => j.ToTable("join_user_task"));

            //Индекс по статусу
            entity.HasIndex(t => t.Status);

        });
    }
}
