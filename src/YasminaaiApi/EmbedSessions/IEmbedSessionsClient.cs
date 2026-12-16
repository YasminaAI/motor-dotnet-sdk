namespace YasminaaiApi;

public partial interface IEmbedSessionsClient
{
    /// <summary>
    /// Requests quotes and opens an embeddable session on them in one call, and returns a URL to put in an iframe or a WebView. Takes everything Request Quotes takes, plus where the session will run.
    ///
    /// The customer compares quotes, chooses add-ons, gives a payout account, uploads vehicle photos and verifies by OTP inside the embed. The issued policy and its payment link are handed back to your page or your app.
    ///
    /// To show the quotes again after the hour is up, call this again with the same payload. The quote OTP stays valid for hours, so the customer is not asked to verify twice.
    ///
    /// Register the sites and app links a session may be opened for in API Management first.
    /// </summary>
    WithRawResponseTask<EmbedSession> CreateEmbedSessionAsync(
        PostEmbedSessionsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a session you created earlier, including its URL and whether it has expired.
    /// </summary>
    WithRawResponseTask<GetEmbedSessionsIdResponse> ShowEmbedSessionAsync(
        GetEmbedSessionsIdRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// **Embedded flow only.** If your site or app already holds the five vehicle photos comprehensive cover needs, hand them over here after opening the session and before the customer opens the embed. The customer is then not asked to upload photos inside the frame: Yasmina registers this set with the insurance provider itself, against whichever quotation the customer picks.
    ///
    /// Same files and limits as Upload vehicle photos, without a `quote_price_id`. The photos are checked and stored only; nothing is sent to the provider by this call. All five are required together, and calling it again replaces the stored set.
    ///
    /// Do not use this from a server-to-server integration: there, upload the photos against the selected quote with Upload vehicle photos.
    /// </summary>
    WithRawResponseTask<PostEmbedSessionsIdPhotosResponse> StoreVehiclePhotosForAnEmbedSessionAsync(
        PostEmbedSessionsIdPhotosRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
