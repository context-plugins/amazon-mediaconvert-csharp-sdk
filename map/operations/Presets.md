<!-- Generated file — do not edit; regenerated with the SDK. -->

# Presets — operations

Accessor: `client.Presets` · Source: `src/AmazonMediaconvert/Api/Presets.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreatePreset

- **Auth**: `options.Sigv4`
- **Signature**: `CreatePreset(CreatePresetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreatePresetResponse`
- **Error**: `ApiException<CreatePresetError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePresetRequest` | `src/AmazonMediaconvert/Requests/Presets/CreatePresetRequest.cs` |
| `Presets2017829Request` | `src/AmazonMediaconvert/Models/Presets2017829Request.cs` |
| `CreatePresetResponse` | `src/AmazonMediaconvert/Models/CreatePresetResponse.cs` |
| `CreatePresetError` | `src/AmazonMediaconvert/Errors/CreatePresetError.cs` |
| `BadRequestException` | `src/AmazonMediaconvert/Models/BadRequestException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonMediaconvert/Models/ServiceQuotaExceededException.cs` |
| `ForbiddenException` | `src/AmazonMediaconvert/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconvert/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconvert/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconvert/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconvert/Models/InternalServerErrorException.cs` |

### DeletePreset

- **Auth**: `options.Sigv4`
- **Signature**: `DeletePreset(DeletePresetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeletePresetError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePresetRequest` | `src/AmazonMediaconvert/Requests/Presets/DeletePresetRequest.cs` |
| `DeletePresetError` | `src/AmazonMediaconvert/Errors/DeletePresetError.cs` |
| `BadRequestException` | `src/AmazonMediaconvert/Models/BadRequestException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonMediaconvert/Models/ServiceQuotaExceededException.cs` |
| `ForbiddenException` | `src/AmazonMediaconvert/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconvert/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconvert/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconvert/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconvert/Models/InternalServerErrorException.cs` |

### GetPreset

- **Auth**: `options.Sigv4`
- **Signature**: `GetPreset(GetPresetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `GetPresetResponse`
- **Error**: `ApiException<GetPresetError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPresetRequest` | `src/AmazonMediaconvert/Requests/Presets/GetPresetRequest.cs` |
| `GetPresetResponse` | `src/AmazonMediaconvert/Models/GetPresetResponse.cs` |
| `GetPresetError` | `src/AmazonMediaconvert/Errors/GetPresetError.cs` |
| `BadRequestException` | `src/AmazonMediaconvert/Models/BadRequestException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonMediaconvert/Models/ServiceQuotaExceededException.cs` |
| `ForbiddenException` | `src/AmazonMediaconvert/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconvert/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconvert/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconvert/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconvert/Models/InternalServerErrorException.cs` |

### ListPresets

- **Auth**: `options.Sigv4`
- **Signature**: `ListPresets(ListPresetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `category` ← `Category`, `listBy` ← `ListBy`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `order` ← `Order`
- **Returns**: `ListPresetsResponse`
- **Error**: `ApiException<ListPresetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPresetsRequest` | `src/AmazonMediaconvert/Requests/Presets/ListPresetsRequest.cs` |
| `ListBy` | `src/AmazonMediaconvert/Models/Enums/ListBy.cs` |
| `Order` | `src/AmazonMediaconvert/Models/Enums/Order.cs` |
| `ListPresetsResponse` | `src/AmazonMediaconvert/Models/ListPresetsResponse.cs` |
| `ListPresetsError` | `src/AmazonMediaconvert/Errors/ListPresetsError.cs` |
| `BadRequestException` | `src/AmazonMediaconvert/Models/BadRequestException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonMediaconvert/Models/ServiceQuotaExceededException.cs` |
| `ForbiddenException` | `src/AmazonMediaconvert/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconvert/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconvert/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconvert/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconvert/Models/InternalServerErrorException.cs` |

### UpdatePreset

- **Auth**: `options.Sigv4`
- **Signature**: `UpdatePreset(UpdatePresetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `UpdatePresetResponse`
- **Error**: `ApiException<UpdatePresetError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePresetRequest` | `src/AmazonMediaconvert/Requests/Presets/UpdatePresetRequest.cs` |
| `Presets2017829RequestUpdatePreset` | `src/AmazonMediaconvert/Models/Presets2017829RequestUpdatePreset.cs` |
| `UpdatePresetResponse` | `src/AmazonMediaconvert/Models/UpdatePresetResponse.cs` |
| `UpdatePresetError` | `src/AmazonMediaconvert/Errors/UpdatePresetError.cs` |
| `BadRequestException` | `src/AmazonMediaconvert/Models/BadRequestException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonMediaconvert/Models/ServiceQuotaExceededException.cs` |
| `ForbiddenException` | `src/AmazonMediaconvert/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconvert/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconvert/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconvert/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconvert/Models/InternalServerErrorException.cs` |

