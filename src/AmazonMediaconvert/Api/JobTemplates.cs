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
using AmazonMediaconvert.Requests.JobTemplates;

namespace AmazonMediaconvert.Api;

public sealed class JobTemplates
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal JobTemplates(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Job Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateJobTemplateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateJobTemplateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a new job template. For information about job templates see the User Guide at http://docs.aws.amazon.com/mediaconvert/latest/ug/what-is.html
    /// </remarks>
    public Task<CreateJobTemplateResponse> CreateJobTemplate(CreateJobTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2017-08-29/jobTemplates"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateJobTemplateResponse>(),
            CreateJobTemplateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Job Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteJobTemplateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Permanently delete a job template you have created.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteJobTemplate(DeleteJobTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2017-08-29/jobTemplates/{Name}"),
            [new TemplateParam("Name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteJobTemplateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Job Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetJobTemplateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetJobTemplateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve the JSON for a specific job template.
    /// </remarks>
    public Task<GetJobTemplateResponse> GetJobTemplate(GetJobTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2017-08-29/jobTemplates/{Name}"),
            [new TemplateParam("Name", request.Name)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetJobTemplateResponse>(),
            GetJobTemplateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Job Templates
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListJobTemplatesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListJobTemplatesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a JSON array of up to twenty of your job templates. This will return the templates themselves, not just a list of them. To retrieve the next twenty templates, use the nextToken string returned with the array
    /// </remarks>
    public Task<ListJobTemplatesResponse> ListJobTemplates(ListJobTemplatesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2017-08-29/jobTemplates"),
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
            JsonResponse.Create<ListJobTemplatesResponse>(),
            ListJobTemplatesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Job Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateJobTemplateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateJobTemplateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Modify one of your existing job templates.
    /// </remarks>
    public Task<UpdateJobTemplateResponse> UpdateJobTemplate(UpdateJobTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2017-08-29/jobTemplates/{Name}"),
            [new TemplateParam("Name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateJobTemplateResponse>(),
            UpdateJobTemplateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
