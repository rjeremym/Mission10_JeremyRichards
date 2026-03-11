using Mission10_JeremyRichards.Data;
using Mission10_JeremyRichards.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Mission10_JeremyRichards.Controllers
{
    [Route("[controller]")]  // route = /Bowlers
    [ApiController]
    public class BowlersController : ControllerBase
    {

        private BowlingLeagueDbContext _bowlingContext;
        public BowlersController(BowlingLeagueDbContext temp)
        {
            _bowlingContext = temp;
        }


        [HttpGet(Name = "GetBowlers")]
        public IEnumerable<BowlerDto> Get()
        {
            // Marlins + Sharks only, flatten to DTO for JSON
            var bowlerList = _bowlingContext.Bowlers
                .Include(b => b.Team)
                .Where(b => b.Team != null && (b.Team.TeamName == "Marlins" || b.Team.TeamName == "Sharks"))
                .Select(b => new BowlerDto
                {
                    BowlerId = b.BowlerID,
                    BowlerName = b.BowlerFirstName + (b.BowlerMiddleInit != null ? " " + b.BowlerMiddleInit + " " : " ") + b.BowlerLastName,
                    TeamName = b.Team!.TeamName,
                    Address = b.BowlerAddress ?? "",
                    City = b.BowlerCity ?? "",
                    State = b.BowlerState ?? "",
                    Zip = b.BowlerZip ?? "",
                    PhoneNumber = b.BowlerPhoneNumber ?? ""
                })
                .ToList();

            return bowlerList;
        }
    }
}
