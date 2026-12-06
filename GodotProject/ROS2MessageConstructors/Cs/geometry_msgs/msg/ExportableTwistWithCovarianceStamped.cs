// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "geometry_msgs/msg/TwistWithCovarianceStamped",
//   "data": {
//      "header": "std_msgs.Header",
//      "twist": "TwistWithCovariance"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.geometry_msgs{
	/** <summary>This represents an estimated twist with reference coordinate frame and timestamp. </summary> */
	public record TwistWithCovarianceStamped () {
		public std_msgs.Header header { get; set; }= new();
		public TwistWithCovariance twist { get; set; }= new();
	}
	
	 namespace msg {
		/** <summary>This represents an estimated twist with reference coordinate frame and timestamp. </summary> */
		public class TwistWithCovarianceStamped : BaseMessage {
			/** <summary>The path to the topic you are sending to.</summary> */
			public override string topic { get; set; }= "";
			/** <summary>The type of topic you are sending.</summary> */
			public override string msgType { get; set; }= "geometry_msgs/msg/TwistWithCovarianceStamped";
			public geometry_msgs.TwistWithCovarianceStamped data { get; set; }= new();
			public TwistWithCovarianceStamped(){}
			public override string to_json() {
				return JsonSerializer.Serialize(this);
			}
			public override TwistWithCovarianceStamped from_json(string json) {
				return JsonSerializer.Deserialize<TwistWithCovarianceStamped>(json);
			}
		}
	}
}


