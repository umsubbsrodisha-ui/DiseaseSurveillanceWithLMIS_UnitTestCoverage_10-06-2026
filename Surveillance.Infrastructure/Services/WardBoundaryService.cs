using Microsoft.AspNetCore.Hosting;
using Surveillance.Application.DTOs;
using Surveillance.Application.Interfaces.Services;
using System.Text.Json;

namespace Surveillance.Infrastructure.Services
{
    public class WardBoundaryService : IWardBoundaryService
    {
        private readonly IWebHostEnvironment _environment;

        public WardBoundaryService(
            IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        private static bool IsPointInPolygon(
    double latitude,
    double longitude,
    List<(double Lat, double Lng)> polygon)
        {
            var inside = false;

            for (int i = 0, j = polygon.Count - 1; i < polygon.Count; j = i++)
            {
                var xi = polygon[i].Lng;
                var yi = polygon[i].Lat;

                var xj = polygon[j].Lng;
                var yj = polygon[j].Lat;

                var intersects =
                    ((yi > latitude) != (yj > latitude)) &&
                    (longitude < (xj - xi) *
                        (latitude - yi) /
                        (yj - yi) + xi);

                if (intersects)
                    inside = !inside;
            }

            return inside;
        }

        public async Task<WardDetectionResultDto> DetectWardAsync(
            double latitude,
            double longitude,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var geoJsonPath = Path.Combine(
                    _environment.WebRootPath,
                    "data",
                    "wards.json");

                if (!File.Exists(geoJsonPath))
                {
                    return new WardDetectionResultDto
                    {
                        Success = false,
                        ErrorMessage = "Ward GeoJSON file not found."
                    };
                }

                var json =
                    await File.ReadAllTextAsync(
                        geoJsonPath,
                        cancellationToken);

                using var document =
                    JsonDocument.Parse(json);

                var features = document
     .RootElement
     .GetProperty("features")
     .EnumerateArray();

                foreach (var feature in features)
                {
                    var properties = feature.GetProperty("properties");

                    var wardNo = properties.TryGetProperty("wardno", out var wardElement)
                        ? wardElement.GetString()
                        : null;

                    var zone = properties.TryGetProperty("municipalzone", out var zoneElement)
                        ? zoneElement.GetString()
                        : null;

                    var geometry = feature.GetProperty("geometry");

                    if (geometry.GetProperty("type").GetString() != "Polygon")
                        continue;

                    var coordinates = geometry.GetProperty("coordinates");

                    foreach (var ring in coordinates.EnumerateArray())
                    {
                        var polygon = new List<(double Lat, double Lng)>();

                        foreach (var point in ring.EnumerateArray())
                        {
                            var lng = point[0].GetDouble();
                            var lat = point[1].GetDouble();

                            polygon.Add((lat, lng));
                        }

                        if (IsPointInPolygon(latitude, longitude, polygon))
                        {
                            return new WardDetectionResultDto
                            {
                                Success = true,
                                WardNo = wardNo?.Replace("W", ""),
                                MunicipalZone = zone
                            };
                        }
                    }
                }

                return new WardDetectionResultDto
                {
                    Success = false,
                    ErrorMessage = "Ward not found."
                };
            }
            catch (Exception ex)
            {
                return new WardDetectionResultDto
                {
                    Success = false,
                    ErrorMessage = ex.Message
                };
            }
        }
    }
}