using Assignment_MVC_2.Context;
using Assignment_MVC_2.Entity;
using AssignmentMVC_2.Repositorys.Interface;
using AssignmentMVC_2.ViewModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Linq.Expressions;

namespace AssignmentMVC_2.Repositorys.Classes
{
    public class MembersRepositry : IMembersRepositry
    {
        private readonly GymDbContext _context;

        public MembersRepositry(GymDbContext context)
        {
            _context = context;
        }

        public Task<int> AddMemberAsync(Member member, CancellationToken ct = default)
        {
            _context.Members.Add(member);
            return SaveChangesAsync(ct);

        }

        public async Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default)
        {
            return await _context.Members.AnyAsync(predicate, ct);
        }

        public async Task<bool> Delete(int id, CancellationToken ct = default)
        {
            var resualt = await _context.Members.FindAsync(id,ct);
            _context.Remove(resualt);
           
           return await SaveChangesAsync()>0;
        }

        public async Task<Member?> GetMemberById(int id, CancellationToken ct = default)
        {
            return await _context.Members.FindAsync(id, ct);
        }

        public async Task<Member?> GetMemberByIdAsync(int id, CancellationToken ct = default)
        {
            return await _context.Members.Include(m => m.MemberShip).ThenInclude(m=>m.Plan).FirstOrDefaultAsync(m => m.Id == id, ct);
        }

      

        public async Task<bool> UpdateMemberAsync(Member member, CancellationToken ct = default)
        {
            _context.Members.Update(member);
           return await  SaveChangesAsync() > 0;


        }

        async Task<IEnumerable<Member>> IMembersRepositry.GetMembersAsync(CancellationToken ct)
        {
            return await _context.Members.AsNoTracking().ToListAsync(ct);
        }
        private async Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            try
            {
                return await _context.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
        }
    }
    }

