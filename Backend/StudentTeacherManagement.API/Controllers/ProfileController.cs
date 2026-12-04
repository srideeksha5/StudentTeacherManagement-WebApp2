using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentTeacherManagement.API.Data;
using StudentTeacherManagement.API.DTOs;
namespace StudentTeacherManagement.API.Controllers;
[ApiController, Authorize, Route("api/[controller]")]
public class ProfileController(AppDbContext db) : ControllerBase {
    [HttpGet("me")] public async Task<IActionResult> Me() {
        var id=int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user=await db.Users.Where(x=>x.UserId==id).Select(x=>new UserResponse(x.UserId,x.Name,x.DateOfBirth,x.Email,x.Role)).SingleOrDefaultAsync();
        return user is null ? NotFound() : Ok(user);
    }
}
