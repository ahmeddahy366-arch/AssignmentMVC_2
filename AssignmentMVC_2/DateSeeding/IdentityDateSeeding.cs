using Microsoft.AspNetCore.Identity;
using System;

public static class IdentityDateSeeding
{

	public async static Task SeedIdentityAsync(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
	{

		if(!roleManager.Roles.Any())
		{
			await roleManager.CreateAsync(new IdentityRole ("SuperAdmin"));
            await roleManager.CreateAsync(new IdentityRole ("Admin" ));

        }
		if (!userManager.Users.Any())
		{
			var SuperAdmin = new ApplicationUser
			{
				FirstName = "Ahmed",
				LastName = "Dahy",
				Email = "AhmedDahy366@gmail.com",
				UserName = "AhmedDahy",
				PhoneNumber = "01141643066"

			};
            var Admin = new ApplicationUser
            {
                FirstName = "Mahmoud",
                LastName = "Dahy",
                Email = "adahy9282@gmail.com",
                UserName = "HossamMostafaa",
                PhoneNumber = "01141643099"

            };
		var Result =	await userManager.CreateAsync(SuperAdmin,"P@ssw0rd");
			if(Result.Succeeded)
			{
				await userManager.AddToRoleAsync(SuperAdmin,"SuperAdmin");
			}
            var Result1 = await userManager.CreateAsync(Admin, "P@ssw0rd");
            if (Result1.Succeeded)
            {
                await userManager.AddToRoleAsync(Admin, "Admin");
            }
        }
    }
	
}
