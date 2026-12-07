// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "geometry_msgs/msg/Twist",
//   "data": {
//      "linear": {
//         "x": "double",
//         "y": "double",
//         "z": "double"
//      },
//      "angular": {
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
	/** <summary>This expresses velocity in free space broken into its linear and angular parts. </summary> */
	public record Twist () {
		public Vector3 linear { get; set; }= new();
		public Vector3 angular { get; set; }= new();
	}
	
	 namespace msg {
		/** <summary>This expresses velocity in free space broken into its linear and angular parts. </summary> */
		public class TwistMessage : BaseMessage {
			
			/** <summary>The path to the topic you are sending to.</summary> */
			public override string topic { get; set; }= "";
			/** <summary>The type of topic you are sending.</summary> */
			public override string msgType { get; set; }= "geometry_msgs/msg/Twist";
			public geometry_msgs.Twist data { get; set; }= new();
			public override string to_json(JsonSerializerOptions options = null) {
				return JsonSerializer.Serialize(this, options??defaultOptions);
			}
			
			public override TwistMessage from_json(string json, JsonSerializerOptions options = null) {
				return JsonSerializer.Deserialize<TwistMessage>(json, options??defaultOptions);
			}
		}
	}
}


