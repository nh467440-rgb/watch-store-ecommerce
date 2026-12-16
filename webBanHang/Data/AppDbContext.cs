using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using webBanHang.Models.Entities;

namespace webBanHang.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // DbSets
        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<Order> Orders { get; set; } = null!;
        public DbSet<OrderDetail> OrderDetails { get; set; } = null!;
        public DbSet<Cart> Carts { get; set; } = null!;
        public DbSet<ContactInfo> ContactInfos { get; set; } = null!;
        public DbSet<ContactMessage> ContactMessages { get; set; } = null!;
        public DbSet<ProductAttribute> ProductAttributes { get; set; } = null!;
        public DbSet<ProductAttributeValue> ProductAttributeValues { get; set; } = null!;
        public DbSet<ProductVariant> ProductVariants { get; set; } = null!;
        public DbSet<ProductVariantValue> ProductVariantValues { get; set; } = null!;
        public DbSet<ProductImage> ProductImages { get; set; } = null!;
        public DbSet<Coupon> Coupons { get; set; } = null!;
        public DbSet<CouponUsage> CouponUsages { get; set; } = null!;
        public DbSet<ShippingFee> ShippingFees { get; set; } = null!;
        public DbSet<UserCoupon> UserCoupons { get; set; } = null!;
        public DbSet<NewsPost> NewsPosts { get; set; } = null!;
        public DbSet<NewsSection> NewsSections { get; set; } = null!;
        public DbSet<NewsTag> NewsTags { get; set; } = null!;
        public DbSet<NewsPostTag> NewsPostTags { get; set; } = null!;
        public DbSet<ProductReview> ProductReviews { get; set; } = null!;
        public DbSet<ProductComment> ProductComments { get; set; } = null!;
        public DbSet<ProductDiscount> ProductDiscounts { get; set; } = null!;
        public DbSet<FavoriteProduct> FavoriteProducts { get; set; } = null!;
        public DbSet<Banner> Banners { get; set; } = null!;
        public DbSet<AboutPage> AboutPages { get; set; } = null!;
        public DbSet<AboutPageImage> AboutPageImages { get; set; } = null!;
        public DbSet<PopupSetting> PopupSettings { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Composite PK cho bảng nối ProductVariantValue
            modelBuilder.Entity<ProductVariantValue>()
                .HasKey(vv => new { vv.VariantId, vv.ValueId });

            modelBuilder.Entity<ProductVariantValue>()
                .HasOne(vv => vv.Variant)
                .WithMany(v => v.VariantValues)
                .HasForeignKey(vv => vv.VariantId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ProductVariantValue>()
                .HasOne(vv => vv.Value)
                .WithMany()
                .HasForeignKey(vv => vv.ValueId)
                .OnDelete(DeleteBehavior.Restrict);

            // Quan hệ Cart
            modelBuilder.Entity<Cart>()
                .HasOne(c => c.Product)
                .WithMany()
                .HasForeignKey(c => c.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Cart>()
                .HasOne(c => c.Variant)
                .WithMany()
                .HasForeignKey(c => c.VariantId)
                .OnDelete(DeleteBehavior.Restrict);

            // UserCoupon: mỗi user chỉ sưu tầm 1 coupon 1 lần
            modelBuilder.Entity<UserCoupon>()
                .HasIndex(x => new { x.UserId, x.CouponId })
                .IsUnique();

            modelBuilder.Entity<UserCoupon>()
                .HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserCoupon>()
                .HasOne(x => x.Coupon)
                .WithMany()
                .HasForeignKey(x => x.CouponId)
                .OnDelete(DeleteBehavior.Cascade);

            // Precision cho tiền tệ
            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasPrecision(18, 2);

            modelBuilder.Entity<ProductVariant>()
                .Property(pv => pv.Price)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Order>()
                .Property(o => o.TotalAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<OrderDetail>()
                .Property(od => od.Price)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Coupon>()
                .Property(c => c.DiscountAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Coupon>()
                .Property(c => c.MinOrderValue)
                .HasPrecision(18, 2);

            modelBuilder.Entity<ShippingFee>()
                .Property(s => s.Fee)
                .HasPrecision(18, 2);

            modelBuilder.Entity<NewsPostTag>()
                .HasKey(x => new { x.NewsPostId, x.NewsTagId });

            modelBuilder.Entity<NewsPost>()
                .HasOne(x => x.NewsSection)
                .WithMany(x => x.NewsPosts)
                .HasForeignKey(x => x.NewsSectionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<NewsPostTag>()
                .HasOne(x => x.NewsPost)
                .WithMany(x => x.NewsPostTags)
                .HasForeignKey(x => x.NewsPostId);

            modelBuilder.Entity<NewsPostTag>()
                .HasOne(x => x.NewsTag)
                .WithMany(x => x.NewsPostTags)
                .HasForeignKey(x => x.NewsTagId);

            modelBuilder.Entity<ProductDiscount>()
                .HasOne(d => d.Product)
                .WithMany(p => p.Discounts)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ProductDiscount>()
                .HasOne(d => d.Variant)
                .WithMany()
                .HasForeignKey(d => d.VariantId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<FavoriteProduct>()
                .HasIndex(x => new { x.UserId, x.ProductId })
                .IsUnique();

            modelBuilder.Entity<FavoriteProduct>()
                .HasOne(x => x.Product)
                .WithMany()
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<AboutPageImage>()
                .HasOne(x => x.AboutPage)
                .WithMany(x => x.Images)
                .HasForeignKey(x => x.AboutPageId)
                .OnDelete(DeleteBehavior.Cascade);

            // Banner -> ApplicationUser
            modelBuilder.Entity<Banner>()
                .HasOne(x => x.CreatedByUser)
                .WithMany(x => x.CreatedBanners)
                .HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Banner>()
                .HasOne(x => x.UpdatedByUser)
                .WithMany(x => x.UpdatedBanners)
                .HasForeignKey(x => x.UpdatedByUserId)
                .OnDelete(DeleteBehavior.NoAction);

            // PopupSetting -> ApplicationUser
            modelBuilder.Entity<PopupSetting>()
                .HasOne(x => x.CreatedByUser)
                .WithMany(x => x.CreatedPopupSettings)
                .HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<PopupSetting>()
                .HasOne(x => x.UpdatedByUser)
                .WithMany(x => x.UpdatedPopupSettings)
                .HasForeignKey(x => x.UpdatedByUserId)
                .OnDelete(DeleteBehavior.NoAction);

            // ContactInfo -> ApplicationUser
            modelBuilder.Entity<ContactInfo>()
                .HasOne(x => x.CreatedByUser)
                .WithMany(x => x.CreatedContactInfos)
                .HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<ContactInfo>()
                .HasOne(x => x.UpdatedByUser)
                .WithMany(x => x.UpdatedContactInfos)
                .HasForeignKey(x => x.UpdatedByUserId)
                .OnDelete(DeleteBehavior.NoAction);

            // ShippingFee -> ApplicationUser
            modelBuilder.Entity<ShippingFee>()
                .HasOne(x => x.CreatedByUser)
                .WithMany(x => x.CreatedShippingFees)
                .HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<ShippingFee>()
                .HasOne(x => x.UpdatedByUser)
                .WithMany(x => x.UpdatedShippingFees)
                .HasForeignKey(x => x.UpdatedByUserId)
                .OnDelete(DeleteBehavior.NoAction);
            // NewsPost -> ApplicationUser
            modelBuilder.Entity<NewsPost>()
                .HasOne(x => x.CreatedByUser)
                .WithMany(x => x.CreatedNewsPosts)
                .HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<NewsPost>()
                .HasOne(x => x.UpdatedByUser)
                .WithMany(x => x.UpdatedNewsPosts)
                .HasForeignKey(x => x.UpdatedByUserId)
                .OnDelete(DeleteBehavior.NoAction);

            // NewsSection -> ApplicationUser
            modelBuilder.Entity<NewsSection>()
                .HasOne(x => x.CreatedByUser)
                .WithMany(x => x.CreatedNewsSections)
                .HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<NewsSection>()
                .HasOne(x => x.UpdatedByUser)
                .WithMany(x => x.UpdatedNewsSections)
                .HasForeignKey(x => x.UpdatedByUserId)
                .OnDelete(DeleteBehavior.NoAction);

            // AboutPage -> ApplicationUser
            modelBuilder.Entity<AboutPage>()
                .HasOne(x => x.CreatedByUser)
                .WithMany(x => x.CreatedAboutPages)
                .HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<AboutPage>()
                .HasOne(x => x.UpdatedByUser)
                .WithMany(x => x.UpdatedAboutPages)
                .HasForeignKey(x => x.UpdatedByUserId)
                .OnDelete(DeleteBehavior.NoAction);

            // AboutPageImage -> ApplicationUser
            modelBuilder.Entity<AboutPageImage>()
                .HasOne(x => x.CreatedByUser)
                .WithMany(x => x.CreatedAboutPageImages)
                .HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<AboutPageImage>()
                .HasOne(x => x.UpdatedByUser)
                .WithMany(x => x.UpdatedAboutPageImages)
                .HasForeignKey(x => x.UpdatedByUserId)
                .OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<ContactMessage>()
    .HasOne(x => x.ReadByUser)
    .WithMany(x => x.ReadContactMessages)
    .HasForeignKey(x => x.ReadByUserId)
    .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<ContactMessage>()
                .HasOne(x => x.RepliedByUser)
                .WithMany(x => x.RepliedContactMessages)
                .HasForeignKey(x => x.RepliedByUserId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}