using MVC_BallotBins.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("api/[controller]")]
[ApiController]
public class BallotBinFrontendController : ControllerBase
{
    private readonly BallotBinContext _context;

    public BallotBinFrontendController(BallotBinContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetBallots()
    {
        var users = await _context.Users.ToListAsync();
        return Ok(users);
    }
}