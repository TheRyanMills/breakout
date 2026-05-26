using Godot;
using System;

public partial class Paddle : StaticBody2D
{
	const int PADDLE_SPEED = 500;
	
	float winWidth, minPaddlePosX, maxPaddlePosX;

	[Export]
	public float paddleWidth { get; set; }

	public override void _Ready()
	{
		ColorRect colorRect = GetNode<ColorRect>("ColorRect");

		winWidth = GetViewportRect().Size.X;
		paddleWidth = colorRect.Size.X;

		minPaddlePosX = paddleWidth / 2;
		maxPaddlePosX = winWidth - paddleWidth / 2;
	}

	public override void _Process(double delta)
	{
		// Move to mouse position
		Position = new Vector2(Math.Clamp(GetGlobalMousePosition().X, minPaddlePosX, maxPaddlePosX), 700);
	}
}
