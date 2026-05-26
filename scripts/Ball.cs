using Godot;
using System;

public partial class Ball : CharacterBody2D
{
	const int START_SPEED = 500;
	const float MAX_X_BOUNCE = 0.7f;

	static Random random;

	int speed;
	Vector2 dir, windowSize;
	bool isSetOnPaddle;

	public override void _Ready()
	{
		windowSize = GetViewportRect().Size;
		random = new Random();
		isSetOnPaddle = true;
	}

	public override void _Process(double delta)
	{
		if (isSetOnPaddle)
		{
			Paddle paddle = GetNode<Paddle>("../Paddle");

			Position = new Vector2(paddle.Position.X, 675);
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		AudioStreamPlayer2D boundaryHit = GetNode<AudioStreamPlayer2D>("../BoundaryHitSound");

		KinematicCollision2D collision = MoveAndCollide(dir * speed * (float)delta);

		// Handle collision
		GodotObject collider;
		if (collision != null)
		{
			collider = collision.GetCollider();
			if (collider is Paddle)
			{
				dir = PaddleBounceDirection(collider as Paddle);
			}
			else
			{
				dir = dir.Bounce(collision.GetNormal());
			}

			if (collider is Brick)
			{
				collider.Free();
			}
			else if (collider is not Paddle)
			{
				boundaryHit.Play();
			}
		}
	}


	// ---------- Signals ----------

	void OnBallSpeedUpTimerTimeout()
	{
		speed += 1;
	}


	// ---------- Public Util ----------

	public void Reset()
	{
		isSetOnPaddle = true;
		Visible = true;
		speed = 0;
	}

	public void Start()
	{ 
		Timer ballSpeedUpTimer = GetNode<Timer>("../BallSpeedUpTimer");
		Game game = GetParent<Game>();

		if (isSetOnPaddle)
		{
			ballSpeedUpTimer.Start();
			speed = START_SPEED + (game.level - 1) * 50;
			dir = RandomStartDirection();
			isSetOnPaddle = false;
		}
	}

	public void Hide()
	{
		Timer ballSpeedUpTimer = GetNode<Timer>("../BallSpeedUpTimer");

		ballSpeedUpTimer.Stop();
		Visible = false;
		speed = 0;
	}


	// ---------- Private Util ----------

	Vector2 PaddleBounceDirection(Paddle paddle)
	{
		float distFromCenter = (Position.X - paddle.Position.X) / (paddle.paddleWidth / 2);

		return new Vector2(distFromCenter * MAX_X_BOUNCE, -dir.Y).Normalized();
	}

	Vector2 RandomStartDirection()
	{
		// Add a little horizontal variance
		float xDir = 0.0f;
		while (Math.Abs(xDir) < 0.025)
		{
			xDir = (float)random.NextDouble() * 0.2f - 0.1f;
		}

		return new Vector2(xDir, -1.0f).Normalized();
	}
}
