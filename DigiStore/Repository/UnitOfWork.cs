using DigiStore.Data;
using DigiStore.Models;

namespace DigiStore.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }

        #region Catalog

        private GenericRepository<Category>? _categories;
        public IGenericRepository<Category> Categories
            => _categories ??= new GenericRepository<Category>(_context);

        private GenericRepository<Brand>? _brands;
        public IGenericRepository<Brand> Brands
            => _brands ??= new GenericRepository<Brand>(_context);

        private GenericRepository<Product>? _products;
        public IGenericRepository<Product> Products
            => _products ??= new GenericRepository<Product>(_context);

        private GenericRepository<ProductVariant>? _productVariants;
        public IGenericRepository<ProductVariant> ProductVariants
            => _productVariants ??= new GenericRepository<ProductVariant>(_context);

        private GenericRepository<ProductImage>? _productImages;
        public IGenericRepository<ProductImage> ProductImages
            => _productImages ??= new GenericRepository<ProductImage>(_context);

        private GenericRepository<Color>? _colors;
        public IGenericRepository<Color> Colors
            => _colors ??= new GenericRepository<Color>(_context);

        private GenericRepository<Guarantee>? _guarantees;
        public IGenericRepository<Guarantee> Guarantees
            => _guarantees ??= new GenericRepository<Guarantee>(_context);

        #endregion

        #region Specifications

        private GenericRepository<SpecificationGroup>? _specificationGroups;
        public IGenericRepository<SpecificationGroup> SpecificationGroups
            => _specificationGroups ??= new GenericRepository<SpecificationGroup>(_context);

        private GenericRepository<Specification>? _specifications;
        public IGenericRepository<Specification> Specifications
            => _specifications ??= new GenericRepository<Specification>(_context);

        private GenericRepository<ProductSpecification>? _productSpecifications;
        public IGenericRepository<ProductSpecification> ProductSpecifications
            => _productSpecifications ??= new GenericRepository<ProductSpecification>(_context);

        #endregion

        #region Address

        private GenericRepository<Province>? _provinces;
        public IGenericRepository<Province> Provinces
            => _provinces ??= new GenericRepository<Province>(_context);

        private GenericRepository<City>? _cities;
        public IGenericRepository<City> Cities
            => _cities ??= new GenericRepository<City>(_context);

        private GenericRepository<Address>? _addresses;
        public IGenericRepository<Address> Addresses
            => _addresses ??= new GenericRepository<Address>(_context);
        private GenericRepository<Cart>? _carts;

        public IGenericRepository<Cart> Carts
            => _carts ??= new GenericRepository<Cart>(_context);

        private GenericRepository<CartItem>? _cartItems;

        public IGenericRepository<CartItem> CartItems
            => _cartItems ??= new GenericRepository<CartItem>(_context);



        #endregion

        public int Save()
        {
            return _context.SaveChanges();
        }

        public async Task<int> SaveAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}