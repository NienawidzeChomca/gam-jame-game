using System;
using Godot;

public partial class GameOverScreen : ColorRect
{
    [Export] private Button _restartBtn;
    [Export] private AudioStreamPlayer _blendSound;
    public override void _Ready()
    {
        Visible = false;
        _restartBtn.Pressed += () => 
        {
            GD.Print("restart pressed");
            GetTree().Paused = false;
            GetNode<SceneManager>("/root/SceneManager").ChangeSceneToShop();
        };
    }

    public void ShowGameOver()
    {
        GetTree().Paused = true;
        
        Position = new Vector2(0, -GetViewportRect().Size.Y);
        Visible = true;
        
        Tween tween = CreateTween().SetPauseMode(Tween.TweenPauseMode.Process);
        tween.TweenProperty(this, "position:y", 0f, 0.4f);
        tween.SetEase(Tween.EaseType.OutIn);
        
        SpawnEvilRedRectanglesOfDoom();
        _blendSound.Play();
    }

    public void SpawnEvilRedRectanglesOfDoom()
    {
        Vector2 screen = GetViewportRect().Size;
        Tween tween = CreateTween().SetParallel(true).SetPauseMode(Tween.TweenPauseMode.Process);
        
        for (int i = 0; i < 256; i++)
        {
            ColorRect rect = new ColorRect();
            rect.Color = new Color((float)GD.RandRange(0.7, 1.0), 0, 0, 0.85f);
            rect.Size = new Vector2((float)GD.RandRange(25, 100), (float)GD.RandRange(25, 100));

            rect.PivotOffset = rect.Size / 2f;
            
            rect.Position = new Vector2((float)GD.RandRange(0, screen.X), -rect.Size.Y - (float)GD.RandRange(0, 300));
            rect.MouseFilter = MouseFilterEnum.Ignore;
            AddChild(rect);
            MoveChild(rect,0);

            float fallDuration = (float)GD.RandRange(1.5f, 2.5f);
            float targetRotation = (float)GD.RandRange(-Mathf.Tau, Mathf.Tau);
            float targetY = (float)GD.RandRange(-20f, screen.Y);

            tween.TweenProperty(rect, "position:y", targetY, fallDuration)
                .SetEase(Tween.EaseType.Out);
            tween.TweenProperty(rect, "rotation", targetRotation, fallDuration);
        }
    }
}