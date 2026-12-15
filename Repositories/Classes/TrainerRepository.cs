using GYMSystem_Part06.Context;
using GYMSystem_Part06.Entites;
using GYMSystem_Part06.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GYMSystem_Part06.Repositories.Classes
{
    public class TrainerRepository : GenericRepository<Trainer>, ITrainerRepository
    {
        private readonly GymDBContext gymDBContext;

        public TrainerRepository(GymDBContext gymDBContext) :base(gymDBContext)
        {
            this.gymDBContext = gymDBContext;
        }

    }
}
