using Godot;

public partial class Sword : Area2D
{
	private PackedScene _swingScene;
	
	public override void _Ready()
	{
		_swingScene = GD.Load<PackedScene>("res://scenes/sword_swing.tscn");
	}
	
	public override void _PhysicsProcess(double delta)
	{
		LookAt(GetGlobalMousePosition());
	}
	
	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventMouseButton mouseEvent && mouseEvent.Pressed)
		{
			Swing();
		}
	}
	
	private void Swing()
	{
		var swingPoint = GetNode<Node2D>("%SwingPoint");
		var newSwing = _swingScene.Instantiate<Node2D>();
		newSwing.GlobalPosition = swingPoint.GlobalPosition;
		newSwing.GlobalRotation = swingPoint.GlobalRotation;
		swingPoint.AddChild(newSwing);
	}
}
