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
			
			if (data.GetCustomData("lvl_tile_type").AsInt32() == 4)
			{
				Activate_Wire(tilePos + new Vector2I(1, 0));
				GD.Print(data.GetCustomData("lvl_tile_type"));	
			}
			if (data.GetCustomData("lvl_tile_type").AsInt32() == 2)
			{
				RotateTile(tilePos, true);
				GD.Print(data.GetCustomData("lvl_tile_type"));	
			}
		}
		return dir * tileSize;
	}

	public void Activate_Wire(Vector2I pos)
	{
		GD.Print("Activating wires");
		var data = tileMapLayer.GetCellTileData(pos);
		if (data != null)
		{
			var ID = data.GetCustomData("lvl_tile_type");
			if(ID.AsInt32() == 2)
			{
				tileMapLayer.SetCell(pos, 0, new Vector2I(1, 1));
				Activate_Wire(pos + new Vector2I(1, 0));
			}
		}		
	}
	
	//
	//public void RotateTile(Vector2I pos, bool isClockWise)
	//{
		//GD.Print("rotate");
		//var data = tileMapLayer.GetCellTileData(pos);
		//var flip_h = data.GetFlipH();
		//var flip_v = data.GetFlipV();
		//
		//int piDiv2 = 0;
		//if(!flip_h && !flip_v) piDiv2 = 0; // 0 counterClockWise 
		//if(!flip_h && flip_v) piDiv2 = 1; // 90 counterClockWise 
		//if(flip_h && flip_v) piDiv2 = 2; // 180 counterClockWise 
		//if(flip_h && !flip_v) piDiv2 = 3; // 270 counterClockWise 
			//
		//if(isClockWise)
			//piDiv2 -= 1;
		//else
			//piDiv2 += 1;
		//
		//piDiv2 = piDiv2 % 4;
		//
		//switch(piDiv2)
		//{
			//case 0: { data.SetFlipH(false); data.SetFlipV(false); GD.Print("rotate to 0");} break;
			//case 1: { data.SetFlipH(false); data.SetFlipV(true); GD.Print("rotate to 90");} break;
			//case 2: { data.SetFlipH(true); data.SetFlipV(true); GD.Print("rotate to 180");} break;
			//case 3: { data.SetFlipH(true); data.SetFlipV(false); GD.Print("rotate to 270");} break;
		//}
	//}
}
