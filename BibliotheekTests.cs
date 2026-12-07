using Bibliotheek;

namespace BibliotheekTests;

[TestClass]
public class BookTests
{
    [TestMethod]
    public void Borrow_WithValidAmount_UpdatesAvailableCopies()
    {
        
        Book book = new Book("Het verhaal van C#", 10);

        book.Borrow(3);

        
        Assert.AreEqual(7, book.AvailableCopies);
    }

    [TestMethod]
    public void Borrow_WithNegativeAmount_ShouldThrowException()
    {
        
        Book book = new Book("Het verhaal van C#", 10);

        Assert.ThrowsException<ArgumentOutOfRangeException>(() => book.Borrow(-2));
    }

    [TestMethod]
    public void Borrow_WithInsufficientCopies_ShouldThrowException()
    {
        Book book = new Book("Het verhaal van C#", 5);

        Assert.ThrowsException<InvalidOperationException>(() => book.Borrow(8));
    }
}