using Godot;
using Sokoban.Classes;
using System;

public partial class Level : Node
{
	private const int SOURCE_ID = 0;
	[Export] private Node2D _tileLayers;
	[Export] private TileMapLayer _floorTiles;
	[Export] private TileMapLayer _wallTiless;
	[Export] private TileMapLayer _targetTiless;
	[Export] private TileMapLayer _boxesTiles;
	[Export] private Sprite2D _debug;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		// GD.Print(_tml.GetUsedCells());
		// GD.Print(_tml.GetUsedRect());
		// GD.Print(_tml.GetUsedRect().GetCenter());
		// _tml.SetCell(new Vector2I(3,1), 0, new Vector2I(1,0));
		// // _tml.SetCell()
		// _tml.EraseCell(new Vector2I(2,1));

		SetupLevel();

	}

	private void ClearTiles()
	{
		foreach (var tileLayer in _tileLayers.GetChildren())
		{
			if (tileLayer is TileMapLayer layer)
			{
				layer.Clear();
			}
		}
	}

	private void SetupLevel()
	{
		var levelLayout = LevelData.GetLevelData("1");

		ClearTiles();

		SetLayer(TileLayerType.Floor, _floorTiles, levelLayout);
		SetLayer(TileLayerType.Walls, _wallTiless, levelLayout);
		SetLayer(TileLayerType.Boxes, _boxesTiles, levelLayout);
		SetLayer(TileLayerType.TargetBoxes, _boxesTiles, levelLayout);
		SetLayer(TileLayerType.Targets, _targetTiless, levelLayout);
	}

	private Vector2I GetAtlasCoords(TileLayerType layerType)
	{
		switch (layerType)
		{
			case TileLayerType.Walls:
				return new Vector2I(0, 0);
			case TileLayerType.Floor:
				return new Vector2I(4, 0);
			case TileLayerType.Targets:
				return new Vector2I(3, 0);
			case TileLayerType.TargetBoxes:
				return new Vector2I(2, 0);
			case TileLayerType.Boxes:
				return new Vector2I(1, 0);
			default:
				return new Vector2I(0, 0);
		}
	}

	private void SetLayer(TileLayerType layerType, TileMapLayer tileMapLayer, LevelLayout levelLayout)
	{
		foreach (var tileCoord in levelLayout.TileLayers.GetTilesForLayer(layerType))
		{
			AddTile(layerType, tileCoord, tileMapLayer);
		}
	}

	private void AddTile(TileLayerType layerType, Vector2I tileCoord, TileMapLayer tileMapLayer)
	{
		tileMapLayer.SetCell(tileCoord, SOURCE_ID, GetAtlasCoords(layerType));
	}
}
