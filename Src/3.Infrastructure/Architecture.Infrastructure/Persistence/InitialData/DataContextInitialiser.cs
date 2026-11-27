//using Architecture.Domain.Aggregates.Security;
//using Architecture.Domain.Aggregates.Setting;
//using Architecture.Infrastructure.Identity.Entities;
//using Architecture.SharedKernel.Primitives;
//using Microsoft.Extensions.Logging;

//namespace Architecture.Infrastructure.Persistence.InitialData;

//public class DataContextInitialiser
//{
//    private readonly ILogger<DataContextInitialiser> _logger;
//    private readonly DatabaseContext _context;
//    private readonly UserManager<UserEntity> _userManager;
//    private readonly RoleManager<RoleEntity> _roleManager;

//    public DataContextInitialiser(
//        ILogger<DataContextInitialiser> logger,
//        DatabaseContext context,
//        UserManager<UserEntity> userManager,
//        RoleManager<RoleEntity> roleManager)
//    {
//        _logger = logger;
//        _context = context;
//        _userManager = userManager;
//        _roleManager = roleManager;
//    }

//    public async Task InitialiseAsync()
//    {
//        try
//        {
//            await _context.Database.MigrateAsync();
//        }
//        catch (Exception ex)
//        {
//            _logger.LogError(ex, "An error occurred while initialising the database.");
//            throw;
//        }
//    }

//    public async Task SeedAsync()
//    {
//        try
//        {
//            await SeedSeedMenuAsync();
//            await SeedOrganizationAsync();
//            await SeedRolesAsync();
//            await SeedUsersAsync();
//        }
//        catch (Exception ex)
//        {
//            _logger.LogError(ex, "An error occurred while seeding the database.");
//            throw;
//        }
//    }

//    private async Task SeedOrganizationAsync()
//    {
//        if (!await _context.Set<OrganizationEntity>().AnyAsync())
//        {
//            var organization = OrganizationEntity.Create("بدون سازمان", null);

//            await _context.Set<OrganizationEntity>().AddAsync(organization);
//            await _context.SaveChangesAsync();
//        }
//    }
//    private async Task SeedSeedMenuAsync()
//    {
//        if (!await _context.Menus.AnyAsync())
//        {
//            //MenuEntity dashboard = MenuEntity.Create(new("داشبورد", "SecurityManagement", "home", null, null, 1, MenuLevelEnum.Sub));
//            //dashboard.AddChild(new("پیشفرض", "Default", null, "/dashboard/default", 1, MenuLevelEnum.Link));
//            //dashboard.AddChild(new("تجاری", "Ecommerce", null, "/dashboard/ecommerce", 2, MenuLevelEnum.Link));
//            //dashboard.AddChild(new("پروژه", "Project", null, "/dashboard/project-deshboard", 3, MenuLevelEnum.Link));
//            //await _context.Set<MenuEntity>().AddAsync(dashboard);

//            //MenuEntity security = MenuEntity.Create(new("مدیریت امنیت", "SecurityManagement", "widget", null, null, 2, MenuLevelEnum.Sub));

//            //security.AddChild(new("منو ها", "MenuManagement", null, "/security/menu-management", 1, MenuLevelEnum.Link));
//            //security.AddChild(new("کاربران", "UserManagement", null, "/security/user-management", 2, MenuLevelEnum.Link));
//            //security.AddChild(new("نقش ها", "RoleManagement", null, "/security/role-management", 3, MenuLevelEnum.Link));
//            //security.AddChild(new("گروه های کاربری", "GroupManagement", null, "/security/group-management", 4, MenuLevelEnum.Link));

//            var data = InitialSeedMenuData.InitialMenus();
//            await _context.Set<MenuEntity>().AddRangeAsync(data);
//            await _context.SaveChangesAsync();
//        }
//    }

//    private async Task SeedRolesAsync()
//    {
//        var administratorRole = new RoleEntity(Roles.Administrator, "Admin");

//        if (await _roleManager.Roles.AllAsync(r => r.Name != administratorRole.Name))
//        {
//            await _roleManager.CreateAsync(administratorRole);
//            await _context.SaveChangesAsync();
//        }
//    }

//    private async Task SeedUsersAsync()
//    {
//        await createUser("tajerbashi", "@Tajerbashi123", "9000001110", "کامران", "تاجرباشی");
//        await createUser("mcbehruz", "@McBehruz123", "1064035957", "بهروز", "کوثری");
//        await _context.SaveChangesAsync();
//    }
//    private async Task createUser(string username, string password, string nationalCode, string FirstName, string LastName)
//    {
//        // برای سازگاری دستور Creaate در Entity که UserCreateParam را میگیرد این مقادیر تغییر کردن 
//        var administrator = UserEntity.Create(new UserCreateParam(
//            UserName: username, FirstName: FirstName, LastName: LastName,
//            PhoneNumber: "09011001000", Email: $"{username}@manmail.ir",
//            DisplayName: username, Description: username, NationalCode: nationalCode,
//            UserTypeLookup: default, PersonTypeLookup: default,
//            PostalCode: null, EconomicCode: null, InsuranceCode: null,
//            NationalityLookupCode: null, CompanyName: null, GenderLookupCode: null,
//            FatherName: null, Fax: null, Address: null, RegisterNumber: null,
//            BirthDate: null, BusinessId: EntityId.Generate()));
//        // Check if the username or email already exists
//        if (!await _userManager.Users.AnyAsync(u => u.UserName == administrator.UserName && u.Email == administrator.Email))
//        {
//            var createResult = await _userManager.CreateAsync(administrator, password);
//            if (createResult.Succeeded)
//            {
//                // Manually create a UserRoleEntity
//                var role = _context.Set<RoleEntity>().Single(item => item.Name == Roles.Administrator);
//                var userRoleEntity = UserRoleEntity.Create(administrator.Id, role.Id, true, true);
//                // Add the user role entity to your context
//                _context.UserRoles.Add(userRoleEntity);
//                await _context.SaveChangesAsync();  // Save changes to commit the role assignment

//                _logger.LogInformation($"User {administrator.UserName} assigned to Administrator role.");
//            }
//            else
//            {
//                _logger.LogError($"Failed to create {username} user. Errors: {string.Join(", ", createResult.Errors.Select(e => e.Description))}");
//            }
//        }
//        else
//        {
//            _logger.LogWarning($"User with username '{username}' or email '{administrator.Email}' already exists.");
//        }
//    }
//}
