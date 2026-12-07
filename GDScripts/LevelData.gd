class_name LevelData
extends RefCounted

var startPos: Vector2
var generatorPos: Vector2i
var gearPos: Vector2i
var doorPos: Vector2i
var buttonsCount: int
var isDoorOpen: bool = false
var isEnergyButtonsPressed: bool = true
var isGearActivated: bool = false


func _init(
	p_startPos: Vector2,
	p_generatorPos: Vector2i,
	p_gearPos: Vector2i,
	p_doorPos: Vector2i,
	p_buttonsCount: int
) -> void:

	startPos = p_startPos
	generatorPos = p_generatorPos
	gearPos = p_gearPos
	doorPos = p_doorPos
	buttonsCount = p_buttonsCount
