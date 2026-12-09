# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonMediaconvertClient](src/AmazonMediaconvert/AmazonMediaconvertClient.cs)

## Certificates

> Source: [Certificates](src/AmazonMediaconvert/Api/Certificates.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; AssociateCertificate(AssociateCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates an AWS Certificate Manager (ACM) Amazon Resource Name (ARN) with AWS Elemental MediaConvert.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Certificates.AssociateCertificate(new AssociateCertificateRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<AssociateCertificateError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateCertificateRequest](src/AmazonMediaconvert/Requests/Certificates/AssociateCertificateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonMediaconvert/Core/Exceptions/ApiException.cs)&lt;[AssociateCertificateError](src/AmazonMediaconvert/Errors/AssociateCertificateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DisassociateCertificate(DisassociateCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes an association between the Amazon Resource Name (ARN) of an AWS Certificate Manager (ACM) certificate and an AWS Elemental MediaConvert resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Certificates.DisassociateCertificate(new DisassociateCertificateRequest
    {
        Arn = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DisassociateCertificateError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateCertificateRequest](src/AmazonMediaconvert/Requests/Certificates/DisassociateCertificateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonMediaconvert/Core/Exceptions/ApiException.cs)&lt;[DisassociateCertificateError](src/AmazonMediaconvert/Errors/DisassociateCertificateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Endpoints

> Source: [Endpoints](src/AmazonMediaconvert/Api/Endpoints.cs)

<details>
<summary><code>Task&lt;DescribeEndpointsResponse&gt; DescribeEndpoints(DescribeEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Send a request with an empty body to the regional API endpoint to get your account API endpoint. Note that DescribeEndpoints is no longer required. We recommend that you send your requests directly to the regional endpoint instead.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Endpoints.DescribeEndpoints(new DescribeEndpointsRequest());
    // TODO: Handle 'response' of type DescribeEndpointsResponse
}
catch (ApiException<DescribeEndpointsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeEndpointsRequest](src/AmazonMediaconvert/Requests/Endpoints/DescribeEndpointsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeEndpointsResponse](src/AmazonMediaconvert/Models/DescribeEndpointsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconvert/Core/Exceptions/ApiException.cs)&lt;[DescribeEndpointsError](src/AmazonMediaconvert/Errors/DescribeEndpointsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## JobTemplates

> Source: [JobTemplates](src/AmazonMediaconvert/Api/JobTemplates.cs)

<details>
<summary><code>Task&lt;CreateJobTemplateResponse&gt; CreateJobTemplate(CreateJobTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a new job template. For information about job templates see the User Guide at http://docs.aws.amazon.com/mediaconvert/latest/ug/what-is.html

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.JobTemplates.CreateJobTemplate(new CreateJobTemplateRequest());
    // TODO: Handle 'response' of type CreateJobTemplateResponse
}
catch (ApiException<CreateJobTemplateError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateJobTemplateRequest](src/AmazonMediaconvert/Requests/JobTemplates/CreateJobTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateJobTemplateResponse](src/AmazonMediaconvert/Models/CreateJobTemplateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconvert/Core/Exceptions/ApiException.cs)&lt;[CreateJobTemplateError](src/AmazonMediaconvert/Errors/CreateJobTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteJobTemplate(DeleteJobTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Permanently delete a job template you have created.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.JobTemplates.DeleteJobTemplate(new DeleteJobTemplateRequest
    {
        Name = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteJobTemplateError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteJobTemplateRequest](src/AmazonMediaconvert/Requests/JobTemplates/DeleteJobTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonMediaconvert/Core/Exceptions/ApiException.cs)&lt;[DeleteJobTemplateError](src/AmazonMediaconvert/Errors/DeleteJobTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetJobTemplateResponse&gt; GetJobTemplate(GetJobTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve the JSON for a specific job template.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.JobTemplates.GetJobTemplate(new GetJobTemplateRequest { Name = "some example string" });
    // TODO: Handle 'response' of type GetJobTemplateResponse
}
catch (ApiException<GetJobTemplateError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetJobTemplateRequest](src/AmazonMediaconvert/Requests/JobTemplates/GetJobTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetJobTemplateResponse](src/AmazonMediaconvert/Models/GetJobTemplateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconvert/Core/Exceptions/ApiException.cs)&lt;[GetJobTemplateError](src/AmazonMediaconvert/Errors/GetJobTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListJobTemplatesResponse&gt; ListJobTemplates(ListJobTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve a JSON array of up to twenty of your job templates. This will return the templates themselves, not just a list of them. To retrieve the next twenty templates, use the nextToken string returned with the array

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.JobTemplates.ListJobTemplates(new ListJobTemplatesRequest());
    // TODO: Handle 'response' of type ListJobTemplatesResponse
}
catch (ApiException<ListJobTemplatesError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListJobTemplatesRequest](src/AmazonMediaconvert/Requests/JobTemplates/ListJobTemplatesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListJobTemplatesResponse](src/AmazonMediaconvert/Models/ListJobTemplatesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconvert/Core/Exceptions/ApiException.cs)&lt;[ListJobTemplatesError](src/AmazonMediaconvert/Errors/ListJobTemplatesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateJobTemplateResponse&gt; UpdateJobTemplate(UpdateJobTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modify one of your existing job templates.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.JobTemplates.UpdateJobTemplate(new UpdateJobTemplateRequest
    {
        Name = "some example string",
    });
    // TODO: Handle 'response' of type UpdateJobTemplateResponse
}
catch (ApiException<UpdateJobTemplateError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateJobTemplateRequest](src/AmazonMediaconvert/Requests/JobTemplates/UpdateJobTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateJobTemplateResponse](src/AmazonMediaconvert/Models/UpdateJobTemplateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconvert/Core/Exceptions/ApiException.cs)&lt;[UpdateJobTemplateError](src/AmazonMediaconvert/Errors/UpdateJobTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Jobs

> Source: [Jobs](src/AmazonMediaconvert/Api/Jobs.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; CancelJob(CancelJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Permanently cancel a job. Once you have canceled a job, you can't start it again.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.CancelJob(new CancelJobRequest { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<CancelJobError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelJobRequest](src/AmazonMediaconvert/Requests/Jobs/CancelJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonMediaconvert/Core/Exceptions/ApiException.cs)&lt;[CancelJobError](src/AmazonMediaconvert/Errors/CancelJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateJobResponse&gt; CreateJob(CreateJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a new transcoding job. For information about jobs and job settings, see the User Guide at http://docs.aws.amazon.com/mediaconvert/latest/ug/what-is.html

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.CreateJob(new CreateJobRequest());
    // TODO: Handle 'response' of type CreateJobResponse
}
catch (ApiException<CreateJobError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateJobRequest](src/AmazonMediaconvert/Requests/Jobs/CreateJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateJobResponse](src/AmazonMediaconvert/Models/CreateJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconvert/Core/Exceptions/ApiException.cs)&lt;[CreateJobError](src/AmazonMediaconvert/Errors/CreateJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetJobResponse&gt; GetJob(GetJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve the JSON for a specific transcoding job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.GetJob(new GetJobRequest { Id = "some example string" });
    // TODO: Handle 'response' of type GetJobResponse
}
catch (ApiException<GetJobError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetJobRequest](src/AmazonMediaconvert/Requests/Jobs/GetJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetJobResponse](src/AmazonMediaconvert/Models/GetJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconvert/Core/Exceptions/ApiException.cs)&lt;[GetJobError](src/AmazonMediaconvert/Errors/GetJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListJobsResponse&gt; ListJobs(ListJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve a JSON array of up to twenty of your most recently created jobs. This array includes in-process, completed, and errored jobs. This will return the jobs themselves, not just a list of the jobs. To retrieve the twenty next most recent jobs, use the nextToken string returned with the array.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.ListJobs(new ListJobsRequest());
    // TODO: Handle 'response' of type ListJobsResponse
}
catch (ApiException<ListJobsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListJobsRequest](src/AmazonMediaconvert/Requests/Jobs/ListJobsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListJobsResponse](src/AmazonMediaconvert/Models/ListJobsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconvert/Core/Exceptions/ApiException.cs)&lt;[ListJobsError](src/AmazonMediaconvert/Errors/ListJobsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonMediaconvert/Api/Operations.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; CreateResourceShare(CreateResourceShareRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a new resource share request for MediaConvert resources with AWS Support.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CreateResourceShare(new CreateResourceShareRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<CreateResourceShareError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateResourceShareRequest](src/AmazonMediaconvert/Requests/Operations/CreateResourceShareRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonMediaconvert/Core/Exceptions/ApiException.cs)&lt;[CreateResourceShareError](src/AmazonMediaconvert/Errors/CreateResourceShareError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetJobsQueryResultsResponse&gt; GetJobsQueryResults(GetJobsQueryResultsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve a JSON array of up to twenty of your most recent jobs matched by a jobs query.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetJobsQueryResults(new GetJobsQueryResultsRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type GetJobsQueryResultsResponse
}
catch (ApiException<GetJobsQueryResultsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetJobsQueryResultsRequest](src/AmazonMediaconvert/Requests/Operations/GetJobsQueryResultsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetJobsQueryResultsResponse](src/AmazonMediaconvert/Models/GetJobsQueryResultsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconvert/Core/Exceptions/ApiException.cs)&lt;[GetJobsQueryResultsError](src/AmazonMediaconvert/Errors/GetJobsQueryResultsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListVersionsResponse&gt; ListVersions(ListVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve a JSON array of all available Job engine versions and the date they expire.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListVersions(new ListVersionsRequest());
    // TODO: Handle 'response' of type ListVersionsResponse
}
catch (ApiException<ListVersionsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListVersionsRequest](src/AmazonMediaconvert/Requests/Operations/ListVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListVersionsResponse](src/AmazonMediaconvert/Models/ListVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconvert/Core/Exceptions/ApiException.cs)&lt;[ListVersionsError](src/AmazonMediaconvert/Errors/ListVersionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ProbeResponse&gt; Probe(ProbeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Use Probe to obtain detailed information about your input media files. Probe returns a JSON that includes container, codec, frame rate, resolution, track count, audio layout, captions, and more. You can use this information to learn more about your media files, or to help make decisions while automating your transcoding workflow. Probe supports the following input container formats: MP4, QuickTime (MOV), 3GP, 3G2, Matroska (MKV), WebM, MXF, MPEG-TS, MPEG-PS, AVI, WAV, MP3, FLAC, Ogg, and ASF (Windows Media / WMA). The fields that Probe returns vary by container and codec. A field isn't returned when the source doesn't contain it, or when it isn't available for that container and codec.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.Probe(new ProbeRequest());
    // TODO: Handle 'response' of type ProbeResponse
}
catch (ApiException<ProbeError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ProbeRequest](src/AmazonMediaconvert/Requests/Operations/ProbeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ProbeResponse](src/AmazonMediaconvert/Models/ProbeResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconvert/Core/Exceptions/ApiException.cs)&lt;[ProbeError](src/AmazonMediaconvert/Errors/ProbeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SearchJobsResponse&gt; SearchJobs(SearchJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve a JSON array that includes job details for up to twenty of your most recent jobs. Optionally filter results further according to input file, queue, or status. To retrieve the twenty next most recent jobs, use the nextToken string returned with the array.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.SearchJobs(new SearchJobsRequest());
    // TODO: Handle 'response' of type SearchJobsResponse
}
catch (ApiException<SearchJobsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchJobsRequest](src/AmazonMediaconvert/Requests/Operations/SearchJobsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SearchJobsResponse](src/AmazonMediaconvert/Models/SearchJobsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconvert/Core/Exceptions/ApiException.cs)&lt;[SearchJobsError](src/AmazonMediaconvert/Errors/SearchJobsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartJobsQueryResponse&gt; StartJobsQuery(StartJobsQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Start an asynchronous jobs query using the provided filters. To receive the list of jobs that match your query, call the GetJobsQueryResults API using the query ID returned by this API.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.StartJobsQuery(new StartJobsQueryRequest());
    // TODO: Handle 'response' of type StartJobsQueryResponse
}
catch (ApiException<StartJobsQueryError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartJobsQueryRequest](src/AmazonMediaconvert/Requests/Operations/StartJobsQueryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartJobsQueryResponse](src/AmazonMediaconvert/Models/StartJobsQueryResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconvert/Core/Exceptions/ApiException.cs)&lt;[StartJobsQueryError](src/AmazonMediaconvert/Errors/StartJobsQueryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## PolicyApi

> Source: [PolicyApi](src/AmazonMediaconvert/Api/PolicyApi.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeletePolicy(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Permanently delete a policy that you created.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PolicyApi.DeletePolicy();
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeletePolicyError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonMediaconvert/Core/Exceptions/ApiException.cs)&lt;[DeletePolicyError](src/AmazonMediaconvert/Errors/DeletePolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPolicyResponse&gt; GetPolicy(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve the JSON for your policy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PolicyApi.GetPolicy();
    // TODO: Handle 'response' of type GetPolicyResponse
}
catch (ApiException<GetPolicyError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPolicyResponse](src/AmazonMediaconvert/Models/GetPolicyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconvert/Core/Exceptions/ApiException.cs)&lt;[GetPolicyError](src/AmazonMediaconvert/Errors/GetPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PutPolicyResponse&gt; PutPolicy(PutPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create or change your policy. For more information about policies, see the user guide at http://docs.aws.amazon.com/mediaconvert/latest/ug/what-is.html

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PolicyApi.PutPolicy(new PutPolicyRequest());
    // TODO: Handle 'response' of type PutPolicyResponse
}
catch (ApiException<PutPolicyError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutPolicyRequest](src/AmazonMediaconvert/Requests/PolicyApi/PutPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PutPolicyResponse](src/AmazonMediaconvert/Models/PutPolicyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconvert/Core/Exceptions/ApiException.cs)&lt;[PutPolicyError](src/AmazonMediaconvert/Errors/PutPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Presets

> Source: [Presets](src/AmazonMediaconvert/Api/Presets.cs)

<details>
<summary><code>Task&lt;CreatePresetResponse&gt; CreatePreset(CreatePresetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a new preset. For information about job templates see the User Guide at http://docs.aws.amazon.com/mediaconvert/latest/ug/what-is.html

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Presets.CreatePreset(new CreatePresetRequest());
    // TODO: Handle 'response' of type CreatePresetResponse
}
catch (ApiException<CreatePresetError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePresetRequest](src/AmazonMediaconvert/Requests/Presets/CreatePresetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreatePresetResponse](src/AmazonMediaconvert/Models/CreatePresetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconvert/Core/Exceptions/ApiException.cs)&lt;[CreatePresetError](src/AmazonMediaconvert/Errors/CreatePresetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeletePreset(DeletePresetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Permanently delete a preset you have created.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Presets.DeletePreset(new DeletePresetRequest { Name = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeletePresetError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeletePresetRequest](src/AmazonMediaconvert/Requests/Presets/DeletePresetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonMediaconvert/Core/Exceptions/ApiException.cs)&lt;[DeletePresetError](src/AmazonMediaconvert/Errors/DeletePresetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPresetResponse&gt; GetPreset(GetPresetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve the JSON for a specific preset.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Presets.GetPreset(new GetPresetRequest { Name = "some example string" });
    // TODO: Handle 'response' of type GetPresetResponse
}
catch (ApiException<GetPresetError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPresetRequest](src/AmazonMediaconvert/Requests/Presets/GetPresetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPresetResponse](src/AmazonMediaconvert/Models/GetPresetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconvert/Core/Exceptions/ApiException.cs)&lt;[GetPresetError](src/AmazonMediaconvert/Errors/GetPresetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPresetsResponse&gt; ListPresets(ListPresetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve a JSON array of up to twenty of your presets. This will return the presets themselves, not just a list of them. To retrieve the next twenty presets, use the nextToken string returned with the array.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Presets.ListPresets(new ListPresetsRequest());
    // TODO: Handle 'response' of type ListPresetsResponse
}
catch (ApiException<ListPresetsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPresetsRequest](src/AmazonMediaconvert/Requests/Presets/ListPresetsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPresetsResponse](src/AmazonMediaconvert/Models/ListPresetsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconvert/Core/Exceptions/ApiException.cs)&lt;[ListPresetsError](src/AmazonMediaconvert/Errors/ListPresetsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdatePresetResponse&gt; UpdatePreset(UpdatePresetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modify one of your existing presets.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Presets.UpdatePreset(new UpdatePresetRequest { Name = "some example string" });
    // TODO: Handle 'response' of type UpdatePresetResponse
}
catch (ApiException<UpdatePresetError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdatePresetRequest](src/AmazonMediaconvert/Requests/Presets/UpdatePresetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdatePresetResponse](src/AmazonMediaconvert/Models/UpdatePresetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconvert/Core/Exceptions/ApiException.cs)&lt;[UpdatePresetError](src/AmazonMediaconvert/Errors/UpdatePresetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Queues

> Source: [Queues](src/AmazonMediaconvert/Api/Queues.cs)

<details>
<summary><code>Task&lt;CreateQueueResponse&gt; CreateQueue(CreateQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a new transcoding queue. For information about queues, see Working With Queues in the User Guide at https://docs.aws.amazon.com/mediaconvert/latest/ug/working-with-queues.html

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Queues.CreateQueue(new CreateQueueRequest());
    // TODO: Handle 'response' of type CreateQueueResponse
}
catch (ApiException<CreateQueueError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateQueueRequest](src/AmazonMediaconvert/Requests/Queues/CreateQueueRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateQueueResponse](src/AmazonMediaconvert/Models/CreateQueueResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconvert/Core/Exceptions/ApiException.cs)&lt;[CreateQueueError](src/AmazonMediaconvert/Errors/CreateQueueError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteQueue(DeleteQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Permanently delete a queue you have created.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Queues.DeleteQueue(new DeleteQueueRequest { Name = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteQueueError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteQueueRequest](src/AmazonMediaconvert/Requests/Queues/DeleteQueueRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonMediaconvert/Core/Exceptions/ApiException.cs)&lt;[DeleteQueueError](src/AmazonMediaconvert/Errors/DeleteQueueError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetQueueResponse&gt; GetQueue(GetQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve the JSON for a specific queue.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Queues.GetQueue(new GetQueueRequest { Name = "some example string" });
    // TODO: Handle 'response' of type GetQueueResponse
}
catch (ApiException<GetQueueError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetQueueRequest](src/AmazonMediaconvert/Requests/Queues/GetQueueRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetQueueResponse](src/AmazonMediaconvert/Models/GetQueueResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconvert/Core/Exceptions/ApiException.cs)&lt;[GetQueueError](src/AmazonMediaconvert/Errors/GetQueueError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListQueuesResponse&gt; ListQueues(ListQueuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve a JSON array of up to twenty of your queues. This will return the queues themselves, not just a list of them. To retrieve the next twenty queues, use the nextToken string returned with the array.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Queues.ListQueues(new ListQueuesRequest());
    // TODO: Handle 'response' of type ListQueuesResponse
}
catch (ApiException<ListQueuesError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListQueuesRequest](src/AmazonMediaconvert/Requests/Queues/ListQueuesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListQueuesResponse](src/AmazonMediaconvert/Models/ListQueuesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconvert/Core/Exceptions/ApiException.cs)&lt;[ListQueuesError](src/AmazonMediaconvert/Errors/ListQueuesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateQueueResponse&gt; UpdateQueue(UpdateQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modify one of your existing queues.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Queues.UpdateQueue(new UpdateQueueRequest { Name = "some example string" });
    // TODO: Handle 'response' of type UpdateQueueResponse
}
catch (ApiException<UpdateQueueError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateQueueRequest](src/AmazonMediaconvert/Requests/Queues/UpdateQueueRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateQueueResponse](src/AmazonMediaconvert/Models/UpdateQueueResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconvert/Core/Exceptions/ApiException.cs)&lt;[UpdateQueueError](src/AmazonMediaconvert/Errors/UpdateQueueError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tags

> Source: [Tags](src/AmazonMediaconvert/Api/Tags.cs)

<details>
<summary><code>Task&lt;ListTagsForResourceResponse&gt; ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve the tags for a MediaConvert resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.ListTagsForResource(new ListTagsForResourceRequest
    {
        Arn = "some example string",
    });
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceRequest](src/AmazonMediaconvert/Requests/Tags/ListTagsForResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTagsForResourceResponse](src/AmazonMediaconvert/Models/ListTagsForResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconvert/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonMediaconvert/Errors/ListTagsForResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Add tags to a MediaConvert queue, preset, job, or job template. For information about tagging, see the User Guide at https://docs.aws.amazon.com/mediaconvert/latest/ug/tagging-mediaconvert-resources.html.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.TagResource(new TagResourceRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceRequest](src/AmazonMediaconvert/Requests/Tags/TagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonMediaconvert/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonMediaconvert/Errors/TagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Remove tags from a MediaConvert queue, preset, job, or job template. For information about tagging, see the User Guide at https://docs.aws.amazon.com/mediaconvert/latest/ug/tagging-mediaconvert-resources.html.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.UntagResource(new UntagResourceRequest { Arn = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceRequest](src/AmazonMediaconvert/Requests/Tags/UntagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonMediaconvert/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonMediaconvert/Errors/UntagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

