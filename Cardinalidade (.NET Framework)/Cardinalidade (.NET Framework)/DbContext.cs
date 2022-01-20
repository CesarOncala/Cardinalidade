using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cardinalidade__.NET_Framework_
{
    public class DataBaseContext : DbContext
    {
        public DataBaseContext() : base ("Name=DatabaseContext")
        {
            Configuration.LazyLoadingEnabled = true;
        }


        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Fruta>()
                .HasRequired(o => o.Sacolao)
                .WithMany(o => o.Frutas)
                .HasForeignKey(o => o.SacolaoId)
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<Professor>()
                .HasMany(o => o.Aluno)
                .WithMany(o => o.Professor)
                .Map(o =>
                {
                    o.ToTable("ProfessorAluno");
                    o.MapLeftKey("refProfessorId");
                    o.MapRightKey("refAlunoId");
                });

            //modelBuilder.Entity<Disciplina>()
            //    .HasKey(bc => new { bc.ProfessorId, bc.AlunoId });

            //modelBuilder.Entity<Disciplina>()
            //    .HasRequired(bc => bc.Aluno)
            //    .WithMany(b => b.Disciplinas)
            //    .HasForeignKey(bc => bc.AlunoId);

            //modelBuilder.Entity<Disciplina>()
            //    .HasRequired(bc => bc.Professor)
            //    .WithMany(c => c.Disciplinas)
            //    .HasForeignKey(bc => bc.ProfessorId);
        }

        public DbSet<Fruta> Frutas { get; set; }
        public DbSet<Sacolao> Sacolaos { get; set; }

        public DbSet<Aluno> Alunos { get; set; }
        public DbSet<Professor> Professors { get; set; }
        //public DbSet<Disciplina> Disciplinas { get; set; }


    }
}
