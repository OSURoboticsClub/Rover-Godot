// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "sensor_msgs/msg/Illuminance",
//   "data": {
//      "header": {
//         "stamp": {
//            "sec": "int",
//            "nanosec": "uint"
//         },
//         "frame_id": "string"
//      },
//      "illuminance": "double",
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
	/** <summary>Single photometric illuminance measurement.  Light should be assumed to be measured along the sensor's x-axis (the area of detection is the y-z plane). The illuminance should have a 0 or positive value and be received with the sensor's +X axis pointing toward the light source.  Photometric illuminance is the measure of the human eye's sensitivity of the intensity of light encountering or passing through a surface.  All other Photometric and Radiometric measurements should not use this message. This message cannot represent: - Luminous intensity (candela/light source output) - Luminance (nits/light output per area) - Irradiance (watt/area), etc. </summary> */
	public record Illuminance () {
		/** <summary>timestamp is the time the illuminance was measured</summary> */
		public std_msgs.Header header { get; set; }= new();
		/** <summary>Measurement of the Photometric Illuminance in Lux.</summary> */
		public double illuminance { get; set; }= 0.0;
		/** <summary>0 is interpreted as variance unknown</summary> */
		public double variance { get; set; }= 0.0;
	}
	
	 namespace msg {
		/** <summary>Single photometric illuminance measurement.  Light should be assumed to be measured along the sensor's x-axis (the area of detection is the y-z plane). The illuminance should have a 0 or positive value and be received with the sensor's +X axis pointing toward the light source.  Photometric illuminance is the measure of the human eye's sensitivity of the intensity of light encountering or passing through a surface.  All other Photometric and Radiometric measurements should not use this message. This message cannot represent: - Luminous intensity (candela/light source output) - Luminance (nits/light output per area) - Irradiance (watt/area), etc. </summary> */
		public class Illuminance : BaseMessage {
			
			/** <summary>The path to the topic you are sending to.</summary> */
			public override string topic { get; set; }= "";
			/** <summary>The type of topic you are sending.</summary> */
			public override string msgType { get; set; }= "sensor_msgs/msg/Illuminance";
			public sensor_msgs.Illuminance data { get; set; }= new();
			public override string to_json(JsonSerializerOptions options = null) {
				return JsonSerializer.Serialize(this, options??defaultOptions);
			}
			
			public override Illuminance from_json(string json, JsonSerializerOptions options = null) {
				return JsonSerializer.Deserialize<Illuminance>(json, options??defaultOptions);
			}
		}
	}
}


