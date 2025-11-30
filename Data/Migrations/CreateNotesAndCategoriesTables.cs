using bootdey_api.Categories.Model;
using FluentMigrator;
using System.ComponentModel.DataAnnotations.Schema;

namespace bootdey_api.Data.Migrations
{
    [Migration(29112015)]
    public class CreateNotesAndCategoriesTables:Migration
    {

        public override void Up()
        {

            Create.Table("notes")
                .WithColumn("id").AsInt32().PrimaryKey().Identity()
                .WithColumn("title").AsString().NotNullable()
                .WithColumn("date").AsDateTime().NotNullable()
                .WithColumn("desc").AsString().NotNullable()
                 .WithColumn("CategoryId").AsInt32().ForeignKey("categories", "id").OnDelete(System.Data.Rule.Cascade)
                 .WithColumn("UserId").AsInt32().ForeignKey("users", "id").OnDelete(System.Data.Rule.Cascade);


            Create.Table("categories")
                .WithColumn("id").AsInt32().PrimaryKey().Identity()
                .WithColumn("categoryType").AsString().NotNullable();


            Create.Table("users")
                .WithColumn("id").AsInt32().PrimaryKey().Identity()
                .WithColumn("email").AsString().NotNullable()
                .WithColumn("password").AsString().NotNullable()
                .WithColumn("age").AsInt32().NotNullable();


        }


        public override void Down()
        {
            Delete.Table("notes");
            Delete.Table("categories");
            Delete.Table("users");
        }













    }
}
