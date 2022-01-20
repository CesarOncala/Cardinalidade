using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cardinalidade__.NET_Framework_
{
    class Program
    {
        static void Main(string[] args)
        {
            using(var _context = new DataBaseContext())
            {

                //_context.Alunos.RemoveRange(_context.Alunos.ToList());
                //_context.Professors.RemoveRange(_context.Professors.ToList());
                //_context.Disciplinas.RemoveRange(_context.Disciplinas.ToList());
                //_context.SaveChanges();

                //Aluno x = new Aluno();
                //x.NomeAluno = "Otavio";

                //Professor r = new Professor();
                //r.NomeProfessor = "Reintalto";

                

                //Disciplina w = new Disciplina() { ProfessorId = r.Id, AlunoId = x.Id, Nome = "Calculo" };


                //_context.Alunos.Add(x);
                //_context.Professors.Add(r);
                //_context.Disciplinas.Add(w);

                
                //_context.SaveChanges();


                Console.WriteLine();

                var t = _context.Professors.Include("Aluno").ToList();

                var t2 = t.SelectMany(o => o.Aluno).ToList();
                //t.Aluno.Add(new Aluno { NomeAluno = "Otavio" });

                //_context.Professors.Add(t);
                //_context.SaveChanges();
            }
        }
    }
}
