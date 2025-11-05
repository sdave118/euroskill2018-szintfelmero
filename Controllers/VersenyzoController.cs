using Euroskill2018.Datas;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Euroskill2018.Controllers;

[Route("api/[controller]")]
[ApiController]
public class VersenyzoController : ControllerBase
{
    private readonly EuroSkillDbContext _context;
    public VersenyzoController(EuroSkillDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var data = _context.Versenyzok.Include(v => v.Szakma)
            .Include(v => v.Orszag).ToList();
        return Ok(data);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var data = _context.Versenyzok.Include(v => v.Szakma)
            .Include(v => v.Orszag).Where(v => v.Id == id).FirstOrDefault();
        return Ok(data);
    }

    [HttpPost]
    public IActionResult Post([FromBody] Versenyzo versenyzo)
    {
        _context.Versenyzok.Add(versenyzo);
        _context.SaveChanges();
        return Ok(versenyzo);
    }
}