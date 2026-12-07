using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using MaatLib.Labor.ESocial;
using MaatLib.Xml;

namespace MaatLib.Labor.Tests
{
    /// <summary>XML mínimos válidos de cada evento, embutidos no projeto de teste.</summary>
    internal static class Samples
    {
        internal static string Xml(string layout)
        {
            using (var stream = typeof(Samples).Assembly.GetManifestResourceStream("Samples." + layout + ".xml")!)
            using (var reader = new StreamReader(stream, Encoding.UTF8))
            {
                return reader.ReadToEnd();
            }
        }
    }

    /// <summary>Verificador de assinatura escrito à mão: aceita ou recusa todos os documentos e conta as chamadas.</summary>
    public sealed class FakeSignatureVerifier : IXmlSignatureVerifier
    {
        private readonly bool valid;

        public FakeSignatureVerifier(bool valid) => this.valid = valid;

        public int Calls { get; private set; }

        public Result<Unit> Verify(string xml)
        {
            Calls++;
            return valid ? Result.Success() : Result.Failure<Unit>("TEST.SIGNATURE", "certificado revogado");
        }
    }

    /// <summary>Porta de qualificação escrita à mão: devolve o resultado configurado e guarda a última consulta.</summary>
    public sealed class FakeQualificationQuery : IQualificationQuery
    {
        private readonly Result<bool> result;

        public FakeQualificationQuery(Result<bool> result) => this.result = result;

        public WorkerQualification? Last { get; private set; }

        public CancellationToken Token { get; private set; }

        public Task<Result<bool>>? Pending { get; set; }

        public Task<Result<bool>> QualifyAsync(WorkerQualification worker, CancellationToken cancellationToken = default)
        {
            Last = worker;
            Token = cancellationToken;
            return Pending ?? Task.FromResult(result);
        }
    }
}
