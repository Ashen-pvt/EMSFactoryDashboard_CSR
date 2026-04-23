using EMSFactoryDashboard_CSR.Models;
using System.Net.Http.Json;
using static System.Net.WebRequestMethods;

namespace EMSFactoryDashboard_CSR.Services
{
    public class ApiService
    {
        private readonly HttpClient _http;
        public ApiService(HttpClient http)
        {
            _http = http;
        }
        public Task<List<MachineDto>?> GetMachinesAsync()
            => _http.GetFromJsonAsync<List<MachineDto>>("api/machines");

        public Task<List<ProductionLogDto>?> GetProductionAsync()
            => _http.GetFromJsonAsync<List<ProductionLogDto>>("api/production");

        public Task<List<ProductionLogDto>?> GetTodayProductionAsync()
            => _http.GetFromJsonAsync<List<ProductionLogDto>>("api/production/today");

        public Task<List<InventoryItemDto>?> GetInventoryAsync()
            => _http.GetFromJsonAsync<List<InventoryItemDto>>("api/inventory");

        public Task<List<AlertLogDto>?> GetAlertsAsync()
            => _http.GetFromJsonAsync<List<AlertLogDto>>("api/alerts");

        public Task<List<AlertLogDto>?> GetActiveAlertsAsync()
            => _http.GetFromJsonAsync<List<AlertLogDto>>("api/alerts/active");
    }
}
