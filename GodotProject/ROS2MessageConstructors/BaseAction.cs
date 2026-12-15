using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ROS2Messages;

/** An abstract class containing variables and function common to all actions. */
public abstract class BaseAction
{ 
    public static JsonSerializerOptions defaultOptions = new JsonSerializerOptions{DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull};
    /** The path to the action you are sending to. */
    public abstract string action {get; set; }
    
    /** The type of action you are sending. */
    public abstract string actionType {get; set; }

    /** Converts the action into a string rerpresented a serialized json. */
    public abstract string to_json(JsonSerializerOptions options = null);

    /** Deserializes the given service representing a json into this message. */
    public abstract BaseAction from_json(string json, JsonSerializerOptions options = null);

    /** Returns whether feedback is null, which represents if feedback has been recieved yet. */
    public abstract bool has_feedback();
    
    /** Returns whether result is null, which represents if the action has concluded. */
    public abstract bool has_result();
}
