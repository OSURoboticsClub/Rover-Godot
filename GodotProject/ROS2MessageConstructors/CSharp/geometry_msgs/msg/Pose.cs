// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "geometry_msgs/msg/Pose",
//   "data": {
//      "position": {
//         "x": "double",
//         "y": "double",
//         "z": "double"
//      },
//      "orientation": {
//         "x": "double",
//         "y": "double",
//         "z": "double",
//         "w": "double"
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
	/** <summary>A representation of pose in free space, composed of position and orientation. </summary> */
	public record Pose () {
		public Point position { get; set; }= new();
		public Quaternion orientation { get; set; }= new();
	}
	
	 namespace msg {
		/** <summary>A representation of pose in free space, composed of position and orientation. </summary> */
		public class PoseMessage : BaseMessage {
			
			/** <summary>The path to the topic you are sending to.</summary> */
			public override string topic { get; set; }= "";
			/** <summary>The type of topic you are sending.</summary> */
			public override string msgType { get; set; }= "geometry_msgs/msg/Pose";
			public geometry_msgs.Pose data { get; set; }= new();
			public override string to_json(JsonSerializerOptions options = null) {
				return JsonSerializer.Serialize(this, options??defaultOptions);
			}
			
			public override PoseMessage from_json(string json, JsonSerializerOptions options = null) {
				return JsonSerializer.Deserialize<PoseMessage>(json, options??defaultOptions);
			}
		}
	}
}


