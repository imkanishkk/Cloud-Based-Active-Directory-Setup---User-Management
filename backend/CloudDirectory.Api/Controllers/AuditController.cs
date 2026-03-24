using CloudDirectory.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CloudDirectory.Api.Controllers;

[ApiController]
[Route("api/audit")]
[Authorize(Roles = "Admin,Auditor")]
public sealed class AuditController : ControllerBase
{
    private readonly IAuditService _auditService;

    public AuditController(IAuditService auditService)
    {
        _auditService = auditService;
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_auditService.GetAll());
    }
}
