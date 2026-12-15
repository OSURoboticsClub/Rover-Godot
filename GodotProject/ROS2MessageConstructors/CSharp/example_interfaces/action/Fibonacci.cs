// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "action": "",
//   "actionType": "example_interfaces/action/Fibonacci",
//   "goal": {
//      "order": "int"
//   },
//   "result": {
//      "sequence": "List<int>"
//   },
//   "feedback": {
//      "sequence": "List<int>"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.example_interfaces.action;

/** Goal Result Feedback */

public class Fibonacci : BaseAction {
    public record Goal () {
        public int order { get; set; }= 0;
    }
    
    public record Result () {
        public List<int> sequence { get; set; }= new();
    }
    
    public record Feedback () {
        public List<int> sequence { get; set; }= new();
    }
    
    
    /** The path to the action you are sending to. */
    public override string action { get; set; }= "";
    /** The type of action you are sending. */
    public override string actionType { get; set; }= "example_interfaces/action/Fibonacci";
    public Goal goal { get; set; }= null;
    public Result result { get; set; }= null;
    public Feedback feedback { get; set; }= null;
    public override string to_json(JsonSerializerOptions options = null) {
        return JsonSerializer.Serialize(this, options??defaultOptions);
    }
    
    public override Fibonacci from_json(string json, JsonSerializerOptions options = null) {
        return JsonSerializer.Deserialize<Fibonacci>(json, options??defaultOptions);
    }
    
    /** Returns whether feedback is null, which represents if feedback has been recieved yet. */
    Returns whether feedback is null, which represents if feedback has been recieved yet.public override bool has_feedback() {
        return feedback != null;
    }
    
    /** Returns whether result is null, which represents if the action has concluded. */
    Returns whether result is null, which represents if the action has concluded.public override bool has_result() {
        return result != null;
    }
}


