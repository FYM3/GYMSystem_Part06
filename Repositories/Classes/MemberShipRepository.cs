using GYMSystem_Part06.Context;
using GYMSystem_Part06.Entites;
using GYMSystem_Part06.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GYMSystem_Part06.Repositories.Classes
{
    public class MemberShipRepository : GenericRepository<MemberShip>, IMemberShipRepository
    {
        private readonly GymDBContext context;
        public MemberShipRepository(GymDBContext dBContext) : base(dBContext)
        {
            this.context = dBContext;
        }

    }
}
