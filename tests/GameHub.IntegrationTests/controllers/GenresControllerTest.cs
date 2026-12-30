using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using GameHub.Domain.Entities;

namespace GameHub.IntegrationTests.controllers;

public class GenresControllerTest : BaseIntegrationTest
{
    public GenresControllerTest(IntegrationTestFactory factory)
        : base(factory) { }

    [Fact]
    public async Task GetGenreAsync_ValidId_ReturnsCorrectGenre()
    {
        var id = 1;

        var expectedGenre = new Genre()
        {
            Id = id,
            Name = "Racing",
            Slug = "racing",
        };

        var response = await Client.GetAsync($"api/Genres/{id}");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        Genre? genre = await response.Content.ReadFromJsonAsync<Genre>();
        genre.Should().NotBeNull();
        genre.Id.Should().Be(expectedGenre.Id);
        genre.Name.Should().Be(expectedGenre.Name);
        genre.Slug.Should().Be(expectedGenre.Slug);
    }

    [Fact]
    public async Task GetGenreAsync_NonExistingId_ReturnsNotFound()
    {
        var id = int.MaxValue;

        var response = await Client.GetAsync($"api/Genres/{id}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetGenresAsync_ReturnsAllGenresOrderedByName()
    {
        var response = await Client.GetAsync("api/Genres");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var genres = await response.Content.ReadFromJsonAsync<List<Genre>>();
        genres.Should().HaveCount(19);
        genres[0].Name.Should().Be("Action");
        genres[^1].Name.Should().Be("Strategy");
    }
}
