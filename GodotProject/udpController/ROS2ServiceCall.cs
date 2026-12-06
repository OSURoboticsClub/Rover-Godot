using Godot;
using ROS2Messages;
using System;
using System.Collections.Generic;
using System.Text.Json;

public interface IROS2ServiceCall
{
	public ulong sentTimestamp {get; set;}
	/// <summary>
	/// Whether the service call has either recieved a response or timed out.
	/// </summary>
	public bool resolved {get; set;}
	
	/// <summary>
	/// Calls the response_recieved with timeout = true, and response = null
	/// </summary>
	public void timeout();
	/// <summary>
	/// Calls the response_recieved with timeout = false, and response = response
	/// </summary>
	public void addResponse(string response);
	public void publish_request();
}

public partial class ROS2ServiceCall<T> : IROS2ServiceCall where T : BaseService
{
	public T request;
	/// <summary>
	/// The BaseService with the response section filled out, 
	/// and a bool representing whether the response timed out or not 
	/// (If it times out, the BaseService will be null).
	/// </summary>
	public event Action<T, bool> on_response_recieved;
	public ulong sentTimestamp {get; set; } = 0;
	/// <summary>
	/// Whether the service call has either recieved a response or timed out.
	/// </summary>
	public bool resolved {get; set; } = false;
	public ROS2ServiceCall(T request)
	{
		this.request = request;
	}
	/// <summary>
	/// Calls the response_recieved with timeout = true, and response = null
	/// </summary>
	public void timeout()
	{
		on_response_recieved?.Invoke(null, true);
		resolved = true;
	}
	/// <summary>
	/// Calls the response_recieved with timeout = false, and response = response
	/// </summary>
	public void addResponse(string response)
	{
		request = JsonSerializer.Deserialize<T>(response);
		on_response_recieved?.Invoke(request, true);
		resolved = true;
	}
	public void publish_request()
	{
		UdpController.inst.PublishClientReq(this);
	}
}
