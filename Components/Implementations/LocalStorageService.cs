
using Hanssens.Net;
using Microsoft.Identity.Client.Extensions.Msal;
using Code.Clean.net.RazorPages.Components.Contracts;

namespace Code.Clean.net.RazorPages.Components.Implementations
{
    public class LocalStorageService : ILocalStorageService
    {
        private readonly LocalStorage _storage;

        public LocalStorageService()
        {
            var config = new LocalStorageConfiguration()
            {
                AutoLoad = true,
                AutoSave = true,
                Filename = "Ma.Web"
            };
            _storage = new LocalStorage(config);
        }

        public void ClearStorage(List<string> keys)
        {
            foreach (var key in keys)
            {
                _storage.Remove(key);
            }
        }

        public void SetStorageValue<T>(string key, T value)
        {
            _storage.Store(key, value);
            _storage.Persist();
        }

        public T GetStorageValue<T>(string key)
        {
            return _storage.Get<T>(key);
        }

        public bool Exists(string key)
        {
            return _storage.Exists(key);
        }
    }
}
