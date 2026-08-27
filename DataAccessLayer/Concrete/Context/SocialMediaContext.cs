using Core.Entities;
using Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Concrete.Content
{
    public class SocialMediaContext : DbContext

    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=CEREN\SQLEXPRESS;Database=SocialMediaKamp;Trusted_Connection=true;TrustServerCertificate=true");
        }

        public DbSet<User> Users {get; set;}
        public DbSet<UserImage> UserImages {get; set;}
        public DbSet<UserOperationClaim> UserOperationClaims {get; set;}
        public DbSet<OperatonClaim> OperationClaims { get; set; }
        public DbSet<Article> Articles {get; set;}
        public DbSet<Comment> Comments {get; set;}
        public DbSet<Topic> Topics {get; set;}
        
    }
   
}
