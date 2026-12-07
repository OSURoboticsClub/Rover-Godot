// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "sensor_msgs/msg/LaserEcho",
//   "data": {
//      "echoes": "List<float>"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.sensor_msgs{
	/** <summary>This message is a submessage of MultiEchoLaserScan and is not intended to be used separately. </summary> */
	public record LaserEcho () {
		/** <summary>Multiple values of ranges or intensities.</summary> */
		public List<float> echoes { get; set; }= new();
	}
	
	 namespace msg {
		/** <summary>This message is a submessage of MultiEchoLaserScan and is not intended to be used separately. </summary> */
		public class LaserEcho : BaseMessage {
			
			/** <summary>The path to the topic you are sending to.</summary> */
			public override string topic { get; set; }= "";
			/** <summary>The type of topic you are sending.</summary> */
			public override string msgType { get; set; }= "sensor_msgs/msg/LaserEcho";
			public sensor_msgs.LaserEcho data { get; set; }= new();
			public override string to_json(JsonSerializerOptions options = null) {
				return JsonSerializer.Serialize(this, options??defaultOptions);
			}
			
			public override LaserEcho from_json(string json, JsonSerializerOptions options = null) {
				return JsonSerializer.Deserialize<LaserEcho>(json, options??defaultOptions);
			}
		}
	}
}


