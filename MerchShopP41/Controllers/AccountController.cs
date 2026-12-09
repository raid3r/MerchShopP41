using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MerchShopP41.Models;
using MerchShopP41.Models.DTO;
using Microsoft.AspNetCore.Authorization;
using MerchShopP41.Services;

namespace MerchShopP41.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountController(
    UserManager<AppUser> userManager,
    SignInManager<AppUser> signInManager,
    TokenService tokenService
    ) : ControllerBase
{
    // register, login, get profile


    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
    {
        var user = new AppUser
        {
            UserName = registerDto.Email,
            Email = registerDto.Email,
            DisplayName = registerDto.DisplayName
        };
        var result = await userManager.CreateAsync(user, registerDto.Password);
        if (!result.Succeeded)
        {
            return BadRequest(result.Errors);
        }
        await userManager.AddToRoleAsync(user, UserRoles.User);

        return Ok(new { Message = "User registered successfully" });
    }


    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
        var user = await userManager.FindByEmailAsync(loginDto.Email);
        if (user == null)
        {
            return Unauthorized();
        }

        var check = await signInManager.CheckPasswordSignInAsync(user, loginDto.Password, false);
        if (!check.Succeeded)
        {
            return Unauthorized();
        }
                
        return Ok(new TokenDto
        {
            Token = await tokenService.GenerateTokenAsync(user)
        });
    }




    [Authorize]
    [HttpGet("profile")]
    public async Task<IActionResult> GetProfile()
    {
        var user = await userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound();
        }
        var userRoles = await userManager.GetRolesAsync(user);
        var profileDto = new ProfileDto
        {
            Id = user.Id,
            Email = user.Email,
            DisplayName = user.DisplayName,
            Roles = userRoles.ToList()
        };
        return Ok(profileDto);
    }



    [Authorize(Policy = "BackDoorPolicy")]
    [HttpPost("add-admin-role/{userId:guid}")]
    public async Task<IActionResult> AddAdminRole(string userId)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return NotFound();
        }
        await userManager.AddToRoleAsync(user, UserRoles.Admin);
        return Ok(new { Message = "Admin role added successfully" });
    }

}
