using System;
using System.Globalization;
using System.Text;

namespace VeritasLib.Algorithms
{
    /// <summary>CRC-16/CCITT-FALSE: polinômio 0x1021, valor inicial 0xFFFF, sem reflexão e sem XOR final.</summary>
    /// <remarks>É o CRC do BR Code do Pix (Manual de Padrões para Iniciação do Pix, BACEN, e EMV QRCPS). O CRC de "123456789" é 0x29B1.</remarks>
    /// <example>
    /// <code>
    /// string crc = Crc16Ccitt.ComputeHex("123456789"); // "29B1"
    /// </code>
    /// </example>
    public static class Crc16Ccitt
    {
        private const int Polynomial = 0x1021;
        private const int InitialValue = 0xFFFF;

        /// <summary>Calcula o CRC dos bytes.</summary>
        /// <param name="data">Bytes de entrada.</param>
        /// <returns>O CRC, de 0 a 65535.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="data"/> é nulo.</exception>
        public static int Compute(byte[] data)
        {
            if (data is null)
            {
                throw new ArgumentNullException(nameof(data));
            }

            var crc = InitialValue;
            foreach (var value in data)
            {
                crc ^= value << 8;
                for (var bit = 0; bit < 8; bit++)
                {
                    crc = (crc & 0x8000) == 0 ? (crc << 1) & 0xFFFF : ((crc << 1) ^ Polynomial) & 0xFFFF;
                }
            }

            return crc;
        }

        /// <summary>Calcula o CRC do texto codificado em UTF-8.</summary>
        /// <param name="text">Texto de entrada.</param>
        /// <returns>O CRC, de 0 a 65535.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="text"/> é nulo.</exception>
        public static int Compute(string text)
        {
            if (text is null)
            {
                throw new ArgumentNullException(nameof(text));
            }

            return Compute(Encoding.UTF8.GetBytes(text));
        }

        /// <summary>Calcula o CRC do texto em UTF-8 e o devolve com 4 dígitos hexadecimais maiúsculos, como no campo 63 do BR Code.</summary>
        /// <param name="text">Texto de entrada.</param>
        /// <returns>O CRC em hexadecimal, como <c>29B1</c>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="text"/> é nulo.</exception>
        public static string ComputeHex(string text) => Compute(text).ToString("X4", CultureInfo.InvariantCulture);
    }
}
