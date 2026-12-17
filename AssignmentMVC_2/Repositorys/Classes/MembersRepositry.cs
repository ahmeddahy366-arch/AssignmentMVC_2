using Assignment_MVC_2.Context;
using Assignment_MVC_2.Entity;
using AssignmentMVC_2.Repositorys.Interface;
using AssignmentMVC_2.ViewModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Linq.Expressions;

namespace AssignmentMVC_2.Repositorys.Classes
{
    public class MembersRepositry: GenericInterface<Member>, IMembersRepositry
    {
        private readonly GymDbContext _context;

        public MembersRepositry(GymDbContext context):base(context)
        {
            _context = context;
        }

      
        }
    }
    

