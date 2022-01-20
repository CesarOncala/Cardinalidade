using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cardinalidade__.NET_Framework_
{
    public class Fruta
    {
        [Key]
        public int Id { get; set; }
        public string NomeFruta { get; set; }

        public int SacolaoId { get; set; }

        [ForeignKey("SacolaoId")]
        public Sacolao Sacolao { get; set; }
    }

    public class Sacolao
    {
        [Key]
        public int Id { get; set; }
        public string NomeSacolao { get; set; }
        public virtual ICollection<Fruta> Frutas { get; set; }
    }


    public class Aluno
    {
        [Key]
        public int Id { get; set; }
        public string NomeAluno { get; set; }
        public virtual ICollection<Professor> Professor { get; set; }

    }


    public class Professor
    {
        [Key]
        public int Id { get; set; }
        public string NomeProfessor { get; set; }
        public virtual ICollection<Aluno> Aluno { get; set; }
    }

    public class Disciplina
    {

        public int AlunoId { get; set; }

        public int ProfessorId { get; set; }

        public string Nome { get; set; }

        public virtual Aluno Aluno { get; set; }
        public virtual Professor Professor { get; set; }
    }

}
