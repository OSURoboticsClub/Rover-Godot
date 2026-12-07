// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "sensor_msgs/msg/MagneticField",
//   "data": {
//      "header": {
//         "stamp": {
//            "sec": "int",
//            "nanosec": "uint"
//         },
//         "frame_id": "string"
//      },
//      "magnetic_field": {
//         "x": "double",
//         "y": "double",
//         "z": "double"
//      },
//      "magnetic_field_covariance": "List<double>"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.sensor_msgs{
	/** <summary>Measurement of the Magnetic Field vector at a specific location.  If the covariance of the measurement is known, it should be filled in. If all you know is the variance of each measurement, e.g. from the datasheet, just put those along the diagonal. A covariance matrix of all zeros will be interpreted as "covariance unknown", and to use the data a covariance will have to be assumed or gotten from some other source. </summary> */
	public record MagneticField () {
		/** <summary>timestamp is the time the</summary> */
		public std_msgs.Header header { get; set; }= new();
		/** <summary>x, y, and z components of the</summary> */
		public geometry_msgs.Vector3 magnetic_field { get; set; }= new();
		/** <summary>Row major about x, y, z axes</summary> */
		public List<double> magnetic_field_covariance { get; set; }= new();
	}
	
	 namespace msg {
		/** <summary>Measurement of the Magnetic Field vector at a specific location.  If the covariance of the measurement is known, it should be filled in. If all you know is the variance of each measurement, e.g. from the datasheet, just put those along the diagonal. A covariance matrix of all zeros will be interpreted as "covariance unknown", and to use the data a covariance will have to be assumed or gotten from some other source. </summary> */
		public class MagneticField : BaseMessage {
			
			/** <summary>The path to the topic you are sending to.</summary> */
			public override string topic { get; set; }= "";
			/** <summary>The type of topic you are sending.</summary> */
			public override string msgType { get; set; }= "sensor_msgs/msg/MagneticField";
			public sensor_msgs.MagneticField data { get; set; }= new();
			public override string to_json(JsonSerializerOptions options = null) {
				return JsonSerializer.Serialize(this, options??defaultOptions);
			}
			
			public override MagneticField from_json(string json, JsonSerializerOptions options = null) {
				return JsonSerializer.Deserialize<MagneticField>(json, options??defaultOptions);
			}
		}
	}
}


