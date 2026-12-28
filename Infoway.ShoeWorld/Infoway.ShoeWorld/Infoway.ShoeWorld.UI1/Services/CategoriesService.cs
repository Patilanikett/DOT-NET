using Infoway.ShoeWorld.Models;
using Infoway.ShoeWorld.UI1.Models;
using Infoway_ShoeWorld.Repository;

public class CategoriesService
{
    private readonly ICommonRepository<Category> _categoryRepository;

    public CategoriesService(ICommonRepository<Category> Repository)
    {
        _categoryRepository = Repository;
    }

    public async Task<List<Category>> GetAllCategoriesAsync()
    {
        return await _categoryRepository.GetAllAsync();
    }

    public async Task<Category> GetCategoryDetailsAsync(int id)
    {
        return await _categoryRepository.GetDetailsAsync(id);
    }

    public async Task<int> RegisterCategory(Category category)
    {
        return await _categoryRepository.InsertAsync(category);
    }

    public async Task<int> ModifyCategory(Category category)
    {
        return await _categoryRepository.UpdateAsync(category);
    }

    public async Task<int> RemoveCategory(int id)
    {
        return await _categoryRepository.DeleteAsync(id);
    }
}