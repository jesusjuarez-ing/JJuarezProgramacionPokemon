using System;
using System.Collections.Generic;
using Newtonsoft.Json;

using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace ML
{
    public class Pokemon
    {
        public class PokemonListResponse
        {
            public int Count { get; set; }
            public List<PokemonListItem> Results { get; set; }
        }

        public class PokemonListItem
        {
            public string Name { get; set; }
            public string Url { get; set; }
        }

        public class PokemonDetail
        {
            public int Id { get; set; }
            public string Name { get; set; }

            public string Description { get; set; }
            public Sprites Sprites { get; set; }
        }

        public class Sprites
        {
            [JsonProperty("front_default")]
            public string FrontDefault { get; set; }
        }


        public class PokemonViewModel
        {
            public List<PokemonDetail> Pokemons { get; set; }
            public int CurrentPage { get; set; }
            public int PageSize { get; set; }
            public int TotalCount { get; set; }
            public int[] PageSizeOptions { get; set; }

            public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        }
    }
}

