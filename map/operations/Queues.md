<!-- Generated file — do not edit; regenerated with the SDK. -->

# Queues — operations

Accessor: `client.Queues` · Source: `src/AmazonMediaconvert/Api/Queues.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateQueue

- **Auth**: `options.Sigv4`
- **Signature**: `CreateQueue(CreateQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateQueueResponse`
- **Error**: `ApiException<CreateQueueError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateQueueRequest` | `src/AmazonMediaconvert/Requests/Queues/CreateQueueRequest.cs` |
| `Queues2017829Request` | `src/AmazonMediaconvert/Models/Queues2017829Request.cs` |
| `CreateQueueResponse` | `src/AmazonMediaconvert/Models/CreateQueueResponse.cs` |
| `CreateQueueError` | `src/AmazonMediaconvert/Errors/CreateQueueError.cs` |
| `BadRequestException` | `src/AmazonMediaconvert/Models/BadRequestException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonMediaconvert/Models/ServiceQuotaExceededException.cs` |
| `ForbiddenException` | `src/AmazonMediaconvert/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconvert/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconvert/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconvert/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconvert/Models/InternalServerErrorException.cs` |

### DeleteQueue

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteQueue(DeleteQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteQueueError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteQueueRequest` | `src/AmazonMediaconvert/Requests/Queues/DeleteQueueRequest.cs` |
| `DeleteQueueError` | `src/AmazonMediaconvert/Errors/DeleteQueueError.cs` |
| `BadRequestException` | `src/AmazonMediaconvert/Models/BadRequestException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonMediaconvert/Models/ServiceQuotaExceededException.cs` |
| `ForbiddenException` | `src/AmazonMediaconvert/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconvert/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconvert/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconvert/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconvert/Models/InternalServerErrorException.cs` |

### GetQueue

- **Auth**: `options.Sigv4`
- **Signature**: `GetQueue(GetQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `GetQueueResponse`
- **Error**: `ApiException<GetQueueError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetQueueRequest` | `src/AmazonMediaconvert/Requests/Queues/GetQueueRequest.cs` |
| `GetQueueResponse` | `src/AmazonMediaconvert/Models/GetQueueResponse.cs` |
| `GetQueueError` | `src/AmazonMediaconvert/Errors/GetQueueError.cs` |
| `BadRequestException` | `src/AmazonMediaconvert/Models/BadRequestException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonMediaconvert/Models/ServiceQuotaExceededException.cs` |
| `ForbiddenException` | `src/AmazonMediaconvert/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconvert/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconvert/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconvert/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconvert/Models/InternalServerErrorException.cs` |

### ListQueues

- **Auth**: `options.Sigv4`
- **Signature**: `ListQueues(ListQueuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `listBy` ← `ListBy`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `order` ← `Order`
- **Returns**: `ListQueuesResponse`
- **Error**: `ApiException<ListQueuesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListQueuesRequest` | `src/AmazonMediaconvert/Requests/Queues/ListQueuesRequest.cs` |
| `ListByAwsElementalMediaConvertQueuesApi` | `src/AmazonMediaconvert/Models/Enums/ListByAwsElementalMediaConvertQueuesApi.cs` |
| `Order` | `src/AmazonMediaconvert/Models/Enums/Order.cs` |
| `ListQueuesResponse` | `src/AmazonMediaconvert/Models/ListQueuesResponse.cs` |
| `ListQueuesError` | `src/AmazonMediaconvert/Errors/ListQueuesError.cs` |
| `BadRequestException` | `src/AmazonMediaconvert/Models/BadRequestException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonMediaconvert/Models/ServiceQuotaExceededException.cs` |
| `ForbiddenException` | `src/AmazonMediaconvert/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconvert/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconvert/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconvert/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconvert/Models/InternalServerErrorException.cs` |

### UpdateQueue

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateQueue(UpdateQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `UpdateQueueResponse`
- **Error**: `ApiException<UpdateQueueError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateQueueRequest` | `src/AmazonMediaconvert/Requests/Queues/UpdateQueueRequest.cs` |
| `Queues2017829RequestUpdateQueue` | `src/AmazonMediaconvert/Models/Queues2017829RequestUpdateQueue.cs` |
| `UpdateQueueResponse` | `src/AmazonMediaconvert/Models/UpdateQueueResponse.cs` |
| `UpdateQueueError` | `src/AmazonMediaconvert/Errors/UpdateQueueError.cs` |
| `BadRequestException` | `src/AmazonMediaconvert/Models/BadRequestException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonMediaconvert/Models/ServiceQuotaExceededException.cs` |
| `ForbiddenException` | `src/AmazonMediaconvert/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconvert/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconvert/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconvert/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconvert/Models/InternalServerErrorException.cs` |

