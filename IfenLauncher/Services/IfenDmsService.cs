using IfenLauncher.GameLoader;
using IfenLauncher.Model;
using IfenLauncher.SoftwareInfoTransfer;
using IfenLauncher.Services; // <-- Add this for AppSettings
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace IfenLauncher.Services
{
    internal class IfenDmsService
    {
        private static IfenDmsService _instance;
        private static readonly object _lock = new object();

        private ApiClient _dmsApiClient;
        private string _secret = "sharifulislammubin";
        private string _guid;

        // Private constructor to enforce singleton
        public IfenDmsService()
        {
            //_dmsApiClient = new ApiClient("http://localhost:7077/api", _secret);
            _dmsApiClient = new ApiClient("https://ifen-findmydevice.com/api", _secret);
            _guid = AppSettings.Guid;
            if (string.IsNullOrEmpty(_guid))
            {
                _guid = Guid.NewGuid().ToString();
                AppSettings.Guid = _guid;
            }
        }

        public static IfenDmsService Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new IfenDmsService();
                        }
                    }
                }
                return _instance;
            }
        }

        public void fetchIfenLauncherLinks()
        {
            Action<List<IfenLink>> callback = OnFetchIfenLauncherLinks;
            _dmsApiClient.get("/cms/ifen-launcher-links", callback, null);
        }

        private void OnFetchIfenLauncherLinks(List<IfenLink> ifenLinks)
        {
            if (ifenLinks != null && ifenLinks.Count > 0)
            {
                AppSettings.IfenLinksJson = JsonConvert.SerializeObject(ifenLinks);
            }
        }

        public void fetchSoftwareDataCollection(Action<DataCollection> callback)
        {
            _dmsApiClient.get("/cms/software-data-collection", callback, null);
        }

        public void sendCustomerFormData(string name, string email, string serial_number, Action<object> callback)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add("guid", _guid);
            data.Add("name", name);
            data.Add("email", email);
            data.Add("serial_number", serial_number);
            _dmsApiClient.post<object, object>("/webhook/computer-form-submit", data, callback, null);

            AppSettings.CustomerName = name;
            AppSettings.CustomerEmail = email;
            AppSettings.DeviceSn = serial_number;
        }

        public void autoSendCustomerFormData(Action<object> callback)
        {
            string name = AppSettings.CustomerName;
            string email = AppSettings.CustomerEmail;
            string serial_number = AppSettings.DeviceSn;
            if (!string.IsNullOrEmpty(email))
            {
                sendCustomerFormData(name, email, serial_number, callback);
            }
        }

        public void sendRegistryData(List<SoftwareInfo> items, Action<object> callback)
        {
            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add("guid", _guid);
            data.Add("items", items);
            data.Add("type", "registry");
            _dmsApiClient.post<object, object>("/webhook/software-processing", data, callback, null);
        }

        public void sendLauncherJsonData(List<LauncherJson> items, Action<object> callback)
        {
            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add("guid", _guid);
            data.Add("items", items);
            data.Add("type", "launcher-json");
            _dmsApiClient.post<object, object>("/webhook/software-processing", data, callback, null);
        }

        public void sendWin32Data(Dictionary<string, object> data, Action<object> callback)
        {
            data.Add("guid", _guid);
            _dmsApiClient.post<object, object>("/webhook/computer-win32", data, callback, null);
        }

        public void sendFeedback(string comment)
        {
            Dictionary<string, string> body = new Dictionary<string, string>();
            body.Add("guid", _guid);
            body.Add("source", "ifen-neuroscience");
            body.Add("comment", comment);
            body.Add("name", AppSettings.CustomerName);
            body.Add("email", AppSettings.CustomerEmail);
            _dmsApiClient.post<object, object>("/feedback", body, null, null);
        }
    }
}