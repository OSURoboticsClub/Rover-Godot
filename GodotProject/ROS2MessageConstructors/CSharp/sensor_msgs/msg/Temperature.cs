// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "sensor_msgs/msg/Temperature",
//   "data": {
//      "header": {
//         "stamp": {
//            "sec": "int",
//            "nanosec": "uint"
//         },
//         "frame_id": "string"
//      },
//      "temperature": "double",
//      "variance": "double"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.sensor_msgs{
	/** <summary>Single temperature reading. </summary> */
	public record Temperature () {
		/** <summary>timestamp is the time the temperature was measured</summary> */
		public std_msgs.Header header { get; set; }= new();
		/** <summary>Measurement of the Temperature in Degrees Celsius.</summary> */
		public double temperature { get; set; }= 0.0;
		/** <summary>0 is interpreted as variance unknown.</summary> */
		public double variance { get; set; }= 0.0;
	}
	
	 namespace msg {
		/** <summary>Single temperature reading. </summary> */
		public class Temperature : BaseMessage {
			
			/** <summary>The path to the topic you are sending to.</summary> */
			public override string topic { get; set; }= "";
			/** <summary>The type of topic you are sending.</summary> */
			public override string msgType { get; set; }= "sensor_msgs/msg/Temperature";
			public sensor_msgs.Temperature data { get; set; }= new();
			public override string to_json(JsonSerializerOptions options = null) {
				return JsonSerializer.Serialize(this, options??defaultOptions);
			}
			
			public override Temperature from_json(string json, JsonSerializerOptions options = null) {
				return JsonSerializer.Deserialize<Temperature>(json, options??defaultOptions);
			}
		}
	}
}


