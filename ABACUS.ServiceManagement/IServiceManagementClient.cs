using System.Text.Json;
using ABACUS.Core;

namespace ABACUS.ServiceManagement;

/// <summary>High-level facade for V2026 Service and Contracts endpoints.</summary>
public interface IServiceManagementClient : IAbacusModuleClient
{
    /// <summary>Underlying generated client for additional endpoint operations.</summary>
    ABACUS_ServiceManagementClient Raw { get; }
    Task<ODataPage<JsonElement>> ListServiceObjectIssuesAsync(ODataQuery? query = null, CancellationToken cancellationToken = default);
    Task<AbacusResponse<JsonElement>> GetServiceObjectIssueAsync(string id, string issueNumber, ODataQuery? query = null, CancellationToken cancellationToken = default);
    Task<ODataPage<JsonElement>> ListServiceObjectChecklistElementsAsync(ODataQuery? query = null, CancellationToken cancellationToken = default);
    Task<AbacusResponse<JsonElement>> GetServiceObjectChecklistElementAsync(string id, string definitionId, ODataQuery? query = null, CancellationToken cancellationToken = default);
}
