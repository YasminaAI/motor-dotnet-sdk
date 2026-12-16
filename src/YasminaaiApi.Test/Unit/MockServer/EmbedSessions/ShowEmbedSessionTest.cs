using NUnit.Framework;
using YasminaaiApi;
using YasminaaiApi.Test.Unit.MockServer;
using YasminaaiApi.Test.Utils;

namespace YasminaaiApi.Test.Unit.MockServer.EmbedSessions;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class ShowEmbedSessionTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string mockResponse = """
            {
              "id": 1,
              "quote_request_id": 42,
              "platform": "web",
              "embed_url": "https://.../embed?session=8TJLiR0YhE8ikWSH3N16br2Q4qDg0ozGu18c5c3E",
              "expires_at": "2024-01-15T09:30:00.000Z",
              "parent_origin": "parent_origin",
              "deep_link": "deep_link",
              "locale": "locale",
              "expired": true,
              "first_opened_at": "2024-01-15T09:30:00.000Z",
              "redirect_url": "redirect_url"
            }
            """;

        Server
            .Given(
                WireMock.RequestBuilders.Request.Create().WithPath("/embed-sessions/1").UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.EmbedSessions.ShowEmbedSessionAsync(
            new GetEmbedSessionsIdRequest { Id = 1 }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
