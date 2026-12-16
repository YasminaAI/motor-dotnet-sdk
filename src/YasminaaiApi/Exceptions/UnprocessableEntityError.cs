namespace YasminaaiApi;

/// <summary>
/// This exception type will be thrown for any non-2XX API responses.
/// </summary>
[Serializable]
public class UnprocessableEntityError(object body, YasminaaiApi.RawResponse? rawResponse = null)
    : YasminaaiApiApiException("UnprocessableEntityError", 422, body, rawResponse: rawResponse);
