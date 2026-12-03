using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using Newtonsoft.Json;

namespace Sokoban.Classes
{

    public enum TileLayerType
    {
        Floor,
        Walls,
        Targets,
        TargetBoxes,
        Boxes
    }
    public class TileLayers
    {
        [JsonProperty("Floor")]
        public List<TileCoord> FloorCoords { get; set; }

        [JsonProperty("Walls")]
        public List<TileCoord> WallsCoords { get; set; }

        [JsonProperty("Targets")]
        public List<TileCoord> TargetsCoords { get; set; }

        [JsonProperty("TargetBoxes")]
        public List<TileCoord> TargetBoxesCoords { get; set; }

        [JsonProperty("Boxes")]
        public List<TileCoord> BoxesCoords { get; set; }

        private Dictionary<TileLayerType, List<Vector2I>> _layers = new();

        public List<Vector2I> GetTilesForLayer(TileLayerType l)
        {
            return _layers[l];
        }

        public void Convert()
        {
            _layers = new Dictionary<TileLayerType, List<Vector2I>>
            {
                {TileLayerType.Floor, FloorCoords.Select(tc => tc.ToVector2I()).ToList()},
                {TileLayerType.Walls, WallsCoords.Select(tc => tc.ToVector2I()).ToList()},
                {TileLayerType.Targets, TargetsCoords.Select(tc => tc.ToVector2I()).ToList()},
                {TileLayerType.TargetBoxes, TargetBoxesCoords.Select(tc => tc.ToVector2I()).ToList()},
                {TileLayerType.Boxes, BoxesCoords.Select(tc => tc.ToVector2I()).ToList()},
            };
        }
    }
}