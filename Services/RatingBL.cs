using DTOs;
using Entities;
using Repositories;
using Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace services
{
    public class RatingBL : IRatingBL
    {
        private readonly IRatingDL _ratingDL;
        public RatingBL(IRatingDL ratingDL)
        {
            _ratingDL = ratingDL;
        }
      

        public Task<Rating> AddRating(Rating newRating) => _ratingDL.AddRating(newRating);
    }
}
