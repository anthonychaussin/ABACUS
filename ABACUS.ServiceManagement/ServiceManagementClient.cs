using System.Text.Json;
using ABACUS.Core;

namespace ABACUS.ServiceManagement;

/// <summary>Default implementation for the Service Management module wrapper.</summary>
public sealed class ServiceManagementClient : IServiceManagementClient
{
    private readonly HttpClient _httpClient;
    public string ModuleName => "ServiceManagement";
    public ABACUS_ServiceManagementClient Raw { get; }

    public ServiceManagementClient(HttpClient httpClient)
    {
        ArgumentNullException.ThrowIfNull(httpClient);
        _httpClient = httpClient;
        Raw = new ABACUS_ServiceManagementClient(httpClient);
    }

    public Task<ODataPage<JsonElement>> ListServiceObjectIssuesAsync(ODataQuery? query = null, CancellationToken cancellationToken = default) =>
        AbacusODataEntity.ListAsync(_httpClient, "/ServiceObjectIssues", query, cancellationToken);

    public Task<AbacusResponse<JsonElement>> GetServiceObjectIssueAsync(string id, string issueNumber, ODataQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentException.ThrowIfNullOrWhiteSpace(issueNumber);
        return AbacusODataEntity.GetAsync(_httpClient, $"/ServiceObjectIssues(Id={id},IssueNumber={issueNumber})", query, cancellationToken);
    }

    public Task<ODataPage<JsonElement>> ListServiceObjectChecklistElementsAsync(ODataQuery? query = null, CancellationToken cancellationToken = default) =>
        AbacusODataEntity.ListAsync(_httpClient, "/ServiceObjectChecklistElements", query, cancellationToken);

    public Task<AbacusResponse<JsonElement>> GetServiceObjectChecklistElementAsync(string id, string definitionId, ODataQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentException.ThrowIfNullOrWhiteSpace(definitionId);
        return AbacusODataEntity.GetAsync(_httpClient, $"/ServiceObjectChecklistElements(Id={id},DefinitionId={definitionId})", query, cancellationToken);
    }
}
