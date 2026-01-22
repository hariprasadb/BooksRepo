namespace BookMVC.Models
{
    public class BookDB
    {

        public static List<Book> GetBooks()
        {

            var books = new Book[] {
                new Book()
                {
                    Author = "Author1",
                    Name = "Book1",
                    Price = 20
                },
                new Book() {
                      Author = "Author2",
                    Name = "Book2",
                    Price = 30
                },
                  new Book() {
                      Author = "Author2",
                    Name = "Book3",
                    Price = 100
                },
                    new Book() {
                      Author = "Author1",
                    Name = "Book4",
                    Price =  67
                },
                        new Book() {
                      Author = "Author5",
                    Name = "Book5",
                    Price = 70
                }
            };
            return books.ToList();
        }
    }
}
