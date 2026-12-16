namespace YasminaaiApi;

/// <summary>
/// This exception type will be thrown for any non-2XX API responses.
/// </summary>
[Serializable]
public class UnauthorizedError(
    UnauthorizedErrorBody body,
    YasminaaiApi.RawResponse? rawResponse = null
) : YasminaaiApiApiException("UnauthorizedError", 401, body, rawResponse: rawResponse)
{
    /// <summary>
    /// The body of the response that triggered the exception.
    /// </summary>
    public new UnauthorizedErrorBody Body => body;
}
