using System.Globalization;
using GameHub.Domain.Entities;
using GameHub.Importer.Dtos;
using GameHub.Importer.Helpers;
using GameHub.Infrastructure.Configuration;
using GameHub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

const string BASE_URL = "https://api.rawg.io/api/";
const string GENRES_URL = "genres";
const string GAMES_URL = "games";
const string PARENT_PLATFORMS_URL = "platforms/lists/parents";
const int TARGET_GAMES_COUNT = 1_000;
const int PAGE_SIZE = 40;

HttpClient client = new() { BaseAddress = new Uri(BASE_URL) };

var builder = Host.CreateApplicationBuilder(args);
var configuration = builder.Configuration;

string apiKey =
    configuration["ApiKeys:Rawg"]
    ?? throw new InvalidOperationException("Secret for 'ApiKeys:Rawg' is not set.");

// Database
builder.Services.AddInfrastructure(configuration);

using var host = builder.Build();
using var scope = host.Services.CreateScope();
var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

await db.Database.MigrateAsync();

// Main
if (db.Games.Any())
{
    return 0;
}

Console.WriteLine("Importing data from RAWG public api...");

var parentPlatformDtos = await ImportHelper.GetItemsAsync<ParentPlatformDto>(
    client,
    PARENT_PLATFORMS_URL,
    apiKey,
    TARGET_GAMES_COUNT,
    PAGE_SIZE
);
var genres = await ImportHelper.GetItemsAsync<Genre>(
    client,
    GENRES_URL,
    apiKey,
    TARGET_GAMES_COUNT,
    PAGE_SIZE
);
var gameDtos = await ImportHelper.GetItemsAsync<GameDto>(
    client,
    GAMES_URL,
    apiKey,
    TARGET_GAMES_COUNT,
    PAGE_SIZE
);

var platformDictionary = new Dictionary<int, Platform>();
var genresDictionary = new Dictionary<int, GameHub.Domain.Entities.Genre>();

var games = gameDtos
    .DistinctBy(g => g.Id)
    .Select(g =>
    {
        var genres = g
            .Genres.Select(genre =>
            {
                if (genresDictionary.TryGetValue(genre.Id, out Genre? value))
                {
                    return value;
                }
                var newGenre = new Genre
                {
                    Id = genre.Id,
                    Name = genre.Name,
                    Slug = genre.Slug,
                    ImageBackground = genre.ImageBackground,
                };
                genresDictionary[newGenre.Id] = newGenre;
                return newGenre;
            })
            .ToList();

        var platforms = g
            .Platforms.Select(p =>
            {
                ParentPlatformDto? parent = ImportHelper.FindParentPlatform(
                    parentPlatformDtos,
                    p.Platform
                );
                if (parent is null)
                {
                    return null;
                }
                if (platformDictionary.TryGetValue(parent.Id, out Platform? plat))
                {
                    return plat;
                }
                var newPlat = new Platform
                {
                    Id = parent.Id,
                    Name = parent.Name,
                    Slug = parent.Slug,
                };
                platformDictionary[newPlat.Id] = newPlat;
                return newPlat;
            })
            .OfType<Platform>()
            .DistinctBy(p => p.Id)
            .ToList();

        return new Game
        {
            Id = g.Id,
            Name = g.Name,
            Slug = g.Slug,
            Released = g.Released.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            BackgroundImage = g.BackgroundImage,
            Rating = g.Rating,
            Genres = genres,
            Platforms = platforms,
        };
    })
    .ToList();

await db.Games.AddRangeAsync(games);
await db.SaveChangesAsync();

// Save Rest
var platformsRest = parentPlatformDtos
    .Select(dto => new Platform
    {
        Id = dto.Id,
        Name = dto.Name,
        Slug = dto.Slug,
    })
    .Where(p => !platformDictionary.ContainsKey(p.Id))
    .ToList();

var genresRest = genres.Where(g => !genresDictionary.ContainsKey(g.Id)).ToList();

await db.Platforms.AddRangeAsync(platformsRest);
await db.Genres.AddRangeAsync(genresRest);
await db.SaveChangesAsync();

Console.WriteLine("Import is done");

return 0;
