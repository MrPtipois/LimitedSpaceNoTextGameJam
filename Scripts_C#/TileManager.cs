using Godot;
using System;
using System.Collections;

public partial class TileManager : Node
{
	public Godot.Collections.Array<Vector2> startPos = 
	[
		new Vector2(72, 440),
		new Vector2(310, 456),
		new Vector2(120, 72),
		new Vector2(490, 120),
		new Vector2(824, 184)
	];
	public Godot.Collections.Array<Vector2I> GeneratorsPos = 
	[
		new Vector2I(2, 27),
		new Vector2I(16, 27),
		new Vector2I(3, 3),
		new Vector2I(29, 6),
		new Vector2I(29, 6)
	];
	public Godot.Collections.Array<Vector2I> GearsPos = 
	[
		new Vector2I(6, 31),
		new Vector2I(24, 35),
		new Vector2I(18, 18),
		new Vector2I(36, 8),
		new Vector2I(36, 8)
	];
	public Godot.Collections.Array<Vector2I> DoorsPos = 
	[
		new Vector2I(6, 27),
		new Vector2I(20, 31),
		new Vector2I(18, 4),
		new Vector2I(29, 12),
		new Vector2I(29, 12)
	];
	public Godot.Collections.Array<int> ButtonsCount =
	[
		1,
		2,
		3,
		9,
		1
	];
	[Export]
	Godot.Collections.Array<Node2D> Gears;
	[Export]
	public AudioStreamPlayer2D cables;
	[Export]
	public AudioStreamPlayer2D salle_pousse;
	[Export]
	public AudioStreamPlayer2D gearSound;
	[Export]
	public AudioStreamPlayer2D buttonSound;
	public Vector2I generatorPos;
	public Vector2I GearPos;
	public Vector2I DoorPos;
	public Node2D Gear;
	public int ButtonCount;
	public bool isDoorOpen = false;
	public bool isEnergyButtonsPressed = true;
	public bool isGearActivated = false;
	
	public int level = 0;
	
	public Godot.Collections.Array enabledWires = [];
	private const int tileSize = 16;
	
	[Export]
	public Node2D Player;
	[Export]
	public Node2D Camera;
	[Export]
	public TileMapLayer tileMapLayer;
	public const int maxDist = 1;

	public override void _Ready()
	{
		NextLevel();
	}
	public void NextLevel()
	{
		gearSound.Stop();
		Player.Position = startPos[level];
		Camera.Position = startPos[level];
		isDoorOpen = false;
		isGearActivated = false;
		generatorPos = GeneratorsPos[level];
		GearPos = GearsPos[level];
		DoorPos = DoorsPos[level];
		Gear = Gears[level];
		ButtonCount = ButtonsCount[level];
		Activate_Wire();
		level++;
	}
	
	private const int LTT_Activated = 0x1;
	private const int LTT_Wire = 0x2;
	private const int LTT_Button = 0x4;
	

	public Vector2 Update(Vector2 dir)
	{
		GD.Print("------------------------------");
		Vector2 PlayerPosition = Player.Position / tileSize + dir;
		Vector2 CameraPosition = Camera.Position / tileSize;
		
		var dx = CameraPosition.X - PlayerPosition.X;
		var dy = CameraPosition.Y - PlayerPosition.Y;
	
		Vector2 move = new Vector2(
			dx > maxDist ? -tileSize : dx < -maxDist ? tileSize : 0,
			dy > maxDist ? -tileSize : dy < -maxDist ? tileSize : 0
		);
		// player actions
		Vector2I playerTilePos = (Vector2I)(tileMapLayer.ToLocal(PlayerPosition));
		GD.Print("PlayerPosition ", PlayerPosition); 
		GD.Print("playerTilePos ", playerTilePos);
		GD.Print("Camera.Position ", CameraPosition);
		Vector2I nextRoomPosCenter = (Vector2I)(tileMapLayer.ToLocal(CameraPosition + (move * 2/tileSize)));
		Vector2I edgePos = (dir.X == 0 ? new Vector2I(1,0) : new Vector2I(0,1));
		Vector2I nextRoomPos2 = nextRoomPosCenter + edgePos;
		Vector2I nextRoomPos3 = nextRoomPosCenter - edgePos;
		
		if(ManagePlayerPos(playerTilePos, nextRoomPosCenter, nextRoomPos2, nextRoomPos3))
		{
			Camera.Position += move;

			// room action
			if(move.X != 0 || move.Y != 0)
			{
				salle_pousse.Play();
				Vector2 roomPosition = Camera.Position / tileSize;
				ManageRoomTile(roomPosition);
			}
		}
		else
		{
			dir = Vector2.Zero;
		}
		
		return dir * tileSize;
	}
	
	public void ManageRoomTile(Vector2 roomPos)
	{
		Vector2I centralRotateTilePos = (Vector2I)(tileMapLayer.ToLocal(roomPos));
		var data = tileMapLayer.GetCellTileData(centralRotateTilePos);
		if (data != null)
		{
			if ((data.GetCustomData("lvl_tile_type").AsInt32() & LTT_Wire) != 0 && !isDoorOpen)
			{
				RotateTile(centralRotateTilePos, true);
			} 
		}
	}
	
