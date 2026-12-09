<!-- Generated file — do not edit; regenerated with the SDK. -->

# Endpoints — operations

Accessor: `client.Endpoints` · Source: `src/AmazonMediaconvert/Api/Endpoints.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeEndpoints

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEndpoints(DescribeEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DescribeEndpointsResponse`
- **Error**: `ApiException<DescribeEndpointsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeEndpointsRequest` | `src/AmazonMediaconvert/Requests/Endpoints/DescribeEndpointsRequest.cs` |
| `Endpoints2017829Request` | `src/AmazonMediaconvert/Models/Endpoints2017829Request.cs` |
| `DescribeEndpointsResponse` | `src/AmazonMediaconvert/Models/DescribeEndpointsResponse.cs` |
| `DescribeEndpointsError` | `src/AmazonMediaconvert/Errors/DescribeEndpointsError.cs` |
| `BadRequestException` | `src/AmazonMediaconvert/Models/BadRequestException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonMediaconvert/Models/ServiceQuotaExceededException.cs` |
| `ForbiddenException` | `src/AmazonMediaconvert/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconvert/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconvert/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconvert/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconvert/Models/InternalServerErrorException.cs` |

