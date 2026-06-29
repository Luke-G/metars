using AutoMapper;
using Metars.Api.Presentation.Controllers;
using Metars.Api.Application.Mappings;
using Metars.Api.Application.Responses;
using Metars.Api.Application.Services;
using FluentAssertions;
using Metars.Tests.Mocks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Moq;
using Xunit;

namespace Metars.Tests.Unit;

public class BadWeatherControllerUnitTests
{
    private readonly BadWeatherController _sut;

    public BadWeatherControllerUnitTests()
    {
        var mockMetarProvider = new MockMetarProvider();
        var metarService = new MetarService(mockMetarProvider.Object, new Mock<IMemoryCache>().Object);

        var autoMapperConfig = new MapperConfiguration(config =>
        {
            config.AddProfile<MetarProfile>();
        });

        var automapper = new Mapper(autoMapperConfig);

        _sut = new BadWeatherController(metarService, automapper);
    }

    [Fact]
    public async Task CanGetTopGustsInOrder()
    {
        ActionResult<List<MetarResponse>> contentResult = await _sut.GetTop20Gusts("Y");

        var metars = (IEnumerable<MetarResponse>)((OkObjectResult)contentResult.Result!).Value!;
        metars = metars.ToList();

        metars.First().StationIcao.Should().Be("YMEN");
        metars.First().WindGustKnots.Should().Be(32);
        metars.Last().StationIcao.Should().Be("YMML");
        metars.Last().WindGustKnots.Should().Be(2);
    }

    [Fact]
    public async Task CanGetTopWindsInOrder()
    {
        ActionResult<List<MetarResponse>> contentResult = await _sut.GetTop20Wind("E");

        var metars = (IEnumerable<MetarResponse>)((OkObjectResult)contentResult.Result!).Value!;
        metars = metars.ToList();

        metars.First().StationIcao.Should().Be("EGCC");
        metars.First().WindSpeedKnots.Should().Be(20);
        metars.Last().StationIcao.Should().Be("EGNT");
        metars.Last().WindSpeedKnots.Should().Be(5);
    }

    [Fact]
    public async Task CanGetLowestVisibilityInOrder()
    {
        ActionResult<List<MetarResponse>> contentResult = await _sut.GetTop20LowVisibility("Y");

        var metars = (IEnumerable<MetarResponse>)((OkObjectResult)contentResult.Result!).Value!;
        metars = metars.ToList();

        metars.First().StationIcao.Should().Be("YMEN");
        metars.First().Visibility.Should().Be(1.0);
        metars.Last().StationIcao.Should().Be("YMML");
        metars.Last().Visibility.Should().Be(8.0);
    }

    [Fact]
    public async Task CanGetStormsFiltersToStormyMetarsOnly()
    {
        ActionResult<List<MetarResponse>> contentResult = await _sut.GetTop20Storms(null);

        var metars = (IEnumerable<MetarResponse>)((OkObjectResult)contentResult.Result!).Value!;
        metars = metars.ToList();

        metars.Should().ContainSingle();
        metars.First().StationIcao.Should().Be("EGCC");
    }
}
