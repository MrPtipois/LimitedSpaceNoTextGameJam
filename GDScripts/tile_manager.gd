extends Node

@export var Gears: Array[Gear]
@export var cables: AudioStreamPlayer2D
@export var salle_pousse: AudioStreamPlayer2D
@export var gearSound: AudioStreamPlayer2D
@export var buttonSound: AudioStreamPlayer2D
@export var Player: Node2D
@export var tileMapLayer: TileMapLayer
@export var Camera: TileMapLayer
@export var Room: Node2D

var levels: Array[LevelData] = [
	LevelData.new(
		Vector2(72, 440), # Start position
		Vector2i(2, 27),  # Generator coord
		Vector2i(6, 31),  # Gear coord
		Vector2i(6, 27),  # Doors coord
		1                 # number of button
	),
	LevelData.new(
		Vector2(310, 456),
		Vector2i(16, 27),
		Vector2i(24, 35),
		Vector2i(20, 31),
		2
	),
	LevelData.new(
		Vector2(120, 72),
		Vector2i(3, 3),
		Vector2i(18, 18),
		Vector2i(18, 4),
		3
	),
	LevelData.new(
		Vector2(490, 120),
		Vector2i(29, 6),
		Vector2i(36, 8),
		Vector2i(29, 12),
		9
	),
	LevelData.new(
		Vector2(824, 184),
		Vector2i(29, 6),
		Vector2i(36, 8),
		Vector2i(29, 12),
		1
	)
]

var index_level: int = 0
var lvl: LevelData
var ButtonCount: int

var enabledWires: Array[Vector2i] = []

const TILE_SIZE: int = 16
const MAX_DIST: int = 1

const LTT_ACTIVATED: int = 0x1
const LTT_WIRE: int = 0x2
const LTT_BUTTON: int = 0x4
const LTT_OUT: int = 0x6
const LTT_LAST_BUTTON: int = 0x7

func load_level() -> void: 
	gearSound.stop()
	lvl = levels[index_level]
	Player.position = lvl.startPos
	Room.position = lvl.startPos
	ButtonCount = lvl.buttonsCount
	Desactivate_Wires()
	
func NextLevel() -> void:
	index_level += 1
	load_level()

func _ready() -> void:
	load_level()

func Update(dir: Vector2) -> Vector2:
#	print("------------------------------")
	var PlayerPosition: Vector2 = Player.position / TILE_SIZE + dir
	var RoomPosition: Vector2 = Room.position / TILE_SIZE
	var dx = RoomPosition.x - PlayerPosition.x
	var dy = RoomPosition.y - PlayerPosition.y
	var move = Vector2(
		-TILE_SIZE if dx > MAX_DIST else TILE_SIZE if dx < -MAX_DIST else 0,
		-TILE_SIZE if dy > MAX_DIST else TILE_SIZE if dy < -MAX_DIST else 0
	)
	# Player actions
	var playerTilePos: Vector2i = Vector2i(tileMapLayer.to_local(PlayerPosition))
	var nextRoomPosCenter: Vector2i = Vector2i(
		tileMapLayer.to_local(RoomPosition + (move * 2 / TILE_SIZE))
	)
	var edgePos: Vector2i = Vector2i(1, 0) if dir.x == 0 else Vector2i(0, 1)
	var nextRoomPos2: Vector2i = nextRoomPosCenter + edgePos
	var nextRoomPos3: Vector2i = nextRoomPosCenter - edgePos
	if ManagePlayerPos(playerTilePos, nextRoomPosCenter, nextRoomPos2, nextRoomPos3):
		Room.position += move
		# Room action
		if move.x != 0 or move.y != 0:
			salle_pousse.play()
			var roomPosition: Vector2 = Room.position / TILE_SIZE
			ManageRoomTile(roomPosition)
	else:
		dir = Vector2.ZERO
	return dir * TILE_SIZE

func ManageRoomTile(roomPos: Vector2) -> void:
	var centralRotateTilePos: Vector2i = Vector2i(tileMapLayer.to_local(roomPos))
	var data = tileMapLayer.get_cell_tile_data(centralRotateTilePos)
	if data != null:
		var tyletype = int(data.get_custom_data("lvl_tile_type"))
		if (tyletype & LTT_WIRE) and not lvl.isDoorOpen:
			RotateTile(centralRotateTilePos, true)
		elif tyletype == LTT_OUT :
			NextLevel()

