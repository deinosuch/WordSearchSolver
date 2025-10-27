using Microsoft.AspNetCore.Mvc;
using WordSearchAPI.Algorithms;

namespace WordSearchAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WordSearchController : ControllerBase
    {
        private readonly WordSearchSolver _solver = new();

        [HttpPost("solve")]
        public IActionResult Solve([FromBody] GridRequest request)
        {
            if (request.Grid == null || request.Words == null)
                return BadRequest("Missing grid or words.");

            var result = _solver.Solve(request.Grid, request.Words);
            return Ok(new { result });
        }
    }

    public class GridRequest
    {
        public List<string> Grid { get; set; } = new();
        public List<string> Words { get; set; } = new();
    }
}
