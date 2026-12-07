// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "geometry_msgs/msg/VelocityWithCovarianceStamped",
//   "data": {
//      "header": {
//         "stamp": {
//            "sec": "int",
//            "nanosec": "uint"
//         },
//         "frame_id": "string"
//      },
//      "body_frame_id": "string",
//      "reference_frame_id": "string",
//      "velocity": {
//         "twist": {
//            "linear": {
//               "x": "double",
//               "y": "double",
//               "z": "double"
//            },
//            "angular": {
//               "x": "double",
//               "y": "double",
//               "z": "double"
//            }
//         },
//         "covariance": "List<double>"
//      }
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.geometry_msgs{
	/** <summary>A timestamped velocity of a body whose frame is 'body_frame_id', measured relative to the reference frame 'reference_frame_id', with the velocity and covariance both expressed in the basis of the observation frame 'header.frame_id'.  - If 'body_frame_id' and 'header.frame_id' are identical, the velocity and covariance are expressed in the body's own basis. This is functionally equivalent to the body-twist convention used by 'geometry_msgs/TwistStamped'.  This message is the covariance-bearing analogue of 'geometry_msgs/VelocityStamped'. </summary> */
	public record VelocityWithCovarianceStamped () {
		public std_msgs.Header header { get; set; }= new();
		public string body_frame_id { get; set; }= "";
		public string reference_frame_id { get; set; }= "";
		public TwistWithCovariance velocity { get; set; }= new();
	}
	
	 namespace msg {
		/** <summary>A timestamped velocity of a body whose frame is 'body_frame_id', measured relative to the reference frame 'reference_frame_id', with the velocity and covariance both expressed in the basis of the observation frame 'header.frame_id'.  - If 'body_frame_id' and 'header.frame_id' are identical, the velocity and covariance are expressed in the body's own basis. This is functionally equivalent to the body-twist convention used by 'geometry_msgs/TwistStamped'.  This message is the covariance-bearing analogue of 'geometry_msgs/VelocityStamped'. </summary> */
		public class VelocityWithCovarianceStampedMessage : BaseMessage {
			
			/** <summary>The path to the topic you are sending to.</summary> */
			public override string topic { get; set; }= "";
			/** <summary>The type of topic you are sending.</summary> */
			public override string msgType { get; set; }= "geometry_msgs/msg/VelocityWithCovarianceStamped";
			public geometry_msgs.VelocityWithCovarianceStamped data { get; set; }= new();
			public override string to_json(JsonSerializerOptions options = null) {
				return JsonSerializer.Serialize(this, options??defaultOptions);
			}
			
			public override VelocityWithCovarianceStampedMessage from_json(string json, JsonSerializerOptions options = null) {
				return JsonSerializer.Deserialize<VelocityWithCovarianceStampedMessage>(json, options??defaultOptions);
			}
		}
	}
}


