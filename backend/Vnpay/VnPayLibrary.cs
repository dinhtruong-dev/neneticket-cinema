using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace neneticket_backend.Services.Implementations
{
    public class VnPayComparer : IComparer<string>
    {
        public int Compare(string x, string y)
        {
            return string.Compare(x, y, StringComparison.Ordinal);
        }
    }

    public class VnPayLibrary
    {
        private readonly SortedList<string, string> _requestData =
            new SortedList<string, string>(new VnPayComparer());

        private readonly SortedList<string, string> _responseData =
            new SortedList<string, string>(new VnPayComparer());

        public string LastRawData { get; private set; } = string.Empty;
        public string LastSecureHash { get; private set; } = string.Empty;

        public void AddRequestData(string key, string value)
        {
            if (!string.IsNullOrEmpty(value))
                _requestData[key] = value;
        }

        public string CreateRequestUrl(string baseUrl, string hashSecret)
        {
            var query = new StringBuilder();

            foreach (var kv in _requestData)
            {
                if (!string.IsNullOrEmpty(kv.Value))
                {
                    query.Append(Uri.EscapeDataString(kv.Key) + "=" + Uri.EscapeDataString(kv.Value) + "&");
                }
            }

            string queryString = query.ToString().TrimEnd('&');
            string secureHash = HmacSHA512(hashSecret, queryString);

            LastRawData = queryString;
            LastSecureHash = secureHash;

            return $"{baseUrl}?{queryString}&vnp_SecureHash={secureHash}";
        }

        public void AddResponseData(string key, string value)
        {
            if (!string.IsNullOrEmpty(value))
                _responseData[key] = value;
        }

        public bool ValidateSignature(string inputHash, string secretKey)
        {
            var hashData = new StringBuilder();

            foreach (var kv in _responseData)
            {
                if (kv.Key != "vnp_SecureHash" && kv.Key != "vnp_SecureHashType")
                {
                    hashData.Append(kv.Key + "=" + kv.Value + "&");
                }
            }

            string rawData = hashData.ToString().TrimEnd('&');
            string myHash = HmacSHA512(secretKey, rawData);

            LastRawData = rawData;
            LastSecureHash = myHash;


            return myHash.Equals(inputHash, StringComparison.OrdinalIgnoreCase);
        }

        private string HmacSHA512(string key, string inputData)
        {
            var hash = new StringBuilder();

            using (var hmac = new HMACSHA512(Encoding.UTF8.GetBytes(key)))
            {
                var bytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(inputData));
                foreach (var b in bytes)
                {
                    hash.Append(b.ToString("x2"));
                }
            }

            return hash.ToString();
        }
    }
}