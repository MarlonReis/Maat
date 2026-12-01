using Xunit;

namespace VeritasLib.Tests
{
    public sealed class UnitTests
    {
        [Fact]
        public void Equals_DuasInstancias_SaoIguais()
        {
            var unit = Unit.Value;
            Assert.True(unit.Equals(default(Unit)));
            Assert.True(unit == default);
            Assert.False(unit != default);
            Assert.True(unit.Equals((object)default(Unit)));
        }

        [Fact]
        public void Equals_OutroTipo_Falso()
        {
            Assert.False(Unit.Value.Equals("()"));
            Assert.False(Unit.Value.Equals(null));
        }

        [Fact]
        public void GetHashCode_Sempre_Zero() => Assert.Equal(0, Unit.Value.GetHashCode());

        [Fact]
        public void ToString_Sempre_Parenteses() => Assert.Equal("()", Unit.Value.ToString());
    }
}
