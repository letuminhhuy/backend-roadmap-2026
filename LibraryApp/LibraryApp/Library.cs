namespace LibraryApp
{
    public class Library
    {
        private List<Book> _books = new List<Book>();
        private List<Member> _members = new List<Member>();
        private List<Loan> _loans = new List<Loan>();

        public List<Book> GetAllBooks()
        {
            return _books;
        }

        public void AddBook(Book book)
        {
            _books.Add(book);
        }

        public void AddMember(Member member)
        {
            _members.Add(member);
        }

        public Loan BorrowBook(int bookId, int memberId)
        {
            // TODO: tìm Book theo bookId, tìm Member theo memberId, tạo Loan mới, thêm vào _loans
            var book = _books.FirstOrDefault(b => b.BookId == bookId);
            var member = _members.FirstOrDefault(m => m.MemberId == memberId);
            if (book == null)
            {
                throw new InvalidOperationException("Can not find list with this Id");
            }
            if (member == null)
            {
                throw new InvalidOperationException("Can not find member with this Id");
            }
            var loan = new Loan(book, DateTime.Now, null, member);
            _loans.Add(loan);
            return loan;
        }

        public void ReturnBook(Loan loan)
        {
            if (loan.ReturnDate != null)
            {
                throw new InvalidOperationException("Loan has been returned");
            }
            loan.ReturnBook();
        }

        public void ListAvailableBooks()
        {
            foreach (var book in _books)
            {
                if (book.Quantity > 0)
                {
                    Console.WriteLine(book);
                }
            }
        }
    }
}
