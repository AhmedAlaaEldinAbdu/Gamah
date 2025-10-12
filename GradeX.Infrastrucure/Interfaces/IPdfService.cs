
    public interface IPdfService
    {
        string ReadPdfContent(Stream pdfStream);
        Task<byte[]> GeneratePdfFromHtmlAsync(string Html);
    }

