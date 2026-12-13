extends CanvasLayer

@export var scroll_container : ScrollContainer
var scroll_accum := 0.0
var scroll_speed_normal : float = 10.0
var scroll_speed_faster : float = 70.0
var current_scroll_speed : float = 0
var max_scroll : float
var bar 
var ended : bool = false

func _ready() -> void:
	max_scroll = scroll_container.get_v_scroll_bar().max_value
	bar = scroll_container.get_v_scroll_bar()
	current_scroll_speed = scroll_speed_normal

func _physics_process(delta: float) -> void:
	scroll_accum += current_scroll_speed * delta
	scroll_container.scroll_vertical = round(scroll_accum)
	if bar.value >= bar.max_value - bar.page and !ended:
		ended = true
		var tween_music : Tween = create_tween()
		tween_music.tween_property($Control/MusicPlayer, "volume_db", -50, 2)
		get_tree().change_scene_to_file("res://scenes/main_menu.tscn")


func _input(event: InputEvent) -> void:
	if Input.is_mouse_button_pressed(MOUSE_BUTTON_LEFT):
		current_scroll_speed = scroll_speed_faster
	else:
		current_scroll_speed = scroll_speed_normal
