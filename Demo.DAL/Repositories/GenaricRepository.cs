using System;
using System.Linq.Expressions;

namespace Demo.DAL.Repositories;

public class GenaricRepository<TEntity>(ApplicationDbContext context) 
    : IGenericRepository<TEntity>
    where TEntity : BaseEntity
{
    protected readonly ApplicationDbContext _context = context;

    //Get
    public TEntity? GetById(int Id) => _context.Set<TEntity>().Find(Id);

    //GetAll
    public IEnumerable<TEntity> GetAll(bool withTracking = false)
        => withTracking ? _context.Set<TEntity>().Where(d => !d.IsDeleted).ToList() :
        _context.Set<TEntity>().AsNoTracking().Where(d => !d.IsDeleted).ToList();

    //Add
    public int Add(TEntity entity)
    {
        _context.Set<TEntity>().Add(entity);
        return _context.SaveChanges();
    }

    //Update
    public int Update(TEntity entity)
    {
        _context.Set<TEntity>().Update(entity);
        return _context.SaveChanges();
    }

    //Delete
    public int Delete(TEntity entity)
    {
        _context.Set<TEntity>().Remove(entity);
        return _context.SaveChanges();
    }

    public IEnumerable<TResult> GetAll<TResult>(Expression<Func<TEntity, TResult>> selector,
               Expression<Func<TEntity,bool>> predicate,
        params Expression<Func<TEntity, object>>[] includes)
    {
        IQueryable<TEntity> query = _context.Set<TEntity>();
        foreach (var include in includes)
            query.Include(include);
        return query
            .AsNoTracking()
            .Where(predicate)
            .Select(selector)
            .ToList();
    }


    // public IQueryable<TEntity> GetAllQueryable() 
    //     => _context.Set<TEntity>().AsNoTracking().Where(d => !d.IsDeleted);

}
