using System.Net.Http.Json;
using System.Text.Json;
using GameHub.Importer.Dtos;

namespace GameHub.Importer.Helpers;

public static class ImportHelper
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
    };

    public static async Task<List<T>> GetItemsAsync<T>(
        HttpClient client,
        string url,
        string apiKey,
        int targetCount,
        int pageSize
    )
        where T : class
    {
        List<T> items = [];
        int page = 1;

        while (items.Count < targetCount)
        {
            string paramUrl = url + $"?key={apiKey}&page_size={pageSize}&page={page}";
            try
            {
                var response = await client.GetFromJsonAsync<ApiResponse<T>>(paramUrl, JsonOptions);
                if (response is null)
                {
                    break;
                }

                items.AddRange(response.Results);

                if (response.Next is null)
                {
                    break;
                }
                page++;
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"Chyba při získávání dat requestu: url: {url}, page: {page}. Message {ex.Message}"
                );
                throw;
            }
        }

        return items;
    }

    public static ParentPlatformDto? FindParentPlatform(
        ICollection<ParentPlatformDto> parentPlatforms,
        PlatformDto platform
    )
    {
        foreach (var parent in parentPlatforms)
        {
            if (parent.Platforms.Contains(platform))
            {
                return parent;
            }
        }

        return null;
    }
}
