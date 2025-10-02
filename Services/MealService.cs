using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using RecipeFinderApp1.Models;

namespace RecipeFinderApp1.Services
{
	public class MealService
	{
		private readonly HttpClient _httpClient;
		private readonly ILogger<MealService> _logger;

		public MealService(HttpClient httpClient, ILogger<MealService> logger)
		{
			_httpClient = httpClient;
			_logger = logger;

			// Ensure the base URL is set to the MealDB API
			if (_httpClient.BaseAddress == null)
			{
				_httpClient.BaseAddress = new Uri("https://www.themealdb.com/api/json/v1/1/");
			}
		}

		public async Task<List<Meal>> SearchMeals(string keyword)
		{
			try
			{
				var resp = await _httpClient.GetAsync($"search.php?s={Uri.EscapeDataString(keyword)}");
				resp.EnsureSuccessStatusCode();

				var content = await resp.Content.ReadAsStringAsync();
				var data = JsonConvert.DeserializeObject<MealResponse>(content);
				return data?.Meals ?? new List<Meal>();
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error searching meals for keyword: {Keyword}", keyword);
				return new List<Meal>();
			}
		}

		public async Task<Meal> GetMealById(string id)
		{
			try
			{
				var resp = await _httpClient.GetAsync($"lookup.php?i={Uri.EscapeDataString(id)}");
				resp.EnsureSuccessStatusCode();

				var content = await resp.Content.ReadAsStringAsync();
				var data = JsonConvert.DeserializeObject<MealResponse>(content);
				return data?.Meals?.Count > 0 ? data.Meals[0] : null;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error fetching meal by id: {Id}", id);
				return null;
			}
		}

		public async Task<Meal> GetRandomMeal()
		{
			try
			{
				var resp = await _httpClient.GetAsync("random.php");
				resp.EnsureSuccessStatusCode();

				var content = await resp.Content.ReadAsStringAsync();
				var data = JsonConvert.DeserializeObject<MealResponse>(content);
				return data?.Meals?.Count > 0 ? data.Meals[0] : null;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error getting random meal");
				return null;
			}
		}
	}
}
