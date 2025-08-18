using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.Shared.Extensions
{
    public static class JObjectExtentions
    {
        public static string TryGetString(this JObject obj, string key)
        {
            if (obj == null || key == null) return null;
            return obj.TryGetValue(key, out var token) ? (token.Type == JTokenType.Null ? null : token.ToString()) : null;
        }
    }
}
