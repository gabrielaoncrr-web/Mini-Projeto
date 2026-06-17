using MiniProjetoCertificados.Entidades;
using MiniProjetoCertificados.Implementacoes;
using MiniProjetoCertificados.Interfaces;
using MiniProjetoCertificados.Servicos;

IEmissorDeCertificado emissor = new EmissorCertificadoTexto();
IRegistroDeCertificado registro = new RegistroCertificadoArquivo();
INotificador notificador = new ConsoleNotificador();

CertificadoService certificadoService = new CertificadoService(
    emissor, registro, notificador
);

Aluno aluno = new Aluno("Juliana", "juliana@email.com", true);
Curso curso = new Curso("Interfaces e Serviços em C#", 40);

try
{
    Certificado certificado = certificadoService.EmitirCertificado(aluno, curso);
    Console.WriteLine("Processo concluído.");
    Console.WriteLine(certificado.ObterResumo());
}
catch (Exception ex)
{
    Console.WriteLine($"Erro: {ex.Message}");
}