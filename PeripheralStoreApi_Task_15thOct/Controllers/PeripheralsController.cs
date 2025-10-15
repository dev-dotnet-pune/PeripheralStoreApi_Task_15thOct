using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PeripheralStoreApi.Data;
using PeripheralStoreApi.Models;

namespace PeripheralStoreApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PeripheralsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PeripheralsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/peripherals
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Peripheral>>> GetAll()
        {
            return await _context.Peripheral.ToListAsync();
        }

        // GET: api/peripherals/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Peripheral>> Get(int id)
        {
            var peripheral = await _context.Peripheral.FindAsync(id);
            if (peripheral == null) return NotFound();
            return peripheral;
        }

        // POST: api/peripherals
        [HttpPost]
        public async Task<ActionResult<Peripheral>> Create([FromBody] Peripheral peripheral)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            _context.Peripheral.Add(peripheral);
            await _context.SaveChangesAsync();

            // Return 201 with location header
            return CreatedAtAction(nameof(Get), new { id = peripheral.ld }, peripheral);
        }

        // PUT: api/peripherals/{id}
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Peripheral peripheral)
        {
            if (id != peripheral.ld) return BadRequest("ID mismatch.");
            if (!ModelState.IsValid) return BadRequest(ModelState);

            _context.Entry(peripheral).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Peripheral.AnyAsync(e => e.ld == id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        // DELETE: api/peripherals/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var peripheral = await _context.Peripheral.FindAsync(id);
            if (peripheral == null) return NotFound();

            _context.Peripheral.Remove(peripheral);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
