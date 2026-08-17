using LibraryApp;

var library = new Library();

var book = new Book(1, "Test1", 10, 60, "Story", "Content 1");
var book2 = new Book(2, "Test2 ", 20, 120, "Math", "Content 22222");

library.AddBook(book);
library.AddBook(book2);

// Phan nay toi khong nho cu phap
/*
Tạo 1-2 Member, thêm bằng AddMember.
Gọi ListAvailableBooks() lần 1 — xem tất cả sách đang đủ số lượng.
Gọi BorrowBook(bookId, memberId) với 1 cuốn nào đó — nhớ lưu lại kết quả trả về (biến kiểu Loan).
Gọi ListAvailableBooks() lần 2 — kiểm tra Quantity của cuốn vừa mượn có giảm đi 1 không.
Gọi ReturnBook(loan) với Loan vừa lưu ở bước 5.
Gọi ListAvailableBooks() lần 3 — kiểm tra Quantity có tăng lại không.*/

var member = new Member(1, "LTMH");
library.AddMember(member);

//Console.WriteLine("--- Danh sách sách còn (lần 1) ---");
//library.ListAvailableBooks();

var loan = library.BorrowBook(1, 1);
Console.WriteLine("--- Danh sách sách còn (sau khi mượn sách id=1) ---");
library.ListAvailableBooks();

//library.ReturnBook(loan);
//Console.WriteLine("--- Danh sách sách còn (sau khi trả sách) ---");

//library.ListAvailableBooks();
