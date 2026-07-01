using AutoMapper;

namespace Presentation.Extensions.AutoMapper
{
    public class AutoMapperConfiguration : Profile
    {
        public AutoMapperConfiguration()
        : this("MyProfile")
        {
        }

        protected AutoMapperConfiguration(string profileName)
        : base(profileName)
        {
        }
    }
}
