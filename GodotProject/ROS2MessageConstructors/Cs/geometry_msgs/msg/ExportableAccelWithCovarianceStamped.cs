// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "geometry_msgs/msg/AccelWithCovarianceStamped",
//   "data": {
//      "header": "std_msgs.Header",
//      "accel": "AccelWithCovariance"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.geometry_msgs{
	/** <summary>This represents an estimated accel with reference coordinate frame and timestamp. </summary> */
	public record AccelWithCovarianceStamped () {
		public std_msgs.Header header { get; set; }= new();
		public AccelWithCovariance accel { get; set; }= new();
	}
	
	 namespace msg {
		/** <summary>This represents an estimated accel with reference coordinate frame and timestamp. </summary> */
		public class AccelWithCovarianceStamped : BaseMessage {
			/** <summary>The path to the topic you are sending to.</summary> */
			public override string topic { get; set; }= "";
			/** <summary>The type of topic you are sending.</summary> */
			public override string msgType { get; set; }= "geometry_msgs/msg/AccelWithCovarianceStamped";
			public geometry_msgs.AccelWithCovarianceStamped data { get; set; }= new();
			public AccelWithCovarianceStamped(){}
			public override string to_json() {
				return JsonSerializer.Serialize(this);
			}
			public override AccelWithCovarianceStamped from_json(string json) {
				return JsonSerializer.Deserialize<AccelWithCovarianceStamped>(json);
			}
		}
	}
}


