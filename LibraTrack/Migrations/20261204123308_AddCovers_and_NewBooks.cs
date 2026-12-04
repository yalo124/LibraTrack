using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LibraTrack.Migrations
{
    /// <inheritdoc />
    public partial class AddCovers_and_NewBooks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 2);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 1,
                column: "BookId",
                value: 101);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 2,
                column: "BookId",
                value: 101);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 3,
                column: "BookId",
                value: 102);

            migrationBuilder.InsertData(
                table: "BookCopies",
                columns: new[] { "CopyId", "Barcode", "BookId", "Branch", "IsDeleted", "Status" },
                values: new object[,]
                {
                    { 5, "LIB-0005", 103, "Main", false, 0 },
                    { 6, "LIB-0006", 103, "Main", false, 0 }
                });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 101,
                columns: new[] { "Author", "CoverImageUrl", "ISBN", "IsFeatured", "Title" },
                values: new object[] { "G.S. Sawhney", "/images/CoverImage/Fundamentals of Mechanical Engineering 2nd edition.jpg", "978-8120337763", false, "Fundamentals of Mechanical Engineering 2nd Edition" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 103,
                columns: new[] { "Author", "CategoryId", "CoverImageUrl", "ISBN", "IsFeatured", "Title" },
                values: new object[] { "Robert J. Pond, Jeffrey L. Rankinen", 2, "/images/CoverImage/", "978-0132840118", false, "Introduction to Engineering Technology 8th Edition" });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "BookId", "Author", "CategoryId", "CoverImageUrl", "Description", "ISBN", "IsDeleted", "IsFeatured", "PublicationYear", "Publisher", "Title" },
                values: new object[,]
                {
                    { 102, "Saeed Moaveni", 2, "/images/CoverImage/Engineering fundamentals 7th edition.jpg", null, "978-0357684429", false, false, null, null, "Engineering Fundamentals 7th Edition" },
                    { 104, "David M. Himmelblau, James B. Riggs", 2, "/images/CoverImage/Basic Principles in chemical engineering.jpg", null, "978-1292440965", false, false, null, null, "Basic Principles and Calculations in Chemical Engineering 9th Edition" },
                    { 105, "James Lance", 2, "/images/CoverImage/Basic Principles in chemical engineering.jpg", null, "978-1492981541", false, false, null, null, "The Beginner's Guide to Engineering: Computer Engineering" },
                    { 106, "Keith Marchildon, David Mody", 2, "/images/CoverImage/practical chemical engineers.jpg", null, "978-1394203840", false, false, null, null, "Practical Process Design for Chemical Engineers" },
                    { 107, "M Rashad Islam, A K M Monayem H Mazumder, Mahbub Ahmed", 2, "/images/CoverImage/Engineering dynamics.jpg", null, "978-1032255613", false, false, null, null, "Engineering Dynamics" },
                    { 108, "M. P. Poonia, S. C. Sharma", 2, "/images/CoverImage/Basic mechanical engineering.jpg", null, "978-9386173331", false, false, null, null, "Basic Mechanical Engineering" },
                    { 109, "Pradeep Jain, A.P. Gautam, Ankita Maheshwari", 2, "/images/CoverImage/Engineering graphics and design.jpg", null, "978-9386173478", false, false, null, null, "Engineering Graphics and Design" },
                    { 110, "Strimel, Grubbs, Wright", 2, "/images/CoverImage/Foundations of engTech.jpg", null, "979-8888173992", false, false, null, null, "Foundations of Engineering & Technology 8th Edition" },
                    { 111, "Karen Lee Hansen, Kent E. Zenobia", 2, "/images/CoverImage/Civil engineer's handbook.jpg", null, "978-1119739791", false, false, null, null, "Civil Engineer's Handbook of Professional Practice 2nd Edition" },
                    { 112, "Sharad Chandra Rajpoot, Mohammad Arsh Khan, Nitesh Kumar Sharma", 2, "/images/CoverImage/Basic electronics.jpg", null, "978-1-913482-63-3", false, false, null, null, "Basic Electronics & Electrical Engineering" },
                    { 113, "R.C. Hibbeler", 2, "/images/CoverImage/Engineering mechanics.jpg", null, "978-1292444048", false, false, null, null, "Engineering Mechanics Statics 15th Edition in SI Units" },
                    { 114, "John R. Reisel", 2, "/images/CoverImage/engineering thermodynamics.jpg", null, "978-1337711197", false, false, null, null, "Principles of Engineering Thermodynamics 2nd Edition" },
                    { 115, "David Farley", 2, "/images/CoverImage/ModernSoftwareEngineeringBook.jpg", null, "978-0137314911", false, false, null, null, "Modern Software Engineering" },
                    { 116, "Tom Johnson", 1, "/images/CoverImage/TheComputerScience.jpg", null, "979-8390289273", false, false, null, null, "The Computer Science Book 2nd Edition" },
                    { 117, "Zach Codings", 1, "/images/CoverImage/computer programming and cyber.jpg", null, "978-1671532908", false, false, null, null, "Computer Programming and Cyber Security for Beginners" },
                    { 118, "Michael Freeman, Joel Ross", 1, "/images/CoverImage/programming skills.jpg", null, "978-93-89552-92-8", false, false, null, null, "Programming Skills for Data Science" },
                    { 119, "Alexander Bell", 1, "/images/CoverImage/computer programming.jpg", null, "978-1075569982", false, false, null, null, "Computer Programming" },
                    { 120, "Emily Jones", 1, "/images/CoverImage/fundamentals of computer programming.jpg", null, "978-1639892242", false, false, null, null, "Fundamentals of Computer Programming" },
                    { 121, "Thomas H. Cormen, Charles E. Leiserson, Ronald L. Rivest, Clifford Stein", 1, "/images/CoverImage/algorithms.jpg", null, "978-0-262-03384-8", false, false, null, null, "Introduction to Algorithms 3rd Edition" },
                    { 122, "Eric Lengyel", 1, "/images/CoverImage/mathematicsfor3d.jpg", null, "978-1435458864", false, false, null, null, "Mathematics for 3D Game Programming and Computer Graphics 3rd Edition" },
                    { 123, "Dr. Svetlin Nakov", 1, "/images/CoverImage/csharp.png", null, "978-619-00-0902-3", false, false, null, null, "Programming Basics with C#" },
                    { 124, "Simon Long", 1, "/images/CoverImage/cgui.png", null, "9781912047659", false, false, null, null, "An Introduction to C & GUI Programming" },
                    { 125, "Bjarne Stroustrup", 1, "/images/CoverImage/programming 3rd edition.jpg", null, "0138308683", false, false, null, null, "Programming Principles and Practice Using C++ 3rd Edition" },
                    { 126, "Motopeda Oluyide", 1, "/images/CoverImage/introduction to cs.jpg", null, "978-1774697658", false, false, null, null, "Introduction to Computer Science" },
                    { 127, "Marijn Haverbeke", 1, "/images/CoverImage/javascript.jpg", null, "978-1593279509", false, false, null, null, "Eloquent Javascript 3rd Edition" },
                    { 128, "Svetlin Nakov, PhD", 1, "/images/CoverImage/java.jpg", null, "978-619-00-1402-7", false, false, null, null, "Programming Basics with Java" },
                    { 129, "Joshua Crotts", 1, "/images/CoverImage/principles of computer science.jpg", null, "978-1604271997", false, false, null, null, "Principles of Computer Science" },
                    { 130, "Svetlin Nakov, PhD", 1, "/images/CoverImage/pythonprogamming.jpg", null, "978-619-00-1403-4", false, false, null, null, "Programming Basics with Python" }
                });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 2,
                columns: new[] { "Description", "Name" },
                values: new object[] { "Books for engineering", "Engineering" });

            migrationBuilder.InsertData(
                table: "BookCopies",
                columns: new[] { "CopyId", "Barcode", "BookId", "Branch", "IsDeleted", "Status" },
                values: new object[,]
                {
                    { 4, "LIB-0004", 102, "Main", false, 0 },
                    { 7, "LIB-0007", 104, "Main", false, 0 },
                    { 8, "LIB-0008", 104, "Main", false, 0 },
                    { 9, "LIB-0009", 105, "Main", false, 0 },
                    { 10, "LIB-0010", 105, "Main", false, 0 },
                    { 11, "LIB-0011", 106, "Main", false, 0 },
                    { 12, "LIB-0012", 106, "Main", false, 0 },
                    { 13, "LIB-0013", 107, "Main", false, 0 },
                    { 14, "LIB-0014", 107, "Main", false, 0 },
                    { 15, "LIB-0015", 108, "Main", false, 0 },
                    { 16, "LIB-0016", 108, "Main", false, 0 },
                    { 17, "LIB-0017", 109, "Main", false, 0 },
                    { 18, "LIB-0018", 109, "Main", false, 0 },
                    { 19, "LIB-0019", 110, "Main", false, 0 },
                    { 20, "LIB-0020", 110, "Main", false, 0 },
                    { 21, "LIB-0021", 111, "Main", false, 0 },
                    { 22, "LIB-0022", 111, "Main", false, 0 },
                    { 23, "LIB-0023", 112, "Main", false, 0 },
                    { 24, "LIB-0024", 112, "Main", false, 0 },
                    { 25, "LIB-0025", 113, "Main", false, 0 },
                    { 26, "LIB-0026", 113, "Main", false, 0 },
                    { 27, "LIB-0027", 114, "Main", false, 0 },
                    { 28, "LIB-0028", 114, "Main", false, 0 },
                    { 29, "LIB-0029", 115, "Main", false, 0 },
                    { 30, "LIB-0030", 115, "Main", false, 0 },
                    { 31, "LIB-0031", 116, "Main", false, 0 },
                    { 32, "LIB-0032", 116, "Main", false, 0 },
                    { 33, "LIB-0033", 117, "Main", false, 0 },
                    { 34, "LIB-0034", 117, "Main", false, 0 },
                    { 35, "LIB-0035", 118, "Main", false, 0 },
                    { 36, "LIB-0036", 118, "Main", false, 0 },
                    { 37, "LIB-0037", 119, "Main", false, 0 },
                    { 38, "LIB-0038", 119, "Main", false, 0 },
                    { 39, "LIB-0039", 120, "Main", false, 0 },
                    { 40, "LIB-0040", 120, "Main", false, 0 },
                    { 41, "LIB-0041", 121, "Main", false, 0 },
                    { 42, "LIB-0042", 121, "Main", false, 0 },
                    { 43, "LIB-0043", 122, "Main", false, 0 },
                    { 44, "LIB-0044", 122, "Main", false, 0 },
                    { 45, "LIB-0045", 123, "Main", false, 0 },
                    { 46, "LIB-0046", 123, "Main", false, 0 },
                    { 47, "LIB-0047", 124, "Main", false, 0 },
                    { 48, "LIB-0048", 124, "Main", false, 0 },
                    { 49, "LIB-0049", 125, "Main", false, 0 },
                    { 50, "LIB-0050", 125, "Main", false, 0 },
                    { 51, "LIB-0051", 126, "Main", false, 0 },
                    { 52, "LIB-0052", 126, "Main", false, 0 },
                    { 53, "LIB-0053", 127, "Main", false, 0 },
                    { 54, "LIB-0054", 127, "Main", false, 0 },
                    { 55, "LIB-0055", 128, "Main", false, 0 },
                    { 56, "LIB-0056", 128, "Main", false, 0 },
                    { 57, "LIB-0057", 129, "Main", false, 0 },
                    { 58, "LIB-0058", 129, "Main", false, 0 },
                    { 59, "LIB-0059", 130, "Main", false, 0 },
                    { 60, "LIB-0060", 130, "Main", false, 0 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 114);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 115);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 116);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 117);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 118);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 119);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 120);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 121);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 122);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 123);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 124);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 125);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 126);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 127);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 128);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 129);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 130);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 1,
                column: "BookId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 2,
                column: "BookId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "CopyId",
                keyValue: 3,
                column: "BookId",
                value: 2);

            migrationBuilder.InsertData(
                table: "BookCopies",
                columns: new[] { "CopyId", "Barcode", "BookId", "Branch", "IsDeleted", "Status" },
                values: new object[,]
                {
                    { 101, "LIB-0004", 101, "Main", false, 0 },
                    { 103, "LIB-0006", 103, "Main", false, 1 }
                });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 101,
                columns: new[] { "Author", "CoverImageUrl", "ISBN", "IsFeatured", "Title" },
                values: new object[] { " Tomohito Oda", null, "978059615825", true, "Komi Can't Communicate" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 103,
                columns: new[] { "Author", "CategoryId", "CoverImageUrl", "ISBN", "IsFeatured", "Title" },
                values: new object[] { "Boisy G. Pitre", 1, null, "978-0-134-04470-5", true, "Swift for Beginners" });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "BookId", "Author", "CategoryId", "CoverImageUrl", "Description", "ISBN", "IsDeleted", "IsFeatured", "PublicationYear", "Publisher", "Title" },
                values: new object[,]
                {
                    { 1, "Robert C. Martin", 1, null, null, "9780132350884", false, true, null, null, "Clean Code" },
                    { 2, "Mark Lutz", 1, null, null, "978059615808", false, true, null, null, "Pyhton Pocket" }
                });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 2,
                columns: new[] { "Description", "Name" },
                values: new object[] { "Japanase Comic", "Manga" });
        }
    }
}
