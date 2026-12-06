extends Node2D
@export var animated_sprite_2d: AnimatedSprite2D

@onready var tile_manager = %TileManager

# Called when the node enters the scene tree for the first time.
func _ready() -> void:
	pass # Replace with function body.


func manage_move(delta:float) -> void:
	var y = 0
	var x = 0
	if Input.is_action_just_pressed("Player_Up"):
		animated_sprite_2d.set_animation("Up")
		y = -1
	elif Input.is_action_just_pressed("Player_Down"):
		animated_sprite_2d.set_animation("Down")
		y = 1
	elif Input.is_action_just_pressed("Player_Left"):
		animated_sprite_2d.set_animation("Side")
		animated_sprite_2d.flip_h = true
		x = -1
	elif Input.is_action_just_pressed("Player_Right"):
		animated_sprite_2d.set_animation("Side")
		animated_sprite_2d.flip_h = false
		x = 1
		
	if x == 0 and y == 0 : 
		return
	
	var direction = Vector2(x,y)
	if direction == Vector2(0,0) : 
		return 
	
	var correction_pos = tile_manager.Update(direction)
	if correction_pos == Vector2(0,0) :
		# run animation error
		return
	else :
		# run animation move
		
		position = position + correction_pos

# Called every frame. 'delta' is the elapsed time since the previous frame.
func _process(delta: float) -> void:
	manage_move(delta)	
