namespace YasminaaiApi;

public partial interface IVehicleLookupsClient
{
    /// <summary>
    /// Returns vehicle makers that have at least one model. Use the returned code when requesting a quote with a customs number.
    /// </summary>
    WithRawResponseTask<IEnumerable<VehicleLookupItem>> ListVehicleMakersAsync(
        GetVehicleMakersRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns models belonging to the selected maker. The model code submitted in a customs-number quote must belong to its maker code.
    /// </summary>
    WithRawResponseTask<IEnumerable<VehicleLookupItem>> ListVehicleModelsAsync(
        GetVehicleModelsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns body types accepted when requesting a quote with a customs number.
    /// </summary>
    WithRawResponseTask<IEnumerable<VehicleLookupItem>> ListVehicleBodyTypesAsync(
        GetVehicleBodyTypesRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
