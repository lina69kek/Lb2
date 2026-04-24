using Lab1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CalculatorController : ControllerBase
    {
        private readonly AppDbContext _context; 
        public CalculatorController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("calculate")]
        public IActionResult Calculate(CalcRequest request)
        {
            double result = request.A + request.B;

           
            var calculation = new Calculation
            {
                A = request.A,
                B = request.B,
                Result = result,
                CreatedAt = DateTime.Now
            };

            _context.Calculations.Add(calculation);
            _context.SaveChanges();

            return Ok(result);
        }
        [HttpGet]
        public IActionResult GetHistory()
        {
            var history = _context.Calculations.ToList();
            return Ok(history);
        }
    }
}

