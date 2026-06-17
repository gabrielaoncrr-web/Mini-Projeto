using MiniProjetoCertificados.Entidades;
using MiniProjetoCertificados.Interfaces;

namespace MiniProjetoCertificados.Implementacoes;

public class RegistroCertificadoConsole : IRegistroDeCertificado
{
    public void Registrar(Certificado certificado)
    {
        Console.WriteLine("Registrando emissão no console...");
        Console.WriteLine(certificado.ObterResumo());
    }
}