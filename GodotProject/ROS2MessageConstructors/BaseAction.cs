using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ROS2Messages;

/** <summary>An abstract class containing variables and function common to all actions.</summary> */
public abstract class BaseAction
{ 
    public static JsonSerializerOptions defaultOptions = new JsonSerializerOptions{DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull};
    /** <summary>The path to the action you are sending to.</summary> */
    public abstract string action {get; set; }
    
    /** <summary>The type of action you are sending.</summary> */
    public abstract string actionType {get; set; }

    /** <summary>Converts the action into a string rerpresented a serialized json.</summary> */
    public abstract string to_json(JsonSerializerOptions options = null);

    /** <summary>Deserializes the given service representing a json into this message.</summary> */
    public abstract BaseAction from_json(string json, JsonSerializerOptions options = null);

    /** <summary>Returns whether feedback is null, which represents if feedback has been recieved yet.</summary> */
    public abstract bool has_feedback();
    
    /** <summary>Returns whether result is null, which represents if the action has concluded.</summary> */
    public abstract bool has_result();
}
