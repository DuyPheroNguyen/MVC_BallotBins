using MVC_BallotBins.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MVC_BallotBins.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersControllerFrontend : ControllerBase
    {
        private readonly BallotBinContext _context;

        public UsersControllerFrontend(BallotBinContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _context.Users.ToListAsync();
            return Ok(users);
        }
    }
}