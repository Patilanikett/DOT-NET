
using Infoway.ShoeWorld.Dal;
using Microsoft.EntityFrameworkCore;

namespace Infoway_ShoeWorld.Repository;

public class CommonRepository<T> : ICommonRepository<T>
    where T : class
{
    private readonly ShoeWorldDbContext db;

    public CommonRepository(ShoeWorldDbContext db)
    {
        this.db = db;
    }

    public Task<List<T>> GetAllAsync()
    {
        return db.Set<T>().AsNoTracking().ToListAsync();
    }

    public async Task<T?> GetDetailsAsync(int id)
    {
        return await db.Set<T>().FindAsync(id);
    }

    public async Task<int> InsertAsync(T item)
    {
        db.Set<T>().Add(item);
        return await db.SaveChangesAsync();
    }

    public async Task<int> UpdateAsync(T item)
    {
        db.Set<T>().Update(item);
        return await db.SaveChangesAsync();
    }

    public async Task<int> DeleteAsync(int id)
    {
        var item = await db.Set<T>().FindAsync(id);

        if (item == null)
            return 0;

        db.Set<T>().Remove(item);

        return await db.SaveChangesAsync();
    }
}
