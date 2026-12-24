using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyGoalsApi1.Data;
using MyGoalsApi1.Dtos;
using MyGoalsApi1.Models;

namespace MyGoalsApi1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GoalsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public GoalsController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<GoalItem>>> GetAll([FromQuery] bool? isDone)
        {
            var query = _context.Goals.AsQueryable();
            if (isDone.HasValue)
            {
                query = query.Where(g => g.IsDone == isDone.Value);
            }
            return await query.ToListAsync();
        }
        [HttpGet("{id:int}")]
        public async Task<ActionResult<GoalItem>> GetById(int id)
        {
            var goal = await _context.Goals.FindAsync(id);
            if (goal is null)
            {
                return NotFound();
            }
            return Ok(goal);
        }
        [HttpPost]
        public async Task<ActionResult<GoalItem>> Create([FromBody] CreateGoalDto dto)
        {
            var goal = new GoalItem { IsDone = dto.IsDone, Title = dto.Title };
            _context.Goals.Add(goal);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = goal.Id }, goal);
        }
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateGoalDto dto)
        {
            if (id != dto.Id)
                return BadRequest();
            var existing = await _context.Goals.FindAsync(id);
            if (existing is null)
                return NotFound();
            existing.Title = dto.Title;
            existing.IsDone = dto.IsDone;
            await _context.SaveChangesAsync();
            return NoContent();
        }
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var goal = await _context.Goals.FindAsync(id);
            if (goal is null)
                return NotFound();
            _context.Goals.Remove(goal);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
