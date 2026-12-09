<!-- Generated file — do not edit; regenerated with the SDK. -->

# PolicyApi — operations

Accessor: `client.PolicyApi` · Source: `src/AmazonMediaconvert/Api/PolicyApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeletePolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DeletePolicy(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeletePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePolicyError` | `src/AmazonMediaconvert/Errors/DeletePolicyError.cs` |
| `BadRequestException` | `src/AmazonMediaconvert/Models/BadRequestException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonMediaconvert/Models/ServiceQuotaExceededException.cs` |
| `ForbiddenException` | `src/AmazonMediaconvert/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconvert/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconvert/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconvert/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconvert/Models/InternalServerErrorException.cs` |

### GetPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `GetPolicy(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetPolicyResponse`
- **Error**: `ApiException<GetPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPolicyResponse` | `src/AmazonMediaconvert/Models/GetPolicyResponse.cs` |
| `GetPolicyError` | `src/AmazonMediaconvert/Errors/GetPolicyError.cs` |
| `BadRequestException` | `src/AmazonMediaconvert/Models/BadRequestException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonMediaconvert/Models/ServiceQuotaExceededException.cs` |
| `ForbiddenException` | `src/AmazonMediaconvert/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconvert/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconvert/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconvert/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconvert/Models/InternalServerErrorException.cs` |

### PutPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `PutPolicy(PutPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `PutPolicyResponse`
- **Error**: `ApiException<PutPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutPolicyRequest` | `src/AmazonMediaconvert/Requests/PolicyApi/PutPolicyRequest.cs` |
| `Policy2017829Request` | `src/AmazonMediaconvert/Models/Policy2017829Request.cs` |
| `PutPolicyResponse` | `src/AmazonMediaconvert/Models/PutPolicyResponse.cs` |
| `PutPolicyError` | `src/AmazonMediaconvert/Errors/PutPolicyError.cs` |
| `BadRequestException` | `src/AmazonMediaconvert/Models/BadRequestException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonMediaconvert/Models/ServiceQuotaExceededException.cs` |
| `ForbiddenException` | `src/AmazonMediaconvert/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconvert/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconvert/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconvert/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconvert/Models/InternalServerErrorException.cs` |

