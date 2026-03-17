using Microsoft.AspNetCore.Mvc;
using Project_Management_System.Application.DTO.RequestDTO;
using Project_Management_System.Application.Interface;

namespace Project_Management_System.Application.DTO.Controller;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IUserService _authService;

    public AuthController(IUserService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> RegisterUser([FromBody] UserRegisterRequestDto request)
    {
        var user = await _authService.RegisterAsync(request.UserName, request.Email, request.Password);

        return Ok(user);
    }


    [HttpPost("login")]
    public async Task<IActionResult> LoginUser([FromBody] UserLoginRequestDto request)
    {
        var token = await _authService.LoginAsync(request.Email, request.Password);

        return Ok(token);
    }
}   