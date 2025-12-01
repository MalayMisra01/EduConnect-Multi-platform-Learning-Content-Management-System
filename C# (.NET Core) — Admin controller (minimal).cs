// AdminController.cs
[ApiController]
[Route("admin")]
public class AdminController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    public AdminController(ApplicationDbContext db) { _db = db; }

    [HttpGet("users")]
    public IActionResult GetUsers() => Ok(_db.Users.Select(u => new { u.Id, u.Email, u.Role }));

    [HttpPut("users/{id}/role")]
    public async Task<IActionResult> UpdateRole(int id, [FromBody] RoleUpdateDto dto) {
        var user = await _db.Users.FindAsync(id);
        if(user == null) return NotFound();
        user.Role = dto.Role;
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
// AdminController.cs
[ApiController]
[Route("admin")]
public class AdminController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    public AdminController(ApplicationDbContext db) { _db = db; }

    [HttpGet("users")]
    public IActionResult GetUsers() => Ok(_db.Users.Select(u => new { u.Id, u.Email, u.Role }));

    [HttpPut("users/{id}/role")]
    public async Task<IActionResult> UpdateRole(int id, [FromBody] RoleUpdateDto dto) {
        var user = await _db.Users.FindAsync(id);
        if(user == null) return NotFound();
        user.Role = dto.Role;
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
