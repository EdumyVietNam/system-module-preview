using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services
{
    public class VideoService : EntityServices<Video>, IVideoService
    {
        public VideoService(IVideoRepository repository) : base(repository)
        {
        }
    }
}
