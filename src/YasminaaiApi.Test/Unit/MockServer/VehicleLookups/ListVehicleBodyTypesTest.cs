using NUnit.Framework;
using YasminaaiApi;
using YasminaaiApi.Test.Unit.MockServer;
using YasminaaiApi.Test.Utils;

namespace YasminaaiApi.Test.Unit.MockServer.VehicleLookups;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class ListVehicleBodyTypesTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string mockResponse = """
            [
              {
                "code": 101,
                "name_en": "Toyota",
                "name_ar": "تويوتا"
              }
            ]
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/vehicle-body-types")
                    .WithParam("q", "Toyota")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.VehicleLookups.ListVehicleBodyTypesAsync(
            new GetVehicleBodyTypesRequest { Q = "Toyota" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
