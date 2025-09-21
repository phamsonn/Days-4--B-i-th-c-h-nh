using System.Collections.Generic;

namespace AspNetCoreViewLab_NET8.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int AuthorId { get; set; }
        public int CategoryId { get; set; }
        public decimal Price { get; set; }
        public string Image { get; set; }

        public static List<Book> GetBooks()
        {
            return new List<Book>
            {
                new Book { Id = 1, Title = "Chí Phèo", AuthorId = 1, CategoryId = 1, Price = 500000,
                    Image = "https://upload.wikimedia.org/wikipedia/commons/5/5b/Chi_Pheo_cover_1957.jpg" },
                new Book { Id = 2, Title = "Lão Hạc", AuthorId = 1, CategoryId = 1, Price = 700000,
                    Image = "https://salt.tikicdn.com/cache/750x750/ts/product/41/f9/89/387b1d7d7ebd2a932e3c4c0aaf60c9f8.jpg" },
                new Book { Id = 3, Title = "Conan Phiêu Lưu Ký", AuthorId = 2, CategoryId = 2, Price = 550000,
                    Image = "https://upload.wikimedia.org/wikipedia/vi/9/9d/Detective_Conan_volume_1.jpg" },
                new Book { Id = 4, Title = "Đường Xưa Mây Trắng", AuthorId = 3, CategoryId = 1, Price = 850000,
                    Image = "https://salt.tikicdn.com/media/catalog/product/i/m/image_187969.jpg" },
                new Book { Id = 5, Title = "Dế Mèn Phiêu Lưu Ký", AuthorId = 4, CategoryId = 3, Price = 300000,
                    Image = "https://upload.wikimedia.org/wikipedia/vi/1/15/Demenphieuluuky.jpg" },
                new Book { Id = 6, Title = "Harry Potter", AuthorId = 5, CategoryId = 4, Price = 950000,
                    Image = "https://upload.wikimedia.org/wikipedia/en/6/65/Harry_Potter_and_the_Philosopher%27s_Stone_cover.png" }
            };
        }
    }
}
