namespace Cardinalidade__.NET_Framework_.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class many : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Alunoes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        NomeAluno = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Disciplinas",
                c => new
                    {
                        ProfessorId = c.Int(nullable: false),
                        AlunoId = c.Int(nullable: false),
                        Nome = c.String(),
                    })
                .PrimaryKey(t => new { t.ProfessorId, t.AlunoId })
                .ForeignKey("dbo.Alunoes", t => t.AlunoId, cascadeDelete: true)
                .ForeignKey("dbo.Professors", t => t.ProfessorId, cascadeDelete: true)
                .Index(t => t.ProfessorId)
                .Index(t => t.AlunoId);
            
            CreateTable(
                "dbo.Professors",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        NomeProfessor = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Disciplinas", "ProfessorId", "dbo.Professors");
            DropForeignKey("dbo.Disciplinas", "AlunoId", "dbo.Alunoes");
            DropIndex("dbo.Disciplinas", new[] { "AlunoId" });
            DropIndex("dbo.Disciplinas", new[] { "ProfessorId" });
            DropTable("dbo.Professors");
            DropTable("dbo.Disciplinas");
            DropTable("dbo.Alunoes");
        }
    }
}
