using Godot;

namespace OneNight;

public partial class Player : CharacterBody2D
{
	[Export] public float MaxSpeed = 140.0f;
	[Export] public float Acceleration = 900.0f;
	[Export] public float Friction = 1100.0f;

	public override void _PhysicsProcess(double delta)
	{
		float dt = (float) delta;
		Vector2 inputDir = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");

		if (inputDir != Vector2.Zero)
		{
			Velocity = Velocity.MoveToward(inputDir * MaxSpeed, Acceleration * dt);
		}
		else
		{
			Velocity = Velocity.MoveToward(Vector2.Zero, Friction * dt);
		}

		MoveAndSlide();
	}

}
