// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "geometry_msgs/msg/AccelWithCovariance",
//   "data": {
//      "accel": "Accel",
//      "covariance": "List<double>"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.geometry_msgs{
	/** <summary>This expresses acceleration in free space with uncertainty. Row-major representation of the 6x6 covariance matrix The orientation parameters use a fixed-axis representation. In order, the parameters are: (x, y, z, rotation about X axis, rotation about Y axis, rotation about Z axis) </summary> */
	public record AccelWithCovariance () {
		public Accel accel { get; set; }= new();
		public List<double> covariance { get; set; }= new();
	}
	
	 namespace msg {
		/** <summary>This expresses acceleration in free space with uncertainty. Row-major representation of the 6x6 covariance matrix The orientation parameters use a fixed-axis representation. In order, the parameters are: (x, y, z, rotation about X axis, rotation about Y axis, rotation about Z axis) </summary> */
		public class AccelWithCovariance : BaseMessage {
			/** <summary>The path to the topic you are sending to.</summary> */
			public override string topic { get; set; }= "";
			/** <summary>The type of topic you are sending.</summary> */
			public override string msgType { get; set; }= "geometry_msgs/msg/AccelWithCovariance";
			public geometry_msgs.AccelWithCovariance data { get; set; }= new();
			public AccelWithCovariance(){}
			public override string to_json() {
				return JsonSerializer.Serialize(this);
			}
			public override AccelWithCovariance from_json(string json) {
				return JsonSerializer.Deserialize<AccelWithCovariance>(json);
			}
		}
	}
}


