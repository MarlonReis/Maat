using System.Collections.Generic;

namespace MaatLib.Identity.Internal
{
    /// <summary>Numerais cardinais por extenso em português (masculino), usados no valor em reais.</summary>
    internal static class NumberWords
    {
        /// <summary>Limite exclusivo: um quatrilhão.</summary>
        internal const decimal Limit = 1_000_000_000_000_000m;

        private const long Million = 1_000_000;

        private static readonly string[] Units =
        {
            "um", "dois", "três", "quatro", "cinco", "seis", "sete", "oito", "nove", "dez", "onze", "doze", "treze", "quatorze",
            "quinze", "dezesseis", "dezessete", "dezoito", "dezenove",
        };

        private static readonly string[] Tens = { "vinte", "trinta", "quarenta", "cinquenta", "sessenta", "setenta", "oitenta", "noventa" };

        private static readonly string[] Hundreds =
        {
            "cento", "duzentos", "trezentos", "quatrocentos", "quinhentos", "seiscentos", "setecentos", "oitocentos", "novecentos",
        };

        private static readonly string[] Singular = { "milhão", "bilhão", "trilhão" };

        private static readonly string[] Plural = { "mil", "milhões", "bilhões", "trilhões" };

        /// <summary>Valor monetário não negativo, com até duas casas e menor que <see cref="Limit"/>.</summary>
        internal static string Currency(decimal value)
        {
            var integer = (long)decimal.Truncate(value);
            var cents = (int)((value - integer) * 100);
            if (integer == 0 && cents == 0)
            {
                return "zero real";
            }

            var parts = new List<string>();
            if (integer > 0)
            {
                var unit = integer == 1 ? "real" : "reais";
                parts.Add(Cardinal(integer) + (integer % Million == 0 ? " de " : " ") + unit);
            }

            if (cents > 0)
            {
                parts.Add(Cardinal(cents) + (cents == 1 ? " centavo" : " centavos"));
            }

            return string.Join(" e ", parts);
        }

        /// <summary>Número inteiro positivo menor que um quatrilhão.</summary>
        internal static string Cardinal(long value)
        {
            var groups = new List<int>();
            for (var rest = value; rest > 0; rest /= 1000)
            {
                groups.Add((int)(rest % 1000));
            }

            var text = string.Empty;
            var last = groups.FindIndex(group => group > 0);
            for (var scale = groups.Count - 1; scale >= 0; scale--)
            {
                var group = groups[scale];
                if (group == 0)
                {
                    continue;
                }

                var words = Group(group, scale);
                if (text.Length == 0)
                {
                    text = words;
                }
                else
                {
                    text += scale == last && (group <= 99 || group % 100 == 0) ? " e " + words : " " + words;
                }
            }

            return text;
        }

        private static string Group(int group, int scale)
        {
            if (scale == 0)
            {
                return Below1000(group);
            }

            if (group == 1)
            {
                return scale == 1 ? "mil" : "um " + Singular[scale - 2];
            }

            return Below1000(group) + " " + Plural[scale - 1];
        }

        private static string Below1000(int value)
        {
            if (value == 100)
            {
                return "cem";
            }

            var hundred = value / 100;
            var rest = value % 100;
            if (hundred == 0)
            {
                return Below100(rest);
            }

            return rest == 0 ? Hundreds[hundred - 1] : Hundreds[hundred - 1] + " e " + Below100(rest);
        }

        private static string Below100(int value)
        {
            if (value < 20)
            {
                return Units[value - 1];
            }

            var unit = value % 10;
            return unit == 0 ? Tens[(value / 10) - 2] : Tens[(value / 10) - 2] + " e " + Units[unit - 1];
        }
    }
}
