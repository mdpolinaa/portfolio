using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using site.Models;

namespace site;

public class AppDBContent : IdentityDbContext<AppUser>
{

    public DbSet<Excursion> Excursions { get; set; }

    public DbSet<Image> Images { get; set; }

    public DbSet<Feedback> Feedbacks { get; set; }

    public AppDBContent(DbContextOptions<AppDBContent> options) : base(options) 
    {
        // dotnet ef migrations add init -c AppDBContent
        // dotnet ef database update -c AppDBContent
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Excursion>(entity =>
        {
            entity.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(x => x.Description)
                .IsRequired()
                .HasMaxLength(250);

            entity.Property(x => x.Category)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(x => x.Text)
                .IsRequired()
                .HasColumnType("text");

            entity.Property(x => x.AudioUrl)
                .IsRequired()
                .HasColumnType("text");

            entity.HasOne(e => e.GuideOwner)
                .WithMany()
                .HasForeignKey(e => e.GuideOwnerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => e.Name);
        });

        builder.Entity<Image>(entity =>
        {
            entity.Property(x => x.Url)
                .IsRequired()
                .HasMaxLength(500)
                .HasColumnType("text");

            entity.Property(x => x.Description)
                .IsRequired()
                .HasMaxLength(250);
        });

        builder.Entity<Feedback>(entity =>
        {
            entity.Property(x => x.Name)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.Surname)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.Age)
                .IsRequired();

            entity.Property(x => x.Email)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.Message)
                .HasMaxLength(500)
                .HasColumnType("text")
                .IsRequired();
        });
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSeeding((context, _) =>
        {
            var role = new IdentityRole
            {
                Id = Guid.NewGuid().ToString(),
                Name = "guide",
                NormalizedName = "GUIDE"
            };

            Roles.Add(role);

            var user1 = new AppUser("Владимир", "Савицкий", 23, true)
            {
                Id = Guid.NewGuid().ToString(),
                UserName = "admin",
                NormalizedUserName = "ADMIN",
                Email = "admin@mail.ru",
                NormalizedEmail = "ADMIN@MAIL.RU",
                EmailConfirmed = true,
                PasswordHash = new PasswordHasher<AppUser>().HashPassword(null, "admin"),
                SecurityStamp = string.Empty
            };

            var user2 = new AppUser("Иван", "Иванов", 25, true)
            {
                Id = Guid.NewGuid().ToString(),
                UserName = "user1",
                NormalizedUserName = "USER1",
                Email = "user1@mail.ru",
                NormalizedEmail = "USER1@MAIL.RU",
                EmailConfirmed = true,
                PasswordHash = new PasswordHasher<AppUser>().HashPassword(null, "user1"),
                SecurityStamp = string.Empty
            };

            Users.AddRange(user1, user2);

            UserRoles.AddRange(
                new IdentityUserRole<string>
                {
                    RoleId = role.Id,
                    UserId = user1.Id
                }, 
                new IdentityUserRole<string>
                {
                    RoleId = role.Id,
                    UserId = user2.Id
                }
            );

            var noImageUrl = "https://sun9-58.userapi.com/impg/T2LyUzjz8C3DKtVoI7p6fo2edXNP04AOcYsDZQ/2Pj8k46yrqk.jpg?size=383x341&quality=95&sign=3f0a715c29c549d26b93b073a344df45";

            var images = new List<Image>() 
            {
                new Image("https://i.imgur.com/TSzJIEc.jpeg", "Какое-то описание картинки 111"),
                new Image("https://i.imgur.com/4ms1ePv.jpeg", "Какое-то описание картинки 222"),
                new Image("https://i.imgur.com/Uschheg.jpeg", "Какое-то описание картинки 333"),
                new Image("https://i.imgur.com/14COhR2.png", "Какое-то описание картинки 444"),
                new Image("https://i.imgur.com/pRx7iC3.png", "Какое-то описание картинки 555")
            };

            Images.AddRange(images);

            var excursions = new List<Excursion>()
            {
                new Excursion("Городская экскурсия", "Основные памятники культуры и самые известные места",
                    "Арзамас", "Какой-то текст Невероятная экскурсия !!!!", 
                    "https://zvukipro.com/uploads/files/2023-09/1695342260_91664.mp3",
                    user1,
                    new List<Image>() { images[0], images[1] }),
                new Excursion("Обзорная экскурсия", "Лучшие достопримечательности в одном месте",
                    "Дивеево", "Какой-то текст Скучная экскурсия !!!", 
                    "https://zvukipro.com/uploads/files/2023-09/1695342260_91664.mp3",
                    user1,
                    new List<Image>() { images[2], images[3] }),
                new Excursion("Историческая экскурсия", "История развития города с самого начала",
                    "Арзамас", "Какой-то текст Скучная экскурсия !!!",
                    "https://zvukipro.com/uploads/files/2023-09/1695342260_91664.mp3",
                    user1,
                    new List<Image>() { images[4] })
            };

            Excursions.AddRange(excursions);

            context.SaveChanges();
        });
    }

}