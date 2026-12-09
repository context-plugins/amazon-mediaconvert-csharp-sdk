using System.Threading;
using System.Threading.Tasks;
using AmazonMediaconvert.Core.Models;

namespace AmazonMediaconvert.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
