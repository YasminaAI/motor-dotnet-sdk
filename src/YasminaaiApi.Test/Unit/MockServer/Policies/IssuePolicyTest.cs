using NUnit.Framework;
using YasminaaiApi;
using YasminaaiApi.Test.Unit.MockServer;
using YasminaaiApi.Test.Utils;

namespace YasminaaiApi.Test.Unit.MockServer.Policies;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class IssuePolicyTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string requestJson = """
            {
              "otp": "1234",
              "quote_request_id": 123,
              "quote_reference_id": "550e8400-e29b-41d4-a716-446655440000",
              "quote_price_id": "550e8400-e29b-41d4-a716-446655440001"
            }
            """;

        const string mockResponse = """
            {
              "id": 1234,
              "status": 1,
              "price": 6770.51,
              "product_id": 6,
              "provider_policy_id": "P/219/5515/26/3854847/00",
              "provider_policy": "policies/00000000-0000-0000-0000-000000000000.pdf",
              "policy_url": "https://<object-storage-host>/<bucket>/policies/00000000-0000-0000-0000-000000000000.pdf",
              "invoice_url": "https://<object-storage-host>/<bucket>/policies/00000000-0000-0000-0000-000000000000_invoice.pdf",
              "payment_link": "https://portal.yasmina.ai/short/XXXXX",
              "redirect_url": "https://your-site.example/insurance-complete?order_id=12345",
              "start_date": "2026-10-02",
              "expiration_date": "2027-10-01",
              "created_at": "2026-10-01T08:24:11.000Z",
              "purchased_at": "2026-10-01T08:26:58.000Z",
              "uploaded_at": "2026-10-01T08:27:12.000Z",
              "meta_data": {
                "insurance_type": "Comprehensive",
                "insurance_company": "Malath",
                "quote_request_id": 999,
                "quote_reference_id": "00000000-0000-0000-0000-000000000000",
                "quote_price_id": "00000000-0000-0000-0000-000000000000",
                "quote_expiry_date": "2026-10-02T00:14:23.000Z",
                "policy_start_date": "2026-10-02",
                "new_owner_id": "1xxxxxxxxx",
                "previous_owner_id": "7xxxxxxxxx",
                "car_sequence_number": 123456789,
                "custom_number": "custom_number",
                "iban": "SAxxxxxxxxxxxxxxxxxxxxxx",
                "benefits": [
                  "benefits"
                ]
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/policies")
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

        var response = await Client.Policies.IssuePolicyAsync(
            new PostPoliciesRequest
            {
                Otp = "1234",
                QuoteRequestId = 123,
                QuoteReferenceId = "550e8400-e29b-41d4-a716-446655440000",
                QuotePriceId = "550e8400-e29b-41d4-a716-446655440001",
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
