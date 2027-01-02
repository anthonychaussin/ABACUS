using System.Net;
using System.Text;
using System.Text.Json;
using ABACUS.Core;
using ABACUS.ServiceManagement;

namespace ABACUS.Tests;

public sealed class ServiceManagementClientTests
{
    [Fact]
    public async Task ListsServiceObjectIssuesWithODataQuery()
    {
        using var handler = new CapturingHttpMessageHandler((_, _) => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("{\"value\":[{\"Id\":\"1\"}]}", Encoding.UTF8, "application/json")
        });
        using var http = new HttpClient(handler) { BaseAddress = new Uri("https://example.invalid") };
        var client = new ServiceManagementClient(http);

        var page = await client.ListServiceObjectIssuesAsync(ODataQuery.Create().Top(5));

        Assert.Equal("/ServiceObjectIssues?$top=5", handler.Requests[0].RequestUri?.PathAndQuery);
        Assert.Equal(JsonValueKind.Object, Assert.Single(page.Value).ValueKind);
    }

    [Fact]
    public async Task GetsCompositeServiceObjectKeys()
    {
        using var handler = new CapturingHttpMessageHandler((_, _) => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("{\"Id\":\"7\"}", Encoding.UTF8, "application/json")
        });
        using var http = new HttpClient(handler) { BaseAddress = new Uri("https://example.invalid") };
        var client = new ServiceManagementClient(http);

        await client.GetServiceObjectIssueAsync("7", "2");
        await client.GetServiceObjectChecklistElementAsync("7", "3");

        Assert.Equal("/ServiceObjectIssues(Id=7,IssueNumber=2)", handler.Requests[0].RequestUri?.AbsolutePath);
        Assert.Equal("/ServiceObjectChecklistElements(Id=7,DefinitionId=3)", handler.Requests[1].RequestUri?.AbsolutePath);
    }
}
