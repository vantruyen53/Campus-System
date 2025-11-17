using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Campus_System.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAttendace : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Attendances_Students_StudentId",
                table: "Attendances");

            migrationBuilder.DropIndex(
                name: "IX_Attendances_StudentId",
                table: "Attendances");

            migrationBuilder.AddColumn<int>(
                name: "GroupCouresId",
                table: "GroupCourses",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GroupCouresId",
                table: "Attendances",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "ApplicationAttendanceApplicationStudent",
                columns: table => new
                {
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    StudentUserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicationAttendanceApplicationStudent", x => new { x.StudentId, x.StudentUserId });
                    table.ForeignKey(
                        name: "FK_ApplicationAttendanceApplicationStudent_Attendances_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Attendances",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ApplicationAttendanceApplicationStudent_Students_StudentUserId",
                        column: x => x.StudentUserId,
                        principalTable: "Students",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GroupCourses_GroupCouresId",
                table: "GroupCourses",
                column: "GroupCouresId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationAttendanceApplicationStudent_StudentUserId",
                table: "ApplicationAttendanceApplicationStudent",
                column: "StudentUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_GroupCourses_Attendances_GroupCouresId",
                table: "GroupCourses",
                column: "GroupCouresId",
                principalTable: "Attendances",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GroupCourses_Attendances_GroupCouresId",
                table: "GroupCourses");

            migrationBuilder.DropTable(
                name: "ApplicationAttendanceApplicationStudent");

            migrationBuilder.DropIndex(
                name: "IX_GroupCourses_GroupCouresId",
                table: "GroupCourses");

            migrationBuilder.DropColumn(
                name: "GroupCouresId",
                table: "GroupCourses");

            migrationBuilder.DropColumn(
                name: "GroupCouresId",
                table: "Attendances");

            migrationBuilder.CreateIndex(
                name: "IX_Attendances_StudentId",
                table: "Attendances",
                column: "StudentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Attendances_Students_StudentId",
                table: "Attendances",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "UserId");
        }
    }
}
