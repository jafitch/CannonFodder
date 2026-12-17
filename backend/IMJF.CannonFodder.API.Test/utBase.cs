namespace IMJF.CannonFodder.API.Test
{
    class APIProject : WebApplicationFactory<Program>
    {
        protected override IHost CreateHost(IHostBuilder builder)
        {
            // Sharing the extra set up  
            return base.CreateHost(builder);
        }
    }

    [TestClass]
    public abstract class utBase<T> where T : class
    {
        public HttpClient client { get; }
        public Type type;

        public utBase()
        {
            var application = new APIProject();
            client = application.CreateClient();
            client.BaseAddress = new Uri(client.BaseAddress + "api/");
        }

        //[TestMethod]
        public async Task LoadTestAsync<T>(int expected)
        {
            try
            {
                dynamic items;
                Debug.Write($"Testing Load of {typeof(T).Name}: ");
                var response = await client.GetStringAsync(typeof(T).Name);
                items = (JArray)JsonConvert.DeserializeObject(response)!;
                List<T> values = items.ToObject<List<T>>();
                Debug.WriteLine($"{values.Count}");
                Assert.IsTrue(values.Count == expected);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error Loading {typeof(T).Name}: {ex.Message}");
                //throw;
            }
        }
        //private void AttachToken()
        //{
        //    try
        //    {
        //        Dictionary<string, string> item = new Dictionary<string, string>();
        //        item.Add("userid", "bfoote");
        //        item.Add("password", "maple");
        //        string serializedObject = JsonConvert.SerializeObject(item);
        //        var content = new StringContent(serializedObject);
        //        content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");
        //        HttpResponseMessage authResponse = client.PostAsync("user/authenticate", content).Result;

        //        string result = authResponse.Content.ReadAsStringAsync().Result;
        //        Dictionary<string, string> authResults = JsonConvert.DeserializeObject<Dictionary<string, string>>(result)!;

        //        if (HttpStatusCode.BadRequest == authResponse.StatusCode)
        //        {
        //            throw new Exception("Authentication Failed");
        //        }
        //        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authResults["token"]);

        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //}

        //[TestMethod]
        public async Task DeleteTestAsync<T>(Func<T, bool> filter)
        {
            //AttachToken();
            Guid id = await GetId<T>(filter);
            await DeleteByIdTestAsync<T>(id);
        }
        public async Task<Guid> GetId<T>(Func<T, bool> filter)
        {
            var response = await client.GetStringAsync(typeof(T).Name);
            dynamic items = (JArray)JsonConvert.DeserializeObject(response)!;
            List<T> values = items.ToObject<List<T>>();
            T? result = values.FirstOrDefault(filter) ?? values.FirstOrDefault();

            Assert.IsNotNull(result, $"No {typeof(T).Name} rows were returned.");
            return GetEntityId(result!);
        }

        private static Guid GetEntityId<T>(T entity)
        {
            return (Guid)entity!.GetType().GetProperty("Id")!.GetValue(entity, null)!;
        }

        //[TestMethod]
        public async Task<Guid> InsertTestAsync<T>(T item, bool rollback = true)
        {
            //AttachToken();
            string serializedObject = JsonConvert.SerializeObject(item);
            var content = new StringContent(serializedObject);
            content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");
            HttpResponseMessage response = await client.PostAsync(typeof(T).Name + "/" + rollback, content);
            string results = await response.Content.ReadAsStringAsync();
            Assert.IsTrue(response.IsSuccessStatusCode, results);

            Dictionary<string, string> dict = JsonConvert.DeserializeObject<Dictionary<string, string>>(results)!;
            Assert.IsTrue(dict.TryGetValue("id", out string? value) && Guid.TryParse(value, out Guid id) && id != Guid.Empty, results);
            return Guid.Parse(dict["id"]);
        }

        public async Task DeleteByIdTestAsync<T>(Guid id, bool rollback = true)
        {
            HttpResponseMessage response = await client.DeleteAsync(typeof(T).Name + "/" + id + "/" + rollback);
            string result = await response.Content.ReadAsStringAsync();
            Assert.IsTrue(response.IsSuccessStatusCode, result);

            Dictionary<string, string> dict = JsonConvert.DeserializeObject<Dictionary<string, string>>(result)!;
            int resultValue = 0;
            foreach (var kvp in dict)
            {
                int.TryParse(kvp.Value, out resultValue);
            }

            Assert.IsTrue(resultValue > 0, result);
        }

        private static void MergeExistingValues<T>(T existingItem, T updateItem)
        {
            foreach (PropertyInfo property in typeof(T).GetProperties().Where(p => p.CanRead && p.CanWrite))
            {
                if (property.Name == "Id")
                {
                    continue;
                }

                object? updateValue = property.GetValue(updateItem);
                if (IsDefaultValue(updateValue, property.PropertyType))
                {
                    property.SetValue(updateItem, property.GetValue(existingItem));
                }
            }
        }

        private static bool IsDefaultValue(object? value, Type type)
        {
            if (value == null)
            {
                return true;
            }

            Type actualType = Nullable.GetUnderlyingType(type) ?? type;
            if (!actualType.IsValueType)
            {
                return false;
            }

            object defaultValue = Activator.CreateInstance(actualType)!;
            return value.Equals(defaultValue);
        }

        //[TestMethod]
        public async Task UpdateTestAsync<T>(Func<T, bool> filter, T item)
        {
            //AttachToken();
            var response1 = await client.GetStringAsync(typeof(T).Name);
            dynamic items = (JArray)JsonConvert.DeserializeObject(response1)!;
            List<T> values = items.ToObject<List<T>>();
            T? result = values.FirstOrDefault(filter) ?? values.FirstOrDefault();

            Assert.IsNotNull(result, $"No {typeof(T).Name} rows were returned.");

            Guid id = GetEntityId(result!);
            MergeExistingValues(result, item);

            PropertyInfo prop = item!.GetType().GetProperty("Id")!;
            prop.SetValue(item, id, null);

            bool rollback = true;
            string serializedItem = JsonConvert.SerializeObject(item);
            var content = new StringContent(serializedItem);
            content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");
            HttpResponseMessage response = await client.PutAsync(typeof(T).Name + "/" + id + "/" + rollback, content);
            string results = await response.Content.ReadAsStringAsync();
            Assert.IsTrue(response.IsSuccessStatusCode, results);

            int resultValue = 0;
            Dictionary<string, string> dict = JsonConvert.DeserializeObject<Dictionary<string, string>>(results)!;
            foreach (var kvp in dict)
            {
                int.TryParse(kvp.Value, out resultValue);
            }

            Assert.IsTrue(resultValue > 0, results);
        }

        //[TestMethod]
        public async Task LoadByIdTestAsync<T>(Func<T, bool> filter)
        {
            try
            {
                Guid id = await GetId<T>(filter);
                var response = await client.GetStringAsync(typeof(T).Name + "/" + id);
                JToken? items = JsonConvert.DeserializeObject<JToken>(response);
                Assert.IsNotNull(items, $"No payload returned for {typeof(T).Name}/{id}.");

                T item = items!.ToObject<T>()!;
                Assert.IsNotNull(item, $"Payload could not be converted to {typeof(T).Name}.");
                Assert.AreEqual(id, item.GetType().GetProperty("Id")!.GetValue(item, null));
            }
            catch (Exception ex)
            {
                Assert.Fail(ex.Message);
            }

        }

    }
}