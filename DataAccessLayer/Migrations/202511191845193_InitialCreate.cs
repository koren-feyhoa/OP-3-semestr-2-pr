namespace DataAccessLayer.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Specialities",
                c => new
                    {
                        IdSpeciality = c.Int(nullable: false, identity: true),
                        NameSpeciality = c.String(),
                    })
                .PrimaryKey(t => t.IdSpeciality);
            
            CreateTable(
                "dbo.Students",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                        Group = c.String(),
                        SpecialityStudent_IdSpeciality = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Specialities", t => t.SpecialityStudent_IdSpeciality)
                .Index(t => t.SpecialityStudent_IdSpeciality);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Students", "SpecialityStudent_IdSpeciality", "dbo.Specialities");
            DropIndex("dbo.Students", new[] { "SpecialityStudent_IdSpeciality" });
            DropTable("dbo.Students");
            DropTable("dbo.Specialities");
        }
    }
}
