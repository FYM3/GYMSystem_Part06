using GYMSystem_Part06.Context;
using GYMSystem_Part06.Entites;
using GYMSystem_Part06.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GYMSystem_Part06.Repositories.Classes
{
    public class MemberRepository : GenericRepository<Member>, IMemberRepository
    {
        private readonly GymDBContext gymDBContext;

        public MemberRepository(GymDBContext gymDBContext) : base(gymDBContext)
        {
            this.gymDBContext = gymDBContext;
        }

        
    }
}
