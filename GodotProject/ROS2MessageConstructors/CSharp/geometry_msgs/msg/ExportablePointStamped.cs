// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "geometry_msgs/msg/PointStamped",
//   "data": {
//      "header": "std_msgs.Header",
//      "point": "Point"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.geometry_msgs{
	/** <summary>This represents a Point with reference coordinate frame and timestamp </summary> */
	public record PointStamped () {
		public std_msgs.Header header { get; set; }= new();
		public Point point { get; set; }= new();
	}
	
	 namespace msg {
		/** <summary>This represents a Point with reference coordinate frame and timestamp </summary> */
		public class PointStamped : BaseMessage {
			/** <summary>The path to the topic you are sending to.</summary> */
			public override string topic { get; set; }= "";
			/** <summary>The type of topic you are sending.</summary> */
			public override string msgType { get; set; }= "geometry_msgs/msg/PointStamped";
			public geometry_msgs.PointStamped data { get; set; }= new();
			public PointStamped(){}
			public override string to_json() {
				return JsonSerializer.Serialize(this);
			}
			public override PointStamped from_json(string json) {
				return JsonSerializer.Deserialize<PointStamped>(json);
			}
		}
	}
}


