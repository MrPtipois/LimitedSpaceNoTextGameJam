using Godot;
using System;
using System.Collections;
public partial class TileManager : Node
{
	public int screenWidth;
	public int screenHeight;
	public Camera2D cam;

	public int levelWidth;
	public int levelHeight;

	private const int tileSize = 16;
	public override void _Ready()
	{
		
	}
	public Vector2 Update(Vector2 dir)
	{
		Node2D Player = (Node2D)GetNode("Player");
		Vector2 position = Player.Position / tileSize;
		return dir;
	}
}
