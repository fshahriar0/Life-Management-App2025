using LMA25.Application;
using LMA25.Domain;
using Microsoft.EntityFrameworkCore;

namespace LMA25.Infrastructure;
public class AppDbContext:DbContext{
    public DbSet<Note> Notes=>Set<Note>();
    public DbSet<WeatherSnapshot> Weather=>Set<WeatherSnapshot>();
    public DbSet<PhotoInfo> Photos=>Set<PhotoInfo>();
    public AppDbContext(DbContextOptions<AppDbContext> options):base(options){}
}
public class EfRepository<T>:IRepository<T> where T:class{
    private readonly AppDbContext _db; private readonly DbSet<T> _set;
    public EfRepository(AppDbContext db){_db=db; _set=db.Set<T>();}
    public async Task<T> AddAsync(T e, CancellationToken ct=default){_set.Add(e); await _db.SaveChangesAsync(ct); return e;}
    public async Task<T?> GetAsync(Guid id, CancellationToken ct=default)=>await _set.FindAsync(new object?[]{id}, ct);
    public async Task<IReadOnlyList<T>> ListAsync(int skip=0,int take=100,CancellationToken ct=default)=>await _set.Skip(skip).Take(take).AsNoTracking().ToListAsync(ct);
    public async Task<T?> UpdateAsync(Guid id,T entity,CancellationToken ct=default){var cur=await _set.FindAsync(new object?[]{id}, ct); if(cur is null) return null; _db.Entry(cur).CurrentValues.SetValues(entity); await _db.SaveChangesAsync(ct); return cur;}
    public async Task<bool> DeleteAsync(Guid id,CancellationToken ct=default){var cur=await _set.FindAsync(new object?[]{id}, ct); if(cur is null) return false; _set.Remove(cur); await _db.SaveChangesAsync(ct); return true;}
}
