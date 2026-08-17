namespace LibraryApp
{
    public class Loan
    {
        public Loan(Book book, DateTime loanDate, DateTime? returnDate, Member member)
        {
            Book = book;
            LoanDate = loanDate;
            ReturnDate = returnDate;
            Member = member;
            BorrowBook();
        }

        public Book Book { get; set; }
        public DateTime LoanDate { get; set; } = DateTime.Now;
        public DateTime? ReturnDate { get; set; }
        public Member Member { get; set; }

        public void BorrowBook()
        {
            if (Book.Quantity <= 0)
            {
                throw new InvalidOperationException(
                    "No copies of the book are available for borrowing."
                );
            }
            Book.Quantity--;
        }

        public void ReturnBook()
        {
            Book.Quantity++;
            ReturnDate = DateTime.Now;
        }
    }
}
