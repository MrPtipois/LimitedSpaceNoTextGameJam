using Godot;
using System;
using System.Collections;
public partial class TileManager : Node2D
{
	public int screenWidth;
	public int screenHeight;
	public Camera2D cam;
	
	public int levelWidth;
	public int levelHeight;

	public int currentLevel;
	private Godot.Collections.Array tiles;

	private const int tileSize = 16;
	public override void _Ready()
	{
		NextLevel();
	}
	public void NextLevel()
	{
	}

	public Vector2 Update(Vector2 dir)
	{
		Node2D Player = (Node2D)GetNode("Player");
		Vector2 position = Player.Position / tileSize;
		
	}
}