func ManagePlayerPos( playerTilePos: Vector2i, roomPos1: Vector2i, roomPos2: Vector2i, roomPos3: Vector2i) -> bool:
	# Player tile
	var data = tileMapLayer.get_cell_tile_data(playerTilePos)
	if data != null:
		if data.get_custom_data("collider"):
			return false
		match int(data.get_custom_data("lvl_tile_type")): 
			LTT_BUTTON:
				buttonSound.play()
				tileMapLayer.set_cell(playerTilePos, 0, Vector2i(5, 1))
				ButtonCount -= 1
				if ButtonCount == 0:
					Activate_Wire()
			LTT_LAST_BUTTON :
				if ButtonCount == 1 and lvl.isGearActivated:
					buttonSound.play()
					tileMapLayer.set_cell(playerTilePos, 0, Vector2i(7, 3))
					ButtonCount -= 1
					Activate_Wire()
	# Check room colliders
	var roomData1 = tileMapLayer.get_cell_tile_data(roomPos1)
	if roomData1 != null:
		if roomData1.get_custom_data("collider"):
			return false
	var roomData2 = tileMapLayer.get_cell_tile_data(roomPos2)
	if roomData2 != null:
		if roomData2.get_custom_data("collider"):
			return false
	var roomData3 = tileMapLayer.get_cell_tile_data(roomPos3)
	if roomData3 != null:
		if roomData3.get_custom_data("collider"):
			return false
	# all succes move
	return true

func Activate_Wire() -> void:
	lvl.isGearActivated = false
	gearSound.stop()
	Gears[index_level].enable_gear(false)
	Desactivate_Wires()
	Activate_Wire_rec(lvl.generatorPos + Vector2i(0, 1), lvl.generatorPos)


func Desactivate_Wires() -> void:
	for pos in enabledWires:
		tileMapLayer.set_cell(
			pos,
			0,
			tileMapLayer.get_cell_atlas_coords(pos) + Vector2i(0, -1),
			tileMapLayer.get_cell_alternative_tile(pos)
		)
	enabledWires.clear()

func Lock_Wires() -> void:
	for pos in enabledWires:
		tileMapLayer.set_cell(
			pos,
			0,
			tileMapLayer.get_cell_atlas_coords(pos) + Vector2i(5, -1),
			tileMapLayer.get_cell_alternative_tile(pos)
		)
	enabledWires.clear()


func Activate_Wire_rec(pos: Vector2i, entry: Vector2i) -> void:
	var data = tileMapLayer.get_cell_tile_data(pos)
	if data != null:
		var ID = int(data.get_custom_data("lvl_tile_type"))
		if ID == LTT_WIRE:
			var entry1: Vector2i = data.get_custom_data("Entry1")
			var entry2: Vector2i = data.get_custom_data("Entry2")
			if pos + entry1 == entry or pos + entry2 == entry:
				tileMapLayer.set_cell( pos, 0, tileMapLayer.get_cell_atlas_coords(pos) + Vector2i(0, 1), tileMapLayer.get_cell_alternative_tile(pos) )
				enabledWires.append(pos)
				if entry1 != Vector2i.ZERO:
					Activate_Wire_rec(pos + entry1, pos)
				if entry2 != Vector2i.ZERO:
					Activate_Wire_rec(pos + entry2, pos)
			if pos + entry1 == lvl.gearPos or pos + entry2 == lvl.gearPos:
				lvl.isGearActivated = true
				gearSound.play()
				Gears[index_level].enable_gear(true)
				if ButtonCount == 0:
					cables.play()
					lvl.isDoorOpen = true
					Lock_Wires()
					tileMapLayer.set_cell( lvl.doorPos, 0, Vector2i(4, 5) )

func TileInfo(_pos: Vector2i) -> void:
	pass

func RotateTile(pos: Vector2i, isClockWise: bool) -> void:
	var sourceId = tileMapLayer.get_cell_source_id(pos)
	var atlasCoords = tileMapLayer.get_cell_atlas_coords(pos)
	var alternative = tileMapLayer.get_cell_alternative_tile(pos)
	if atlasCoords.x == 1:
		alternative += 1
		alternative %= 2
	if atlasCoords.x == 2:
		if not isClockWise:
			alternative += 1
		else:
			alternative -= 1
		alternative += 4
		alternative %= 4
	tileMapLayer.set_cell( pos, sourceId, atlasCoords, alternative )
	Activate_Wire()
