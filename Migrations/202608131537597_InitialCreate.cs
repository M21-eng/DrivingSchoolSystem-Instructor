namespace DrivingSchoolSystem_Instructor.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Instructors",
                c => new
                    {
                        InstructorId = c.Int(nullable: false, identity: true),
                        Email = c.String(nullable: false),
                        FullName = c.String(maxLength: 100),
                        Phone = c.String(),
                        DateOfBirth = c.DateTime(),
                        Address = c.String(),
                    })
                .PrimaryKey(t => t.InstructorId);
            
            CreateTable(
                "dbo.Lessons",
                c => new
                    {
                        LessonId = c.Int(nullable: false, identity: true),
                        Title = c.String(nullable: false),
                        ScheduledTime = c.DateTime(nullable: false),
                        VehicleDetails = c.String(),
                        Notes = c.String(),
                        Status = c.Int(nullable: false),
                        StudentId = c.Int(nullable: false),
                        InstructorId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.LessonId)
                .ForeignKey("dbo.Instructors", t => t.InstructorId, cascadeDelete: true)
                .ForeignKey("dbo.Students", t => t.StudentId, cascadeDelete: true)
                .Index(t => t.StudentId)
                .Index(t => t.InstructorId);
            
            CreateTable(
                "dbo.Students",
                c => new
                    {
                        StudentId = c.Int(nullable: false, identity: true),
                        FullName = c.String(nullable: false, maxLength: 100),
                        Email = c.String(nullable: false),
                        PhoneNumber = c.String(),
                    })
                .PrimaryKey(t => t.StudentId);
            
            CreateTable(
                "dbo.Notifications",
                c => new
                    {
                        NotificationId = c.Int(nullable: false, identity: true),
                        Title = c.String(),
                        Message = c.String(),
                        CreatedAt = c.DateTime(nullable: false),
                        IsRead = c.Boolean(nullable: false),
                        InstructorId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.NotificationId)
                .ForeignKey("dbo.Instructors", t => t.InstructorId, cascadeDelete: true)
                .Index(t => t.InstructorId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Notifications", "InstructorId", "dbo.Instructors");
            DropForeignKey("dbo.Lessons", "StudentId", "dbo.Students");
            DropForeignKey("dbo.Lessons", "InstructorId", "dbo.Instructors");
            DropIndex("dbo.Notifications", new[] { "InstructorId" });
            DropIndex("dbo.Lessons", new[] { "InstructorId" });
            DropIndex("dbo.Lessons", new[] { "StudentId" });
            DropTable("dbo.Notifications");
            DropTable("dbo.Students");
            DropTable("dbo.Lessons");
            DropTable("dbo.Instructors");
        }
    }
}
