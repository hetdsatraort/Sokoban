using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Sokoban.Classes
{
    public class LevelLayout
    {
        [JsonProperty("tiles")]
        public TileLayers TileLayers {get; set;}
        
        [JsonProperty("player_start")]
        public TileCoord PlayerCoord {get; set;}
    }
}