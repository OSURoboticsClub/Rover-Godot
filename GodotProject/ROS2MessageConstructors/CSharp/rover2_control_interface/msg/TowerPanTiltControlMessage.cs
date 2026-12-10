// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "rover2_control_interface/msg/TowerPanTiltControlMessage",
//   "data": {
//      "should_center": "bool",
//      "relative_pan_adjustment": "short",
//      "relative_tilt_adjustment": "short",
//      "hitch_servo_positive": "bool",
//      "hitch_servo_negative": "bool"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.rover2_control_interface{
    
    public record TowerPanTiltControlMessage () {
        public bool should_center { get; set; }= false;
        public short relative_pan_adjustment { get; set; }= 0;
        public short relative_tilt_adjustment { get; set; }= 0;
        public bool hitch_servo_positive { get; set; }= false;
        public bool hitch_servo_negative { get; set; }= false;
    }
    
     namespace msg {
        public class TowerPanTiltControlMessage : BaseMessage {
            
            /** The path to the topic you are sending to. */
            public override string topic { get; set; }= "";
            /** The type of topic you are sending. */
            public override string msgType { get; set; }= "rover2_control_interface/msg/TowerPanTiltControlMessage";
            public rover2_control_interface.TowerPanTiltControlMessage data { get; set; }= new();
            public override string to_json(JsonSerializerOptions options = null) {
                return JsonSerializer.Serialize(this, options??defaultOptions);
            }
            
            public override TowerPanTiltControlMessage from_json(string json, JsonSerializerOptions options = null) {
                return JsonSerializer.Deserialize<TowerPanTiltControlMessage>(json, options??defaultOptions);
            }
        }
    }
}


