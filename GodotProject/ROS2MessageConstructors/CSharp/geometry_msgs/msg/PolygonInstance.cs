// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "geometry_msgs/msg/PolygonInstance",
//   "data": {
//      "polygon": {
//         "points": {
//            "x": "float",
//            "y": "float",
//            "z": "float"
//         }
//      },
//      "id": "long"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.geometry_msgs{
	/** <summary>A specification of a polygon where the first and last points are assumed to be connected It includes a unique identification field for disambiguating multiple instances </summary> */
	public record PolygonInstance () {
		public geometry_msgs.Polygon polygon { get; set; }= new();
		public long id { get; set; }= 0;
	}
	
	 namespace msg {
		/** <summary>A specification of a polygon where the first and last points are assumed to be connected It includes a unique identification field for disambiguating multiple instances </summary> */
		public class PolygonInstanceMessage : BaseMessage {
			
			/** <summary>The path to the topic you are sending to.</summary> */
			public override string topic { get; set; }= "";
			/** <summary>The type of topic you are sending.</summary> */
			public override string msgType { get; set; }= "geometry_msgs/msg/PolygonInstance";
			public geometry_msgs.PolygonInstance data { get; set; }= new();
			public override string to_json(JsonSerializerOptions options = null) {
				return JsonSerializer.Serialize(this, options??defaultOptions);
			}
			
			public override PolygonInstanceMessage from_json(string json, JsonSerializerOptions options = null) {
				return JsonSerializer.Deserialize<PolygonInstanceMessage>(json, options??defaultOptions);
			}
		}
	}
}


