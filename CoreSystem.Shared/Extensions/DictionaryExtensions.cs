using System;
using System.Collections.Generic;


    public static class DictionaryExtensions
    {
        public static TValue GetValueOrDefault<TKey, TValue>(
            this IDictionary<TKey, TValue> dictionary,
            TKey key,
            TValue defaultValue = default)
        {
            if (dictionary == null) throw new ArgumentNullException(nameof(dictionary));
            if (key == null) throw new ArgumentNullException(nameof(key));

            return dictionary.TryGetValue(key, out var value) ? value : defaultValue;
        }

        public static object GetNestedValue(this IDictionary<string, object> dictionary, string key, int index = 0)
        {
            if (dictionary == null) throw new ArgumentNullException(nameof(dictionary));
            if (key == null) throw new ArgumentNullException(nameof(key));

            if (dictionary.TryGetValue(key, out var value))
            {
                if (value is object[] array && array.Length > index)
                {
                    return array[index];
                }
                return value;
            }
            
            return null;
        }

        public static T ConvertTo<T>(this object value, T defaultValue = default)
        {
            if (value == null || value == DBNull.Value)
                return defaultValue;

            try
            {
                return (T)Convert.ChangeType(value, typeof(T));
            }
            catch
            {
                return defaultValue;
            }
        }
    }

