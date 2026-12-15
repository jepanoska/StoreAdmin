using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using StoreAdmin.WebApi.Mapping;

namespace StoreAdmin.Tests;

/// <summary>Общий маппер для тестов (AutoMapper 15 API).</summary>
public static class TestMapper
{
    public static readonly IMapper Instance = Create();

    private static IMapper Create()
    {
        var config = new MapperConfigurationExpression();
        config.AddProfile<MappingProfile>();
        return new MapperConfiguration(config, NullLoggerFactory.Instance).CreateMapper();
    }
}
