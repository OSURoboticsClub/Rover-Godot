// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "sensor_msgs/msg/JoyFeedbackArray",
//   "data": {
//      "array": {
//         "TYPE_LED": "byte",
//         "TYPE_RUMBLE": "byte",
//         "TYPE_BUZZER": "byte",
//         "type": "byte",
//         "id": "byte",
//         "intensity": "float"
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
	/** <summary>This message publishes values for multiple feedback at once. </summary> */
	public record JoyFeedbackArray () {
		public List<JoyFeedback> array { get; set; }= new();
	}
	
	 namespace msg {
		/** <summary>This message publishes values for multiple feedback at once. </summary> */
		public class JoyFeedbackArray : BaseMessage {
			
			/** <summary>The path to the topic you are sending to.</summary> */
			public override string topic { get; set; }= "";
			/** <summary>The type of topic you are sending.</summary> */
			public override string msgType { get; set; }= "sensor_msgs/msg/JoyFeedbackArray";
			public sensor_msgs.JoyFeedbackArray data { get; set; }= new();
			public override string to_json(JsonSerializerOptions options = null) {
				return JsonSerializer.Serialize(this, options??defaultOptions);
			}
			
			public override JoyFeedbackArray from_json(string json, JsonSerializerOptions options = null) {
				return JsonSerializer.Deserialize<JoyFeedbackArray>(json, options??defaultOptions);
			}
		}
	}
}


