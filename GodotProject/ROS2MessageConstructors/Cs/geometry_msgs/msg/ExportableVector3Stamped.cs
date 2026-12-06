// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "geometry_msgs/msg/Vector3Stamped",
//   "data": {
//      "header": "std_msgs.Header",
//      "vector": "Vector3"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.geometry_msgs{
	/** <summary>This represents a Vector3 with reference coordinate frame and timestamp Note that this follows vector semantics with it always anchored at the origin, so the rotational elements of a transform are the only parts applied when transforming. </summary> */
	public record Vector3Stamped () {
		public std_msgs.Header header { get; set; }= new();
		public Vector3 vector { get; set; }= new();
	}
	
	 namespace msg {
		/** <summary>This represents a Vector3 with reference coordinate frame and timestamp Note that this follows vector semantics with it always anchored at the origin, so the rotational elements of a transform are the only parts applied when transforming. </summary> */
		public class Vector3Stamped : BaseMessage {
			/** <summary>The path to the topic you are sending to.</summary> */
			public override string topic { get; set; }= "";
			/** <summary>The type of topic you are sending.</summary> */
			public override string msgType { get; set; }= "geometry_msgs/msg/Vector3Stamped";
			public geometry_msgs.Vector3Stamped data { get; set; }= new();
			public Vector3Stamped(){}
			public override string to_json() {
				return JsonSerializer.Serialize(this);
			}
			public override Vector3Stamped from_json(string json) {
				return JsonSerializer.Deserialize<Vector3Stamped>(json);
			}
		}
	}
}


