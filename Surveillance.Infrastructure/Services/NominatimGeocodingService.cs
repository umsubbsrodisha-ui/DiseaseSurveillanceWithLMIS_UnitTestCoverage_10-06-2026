using System.Text.Json;
using Surveillance.Application.DTOs;
using Surveillance.Application.Interfaces.Services;
using Surveillance.Domain.Entities;

namespace Surveillance.Infrastructure.Services
{
    public class NominatimGeocodingService : IGeocodingService
    {
        private readonly HttpClient _httpClient;

        public NominatimGeocodingService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<GeocodingResultDto> GeocodeAsync(
            string address,
            CancellationToken cancellationToken = default)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(address))
                {
                    return new GeocodingResultDto
                    {
                        Success = false,
                        ErrorMessage = "Address is empty."
                    };
                }

                var url =
                    $"https://nominatim.openstreetmap.org/search" +
                    $"?q={Uri.EscapeDataString(address)}" +
                    $"&format=jsonv2&limit=1";

                var request = new HttpRequestMessage(
                    HttpMethod.Get,
                    url);

                request.Headers.Add(
                    "User-Agent",
                    "DiseaseSurveillanceSystem/1.0");

                var response =
                    await _httpClient.SendAsync(
                        request,
                        cancellationToken);

                response.EnsureSuccessStatusCode();

                var json =
                    await response.Content.ReadAsStringAsync(
                        cancellationToken);
                Console.WriteLine(json);

                var results =
                    JsonSerializer.Deserialize<
                        List<NominatimResponse>>(json);

                var first = results?.FirstOrDefault();

                if (first == null)
                {
                    return new GeocodingResultDto
                    {
                        Success = false,
                        ErrorMessage = "Address not found."
                    };
                }

                return new GeocodingResultDto
                {
                    Success = true,
                    Latitude = double.Parse(first.lat),
                    Longitude = double.Parse(first.lon),
                    DisplayName = first.display_name
                };
            }
            catch (Exception ex)
            {
                return new GeocodingResultDto
                {
                    Success = false,
                    ErrorMessage = ex.Message
                };
            }
        }

       
    }
}