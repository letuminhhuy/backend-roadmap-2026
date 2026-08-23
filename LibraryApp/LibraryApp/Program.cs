using LibraryApp;

var library = new Library();

var book1 = new Book(1, "C# Fundamentals", 10, 60, "Programming", "Content C#");
var book2 = new Book(2, "Clean Code", 20, 120, "Programming", "Content Clean Code");
var book3 = new Book(3, "Mathematics Basic", 15, 90, "Math", "Content Math");
var book4 = new Book(4, "English Grammar", 25, 150, "English", "Content English");
var book5 = new Book(5, "The Little Prince", 30, 80, "Story", "Content Story");

library.AddBook(book1);
library.AddBook(book2);
library.AddBook(book3);
library.AddBook(book4);
library.AddBook(book5);

foreach (var book in library.GetAllBooks())
{
    Console.WriteLine(book);
}

// Ex 1 show all books of type "Story"
//LinqPractice.Ex1(library.GetAllBooks());

// Ex 2 show all titles of books
//LinqPractice.Ex2(library.GetAllBooks());

// Ex 3 show all books ordered by price descending
//LinqPractice.Ex3(library.GetAllBooks());

// Ex 4 show all types of books and their count
LinqPractice.Ex4(library.GetAllBooks());

// Ex 5 show total price of all books
LinqPractice.Ex5(library.GetAllBooks());
