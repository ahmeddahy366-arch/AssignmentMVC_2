using Assignment_MVC_2.Entity;
using AssignmentMVC_2.ViewModel;
using System.Linq.Expressions;

namespace AssignmentMVC_2.Repositorys.Interface
{
    public interface IMembersRepositry : IGenericIntreface<Member>
    {
        Task<string>? GetPhotoAsync(int id,CancellationToken ct=default);
    }
}