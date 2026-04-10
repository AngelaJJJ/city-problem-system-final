using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AuthService.Data;

namespace AuthService.Controllers;

[ApiController]
[Route("api/admin/users")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly AppDbContext _context;

    public AdminController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetUsers()
    {
        var users = await _context.Users
            .Select(u => new
            {
                u.Id,
                u.Email,
                u.Role,
                u.CreatedAt
            })
            .ToListAsync();

        return Ok(users);
    }

    [HttpPut("{id}/role")]
    public async Task<IActionResult> ChangeRole(int id, [FromBody] string role)
    {
        var allowedRoles = new[] { "Citizen", "Clerk", "Admin" };

        if (!allowedRoles.Contains(role))
            return BadRequest("Nieprawidłowa rola.");

        var user = await _context.Users.FindAsync(id);

        if (user == null)
            return NotFound();

        user.Role = role;

        await _context.SaveChangesAsync();

        return Ok(user);
    }
}