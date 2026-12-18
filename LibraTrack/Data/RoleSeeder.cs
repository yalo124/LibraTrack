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
        await CreateUserAsync(userManager, "neil_admin@library.text", "2026-0001", "System Admin", "NeilAdmin123", AppRoles.Admin);
        await CreateUserAsync(userManager, "adrian_librarian@library.text", "2026-0002", "Librarian", "AdrianLibrarian123", AppRoles.Librarian);
        await CreateUserAsync(userManager, "student_acc@student.text", "2026-0003", "Student", "TestStudent123", AppRoles.Student);
        await CreateUserAsync(userManager, "student2_acc@student.text", "2026-0004", "Student2", "TestStudent(2)123", AppRoles.Student);
        await CreateUserAsync(userManager, "faculty1_acc@student.text", "2026-0005", "faculty", "TestFaculty123", AppRoles.StaffFaculty);
    }
}