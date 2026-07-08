using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace MemoApp.Application.Response
{
    public class GeneralResponses
    {
        [JsonPropertyName("status")]
        public bool Status { get; set; }

        [JsonPropertyName("message")]
        public string? Message { get; set; } = null;

        [JsonPropertyName("data")]
        public object? Data { get; set; } = null;
    }

    public class EformGeneralResponses
    {
        [JsonPropertyName("status")]
        public bool Status { get; set; }

        [JsonPropertyName("message")]
        public string? Message { get; set; } = null;

        [JsonPropertyName("data")]
        public object? Data { get; set; } = null;
    }

    public class GenericResponse<T>
    {
        public GenericResponse()
        {
            this.Data = new List<T>();
        }

        [JsonPropertyName("status")]
        public Boolean? Status { set; get; }

        [JsonPropertyName("message")]
        public string? Message { set; get; }

        [JsonPropertyName("page")]
        public string? Page { set; get; }

        [JsonPropertyName("max-page")]
        public int? MaxPage { set; get; }

        [JsonPropertyName("data-count")]
        public int? DataCount { set; get; }

        [JsonPropertyName("data")]
        public ICollection<T> Data { set; get; }

        public void AddData(T t)
        {
            if (this.Data == null)
            {
                this.Data = new List<T>();
            }

            this.Data.Add(t);
        }
    }
}
