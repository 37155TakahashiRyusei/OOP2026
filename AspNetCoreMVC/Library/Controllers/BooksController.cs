using Library.Models;
using Library.Services;
using Microsoft.AspNetCore.Mvc;

namespace Library.Controllers {
    public class BooksController : Controller {
        private readonly GoogleBooksService _googleBooksService;

        private static List<BookSearchResult> _books = new()
        {
            new()
            {
                Id = 1,
                Title = "リーダブルコード",
                Author = "Dustin Boswell, Trevor Foucher",
                Description = "より良いコードを書くための実践テクニックを解説した定番書。"
            },

            new()
            {
                Id = 2,
                Title = "達人プログラマー",
                Author = "Andrew Hunt, David Thomas",
                Description = "ソフトウェア開発者として成長するための考え方を学べる。"
            },

            new()
            {
                Id = 3,
                Title = "C# 12 入門",
                Author = "WINGSプロジェクト",
                Description = "C#の基礎からオブジェクト指向まで学べる入門書。"
            },

            new()
            {
                Id = 4,
                Title = "独習ASP.NET Core",
                Author = "山田祥寛",
                Description = "ASP.NET Core MVCによるWebアプリ開発を体系的に学べる。"
            },

            new()
            {
                Id = 5,
                Title = "SQL 第2版 ゼロからはじめるデータベース操作",
                Author = "ミック",
                Description = "SQLとデータベース設計の基本を学べる人気入門書。"
            }
        };

        public BooksController(
            GoogleBooksService googleBooksService) {
            _googleBooksService = googleBooksService;
        }

        public IActionResult Index() {
            return View(_books);
        }

        public IActionResult Details(int id) {
            var book = _books.FirstOrDefault(b => b.Id == id);

            if (book == null) {
                return NotFound();
            }

            return View(book);
        }

        public async Task<IActionResult> Search(string keyword) {
            var books =
                await _googleBooksService.SearchBooksAsync(keyword);

            return View(books);
        }
    }
}