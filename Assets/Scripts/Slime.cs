using Godot;
using Godot.Collections;
using System;
using System.IO;

public partial class Slime : CharacterBody2D
{
	private float _speed = 10.0f;
	private int _direction = 1;
	private float _gravityDivisor = 3.0f;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;
		Vector2 rayOriginLeft = GlobalPosition + new Vector2(-6, -3);
		Vector2 rayOriginRight = GlobalPosition + new Vector2(6, -3);
		Vector2 rayTargetLeft = GlobalPosition + new Vector2(-8, 2);
		Vector2 rayTargetRight = GlobalPosition + new Vector2(8, 2);

		var spaceState = GetWorld2D().DirectSpaceState;
		var queryLeft = PhysicsRayQueryParameters2D.Create(rayOriginLeft, rayTargetLeft);
		var queryRight = PhysicsRayQueryParameters2D.Create(rayOriginRight, rayTargetRight);
		queryLeft.CollideWithAreas = true;
		queryRight.CollideWithAreas = true;
		queryLeft.CollisionMask = 0b00000000_00000000_00000011_00000010;
		queryRight.CollisionMask = 0b00000000_00000000_00000011_00000010;

		Dictionary resultLeft = spaceState.IntersectRay(queryLeft);
		Dictionary resultRight = spaceState.IntersectRay(queryRight);

		if (resultLeft.Count == 0)
		{
			// Edge to the left, move right
			_direction = 1;
		}
		else
		{
			Vector2 intersectPositionLeft = (Vector2)resultLeft["position"];
			if (intersectPositionLeft.Y != Math.Round(GlobalPosition.Y))
			{
				// Collidable object to the left, move right
				_direction = 1;
			}
		}

		if (resultRight.Count == 0)
		{
			// Edge to the right, move left
			_direction = -1;
		}
		else
		{
			Vector2 intersectPositionRight = (Vector2)resultRight["position"];
			if (intersectPositionRight.Y != Math.Round(GlobalPosition.Y))
			{
				// Collidable object to the right, move left
				_direction = -1;
			}
		}

		if (!IsOnFloor())
		{
			velocity += GetGravity() * (float)delta / _gravityDivisor;
		}
		velocity.X = _speed * _direction;

		Velocity = velocity;

		MoveAndSlide();
	}
}
