using Godot;
using ROS2Messages;
using System;
using System.Collections.Generic;
using System.Text.Json;

public interface IROS2ActionCall
{
	public ulong last_update_timestamp {get; set;}
	/** <summary> Whether the action call has finished with a result or timed out. </summary> */
	public bool resolved {get; set;}

    /**
     * Whether or not the action request succeeded
     */
	public bool accepted {get; set; }
	
	/** <summary>Calls the response_recieved with timeout = true, and response = null</summary> */
	public void timeout();
	/**<summary>Adds the given feedback/result, returns true if the action is complete</summary>*/
	public bool add_update(string response);
}

public partial class ROS2ActionCall<T> : IROS2ActionCall where T : BaseAction
{
	public T action;
	/** <summary> Called on feedback recieved </summary>*/
	public event Action<T> on_feedback_recieved;

	/** <summary>
	/* Called when the action result is recieved, or if the action times out.
	/* 
	/* The BaseAction with the response section filled out,
	* and a bool representing whether the timed out or not
	* (If it times out, the BaseAction will be null).
	* </summary> */
	public event Action<T, bool> on_result_recieved;
	public ulong last_update_timestamp {get; set; } = 0;
	/** <summary> Whether the action call has finished with a result or timed out. </summary> */
	public bool resolved {get; set; } = false;

    /**
     * Whether or not the action request succeeded
     */
	public bool accepted {get; set; } = false;

	public ROS2ActionCall(T action)
	{
		this.action = action;
	}
	public void timeout()
	{
		on_result_recieved?.Invoke(null, true);
		resolved = true;
	}
	public bool add_update(string response)
	{
		action = JsonSerializer.Deserialize<T>(response);
		last_update_timestamp = Time.GetTicksMsec();
		if (action.has_result())
		{
			resolved = true;
			on_result_recieved?.Invoke(action, false);
			return true;
		}
		on_feedback_recieved?.Invoke(action);
		return false;
	}
	public void cancel()
	{
		UdpController.inst.CancelAction(action.action);
	}
}
