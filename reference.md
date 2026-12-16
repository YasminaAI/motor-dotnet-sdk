# Reference
## VehicleLookups
<details><summary><code>client.VehicleLookups.<a href="/src/YasminaaiApi/VehicleLookups/VehicleLookupsClient.cs">ListVehicleMakersAsync</a>(GetVehicleMakersRequest { ... }) -> WithRawResponseTask&lt;IEnumerable&lt;VehicleLookupItem&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns vehicle makers that have at least one model. Use the returned code when requesting a quote with a customs number.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.VehicleLookups.ListVehicleMakersAsync(new GetVehicleMakersRequest { Q = "Toyota" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetVehicleMakersRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.VehicleLookups.<a href="/src/YasminaaiApi/VehicleLookups/VehicleLookupsClient.cs">ListVehicleModelsAsync</a>(GetVehicleModelsRequest { ... }) -> WithRawResponseTask&lt;IEnumerable&lt;VehicleLookupItem&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns models belonging to the selected maker. The model code submitted in a customs-number quote must belong to its maker code.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.VehicleLookups.ListVehicleModelsAsync(
    new GetVehicleModelsRequest { MakerCode = 101, Q = "Toyota" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetVehicleModelsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.VehicleLookups.<a href="/src/YasminaaiApi/VehicleLookups/VehicleLookupsClient.cs">ListVehicleBodyTypesAsync</a>(GetVehicleBodyTypesRequest { ... }) -> WithRawResponseTask&lt;IEnumerable&lt;VehicleLookupItem&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns body types accepted when requesting a quote with a customs number.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.VehicleLookups.ListVehicleBodyTypesAsync(
    new GetVehicleBodyTypesRequest { Q = "Toyota" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetVehicleBodyTypesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Quotes
<details><summary><code>client.Quotes.<a href="/src/YasminaaiApi/Quotes/QuotesClient.cs">ShowQuoteAsync</a>(GetQuoteRequestsIdRequest { ... }) -> WithRawResponseTask&lt;QuoteResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Quotes.ShowQuoteAsync(new GetQuoteRequestsIdRequest { Id = 1 });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetQuoteRequestsIdRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Quotes.<a href="/src/YasminaaiApi/Quotes/QuotesClient.cs">DeleteQuoteAsync</a>(DeleteQuoteRequestsIdRequest { ... }) -> WithRawResponseTask&lt;DeleteQuoteRequestsIdResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Quotes.DeleteQuoteAsync(new DeleteQuoteRequestsIdRequest { Id = 1 });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `DeleteQuoteRequestsIdRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Quotes.<a href="/src/YasminaaiApi/Quotes/QuotesClient.cs">ListQuotesAsync</a>(GetQuoteRequestsRequest { ... }) -> WithRawResponseTask&lt;PaginatedQuoteResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Quotes.ListQuotesAsync(
    new GetQuoteRequestsRequest
    {
        OwnerId = "1234567890",
        DateFrom = new DateOnly(2026, 6, 1),
        DateTo = new DateOnly(2026, 6, 30),
        PerPage = 10,
        IncludeAggregates = true,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetQuoteRequestsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Quotes.<a href="/src/YasminaaiApi/Quotes/QuotesClient.cs">RequestQuotesAsync</a>(PostQuoteRequestsRequest { ... }) -> WithRawResponseTask&lt;QuoteResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

For getting prices with benefits. 
The Quote IDs can be used later to issue a policy
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Quotes.RequestQuotesAsync(
    new PostQuoteRequestsRequest
    {
        Otp = "1234",
        OwnerId = "7001234567",
        AuthorizedPersonId = "1012345678",
        Email = "fleet@example.com",
        Phone = "0500000000",
        CarSequenceNumber = "123456789",
        IsOwnershipTransfer = false,
        CarEstimatedCost = 45000,
        CarModelYear = 2024,
        Drivers = new List<PostQuoteRequestsRequestDriversItem>()
        {
            new PostQuoteRequestsRequestDriversItem
            {
                OwnerId = "2345678901",
                Birthdate = new DateOnly(1990, 3, 15),
                DrivingPercentage = 100,
            },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `PostQuoteRequestsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Quotes.<a href="/src/YasminaaiApi/Quotes/QuotesClient.cs">UploadVehiclePhotosAsync</a>(PostQuoteRequestsIdAttachmentsRequest { ... }) -> WithRawResponseTask&lt;PostQuoteRequestsIdAttachmentsResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Uploads the five vehicle photos required for comprehensive cover and registers them with the insurance provider against the selected quote. Call it before requesting the payment OTP: the provider downloads and checks every image during this call, so a photo it cannot read is rejected while the customer can still retake it, rather than after they have paid. All five are required together — a partial set is rejected. The provider keeps the first set of photos it accepts for a vehicle, so a later upload for the same vehicle still returns 200 with `already_registered: true` and leaves the registered photos as they are. The quote_price_id must belong to a comprehensive quote. In the embedded flow, photos stored with Store vehicle photos for an embed session are registered by the embed itself; you do not call this endpoint.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Quotes.UploadVehiclePhotosAsync(
    new PostQuoteRequestsIdAttachmentsRequest { Id = 11, QuotePriceId = "quote_price_id" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `PostQuoteRequestsIdAttachmentsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## EmbedSessions
<details><summary><code>client.EmbedSessions.<a href="/src/YasminaaiApi/EmbedSessions/EmbedSessionsClient.cs">CreateEmbedSessionAsync</a>(PostEmbedSessionsRequest { ... }) -> WithRawResponseTask&lt;EmbedSession&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Requests quotes and opens an embeddable session on them in one call, and returns a URL to put in an iframe or a WebView. Takes everything Request Quotes takes, plus where the session will run.

The customer compares quotes, chooses add-ons, gives a payout account, uploads vehicle photos and verifies by OTP inside the embed. The issued policy and its payment link are handed back to your page or your app.

To show the quotes again after the hour is up, call this again with the same payload. The quote OTP stays valid for hours, so the customer is not asked to verify twice.

Register the sites and app links a session may be opened for in API Management first.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.EmbedSessions.CreateEmbedSessionAsync(
    new PostEmbedSessionsRequest
    {
        Otp = "1234",
        OwnerId = "7001234567",
        AuthorizedPersonId = "1012345678",
        Email = "fleet@example.com",
        Phone = "0500000000",
        CarSequenceNumber = "123456789",
        IsOwnershipTransfer = false,
        CarEstimatedCost = 45000,
        CarModelYear = 2024,
        Drivers = new List<PostEmbedSessionsRequestDriversItem>()
        {
            new PostEmbedSessionsRequestDriversItem
            {
                OwnerId = "2345678901",
                Birthdate = new DateOnly(1990, 3, 15),
                DrivingPercentage = 100,
            },
        },
        Platform = PostEmbedSessionsRequestPlatform.Web,
        ParentOrigin = "https://www.example.com",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `PostEmbedSessionsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.EmbedSessions.<a href="/src/YasminaaiApi/EmbedSessions/EmbedSessionsClient.cs">ShowEmbedSessionAsync</a>(GetEmbedSessionsIdRequest { ... }) -> WithRawResponseTask&lt;GetEmbedSessionsIdResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns a session you created earlier, including its URL and whether it has expired.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.EmbedSessions.ShowEmbedSessionAsync(new GetEmbedSessionsIdRequest { Id = 1 });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetEmbedSessionsIdRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.EmbedSessions.<a href="/src/YasminaaiApi/EmbedSessions/EmbedSessionsClient.cs">StoreVehiclePhotosForAnEmbedSessionAsync</a>(PostEmbedSessionsIdPhotosRequest { ... }) -> WithRawResponseTask&lt;PostEmbedSessionsIdPhotosResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

**Embedded flow only.** If your site or app already holds the five vehicle photos comprehensive cover needs, hand them over here after opening the session and before the customer opens the embed. The customer is then not asked to upload photos inside the frame: Yasmina registers this set with the insurance provider itself, against whichever quotation the customer picks.

Same files and limits as Upload vehicle photos, without a `quote_price_id`. The photos are checked and stored only; nothing is sent to the provider by this call. All five are required together, and calling it again replaces the stored set.

Do not use this from a server-to-server integration: there, upload the photos against the selected quote with Upload vehicle photos.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.EmbedSessions.StoreVehiclePhotosForAnEmbedSessionAsync(
    new PostEmbedSessionsIdPhotosRequest { Id = 1 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `PostEmbedSessionsIdPhotosRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Policies
<details><summary><code>client.Policies.<a href="/src/YasminaaiApi/Policies/PoliciesClient.cs">ShowPolicyAsync</a>(GetPoliciesCarPolicyRequest { ... }) -> WithRawResponseTask&lt;Policy&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Show a specific policy
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Policies.ShowPolicyAsync(new GetPoliciesCarPolicyRequest { CarPolicy = 1 });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetPoliciesCarPolicyRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Policies.<a href="/src/YasminaaiApi/Policies/PoliciesClient.cs">ListPoliciesAsync</a>(GetPoliciesRequest { ... }) -> WithRawResponseTask&lt;PaginatedPolicyResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Listing requested policies
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Policies.ListPoliciesAsync(
    new GetPoliciesRequest
    {
        DateFrom = new DateOnly(2026, 6, 1),
        DateTo = new DateOnly(2026, 6, 30),
        IncludeAggregates = true,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetPoliciesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Policies.<a href="/src/YasminaaiApi/Policies/PoliciesClient.cs">IssuePolicyAsync</a>(PostPoliciesRequest { ... }) -> WithRawResponseTask&lt;Policy&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

For issuing a new policy
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Policies.IssuePolicyAsync(
    new PostPoliciesRequest
    {
        Otp = "1234",
        QuoteRequestId = 123,
        QuoteReferenceId = "550e8400-e29b-41d4-a716-446655440000",
        QuotePriceId = "550e8400-e29b-41d4-a716-446655440001",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `PostPoliciesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## OtPs
<details><summary><code>client.OtPs.<a href="/src/YasminaaiApi/OtPs/OtPsClient.cs">RequestOtpForQuoteVerificationAsync</a>(PostQuoteOtpRequest { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Sends a quote verification OTP to the provided email and phone number. The OTP remains valid for 8 hours and can be reused for multiple quote requests during that period. Requesting a new quote OTP invalidates the previous one.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.OtPs.RequestOtpForQuoteVerificationAsync(
    new PostQuoteOtpRequest
    {
        Email = "someone@example.com",
        Phone = "0501234567",
        OwnerId = "1012345678",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `PostQuoteOtpRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.OtPs.<a href="/src/YasminaaiApi/OtPs/OtPsClient.cs">RequestOtpForIssuingPolicyAsync</a>(PostIssueOtpRequest { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Sends a separate policy issuance OTP. This OTP is valid for 15 minutes and must be submitted to POST /policies before it expires. The 8-hour quote OTP validity does not apply to policy issuance.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.OtPs.RequestOtpForIssuingPolicyAsync(
    new PostIssueOtpRequest
    {
        Email = "someone@example.com",
        Phone = "0501234567",
        OwnerId = "1012345678",
        QuoteRequestId = 123,
        QuoteReferenceId = "550e8400-e29b-41d4-a716-446655440000",
        QuotePriceId = "550e8400-e29b-41d4-a716-446655440001",
        Iban = "SA0380000000608010167519",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `PostIssueOtpRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

