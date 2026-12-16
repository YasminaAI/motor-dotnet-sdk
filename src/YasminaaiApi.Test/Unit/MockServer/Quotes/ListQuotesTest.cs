using NUnit.Framework;
using YasminaaiApi;
using YasminaaiApi.Test.Unit.MockServer;
using YasminaaiApi.Test.Utils;

namespace YasminaaiApi.Test.Unit.MockServer.Quotes;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class ListQuotesTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string mockResponse = """
            {
              "current_page": 1,
              "data": [
                {
                  "id": 1,
                  "quotes": [
                    {
                      "quote_reference_id": "6c7c18a7-ee89-49fe-9f7e-dde72ad809ce",
                      "company_name": "Al Rajhi Takaful",
                      "company_name_ar": "تكافل الراجحي",
                      "fix_type": "workshop",
                      "vehicle_estimated_value": 45000,
                      "quote_expiry_date": "2026-10-09T22:03:56.000Z",
                      "prices": [
                        {
                          "quote_price_id": "f5d52340-3661-48af-b81a-028f251ef6a9",
                          "deductible": 500,
                          "subtotal": 5232.12,
                          "vat_percentage": 15,
                          "vat": 784.82,
                          "total": 6016.94
                        }
                      ],
                      "benefits": [
                        {
                          "quote_benefit_id": "67fe40ec-e7d0-f011-972d-005056a9891a",
                          "id": "600100",
                          "name": "Roadside assistance service",
                          "name_ar": "خدمة المساعدة على الطريق",
                          "amount": 10,
                          "vat": 1.5
                        }
                      ]
                    }
                  ],
                  "client_id": "client_id",
                  "created_at": "2024-01-15T09:30:00.000Z",
                  "updated_at": "2024-01-15T09:30:00.000Z",
                  "owner_id": "2234567890",
                  "phone": "phone",
                  "birthdate": "2023-01-15",
                  "car_sequence_number": 1,
                  "custom_number": "custom_number",
                  "maker_code": 1,
                  "model_code": 1,
                  "body_type_code": 1,
                  "is_ownership_transfer": true,
                  "car_estimated_cost": 1.1,
                  "car_model_year": 1,
                  "start_date": "2023-01-15",
                  "drivers": [
                    {}
                  ],
                  "email": "email",
                  "current_car_owner_id": "current_car_owner_id"
                }
              ],
              "first_page_url": "first_page_url",
              "from": 1,
              "last_page": 1,
              "last_page_url": "last_page_url",
              "links": [
                {
                  "url": "url",
                  "label": "label",
                  "active": true
                }
              ],
              "next_page_url": "next_page_url",
              "path": "path",
              "per_page": 1,
              "prev_page_url": "prev_page_url",
              "to": 1,
              "total": 1,
              "aggregates": {
                "total_count": 24,
                "by_month": {
                  "2026-06": 24
                }
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/quote-requests")
                    .WithParam("owner_id", "1234567890")
                    .WithParam("date_from", "2026-06-01")
                    .WithParam("date_to", "2026-06-30")
                    .WithParam("per_page", "10")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Quotes.ListQuotesAsync(
            new GetQuoteRequestsRequest
            {
                OwnerId = "1234567890",
                DateFrom = new DateOnly(2026, 6, 1),
                DateTo = new DateOnly(2026, 6, 30),
                PerPage = 10,
                IncludeAggregates = true,
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
