using Godot;
using System;

public partial class SceneManager : Node
{
    [Export] private String _ratShopScene = "res://scenes/MagicRat.tscn";
    [Export] private String _worldScene = "res://scenes/world.tscn";
    [Export] private String _restartScene = "res://scenes/restart_screen.tscn";

    public  void rRestart()
    {
        
    }

    public void ChangeSceneToMainMenu()
    {
        GetTree().ChangeSceneToFile("res://scenes/main_menu.tscn");
    }

    public void ChangeSceneToShop()
    {
        GetTree().ChangeSceneToFile(_ratShopScene);
    }

    public void ChangeSceneToWorld()
    {
        GetTree().ChangeSceneToFile(_worldScene);
    }

    public void ChangeSceneToRestart()
    {
        GetTree().ChangeSceneToFile(_restartScene);
    }
}

