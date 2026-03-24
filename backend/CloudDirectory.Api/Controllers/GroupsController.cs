using CloudDirectory.Api.Contracts.Groups;
using CloudDirectory.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CloudDirectory.Api.Controllers;

[ApiController]
[Route("api/groups")]
[Authorize]
public sealed class GroupsController : ControllerBase
{
    private readonly IGroupService _groupService;

    public GroupsController(IGroupService groupService)
    {
        _groupService = groupService;
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_groupService.GetAll());
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(CreateGroupRequest request, CancellationToken cancellationToken)
    {
        var group = await _groupService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetAll), new { id = group.Id }, group);
    }

    [HttpPost("{groupId}/members/{userId}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AddMember(string groupId, string userId, CancellationToken cancellationToken)
    {
        var group = await _groupService.AddMemberAsync(groupId, userId, cancellationToken);
        return Ok(group);
    }

    [HttpDelete("{groupId}/members/{userId}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> RemoveMember(string groupId, string userId, CancellationToken cancellationToken)
    {
        var group = await _groupService.RemoveMemberAsync(groupId, userId, cancellationToken);
        return Ok(group);
    }
}
