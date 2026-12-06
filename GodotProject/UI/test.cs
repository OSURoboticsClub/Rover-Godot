using Godot;
using Gst;
using ROS2Messages.std_srvs.srv;
using System;
using System.Text.Json;

public class WeatherForecast
{
	public int TemperatureCelsius { get; set; }
	public string? Summary { get; set; }
}

public partial class test : Node
{

	// public ROS2Messages.std_srvs.srv.SetBool Hello;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		SetBool jsonBool = new SetBool();
		UdpController.inst.PublishClientReq<SetBool>(new ROS2ServiceCall<SetBool>(jsonBool));
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