	public bool ManagePlayerPos(Vector2I playerTilePos, Vector2I roomPos1, Vector2I roomPos2 ,Vector2I roomPos3)
	{
		{
			var data = tileMapLayer.GetCellTileData(playerTilePos);
			if (data != null)
			{
				if (data.GetCustomData("collider").AsBool())
				{
					return false;
				}
				//GD.Print("lvl_tile_type: ", data.GetCustomData("lvl_tile_type").AsInt32());
				if (data.GetCustomData("lvl_tile_type").AsInt32() == 4)
				{
					buttonSound.Play();
					tileMapLayer.SetCell(playerTilePos, 0, new Vector2I(5, 1));
					ButtonCount--;
					if (ButtonCount == 0)
					{
						Activate_Wire();
					}
					if(isGearActivated)
						isEnergyButtonsPressed = true;
				} 
				else if (data.GetCustomData("lvl_tile_type").AsInt32() == 6)
				{
					NextLevel();
				}
				else if (data.GetCustomData("lvl_tile_type").AsInt32() == 7 && ButtonCount == 1 && isGearActivated)
				{
					buttonSound.Play();
					tileMapLayer.SetCell(playerTilePos, 0, new Vector2I(7, 3));
					ButtonCount--;
					Activate_Wire();
					if(isGearActivated)
						isEnergyButtonsPressed = true;
				} 
			}
		}
		
		// check collider room
		{
			var data = tileMapLayer.GetCellTileData(roomPos1);
			GD.Print("roomPos1 ", roomPos1);
			if (data != null )
			{
				GD.Print("roomPos1 data ", data.GetCustomData("collider").AsBool());
				if(data.GetCustomData("collider").AsBool())
					return false;
			}
		}
		{
			var data = tileMapLayer.GetCellTileData(roomPos2);
			GD.Print("roomPos2 ", roomPos2);
			if (data != null )
			{
				GD.Print("roomPos2 data ", data.GetCustomData("collider").AsBool());
				if(data.GetCustomData("collider").AsBool())
					return false;
			}
		}
		{
			var data = tileMapLayer.GetCellTileData(roomPos3);
			GD.Print("roomPos3 ", roomPos3);
			if (data != null )
			{
				GD.Print("roomPos3 data ", data.GetCustomData("collider").AsBool());
				if(data.GetCustomData("collider").AsBool())
					return false;
			}
		}
		return true;
	}
	
	public void Activate_Wire()
	{
		if(!isEnergyButtonsPressed)
			return;
		isGearActivated = false;
		gearSound.Stop();
		Gear.Call("enable_gear", isGearActivated);
		Desactivate_Wires();
		Activate_Wire_rec(generatorPos + new Vector2I(0, 1), generatorPos);
	}
	
	public void Desactivate_Wires()
	{
		foreach(Vector2I pos in enabledWires)
		{
			tileMapLayer.SetCell(pos, 0, tileMapLayer.GetCellAtlasCoords(pos) + new Vector2I(0, -1), tileMapLayer.GetCellAlternativeTile(pos));
		}
		enabledWires = [];
	}
	public void Lock_Wires()
	{
		foreach(Vector2I pos in enabledWires)
		{
			tileMapLayer.SetCell(pos, 0, tileMapLayer.GetCellAtlasCoords(pos) + new Vector2I(5, -1), tileMapLayer.GetCellAlternativeTile(pos));
		}
		enabledWires = [];
	}
	
	public void Activate_Wire_rec(Vector2I pos, Vector2I entry)
	{
		var data = tileMapLayer.GetCellTileData(pos);
		if (data != null)
		{
			var ID = data.GetCustomData("lvl_tile_type");
			if (ID.AsInt32() == 2)
			{
				Vector2I entry1 = data.GetCustomData("Entry1").AsVector2I();
				Vector2I entry2 = data.GetCustomData("Entry2").AsVector2I();

				if (pos + entry1 == entry || pos + entry2 == entry)
				{
					tileMapLayer.SetCell(pos, 0, tileMapLayer.GetCellAtlasCoords(pos) + new Vector2I(0, 1), tileMapLayer.GetCellAlternativeTile(pos));
					enabledWires += [pos];
					if (entry1 != Vector2I.Zero) Activate_Wire_rec(pos + entry1, pos);
					if (entry2 != Vector2I.Zero) Activate_Wire_rec(pos + entry2, pos);
				}
				if ((pos + entry1 == GearPos || pos + entry2 == GearPos))
				{
					isGearActivated = true;
					gearSound.Play();
					Gear.Call("enable_gear", isGearActivated);
					if (ButtonCount == 0)
					{	
						cables.Play();
						isDoorOpen = true;
						Lock_Wires();
						tileMapLayer.SetCell(DoorPos, 0, new Vector2I(4, 5));
					}
				}
			}
		}
	}
	
	public void TileInfo(Vector2I pos)
	{
		int sourceId = tileMapLayer.GetCellSourceId(pos);
		Vector2I atlasCoords = tileMapLayer.GetCellAtlasCoords(pos);
		int alternative = tileMapLayer.GetCellAlternativeTile(pos);
	}
	
	public void RotateTile(Vector2I pos, bool isClockWise)
	{
		int sourceId = tileMapLayer.GetCellSourceId(pos);
		Vector2I atlasCoords = tileMapLayer.GetCellAtlasCoords(pos);
		int alternative = tileMapLayer.GetCellAlternativeTile(pos);
		//GD.Print("alternative before ", alternative);
		if(atlasCoords.X == 1)
		{
			alternative += 1;
			alternative %= 2;
		}
		if(atlasCoords.X == 2)
		{
			if(!isClockWise)
				alternative += 1;
			else
				alternative -= 1;
			alternative += 4;
			alternative %= 4;
		}
		//GD.Print("alternative after ", alternative);
		tileMapLayer.SetCell(pos, sourceId, atlasCoords, alternative);
		Activate_Wire();
	}
}
