using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mission10_Ethington.Data;

namespace Mission10_Ethington.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BowlingController : ControllerBase
    {
        private readonly bowlerDBContext _bowlerDBContext;

        public BowlingController(bowlerDBContext temp)
        {
            _bowlerDBContext = temp;
        }

        // GET: api/Bowling
        // Returns only bowlers on the Marlins or Sharks,
        // including their team name and contact information.
        [HttpGet(Name = "GetBowlerData")]
        public async Task<ActionResult<IEnumerable<BowlerDto>>> Get()
        {
            var bowlerList = await _bowlerDBContext.Bowlers
                .Include(b => b.Team)
                .Where(b => b.Team != null &&
                            (b.Team.TeamName == "Marlins" || b.Team.TeamName == "Sharks"))
                .Select(b => new BowlerDto
                {
                    BowlerID = b.BowlerID,
                    BowlerFirstName = b.BowlerFirstName,
                    BowlerLastName = b.BowlerLastName,
                    BowlerMiddleInit = b.BowlerMiddleInit ?? string.Empty,
                    BowlerAddress = b.BowlerAddress,
                    BowlerCity = b.BowlerCity,
                    BowlerState = b.BowlerState,
                    BowlerZip = b.BowlerZip,
                    BowlerPhoneNumber = b.BowlerPhoneNumber,
                    TeamName = b.Team!.TeamName
                })
                .ToListAsync();

            return Ok(bowlerList);
        }
    }

    public class BowlerDto
    {
        public int BowlerID { get; set; }
        public string BowlerFirstName { get; set; } = string.Empty;
        public string BowlerLastName { get; set; } = string.Empty;
        public string BowlerMiddleInit { get; set; } = string.Empty;
        public string BowlerAddress { get; set; } = string.Empty;
        public string BowlerCity { get; set; } = string.Empty;
        public string BowlerState { get; set; } = string.Empty;
        public string BowlerZip { get; set; } = string.Empty;
        public string BowlerPhoneNumber { get; set; } = string.Empty;
        public string TeamName { get; set; } = string.Empty;
    }
}
