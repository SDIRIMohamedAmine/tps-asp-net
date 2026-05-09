using Microsoft.AspNetCore.Mvc;
using SchoolWebAppClient.Models;
using System.Net.Http.Json;

namespace SchoolWebAppClient.Controllers
{
    public class SchoolClientController : Controller
    {
        private readonly HttpClient _client;

        public SchoolClientController(IHttpClientFactory clientFactory)
        {
            _client = clientFactory.CreateClient();
            // Ensure this matches the port from your browser window (7096 or 7187)
            _client.BaseAddress = new Uri("https://localhost:7187/");
        }

        public async Task<IActionResult> Index()
        {
            var schools = await _client.GetFromJsonAsync<List<SchoolClient>>("api/SchoolsRepo/get-all-schools");
            return View(schools);
        }

        public async Task<IActionResult> Details(int id)
        {
            // Check: Does the path start with api/Schools/? 
            // Check: Is there a slash after get-school-by-id?
            var school = await _client.GetFromJsonAsync<SchoolClient>($"api/SchoolsRepo/get-school-by-id/{id}");

            if (school == null) return NotFound();
            return View(school);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(SchoolClient school)
        {
            var response = await _client.PostAsJsonAsync("api/SchoolsRepo/create-school", school);
            if (response.IsSuccessStatusCode) return RedirectToAction(nameof(Index));

            return View(school);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var school = await _client.GetFromJsonAsync<SchoolClient>($"api/SchoolsRepo/get-school-by-id/{id}");
            return school == null ? NotFound() : View(school);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, SchoolClient school)
        {
            var response = await _client.PutAsJsonAsync($"api/SchoolsRepo/edit-school/{id}", school);
            if (response.IsSuccessStatusCode) return RedirectToAction(nameof(Index));
            return View(school);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var school = await _client.GetFromJsonAsync<SchoolClient>($"api/SchoolsRepo/get-school-by-id/{id}");
            return school == null ? NotFound() : View(school);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var response = await _client.DeleteAsync($"api/SchoolsRepo/delete-school/{id}");
            if (response.IsSuccessStatusCode) return RedirectToAction(nameof(Index));
            return View();
        }
        public async Task<IActionResult> Search(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return RedirectToAction(nameof(Index));
            }

            // This calls your API: [HttpGet("search-by-name")]
            var schools = await _client.GetFromJsonAsync<List<SchoolClient>>($"api/SchoolsRepo/search-by-name?name={name}");

            // We reuse the Index view to show the results
            return View("Index", schools);
        }
    }
}