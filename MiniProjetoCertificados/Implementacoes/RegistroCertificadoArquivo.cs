using MiniProjetoCertificados.Entidades;
using MiniProjetoCertificados.Interfaces;

namespace MiniProjetoCertificados.Implementacoes;

public class RegistroCertificadoArquivo : IRegistroDeCertificado
{
    public void Registrar(Certificado certificado)
    {
        Console.WriteLine("Simulando registro em arquivo...");
        Console.WriteLine(certificado.ObterResumo());
    }
}