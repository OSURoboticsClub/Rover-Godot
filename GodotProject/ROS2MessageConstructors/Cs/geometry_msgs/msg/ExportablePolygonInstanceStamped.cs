// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "geometry_msgs/msg/PolygonInstanceStamped",
//   "data": {
//      "header": "std_msgs.Header",
//      "polygon": "geometry_msgs.PolygonInstance"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.geometry_msgs{
	/** <summary>This represents a Polygon with reference coordinate frame and timestamp It includes a unique identification field for disambiguating multiple instances </summary> */
	public record PolygonInstanceStamped () {
		public std_msgs.Header header { get; set; }= new();
		public geometry_msgs.PolygonInstance polygon { get; set; }= new();
	}
	
	 namespace msg {
		/** <summary>This represents a Polygon with reference coordinate frame and timestamp It includes a unique identification field for disambiguating multiple instances </summary> */
		public class PolygonInstanceStamped : BaseMessage {
			/** <summary>The path to the topic you are sending to.</summary> */
			public override string topic { get; set; }= "";
			/** <summary>The type of topic you are sending.</summary> */
			public override string msgType { get; set; }= "geometry_msgs/msg/PolygonInstanceStamped";
			public geometry_msgs.PolygonInstanceStamped data { get; set; }= new();
			public PolygonInstanceStamped(){}
			public override string to_json() {
				return JsonSerializer.Serialize(this);
			}
			public override PolygonInstanceStamped from_json(string json) {
				return JsonSerializer.Deserialize<PolygonInstanceStamped>(json);
			}
		}
	}
}


