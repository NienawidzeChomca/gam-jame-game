extends CanvasLayer

func _ready() -> void:
	pass # Replace with function body.

func _on_play_pressed() -> void:
	get_tree().change_scene_to_file("res://scenes/main.tscn")


func _on_options_pressed() -> void:
	$CenterContainer/Buttons.visible = false
	$CenterContainer/Settings.visible = true
	
func _on_controls_pressed() -> void:
	$CenterContainer/Buttons.visible = false
	$CenterContainer/Controls.visible = true

func _on_credits_pressed() -> void:
	$CenterContainer/Buttons.visible = false
	$CenterContainer/Credits.visible = true
	
func _on_exit_pressed() -> void:
	get_tree().quit()

func _on_back_pressed() -> void:
	$CenterContainer/Buttons.visible = true
	$CenterContainer/Settings.visible = false
	$CenterContainer/Controls.visible = false
	$CenterContainer/Credits.visible = false
