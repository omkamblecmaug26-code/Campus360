using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Campus360.Migrations
{
    /// <inheritdoc />
    public partial class AddMarksTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "marks",
                columns: table => new
                {
                    marks_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    student_id = table.Column<int>(type: "int", nullable: false),
                    subject_id = table.Column<int>(type: "int", nullable: false),
                    exam_type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    grade = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    marks_got = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    total_marks = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    remark = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_marks", x => x.marks_id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_marks_student_id_subject_id_exam_type",
                table: "marks",
                columns: new[] { "student_id", "subject_id", "exam_type" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "marks");
        }
    }
}
