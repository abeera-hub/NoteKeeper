using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using NoteKeeper.Data;

#nullable disable

namespace NoteKeeper.Migrations
{
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20261222000000_FixMissingColumns")]
    public partial class FixMissingColumns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF OBJECT_ID(N'dbo.Notebooks', N'U') IS NULL
    CREATE TABLE dbo.Notebooks (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Notebooks PRIMARY KEY,
        Title nvarchar(200) NOT NULL,
        Description nvarchar(max) NULL,
        UserId nvarchar(450) NOT NULL
    );

IF COL_LENGTH('dbo.NotePages', 'IsFavorite') IS NULL
    ALTER TABLE dbo.NotePages ADD IsFavorite bit NOT NULL
        CONSTRAINT DF_NotePages_IsFavorite DEFAULT 0;

IF COL_LENGTH('dbo.NotePages', 'PaperStyle') IS NULL
    ALTER TABLE dbo.NotePages ADD PaperStyle nvarchar(20) NOT NULL
        CONSTRAINT DF_NotePages_PaperStyle DEFAULT N'blank';

IF COL_LENGTH('dbo.NotePages', 'ImagePath') IS NULL
    ALTER TABLE dbo.NotePages ADD ImagePath nvarchar(max) NULL;

IF COL_LENGTH('dbo.NotePages', 'CanvasData') IS NULL
    ALTER TABLE dbo.NotePages ADD CanvasData nvarchar(max) NULL;
");
        }

        // Left empty on purpose, so a rollback never deletes your data.
        protected override void Down(MigrationBuilder migrationBuilder)
        {
        }
    }
}
