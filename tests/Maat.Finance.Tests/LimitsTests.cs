using MaatLib.Finance.Bacen;
using MaatLib.Finance.Cmn;
using MaatLib.Finance.Pix;
using Xunit;

namespace MaatLib.Finance.Tests
{
    public class LimitsTests
    {
        [Fact]
        public void Limites_Publicados_TemOsValoresDasNormas()
        {
            Assert.Equal(500m, ExchangeLimits.InformalTradeLimitUsd);
            Assert.Equal(10000m, ExchangeLimits.CashDeclarationThresholdUsd);
            Assert.Equal(8m, CreditLimits.OverdraftMonthlyCapPercent);
            Assert.Equal(100m, CreditLimits.RevolvingCapPercent);
            Assert.Equal(0.005m, EffectiveCost.RoundingTolerance);
            Assert.Equal(1000m, PixNightLimit.DefaultLimit);
        }
    }
}
