extends Control

func _on_resume_pressed() -> void:
	get_tree().paused = false

func _on_options_pressed() -> void:
	$CenterContainer/Buttons.visible = false
	$CenterContainer/Settings.visible = true
	
func _on_controls_pressed() -> void:
	$CenterContainer/Buttons.visible = false
	$CenterContainer/Controls.visible = true

func _on_quit_pressed() -> void:
	get_tree().change_scene_to_file("res://scenes/main_menu.tscn")


func _on_back_pressed() -> void:
	$CenterContainer/Buttons.visible = true
	$CenterContainer/Credits.visible = false
	$CenterContainer/Controls.visible = false
