// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "rover2_control_interface/msg/GripperStatusMessage",
//   "data": {
//      "position_raw": "ushort",
//      "current": "ushort",
//      "temp": "ushort",
//      "distance": "ushort",
//      "light_on": "bool",
//      "laser_on": "bool"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.rover2_control_interface{
    
    public record GripperStatusMessage () {
        public ushort position_raw { get; set; }= 0;
        public ushort current { get; set; }= 0;
        public ushort temp { get; set; }= 0;
        public ushort distance { get; set; }= 0;
        public bool light_on { get; set; }= false;
        public bool laser_on { get; set; }= false;
    }
    
     namespace msg {
        public class GripperStatusMessage : BaseMessage {
            
            /** The path to the topic you are sending to. */
            public override string topic { get; set; }= "";
            /** The type of topic you are sending. */
            public override string msgType { get; set; }= "rover2_control_interface/msg/GripperStatusMessage";
            public rover2_control_interface.GripperStatusMessage data { get; set; }= new();
            public override string to_json(JsonSerializerOptions options = null) {
                return JsonSerializer.Serialize(this, options??defaultOptions);
            }
            
            public override GripperStatusMessage from_json(string json, JsonSerializerOptions options = null) {
                return JsonSerializer.Deserialize<GripperStatusMessage>(json, options??defaultOptions);
            }
        }
    }
}


