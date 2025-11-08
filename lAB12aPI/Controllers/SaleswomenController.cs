using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVCEFCC.Models;
using lAB12aPI.Models;

namespace lAB12aPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SaleswomenController : ControllerBase
    {
        private readonly Context _context;

        public SaleswomenController(Context context)
        {
            _context = context;
        }

        // GET: api/Saleswomen
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Saleswoman>>> GetSaleswoman()
        {
            return await _context.Saleswoman.ToListAsync();
        }

        // GET: api/Saleswomen/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Saleswoman>> GetSaleswoman(int id)
        {
            var saleswoman = await _context.Saleswoman.FindAsync(id);

            if (saleswoman == null)
            {
                return NotFound();
            }

            return saleswoman;
        }

        // PUT: api/Saleswomen/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutSaleswoman(int id, Saleswoman saleswoman)
        {
            if (id != saleswoman.Id)
            {
                return BadRequest();
            }

            _context.Entry(saleswoman).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SaleswomanExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Saleswomen
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Saleswoman>> PostSaleswoman(Saleswoman saleswoman)
        {
            _context.Saleswoman.Add(saleswoman);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetSaleswoman", new { id = saleswoman.Id }, saleswoman);
        }

        // DELETE: api/Saleswomen/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSaleswoman(int id)
        {
            var saleswoman = await _context.Saleswoman.FindAsync(id);
            if (saleswoman == null)
            {
                return NotFound();
            }

            _context.Saleswoman.Remove(saleswoman);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool SaleswomanExists(int id)
        {
            return _context.Saleswoman.Any(e => e.Id == id);
        }
    }
}
