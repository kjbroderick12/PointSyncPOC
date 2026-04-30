using Microsoft.Extensions.Options;
using PointSyncPOC.Configuration;
using PointSyncPOC.DTOs;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

public class AzureDevOpsService
{
    private readonly HttpClient _httpClient;
    private readonly AzureDevOpsSettings _settings;

    public AzureDevOpsService(
        HttpClient httpClient,
        IOptions<AzureDevOpsSettings> options)
    {
        _httpClient = httpClient;
        _settings = options.Value;
    }

    public async Task<List<WorkItemDto>> GetCompletedWorkItemsAsync(string userEmail)
    {
        var ids = await GetCompletedWorkItemIdsAsync(userEmail);

        return ids.Any()
            ? await GetWorkItemDetailsAsync(ids)
            : new List<WorkItemDto>();

    }

    private async Task<List<int>> GetCompletedWorkItemIdsAsync(string userEmail)
    {
        var wiql = BuildCompletedWorkItemsQuery(userEmail);

        var request = CreatePostRequest(
            $"https://dev.azure.com/{_settings.Org}/{_settings.Project}/_apis/wit/wiql?api-version=7.0",
            wiql);

        var json = await SendRequestAsync(request);

        using var doc = JsonDocument.Parse(json);

        return doc.RootElement
            .GetProperty("workItems")
            .EnumerateArray()
            .Select(x => x.GetProperty("id").GetInt32())
            .ToList();
    }

    // Get Details (Org-Level)
    private async Task<List<WorkItemDto>> GetWorkItemDetailsAsync(List<int> ids)
    {
        if (ids == null || !ids.Any())
            return new List<WorkItemDto>();

        const int batchSize = 100;
        var results = new List<WorkItemDto>();

        foreach (var batch in ids.Chunk(batchSize))
        {
            var idString = string.Join(",", batch);

            var request = CreateGetRequest(
                $"https://dev.azure.com/{_settings.Org}/_apis/wit/workitems?ids={idString}&api-version=7.0");

            var json = await SendRequestAsync(request);

            using var doc = JsonDocument.Parse(json);

            if (doc.RootElement.TryGetProperty("value", out var items))
            {
                results.AddRange(
                    items.EnumerateArray()
                         .Select(MapToDto)
                );
            }
        }

        return results;
    }

    // Mapping
    private WorkItemDto MapToDto(JsonElement item)
    {
        if (!item.TryGetProperty("fields", out var fields))
            return new WorkItemDto();

        return new WorkItemDto
        {
            Id = item.GetProperty("id").GetInt32(),

            AssignedTo = TryGetString(fields, "System.AssignedTo", "displayName"),
            AssignedToEmail = TryGetString(fields, "System.AssignedTo", "uniqueName"),

            StoryPoints = ParseWorkEffort(
                TryGetString(fields, "Custom.WorkEffort", null) 
            ),

            CompletedDate = TryGetDate(fields, "Microsoft.VSTS.Common.ClosedDate")
        };
    }

    // Work Effort Parser
    private int? ParseWorkEffort(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        var numberPart = value.Split('-')[0].Trim();

        return int.TryParse(numberPart, out var result)
            ? result
            : null;
    }

    // WIQL
    private object BuildCompletedWorkItemsQuery(string userEmail)
    {
        var startOfMonth = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
        var startOfNextMonth = startOfMonth.AddMonths(1);

        var start = startOfMonth.ToString("yyyy-MM-ddTHH:mm:ssZ");
        var end = startOfNextMonth.ToString("yyyy-MM-ddTHH:mm:ssZ");

        return new
        {
            query = $@"
SELECT [System.Id], [System.Title], [System.State], [Microsoft.VSTS.Common.ClosedDate]
FROM WorkItems
WHERE
    [System.TeamProject] = '{_settings.Project}'
    AND [System.State] IN ('Done', 'Development Complete')
    AND [System.AssignedTo] = '{userEmail}'
    AND [Microsoft.VSTS.Common.ClosedDate] >= '{start}'
    AND [Microsoft.VSTS.Common.ClosedDate] < '{end}'
ORDER BY [Microsoft.VSTS.Common.ClosedDate] DESC"
        };
    }

    // Helpers
    private HttpRequestMessage CreatePostRequest(string url, object body)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(body),
                Encoding.UTF8,
                "application/json")
        };

        request.Headers.Authorization = GetAuthHeader();
        return request;
    }

    private HttpRequestMessage CreateGetRequest(string url)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Authorization = GetAuthHeader();
        return request;
    }

    private async Task<string> SendRequestAsync(HttpRequestMessage request)
    {
        var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync();
    }

    private AuthenticationHeaderValue GetAuthHeader()
    {
        var token = Convert.ToBase64String(
            Encoding.ASCII.GetBytes($":{_settings.Pat}")
        );

        return new AuthenticationHeaderValue("Basic", token);
    }

    // Field Helpers
    private string? TryGetString(JsonElement fields, string fieldName, string? subProperty)
    {
        if (!fields.TryGetProperty(fieldName, out var field))
            return null;

        if (string.IsNullOrEmpty(subProperty))
            return field.GetString();

        return field.TryGetProperty(subProperty, out var value)
            ? value.GetString()
            : null;
    }

    private DateTime? TryGetDate(JsonElement fields, string fieldName)
    {
        return fields.TryGetProperty(fieldName, out var field)
            ? field.GetDateTime()
            : null;
    }
}