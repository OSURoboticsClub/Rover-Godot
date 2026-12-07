// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "sensor_msgs/msg/JoyFeedback",
//   "data": {
//      "TYPE_LED": "byte",
//      "TYPE_RUMBLE": "byte",
//      "TYPE_BUZZER": "byte",
//      "type": "byte",
//      "id": "byte",
//      "intensity": "float"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.sensor_msgs{
	/** <summary>Declare of the type of feedback This will hold an id number for each type of each feedback. Example, the first led would be id=0, the second would be id=1 Intensity of the feedback, from 0.0 to 1.0, inclusive.  If device is actually binary, driver should treat 0<=x<0.5 as off, 0.5<=x<=1 as on. </summary> */
	public record JoyFeedback () {
		public byte TYPE_LED { get; set; }= 0;
		public byte TYPE_RUMBLE { get; set; }= 0;
		public byte TYPE_BUZZER { get; set; }= 0;
		public byte type { get; set; }= 0;
		public byte id { get; set; }= 0;
		public float intensity { get; set; }= 0.0f;
	}
	
	 namespace msg {
		/** <summary>Declare of the type of feedback This will hold an id number for each type of each feedback. Example, the first led would be id=0, the second would be id=1 Intensity of the feedback, from 0.0 to 1.0, inclusive.  If device is actually binary, driver should treat 0<=x<0.5 as off, 0.5<=x<=1 as on. </summary> */
		public class JoyFeedback : BaseMessage {
			
			/** <summary>The path to the topic you are sending to.</summary> */
			public override string topic { get; set; }= "";
			/** <summary>The type of topic you are sending.</summary> */
			public override string msgType { get; set; }= "sensor_msgs/msg/JoyFeedback";
			public sensor_msgs.JoyFeedback data { get; set; }= new();
			public override string to_json(JsonSerializerOptions options = null) {
				return JsonSerializer.Serialize(this, options??defaultOptions);
			}
			
			public override JoyFeedback from_json(string json, JsonSerializerOptions options = null) {
				return JsonSerializer.Deserialize<JoyFeedback>(json, options??defaultOptions);
			}
		}
	}
}


