using AEI.IntuitiveAPI.Configuration;
using AEI.IntuitiveAPI.Models.Item;
using AEI.IntuitiveAPI.Services;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace AEI.IntuitiveAPI.Clients.Item
{
    public class ItemClient
    {
        private readonly ApiService _apiService;
        private readonly IntuitiveApiSettings _settings;

        public ItemClient(ApiService apiService, IntuitiveApiSettings settings)
        {
            _apiService = apiService;
            _settings = settings;
        }

        public async Task<object> CreateItem(ItemCreateRequest request, bool useTest)
        {
            var env = useTest ? _settings.Test : _settings.Prod;

            return await _apiService.PostAsync<ItemCreateRequest, object>(
                env,
                "item",
                request
            );
        }

        public async Task<object> UpdateItem(ItemUpdateRequest request, bool useTest)
        {
            var env = useTest ? _settings.Test : _settings.Prod;

            var itemId = request.Oid.Replace("Intuitive.Item-", "");

            return await _apiService.PutAsync<ItemUpdateRequest, object>(
                env,
                $"item/{itemId}",
                request
            );
        }

        public async Task<Dictionary<string, object>> GetItem(string itemId, bool useTest)
        {
            var env = useTest ? _settings.Test : _settings.Prod;

            var response = await _apiService.GetAsync<JsonElement>(
                env,
                $"item/{itemId}"
            );

            return response
                .GetProperty("members")
                .Deserialize<Dictionary<string, object>>();
        }
        public async Task<AEI.IntuitiveAPI.Models.Item.Item> GetByPartNumber(string partNumber, bool useTest)
        {
            var env = useTest ? _settings.Test : _settings.Prod;

            return await _apiService.GetAsync<AEI.IntuitiveAPI.Models.Item.Item>(
                env,
                $"item?$filter=partNumber eq '{partNumber}'"
            );
        }

        public async Task<bool> ItemExists(string itemId, bool useTest)
        {
            try
            {
                var item = await GetItem(itemId, useTest);

                return item != null;
            }
            catch
            {
                return false;
            }
        }


    } //class
}//namespace