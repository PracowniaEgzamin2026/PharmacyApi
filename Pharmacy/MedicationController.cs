using Microsoft.AspNetCore.Mvc;
using Pharmacy.Database;
using Microsoft.EntityFrameworkCore;

namespace Pharmacy
{
    [ApiController]
    [Route("[controller]")]
    public class MedicationController : ControllerBase
    {
        private readonly PharmacyDbContext _context;

        public MedicationController(PharmacyDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var medications = await _context.Medication.ToListAsync();
            return Ok(medications);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var medication = await _context.Medication
                .FirstOrDefaultAsync(m => m.Id == id);

            if (medication == null)
            {
                return NotFound();
            }

            return Ok(medication);
        }
    }
}