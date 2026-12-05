using Godot;
using System;
using System.Collections;

public partial class TileManager : Node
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
	public const int maxDist = 1;
	/*private enum lvlTileType = {
		1 : "activated",
		2 : "wire",
		4 : "button",
	};*/
	public override void _Ready()
	{
		
	}
	public Vector2 Update(Vector2 dir)
	{
		Vector2 PlayerPosition = Player.Position / tileSize + dir;
		Vector2 CameraPosition = Camera.Position / tileSize;
		var dx = CameraPosition.X - PlayerPosition.X;
		var dy = CameraPosition.Y - PlayerPosition.Y;
		Vector2 move = new Vector2(
			dx > maxDist ? -tileSize : dx < -maxDist ? tileSize : 0,
			dy > maxDist + 1 ? -tileSize : dy < -maxDist ? tileSize : 0
		);
		Camera.Position += move;
		Vector2I tilePos = (Vector2I)(tileMapLayer.ToLocal(PlayerPosition));
		var data = tileMapLayer.GetCellTileData(tilePos);
		if (data != null)
		{
			GD.Print(data.GetCustomData("lvl_tile_type"));	
			//if (data.GetCustomData("lvl_tile_type") == 4)
			{
				//Activate()
			}
		}
		return dir * tileSize;
	}
}
