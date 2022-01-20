namespace Cardinalidade__.NET_Framework_.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class entitys : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Frutas",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        NomeFruta = c.String(),
                        SacolaoId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Sacolaos", t => t.SacolaoId, cascadeDelete: true)
                .Index(t => t.SacolaoId);
            
            CreateTable(
                "dbo.Sacolaos",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        NomeSacolao = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Frutas", "SacolaoId", "dbo.Sacolaos");
            DropIndex("dbo.Frutas", new[] { "SacolaoId" });
            DropTable("dbo.Sacolaos");
            DropTable("dbo.Frutas");
        }
    }
}
