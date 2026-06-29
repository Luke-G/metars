using Metars.Api.Application.Contracts;
using Metars.Api.Domain.Models;
using Moq;

namespace Metars.Tests.Mocks;

public class MockMetarProvider : Mock<IMetarProvider>, IMetarProvider
{
    public MockMetarProvider()
    {
        Setup(m => m.RetrieveMetars())
            .ReturnsAsync(RetrieveMetars().Result);
    }

    public Task<IList<Metar>> RetrieveMetars()
    {
        IList<Metar> metars = new List<Metar>
        {
            new Metar
            {
                StationIcao = "EGCC",
                Text = "EGCC 291220Z 24020KT TSRA SCT015 BKN025",
                WindGustKnots = 24,
                WindSpeedKnots = 20,
                Visibility = 5.0,
            },
            new Metar
            {
                StationIcao = "EGNT",
                Text = "EGNT 291220Z 10005KT 9999 FEW020",
                WindGustKnots = 9,
                WindSpeedKnots = 5,
                Visibility = 10.0,
            },
            new Metar
            {
                StationIcao = "YMEN",
                Text = "YMEN 291220Z 24015G32KT 1000 FG",
                WindGustKnots = 32,
                WindSpeedKnots = 15,
                Visibility = 1.0,
            },
            new Metar
            {
                StationIcao = "YMML",
                Text = "YMML 291220Z 18003KT 8000 FEW030",
                WindGustKnots = 2,
                WindSpeedKnots = 3,
                Visibility = 8.0,
            }
        };

        return Task.FromResult(metars);
    }
}
