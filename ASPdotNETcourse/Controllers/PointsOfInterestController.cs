using ASPdotNETcourse.Models;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;

namespace ASPdotNETcourse.Controllers
{
    [Route("api/cities/{cityId}/pointsofinterest")]
    [ApiController]
    public class PointsOfInterestController : ControllerBase
    {
        private ILogger<PointsOfInterestController> logger;

        public PointsOfInterestController(ILogger<PointsOfInterestController> logger)
        {
            this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        [HttpGet]
        public ActionResult<IEnumerable<PointOfInterestDto>> GetPointsOfInterest(int cityId)
        {
            var city = CitiesDataStore.Current.Cities.FirstOrDefault(c => c.Id == cityId);

            if (city == null)
            {
                return NotFound(); // In case the parent city with an id like this does not exist.
            }

            return Ok(city); // In case it does, okay.
        }

        [HttpGet("{pointofinterestid}", Name = "GetPointOfInterest")]
        public ActionResult<PointOfInterestDto> GetPointOfInterest(int cityId, int pointOfInterestId)
        {
            var city = CitiesDataStore.Current.Cities
                .FirstOrDefault(c => c.Id == cityId);
            if (city == null)
            {
                logger.LogInformation($"City with id {cityId} was not found.");
                return NotFound(); // In case the parent city with an id like this does not exist.
            }

            var pointOfInterest = city.PointsOfInterest
                .FirstOrDefault(p => p.Id == pointOfInterestId);
            if (pointOfInterest == null)
            {
                return NotFound(); // In case the point of interest id does not match.
            }

            return Ok(pointOfInterest);
        }

        [HttpPost]
        public ActionResult<PointOfInterestDto> CreatePointOfInterest(int cityId, PointOfInterestForCreationDto pointOfInterest)
        {
            var city = CitiesDataStore.Current.Cities.FirstOrDefault(c => c.Id == cityId);
            if (city == null)
            {
                return NotFound();
            }

            // for demonstration purposes
            var maxIdPOI = CitiesDataStore.Current.Cities
                .SelectMany(c => c.PointsOfInterest)
                .Max(p => p.Id);

            var newPOI = new PointOfInterestDto()
            {
                Id = maxIdPOI++,
                Name = pointOfInterest.Name,
                Description = pointOfInterest.Description
            };

            city.PointsOfInterest.Add(newPOI);

            return CreatedAtRoute("GetPointOfInterest",
                new
                {
                    cityId = cityId,
                    pointOfInterestId = newPOI.Id
                },
                newPOI);
        }

        [HttpPut("{pointofinterestid}")]
        public ActionResult UpdatePointOfInterest(int cityId, int pointOfInterestId, PointOfInterestUpdate pointOfInterest)
        {
            // Validate
            var city = CitiesDataStore.Current.Cities.FirstOrDefault(c => c.Id == cityId);
            if (city == null)
            {
                return NotFound();
            }

            var existingPointOfInterest = city.PointsOfInterest
                .FirstOrDefault(p => p.Id == pointOfInterestId);
            if (existingPointOfInterest == null)
            {
                return NotFound(); // In case the point of interest id does not match.
            }

            // Update

            existingPointOfInterest.Name = pointOfInterest.Name;
            existingPointOfInterest.Description = pointOfInterest.Description;

            return NoContent();
        }

        [HttpPatch("{pointofinterestid}")]
        public ActionResult PartiallyUpdatePointOfInterest(
            int cityId, int pointOfInterestId, JsonPatchDocument<PointOfInterestUpdate> patchDocument)
        {
            // Validate
            var city = CitiesDataStore.Current.Cities.FirstOrDefault(c => c.Id == cityId);
            if (city == null)
            {
                return NotFound();
            }

            var existingPOI = city.PointsOfInterest
                .FirstOrDefault(p => p.Id == pointOfInterestId);
            if (existingPOI == null)
            {
                return NotFound(); // In case the point of interest id does not match.
            }

            // now because I am using the PointOfInterestUpdate I need to find a corresponding PointOfInterest since thats the model.
            // I am doing this because otherwise I'd have to check if the Id is not being edited in the patch... Which honestly I prefer I think
            var POIToPatch = new PointOfInterestUpdate(existingPOI);

            // apply patch send MODEL STATE! To check consistency.
            patchDocument.ApplyTo(POIToPatch, ModelState);

            // The patch may have fucked the object, this is why we check this. 
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            if (!TryValidateModel(POIToPatch))
            {
                return BadRequest(ModelState);
            }

            existingPOI.Name = POIToPatch.Name;
            existingPOI.Description = POIToPatch.Description;

            return NoContent();
        }

        [HttpDelete("{pointofinterestid}")]
        public ActionResult DeletePointOfInterest(int cityId, int pointOfInterestId)
        {
            var city = CitiesDataStore.Current.Cities.FirstOrDefault(c => c.Id == cityId);
            if (city == null)
            {
                return NotFound();
            }

            var existingPOI = city.PointsOfInterest.FirstOrDefault(p => p.Id == pointOfInterestId);
            if (existingPOI == null)
            {
                return NotFound();
            }

            city.PointsOfInterest.Remove(existingPOI);
            return NoContent();
        }
    }
}