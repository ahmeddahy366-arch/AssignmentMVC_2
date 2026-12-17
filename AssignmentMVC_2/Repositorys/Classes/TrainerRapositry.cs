using Assignment_MVC_2.Context;
using Assignment_MVC_2.Entity;
using AssignmentMVC_2.Repositorys.Interface;
using AssignmentMVC_2.ViewModel;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace AssignmentMVC_2.Repositorys.Classes
{
    public class TrainerRapositry : GenericInterface<Trainer>, ITrainerRapositry
    {
        private readonly GymDbContext context;

        public TrainerRapositry(GymDbContext context):base(context)
        {
            this.context = context;
        }



    }
    
}
