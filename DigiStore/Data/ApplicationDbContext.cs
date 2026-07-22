using DigiStore.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DigiStore.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        #region Catalog

        public DbSet<Category> Categories { get; set; }
        public DbSet<Brand> Brands { get; set; }

        public DbSet<Product> Products { get; set; }
        public DbSet<ProductVariant> ProductVariants { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }

        public DbSet<Color> Colors { get; set; }
        public DbSet<Guarantee> Guarantees { get; set; }

        #endregion

        #region Specification

        public DbSet<SpecificationGroup> SpecificationGroups { get; set; }
        public DbSet<Specification> Specifications { get; set; }
        public DbSet<ProductSpecification> ProductSpecifications { get; set; }

        #endregion

        #region Tags

        public DbSet<Tag> Tags { get; set; }
        public DbSet<ProductTag> ProductTags { get; set; }

        #endregion

        #region Marketing

        public DbSet<Discount> Discounts { get; set; }
        public DbSet<Coupon> Coupons { get; set; }

        #endregion

        #region Orders

        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Shipment> Shipments { get; set; }

        #endregion

        #region Customers

        public DbSet<Address> Addresses { get; set; }
        public DbSet<Province> Provinces { get; set; }
        public DbSet<City> Cities { get; set; }

        public DbSet<Favorite> Favorites { get; set; }
        public DbSet<ProductComment> ProductComments { get; set; }
        public DbSet<ProductQuestion> ProductQuestions { get; set; }

        #endregion

        #region Cart

        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }

        public DbSet<ShoppingCart> ShoppingCarts { get; set; }
        public DbSet<ShoppingCartItem> ShoppingCartItems { get; set; }

        #endregion

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            //====================================================
            // Category
            //====================================================

            builder.Entity<Category>()
                .HasOne(x => x.Parent)
                .WithMany(x => x.Children)
                .HasForeignKey(x => x.ParentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Category>()
                .HasIndex(x => x.Slug)
                .IsUnique();

            //====================================================
            // Brand
            //====================================================

            builder.Entity<Brand>()
                .HasIndex(x => x.Slug)
                .IsUnique();

            //====================================================
            // Product
            //====================================================

            builder.Entity<Product>()
                .HasIndex(x => x.ProductCode)
                .IsUnique();

            builder.Entity<Product>()
                .HasIndex(x => x.Slug)
                .IsUnique();

            builder.Entity<Product>()
                .Property(x => x.Rate)
                .HasPrecision(3, 2);

            //====================================================
            // Product Variant
            //====================================================

            builder.Entity<ProductVariant>()
                .HasOne(x => x.Product)
                .WithMany(x => x.ProductVariants)
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<ProductVariant>()
                .HasOne(x => x.Color)
                .WithMany(x => x.ProductVariants)
                .HasForeignKey(x => x.ColorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ProductVariant>()
                .HasOne(x => x.Guarantee)
                .WithMany(x => x.ProductVariants)
                .HasForeignKey(x => x.GuaranteeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ProductVariant>()
                .HasIndex(x => x.SKU)
                .IsUnique();

            builder.Entity<ProductVariant>()
                .HasIndex(x => x.Barcode)
                .IsUnique();

            builder.Entity<ProductVariant>()
                .HasIndex(x => x.ProductId);

            builder.Entity<ProductVariant>()
                .HasIndex(x => x.ColorId);

            builder.Entity<ProductVariant>()
                .HasIndex(x => x.GuaranteeId);

            //====================================================
            // Product Image
            //====================================================

            builder.Entity<ProductImage>()
                .HasOne(x => x.Product)
                .WithMany(x => x.ProductImages)
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<ProductImage>()
                .HasIndex(x => x.ProductId);

            //====================================================
            // Shopping Cart
            //====================================================

            builder.Entity<ShoppingCart>()
                .HasIndex(x => x.UserId);

            builder.Entity<ShoppingCartItem>()
                .HasOne(x => x.ShoppingCart)
                .WithMany(x => x.ShoppingCartItems)
                .HasForeignKey(x => x.ShoppingCartId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<ShoppingCartItem>()
                .HasOne(x => x.ProductVariant)
                .WithMany(x => x.ShoppingCartItems)
                .HasForeignKey(x => x.ProductVariantId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ShoppingCartItem>()
                .HasIndex(x => x.ShoppingCartId);

            builder.Entity<ShoppingCartItem>()
                .HasIndex(x => x.ProductVariantId);

            //====================================================
            // Cart
            //====================================================

            builder.Entity<Cart>()
                .HasOne(x => x.User)
                .WithMany(x => x.Carts)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Cart>()
                .HasIndex(x => x.UserId);

            builder.Entity<CartItem>()
                .HasOne(x => x.Cart)
                .WithMany(x => x.CartItems)
                .HasForeignKey(x => x.CartId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<CartItem>()
                .HasOne(x => x.ProductVariant)
                .WithMany(x => x.CartItems)
                .HasForeignKey(x => x.ProductVariantId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<CartItem>()
                .HasIndex(x => x.CartId);

            builder.Entity<CartItem>()
                .HasIndex(x => x.ProductVariantId);
            //====================================================
            // Specification
            //====================================================

            builder.Entity<SpecificationGroup>()
                .HasIndex(x => x.CategoryId);

            builder.Entity<Specification>()
                .HasIndex(x => x.SpecificationGroupId);

            builder.Entity<ProductSpecification>()
                .HasIndex(x => new
                {
                    x.ProductId,
                    x.SpecificationId
                })
                .IsUnique();

            builder.Entity<ProductSpecification>()
                .HasOne(x => x.Product)
                .WithMany(x => x.ProductSpecifications)
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<ProductSpecification>()
                .HasOne(x => x.Specification)
                .WithMany(x => x.ProductSpecifications)
                .HasForeignKey(x => x.SpecificationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Specification>()
                .HasOne(x => x.SpecificationGroup)
                .WithMany(x => x.Specifications)
                .HasForeignKey(x => x.SpecificationGroupId)
                .OnDelete(DeleteBehavior.Cascade);

            //====================================================
            // Tag
            //====================================================

            builder.Entity<Tag>()
                .HasIndex(x => x.Slug)
                .IsUnique();

            builder.Entity<ProductTag>()
                .HasIndex(x => new
                {
                    x.ProductId,
                    x.TagId
                })
                .IsUnique();

            builder.Entity<ProductTag>()
                .HasOne(x => x.Product)
                .WithMany(x => x.ProductTags)
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ProductTag>()
                .HasOne(x => x.Tag)
                .WithMany(x => x.ProductTags)
                .HasForeignKey(x => x.TagId)
                .OnDelete(DeleteBehavior.Restrict);

            //====================================================
            // Discount
            //====================================================

            builder.Entity<Discount>()
                .HasIndex(x => x.ProductId);

            builder.Entity<Discount>()
                .HasIndex(x => x.ProductVariantId);

            builder.Entity<Discount>()
                .HasIndex(x => x.StartDate);

            builder.Entity<Discount>()
                .HasIndex(x => x.EndDate);

            builder.Entity<Discount>()
                .HasOne(x => x.Product)
                .WithMany(x => x.Discounts)
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Discount>()
                .HasOne(x => x.ProductVariant)
                .WithMany(x => x.Discounts)
                .HasForeignKey(x => x.ProductVariantId)
                .OnDelete(DeleteBehavior.Restrict);

            //====================================================
            // Coupon
            //====================================================

            builder.Entity<Coupon>()
                .HasIndex(x => x.Code)
                .IsUnique();

            builder.Entity<Coupon>()
                .HasIndex(x => x.StartDate);

            builder.Entity<Coupon>()
                .HasIndex(x => x.EndDate);

            //====================================================
            // Favorite
            //====================================================

            builder.Entity<Favorite>()
                .HasIndex(x => new
                {
                    x.UserId,
                    x.ProductId
                })
                .IsUnique();

            builder.Entity<Favorite>()
                .HasOne(x => x.User)
                .WithMany(x => x.Favorites)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Favorite>()
                .HasOne(x => x.Product)
                .WithMany(x => x.Favorites)
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            //====================================================
            // Product Comment
            //====================================================

            builder.Entity<ProductComment>()
                .HasIndex(x => x.ProductId);

            builder.Entity<ProductComment>()
                .HasIndex(x => x.UserId);

            builder.Entity<ProductComment>()
                .HasIndex(x => x.IsApproved);

            builder.Entity<ProductComment>()
                .HasIndex(x => x.Rate);

            builder.Entity<ProductComment>()
                .HasOne(x => x.Product)
                .WithMany(x => x.ProductComments)
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ProductComment>()
                .HasOne(x => x.User)
                .WithMany(x => x.ProductComments)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            //====================================================
            // Product Question
            //====================================================

            builder.Entity<ProductQuestion>()
                .HasIndex(x => x.ProductId);

            builder.Entity<ProductQuestion>()
                .HasIndex(x => x.UserId);

            builder.Entity<ProductQuestion>()
                .HasIndex(x => x.ParentId);

            builder.Entity<ProductQuestion>()
                .HasIndex(x => x.IsApproved);

            builder.Entity<ProductQuestion>()
                .HasOne(x => x.Product)
                .WithMany(x => x.ProductQuestions)
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ProductQuestion>()
                .HasOne(x => x.User)
                .WithMany(x => x.ProductQuestions)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ProductQuestion>()
                .HasOne(x => x.Parent)
                .WithMany(x => x.Children)
                .HasForeignKey(x => x.ParentId)
                .OnDelete(DeleteBehavior.Restrict);

            //====================================================
            // Province
            //====================================================

            builder.Entity<Province>()
                .HasIndex(x => x.Name)
                .IsUnique();

            builder.Entity<Province>()
                .HasIndex(x => x.Code);

            //====================================================
            // City
            //====================================================

            builder.Entity<City>()
                .HasIndex(x => new
                {
                    x.ProvinceId,
                    x.Name
                })
                .IsUnique();

            builder.Entity<City>()
                .HasOne(x => x.Province)
                .WithMany(x => x.Cities)
                .HasForeignKey(x => x.ProvinceId)
                .OnDelete(DeleteBehavior.Restrict);

            //====================================================
            // Address
            //====================================================

            builder.Entity<Address>()
                .HasIndex(x => x.UserId);

            builder.Entity<Address>()
                .HasIndex(x => x.PostalCode);

            builder.Entity<Address>()
                .HasIndex(x => x.ProvinceId);

            builder.Entity<Address>()
                .HasIndex(x => x.CityId);

            builder.Entity<Address>()
                .HasOne(x => x.User)
                .WithMany(x => x.Addresses)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Address>()
                .HasOne(x => x.Province)
                .WithMany(x => x.Addresses)
                .HasForeignKey(x => x.ProvinceId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Address>()
                .HasOne(x => x.City)
                .WithMany(x => x.Addresses)
                .HasForeignKey(x => x.CityId)
                .OnDelete(DeleteBehavior.Restrict);

            //====================================================
            // Shipment
            //====================================================

            builder.Entity<Shipment>()
                .HasIndex(x => x.Title)
                .IsUnique();

            //====================================================
            // Order
            //====================================================

            builder.Entity<Order>()
                .HasIndex(x => x.OrderNumber)
                .IsUnique();

            builder.Entity<Order>()
                .HasIndex(x => x.UserId);

            builder.Entity<Order>()
                .HasIndex(x => x.AddressId);

            builder.Entity<Order>()
                .HasIndex(x => x.ShipmentId);

            builder.Entity<Order>()
                .HasOne(x => x.User)
                .WithMany(x => x.Orders)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Order>()
                .HasOne(x => x.Address)
                .WithMany(x => x.Orders)
                .HasForeignKey(x => x.AddressId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Order>()
                .HasOne(x => x.Shipment)
                .WithMany(x => x.Orders)
                .HasForeignKey(x => x.ShipmentId)
                .OnDelete(DeleteBehavior.Restrict);

            //====================================================
            // Order Item
            //====================================================

            builder.Entity<OrderItem>()
                .HasIndex(x => x.OrderId);

            builder.Entity<OrderItem>()
                .HasIndex(x => x.ProductVariantId);

            builder.Entity<OrderItem>()
                .HasOne(x => x.Order)
                .WithMany(x => x.OrderItems)
                .HasForeignKey(x => x.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<OrderItem>()
                .HasOne(x => x.ProductVariant)
                .WithMany(x => x.OrderItems)
                .HasForeignKey(x => x.ProductVariantId)
                .OnDelete(DeleteBehavior.Restrict);

            //====================================================
            // Payment
            //====================================================

            builder.Entity<Payment>()
                .HasIndex(x => x.OrderId);

            builder.Entity<Payment>()
                .HasIndex(x => x.UserId);

            builder.Entity<Payment>()
                .HasIndex(x => x.TrackingCode);

            builder.Entity<Payment>()
                .HasIndex(x => x.RefId);

            builder.Entity<Payment>()
                .HasIndex(x => x.Authority);

            builder.Entity<Payment>()
                .HasOne(x => x.Order)
                .WithMany(x => x.Payments)
                .HasForeignKey(x => x.OrderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Payment>()
                .HasOne(x => x.User)
                .WithMany(x => x.Payments)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            //====================================================
            // Decimal Precision
            //====================================================

            foreach (var property in builder.Model
                         .GetEntityTypes()
                         .SelectMany(t => t.GetProperties())
                         .Where(p => p.ClrType == typeof(decimal)
                                  && p.Name != nameof(Product.Rate)))
            {
                property.SetColumnType("decimal(18,2)");
            }

            builder.Entity<Product>()
                .Property(x => x.Rate)
                .HasPrecision(3, 2);

            //====================================================
            // Global Query Filter (در آینده)
            //====================================================

            //builder.Entity<Product>()
            //    .HasQueryFilter(x => !x.IsDeleted);

            //builder.Entity<Category>()
            //    .HasQueryFilter(x => !x.IsDeleted);

            //builder.Entity<Brand>()
            //    .HasQueryFilter(x => !x.IsDeleted);

            // در آینده برای Soft Delete فعال خواهد شد.
        }
    }
}