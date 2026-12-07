// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "geometry_msgs/msg/PolygonStamped",
//   "data": {
//      "header": {
//         "stamp": {
//            "sec": "int",
//            "nanosec": "uint"
//         },
//         "frame_id": "string"
//      },
//      "polygon": {
//         "points": {
//            "x": "float",
//            "y": "float",
//            "z": "float"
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
	/** <summary>This represents a Polygon with reference coordinate frame and timestamp </summary> */
	public record PolygonStamped () {
		public std_msgs.Header header { get; set; }= new();
		public Polygon polygon { get; set; }= new();
	}
	
	 namespace msg {
		/** <summary>This represents a Polygon with reference coordinate frame and timestamp </summary> */
		public class PolygonStampedMessage : BaseMessage {
			
			/** <summary>The path to the topic you are sending to.</summary> */
			public override string topic { get; set; }= "";
			/** <summary>The type of topic you are sending.</summary> */
			public override string msgType { get; set; }= "geometry_msgs/msg/PolygonStamped";
			public geometry_msgs.PolygonStamped data { get; set; }= new();
			public override string to_json(JsonSerializerOptions options = null) {
				return JsonSerializer.Serialize(this, options??defaultOptions);
			}
			
			public override PolygonStampedMessage from_json(string json, JsonSerializerOptions options = null) {
				return JsonSerializer.Deserialize<PolygonStampedMessage>(json, options??defaultOptions);
			}
		}
	}
}


