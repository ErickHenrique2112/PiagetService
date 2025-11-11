using System.ComponentModel.DataAnnotations;

namespace Domain.Entidades
{
   public class Professor
    {
        public Guid Id { get; private set; }
        [Required, MaxLength(100)]
        public string Nome { get; private set; }

        [Required, EmailAddress, MaxLength(150)]
        public string Email { get; private set; }

        [Required, MaxLength(50)]
        public string Disciplina { get; private set; }

        public Guid EscolaId { get; private set; }
        public Escola? Escola { get; private set; }

        private Professor() { }

        public Professor(string nome, string email, string disciplina, Guid escolaId)
        {
            Id = Guid.NewGuid();
            Nome = nome;
            Email = email;
            Disciplina = disciplina;
            EscolaId = escolaId;
        }

        public void Atualizar(string nome, string email, string disciplina)
        {
            Nome = nome;
            Email = email;
            Disciplina = disciplina;
        }






    }
}
