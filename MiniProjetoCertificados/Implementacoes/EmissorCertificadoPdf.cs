using MiniProjetoCertificados.Entidades;
using MiniProjetoCertificados.Interfaces;

namespace MiniProjetoCertificados.Implementacoes;

public class EmissorCertificadoPdf : IEmissorDeCertificado
{
    public void Emitir(Certificado certificado)
    {
        Console.WriteLine("Emitindo certificado em PDF...");
        Console.WriteLine(certificado.ObterResumo());
    }
}