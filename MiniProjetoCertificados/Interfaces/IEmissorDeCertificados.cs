namespace MiniProjetoCertificados.Interfaces;

using MiniProjetoCertificados.Entidades;

public interface IEmissorDeCertificado
{
    void Emitir(Certificado certificado);
}