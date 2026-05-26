using Godot;

public partial class Game : Node2D
{
	int score, livesRemaining, bricksRemaining;
	Ball ball;

	[Export]
	public int level { get; set; } = 0;
	
	public override void _Ready()
	{
		score = 0;
		livesRemaining = 3;
		
		ball = GetNode<Ball>("Ball");
		
		SetUpLevel();
	}

	public override void _Input(InputEvent @event)
	{
		Timer levelCompleteTimer = GetNode<Timer>("LevelCompleteTimer");

		if (@event.IsActionPressed("start"))
		{
			if (levelCompleteTimer.TimeLeft != 0)
			{
				// Skip 'Level Complete' display
				levelCompleteTimer.Stop();
				OnLevelCompleteTimeout();
			}
			else
			{
				ball.Start();
			}
		}
	}


	// ---------- Signals ----------

	void OnBottomBodyEntered(Node2D body)
	{
		Label livesLabel = GetNode<Label>("HUD/LivesLabel");
		AudioStreamPlayer2D ballOut = GetNode<AudioStreamPlayer2D>("BallOutSound");
		Timer ballSpeedUpTimer = GetNode<Timer>("BallSpeedUpTimer");
		Timer graceTimer = GetNode<Timer>("GraceTimer");

		livesRemaining -= 1;
		livesLabel.Text = "Lives " + livesRemaining.ToString();

		ball.Hide();
		ballOut.Play();
		graceTimer.Start();
	}


	void OnGraceTimerTimeout()
	{
		Label gameOverLabel = GetNode<Label>("HUD/GameOverLabel");

		if (livesRemaining > 0)
		{
			ball.Reset();
		}
		else
		{
			gameOverLabel.Show();
		}
	}

	void OnLevelCompleteTimeout()
	{
		AudioStreamPlayer2D levelCompleteSound = GetNode<AudioStreamPlayer2D>("LevelCompleteSound");
		Label levelCompleteLabel = GetNode<Label>("HUD/LevelCompleteLabel");
		
		levelCompleteSound.Stop();
		levelCompleteLabel.Hide();

		SetUpLevel();
	}


	// ---------- Public Util ----------

	public void IncrementScore(int value)
	{
		Label scoreLabel = GetNode<Label>("HUD/ScoreLabel");

		score += level + value;
		scoreLabel.Text = score.ToString();

		bricksRemaining--;

		if (bricksRemaining == 0)
		{
			LevelComplete();
		}
	}


	// ---------- Private Util ----------

	void SetUpLevel()
	{
		// Reset Ball
		ball.Reset();

		// Increment Level Count
		Label levelLabel = GetNode<Label>("HUD/LevelLabel");

		level++;
		levelLabel.Text = "Level " + level.ToString();

		// Gain One Life
		Label livesLabel = GetNode<Label>("HUD/LivesLabel");

		if (livesRemaining < 3)
		{
			livesRemaining++;
			livesLabel.Text = "Lives " + livesRemaining.ToString();
		}

		// Place Bricks
		PackedScene brickScene = GD.Load<PackedScene>("res://scenes/brick.tscn");

		Brick brick;
		ColorRect colorRect;
		for (int layer = 0; layer < 8; layer++)
		{
			for (int xPos = 1; xPos < GetViewportRect().Size.X; xPos += 77)
			{
				brick = brickScene.Instantiate<Brick>();
				colorRect = brick.GetChild<ColorRect>(0);

				brick.Position = new Vector2(xPos, 71 + (27 * layer));
				colorRect.Color = Global.Instance.COLORS[layer];

				brick.Initialize(7 - layer); // Invert so first (top) layer is worth the most
				AddChild(brick);
				bricksRemaining++;
			}
		}
	}

	void LevelComplete()
	{
		AudioStreamPlayer2D levelCompleteSound = GetNode<AudioStreamPlayer2D>("LevelCompleteSound");
		Label levelCompleteLabel = GetNode<Label>("HUD/LevelCompleteLabel");
		Timer levelCompleteTimer = GetNode<Timer>("LevelCompleteTimer");

		ball.Hide();

		levelCompleteSound.Play();
		levelCompleteLabel.Show();
		levelCompleteTimer.Start();
	}
}
