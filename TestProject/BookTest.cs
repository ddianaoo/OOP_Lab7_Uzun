using ConsoleApp1;

namespace TestProject
{
    [TestClass]
    public class BookTest
    {
        private Book defaultBook;

        [TestInitialize]
        public void Setup()
        {
            defaultBook = new Book("Book1", "Ivan Petrenko", BookGenre.History, 10, 1, 100, DateOnly.FromDateTime(DateTime.Today));
        }

        [TestCleanup]
        public void Cleanup()
        {
            defaultBook = null;
        }

        [TestMethod]
        public void Title_SetValidValue_UpdatesSuccessfully()
        {
            // Arrange
            string newTitle = "New book";

            // Act
            defaultBook.Title = newTitle;

            // Assert
            Assert.AreEqual(newTitle, defaultBook.Title);
        }

        [TestMethod]
        public void Title_SetEmpty_ThrowsException()
        {
            // Arrange
            string invalidTitle = "";

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => defaultBook.Title = invalidTitle);
        }

        [TestMethod]
        public void CreationDate_SetTodayOrEarlier_Succeeds()
        {
            // Arrange
            DateOnly today = DateOnly.FromDateTime(DateTime.Today);

            // Act
            defaultBook.CreationDate = today.AddDays(-5);

            // Assert
            Assert.IsTrue(defaultBook.CreationDate <= today);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void CreationDate_SetFuture_ThrowsException()
        {
            // Arrange
            DateOnly future = DateOnly.FromDateTime(DateTime.Today.AddDays(1));

            // Act
            defaultBook.CreationDate = future;
        }

        [TestMethod]
        [DataRow(1)]
        [DataRow(500)]
        [DataRow(10000)]
        public void CountOfPages_ValidValues_SetCorrectly(int pages)
        {
            // Arrange
            var book = defaultBook;

            // Act
            book.CountOfPages = pages;

            // Assert
            Assert.AreEqual(pages, book.CountOfPages);
        }
        [TestMethod]
        public void CountOfPages_Invalid_ThrowsException()
        {
            // Arrange
            var book = defaultBook;

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => book.CountOfPages = 0);
            Assert.ThrowsException<ArgumentException>(() => book.CountOfPages = 10001);
        }
        [TestMethod]
        public void Author_ValidFormat_AssignsSuccessfully()
        {
            // Arrange
            var book = defaultBook;

            // Act
            book.Author = "Ivan Petrenko";

            // Assert
            Assert.AreEqual("Ivan Petrenko", book.Author);
        }

        [TestMethod]
        public void Author_InvalidFormat_ThrowsException()
        {
            // Arrange
            var book = defaultBook;

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => book.Author = "ivan petrenko");
            Assert.ThrowsException<ArgumentException>(() => book.Author = "12345");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void CreationDate_Future_ThrowsException()
        {
            // Arrange
            var book = defaultBook;

            // Act
            book.CreationDate = DateOnly.FromDateTime(DateTime.Today.AddDays(1));
        }


        [TestMethod]
        [DataRow(20.0)]
        [DataRow(99.99)]
        public void ChangePrice_Valid_ReturnsUpdatedPrice(double newPrice)
        {
            // Arrange
            var book = defaultBook;

            // Act
            var result = book.ChangePrice((decimal)newPrice);

            // Assert
            Assert.AreEqual((decimal)newPrice, result);
            Assert.AreEqual((decimal)newPrice, book.ChangePrice((decimal)newPrice));
        }

