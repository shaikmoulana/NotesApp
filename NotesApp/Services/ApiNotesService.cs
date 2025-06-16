using NotesApp.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace NotesApp.Services
{
    public class ApiNotesService
    {
        private readonly HttpClient _httpClient;
        //private const string BaseUrl = "https://172.17.31.61:7187/api/Notes"; // Replace with your local IP
        private const string BaseUrl = "http://localhost:5123/api/Notes"; // Replace with your local IP

        public ApiNotesService(HttpClient? httpClient = null)
        {
            _httpClient = httpClient ?? new HttpClient { BaseAddress = new Uri(BaseUrl) };
        }

        public async Task<List<Note>> GetNotesAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<Note>>(BaseUrl) ?? new List<Note>();
        }

        public async Task<Note?> GetNoteAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<Note>($"{BaseUrl}/{id}");
        }

        public async Task<Note?> AddNoteAsync(Note note)
        {
            var response = await _httpClient.PostAsJsonAsync(BaseUrl, note);
            return response.IsSuccessStatusCode ? await response.Content.ReadFromJsonAsync<Note>() : null;
        }

        public async Task<bool> UpdateNoteAsync(int id, Note note)
        {
            var response = await _httpClient.PutAsJsonAsync($"{BaseUrl}/{id}", note);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteNoteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"{BaseUrl}/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
