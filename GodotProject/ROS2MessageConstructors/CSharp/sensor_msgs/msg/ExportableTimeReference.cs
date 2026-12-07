// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "sensor_msgs/msg/TimeReference",
//   "data": {
//      "header": "std_msgs.Header",
//      "time_ref": "builtin_interfaces.Time",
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
			public TimeReference(){}
			public override string to_json() {
				return JsonSerializer.Serialize(this);
			}
			public override TimeReference from_json(string json) {
				return JsonSerializer.Deserialize<TimeReference>(json);
			}
		}
	}
}


