using Azure;
using DigiStore.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Reflection;

namespace DigiStore.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {

        }

        #region Product

        public DbSet<Product> Products { get; set; }

        public DbSet<Category> Categories { get; set; }

        public DbSet<Brand> Brands { get; set; }

        public DbSet<ProductImage> ProductImages { get; set; }

        public DbSet<ProductGallery> ProductGalleries { get; set; }

        public DbSet<ProductColor> ProductColors { get; set; }

        public DbSet<ProductGuarantee> ProductGuarantees { get; set; }

        public DbSet<ProductInventory> ProductInventories { get; set; }

        public DbSet<ProductSpecification> ProductSpecifications { get; set; }

        public DbSet<SpecificationGroup> SpecificationGroups { get; set; }

        public DbSet<Tag> Tags { get; set; }

        #endregion

        #region Cart

        public DbSet<Cart> Carts { get; set; }

        public DbSet<CartItem> CartItems { get; set; }

        #endregion

        #region Order

        public DbSet<Order> Orders { get; set; }

        public DbSet<OrderItem> OrderItems { get; set; }

        public DbSet<Payment> Payments { get; set; }

        #endregion

        #region User

        public DbSet<Address> Addresses { get; set; }

        public DbSet<Favorite> Favorites { get; set; }

        #endregion

        #region Comment

        public DbSet<Comment> Comments { get; set; }

        public DbSet<Question> Questions { get; set; }

        public DbSet<Answer> Answers { get; set; }

        #endregion

        #region Site

        public DbSet<Slider> Sliders { get; set; }

        public DbSet<Banner> Banners { get; set; }

        public DbSet<SiteSetting> SiteSettings { get; set; }

        #endregion

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            //---------------------------------------------------
            // Category
            //---------------------------------------------------

            builder.Entity<Category>()
                .HasOne(x => x.Parent)
                .WithMany(x => x.Children)
                .HasForeignKey(x => x.ParentId)
                .OnDelete(DeleteBehavior.Restrict);

            //---------------------------------------------------
            // Product
            //---------------------------------------------------

            builder.Entity<Product>()
                .HasOne(x => x.Category)
                .WithMany(x => x.Products)
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Product>()
                .HasOne(x => x.Brand)
                .WithMany(x => x.Products)
                .HasForeignKey(x => x.BrandId)
                .OnDelete(DeleteBehavior.Restrict);

            //---------------------------------------------------
            // Cart
            //---------------------------------------------------

            builder.Entity<Cart>()
                .HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId);

            //---------------------------------------------------
            // Order
            //---------------------------------------------------

            builder.Entity<Order>()
                .HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId);

            //---------------------------------------------------
            // Decimal
            //---------------------------------------------------

            foreach (var property in builder.Model.GetEntityTypes()
                         .SelectMany(t => t.GetProperties())
                         .Where(p => p.ClrType == typeof(decimal)))
            {
                property.SetColumnType("decimal(18,2)");
            }
        }
    }
}