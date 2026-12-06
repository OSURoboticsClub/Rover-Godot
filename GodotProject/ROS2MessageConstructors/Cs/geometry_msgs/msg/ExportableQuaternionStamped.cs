// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "geometry_msgs/msg/QuaternionStamped",
//   "data": {
//      "header": "std_msgs.Header",
//      "quaternion": "Quaternion"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.geometry_msgs{
	/** <summary>This represents an orientation with reference coordinate frame and timestamp. </summary> */
	public record QuaternionStamped () {
		public std_msgs.Header header { get; set; }= new();
		public Quaternion quaternion { get; set; }= new();
	}
	
	 namespace msg {
		/** <summary>This represents an orientation with reference coordinate frame and timestamp. </summary> */
		public class QuaternionStamped : BaseMessage {
			/** <summary>The path to the topic you are sending to.</summary> */
			public override string topic { get; set; }= "";
			/** <summary>The type of topic you are sending.</summary> */
			public override string msgType { get; set; }= "geometry_msgs/msg/QuaternionStamped";
			public geometry_msgs.QuaternionStamped data { get; set; }= new();
			public QuaternionStamped(){}
			public override string to_json() {
				return JsonSerializer.Serialize(this);
			}
			public override QuaternionStamped from_json(string json) {
				return JsonSerializer.Deserialize<QuaternionStamped>(json);
			}
		}
	}
}


