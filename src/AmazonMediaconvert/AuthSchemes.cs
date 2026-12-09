using AmazonMediaconvert.Core;
using AmazonMediaconvert.Core.Authentication;
using AmazonMediaconvert.Core.Authentication.ApiKey;

namespace AmazonMediaconvert;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonMediaconvertClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_MEDIACONVERT_SIGV4"));
    }
}
