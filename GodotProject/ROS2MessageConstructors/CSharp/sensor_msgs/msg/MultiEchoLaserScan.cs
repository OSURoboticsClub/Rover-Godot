// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "sensor_msgs/msg/MultiEchoLaserScan",
//   "data": {
//      "header": {
//         "stamp": {
//            "sec": "int",
//            "nanosec": "uint"
//         },
//         "frame_id": "string"
//      },
//      "angle_min": "float",
//      "angle_max": "float",
//      "angle_increment": "float",
//      "time_increment": "float",
//      "scan_time": "float",
//      "range_min": "float",
//      "range_max": "float",
//      "ranges": {
//         "echoes": "List<float>"
//      },
//      "intensities": {
//         "echoes": "List<float>"
//      }
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.sensor_msgs{
	/** <summary>Single scan from a multi-echo planar laser range-finder  If you have another ranging device with different behavior (e.g. a sonar array), please find or create a different message, since applications will make fairly laser-specific assumptions about this data </summary> */
	public record MultiEchoLaserScan () {
		/** <summary>timestamp in the header is the acquisition time of</summary> */
		public std_msgs.Header header { get; set; }= new();
		/** <summary>start angle of the scan [rad]</summary> */
		public float angle_min { get; set; }= 0.0f;
		/** <summary>end angle of the scan [rad]</summary> */
		public float angle_max { get; set; }= 0.0f;
		/** <summary>angular distance between measurements [rad]</summary> */
		public float angle_increment { get; set; }= 0.0f;
		/** <summary>time between measurements [seconds] - if your scanner</summary> */
		public float time_increment { get; set; }= 0.0f;
		/** <summary>time between scans [seconds]</summary> */
		public float scan_time { get; set; }= 0.0f;
		/** <summary>minimum range value [m]</summary> */
		public float range_min { get; set; }= 0.0f;
		/** <summary>maximum range value [m]</summary> */
		public float range_max { get; set; }= 0.0f;
		/** <summary>range data [m]</summary> */
		public List<LaserEcho> ranges { get; set; }= new();
		/** <summary>intensity data [device-specific units]. If your</summary> */
		public List<LaserEcho> intensities { get; set; }= new();
	}
	
	 namespace msg {
		/** <summary>Single scan from a multi-echo planar laser range-finder  If you have another ranging device with different behavior (e.g. a sonar array), please find or create a different message, since applications will make fairly laser-specific assumptions about this data </summary> */
		public class MultiEchoLaserScan : BaseMessage {
			
			/** <summary>The path to the topic you are sending to.</summary> */
			public override string topic { get; set; }= "";
			/** <summary>The type of topic you are sending.</summary> */
			public override string msgType { get; set; }= "sensor_msgs/msg/MultiEchoLaserScan";
			public sensor_msgs.MultiEchoLaserScan data { get; set; }= new();
			public override string to_json(JsonSerializerOptions options = null) {
				return JsonSerializer.Serialize(this, options??defaultOptions);
			}
			
			public override MultiEchoLaserScan from_json(string json, JsonSerializerOptions options = null) {
				return JsonSerializer.Deserialize<MultiEchoLaserScan>(json, options??defaultOptions);
			}
		}
	}
}


