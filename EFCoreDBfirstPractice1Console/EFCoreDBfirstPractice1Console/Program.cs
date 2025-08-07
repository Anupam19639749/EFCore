using EFCoreDBfirstPractice1Console.Model;
namespace EFCoreDBfirstPractice1Console
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            LibraryDbContext dbContext = new LibraryDbContext();

                        
                            //****** Read Operation *******

            // Display all members in the database  
            Console.WriteLine("Members in the Library Database:");
            foreach (var member in dbContext.Members)
            {
                Console.WriteLine($"Member ID: {member.MemberId}, " +
                                $"Name: {member.Name}, " +
                                $"Email: {member.Email}, " +
                                $"Join Date: {member.JoinDate}");
            }

            // Display all Books in the database
            Console.WriteLine("\nBooks in the Library Database:");
            foreach (var book in dbContext.Books)
            {
                Console.WriteLine($"Book ID: {book.BookId}, " +
                                $"Title: {book.Title}, " +
                                $"Author: {book.Author}, " +
                                "Category: {book.Category}, " +
                                $"ISBN: {book.Isbn}");
            }

            // Display all Borrowings in the database
            Console.WriteLine("\nBorrowings in the Library Database:");
            foreach (var borrowing in dbContext.Borrowings)
            {
                Console.WriteLine($"Borrowing ID: {borrowing.BorrowingId}, " +
                                $"Member ID: {borrowing.MemberId}, " +
                                $"Book ID: {borrowing.BookId}, " +
                                $"Borrow Date: {borrowing.BorrowDate}");
            }



            //****** Insert Operation *******

            Console.WriteLine("\nInserting new records...");
            //Insert a new book into 
            var newBook = new Book
            {
                Title = "How to live alone",
                Author = "Anupam",
                Isbn = "9780735211222",
                Category = "Self-Help"
            };

            dbContext.Books.Add(newBook);
            dbContext.SaveChanges();
            Console.WriteLine("New book inserted successfully.");

            //Insert a new member into the database
            var newMember = new Member
            {
                Name = "Shaily Patel",
                Email = "shaily@example.com",
                JoinDate = DateOnly.FromDateTime(DateTime.Now)

            };

            dbContext.Members.Add(newMember);
            dbContext.SaveChanges();
            Console.WriteLine("New member inserted successfully.");

            // Insert a new borrowing record into the database
            var newBorrowing = new Borrowing
            {
                MemberId = 7,     // Make sure this ID exists
                BookId = 2,       // Make sure this ID exists
                BorrowDate = DateOnly.FromDateTime(DateTime.Now),
                ReturnDate = null
            };

            dbContext.Borrowings.Add(newBorrowing);
            dbContext.SaveChanges();
            Console.WriteLine("New borrowing record inserted.");

            Console.WriteLine("\n Insert operations completed successfully.");
            Console.WriteLine("Updating the table with new records...");


            // ****** Update Operation *******
            // Update Book Title by Id
            var bookToUpdate = dbContext.Books.FirstOrDefault(b => b.BookId == 1);
            if (bookToUpdate != null)
            {
                bookToUpdate.Title = "The Great Gatsby - Updated";
                dbContext.SaveChanges();
                Console.WriteLine("Book updated successfully.");
            }

            // Update Member Email by Id
            var memberToUpdate = dbContext.Members.FirstOrDefault(m => m.MemberId == 2);
            if (memberToUpdate != null)
            {
                memberToUpdate.Email = "updated.riya@example.com";
                dbContext.SaveChanges();
                Console.WriteLine("Member updated successfully.");
            }

            // Update Borrowing Return Date by Id
            var borrowingToUpdate = dbContext.Borrowings.FirstOrDefault(b => b.BorrowingId == 1);
            if (borrowingToUpdate != null)
            {
                borrowingToUpdate.ReturnDate = DateOnly.FromDateTime(DateTime.Now);
                dbContext.SaveChanges();
                Console.WriteLine("Return date updated.");
            }

            Console.WriteLine("\nUpdate operations completed successfully.");
            Console.WriteLine("Deleting the table operation started...");
            //// ****** Delete Operation *******
            //// Delete a book by Id
            //var bookToDelete = dbContext.Books.FirstOrDefault(b => b.BookId == 5);
            //if (bookToDelete != null)
            //{
            //    dbContext.Books.Remove(bookToDelete);
            //    dbContext.SaveChanges();
            //    Console.WriteLine("Book deleted.");
            //}

            //// Delete a member by Id
            //var memberToDelete = dbContext.Members.FirstOrDefault(m => m.MemberId == 3);
            //if (memberToDelete != null)
            //{
            //    dbContext.Members.Remove(memberToDelete);
            //    dbContext.SaveChanges();
            //    Console.WriteLine("Member deleted.");
            //}

            //// Delete a borrowing record by Id
            //var borrowingToDelete = dbContext.Borrowings.FirstOrDefault(b => b.BorrowingId == 2);
            //if (borrowingToDelete != null)
            //{
            //    dbContext.Borrowings.Remove(borrowingToDelete);
            //    dbContext.SaveChanges();
            //    Console.WriteLine("Borrowing deleted.");
            //}

            Console.WriteLine("\nDelete operations completed successfully.");
        }
    }
}