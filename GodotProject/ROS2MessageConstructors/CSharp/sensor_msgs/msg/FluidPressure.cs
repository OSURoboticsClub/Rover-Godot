// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "sensor_msgs/msg/FluidPressure",
//   "data": {
//      "header": {
//         "stamp": {
//            "sec": "int",
//            "nanosec": "uint"
//         },
//         "frame_id": "string"
//      },
//      "fluid_pressure": "double",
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
	/** <summary>Single pressure reading.  This message is appropriate for measuring the pressure inside of a fluid (air, water, etc).  This also includes atmospheric or barometric pressure.  This message is not appropriate for force/pressure contact sensors. </summary> */
	public record FluidPressure () {
		/** <summary>timestamp of the measurement</summary> */
		public std_msgs.Header header { get; set; }= new();
		/** <summary>Absolute pressure reading in Pascals.</summary> */
		public double fluid_pressure { get; set; }= 0.0;
		/** <summary>0 is interpreted as variance unknown</summary> */
		public double variance { get; set; }= 0.0;
	}
	
	 namespace msg {
		/** <summary>Single pressure reading.  This message is appropriate for measuring the pressure inside of a fluid (air, water, etc).  This also includes atmospheric or barometric pressure.  This message is not appropriate for force/pressure contact sensors. </summary> */
		public class FluidPressure : BaseMessage {
			
			/** <summary>The path to the topic you are sending to.</summary> */
			public override string topic { get; set; }= "";
			/** <summary>The type of topic you are sending.</summary> */
			public override string msgType { get; set; }= "sensor_msgs/msg/FluidPressure";
			public sensor_msgs.FluidPressure data { get; set; }= new();
			public override string to_json(JsonSerializerOptions options = null) {
				return JsonSerializer.Serialize(this, options??defaultOptions);
			}
			
			public override FluidPressure from_json(string json, JsonSerializerOptions options = null) {
				return JsonSerializer.Deserialize<FluidPressure>(json, options??defaultOptions);
			}
		}
	}
}


