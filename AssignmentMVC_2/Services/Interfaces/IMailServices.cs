using AssignmentMVC_2.Temblet;

namespace AssignmentMVC_2.Services.Interfaces
{
    public interface IMailServices
    {
       public Task SendEmail(Email email );
    }
}
