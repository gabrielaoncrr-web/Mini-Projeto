using MiniProjetoCertificados.Interfaces;

namespace MiniProjetoCertificados.Implementacoes;

public class EmailNotificador : INotificador
{
    public void Enviar(string destinatario, string mensagem)
    {
        Console.WriteLine($"E-mail enviado para {destinatario}: {mensagem}");
    }
}