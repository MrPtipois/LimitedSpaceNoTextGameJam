using Godot;
using System;
using System.Collections;
public partial class TileManager : Node2D
{
	public int screenWidth;
	public int screenHeight;
	
	public int levelWidth;
	public int levelHeight;

	public int currentLevel;
	
	private const int tileSize = 16;
	
	[Export]
	public Node2D Player;
	[Export]
	public Node2D Camera;
	[Export]
	public TileMapLayer tileMapLayer;
	
	public override void _Ready()
	{
		NextLevel();
	}
	public void NextLevel()
	{
	}

	public Vector2 Update(Vector2 dir)
	{
		Vector2 position = Player.Position / tileSize;
		var data = tileMapLayer.GetTileMapDataAsArray();
		return dir * tileSize;
	}
}
