using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using bienbadong.Models;

namespace bienbadong.Data
{
    // Đổi từ DbContext sang IdentityDbContext<IdentityUser>
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Tour> Tours { get; set; }
        public DbSet<Booking> Bookings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder); // QUAN TRỌNG: phải gọi base trước

            modelBuilder.Entity<Tour>().HasData(
                new Tour { Id = 1, Name = "Tour Biển Ba Động 1 Ngày", Description = "Khám phá bãi biển hoang sơ, tắm biển, ăn hải sản tươi", Price = 350000, Duration = 1, Category = "bien", ImageUrl = "https://images.unsplash.com/photo-1507525428034-b723cf961d3e?w=600&q=80" },
                new Tour { Id = 2, Name = "Tour Câu Cá Ngoài Khơi", Description = "Trải nghiệm câu cá cùng ngư dân, nấu hải sản trên thuyền", Price = 500000, Duration = 1, Category = "ca", ImageUrl = "https://images.unsplash.com/photo-1559827260-dc66d52bef19?w=600&q=80" },
                new Tour { Id = 3, Name = "Tour 2N1Đ Ba Động – Cồn Chim", Description = "Nghỉ dưỡng và khám phá hệ sinh thái rừng ngập mặn", Price = 1200000, Duration = 2, Category = "nghi", ImageUrl = "https://images.unsplash.com/photo-1506905925346-21bda4d32df4?w=600&q=80" },
                new Tour { Id = 4, Name = "Tour Bình Minh Biển Ba Động", Description = "Thức dậy sớm, ngắm bình minh, chụp ảnh check-in", Price = 250000, Duration = 1, Category = "bien", ImageUrl = "https://images.unsplash.com/photo-1519046904884-53103b34b206?w=600&q=80" }
            );
        }
    }
}