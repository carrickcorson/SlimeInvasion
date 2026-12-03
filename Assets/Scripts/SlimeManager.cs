using Godot;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;

public partial class SlimeManager : Node2D
{
	private int _numSlimes = 0;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		foreach (Node child in GetChildren())
		{
			if (child is not Slime)
			{
				GetTree().Quit();
				throw new Exception("[ERROR] SlimeManager children must be Slime class");
			}

			_numSlimes++;
		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		for (int i = 1; i <= _numSlimes; i++)
		{
			string slimePath = "Slime" + i.ToString();
			Slime slime = GetNode<Slime>(slimePath);
			Polygon2D movementRegion = GetNode<Polygon2D>(slimePath + "/Polygon2D");

			// Check if the slime is within the designated movement region
			if (!IsInBounds(slime, movementRegion))
			{
				slime.ChangeDirection();
			}
		}
	}

	private bool IsInBounds(Slime slime, Polygon2D movementRegion)
	{
		bool isInBounds = true;

		// Determine slime centre position
		Vector2 position = slime.Position;
		CapsuleShape2D shape = slime.GetNode<CollisionShape2D>("CollisionShape2D").Shape as CapsuleShape2D;



		float minX = movementRegion.Polygon[0].X;
		float maxX = movementRegion.Polygon[1].X;





		return isInBounds;
	}
}
