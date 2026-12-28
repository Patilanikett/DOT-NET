using Infoway.ShoeWorld.UI1.Models;
using Infoway_ShoeWorld.Repository;
namespace Infoway.ShoeWorld.UI.Services;
public class CategoriesService
{
    private readonly ICommonRepository<Category> repo;
    public CategoriesService(ICommonRepository<Category> repo)=>this.repo=repo;
    public Task<List<Category>> GetAllCategoriesAsync()=>repo.GetAllAsync();
    public Task<Category?> GetAllCategoryDetailsAsync(int id)=>repo.GetDetailsAsync(id);
    public Task<int> RegisterCategory(Category c)=>repo.InsertAsync(c);
    public Task<int> ModifyCategory(Category c)=>repo.UpdateAsync(c);
    public Task<int> RemoveCategory(int id)=>repo.DeleteAsync(id);
}
