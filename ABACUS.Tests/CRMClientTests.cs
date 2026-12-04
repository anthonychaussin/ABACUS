using System.Net;
using System.Text;
using System.Text.Json;
using ABACUS.Core;
using ABACUS.CRM;

namespace ABACUS.Tests;

public sealed class CRMClientTests
{
    [Fact]
    public async Task ListSubjectsAsync_SendsODataQuery()
    {
        using var handler = new CapturingHttpMessageHandler((_, _) =>
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("""{"value":[{"Id":"1"}]}""", Encoding.UTF8, "application/json"),
            });
        using var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://example.invalid") };
        var client = new CRMClient(httpClient);

        var page = await client.ListSubjectsAsync(ODataQuery.Create().Top(10));

        Assert.Equal("/Subjects?$top=10", handler.Requests[0].RequestUri?.PathAndQuery);
        Assert.Equal(JsonValueKind.Object, Assert.Single(page.Value).ValueKind);
    }

    [Fact]
    public async Task CreateSubjectAsync_SendsPreferHeader()
    {
        using var handler = new CapturingHttpMessageHandler();
        using var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://example.invalid") };
        var client = new CRMClient(httpClient);

        await client.CreateSubjectAsync(new { Name = "Acme" }, prefer: AbacusHttp.PreferContinueOnError);

        var request = Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Post, request.Method);
        Assert.Equal("/Subjects", request.RequestUri?.AbsolutePath);
        Assert.Equal(AbacusHttp.PreferContinueOnError, request.Prefer);
        Assert.Contains("\"Name\":\"Acme\"", request.Body);
    }

    [Fact]
    public async Task CreateSubjectAsync_ThrowsArgumentNullException_ForNullPayload()
    {
        using var handler = new CapturingHttpMessageHandler();
        using var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://example.invalid") };
        var client = new CRMClient(httpClient);

        var exception = await Assert.ThrowsAsync<ArgumentNullException>(() => client.CreateSubjectAsync(null!));
        Assert.Equal("payload", exception.ParamName);
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task ListSubjectsAsync_ThrowsAbacusApiException_OnHttpFailure()
    {
        using var handler = new CapturingHttpMessageHandler(static (_, _) =>
        {
            var response = new HttpResponseMessage(HttpStatusCode.BadRequest)
            {
                Content = new StringContent("{\"error\":\"invalid\"}", Encoding.UTF8, "application/json"),
            };
            response.Headers.Add("X-Trace-Id", "trace-crm");
            return response;
        });
        using var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://example.invalid") };
        var client = new CRMClient(httpClient);

        var exception = await Assert.ThrowsAsync<AbacusApiException>(() => client.ListSubjectsAsync());

        Assert.Equal(400, exception.StatusCode);
        Assert.Equal("{\"error\":\"invalid\"}", exception.ResponseBody);
        Assert.Equal(["trace-crm"], exception.Headers["X-Trace-Id"]);
    }

    [Fact]
    public async Task SearchSubjectsAsync_BuildsODataFunctionPath()
    {
        using var handler = new CapturingHttpMessageHandler((_, _) =>
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("""{"value":[{"Name":"Swisscom AG"}]}""", Encoding.UTF8, "application/json"),
            });
        using var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://example.invalid") };
        var client = new CRMClient(httpClient);

        var page = await client.SearchSubjectsAsync(new SubjectSearchRequest("Swiss")
        {
            MaximumResults = 10,
            SubjectType = "Person",
        });

        Assert.Equal(
            "/SubjectSearch(SearchQuery='Swiss',MaximumResults=10,SubjectType=ch.abacus.adre.SubjectType'Person')",
            handler.Requests[0].RequestUri?.PathAndQuery);
        Assert.Equal("Swisscom AG", Assert.Single(page.Value).GetProperty("Name").GetString());
    }

    [Fact]
    public void SubjectSearchRequest_EscapesODataQuotes()
    {
        var path = new SubjectSearchRequest("O'Brien").ToODataPath();
        Assert.Equal("/SubjectSearch(SearchQuery='O''Brien')", path);
    }

    [Fact]
    public async Task CreateIssueAsync_PostsTemplatePayload()
    {
        using var handler = new CapturingHttpMessageHandler();
        using var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://example.invalid") };
        var client = new CRMClient(httpClient);

        await client.CreateIssueAsync(new
        {
            TemplateId = "a3814d58-bdc3-3fee-6d5f-bbf999b07abe",
            SubjectText = "Betreff der Aktivität",
        });

        var request = Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Post, request.Method);
        Assert.Equal("/Issues", request.RequestUri?.AbsolutePath);
        Assert.Contains("TemplateId", request.Body);
        Assert.Contains("Betreff", request.Body);
    }

    [Fact]
    public async Task ListIssueTemplatesAsync_HitsCollection()
    {
        using var handler = new CapturingHttpMessageHandler((_, _) =>
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("""{"value":[{"Id":"t1"}]}""", Encoding.UTF8, "application/json"),
            });
        using var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://example.invalid") };
        var client = new CRMClient(httpClient);

        await client.ListIssueTemplatesAsync(ODataQuery.Create().Top(5));

        Assert.Equal("/IssueTemplates?$top=5", handler.Requests[0].RequestUri?.PathAndQuery);
    }

    [Fact]
    public async Task CreateSubjectAsync_SendsFreeFields()
    {
        using var handler = new CapturingHttpMessageHandler();
        using var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://example.invalid") };
        var client = new CRMClient(httpClient);

        await client.CreateSubjectAsync(new
        {
            Name = "Acme",
            FreeFields = new { Field1 = "value" },
        });

        Assert.Contains("\"FreeFields\"", handler.Requests[0].Body);
        Assert.Contains("\"Field1\":\"value\"", handler.Requests[0].Body);
    }

    [Fact]
    public async Task NewsletterSubscriber_CreateAndDelete_UseExpectedPaths()
    {
        using var handler = new CapturingHttpMessageHandler();
        using var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://example.invalid") };
        var client = new CRMClient(httpClient);

        await client.CreateNewsletterSubscriberAsync(new { Email = "a@b.c" });
        await client.DeleteNewsletterSubscriberAsync("sub-1");

        Assert.Equal(2, handler.Requests.Count);
        Assert.Equal(HttpMethod.Post, handler.Requests[0].Method);
        Assert.Equal("/NewsletterSubscribers", handler.Requests[0].RequestUri?.AbsolutePath);
        Assert.Equal(HttpMethod.Delete, handler.Requests[1].Method);
        Assert.Equal("/NewsletterSubscribers(sub-1)", handler.Requests[1].RequestUri?.AbsolutePath);
    }

    [Fact]
    public async Task Newsletters_SupportCrudPaths()
    {
        using var handler = new CapturingHttpMessageHandler((_, _) =>
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{\"value\":[]}", Encoding.UTF8, "application/json"),
            });
        using var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://example.invalid") };
        var client = new CRMClient(httpClient);

        await client.ListNewslettersAsync(ODataQuery.Create().Top(10));
        await client.GetNewsletterAsync("list-1");
        await client.CreateNewsletterAsync(new { Name = "Customers" });
        await client.PatchNewsletterAsync("list-1", new { Name = "Customers FR" });
        await client.DeleteNewsletterAsync("list-1");

        Assert.Equal("/Newsletters?$top=10", handler.Requests[0].RequestUri?.PathAndQuery);
        Assert.Equal("/Newsletters(list-1)", handler.Requests[1].RequestUri?.AbsolutePath);
        Assert.Equal(HttpMethod.Post, handler.Requests[2].Method);
        Assert.Equal(HttpMethod.Patch, handler.Requests[3].Method);
        Assert.Equal(HttpMethod.Delete, handler.Requests[4].Method);
    }
}
