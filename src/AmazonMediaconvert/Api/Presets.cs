using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AmazonMediaconvert.Core;
using AmazonMediaconvert.Core.Exceptions;
using AmazonMediaconvert.Core.Models;
using AmazonMediaconvert.Core.Request;
using AmazonMediaconvert.Core.Response;
using AmazonMediaconvert.Errors;
using AmazonMediaconvert.Models;
using AmazonMediaconvert.Requests.Presets;

namespace AmazonMediaconvert.Api;

public sealed class Presets
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Presets(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Preset
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreatePresetResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreatePresetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a new preset. For information about job templates see the User Guide at http://docs.aws.amazon.com/mediaconvert/latest/ug/what-is.html
    /// </remarks>
    public Task<CreatePresetResponse> CreatePreset(CreatePresetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2017-08-29/presets"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreatePresetResponse>(),
            CreatePresetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Preset
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeletePresetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Permanently delete a preset you have created.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeletePreset(DeletePresetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2017-08-29/presets/{Name}"),
            [new TemplateParam("Name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeletePresetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Preset
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetPresetResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPresetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve the JSON for a specific preset.
    /// </remarks>
    public Task<GetPresetResponse> GetPreset(GetPresetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2017-08-29/presets/{Name}"),
            [new TemplateParam("Name", request.Name)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetPresetResponse>(),
            GetPresetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Presets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListPresetsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPresetsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a JSON array of up to twenty of your presets. This will return the presets themselves, not just a list of them. To retrieve the next twenty presets, use the nextToken string returned with the array.
    /// </remarks>
    public Task<ListPresetsResponse> ListPresets(ListPresetsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2017-08-29/presets"),
            [],
            [
                new Param("category", request.Category),
                new Param("listBy", request.ListBy),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("order", request.Order),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListPresetsResponse>(),
            ListPresetsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Preset
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdatePresetResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdatePresetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Modify one of your existing presets.
    /// </remarks>
    public Task<UpdatePresetResponse> UpdatePreset(UpdatePresetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2017-08-29/presets/{Name}"),
            [new TemplateParam("Name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdatePresetResponse>(),
            UpdatePresetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
