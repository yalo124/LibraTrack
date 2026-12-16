using LibraTrack.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LibraTrack.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Book> Books { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<BookCopy> BookCopies { get; set; }
    public DbSet<Borrowing> Borrowings { get; set; }
    public DbSet<Reservation> Reservations { get; set; }
    public DbSet<Notification> Notifications { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>().HasIndex(u => u.SchoolId).IsUnique();

        builder.Entity<Category>().HasData(
            new Category { CategoryId = 1, Name = "Programming", Description = "Software and coding books" },
            new Category { CategoryId = 2, Name = "Engineering", Description = "Books for engineering" }
        );

        builder.Entity<Book>().HasData(
            new Book
            {
                BookId = 101,
                Title = "Fundamentals of Mechanical Engineering 2nd Edition",
                Author = "G.S. Sawhney",
                ISBN = "978-8120337763",
                CategoryId = 2,
                Publisher = "PHI Learning Pvt. Ltd.",
                PublicationYear = 2009,
                CoverImageUrl = "/images/CoverImage/Fundamentals of Mechanical Engineering 2nd edition.jpg",
                IsFeatured = false
            },
            new Book
            {
                BookId = 102,
                Title = "Engineering Fundamentals 7th Edition",
                Author = "Saeed Moaveni",
                ISBN = "978-0357684429",
                CategoryId = 2,
                Publisher = "Cengage Learning",
                PublicationYear = 2023,
                CoverImageUrl = "/images/CoverImage/Engineering fundamentals 7th edition.jpg",
                IsFeatured = false
            },
            new Book
            {
                BookId = 103,
                Title = "Introduction to Engineering Technology 8th Edition",
                Author = "Robert J. Pond, Jeffrey L. Rankinen",
                ISBN = "978-0132840118",
                CategoryId = 2,
                Publisher = "Pearson",
                PublicationYear = 2013,
                CoverImageUrl = "/images/CoverImage/Introduction to engineering technology.jpg",
                IsFeatured = false
            },
            new Book
            {
                BookId = 104,
                Title = "Basic Principles and Calculations in Chemical Engineering 9th Edition",
                Author = "David M. Himmelblau, James B. Riggs",
                ISBN = "978-1292440965",
                CategoryId = 2,
                Publisher = "Pearson",
                PublicationYear = 2023,
                CoverImageUrl = "/images/CoverImage/Basic Principles in chemical engineering.jpg",
                IsFeatured = true
            },
            new Book
            {
                BookId = 105,
                Title = "The Beginner's Guide to Engineering: Computer Engineering",
                Author = "James Lance",
                ISBN = "978-1492981541",
                CategoryId = 2,
                Publisher = "CreateSpace Independent Publishing Platform",
                PublicationYear = 2013,
                CoverImageUrl = "/images/CoverImage/Basic Principles in chemical engineering.jpg",
                IsFeatured = false
            },
            new Book
            {
                BookId = 106,
                Title = "Practical Process Design for Chemical Engineers",
                Author = "Keith Marchildon, David Mody",
                ISBN = "978-1394203840",
                CategoryId = 2,
                Publisher = "Wiley",
                PublicationYear = 2025,
                CoverImageUrl = "/images/CoverImage/practical chemical engineers.jpg",
                IsFeatured = true
            },
            new Book
            {
                BookId = 107,
                Title = "Engineering Dynamics",
                Author = "M Rashad Islam, A K M Monayem H Mazumder, Mahbub Ahmed",
                ISBN = "978-1032255613",
                CategoryId = 2,
                Publisher = "CRC Press",
                PublicationYear = 2022,
                CoverImageUrl = "/images/CoverImage/Engineering dynamics.jpg",
                IsFeatured = false
            },
            new Book
            {
                BookId = 108,
                Title = "Basic Mechanical Engineering",
                Author = "M. P. Poonia, S. C. Sharma",
                ISBN = "978-9386173331",
                CategoryId = 2,
                Publisher = "Khanna Publishing House",
                PublicationYear = 2019,
                CoverImageUrl = "/images/CoverImage/Basic mechanical engineering.jpg",
                IsFeatured = true
            },
            new Book
            {
                BookId = 109,
                Title = "Engineering Graphics and Design",
                Author = "Pradeep Jain, A.P. Gautam, Ankita Maheshwari",
                ISBN = "978-9386173478",
                CategoryId = 2,
                Publisher = "Khanna Publishing House",
                PublicationYear = 2018,
                CoverImageUrl = "/images/CoverImage/Engineering graphics and design.jpg",
                IsFeatured = false
            },
            new Book
            {
                BookId = 110,
                Title = "Foundations of Engineering & Technology 8th Edition",
                Author = "Strimel, Grubbs, Wright",
                ISBN = "979-8888173992",
                CategoryId = 2,
                Publisher = "Goodheart-Willcox",
                PublicationYear = 2025,
                CoverImageUrl = "/images/CoverImage/Foundations of engTech.jpg",
                IsFeatured = false
            },
            new Book
            {
                BookId = 111,
                Title = "Civil Engineer's Handbook of Professional Practice 2nd Edition",
                Author = "Karen Lee Hansen, Kent E. Zenobia",
                ISBN = "978-1119739791",
                CategoryId = 2,
                Publisher = "Wiley",
                PublicationYear = 2024,
                CoverImageUrl = "/images/CoverImage/Civil engineer's handbook.jpg",
                IsFeatured = true
            },
            new Book
            {
                BookId = 112,
                Title = "Basic Electronics & Electrical Engineering",
                Author = "Sharad Chandra Rajpoot, Mohammad Arsh Khan, Nitesh Kumar Sharma",
                ISBN = "978-1-913482-63-3",
                CategoryId = 2,
                Publisher = "Rubicon Publications",
                PublicationYear = 2021,
                CoverImageUrl = "/images/CoverImage/Basic electronics.jpg",
                IsFeatured = false
            },
            new Book
            {
                BookId = 113,
                Title = "Engineering Mechanics Statics 15th Edition in SI Units",
                Author = "R.C. Hibbeler",
                ISBN = "978-1292444048",
                CategoryId = 2,
                Publisher = "Pearson Education Limited",
                PublicationYear = 2022,
                CoverImageUrl = "/images/CoverImage/Engineering mechanics.jpg",
                IsFeatured = true
            },
            new Book
            {
                BookId = 114,
                Title = "Principles of Engineering Thermodynamics 2nd Edition",
                Author = "John R. Reisel",
                ISBN = "978-1337711197",
                CategoryId = 2,
                Publisher = "Cengage Learning",
                PublicationYear = 2022,
                CoverImageUrl = "/images/CoverImage/engineering thermodynamics.jpg",
                IsFeatured = false
            },
            new Book
            {
                BookId = 115,
                Title = "Modern Software Engineering",
                Author = "David Farley",
                ISBN = "978-0137314911",
                CategoryId = 2,
                Publisher = "Addison-Wesley Professional",
                PublicationYear = 2021,
                CoverImageUrl = "/images/CoverImage/ModernSoftwareEngineeringBook.jpg",
                IsFeatured = false
            },
            new Book
            {
                BookId = 116,
                Title = "The Computer Science Book 2nd Edition",
                Author = "Tom Johnson",
                ISBN = "979-8390289273",
                CategoryId = 1,
                Publisher = "Technotech Publishing",
                PublicationYear = 2026,
                CoverImageUrl = "/images/CoverImage/TheComputerScience.jpg",
                IsFeatured = true
            },
            new Book
            {
                BookId = 117,
                Title = "Computer Programming and Cyber Security for Beginners",
                Author = "Zach Codings",
                ISBN = "978-1671532908",
                CategoryId = 1,
                Publisher = "Independently published",
                PublicationYear = 2019,
                CoverImageUrl = "/images/CoverImage/computer programming and cyber.jpg",
                IsFeatured = true
            },
            new Book
            {
                BookId = 118,
                Title = "Programming Skills for Data Science",
                Author = "Michael Freeman, Joel Ross",
                ISBN = "978-93-89552-92-8",
                CategoryId = 1,
                Publisher = "Addison-Wesley Professional / Pearson",
                PublicationYear = 2018,
                CoverImageUrl = "/images/CoverImage/programming skills.jpg",
                IsFeatured = true
            },
            new Book
            {
                BookId = 119,
                Title = "Computer Programming",
                Author = "Alexander Bell",
                ISBN = "978-1075569982",
                CategoryId = 1,
                Publisher = "Independently published",
                PublicationYear = 2019,
                CoverImageUrl = "/images/CoverImage/computer programming.jpg",
                IsFeatured = false
            },
            new Book
            {
                BookId = 120,
                Title = "Fundamentals of Computer Programming",
                Author = "Emily Jones",
                ISBN = "978-1639892242",
                CategoryId = 1,
                Publisher = "States Academic Press",
                PublicationYear = 2022,
                CoverImageUrl = "/images/CoverImage/fundamentals of computer programming.jpg",
                IsFeatured = false
            },
            new Book
            {
                BookId = 121,
                Title = "Introduction to Algorithms 3rd Edition",
                Author = "Thomas H. Cormen, Charles E. Leiserson, Ronald L. Rivest, Clifford Stein",
                ISBN = "978-0-262-03384-8",
                CategoryId = 1,
                Publisher = "MIT Press",
                PublicationYear = 2009,
                CoverImageUrl = "/images/CoverImage/algorithms.jpg",
                IsFeatured = false
            },
            new Book
            {
                BookId = 122,
                Title = "Mathematics for 3D Game Programming and Computer Graphics 3rd Edition",
                Author = "Eric Lengyel",
                ISBN = "978-1435458864",
                CategoryId = 1,
                Publisher = "Cengage Learning / Course Technology Press",
                PublicationYear = 2011,
                CoverImageUrl = "/images/CoverImage/mathematicsfor3d.jpg",
                IsFeatured = false
            },
            new Book
            {
                BookId = 123,
                Title = "Programming Basics with C#",
                Author = "Dr. Svetlin Nakov",
                ISBN = "978-619-00-0902-3",
                CategoryId = 1,
                Publisher = "Faber Publishing",
                PublicationYear = 2019,
                CoverImageUrl = "/images/CoverImage/csharp.png",
                IsFeatured = true
            },
            new Book
            {
                BookId = 124,
                Title = "An Introduction to C & GUI Programming",
                Author = "Simon Long",
                ISBN = "9781912047659",
                CategoryId = 1,
                Publisher = "Raspberry Pi Press",
                PublicationYear = 2019,
                CoverImageUrl = "/images/CoverImage/cgui.png",
                IsFeatured = false
            },
            new Book
            {
                BookId = 125,
                Title = "Programming Principles and Practice Using C++ 3rd Edition",
                Author = "Bjarne Stroustrup",
                ISBN = "0138308683",
                CategoryId = 1,
                Publisher = "Addison-Wesley Professional",
                PublicationYear = 2024,
                CoverImageUrl = "/images/CoverImage/programming 3rd edition.jpg",
                IsFeatured = true
            },
            new Book
            {
                BookId = 126,
                Title = "Introduction to Computer Science",
                Author = "Motopeda Oluyide",
                ISBN = "978-1774697658",
                CategoryId = 1,
                Publisher = "Toronto Academic Press",
                PublicationYear = 2024,
                CoverImageUrl = "/images/CoverImage/introduction to cs.jpg",
                IsFeatured = false
            },
            new Book
            {
                BookId = 127,
                Title = "Eloquent Javascript 3rd Edition",
                Author = "Marijn Haverbeke",
                ISBN = "978-1593279509",
                CategoryId = 1,
                Publisher = "No Starch Press",
                PublicationYear = 2018,
                CoverImageUrl = "/images/CoverImage/javascript.jpg",
                IsFeatured = false
            },
            new Book
            {
                BookId = 128,
                Title = "Programming Basics with Java",
                Author = "Svetlin Nakov, PhD",
                ISBN = "978-619-00-1402-7",
                CategoryId = 1,
                Publisher = "Faber Publishing",
                PublicationYear = 2021,
                CoverImageUrl = "/images/CoverImage/java.png",
                IsFeatured = false
            },
            new Book
            {
                BookId = 129,
                Title = "Principles of Computer Science",
                Author = "Joshua Crotts",
                ISBN = "978-1604271997",
                CategoryId = 1,
                Publisher = "J. Ross Publishing",
                PublicationYear = 2023,
                CoverImageUrl = "/images/CoverImage/principles of computer science.jpg",
                IsFeatured = false
            },
            new Book
            {
                BookId = 130,
                Title = "Programming Basics with Python",
                Author = "Svetlin Nakov, PhD",
                ISBN = "978-619-00-1403-4",
                CategoryId = 1,
                Publisher = "Faber Publishing",
                PublicationYear = 2021,
                CoverImageUrl = "/images/CoverImage/pythonprogamming.png",
                IsFeatured = true
            }
        );

        builder.Entity<BookCopy>().HasData(
            new BookCopy { CopyId = 1, BookId = 101, Barcode = "LIB-0001", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 2, BookId = 101, Barcode = "LIB-0002", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 3, BookId = 102, Barcode = "LIB-0003", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 4, BookId = 102, Barcode = "LIB-0004", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 5, BookId = 103, Barcode = "LIB-0005", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 6, BookId = 103, Barcode = "LIB-0006", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 7, BookId = 104, Barcode = "LIB-0007", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 8, BookId = 104, Barcode = "LIB-0008", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 9, BookId = 105, Barcode = "LIB-0009", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 10, BookId = 105, Barcode = "LIB-0010", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 11, BookId = 106, Barcode = "LIB-0011", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 12, BookId = 106, Barcode = "LIB-0012", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 13, BookId = 107, Barcode = "LIB-0013", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 14, BookId = 107, Barcode = "LIB-0014", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 15, BookId = 108, Barcode = "LIB-0015", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 16, BookId = 108, Barcode = "LIB-0016", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 17, BookId = 109, Barcode = "LIB-0017", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 18, BookId = 109, Barcode = "LIB-0018", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 19, BookId = 110, Barcode = "LIB-0019", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 20, BookId = 110, Barcode = "LIB-0020", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 21, BookId = 111, Barcode = "LIB-0021", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 22, BookId = 111, Barcode = "LIB-0022", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 23, BookId = 112, Barcode = "LIB-0023", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 24, BookId = 112, Barcode = "LIB-0024", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 25, BookId = 113, Barcode = "LIB-0025", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 26, BookId = 113, Barcode = "LIB-0026", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 27, BookId = 114, Barcode = "LIB-0027", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 28, BookId = 114, Barcode = "LIB-0028", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 29, BookId = 115, Barcode = "LIB-0029", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 30, BookId = 115, Barcode = "LIB-0030", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 31, BookId = 116, Barcode = "LIB-0031", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 32, BookId = 116, Barcode = "LIB-0032", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 33, BookId = 117, Barcode = "LIB-0033", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 34, BookId = 117, Barcode = "LIB-0034", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 35, BookId = 118, Barcode = "LIB-0035", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 36, BookId = 118, Barcode = "LIB-0036", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 37, BookId = 119, Barcode = "LIB-0037", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 38, BookId = 119, Barcode = "LIB-0038", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 39, BookId = 120, Barcode = "LIB-0039", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 40, BookId = 120, Barcode = "LIB-0040", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 41, BookId = 121, Barcode = "LIB-0041", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 42, BookId = 121, Barcode = "LIB-0042", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 43, BookId = 122, Barcode = "LIB-0043", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 44, BookId = 122, Barcode = "LIB-0044", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 45, BookId = 123, Barcode = "LIB-0045", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 46, BookId = 123, Barcode = "LIB-0046", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 47, BookId = 124, Barcode = "LIB-0047", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 48, BookId = 124, Barcode = "LIB-0048", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 49, BookId = 125, Barcode = "LIB-0049", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 50, BookId = 125, Barcode = "LIB-0050", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 51, BookId = 126, Barcode = "LIB-0051", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 52, BookId = 126, Barcode = "LIB-0052", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 53, BookId = 127, Barcode = "LIB-0053", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 54, BookId = 127, Barcode = "LIB-0054", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 55, BookId = 128, Barcode = "LIB-0055", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 56, BookId = 128, Barcode = "LIB-0056", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 57, BookId = 129, Barcode = "LIB-0057", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 58, BookId = 129, Barcode = "LIB-0058", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 59, BookId = 130, Barcode = "LIB-0059", Branch = "Main", Status = CopyStatus.Available },
            new BookCopy { CopyId = 60, BookId = 130, Barcode = "LIB-0060", Branch = "Main", Status = CopyStatus.Available }
        );

        builder.Entity<Book>().HasIndex(b => b.Title);
        builder.Entity<Book>().HasIndex(b => b.Author);
        builder.Entity<Book>().HasIndex(b => b.ISBN);

        builder.Entity<Borrowing>().HasIndex(b => new { b.UserId, b.ReturnDate });
        builder.Entity<Borrowing>().HasIndex(b => new { b.ReturnDate, b.DueDate });
        builder.Entity<Borrowing>().HasIndex(b => new { b.BorrowDate });

        builder.Entity<Reservation>().HasIndex(r => new { r.Status, r.ExpiryDate });
        builder.Entity<Reservation>().HasIndex(r => new { r.BookId, r.Status, r.ReservedDate });
        builder.Entity<Reservation>().HasIndex(r => new { r.UserId, r.Status });
        builder.Entity<Reservation>().Property(r => r.Status).HasConversion<string>().HasMaxLength(20);

        builder.Entity<BookCopy>().Property(c => c.Status).HasConversion<string>().HasMaxLength(20);
        builder.Entity<Notification>().Property(n => n.Type).HasConversion<string>().HasMaxLength(20);

    }
}
