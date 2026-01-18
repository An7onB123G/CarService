namespace CarService.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class fix : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Cars", "Model", c => c.String());
            DropColumn("dbo.Cars", "Moodel");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Cars", "Moodel", c => c.String());
            DropColumn("dbo.Cars", "Model");
        }
    }
}
