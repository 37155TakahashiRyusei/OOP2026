namespace Library.Models {
    public static class LibraryStorage {
        public static List<BookSearchResult> Books = new() {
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
                Description = "データベース設計の基本を学べる人気入門書。"
            }
        };

        public static List<LoanBook> Loans = new();

        public static List<Reservation> Reservations = new();

        public static List<Recommendation> Recommendations = new()
        {
            new()
            {
                SourceTitle = "リーダブルコード",
                RecommendedTitle = "達人プログラマー"
            },

            new()
            {
                SourceTitle = "達人プログラマー",
                RecommendedTitle = "独習ASP.NET Core"
            },

            new()
            {
                SourceTitle = "C# 12 入門",
                RecommendedTitle = "独習ASP.NET Core"
            },

            new()
            {
                SourceTitle = "SQL 第2版 ゼロからはじめるデータベース操作",
                RecommendedTitle = "C# 12 入門"
            }
        };

        public static string CurrentUser = "User01";

    }
}