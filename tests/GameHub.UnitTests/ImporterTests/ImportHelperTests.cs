using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using GameHub.Importer.Dtos;
using GameHub.Importer.Helpers;

namespace GameHub.UnitTests.ImporterTests;

public class ImportHelperTests
{
    [Fact]
    public void FindParentPlatform_WithExistingPlatform_ReturnPlatform()
    {
        var wantedPlatform = new PlatformDto(1, "Platform 1", "platform-1");
        var anotherPlatform = new PlatformDto(2, "Platform 2", "platform-2");
        var parentPlatformList = new List<ParentPlatformDto>()
        {
            new ParentPlatformDto(1, "parent 1", "parent-1", [anotherPlatform]),
            new ParentPlatformDto(2, "parent 2", "parent-2", [anotherPlatform, wantedPlatform]),
            new ParentPlatformDto(3, "parent 3", "parent-3", [anotherPlatform]),
        };

        var result = ImportHelper.FindParentPlatform(parentPlatformList, wantedPlatform);

        result.Should().NotBeNull();
        result.Id.Should().Be(2);
        result.Name.Should().Be("parent 2");
    }

    [Fact]
    public void FindParentPlatform_WithNonexistingPlatform_ReturnNull()
    {
        var wantedPlatform = new PlatformDto(1, "Platform 1", "platform 1");
        var anotherPlatform = new PlatformDto(2, "Platform 2", "platform 2");
        var parentPlatformList = new List<ParentPlatformDto>()
        {
            new ParentPlatformDto(1, "parent 1", "parent-1", [anotherPlatform]),
            new ParentPlatformDto(2, "parent 2", "parent-2", [anotherPlatform]),
            new ParentPlatformDto(3, "parent 3", "parent-3", [anotherPlatform]),
        };

        var result = ImportHelper.FindParentPlatform(parentPlatformList, wantedPlatform);

        result.Should().BeNull();
    }

    private sealed class StubHttpMessageHandler(
        Func<HttpRequestMessage, HttpResponseMessage> respond
    ) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        ) => Task.FromResult(respond(request));
    }
}
