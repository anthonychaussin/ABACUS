using System.Text.Json;
using ABACUS.Core;

namespace ABACUS.CRM;

/// <summary>
/// High-level SDK facade for the CRM module.
/// </summary>
public interface ICRMClient : IAbacusModuleClient
{
    /// <summary>
    /// Underlying generated client for advanced or not-yet-wrapped endpoints.
    /// </summary>
    ABACUS_CRMClient Raw { get; }

    /// <summary>
    /// Lists subjects (first page).
    /// </summary>
    Task<ODataPage<JsonElement>> ListSubjectsAsync(
        ODataQuery? query = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists subjects deserialized as <typeparamref name="T"/>.
    /// </summary>
    Task<ODataPage<T>> ListSubjectsAsAsync<T>(
        ODataQuery? query = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Enumerates subjects following <c>@odata.nextLink</c>.
    /// </summary>
    IAsyncEnumerable<JsonElement> EnumerateSubjectsAsync(
        ODataQuery? query = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a subject by id.
    /// </summary>
    Task<AbacusResponse<JsonElement>> GetSubjectAsync(
        string id,
        ODataQuery? query = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a subject from a JSON-compatible payload.
    /// Include <c>FreeFields</c> (V2026) for ASI free fields.
    /// </summary>
    Task<AbacusResponse<string>> CreateSubjectAsync(
        object payload,
        string? prefer = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a subject by mapping a model with <see cref="IAbacusFieldMapper"/>.
    /// </summary>
    Task<AbacusResponse<string>> CreateSubjectAsync<TModel>(
        TModel model,
        IAbacusFieldMapper mapper,
        string? prefer = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Patches a subject.
    /// Include <c>FreeFields</c> (V2026) for ASI free fields.
    /// </summary>
    Task<AbacusResponse<string>> PatchSubjectAsync(
        string id,
        object payload,
        string? prefer = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Patches a subject by mapping a model with <see cref="IAbacusFieldMapper"/>.
    /// </summary>
    Task<AbacusResponse<string>> PatchSubjectAsync<TModel>(
        string id,
        TModel model,
        IAbacusFieldMapper mapper,
        string? prefer = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a subject.
    /// </summary>
    Task<AbacusResponse<string>> DeleteSubjectAsync(
        string id,
        string? prefer = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists addresses (first page).
    /// </summary>
    Task<ODataPage<JsonElement>> ListAddressesAsync(
        ODataQuery? query = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// V2026 fuzzy full-text search over subjects (<c>SubjectSearch</c> OData function).
    /// </summary>
    Task<ODataPage<JsonElement>> SearchSubjectsAsync(
        SubjectSearchRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// V2026 fuzzy full-text search deserialized as <typeparamref name="T"/>.
    /// </summary>
    Task<ODataPage<T>> SearchSubjectsAsAsync<T>(
        SubjectSearchRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists activity templates (V2026, readonly).
    /// </summary>
    Task<ODataPage<JsonElement>> ListIssueTemplatesAsync(
        ODataQuery? query = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets an activity template by id (V2026).
    /// </summary>
    Task<AbacusResponse<JsonElement>> GetIssueTemplateAsync(
        string id,
        ODataQuery? query = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists activities / issues (V2026).
    /// </summary>
    Task<ODataPage<JsonElement>> ListIssuesAsync(
        ODataQuery? query = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets an activity by id (V2026).
    /// </summary>
    Task<AbacusResponse<JsonElement>> GetIssueAsync(
        string id,
        ODataQuery? query = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates an activity. Payload must include <c>TemplateId</c> (V2026).
    /// </summary>
    Task<AbacusResponse<string>> CreateIssueAsync(
        object payload,
        string? prefer = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Patches an activity (V2026).
    /// </summary>
    Task<AbacusResponse<string>> PatchIssueAsync(
        string id,
        object payload,
        string? prefer = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes an activity (V2026).
    /// </summary>
    Task<AbacusResponse<string>> DeleteIssueAsync(
        string id,
        string? prefer = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists newsletter subscribers (V2026).
    /// </summary>
    Task<ODataPage<JsonElement>> ListNewsletterSubscribersAsync(
        ODataQuery? query = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a newsletter subscriber by id (V2026).
    /// </summary>
    Task<AbacusResponse<JsonElement>> GetNewsletterSubscriberAsync(
        string id,
        ODataQuery? query = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Subscribes a recipient to a newsletter list (V2026).
    /// </summary>
    Task<AbacusResponse<string>> CreateNewsletterSubscriberAsync(
        object payload,
        string? prefer = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes a newsletter subscriber (V2026).
    /// </summary>
    Task<AbacusResponse<string>> DeleteNewsletterSubscriberAsync(
        string id,
        string? prefer = null,
        CancellationToken cancellationToken = default);

    /// <summary>Lists newsletter lists (V2026).</summary>
    Task<ODataPage<JsonElement>> ListNewslettersAsync(
        ODataQuery? query = null,
        CancellationToken cancellationToken = default);

    /// <summary>Gets a newsletter list by id (V2026).</summary>
    Task<AbacusResponse<JsonElement>> GetNewsletterAsync(
        string id,
        ODataQuery? query = null,
        CancellationToken cancellationToken = default);

    /// <summary>Creates a newsletter list (V2026).</summary>
    Task<AbacusResponse<string>> CreateNewsletterAsync(
        object payload,
        string? prefer = null,
        CancellationToken cancellationToken = default);

    /// <summary>Updates a newsletter list (V2026).</summary>
    Task<AbacusResponse<string>> PatchNewsletterAsync(
        string id,
        object payload,
        string? prefer = null,
        CancellationToken cancellationToken = default);

    /// <summary>Deletes a newsletter list (V2026).</summary>
    Task<AbacusResponse<string>> DeleteNewsletterAsync(
        string id,
        string? prefer = null,
        CancellationToken cancellationToken = default);
}
