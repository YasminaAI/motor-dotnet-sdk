using NUnit.Framework;
using YasminaaiApi;
using YasminaaiApi.Test.Unit.MockServer;
using YasminaaiApi.Test.Utils;

namespace YasminaaiApi.Test.Unit.MockServer.Quotes;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class RequestQuotesTest : BaseMockServerTest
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
              ]
            }
            """;

        const string mockResponse = """
            {
              "id": 1,
              "quotes": [
                {
                  "quote_reference_id": "6c7c18a7-ee89-49fe-9f7e-dde72ad809ce",
                  "company_name": "Al Rajhi Takaful",
                  "company_name_ar": "تكافل الراجحي",
                  "company_logo_url": "company_logo_url",
                  "square_company_logo_url": "square_company_logo_url",
                  "type": "TPL",
                  "insurance_type_display": "insurance_type_display",
                  "insurance_type_display_ar": "insurance_type_display_ar",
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
              "attachments": {
                "front": "front",
                "back": "back",
                "right": "right",
                "left": "left",
                "chassis": "chassis"
              },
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
                {
                  "owner_id": "owner_id",
                  "birthdate": "2023-01-15",
                  "driving_percentage": 1
                }
              ],
              "email": "email",
              "current_car_owner_id": "current_car_owner_id"
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/quote-requests")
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

        var response = await Client.Quotes.RequestQuotesAsync(
            new PostQuoteRequestsRequest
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
                Drivers = new List<PostQuoteRequestsRequestDriversItem>()
                {
                    new PostQuoteRequestsRequestDriversItem
                    {
                        OwnerId = "2345678901",
                        Birthdate = new DateOnly(1990, 3, 15),
                        DrivingPercentage = 100,
                    },
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
