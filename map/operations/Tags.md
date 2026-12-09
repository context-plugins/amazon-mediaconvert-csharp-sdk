<!-- Generated file — do not edit; regenerated with the SDK. -->

# Tags — operations

Accessor: `client.Tags` · Source: `src/AmazonMediaconvert/Api/Tags.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListTagsForResource

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Returns**: `ListTagsForResourceResponse`
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceRequest` | `src/AmazonMediaconvert/Requests/Tags/ListTagsForResourceRequest.cs` |
| `ListTagsForResourceResponse` | `src/AmazonMediaconvert/Models/ListTagsForResourceResponse.cs` |
| `ListTagsForResourceError` | `src/AmazonMediaconvert/Errors/ListTagsForResourceError.cs` |
| `BadRequestException` | `src/AmazonMediaconvert/Models/BadRequestException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonMediaconvert/Models/ServiceQuotaExceededException.cs` |
| `ForbiddenException` | `src/AmazonMediaconvert/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconvert/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconvert/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconvert/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconvert/Models/InternalServerErrorException.cs` |

### TagResource

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceRequest` | `src/AmazonMediaconvert/Requests/Tags/TagResourceRequest.cs` |
| `Tags2017829RequestTagResource` | `src/AmazonMediaconvert/Models/Tags2017829RequestTagResource.cs` |
| `TagResourceError` | `src/AmazonMediaconvert/Errors/TagResourceError.cs` |
| `BadRequestException` | `src/AmazonMediaconvert/Models/BadRequestException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonMediaconvert/Models/ServiceQuotaExceededException.cs` |
| `ForbiddenException` | `src/AmazonMediaconvert/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconvert/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconvert/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconvert/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconvert/Models/InternalServerErrorException.cs` |

### UntagResource

- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceRequest` | `src/AmazonMediaconvert/Requests/Tags/UntagResourceRequest.cs` |
| `Tags2017829Request` | `src/AmazonMediaconvert/Models/Tags2017829Request.cs` |
| `UntagResourceError` | `src/AmazonMediaconvert/Errors/UntagResourceError.cs` |
| `BadRequestException` | `src/AmazonMediaconvert/Models/BadRequestException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonMediaconvert/Models/ServiceQuotaExceededException.cs` |
| `ForbiddenException` | `src/AmazonMediaconvert/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconvert/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconvert/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconvert/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconvert/Models/InternalServerErrorException.cs` |

