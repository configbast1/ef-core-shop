using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace ShopRepository.Repositories;

/// <summary>Універсальний репозиторій з операціями CRUD.</summary>
public class Repository<T> where T : class
{
    protected readonly ShopContext Db;
    protected readonly DbSet<T> Set;

    public Repository(ShopContext db)
    {
        Db = db;
        Set = db.Set<T>();
    }

    /// <summary>Create: додає запис.</summary>
    public T Add(T entity)
    {
        Set.Add(entity);
        Db.SaveChanges();
        return entity;
    }

    /// <summary>Read: запис за ключем (без Include).</summary>
    public T? GetById(int id) => Set.Find(id);

    /// <summary>Read: усі записи (без Include).</summary>
    public List<T> GetAll() => Set.ToList();

    /// <summary>Update: зберігає зміни запису.</summary>
    public void Update(T entity)
    {
        Set.Update(entity);
        Db.SaveChanges();
    }

    /// <summary>Delete: видаляє запис за ключем.</summary>
    public bool Delete(int id)
    {
        var e = Set.Find(id);
        if (e == null) return false;
        Set.Remove(e);
        Db.SaveChanges();
        return true;
    }

    /// <summary>Явне завантаження колекції зв'язаних записів.</summary>
    public void LoadCollection<TRel>(T entity, Expression<Func<T, IEnumerable<TRel>>> nav) where TRel : class
        => Db.Entry(entity).Collection(nav).Load();

    /// <summary>Явне завантаження одного зв'язаного запису.</summary>
    public void LoadReference<TRel>(T entity, Expression<Func<T, TRel?>> nav) where TRel : class
        => Db.Entry(entity).Reference(nav).Load();
}