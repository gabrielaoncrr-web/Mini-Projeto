using MiniProjetoCertificados.Entidades;
using MiniProjetoCertificados.Interfaces;

namespace MiniProjetoCertificados.Implementacoes;

public class EmissorCertificadoTexto : IEmissorDeCertificado
{
    public void Emitir(Certificado certificado)
    {
        Console.WriteLine("CERTIFICADO EM TEXTO");
        Console.WriteLine($"Aluno: {certificado.Aluno.Nome}");
        Console.WriteLine($"Curso: {certificado.Curso.Nome}");
        Console.WriteLine($"Carga horária: {certificado.Curso.CargaHoraria}h");
        Console.WriteLine($"Data: {certificado.DataEmissao:dd/MM/yyyy}");
        Console.WriteLine($"Código: {certificado.CodigoVerificacao}");
    }
}