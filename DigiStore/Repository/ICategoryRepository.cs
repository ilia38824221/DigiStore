using DigiStore.Models;

namespace DigiStore.Repository
{
    public interface ICategoryRepository
    {
        List<Category> GetAll();

        Category? GetById(int id);

        List<Category> GetParents();

        void Add(Category category);

        void Update(Category category);

        void Delete(Category category);

        bool ExistSlug(string slug, int id = 0);

        void Save();
    }
}