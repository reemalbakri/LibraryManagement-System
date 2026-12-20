namespace LibraryManagement_System.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Books",
                c => new
                    {
                        BookId = c.Int(nullable: false, identity: true),
                        Title = c.String(nullable: false, maxLength: 150),
                        Author = c.String(nullable: false, maxLength: 150),
                        Genre = c.String(maxLength: 100),
                        ISBN = c.String(maxLength: 20),
                        Description = c.String(),
                        Availability = c.String(maxLength: 50),
                    })
                .PrimaryKey(t => t.BookId);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Books");
        }
    }
}
