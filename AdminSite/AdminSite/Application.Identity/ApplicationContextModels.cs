
namespace IConnectix.Application.Identity
{
    using Microsoft.AspNet.Identity;
    using Microsoft.AspNet.Identity.EntityFramework;
    using Microsoft.Owin.Security;
    using System.Web;
    using System;
    using Microsoft.AspNet.Identity.Owin;
    using Microsoft.Owin;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity;
    using System.Collections.Generic;
    using IConnectix.CommonLibrary.Extensions;
    using System.Linq;
    using System.Threading.Tasks;


    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext()
            : base("IdentityConnection")
        {
        }

        protected override void OnModelCreating(System.Data.Entity.DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Character>()
                .HasMany(x => x.IdentityRoles)
                .WithMany(x => x.Characters)
                .Map(x =>
                {
                    x.MapLeftKey("CharacterName");
                    x.MapRightKey("RoleId");
                    x.ToTable("CharacterRole");
                });

            base.OnModelCreating(modelBuilder);
        }

        public static ApplicationDbContext Create()
        {

            return new ApplicationDbContext();
        }
        public DbSet<Character> Characters { get; set; }
    }



    public class ApplicationRole : IdentityRole
    {
        public ApplicationRole()
            : base()
        {
            this.Characters = new HashSet<Character>();
        }
        public ApplicationRole(string name)
            : base(name)
        {
            this.Characters = new HashSet<Character>();
        }
        public string ApplicationName { get; set; }

        public bool Selectable { get; set; }


        public virtual ICollection<Character> Characters { get; set; }
    }

    public class ApplicationUser : IdentityUser
    {
        public string ApplicationName { get; set; }

        public bool Active { get; set; }

        [MaxLength(50)]
        public string CharacterName { get; set; }

        [ForeignKey("CharacterName")]
        public Character Character { get; set; }

    }

    [Table("Character")]
    public class Character
    {
        public Character()
        {
            this.IdentityRoles = new HashSet<ApplicationRole>();
        }

        [Key]
        [MaxLength(50)]
        [Column("Name", TypeName = "nvarchar")]
        public string Name { get; set; }
        public string Names { get; set; }

        public string Descriptions { get; set; }

        public virtual ICollection<ApplicationRole> IdentityRoles { get; set; }

        public virtual ICollection<ApplicationUser> ApplicationUsers { get; set; }
    }
}
