using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace ShopApplication.BLL.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ServiceResult
    {
        Success,
        NotFound,
        AlreadyExists,
        ValidationError
    }
}
