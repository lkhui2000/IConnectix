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






    public interface ICharacterStore<User> : IDisposable
    {
        Task CreateAsync(Character c);
        Task UpdateAsync(Character c);
        Task<Character> FindAsync(string name, bool includeUsers = false);

        Task AssignCharacterRolesAsync(User user, string characterName);
        Task ClearAllRoles(User user);
    }

    public class UserCharacterStore : UserStore<ApplicationUser>, ICharacterStore<ApplicationUser>
    {
        public UserCharacterStore()
            : base(new ApplicationDbContext())
        { 
        }

        public UserCharacterStore(DbContext context) 
            : base(context)
        {
            
        }

        public async Task AssignCharacterRolesAsync(ApplicationUser user, string characterName)
        {
            var c = this.Context.Set<Character>().Include(x => x.IdentityRoles).Where(x => x.Name == characterName).FirstOrDefault();

            foreach (var r in c.IdentityRoles)
            {
                await this.AddToRoleAsync(user, r.Name);
                await this.UpdateAsync(user);
            }
        }

        public async Task ClearAllRoles(ApplicationUser user)
        {
            var roles = await this.GetRolesAsync(user);
            foreach (var role in roles) {
                await this.RemoveFromRoleAsync(user, role);
                await this.UpdateAsync(user);
            }            
        }

        public Task CreateAsync(Character c)
        {
            var context = this.Context as ApplicationDbContext;
            //if (context == null) return;

            var oRoles = c.IdentityRoles;
            c.IdentityRoles = new List<ApplicationRole>();

            context.Characters.Add(c);
            //context.SaveChanges();

            oRoles.ToList().ForEach(x =>
            {
                var r = context.Roles.Find(x.Id);
                if (r == null) return;
                c.IdentityRoles.Add(r as ApplicationRole);
            });

            return context.SaveChangesAsync();
        }

        public Task<Character> FindAsync(string name, bool includeUsers = false)
        {
            var context = this.Context as ApplicationDbContext;

            var query = context.Characters
                .Include(x => x.IdentityRoles);
            if (includeUsers)
                query = query.Include(x => x.ApplicationUsers);

            return query.Where(x => x.Name == name).FirstOrDefaultAsync();
        }

        public Task UpdateAsync(Character character)
        {
            var c = this.Context as ApplicationDbContext;
            //if (c == null) return new Task();

            var tempRoles = character.IdentityRoles.Select(x => x.Id);
            character.IdentityRoles = new List<ApplicationRole>();

            c.Characters.Attach(character);
            c.Entry(character).State = EntityState.Modified;
            c.Entry(character).Collection(x => x.IdentityRoles).Load();

            var roles = c.Roles.Where(x => tempRoles.Any(z => z == x.Id)).ToList();


            var dels = character.IdentityRoles.Except(roles);
            var adds = roles.Except(character.IdentityRoles);

            adds.ToList().ForEach(x => character.IdentityRoles.Add(x as ApplicationRole));
            dels.ToList().ForEach(x => character.IdentityRoles.Remove(x as ApplicationRole));

            return c.SaveChangesAsync();
        }
    }


    public class ApplicationCharacterManager : IDisposable
    {
        private bool _disposed;
        public ApplicationCharacterManager(ICharacterStore<ApplicationUser> store)
        {
            this.Store = store;
        }

        //public async virtual Task<IdentityResult> AssignCharacterRolesAsync(ApplicationUser user, string characterName)
        //{
        //    this.Store.AssignCharacterRolesAsync(user, characterName)
        //}

        public async virtual Task<IdentityResult> CreateAsync(Character character)
        {
            try
            {
                await this.Store.CreateAsync(character);
                return IdentityResult.Success;
            }
            catch (Exception e) { 
                e.LogIt("Failed to create Character.");
                return new IdentityResult("Failed to create Character.");
            }
        }

        public async virtual Task<IdentityResult> UpdateAsync(Character character)
        {
            try {
                await this.Store.UpdateAsync(character);

                var userStore = this.Store as UserStore<ApplicationUser>;

                if (userStore == null) return IdentityResult.Success;

                var withUsers = await this.Store.FindAsync(character.Name, true);
                foreach (var user in withUsers.ApplicationUsers)
                {
                    await this.Store.ClearAllRoles(user);
                    await this.Store.AssignCharacterRolesAsync(user, character.Name); 
                }
                //withUsers.ApplicationUsers.ToList().ForEach(async x =>
                //{
                //    await this.Store.ClearAllRoles(x);
                //    await this.Store.AssignCharacterRolesAsync(x, character.Name);
                //});
                
                return IdentityResult.Success;
            }
            catch (Exception e)
            {
                e.LogIt("Failed to update Character.");
                return new IdentityResult("Failed to update Character.");
            }
        }

        public Task<Character> FindByNameAsync(string name)
        {
            try {
                return this.Store.FindAsync(name, false);
            }
            catch (Exception e)
            {
                e.LogIt("Failed to find Character.");
                return null;
            }
        }

        public Character FindByName(string name)
        {
            return this.FindByNameAsync(name).Result;
        }

        public static ApplicationCharacterManager Create(IdentityFactoryOptions<ApplicationCharacterManager> options, IOwinContext context)
        {
            var manager = new ApplicationCharacterManager(new UserCharacterStore(context.Get<ApplicationDbContext>()));
            return manager;
        }

        public ICharacterStore<ApplicationUser> Store { get; set; }

        public void Dispose()
        {
            this.Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing && !this._disposed)
            {
                this.Store.Dispose();
            }
            this._disposed = true;
        }
    }

    public class ApplicationUserManager : UserManager<ApplicationUser>
    {
        public ApplicationUserManager(IUserStore<ApplicationUser> store)
            : base(store)
        {
        }
        public ApplicationUserManager()
            //: base(new UserStore<ApplicationUser>(new ApplicationDbContext()))
            : base(new UserCharacterStore(new ApplicationDbContext()))
        {
        }

        public override async Task<IdentityResult> CreateAsync(ApplicationUser user, string password)
        {
            var result =  await base.CreateAsync(user, password);
            if (result == IdentityResult.Success)
            {
                var cstore = this.Store as ICharacterStore<ApplicationUser>;

                if (cstore != null && !string.IsNullOrEmpty(user.CharacterName))
                    await cstore.AssignCharacterRolesAsync(user, user.CharacterName);
                return IdentityResult.Success;
            }
            return result;
        }

        public override async Task<IdentityResult> UpdateAsync(ApplicationUser user)
        {
            var result = await base.UpdateAsync(user);
            if (result == IdentityResult.Success)
            {
                var cstore = this.Store as ICharacterStore<ApplicationUser>;
                if (cstore != null & !string.IsNullOrEmpty(user.CharacterName)) {
                    await cstore.ClearAllRoles(user);
                    await cstore.AssignCharacterRolesAsync(user, user.CharacterName);
                }
                return IdentityResult.Success;
            }
            return result;
        }


        public static ApplicationUserManager Create(IdentityFactoryOptions<ApplicationUserManager> options, IOwinContext context)
        {

            var manager = new ApplicationUserManager(new UserCharacterStore(context.Get<ApplicationDbContext>()));

            // Configure validation logic for usernames
            manager.UserValidator = new UserValidator<ApplicationUser>(manager)
            {
                AllowOnlyAlphanumericUserNames = false,
                RequireUniqueEmail = false,
            };

            // Configure validation logic for passwords
            manager.PasswordValidator = new PasswordValidator
            {
                RequiredLength = 6,
                //RequireNonLetterOrDigit = true,
                //RequireDigit = true,
                //RequireLowercase = true,
                //RequireUppercase = true,
            };

            // Configure user lockout defaults
            manager.UserLockoutEnabledByDefault = true;
            manager.DefaultAccountLockoutTimeSpan = TimeSpan.FromMinutes(15);
            manager.MaxFailedAccessAttemptsBeforeLockout = 5;

            // Register two factor authentication providers. This application uses Phone and Emails as a step of receiving a code for verifying the user
            // You can write your own provider and plug it in here.
            manager.RegisterTwoFactorProvider("Phone Code", new PhoneNumberTokenProvider<ApplicationUser>
            {
                MessageFormat = "Your security code is {0}"
            });
            manager.RegisterTwoFactorProvider("Email Code", new EmailTokenProvider<ApplicationUser>
            {
                Subject = "Security Code",
                BodyFormat = "Your security code is {0}"
            });
            //manager.EmailService = new EmailService();
            //manager.SmsService = new SmsService();
            var dataProtectionProvider = options.DataProtectionProvider;
            if (dataProtectionProvider != null)
            {
                manager.UserTokenProvider =
                    new DataProtectorTokenProvider<ApplicationUser>(dataProtectionProvider.Create("ASP.NET Identity"));
            }

            return manager;
        }

    }

    public class ApplicationRoleManager : RoleManager<ApplicationRole>
    {
        public ApplicationRoleManager()
            : this(new RoleStore<ApplicationRole>(new ApplicationDbContext()))
        {
        }
        public ApplicationRoleManager(IRoleStore<ApplicationRole, string> roleStore)
            : base(roleStore)
        {
        }

        public static ApplicationRoleManager Create(IdentityFactoryOptions<ApplicationRoleManager> options, IOwinContext context)
        {
            return new ApplicationRoleManager(new RoleStore<ApplicationRole>(context.Get<ApplicationDbContext>()));
        }
    }
}
