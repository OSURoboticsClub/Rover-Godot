// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "rover2_control_interface/msg/OdrivePanTiltControlMessage",
//   "data": {
//      "go_home": "bool",
//      "is_angle": "bool",
//      "stabalize": "bool",
//      "pitch": "float",
//      "yaw": "float",
//      "roll": "float"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.rover2_control_interface{
    /** States Motor Values */
    
    public record OdrivePanTiltControlMessage () {
        public bool go_home { get; set; }= false;
        public bool is_angle { get; set; }= false;
        public bool stabalize { get; set; }= false;
        public float pitch { get; set; }= 0.0f;
        public float yaw { get; set; }= 0.0f;
        public float roll { get; set; }= 0.0f;
    }
    
     namespace msg {
        /** States Motor Values */
        
        public class OdrivePanTiltControlMessage : BaseMessage {
            
            /** The path to the topic you are sending to. */
            public override string topic { get; set; }= "";
            /** The type of topic you are sending. */
            public override string msgType { get; set; }= "rover2_control_interface/msg/OdrivePanTiltControlMessage";
            public rover2_control_interface.OdrivePanTiltControlMessage data { get; set; }= new();
            public override string to_json(JsonSerializerOptions options = null) {
                return JsonSerializer.Serialize(this, options??defaultOptions);
            }
            
            public override OdrivePanTiltControlMessage from_json(string json, JsonSerializerOptions options = null) {
                return JsonSerializer.Deserialize<OdrivePanTiltControlMessage>(json, options??defaultOptions);
            }
        }
    }
}


