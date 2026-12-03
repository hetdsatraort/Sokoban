using Godot;
using Newtonsoft.Json;
using Sokoban.Classes;
using System;
using System.Collections.Generic;

public partial class LevelData : Node
{
	public static LevelData Instance { get; set; }

	private const string LEVEL_DATA_PATH = "res://Data/LevelData.json";
	// Called when the node enters the scene tree for the first time.

	public Dictionary<string, LevelLayout> LevelDataDict { get; private set; }
	public override void _Ready()
	{
		Instance = this;
		LoadLevelData();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public void LoadLevelData()
	{
		if (!FileAccess.FileExists(LEVEL_DATA_PATH))
		{
			GD.PrintErr("LEVEL_DATA FILE NOT FOUND");
			return;
		}

		var jsonDataString = FileAccess.GetFileAsString(LEVEL_DATA_PATH);

		if (string.IsNullOrEmpty(jsonDataString))
		{
			GD.PrintErr("LEVEL_DATA FILE Empty");
			return;
		}

		LevelDataDict = JsonConvert.DeserializeObject<Dictionary<string, LevelLayout>>(jsonDataString);

		foreach(var layout in LevelDataDict.Values)
		{
			layout.TileLayers.Convert();
		}
		GD.Print("Loaded!");
	}

	public static LevelLayout GetLevelData(string levelName)
	{
		return Instance.LevelDataDict[levelName];
	}
}
