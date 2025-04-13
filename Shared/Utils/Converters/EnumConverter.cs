using AutoMapper;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using wirachain_backend.Shared.Extensions.Enumerations;

namespace wirachain_backend.Shared.Utils.Converters;

public class EnumConverter<TEnum> : ValueConverter<TEnum, string>
    where TEnum : struct, Enum
{
    public EnumConverter() : base(
        enumT => enumT.ToDbUpperCaseString(), // For DB.
        str => (TEnum)str.ToEnum<TEnum>()! // For Application.
    ) {}
}