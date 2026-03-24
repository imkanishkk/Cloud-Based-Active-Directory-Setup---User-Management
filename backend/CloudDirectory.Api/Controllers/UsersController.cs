using CloudDirectory.Api.Contracts.Users;
using CloudDirectory.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CloudDirectory.Api.Controllers;

[ApiController]
[Route("api/users")]
[Authorize]
public sealed class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }


    [AllowAnonymous]
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_userService.GetAll().Select(Map));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(CreateUserRequest request, CancellationToken cancellationToken)
    {
        var user = await _userService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetAll), new { id = user.Id }, Map(user));
    }

    [HttpPut("{userId}")]
    [Authorize(Roles = "Admin")]
    public IActionResult Update(string userId, UpdateUserRequest request)
    {
        return Ok(Map(_userService.Update(userId, request)));
    }

    [HttpPost("{userId}/disable")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Disable(string userId, CancellationToken cancellationToken)
    {
        return Ok(Map(await _userService.DisableAsync(userId, cancellationToken)));
    }

    [HttpPost("{userId}/reset-password")]
    [Authorize(Roles = "Admin,Manager")]
    public IActionResult ResetPassword(string userId, ResetPasswordRequest request)
    {
        return Ok(Map(_userService.ResetPassword(userId, request)));
    }

    private static UserResponse Map(Models.DirectoryUser user)
    {
        return new UserResponse
        {
            Id = user.Id,
            DisplayName = user.DisplayName,
            Email = user.Email,
            RequireMfa = user.RequireMfa,
            Status = user.Status,
            Roles = user.Roles,
            GroupIds = user.GroupIds,
            CreatedUtc = user.CreatedUtc
        };
    }
}
