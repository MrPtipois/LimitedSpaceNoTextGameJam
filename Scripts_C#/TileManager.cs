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
	private Node Scene; 
	private Godot.Collections.Array<string> levels = [
		//les différentes scenes de niveaux 	
	];
	private Godot.Collections.Array tiles;

	private const int tileSize = 16;
	public override void _Ready()
	{
		NextLevel();
	}
	public void NextLevel()
	{
		Scene = GD.Load<Node>(levels[currentLevel]);
		currentLevel++;
	}

	public void Update()
	{
		Node2D Player = (Node2D)GetNode("Player");
		Vector2 position = Player.Position / tileSize;
		//foreach(Node tile in Scene.get_children())
		{
			// Activer la tile
		}
	}
}
