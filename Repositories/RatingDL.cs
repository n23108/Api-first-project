using AutoMapper;
using DTOs;
using Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public class RatingDL : IRatingDL
    {

        private readonly ManagementDbContext _dbContext;
        private readonly IMapper _mapper;

        public RatingDL(ManagementDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        
        public async Task<Rating> AddRating(Rating newRating)
        {
            await _dbContext.Ratings.AddAsync(newRating);
            await _dbContext.SaveChangesAsync();
            return newRating;
        }

        

    }
}
