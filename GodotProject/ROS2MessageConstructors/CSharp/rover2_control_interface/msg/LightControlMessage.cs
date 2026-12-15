// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "rover2_control_interface/msg/LightControlMessage",
//   "data": {
//      "light_mode": "byte"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.rover2_control_interface{
    /** 0 off, 1 infrared, 2 led */
    
    public record LightControlMessage () {
        public byte light_mode { get; set; }= 0;
    }
    
     namespace msg {
        /** 0 off, 1 infrared, 2 led */
        
        public class LightControlMessage : BaseMessage {
            
            /** The path to the topic you are sending to. */
            public override string topic { get; set; }= "";
            /** The type of topic you are sending. */
            public override string msgType { get; set; }= "rover2_control_interface/msg/LightControlMessage";
            public rover2_control_interface.LightControlMessage data { get; set; }= new();
            public override string to_json(JsonSerializerOptions options = null) {
                return JsonSerializer.Serialize(this, options??defaultOptions);
            }
            
            public override LightControlMessage from_json(string json, JsonSerializerOptions options = null) {
                return JsonSerializer.Deserialize<LightControlMessage>(json, options??defaultOptions);
            }
        }
    }
}


