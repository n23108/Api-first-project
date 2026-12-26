using Entities;

namespace services
{
    public interface IRatingBL
    {
        Task<Rating> AddRating(Rating newRating);
        
    }
}