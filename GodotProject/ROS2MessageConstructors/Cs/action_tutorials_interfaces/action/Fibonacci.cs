// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "action": "",
//   "actionType": "visualization_msgs/srv/GetInteractiveMarkers",
//   "goal": {
//      "order": "int"
//   },
//   "result": {
//      "sequence": "List<int>"
//   },
//   "feedback": {
//      "partial_sequence": "List<int>"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.action_tutorials_interfaces.action;

public class Fibonacci : BaseAction {
	public record Goal () {
		public int order { get; set; }= 0;
	}
	public record Result () {
		public List<int> sequence { get; set; }= new();
	}
	public record Feedback () {
		public List<int> partial_sequence { get; set; }= new();
	}
	/** <summary>The path to the action you are sending to.</summary> */
	public override string action { get; set; }= "";
	/** <summary>The type of action you are sending.</summary> */
	public override string actionType { get; set; }= "visualization_msgs/srv/GetInteractiveMarkers";
	public Goal goal { get; set; }= new();
	public Result result { get; set; }= new();
	public Feedback feedback { get; set; }= new();
	public Fibonacci(){}
	public override string to_json() {
		return JsonSerializer.Serialize(this);
	}
	public override Fibonacci from_json(string json) {
		return JsonSerializer.Deserialize<Fibonacci>(json);
	}
}


