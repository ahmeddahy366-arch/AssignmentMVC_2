using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AssignmentMVC_2.Migrations
{
    /// <inheritdoc />
    public partial class intialsGym : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "StartDate",
                table: "MemberShips",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "Getdate()");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "StartDate",
                table: "MemberShips",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "Getdate()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");
        }
    }
}
