
namespace SkillLinkApp.Models.Interface
{
    public interface IRepository<T> where T : class
    {
        List<T> GetAll();

        T GetById(object id);

        void Add(T entity);

        void Update(T entity, object id);

        void Delete(object id);
    }
}
