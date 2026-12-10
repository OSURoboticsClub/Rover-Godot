// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "rover2_control_interface/msg/CameraControlMessage",
//   "data": {
//      "cam_shoot": "bool",
//      "cam_zoom_in_full": "bool",
//      "cam_zoom_out_full": "bool",
//      "cam_zoom_in": "bool",
//      "cam_zoom_out": "bool",
//      "cam_change_view": "byte"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.rover2_control_interface{
    
    public record CameraControlMessage () {
        public bool cam_shoot { get; set; }= false;
        public bool cam_zoom_in_full { get; set; }= false;
        public bool cam_zoom_out_full { get; set; }= false;
        public bool cam_zoom_in { get; set; }= false;
        public bool cam_zoom_out { get; set; }= false;
        public byte cam_change_view { get; set; }= 0;
    }
    
     namespace msg {
        public class CameraControlMessage : BaseMessage {
            
            /** The path to the topic you are sending to. */
            public override string topic { get; set; }= "";
            /** The type of topic you are sending. */
            public override string msgType { get; set; }= "rover2_control_interface/msg/CameraControlMessage";
            public rover2_control_interface.CameraControlMessage data { get; set; }= new();
            public override string to_json(JsonSerializerOptions options = null) {
                return JsonSerializer.Serialize(this, options??defaultOptions);
            }
            
            public override CameraControlMessage from_json(string json, JsonSerializerOptions options = null) {
                return JsonSerializer.Deserialize<CameraControlMessage>(json, options??defaultOptions);
            }
        }
    }
}


