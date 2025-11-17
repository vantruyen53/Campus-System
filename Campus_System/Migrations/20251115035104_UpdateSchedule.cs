using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Campus_System.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSchedule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Schedules_GroupCourses_GroupCourseId",
                table: "Schedules");

            migrationBuilder.DropForeignKey(
                name: "FK_Schedules_Semesters_ApplicationSemesterId",
                table: "Schedules");

            migrationBuilder.DropIndex(
                name: "IX_Schedules_ApplicationSemesterId",
                table: "Schedules");

            migrationBuilder.DropIndex(
                name: "IX_Schedules_GroupCourseId",
                table: "Schedules");

            migrationBuilder.DropColumn(
                name: "ApplicationSemesterId",
                table: "Schedules");

            migrationBuilder.DropColumn(
                name: "Date",
                table: "Schedules");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Semesters",
                newName: "SemesterName");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Semesters",
                newName: "SemesterId");

            migrationBuilder.RenameColumn(
                name: "Period",
                table: "Schedules",
                newName: "SemesterId");

            migrationBuilder.AddColumn<int>(
                name: "DayOfWeek",
                table: "Schedules",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Room",
                table: "Schedules",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TimeSlot",
                table: "Schedules",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Schedule_Conflict_Check",
                table: "Schedules",
                columns: new[] { "DayOfWeek", "Room", "TimeSlot", "SemesterId" });

            migrationBuilder.CreateIndex(
                name: "IX_Schedule_GroupCourse_Semester",
                table: "Schedules",
                columns: new[] { "GroupCourseId", "SemesterId" },
                unique: true,
                filter: "[SemesterId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Schedules_SemesterId",
                table: "Schedules",
                column: "SemesterId");

            migrationBuilder.AddForeignKey(
                name: "FK_Schedules_GroupCourses_GroupCourseId",
                table: "Schedules",
                column: "GroupCourseId",
                principalTable: "GroupCourses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Schedules_Semesters_SemesterId",
                table: "Schedules",
                column: "SemesterId",
                principalTable: "Semesters",
                principalColumn: "SemesterId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Schedules_GroupCourses_GroupCourseId",
                table: "Schedules");

            migrationBuilder.DropForeignKey(
                name: "FK_Schedules_Semesters_SemesterId",
                table: "Schedules");

            migrationBuilder.DropIndex(
                name: "IX_Schedule_Conflict_Check",
                table: "Schedules");

            migrationBuilder.DropIndex(
                name: "IX_Schedule_GroupCourse_Semester",
                table: "Schedules");

            migrationBuilder.DropIndex(
                name: "IX_Schedules_SemesterId",
                table: "Schedules");

            migrationBuilder.DropColumn(
                name: "DayOfWeek",
                table: "Schedules");

            migrationBuilder.DropColumn(
                name: "Room",
                table: "Schedules");

            migrationBuilder.DropColumn(
                name: "TimeSlot",
                table: "Schedules");

            migrationBuilder.RenameColumn(
                name: "SemesterName",
                table: "Semesters",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "SemesterId",
                table: "Semesters",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "SemesterId",
                table: "Schedules",
                newName: "Period");

            migrationBuilder.AddColumn<int>(
                name: "ApplicationSemesterId",
                table: "Schedules",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Date",
                table: "Schedules",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateIndex(
                name: "IX_Schedules_ApplicationSemesterId",
                table: "Schedules",
                column: "ApplicationSemesterId");

            migrationBuilder.CreateIndex(
                name: "IX_Schedules_GroupCourseId",
                table: "Schedules",
                column: "GroupCourseId");

            migrationBuilder.AddForeignKey(
                name: "FK_Schedules_GroupCourses_GroupCourseId",
                table: "Schedules",
                column: "GroupCourseId",
                principalTable: "GroupCourses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Schedules_Semesters_ApplicationSemesterId",
                table: "Schedules",
                column: "ApplicationSemesterId",
                principalTable: "Semesters",
                principalColumn: "Id");
        }
    }
}
