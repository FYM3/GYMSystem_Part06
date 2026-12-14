using GYMSystem_Part06.Entites.Enums;

namespace GYMSystem_Part06.Entites
{
    public class Trainer : GymUser
    {
        public Specialties Specailty { get; set; }
        public ICollection<Session> Sessions { get; set; } = default!;
    }
}