        [TestMethod]
        public void ChangePrice_Invalid_ThrowsException()
        {
            // Arrange
            var book = defaultBook;

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => book.ChangePrice(0));
            Assert.ThrowsException<ArgumentException>(() => book.ChangePrice(-5));
        }

        [TestMethod]
        public void IncreaseQuantity_IncrementsByOne()
        {
            // Arrange
            var initial = defaultBook.ChangeQuantity(5);

            // Act
            int result = defaultBook.IncreaseQuantity();

            // Assert
            Assert.AreEqual(initial + 1, result);
        }

        [TestMethod]
        public void DecreaseQuantity_Valid_DecrementsByOne()
        {
            // Arrange
            defaultBook.ChangeQuantity(3);

            // Act
            int result = defaultBook.DecreaseQuantity();

            // Assert
            Assert.AreEqual(2, result);
        }

        [TestMethod]
        public void DecreaseQuantity_Zero_DoesNotGoBelowZero()
        {
            // Arrange
            defaultBook.ChangeQuantity(0);

            // Act
            int result = defaultBook.DecreaseQuantity();

            // Assert
            Assert.AreEqual(0, result);
        }

        [TestMethod]
        public void FullCost_ComputesCorrectly()
        {
            // Arrange
            defaultBook.ChangePrice(20);
            defaultBook.ChangeQuantity(3);

            // Act
            decimal cost = defaultBook.FullCost;

            // Assert
            Assert.AreEqual(60m, cost);
        }


        [TestMethod]
        public void CompareTo_DateQuantityPrice_ReturnsExpectedResults()
        {
            // Arrange
            var date = defaultBook.CreationDate;

            // Act & Assert
            Assert.AreEqual(0, defaultBook.CompareTo(date));
            Assert.AreEqual(0, defaultBook.CompareTo(defaultBook.ChangeQuantity(1)));
            Assert.AreEqual(0, defaultBook.CompareTo(defaultBook.ChangePrice(10)));
        }

        [TestMethod]
        public void Parse_ValidString_ReturnsBook()
        {
            // Arrange
            string input = "Book;Ivan Petrenko;History;15;2;150;2024-10-10;Good";

            // Act
            var book = Book.Parse(input);

            // Assert
            Assert.AreEqual("Book", book.Title);
            Assert.AreEqual(15m, book.ChangePrice(15));
            Assert.AreEqual(2, book.ChangeQuantity(2));
            Assert.AreEqual(150, book.CountOfPages);
        }

        [TestMethod]
        public void Parse_Invalid_ThrowsFormatException()
        {
            // Arrange
            string input = "wrong;data";

            // Act & Assert
            Assert.ThrowsException<FormatException>(() => Book.Parse(input));
        }

        [TestMethod]
        public void TryParse_Valid_ReturnsTrueAndBook()
        {
            // Arrange
            string input = "Book1;Ivan Petrenko;History;10;1;100;2024-10-01;Desc";

            // Act
            bool result = Book.TryParse(input, out var book);

            // Assert
            Assert.IsTrue(result);
            Assert.IsNotNull(book);
            Assert.IsInstanceOfType(book, typeof(Book));
        }

        [TestMethod]
        public void TryParse_Invalid_ReturnsFalseAndNull()
        {
            // Arrange
            string input = "invalid;data";

            // Act
            bool result = Book.TryParse(input, out var book);

            // Assert
            Assert.IsFalse(result);
            Assert.IsNull(book);
        }

        [TestMethod]
        public void AveragePrice_ValidList_ReturnsCorrectAverage()
        {
            // Arrange
            var books = new List<Book>
            {
                new Book("A", "Петренко Іван", BookGenre.History, 10, 1, 100, DateOnly.FromDateTime(DateTime.Today)),
                new Book("B", "Петренко Іван", BookGenre.History, 20, 1, 100, DateOnly.FromDateTime(DateTime.Today))
            };

            // Act
            var avg = Book.AveragePrice(books);

            // Assert
            Assert.AreEqual(15m, avg);
        }

        [TestMethod]
        public void AveragePrice_EmptyList_ReturnsZero()
        {
            // Arrange
            var books = new List<Book>();

            // Act
            var avg = Book.AveragePrice(books);

            // Assert
            Assert.AreEqual(0m, avg);
        }

        [TestMethod]
        public void ToString_FormatsProperly()
        {
            // Arrange
            defaultBook.Description = "test description test description test description";

            // Act
            string result = defaultBook.ToString();

            // Assert
            Assert.IsTrue(result.Contains("..."));
            Assert.IsTrue(result.Contains(";"));
        }

        [TestMethod]
        public void ForTable_ContainsExpectedElements()
        {
            // Arrange & Act
            string result = defaultBook.ForTable();

            // Assert
            Assert.IsTrue(result.Contains("|"));
            Assert.IsTrue(result.Contains("USD"));
        }
    }
}