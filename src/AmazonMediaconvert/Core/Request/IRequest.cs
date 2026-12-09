using System.Net.Http;

namespace AmazonMediaconvert.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
