using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace nnnnn.FolderName
{
    public partial class UsersHashDB : DbContext
    {
        public UsersHashDB()
            : base("name=UsersHashDB")
        {
        }

        public virtual DbSet<UsersHash> UsersHash { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
        }
    }
}
