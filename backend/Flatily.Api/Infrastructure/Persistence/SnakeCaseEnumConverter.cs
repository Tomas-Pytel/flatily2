using System.Text.Json;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Flatily.Api.Infrastructure.Persistence
{
    // Stores an enum as snake_case text: OutOfService <-> out_of_service.
    public class SnakeCaseEnumConverter<TEnum> : ValueConverter<TEnum, string>
        where TEnum : struct, Enum
    {
        public SnakeCaseEnumConverter() : base(
            value => JsonNamingPolicy.SnakeCaseLower.ConvertName(value.ToString()),
            text => Enum.Parse<TEnum>(text.Replace("_", ""), true))
        {
        }
    }
}
