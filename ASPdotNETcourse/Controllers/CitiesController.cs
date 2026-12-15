using ASPdotNETcourse.Models;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata.Ecma335;

namespace ASPdotNETcourse.Controllers
{
    [ApiController]
    [Route("api/cities")]
    public class CitiesController : ControllerBase
    {
        [HttpGet]
        public ActionResult<IEnumerable<CityDto>> GetCities()
        {
            // Another way to set a status code.
            //var temp = new JsonResult(CitiesDataStore.Current.Cities);
            //temp.StatusCode = 200;
            
            return Ok(CitiesDataStore.Current.Cities); // This part sets a 200 Ok result to the returned List
        }

        [HttpGet("{id}")]
        public ActionResult<CityDto> GetCity(int id)
        {
            var cityToReturn = CitiesDataStore.Current.Cities
                .FirstOrDefault(c => c.Id == id);

            if (cityToReturn == null)
                {
                    return NotFound();
                }
            return Ok(cityToReturn);  // This part sets a 200 Ok result to teh ActionResult<CityDto>
        }
    }
}
