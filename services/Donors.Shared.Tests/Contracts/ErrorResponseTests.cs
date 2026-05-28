using System.Text.Json;
using Donors.Shared.Contracts;
using FluentAssertions;
using Xunit;

namespace Donors.Shared.Tests.Contracts;

public class ErrorResponseTests
{
    [Fact]
    public void Serializes_to_camel_case_with_code_and_message()
    {
        var err = new ErrorResponse("invalid_credentials", "Login or password is wrong");
        var json = JsonSerializer.Serialize(err,
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

        json.Should().Be("{\"code\":\"invalid_credentials\",\"message\":\"Login or password is wrong\"}");
    }
}
