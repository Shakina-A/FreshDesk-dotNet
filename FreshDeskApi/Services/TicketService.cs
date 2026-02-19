using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using FreshDeskApi.Models;

namespace FreshDeskApi.Services
{
    public class TicketService
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl =
            "https://shakinastudent.freshdesk.com/api/v2";

        private const string ApiKey = "ln0s2zB27TbypTbTWGpl";

        public TicketService(HttpClient httpClient)
        {
            _httpClient = httpClient;

            var byteArray =
                Encoding.ASCII.GetBytes($"{ApiKey}:X");

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Basic",
                    Convert.ToBase64String(byteArray));
        }

        // GET ALL
        public async Task<string> GetTickets()
        {
            var response =
                await _httpClient.GetAsync($"{BaseUrl}/tickets");

            return await response.Content.ReadAsStringAsync();
        }

        // CREATE
        public async Task<string> CreateTicket(Ticket ticket)
        {
            var createData = new
            {
                subject = ticket.Subject,
                description = ticket.Description,
                email = ticket.Email,
                priority = ticket.Priority,
                status = ticket.Status
            };

            var json = JsonSerializer.Serialize(createData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"{BaseUrl}/tickets", content);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception(error);
            }

            return await response.Content.ReadAsStringAsync();
        }
        // UPDATE
        public async Task<string> UpdateTicket(int id, Ticket ticket)
        {
            var updateData = new
            {
                subject = ticket.Subject,
                description = ticket.Description,
                priority = ticket.Priority,
                status = ticket.Status
            };

            var json = JsonSerializer.Serialize(updateData);
            var content = new StringContent(
                json, Encoding.UTF8, "application/json");

            var response =
                await _httpClient.PutAsync(
                    $"{BaseUrl}/tickets/{id}", content);

            return await response.Content.ReadAsStringAsync();
        }

        // DELETE
        public async Task DeleteTicket(int id)
        {
            await _httpClient.DeleteAsync(
                $"{BaseUrl}/tickets/{id}");
        }

        // SEARCH
        public async Task<string> GetTicketById(int id)
        {
            var response = await _httpClient.GetAsync(
                $"{BaseUrl}/tickets/{id}");

            return await response.Content.ReadAsStringAsync();
        }
    }
}
   