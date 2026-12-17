using Assignment_MVC_2.Entity;

namespace AssignmentMVC_2.Repositorys.Interface
{
    public interface ISessionRepositry:IGenericIntreface<Session>
    {
        Task<IEnumerable<Session>> GetSessionWithTrainerAsync(CancellationToken ct = default);
        Task<Session?> GetSessionWithTrainerById(int id, CancellationToken ct = default);
       

    }
}
