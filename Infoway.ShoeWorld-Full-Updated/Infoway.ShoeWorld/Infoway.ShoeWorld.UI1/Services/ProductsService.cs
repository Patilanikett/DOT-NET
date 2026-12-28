using Infoway.ShoeWorld.Models;
using Infoway_ShoeWorld.Repository;
namespace Infoway.ShoeWorld.UI.Services;
public class ProductsService
{
    private readonly ICommonRepository<Product> repo;
    public ProductsService(ICommonRepository<Product> repo)=>this.repo=repo;
    public Task<List<Product>> GetAllProductsAsync()=>repo.GetAllAsync();
    public Task<Product?> GetProductDetailsAsync(int id)=>repo.GetDetailsAsync(id);
    public Task<int> RegisterProduct(Product p)=>repo.InsertAsync(p);
    public Task<int> ModifyProduct(Product p)=>repo.UpdateAsync(p);
    public Task<int> RemoveProduct(int id)=>repo.DeleteAsync(id);
}
