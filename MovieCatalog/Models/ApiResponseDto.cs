using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace MovieCatalog.Models
{
    internal class ApiResponseDto
    {
        [JsonPropertyName("movie")]
        public MovieDto Movie { get; set; } = new MovieDto();
        [JsonPropertyName("msg")]
        public string Msg { get; set; }
    }
}
