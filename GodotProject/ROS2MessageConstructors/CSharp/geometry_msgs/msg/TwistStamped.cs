// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "geometry_msgs/msg/TwistStamped",
//   "data": {
//      "header": {
//         "stamp": {
//            "sec": "int",
//            "nanosec": "uint"
//         },
//         "frame_id": "string"
//      },
//      "twist": {
//         "linear": {
//            "x": "double",
//            "y": "double",
//            "z": "double"
//         },
//         "angular": {
//            "x": "double",
//            "y": "double",
//            "z": "double"
//         }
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
	/** <summary>A twist with reference coordinate frame and timestamp </summary> */
	public record TwistStamped () {
		public std_msgs.Header header { get; set; }= new();
		public Twist twist { get; set; }= new();
	}
	
	 namespace msg {
		/** <summary>A twist with reference coordinate frame and timestamp </summary> */
		public class TwistStampedMessage : BaseMessage {
			
			/** <summary>The path to the topic you are sending to.</summary> */
			public override string topic { get; set; }= "";
			/** <summary>The type of topic you are sending.</summary> */
			public override string msgType { get; set; }= "geometry_msgs/msg/TwistStamped";
			public geometry_msgs.TwistStamped data { get; set; }= new();
			public override string to_json(JsonSerializerOptions options = null) {
				return JsonSerializer.Serialize(this, options??defaultOptions);
			}
			
			public override TwistStampedMessage from_json(string json, JsonSerializerOptions options = null) {
				return JsonSerializer.Deserialize<TwistStampedMessage>(json, options??defaultOptions);
			}
		}
	}
}


