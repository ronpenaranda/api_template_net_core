// Controllers/AuthController.cs
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using WebApplication3.DTOs;
using WebApplication3.Interface;

// Controller
[ApiController]
public class AuthController(IUserService _userService) : ControllerBase
{

    [HttpPost]
    [Route("/login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var success = await _userService.Login(dto.Username, dto.Password);
        return success ? Ok("Login successful") : Unauthorized("Invalid credentials");
    }

    [HttpGet]
    [Route("/Users")]
    public async Task<IActionResult> GetUsers()
    {
        var data = await _userService.GetUsers();
        return Ok(data);
    }
}

