// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "geometry_msgs/msg/PoseArray",
//   "data": {
//      "header": "std_msgs.Header",
//      "poses": "List<Pose>"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.geometry_msgs{
	/** <summary>An array of poses with a header for global reference. </summary> */
	public record PoseArray () {
		public std_msgs.Header header { get; set; }= new();
		public List<Pose> poses { get; set; }= new();
	}
	
	 namespace msg {
		/** <summary>An array of poses with a header for global reference. </summary> */
		public class PoseArray : BaseMessage {
			/** <summary>The path to the topic you are sending to.</summary> */
			public override string topic { get; set; }= "";
			/** <summary>The type of topic you are sending.</summary> */
			public override string msgType { get; set; }= "geometry_msgs/msg/PoseArray";
			public geometry_msgs.PoseArray data { get; set; }= new();
			public PoseArray(){}
			public override string to_json() {
				return JsonSerializer.Serialize(this);
			}
			public override PoseArray from_json(string json) {
				return JsonSerializer.Deserialize<PoseArray>(json);
			}
		}
	}
}


