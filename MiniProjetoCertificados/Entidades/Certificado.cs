namespace MiniProjetoCertificados.Entidades;

public class Certificado
{
    public Aluno Aluno { get; private set; }
    public Curso Curso { get; private set; }
    public DateTime DataEmissao { get; private set; }
    public string CodigoVerificacao { get; private set; }

    public Certificado(Aluno aluno, Curso curso)
    {
        Aluno = aluno ?? throw new ArgumentNullException(nameof(aluno));
        Curso = curso ?? throw new ArgumentNullException(nameof(curso));
        DataEmissao = DateTime.Now;
        CodigoVerificacao = Guid.NewGuid().ToString()[..8].ToUpper();
    }

    public string ObterResumo()
    {
        return $"Certificado {CodigoVerificacao} - {Aluno.Nome} - " +
               $"{Curso.Nome} - {DataEmissao:dd/MM/yyyy}";
    }
}