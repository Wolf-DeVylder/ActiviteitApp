using ActiviteitApp.API.Data;
using ActiviteitApp.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ActiviteitApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ParentsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ParentsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<Parent>>> Get()
    {
        return await _db.Parents.Include(p => p.Children).ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<Parent>> Create(Parent parent)
    {
        _db.Parents.Add(parent);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = parent.Id }, parent);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Parent>> GetById(int id)
    {
        var parent = await _db.Parents.Include(p => p.Children).FirstOrDefaultAsync(p => p.Id == id);
        if (parent == null) return NotFound();
        return parent;
    }
}
