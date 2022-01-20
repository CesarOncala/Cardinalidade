namespace Cardinalidade__.NET_Framework_.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class t : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Disciplinas", "AlunoId", "dbo.Alunoes");
            DropForeignKey("dbo.Disciplinas", "ProfessorId", "dbo.Professors");
            DropIndex("dbo.Disciplinas", new[] { "ProfessorId" });
            DropIndex("dbo.Disciplinas", new[] { "AlunoId" });
            CreateTable(
                "dbo.ProfessorAluno",
                c => new
                    {
                        refProfessorId = c.Int(nullable: false),
                        refAlunoId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.refProfessorId, t.refAlunoId })
                .ForeignKey("dbo.Professors", t => t.refProfessorId, cascadeDelete: true)
                .ForeignKey("dbo.Alunoes", t => t.refAlunoId, cascadeDelete: true)
                .Index(t => t.refProfessorId)
                .Index(t => t.refAlunoId);
            
            DropTable("dbo.Disciplinas");
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.Disciplinas",
                c => new
                    {
                        ProfessorId = c.Int(nullable: false),
                        AlunoId = c.Int(nullable: false),
                        Nome = c.String(),
                    })
                .PrimaryKey(t => new { t.ProfessorId, t.AlunoId });
            
            DropForeignKey("dbo.ProfessorAluno", "refAlunoId", "dbo.Alunoes");
            DropForeignKey("dbo.ProfessorAluno", "refProfessorId", "dbo.Professors");
            DropIndex("dbo.ProfessorAluno", new[] { "refAlunoId" });
            DropIndex("dbo.ProfessorAluno", new[] { "refProfessorId" });
            DropTable("dbo.ProfessorAluno");
            CreateIndex("dbo.Disciplinas", "AlunoId");
            CreateIndex("dbo.Disciplinas", "ProfessorId");
            AddForeignKey("dbo.Disciplinas", "ProfessorId", "dbo.Professors", "Id", cascadeDelete: true);
            AddForeignKey("dbo.Disciplinas", "AlunoId", "dbo.Alunoes", "Id", cascadeDelete: true);
        }
    }
}
