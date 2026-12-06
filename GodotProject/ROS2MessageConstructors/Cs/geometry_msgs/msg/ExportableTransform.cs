// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "geometry_msgs/msg/Transform",
//   "data": {
//      "translation": "Vector3",
//      "rotation": "Quaternion"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.geometry_msgs{
	/** <summary>This represents the transform between two coordinate frames in free space. </summary> */
	public record Transform () {
		public Vector3 translation { get; set; }= new();
		public Quaternion rotation { get; set; }= new();
	}
	
	 namespace msg {
		/** <summary>This represents the transform between two coordinate frames in free space. </summary> */
		public class Transform : BaseMessage {
			/** <summary>The path to the topic you are sending to.</summary> */
			public override string topic { get; set; }= "";
			/** <summary>The type of topic you are sending.</summary> */
			public override string msgType { get; set; }= "geometry_msgs/msg/Transform";
			public geometry_msgs.Transform data { get; set; }= new();
			public Transform(){}
			public override string to_json() {
				return JsonSerializer.Serialize(this);
			}
			public override Transform from_json(string json) {
				return JsonSerializer.Deserialize<Transform>(json);
			}
		}
	}
}


