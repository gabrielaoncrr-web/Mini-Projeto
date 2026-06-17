using MiniProjetoCertificados.Entidades;
using MiniProjetoCertificados.Interfaces;

namespace MiniProjetoCertificados.Implementacoes;

public class EmissorCertificadoHtml : IEmissorDeCertificado
{
    public void Emitir(Certificado certificado)
    {
        Console.WriteLine("Emitindo certificado em HTML...");
        Console.WriteLine("<h1>Certificado de " + $"{certificado.Aluno.Nome}</h1>");
        Console.WriteLine($"<p>Curso: {certificado.Curso.Nome}</p>");
        Console.WriteLine("<p>Carga horária: " + $"{certificado.Curso.CargaHoraria} horas</p>");
        Console.WriteLine("<p>Código: " + $"{certificado.CodigoVerificacao}</p>");
    }
}