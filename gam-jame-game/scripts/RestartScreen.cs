using Godot;
using System;

public partial class RestartScreen : CanvasLayer
{
    [Export] private TextureButton _RestartButton {get; set; }
    [Export] private Label _label {get; set; }
    [Export] public bool loseScreen = true;

    public override void _Ready()
    {
        if (_RestartButton != null)
        {
            _RestartButton.Pressed += Restart;
        }

        if (loseScreen)
        {
            _label.Text = "YOU LOSE";
            _label.SelfModulate = Color.FromHtml("#b13e53");
        } else
        {
            _label.Text = "YOU WIN!!!";
            _label.SelfModulate = Color.FromHtml("#a7f070");
        }
    }

    private async void Restart()
    {
        GetNode<SceneManager>("/root/SceneManager").ChangeSceneToShop();
    }

}
