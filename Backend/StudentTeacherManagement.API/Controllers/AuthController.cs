using Microsoft.AspNetCore.Mvc;
using StudentTeacherManagement.API.DTOs;
using StudentTeacherManagement.API.Services;
namespace StudentTeacherManagement.API.Controllers;
[ApiController, Route("api/[controller]")]
public class AuthController(IAccountService accounts) : ControllerBase {
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request) {
        var result=await accounts.Register(request);
        if(!result.Ok)return Conflict(new { message=result.Message });
        return Created("/api/auth/me",result.Data);
    }
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request) {
        var result=await accounts.Login(request);
        return result is null ? Unauthorized(new { message="Invalid email or password." }) : Ok(result);
    }
}
