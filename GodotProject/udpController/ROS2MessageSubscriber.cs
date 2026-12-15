using Godot;
using ROS2Messages;
using System;
using System.Collections.Generic;
using System.Text.Json;

public interface IROS2MessageSubscriber
{
    public ulong last_update_timestamp {get; set;}
    /** Deserializes the message and sends a signal */
    public void add_message(string message);
}

public partial class ROS2MessageSubscriber<T> : IROS2MessageSubscriber where T : BaseMessage
{
    public T message;
    /** Called when recieving a new message */
    public event Action<T> on_recieve;

    public ulong last_update_timestamp {get; set; } = 0;
    
    public ROS2MessageSubscriber(T message)
    {
        this.message = message;
    }
    
    public void add_message(string new_message)
    {
        message = JsonSerializer.Deserialize<T>(new_message);
        last_update_timestamp = Time.GetTicksMsec();
        on_recieve?.Invoke(message);
    }
}
