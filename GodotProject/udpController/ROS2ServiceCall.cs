using Godot;
using ROS2Messages;
using System;
using System.Collections.Generic;
using System.Text.Json;

public interface IROS2ServiceCall
{
    public ulong sent_timestamp {get; set;}
    /** Whether the service call has either recieved a response or timed out. */
    public bool resolved {get; set;}
    
    /** Calls the response_recieved with timeout = true, and response = null */
    public void timeout();
    /** Calls the response_recieved with timeout = false, and response = response */
    public void addResponse(string response);
}

public partial class ROS2ServiceCall<T> : IROS2ServiceCall where T : BaseService
{
    public T request;
    /**
     * The BaseService with the response section filled out, 
     * and a bool representing whether the response timed out or not 
     * (If it times out, the BaseService will be null).
     */
    public event Action<T, bool> on_response_recieved;
    public ulong sent_timestamp {get; set; } = 0;
    public bool resolved {get; set; } = false;
    public ROS2ServiceCall(T request)
    {
        this.request = request;
    }
    public void timeout()
    {
        on_response_recieved?.Invoke(null, true);
        resolved = true;
    }
    public void addResponse(string response)
    {
        request = JsonSerializer.Deserialize<T>(response);
        on_response_recieved?.Invoke(request, false);
        resolved = true;
    }
}
