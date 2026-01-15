using Microsoft.EntityFrameworkCore;
using Restaurant.Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


using System.Threading.Tasks;

namespace Restaurant.DAL
{
    public class RestaurantDBContext : DbContext
    {
        public RestaurantDBContext(DbContextOptions<RestaurantDBContext> options) : base(options)
        {
        }
        public DbSet<Category> Categories { get; set; }

    }
}
