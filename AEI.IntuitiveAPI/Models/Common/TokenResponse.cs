using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace AEI.IntuitiveAPI.Models.Common
{

    public class TokenResponse
    {
        [JsonPropertyName("access_token")]
        public string AccessToken { get; set; }

        [JsonPropertyName("expires_in")]
        public int ExpiresIn { get; set; }

        [JsonPropertyName("token_type")]
        public string TokenType { get; set; }
    }
}
