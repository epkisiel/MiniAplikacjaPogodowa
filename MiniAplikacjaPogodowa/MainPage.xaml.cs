using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MiniAplikacjaPogodowa
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
            Raport();
        }

        public class NbpRateResponse
        {
            public string Table { get; set; }
            public string Currency { get; set; }
            public string Code { get; set; }
            public List<ExchangeRate> Rates { get; set; }
        }

        public class ExchangeRate
        {
            public string No { get; set; }
            public string EffectiveDate { get; set; }
            public double Mid { get; set; }
        }

        public class CurrencyService
        {
            HttpClient _client;
            JsonSerializerOptions _options;
            private const string BaseUrl = " https://api.nbp.pl/api/exchangerates/rates/a/{0}/?format=json";
            public CurrencyService()
            {
                _client = new HttpClient();
                _options = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    WriteIndented = true,
                };
            }

            public async Task<double> GetRateAsync(string code)
            {
                /************************
                nazwa funkcji: GetRateAsync
                opis funkcji: pobiera średni kurs waluty
                parametry: code - kod waluty
                zwracany typ i opis: Task<double> - średni kurs waluty
                autor: E.P.
                ************************/

                Uri uri = new Uri(string.Format(BaseUrl, code.ToLower()));

                try
                {
                    HttpResponseMessage response = await _client.GetAsync(uri);
                    if (response.IsSuccessStatusCode)
                    {
                        string content = await response.Content.ReadAsStringAsync(); 
                        NbpRateResponse rate = JsonSerializer.Deserialize<NbpRateResponse>(content, _options);
                        if (rate != null)
                        {
                            ExchangeRate exchangeRate = rate.Rates[0];
                            return exchangeRate.Mid;
                        }
                    }
                    else
                    {
                        Debug.WriteLine($"Błąd API NBP. Kod: {response.StatusCode}");
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Błąd pobierania kursu: {ex.Message}");
                }

                return 0;
            }

            public async Task<Dictionary<string, double>> GetMultipleRatesAsync(List<string> codes)
            {
                /************************
                nazwa funkcji: GetMultipleRatesAsync
                opis funkcji: pobiera średnie kursy walut
                parametry: codes - lista kodów walut
                zwracany typ i opis: Task<Dictionary<string, double>> - słownik średnich kursów walut
                autor: E.P.
                ************************/

                var dictionary = new Dictionary<string, double>();

                foreach (string code in codes)
                {
                    Uri uri = new Uri(string.Format(BaseUrl, code.ToLower()));

                    try
                    {
                        HttpResponseMessage response = await _client.GetAsync(uri);
                        if (response.IsSuccessStatusCode)
                        {
                            string content = await response.Content.ReadAsStringAsync();
                            NbpRateResponse rate = JsonSerializer.Deserialize<NbpRateResponse>(content, _options);
                            if (rate != null)
                            {
                                ExchangeRate exchangeRate = rate.Rates[0];
                                dictionary.Add(code, exchangeRate.Mid);
                            }
                        }
                        else
                        {
                            Debug.WriteLine($"Błąd API NBP. Kod: {response.StatusCode}");
                            dictionary.Add(code, 0);
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"Błąd pobierania kursu: {ex.Message}");
                        dictionary.Add(code, 0);
                    }
                }

                return dictionary;
            }
        }


        public class WeatherResponse
        {
            public double Latitude { get; set; }
            public double Longitude { get; set; }

            [JsonPropertyName("generationtime_ms")]
            public double GenerationTimeMs { get; set; }

            [JsonPropertyName("utc_offset_seconds")]
            public double UtcOffsetSeconds { get; set; }
            public string Timezone { get; set; }

            [JsonPropertyName("timezone_abbreviation")]
            public string TimezoneAbbrevation { get; set; }
            public double Elevation { get; set; }

            [JsonPropertyName("location_id")]
            public int? LocationId { get; set; }

            [JsonPropertyName("current_units")]
            public CurrentUnitsWeather CurrentUnits {  get; set; }
            public CurrentWeather Current {  get; set; }
        }

        public class CurrentWeather
        {
            public string Time { get; set; }
            public long Interval { get; set; }

            [JsonPropertyName("temperature_2m")]
            public double Temperature { get; set; }

            [JsonPropertyName("wind_speed_10m")]
            public double WindSpeed { get; set; }
        }
        public class CurrentUnitsWeather
        {
            public string Time { get; set; }
            public string Interval {  get; set; }

            [JsonPropertyName("temperature_2m")]
            public string Temperature { get; set; }

            [JsonPropertyName("wind_speed_10m")]
            public string WindSpeed { get; set; }
        }

    public class WeatherService
        {
            HttpClient _client;
            JsonSerializerOptions _options;
            private const string BaseUrl = " https://api.open-meteo.com/v1/forecast";
            public WeatherService()
            {
                _client=new HttpClient();
                _options = new JsonSerializerOptions
                {
                    PropertyNamingPolicy=JsonNamingPolicy.CamelCase,
                    WriteIndented=true,
                };
            }

            public async Task<WeatherResponse[]> GetWeatherAsync(double latitude, double longitude)
            {
                /************************
                nazwa funkcji: GetWeatherAsync
                opis funkcji: pobiera średnie kursy walut
                parametry: latitude - szerokość geograficzna
                           longitude - długość geograficzna
                zwracany typ i opis: Task<WeatherResponse[]> - aktualna pogoda
                autor: E.P.
                ************************/

                string url = $"{BaseUrl}?latitude={latitude}&longitude={longitude}&current=temperature_2m,wind_speed_10m";
                Uri uri = new Uri(url);

                try
                {
                    HttpResponseMessage response = await _client.GetAsync(uri);
                    if (response.IsSuccessStatusCode)
                    {
                        string content = await response.Content.ReadAsStringAsync();
                        return JsonSerializer.Deserialize<WeatherResponse[]>(content, _options);
                    }
                }
                catch(Exception ex)
                {
                    Debug.WriteLine($"Błąd pobierania pogody: {ex.Message}");
                }
                return null;
            }
        }

        public async void Raport()
        {
            /************************
            nazwa funkcji: Raport
            opis funkcji: pobiera średnie kursy walut USD i EUR i obecną pogodę w Warszawie i je wypisuje do debbugera
            parametry: brak
            zwracany typ i opis: brak
            autor: E.P.
            ************************/

            var currencyService = new CurrencyService();
            double rateUsd = await currencyService.GetRateAsync("usd");
            double rateEur = await currencyService.GetRateAsync("eur");

            var weatherService=new WeatherService();
            WeatherResponse[] weather = await weatherService.GetWeatherAsync(52.23, 21.01);

            if(weather != null && rateEur!=0 && rateUsd!=0)
            {
                Debug.WriteLine("Warszawa: " + weather[0].Current.Temperature + "°C, wiatr: " + weather[0].Current.WindSpeed + " km/h | USD: "+rateUsd+" PLN, EUR: "+rateEur+" PLN");
            }
            else if (rateEur != 0 && rateUsd != 0) 
            {
                Debug.WriteLine("Błąd pobierania pogody | USD: " + rateUsd + " PLN, EUR: " + rateEur + " PLN");
            }
            else if (weather != null) 
            {
                Debug.WriteLine("Warszawa: " + weather[0].Current.Temperature + "°C, wiatr: " + weather[0].Current.WindSpeed + " km/h | Błąd pobierania kursów");
            }
            else
            {
                Debug.WriteLine("Błąd pobiarania danych");
            }
        }

    }
}
