using System.Collections.Generic;
using System.Text.Json;
using TodoWithSRPAndDIP.Models;

namespace TodoWithSRPAndDIP.Services
{
    public class SessionManagerSevice : ISessionManagerService
    {
        public void Add(string key, object obj, HttpContext context)
        {
            string chaine = JsonSerializer.Serialize(obj);
            context.Session.SetString(key, chaine);
        }


        public T Get<T>(string key, HttpContext context)
        {
            return JsonSerializer.Deserialize<T>(context.Session.GetString(key) ?? "[]") ;
        }
    }
}
