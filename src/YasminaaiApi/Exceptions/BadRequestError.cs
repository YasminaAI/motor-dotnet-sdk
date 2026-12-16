namespace YasminaaiApi;

/// <summary>
/// This exception type will be thrown for any non-2XX API responses.
/// </summary>
[Serializable]
public class BadRequestError(BadRequestErrorBody body, YasminaaiApi.RawResponse? rawResponse = null)
    : YasminaaiApiApiException("BadRequestError", 400, body, rawResponse: rawResponse)
{
    /// <summary>
    /// The body of the response that triggered the exception.
    /// </summary>
    public new BadRequestErrorBody Body => body;
}
