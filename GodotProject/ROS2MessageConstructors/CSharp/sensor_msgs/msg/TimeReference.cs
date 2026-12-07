// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "sensor_msgs/msg/TimeReference",
//   "data": {
//      "header": {
//         "stamp": {
//            "sec": "int",
//            "nanosec": "uint"
//         },
//         "frame_id": "string"
//      },
//      "time_ref": {
//         "sec": "int",
//         "nanosec": "uint"
//      },
//      "source": "string"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.sensor_msgs{
	/** <summary>Measurement from an external time source not actively synchronized with the system clock. </summary> */
	public record TimeReference () {
		/** <summary>stamp is system time for which measurement was valid</summary> */
		public std_msgs.Header header { get; set; }= new();
		/** <summary>corresponding time from this external source</summary> */
		public builtin_interfaces.Time time_ref { get; set; }= new();
		/** <summary>(optional) name of time source</summary> */
		public string source { get; set; }= "";
	}
	
	 namespace msg {
		/** <summary>Measurement from an external time source not actively synchronized with the system clock. </summary> */
		public class TimeReference : BaseMessage {
			
			/** <summary>The path to the topic you are sending to.</summary> */
			public override string topic { get; set; }= "";
			/** <summary>The type of topic you are sending.</summary> */
			public override string msgType { get; set; }= "sensor_msgs/msg/TimeReference";
			public sensor_msgs.TimeReference data { get; set; }= new();
			public override string to_json(JsonSerializerOptions options = null) {
				return JsonSerializer.Serialize(this, options??defaultOptions);
			}
			
			public override TimeReference from_json(string json, JsonSerializerOptions options = null) {
				return JsonSerializer.Deserialize<TimeReference>(json, options??defaultOptions);
			}
		}
	}
}


