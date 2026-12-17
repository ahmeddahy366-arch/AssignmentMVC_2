using Assignment_MVC_2.Context;
using Assignment_MVC_2.Entity;
using AssignmentMVC_2.Repositorys.Interface;
using AssignmentMVC_2.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AssignmentMVC_2.Repositorys.Classes
{
    public class SessionRepositry: GenericInterface<Session>,ISessionRepositry
    {
        private readonly GymDbContext _gymDb;

        public SessionRepositry( GymDbContext gymDb):base (gymDb)
        {
            this._gymDb = gymDb;
        }

        public async Task<IEnumerable<Session>> GetSessionWithTrainerAsync(CancellationToken ct = default)
        {
           return await  _gymDb.Sessions.Include(t => t.Trainer).AsNoTracking().ToListAsync(ct);
        }

        public async Task<Session?> GetSessionWithTrainerById(int id, CancellationToken ct = default)
        {
            return await _gymDb.Sessions.Include(t => t.Trainer).FirstOrDefaultAsync(s=>s.Id==id,ct);
        }
    }
}
