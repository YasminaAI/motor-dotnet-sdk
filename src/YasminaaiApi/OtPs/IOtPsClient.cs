namespace YasminaaiApi;

public partial interface IOtPsClient
{
    /// <summary>
    /// Sends a quote verification OTP to the provided email and phone number. The OTP remains valid for 8 hours and can be reused for multiple quote requests during that period. Requesting a new quote OTP invalidates the previous one.
    /// </summary>
    WithRawResponseTask RequestOtpForQuoteVerificationAsync(
        PostQuoteOtpRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Sends a separate policy issuance OTP. This OTP is valid for 15 minutes and must be submitted to POST /policies before it expires. The 8-hour quote OTP validity does not apply to policy issuance.
    /// </summary>
    WithRawResponseTask RequestOtpForIssuingPolicyAsync(
        PostIssueOtpRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
