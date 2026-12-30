using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using GameHub.Domain.Entities;

namespace GameHub.IntegrationTests.controllers;

public class PlatformsControllerTest : BaseIntegrationTest
{
    public PlatformsControllerTest(IntegrationTestFactory factory)
        : base(factory) { }

    [Fact]
    public async Task GetPlatformAsync_ValidId_ReturnsCorrectPlatform()
    {
        var id = 5;

        var expectedPlatform = new Platform()
        {
            Id = id,
            Name = "Apple Macintosh",
            Slug = "mac",
        };

        var response = await Client.GetAsync($"api/Platforms/{id}");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        Platform? platform = await response.Content.ReadFromJsonAsync<Platform>();
        platform.Should().BeEquivalentTo(expectedPlatform);
    }

    [Fact]
    public async Task GetPlatformAsync_NonExistingId_ReturnsNotFound()
    {
        var id = int.MaxValue;

        var response = await Client.GetAsync($"api/Platforms/{id}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    // Order is not asserted, the endpoint does not guarantee any
    [Fact]
    public async Task GetPlatformsAsync_ReturnsAllPlatforms()
    {
        var response = await Client.GetAsync("api/Platforms");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var platforms = await response.Content.ReadFromJsonAsync<List<Platform>>();
        platforms.Should().HaveCount(14);
        platforms.Should().OnlyHaveUniqueItems(p => p.Id);
    }
}
