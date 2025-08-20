using CoreSystem.BL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Services.Odoo
{
    public class SuppliersAndCustomersServices
    {
        private readonly SupplierServices _SupplierServices;
        private readonly CustomerService _CustomerService;
        private readonly OdooService _OdooService;
        private readonly OdooAccountsRepository _OdooAccountsRepository;
        public SuppliersAndCustomersServices(SupplierServices supplierServices, CustomerService customerService, OdooService odooService, OdooAccountsRepository odooAccountsRepository)
        {
            _SupplierServices = supplierServices;
            _CustomerService = customerService;
            _OdooService = odooService;
            _OdooAccountsRepository = odooAccountsRepository;
        }

        // ✅ Get or create Supplier
        public async Task<int> GetOrCreateSupplierAsync(string supplierName)
        {


            var existingSupplier = await _SupplierServices.GetByNameAsync(supplierName);
            if (existingSupplier != null)
            {
                return existingSupplier.Id;
            }

            var supplier = new SupplierDTO { Name = supplierName };

            var response = await _SupplierServices.CreateAsync(supplier); // Use the service to create supplier
            if (response > 0)
            {

                return response;
            }
            else
            {
                return 0; // fallback: you may handle it differently
            }
        }

        public async Task SyncCustomersAndSuppliersAsync()
        {
            await _OdooService.EnsureConfiguredAsync();
            if (!await _OdooService.AuthenticateAsync())
                throw new Exception("Authentication to Odoo failed");

            var odooAccount = (await _OdooAccountsRepository.GetAllAsync()).First();
            var existingCustomerOdooIds = _CustomerService.GetAllOdooIds();
            var existingSupplierOdooIds = await _SupplierServices.GetAllOdooIdsAsync();

            var newCustomers = new List<CustomerDTO>();
            var newSuppliers = new List<SupplierDTO>();

            if (odooAccount.SyncCustomers == true)
            {

                var odooCustomers = await _OdooService.CallMethodAsync("res.partner", "search_read", new object[]
               {
                        new object[] { new object[] { "customer_rank", "=", true } },
                        new string[] { "id", "name", "email", "phone" }
               });
                if (odooCustomers.HasValue)
                {
                    foreach (var item in odooCustomers.Value.EnumerateArray())
                    {
                        int odooId = item.GetProperty("id").GetInt32();
                        if (!existingCustomerOdooIds.Contains(odooId))
                        {
                            newCustomers.Add(new CustomerDTO
                            {
                                OdooId = odooId,
                                CustomerNumber = $"{odooId}",
                                CustomerGroupId = 1,
                                BirthDate = null
                            });
                        }
                    }
                }


                foreach (var cust in newCustomers)
                    await _CustomerService.CreateCustomerAsync(cust);

            }

            if (odooAccount.SyncSuppliers == true)
            {

                var odooSuppliers = await _OdooService.CallMethodAsync("res.partner", "search_read", new object[]
               {
                        new object[] { new object[] { "supplier_rank", "=", true } },
                        new string[] { "id", "name", "email", "phone" }
               });
                if (odooSuppliers.HasValue)
                {
                    foreach (var item in odooSuppliers.Value.EnumerateArray())
                    {
                        int odooId = item.GetProperty("id").GetInt32();
                        if (!existingSupplierOdooIds.Contains(odooId))
                        {
                            newSuppliers.Add(new SupplierDTO
                            {
                                OdooId = odooId,
                                Name = item.GetProperty("name").GetString() ?? "",
                                Price = 0,
                                Stock = 0,
                                MinPurchaseQty = 0
                            });
                        }
                    }
                }

                foreach (var supp in newSuppliers)
                    await _SupplierServices.CreateAsync(supp);
            }


        }


        public async Task<int> GetOrCreateKauflandSupplierAsync()
        {
            const string kauflandSupplierName = "Kaufland";

            // 1) Try to find it in your local DB
            var existingSupplier = await _SupplierServices.GetByNameAsync(kauflandSupplierName);
            if (existingSupplier != null)
            {
                return existingSupplier.Id;
            }

            // 2) If not found → create it via API
            var newSupplier = new SupplierDTO
            {
                Name = kauflandSupplierName
            };

            //var content = new StringContent(JsonSerializer.Serialize(newSupplier), Encoding.UTF8, "application/json");
            //var response = await _httpClient.PostAsync("http://localhost:5125/api/OdooSupplier/create", content);
            var response = await _SupplierServices.CreateAsync(newSupplier); // Use the service to create supplier
            if (response > 0)
            {
                //var created = JsonSerializer.Deserialize<SupplierDTO>(await response.Content.ReadAsStringAsync());
                return response;
            }
            else
            {
                //var err = await response.Content.ReadAsStringAsync();
                //throw new Exception("Failed to create Kaufland supplier");
                return 0; // fallback: you may handle it differently
            }
        }
    }
}
