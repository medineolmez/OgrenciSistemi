using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace OgrenciSistemi.Services
{
    public class OllamaService
    {
        private readonly HttpClient _http;

        public OllamaService(HttpClient http)
        {
            _http = http;
            _http.Timeout = TimeSpan.FromMinutes(5);
        }

        public async Task<string> SoruSor(string prompt)
        {
            // 1) İlk cevap
            var first = await CallOllama(BuildTurkishPrompt(prompt));
            if (first.StartsWith("HATA:", StringComparison.OrdinalIgnoreCase))
                return first;

            // 2) İngilizceyse çevir
            if (LooksEnglish(first))
            {
                var tr1 = await CallOllama(TranslateToTurkishPrompt(first));
                if (!tr1.StartsWith("HATA:", StringComparison.OrdinalIgnoreCase))
                    first = tr1;
            }

            // 3) Hâlâ İngilizceyse 1 kez daha çevir
            if (LooksEnglish(first))
            {
                var tr2 = await CallOllama(TranslateToTurkishPrompt(first));
                if (!tr2.StartsWith("HATA:", StringComparison.OrdinalIgnoreCase))
                    first = tr2;
            }

            return first;
        }

        private async Task<string> CallOllama(string finalPrompt)
        {
            try
            {
                var body = new
                {
                    model = "llama3:8b",
                    prompt = finalPrompt,
                    stream = false
                };

                var content = new StringContent(
                    JsonSerializer.Serialize(body),
                    Encoding.UTF8,
                    "application/json");

                var response = await _http.PostAsync("http://localhost:11434/api/generate", content);
                var json = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    return $"HATA: Ollama HTTP {(int)response.StatusCode} - {json}";

                using var doc = JsonDocument.Parse(json);

                if (doc.RootElement.TryGetProperty("error", out var errEl))
                    return $"HATA: {errEl.GetString()}";

                if (!doc.RootElement.TryGetProperty("response", out var respEl))
                    return $"HATA: Ollama yanıtında 'response' alanı yok. JSON: {json}";

                return respEl.GetString() ?? "HATA: Ollama boş yanıt döndü.";
            }
            catch (Exception ex)
            {
                return $"HATA: {ex.Message}";
            }
        }

        private string BuildTurkishPrompt(string userPrompt)
        {
            return $@"
SENİN ROLÜN: Türkçe konuşan bir eğitim koçu/asistan.
ÇIKTI DİLİ: SADECE TÜRKÇE.
KURAL: İngilizce tek kelime kullanma. (Tarih/sayı gibi veriler hariç)
KURAL: Kısa, net ve anlaşılır yaz.

İSTEK:
{userPrompt}
";
        }

        private string TranslateToTurkishPrompt(string text)
        {
            return $@"
GÖREV: Aşağıdaki metni SADECE TÜRKÇEYE ÇEVİR.

KURALLAR:
- Yorum yapma
- Yeni bilgi ekleme
- Analiz etme
- Sadece çevir
- İngilizce tek kelime bırakma

METİN:
{text}
";
        }

        private bool LooksEnglish(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return false;

            var common = new Regex(@"\b(the|and|based|here|analysis|student|score|correct|answers|provided|date|subject|without|however|it seems)\b",
                RegexOptions.IgnoreCase);

            int hits = common.Matches(text).Count;
            if (hits >= 2) return true;

            int letters = text.Count(char.IsLetter);
            if (letters == 0) return false;

            int asciiLetters = text.Count(c => c <= 127 && char.IsLetter(c));
            double ratio = (double)asciiLetters / letters;

            return ratio > 0.85;
        }
    }
}
