// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "sensor_msgs/msg/Joy",
//   "data": {
//      "header": {
//         "stamp": {
//            "sec": "int",
//            "nanosec": "uint"
//         },
//         "frame_id": "string"
//      },
//      "axes": "List<float>",
//      "buttons": "List<int>"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.sensor_msgs{
    /** Reports the state of a joystick's axes and buttons. The timestamp is the time at which data is received from the joystick. The axes measurements from a joystick. The buttons measurements from a joystick. */
    
    public record Joy () {
        public std_msgs.Header header { get; set; }= new();
        public List<float> axes { get; set; }= new();
        public List<int> buttons { get; set; }= new();
    }
    
     namespace msg {
        /** Reports the state of a joystick's axes and buttons. The timestamp is the time at which data is received from the joystick. The axes measurements from a joystick. The buttons measurements from a joystick. */
        
        public class Joy : BaseMessage {
            
            /** The path to the topic you are sending to. */
            public override string topic { get; set; }= "";
            /** The type of topic you are sending. */
            public override string msgType { get; set; }= "sensor_msgs/msg/Joy";
            public sensor_msgs.Joy data { get; set; }= new();
            public override string to_json(JsonSerializerOptions options = null) {
                return JsonSerializer.Serialize(this, options??defaultOptions);
            }
            
            public override Joy from_json(string json, JsonSerializerOptions options = null) {
                return JsonSerializer.Deserialize<Joy>(json, options??defaultOptions);
            }
        }
    }
}


