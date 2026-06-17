using MiniProjetoCertificados.Interfaces;

namespace MiniProjetoCertificados.Implementacoes;

public class SmsNotificador : INotificador
{
    public void Enviar(string destinatario, string mensagem)
    {
        Console.WriteLine($"SMS enviado para {destinatario}: {mensagem}");
    }
}