using System.Text.Json;
using Library.Models;

namespace Library.Services {

    public class GoogleBooksService {
        private readonly HttpClient _httpClient;

        public GoogleBooksService(HttpClient httpClient) {
            _httpClient = httpClient;
        }
        public async Task<List<BookSearchResult>> SearchBooksAsync(string keyword) {
            string url =
                $"https://www.googleapis.com/books/v1/volumes?q={Uri.EscapeDataString(keyword)}";

            var response = await _httpClient.GetAsync(url);

            string content = await response.Content.ReadAsStringAsync();

            Console.WriteLine(content);

            throw new Exception(content);
            response.EnsureSuccessStatusCode();

            return new List<BookSearchResult>();
        }
    }
}
