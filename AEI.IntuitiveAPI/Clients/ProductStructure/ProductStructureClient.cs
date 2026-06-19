using AEI.IntuitiveAPI.Configuration;
using AEI.IntuitiveAPI.Data;
using AEI.IntuitiveAPI.Models.ProductStructure;
using AEI.IntuitiveAPI.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AEI.IntuitiveAPI.Clients.ProductStructure
{
    public class ProductStructureClient
    {
        private readonly IntuitiveApiSettings _settings;
        private readonly ApiService _apiService;
        private readonly ErpRepository _erpRepository;

        public ProductStructureClient(
            IntuitiveApiSettings settings,
            ApiService apiService,
            ErpRepository erpRepository)
        {
            _settings = settings;
            _apiService = apiService;
            _erpRepository = erpRepository;
        }

        public async Task<List<ProductStructureDetailMembers>> GetProductStructure(string itemId, bool useTest)
        {
            var env = useTest ? _settings.Test : _settings.Prod;

            var response = await _apiService.GetAsync<ProductStructureCreateRequest>(
                env,
                $"ProductStructureHeaders/{itemId}"
            );

            if (response?.Members?.ProductStructures == null)
                return new List<ProductStructureDetailMembers>();

            return response.Members.ProductStructures
                .Select(x => x.Members)
                .ToList();
        }

        public async Task<object> CreateProductStructure(ProductStructureCreateRequest request, bool useTest)
        {
            var env = useTest ? _settings.Test : _settings.Prod;

            return await _apiService.PostAsync<ProductStructureCreateRequest, object>(
                env,
                "ProductStructureHeaders",
                request
            );
        }

        public async Task<bool> BomExistsFromItem(string itemId, bool useTest)
        {
            Console.WriteLine("Checking item: " + itemId);

            var pshRecordId = await _erpRepository.GetBomRecordIdAsync(itemId, useTest);

            if (string.IsNullOrEmpty(pshRecordId))
                return false;

            try
            {
                var env = useTest ? _settings.Test : _settings.Prod;

                var result = await _apiService.GetAsync<object>(
                    env,
                    $"ProductStructureHeaders/{pshRecordId}"
                );

                return result != null;
            }
            catch
            {
                return false;
            }
        }



    }
}

