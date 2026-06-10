using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Moq;
using Xunit;
using Surveillance.Infrastructure.Services;
using Surveillance.Application.DTOs;

namespace Surveillance.Application.Tests
{
    public class WardBoundaryServiceTests
    {
        [Fact]
        public async Task DetectWardAsync_ReturnsError_WhenFileMissing()
        {
            var env = new Mock<IWebHostEnvironment>();
            env.Setup(e => e.WebRootPath).Returns(Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString()));

            var svc = new WardBoundaryService(env.Object);

            var res = await svc.DetectWardAsync(0, 0);

            Assert.False(res.Success);
            Assert.Contains("not found", res.ErrorMessage, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task DetectWardAsync_ReturnsWard_WhenPointInsidePolygon()
        {
            var tmp = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(tmp);
            var webroot = tmp;

            var geojson = "{ \"type\": \"FeatureCollection\", \"features\": [ { \"type\": \"Feature\", \"properties\": { \"wardno\": \"W10\", \"municipalzone\": \"Z1\" }, \"geometry\": { \"type\": \"Polygon\", \"coordinates\": [ [ [ 0.0, 0.0 ], [ 1.0, 0.0 ], [ 1.0, 1.0 ], [ 0.0, 1.0 ], [ 0.0, 0.0 ] ] ] } } ] }";

            var dataDir = Path.Combine(webroot, "data");
            Directory.CreateDirectory(dataDir);
            var file = Path.Combine(dataDir, "wards.json");
            await File.WriteAllTextAsync(file, geojson);

            var env = new Mock<IWebHostEnvironment>();
            env.Setup(e => e.WebRootPath).Returns(webroot);

            var svc = new WardBoundaryService(env.Object);

            var res = await svc.DetectWardAsync(0.5, 0.5);

            Assert.True(res.Success);
            Assert.Equal("10", res.WardNo);
            Assert.Equal("Z1", res.MunicipalZone);

            // cleanup
            File.Delete(file);
            Directory.Delete(dataDir);
            Directory.Delete(webroot);
        }
    }
}
