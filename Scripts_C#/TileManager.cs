using Godot;
using System;
using System.Collections;

public partial class TileManager : Node2D
{
	private Node2D Player;
	public int screenWidth;
	public int screenHeight;
	public Camera2D cam;

	public int levelWidth;
	public int levelHeight;

	private const int tile_size = 16;
	
	public override void _Ready()
	{
		Player = get_tree().get_children("Player");
	}

	public void Update()
	{
	}
}
