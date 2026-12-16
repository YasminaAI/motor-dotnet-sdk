using NUnit.Framework;
using YasminaaiApi;
using YasminaaiApi.Test.Unit.MockServer;
using YasminaaiApi.Test.Utils;

namespace YasminaaiApi.Test.Unit.MockServer.EmbedSessions;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class CreateEmbedSessionTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string requestJson = """
            {
              "otp": "1234",
              "owner_id": "7001234567",
              "authorized_person_id": "1012345678",
              "email": "fleet@example.com",
              "phone": "0500000000",
              "car_sequence_number": "123456789",
              "is_ownership_transfer": false,
              "car_estimated_cost": 45000,
              "car_model_year": 2024,
              "drivers": [
                {
                  "owner_id": "2345678901",
                  "birthdate": "1990-03-15",
                  "driving_percentage": 100
                }
              ],
              "platform": "web",
              "parent_origin": "https://www.example.com"
            }
            """;

        const string mockResponse = """
            {
              "id": 1,
              "quote_request_id": 42,
              "platform": "web",
              "embed_url": "https://.../embed?session=8TJLiR0YhE8ikWSH3N16br2Q4qDg0ozGu18c5c3E",
              "expires_at": "2024-01-15T09:30:00.000Z"
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/embed-sessions")
                    .WithHeader("Content-Type", "application/json")
                    .UsingPost()
                    .WithBodyAsJson(requestJson)
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.EmbedSessions.CreateEmbedSessionAsync(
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
        JsonAssert.AreEqual(response, mockResponse);
    }
}
