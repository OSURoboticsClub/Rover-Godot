// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "geometry_msgs/msg/Polygon",
//   "data": {
//      "points": {
//         "x": "float",
//         "y": "float",
//         "z": "float"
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
	/** <summary>A specification of a polygon where the first and last points are assumed to be connected </summary> */
	public record Polygon () {
		public List<Point32> points { get; set; }= new();
	}
	
	 namespace msg {
		/** <summary>A specification of a polygon where the first and last points are assumed to be connected </summary> */
		public class PolygonMessage : BaseMessage {
			
			/** <summary>The path to the topic you are sending to.</summary> */
			public override string topic { get; set; }= "";
			/** <summary>The type of topic you are sending.</summary> */
			public override string msgType { get; set; }= "geometry_msgs/msg/Polygon";
			public geometry_msgs.Polygon data { get; set; }= new();
			public override string to_json(JsonSerializerOptions options = null) {
				return JsonSerializer.Serialize(this, options??defaultOptions);
			}
			
			public override PolygonMessage from_json(string json, JsonSerializerOptions options = null) {
				return JsonSerializer.Deserialize<PolygonMessage>(json, options??defaultOptions);
			}
		}
	}
}


