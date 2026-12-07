using Godot;
using Gst;
using System;
using System.Text.Json;
using ROS2Messages.action_tutorials_interfaces.action;
using ROS2Messages.sensor_msgs;
public partial class test : Node
{

	// public ROS2Messages.std_srvs.srv.SetBool Hello;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		
		GD.Print("Now running Action Test");
		Fibonacci newAction = new Fibonacci()
		{
			action = "fibonacci",
			goal = new()
			{
				order = 6
			},
			// feedback = new(),
			// result = new()
			
		};
		var actionListener = UdpController.inst.PublishActionReq(newAction);
		actionListener.on_feedback_recieved += (feedback) => {GD.Print("Feedback: ", feedback.to_json());};
		GD.Print("Sent action", newAction.to_json());
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
