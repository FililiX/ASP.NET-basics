using ASPdotNETcourse.Models;
using System.Diagnostics;

namespace ASPdotNETcourse
{
    public class CitiesDataStore
    {
        public List<CityDto> Cities { get; set; }

        public static CitiesDataStore Current { get; } = new CitiesDataStore();

        public CitiesDataStore()
        {
            PointOfInterestDto pointOfInterest = new()
            {
                Id = 2,
                Name = "Statue of Liberty",
                Description = "Holding it up high."
            };
            Cities = new List<CityDto>()
            {

                new CityDto()
                {
                    Id = 1,
                    Name = "NYC",
                    Description = "The big apple.",
                    PointsOfInterest = new List<PointOfInterestDto>()
                    {
                        new()
                        {
                            Id = 1,
                            Name = "Central Park",
                            Description = "The most visited sight in NYC."
                        },
                        pointOfInterest
                    }
                },
                new CityDto()
                {
                    Id = 2,
                    Name = "Kriens",
                    Description = "The current home.",
                    PointsOfInterest = new List<PointOfInterestDto>()
                    {
                        new()
                        {
                            Id = 1,
                            Name = "Town square",
                            Description = "It exists."
                        }
                    }
                },
                new CityDto()
                {
                    Id = 3,
                    Name = "Havirov",
                    Description = "The OGs live here.",
                    PointsOfInterest = new List<PointOfInterestDto>()
                    {
                        new()
                        {
                            Id = 1,
                            Name = "Literally nothing",
                            Description = "Nope"
                        },
                        new()
                        {
                            Id = 2,
                            Name = "Still nada",
                            Description = "yep"
                        }
                    }
                }
            };
        }
    }
}
