using Godot;
using Godot.Collections;
using System;

public partial class Brick : StaticBody2D
{
	// Musical brick break sound experiment
	//readonly Array<float> tonalPitchChange = [
	//		-0.206f, -0.109f, 0.0f, 0.059f, 0.189f, 0.335f, 0.498f, 0.587f
	//	];

	int value;

	public void Initialize(int value)
	{
		this.value = value;
	}

	public override void _ExitTree()
	{
		AudioStreamPlayer2D brickHit = GetNode<AudioStreamPlayer2D>("../BrickHitSound");
		Game game = GetNode<Game>("..");

		Random rand = new Random();
        brickHit.PitchScale = 0.8f + (0.05f * value) + ((float)rand.NextDouble() - 0.5f) * 0.1f;
        //brickHit.PitchScale = 1.0f + tonalPitchChange[value];

        brickHit.Play();
		game.IncrementScore(value);
	}
}
