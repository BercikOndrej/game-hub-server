using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using GameHub.Domain.Entities;
using GameHub.Domain.Records;

namespace GameHub.IntegrationTests.controllers;

public class GamesControllerTest : BaseIntegrationTest
{
    private const int TotalGames = 1000;

    public GamesControllerTest(IntegrationTestFactory factory)
        : base(factory) { }

    [Fact]
    public async Task GetGameAsync_ValidId_ReturnsCorrectGame()
    {
        var id = 3328;

        var response = await Client.GetAsync($"api/Games/{id}");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        Game? game = await response.Content.ReadFromJsonAsync<Game>();
        game.Should().NotBeNull();
        game.Id.Should().Be(id);
        game.Name.Should().Be("The Witcher 3: Wild Hunt");
        game.Slug.Should().Be("the-witcher-3-wild-hunt");
        game.Released.Should().Be("2015-05-18");
        game.Rating.Should().Be(4.64f);
        game.Platforms.Select(p => p.Id).Should().BeEquivalentTo([1, 2, 3, 5, 7]);
        game.Genres.Select(g => g.Id).Should().BeEquivalentTo([4, 5]);
    }

    [Fact]
    public async Task GetGameAsync_NonExistingId_ReturnsNotFound()
    {
        var id = int.MaxValue;

        var response = await Client.GetAsync($"api/Games/{id}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    // Order is not asserted, the endpoint does not guarantee any
    [Fact]
    public async Task GetAllGamesAsync_ReturnsAllGames()
    {
        var response = await Client.GetAsync("api/Games");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var games = await response.Content.ReadFromJsonAsync<List<Game>>();
        games.Should().HaveCount(TotalGames);
        games.Should().OnlyHaveUniqueItems(g => g.Id);
    }

    [Fact]
    public async Task GetAllGamesInTransactionAsync_ReturnsAllGamesOrderedById()
    {
        var response = await Client.GetAsync("api/Games/RawSql");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var games = await response.Content.ReadFromJsonAsync<List<Game>>();
        games.Should().HaveCount(TotalGames);
        games.Should().BeInAscendingOrder(g => g.Id);
    }

    [Fact]
    public async Task GetGamesPageAsync_FirstPage_ReturnsNewestGamesFirst()
    {
        // The largest allowed page contains games released on the same day, so ordering by id is covered too
        var result = await GetPageAsync("page=1&pageSize=100");

        result.TotalCount.Should().Be(TotalGames);
        result.HasNext.Should().BeTrue();
        result.Items.Should().HaveCount(100);
        result.Items[0].Name.Should().Be("Valheim");
        result
            .Items.Should()
            .BeInDescendingOrder(g => g.Released)
            .And.ThenBeInAscendingOrder(g => g.Id);
    }

    [Fact]
    public async Task GetGamesPageAsync_SecondPage_ContinuesAfterFirstPage()
    {
        var bothPages = await GetPageAsync("page=1&pageSize=10");
        var secondPage = await GetPageAsync("page=2&pageSize=5");

        secondPage
            .Items.Select(g => g.Id)
            .Should()
            .Equal(bothPages.Items.Skip(5).Select(g => g.Id));
    }

    [Fact]
    public async Task GetGamesPageAsync_LastPage_HasNoNextPage()
    {
        var result = await GetPageAsync("page=10&pageSize=100");

        result.Items.Should().HaveCount(100);
        result.HasNext.Should().BeFalse();
    }

    [Theory]
    [InlineData("search=witcher", new[] { 23557, 3328, 16944, 17822 })]
    [InlineData("search=witcher&genreId=4", new[] { 3328, 17822 })]
    [InlineData("search=witcher&platformIds=2", new[] { 23557, 3328 })]
    [InlineData("search=witcher&platformIds=7&platformIds=8", new[] { 23557, 3328 })]
    [InlineData("search=WILD%20witcher", new[] { 3328 })]
    [InlineData("search=non-existing-game", new int[0])]
    public async Task GetGamesPageAsync_WithFilters_ReturnsMatchingGamesInOrder(
        string filters,
        int[] expectedIds
    )
    {
        var result = await GetPageAsync($"page=1&{filters}");

        result.Items.Select(g => g.Id).Should().Equal(expectedIds);
        result.TotalCount.Should().Be(expectedIds.Length);
        result.HasNext.Should().BeFalse();
    }

    private async Task<PagedResult<Game>> GetPageAsync(string query)
    {
        var response = await Client.GetAsync($"api/Games/Pagination?{query}");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<PagedResult<Game>>();
        result.Should().NotBeNull();
        return result;
    }
}
