using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.InflationRate
{
    /// <summary>
    /// Query options for the Inflation Rate API
    /// </summary>
    public class InflationRateQueryOptions
    {
        /// <summary>
        /// ISO 2-letter or 3-letter country code (e.g., US, USA, GB, JP, DE, BR) or the English country name (e.g., Germany). UK is accepted for GB
        /// </summary>
        [JsonProperty("country")]
        public string Country { get; set; }

        /// <summary>
        /// The year to retrieve data for. Defaults to the most recent year with published data for that country (usually one to two years behind).
        /// </summary>
        [JsonProperty("year")]
        public int? Year { get; set; }

        /// <summary>
        /// Include the previous year's rate, the change from it, and the 5-year average, high, low and CPI rise
        /// </summary>
        [JsonProperty("changes")]
        public bool? Changes { get; set; }
    }
}
