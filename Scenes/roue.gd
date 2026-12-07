extends Node2D

class_name Gear

@export var animated_sprite_2d: AnimatedSprite2D
func enable_gear(isEnabled: bool) -> void:
	if isEnabled:
		print("mouvement")
		animated_sprite_2d.set_animation("mouvement")
	else:
		print("fixe")
		animated_sprite_2d.set_animation("fixe")
