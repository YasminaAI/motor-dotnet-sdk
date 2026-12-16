namespace YasminaaiApi;

public partial interface IQuotesClient
{
    WithRawResponseTask<QuoteResponse> ShowQuoteAsync(
        GetQuoteRequestsIdRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<DeleteQuoteRequestsIdResponse> DeleteQuoteAsync(
        DeleteQuoteRequestsIdRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<PaginatedQuoteResponse> ListQuotesAsync(
        GetQuoteRequestsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// For getting prices with benefits.
    /// The Quote IDs can be used later to issue a policy
    /// </summary>
    WithRawResponseTask<QuoteResponse> RequestQuotesAsync(
        PostQuoteRequestsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Uploads the five vehicle photos required for comprehensive cover and registers them with the insurance provider against the selected quote. Call it before requesting the payment OTP: the provider downloads and checks every image during this call, so a photo it cannot read is rejected while the customer can still retake it, rather than after they have paid. All five are required together — a partial set is rejected. The provider keeps the first set of photos it accepts for a vehicle, so a later upload for the same vehicle still returns 200 with `already_registered: true` and leaves the registered photos as they are. The quote_price_id must belong to a comprehensive quote. In the embedded flow, photos stored with Store vehicle photos for an embed session are registered by the embed itself; you do not call this endpoint.
    /// </summary>
    WithRawResponseTask<PostQuoteRequestsIdAttachmentsResponse> UploadVehiclePhotosAsync(
        PostQuoteRequestsIdAttachmentsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
