using Godot;
using System;

public partial class SceneManager : Node
{
    [Export] private String _ratShopScene = "res://scenes/MagicRat.tscn";
    [Export] private String _worldScene = "res://scenes/world.tscn";
    [Export] private String _restartScene = "res://scenes/world.tscn";

    public  void rRestart()
    {
        
    }

    public void ChangeSceneToShop()
    {
        GetTree().ChangeSceneToFile(_ratShopScene);
    }

    public async void ChangeSceneToWorld()
    {
        GetTree().ChangeSceneToFile(_worldScene);
    }
}

