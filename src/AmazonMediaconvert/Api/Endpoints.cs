using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonMediaconvert.Core;
using AmazonMediaconvert.Core.Exceptions;
using AmazonMediaconvert.Core.Models;
using AmazonMediaconvert.Core.Request;
using AmazonMediaconvert.Core.Response;
using AmazonMediaconvert.Errors;
using AmazonMediaconvert.Models;
using AmazonMediaconvert.Requests.Endpoints;

namespace AmazonMediaconvert.Api;

public sealed class Endpoints
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Endpoints(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Describe Endpoints
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeEndpointsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeEndpointsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Send a request with an empty body to the regional API endpoint to get your account API endpoint. Note that DescribeEndpoints is no longer required. We recommend that you send your requests directly to the regional endpoint instead.
    /// </remarks>
    public Task<DescribeEndpointsResponse> DescribeEndpoints(DescribeEndpointsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2017-08-29/endpoints"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DescribeEndpointsResponse>(),
            DescribeEndpointsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
