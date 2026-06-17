using MiniProjetoCertificados.Entidades;
using MiniProjetoCertificados.Interfaces;

namespace MiniProjetoCertificados.Servicos;

public class CertificadoService
{
    private readonly IEmissorDeCertificado _emissorDeCertificado;
    private readonly IRegistroDeCertificado _registroDeCertificado;
    private readonly INotificador _notificador;

    public CertificadoService(
        IEmissorDeCertificado emissorDeCertificado,
        IRegistroDeCertificado registroDeCertificado,
        INotificador notificador)
    {
        _emissorDeCertificado = emissorDeCertificado
            ?? throw new ArgumentNullException(nameof(emissorDeCertificado));
        _registroDeCertificado = registroDeCertificado
            ?? throw new ArgumentNullException(nameof(registroDeCertificado));
        _notificador = notificador
            ?? throw new ArgumentNullException(nameof(notificador));
    }

    public Certificado EmitirCertificado(Aluno aluno, Curso curso)
    {
        if (aluno is null)
            throw new ArgumentNullException(nameof(aluno));

        if (curso is null)
            throw new ArgumentNullException(nameof(curso));

        if (!aluno.CursoConcluido)
            throw new InvalidOperationException(
                "O certificado não pode ser emitido porque o aluno ainda não concluiu o curso.");

        if (curso.CargaHoraria < 20)
            throw new InvalidOperationException(
                "O certificado só pode ser emitido para cursos com pelo menos 20 horas.");

        Certificado certificado = new Certificado(aluno, curso);

        _emissorDeCertificado.Emitir(certificado);
        _registroDeCertificado.Registrar(certificado);
        _notificador.Enviar(aluno.Email, "Seu certificado foi emitido com sucesso!");

        return certificado;
    }
}