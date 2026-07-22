using DigiStore.Models;

namespace DigiStore.Repository
{
    public interface IUnitOfWork : IDisposable
    {
        #region Catalog

        IGenericRepository<Category> Categories { get; }

        IGenericRepository<Brand> Brands { get; }

        IGenericRepository<Product> Products { get; }

        IGenericRepository<ProductVariant> ProductVariants { get; }

        IGenericRepository<ProductImage> ProductImages { get; }

        IGenericRepository<Color> Colors { get; }

        IGenericRepository<Guarantee> Guarantees { get; }

        #endregion

        #region Specifications

        IGenericRepository<SpecificationGroup> SpecificationGroups { get; }

        IGenericRepository<Specification> Specifications { get; }

        IGenericRepository<ProductSpecification> ProductSpecifications { get; }
        IGenericRepository<Cart> Carts { get; }
        IGenericRepository<CartItem> CartItems { get; }

       

        #endregion

        #region Address

        IGenericRepository<Province> Provinces { get; }

        IGenericRepository<City> Cities { get; }

        IGenericRepository<Address> Addresses { get; }

        #endregion

        int Save();

        Task<int> SaveAsync();
    }
}