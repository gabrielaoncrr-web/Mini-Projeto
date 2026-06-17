using MiniProjetoCertificados.Entidades;
using MiniProjetoCertificados.Interfaces;

namespace MiniProjetoCertificados.Implementacoes;

public class RegistroCertificadoMemoria : IRegistroDeCertificado
{
    private readonly List<Certificado> _certificados = new();

    public IReadOnlyCollection<Certificado> Certificados =>
        _certificados.AsReadOnly();

    public void Registrar(Certificado certificado)
    {
        if (certificado is null)
        {
            throw new ArgumentNullException(nameof(certificado));
        }

        _certificados.Add(certificado);
        Console.WriteLine("Certificado registrado em memória.");
    }
}