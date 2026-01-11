namespace CarHub.Models
{
    /// <summary>
    /// Model używany do wyświetlania błędów w aplikacji
    /// Zawiera ID żądania HTTP, które wywołało błąd (przydatne przy debugowaniu)
    /// </summary>
    public class ErrorViewModel
    {
        /// <summary>
        /// Unikalny identyfikator żądania HTTP
        /// Pomaga w śledzeniu błędów w logach aplikacji
        /// </summary>
        public string? RequestId { get; set; }

        /// <summary>
        /// Właściwość decydująca czy pokazać RequestId użytkownikowi
        /// Zwraca true tylko jeśli RequestId nie jest puste
        /// </summary>
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}

