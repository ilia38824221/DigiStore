using DigiStore.Data;
using DigiStore.Models;
using Microsoft.EntityFrameworkCore;

namespace DigiStore.Repository
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _context;

        public CategoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public List<Category> GetAll()
        {
            return _context.Categories
                .Where(x => !x.IsDeleted)
                .Include(x => x.Parent)
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Title)
                .ToList();
        }
        public Category? GetById(int id)
        {
            return _context.Categories
                .Include(x => x.Parent)
                .FirstOrDefault(x => x.Id == id && !x.IsDeleted);
        }

        public List<Category> GetParents()
        {
            return _context.Categories
                .Where(x => x.ParentId == null)
                .OrderBy(x => x.Title)
                .ToList();
        }

        public void Add(Category category)
        {
            _context.Categories.Add(category);
        }

        public void Update(Category category)
        {
            _context.Categories.Update(category);
        }

        public void Delete(Category category)
        {
            category.IsDeleted = true;
            category.UpdateDate = DateTime.Now;

            _context.Categories.Update(category);
        }

        public bool ExistSlug(string slug, int id = 0)
        {
            return _context.Categories
                .Any(x => x.Slug == slug && x.Id != id);
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}