// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "geometry_msgs/msg/PoseStamped",
//   "data": {
//      "header": "std_msgs.Header",
//      "pose": "Pose"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.geometry_msgs{
	/** <summary>A Pose with reference coordinate frame and timestamp </summary> */
	public record PoseStamped () {
		public std_msgs.Header header { get; set; }= new();
		public Pose pose { get; set; }= new();
	}
	
	 namespace msg {
		/** <summary>A Pose with reference coordinate frame and timestamp </summary> */
		public class PoseStamped : BaseMessage {
			/** <summary>The path to the topic you are sending to.</summary> */
			public override string topic { get; set; }= "";
			/** <summary>The type of topic you are sending.</summary> */
			public override string msgType { get; set; }= "geometry_msgs/msg/PoseStamped";
			public geometry_msgs.PoseStamped data { get; set; }= new();
			public PoseStamped(){}
			public override string to_json() {
				return JsonSerializer.Serialize(this);
			}
			public override PoseStamped from_json(string json) {
				return JsonSerializer.Deserialize<PoseStamped>(json);
			}
		}
	}
}


