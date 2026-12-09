using System.Net.Http;
using AmazonMediaconvert.Api;
using AmazonMediaconvert.Core;
using AmazonMediaconvert.Core.Configuration;
using AmazonMediaconvert.Core.Logging;
using AmazonMediaconvert.Core.Models;

namespace AmazonMediaconvert;

/// <summary>
/// Generated from AWS's published Smithy model for AWS Elemental MediaConvert. 2 operation(s).
/// </summary>
public sealed class AmazonMediaconvertClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonMediaconvertClient(HttpClient httpClient, AmazonMediaconvertClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonMediaconvertClient/2017-08-29 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2017-08-29"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_MEDIACONVERT_LOG"),
            "AmazonMediaconvertClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public Certificates Certificates => field ??= new Certificates(_rawClient, _server, _auth);

    public Endpoints Endpoints => field ??= new Endpoints(_rawClient, _server, _auth);

    public JobTemplates JobTemplates => field ??= new JobTemplates(_rawClient, _server, _auth);

    public Jobs Jobs => field ??= new Jobs(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public PolicyApi PolicyApi => field ??= new PolicyApi(_rawClient, _server, _auth);

    public Presets Presets => field ??= new Presets(_rawClient, _server, _auth);

    public Queues Queues => field ??= new Queues(_rawClient, _server, _auth);

    public Tags Tags => field ??= new Tags(_rawClient, _server, _auth);
}
