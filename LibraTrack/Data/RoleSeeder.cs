using LibraTrack.Models;
using Microsoft.AspNetCore.Identity;

namespace LibraTrack.Data;
public class RoleSeeder
{
    private static async Task CreateUserAsync(UserManager<ApplicationUser> userManager, string email, string schoolId, string fullname, string password, string role)
    {
        if (await userManager.FindByEmailAsync(email) != null) return;

        var user = new ApplicationUser { UserName = email, Email = email, SchoolId = schoolId, EmailConfirmed = true, FullName = fullname };
        var result = await userManager.CreateAsync(user, password);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(user, role);
        }
    }

    public static async Task SeedAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        foreach(var role in AppRoles.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
        await CreateUserAsync(userManager, "Neil_admin@library.text", "2026-0001", "Neil Quiambao", "NeilAdmin123", AppRoles.Admin);
        await CreateUserAsync(userManager, "Adrian_librarian@library.text", "2026-0002", "Adrian Concepcion", "AdrianLibrarian123", AppRoles.Librarian);
        await CreateUserAsync(userManager, "Natalie_librarian@library.text", "2026-0003", "Natalie Regodos", "NatalieLibrarian1234", AppRoles.Librarian);
        await CreateUserAsync(userManager, "Rachelle_admin@library.text", "2026-0004", "Rachelle Jaminal", "RachelleAdmin123", AppRoles.Admin);

        await CreateUserAsync(userManager, "Neil_student@library.text", "2026-0005", "Neil Quiambao", "NeilStudent123", AppRoles.Student);
        await CreateUserAsync(userManager, "Adrian_student@library.text", "2026-0006", "Adrian Concepcion", "AdrianStudent123", AppRoles.Student);
        await CreateUserAsync(userManager, "Natalie_faculty@library.text", "2026-0007", "Natalie Regodos", "NatalieFaculty1234", AppRoles.StaffFaculty);
        await CreateUserAsync(userManager, "Rachelle_staff@library.text", "2026-0008", "Rachelle Jaminal", "RachelleStaff123", AppRoles.StaffFaculty);
    }
}