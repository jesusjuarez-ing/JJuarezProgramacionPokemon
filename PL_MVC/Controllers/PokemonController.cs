using ML;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web;
using System.Web.Mvc;

namespace PL_MVC.Controllers
{
    public class PokemonController : Controller
    {
        

        public readonly string baseUrl = "https://pokeapi.co/api/v2/";
        public readonly int[] pageSizeOptions = new[] { 10, 20, 50, 100 };

        public ActionResult Pokemones(int? page, int? pageSize)
        {
            int currentPage = page ?? 1;
            int currentPageSize = pageSize ?? 10;
            int offset = (currentPage - 1) * currentPageSize;

            List<ML.Pokemon.PokemonDetail> pokemons = new List<ML.Pokemon.PokemonDetail>();
            int totalCount = 0;

            using (HttpClient client = new HttpClient())
            {
                string requestUrl = $"{baseUrl}pokemon?limit={currentPageSize}&offset={offset}";
                HttpResponseMessage response = client.GetAsync(requestUrl).Result;

                if (response.IsSuccessStatusCode)
                {
                    string json = response.Content.ReadAsStringAsync().Result;
                    var listResponse = JsonConvert.DeserializeObject<ML.Pokemon.PokemonListResponse>(json);
                    totalCount = listResponse.Count;

                    foreach (var item in listResponse.Results)
                    {
                        HttpResponseMessage detailResponse = client.GetAsync(item.Url).Result;
                        if (detailResponse.IsSuccessStatusCode)
                        {
                            string detailJson = detailResponse.Content.ReadAsStringAsync().Result;
                            var detail = JsonConvert.DeserializeObject<ML.Pokemon.PokemonDetail>(detailJson);

                            // Ahora obtenemos la descripción desde "pokemon-species"
                            string speciesUrl = $"{baseUrl}pokemon-species/{detail.Id}/";
                            HttpResponseMessage speciesResponse = client.GetAsync(speciesUrl).Result;

                            if (speciesResponse.IsSuccessStatusCode)
                            {
                                string speciesJson = speciesResponse.Content.ReadAsStringAsync().Result;
                                dynamic speciesData = JsonConvert.DeserializeObject(speciesJson);

                                // Busca la descripción en español, si existe
                                var flavorTextEntries = speciesData.flavor_text_entries;
                                foreach (var entry in flavorTextEntries)
                                {
                                    if (entry.language.name == "es") // español
                                    {
                                        detail.Description = ((string)entry.flavor_text).Replace("\n", " ").Replace("\f", " ");
                                        break;
                                    }
                                }

                                // Si no se encuentra en español, usar inglés como fallback
                                if (string.IsNullOrEmpty(detail.Description))
                                {
                                    foreach (var entry in flavorTextEntries)
                                    {
                                        if (entry.language.name == "en")
                                        {
                                            detail.Description = ((string)entry.flavor_text).Replace("\n", " ").Replace("\f", " ");
                                            break;
                                        }
                                    }
                                }
                            }

                            pokemons.Add(detail);
                        }
                    }

                }
            }

            var model = new ML.Pokemon.PokemonViewModel
            {
                Pokemons = pokemons,
                CurrentPage = currentPage,
                PageSize = currentPageSize,
                TotalCount = totalCount,
                PageSizeOptions = pageSizeOptions
            };

            return View(model);
        }

        
    }
}