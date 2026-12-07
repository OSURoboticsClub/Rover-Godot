// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "geometry_msgs/msg/Vector3Stamped",
//   "data": {
//      "header": {
//         "stamp": {
//            "sec": "int",
//            "nanosec": "uint"
//         },
//         "frame_id": "string"
//      },
//      "vector": {
//         "x": "double",
//         "y": "double",
//         "z": "double"
//      }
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
		public class Vector3StampedMessage : BaseMessage {
			
			/** <summary>The path to the topic you are sending to.</summary> */
			public override string topic { get; set; }= "";
			/** <summary>The type of topic you are sending.</summary> */
			public override string msgType { get; set; }= "geometry_msgs/msg/Vector3Stamped";
			public geometry_msgs.Vector3Stamped data { get; set; }= new();
			public override string to_json(JsonSerializerOptions options = null) {
				return JsonSerializer.Serialize(this, options??defaultOptions);
			}
			
			public override Vector3StampedMessage from_json(string json, JsonSerializerOptions options = null) {
				return JsonSerializer.Deserialize<Vector3StampedMessage>(json, options??defaultOptions);
			}
		}
	}
}


