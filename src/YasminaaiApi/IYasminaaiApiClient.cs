namespace YasminaaiApi;

public partial interface IYasminaaiApiClient
{
    public IVehicleLookupsClient VehicleLookups { get; }
    public IQuotesClient Quotes { get; }
    public IEmbedSessionsClient EmbedSessions { get; }
    public IPoliciesClient Policies { get; }
    public IOtPsClient OtPs { get; }
}
