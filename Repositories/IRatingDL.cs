using Entities;

namespace Repositories
{
    public interface IRatingDL
    {
        Task<Rating> AddRating(Rating newRating);
      
    }
}