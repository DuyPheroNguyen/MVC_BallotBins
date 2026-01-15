using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_BallotBins.Data;
using MVC_BallotBins.Models;

namespace MVC_BallotBins.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AfvalDetectieController : ControllerBase
    {
        private readonly BallotBinContext _context;

        public AfvalDetectieController(BallotBinContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var items = await _context.Afvaldetecties.ToListAsync();
            return Ok(items);
        }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class BallotBinDatabaseController : ControllerBase
    {
        private readonly BallotBinContext _context;

        public BallotBinDatabaseController(BallotBinContext context)
        {
            _context = context;
        }

        [HttpGet("users")]
        public async Task<ActionResult<IEnumerable<TableUser>>> GetUsers()
        {
            var users = await _context.Users.ToListAsync();
            return Ok(users);
        }

        [HttpGet("ping")]
        public IActionResult Ping()
        {
            return Ok("pong");
        }
    }
}
