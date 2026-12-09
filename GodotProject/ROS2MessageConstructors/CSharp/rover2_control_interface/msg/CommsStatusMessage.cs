// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "rover2_control_interface/msg/CommsStatusMessage",
//   "data": {
//      "signal_level": "int",
//      "noise_level": "int",
//      "frequency": "int",
//      "channel": "int",
//      "rxmcs": "string",
//      "txmcs": "string",
//      "rxbitrate": "float",
//      "txbitrate": "float",
//      "txpower": "float",
//      "channel_width": "int",
//      "connected_to_target": "bool"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.rover2_control_interface{
    
    public record CommsStatusMessage () {
        public int signal_level { get; set; }= 0;
        public int noise_level { get; set; }= 0;
        public int frequency { get; set; }= 0;
        public int channel { get; set; }= 0;
        public string rxmcs { get; set; }= "";
        public string txmcs { get; set; }= "";
        public float rxbitrate { get; set; }= 0.0f;
        public float txbitrate { get; set; }= 0.0f;
        public float txpower { get; set; }= 0.0f;
        public int channel_width { get; set; }= 0;
        public bool connected_to_target { get; set; }= false;
    }
    
     namespace msg {
        public class CommsStatusMessage : BaseMessage {
            
            /** The path to the topic you are sending to. */
            public override string topic { get; set; }= "";
            /** The type of topic you are sending. */
            public override string msgType { get; set; }= "rover2_control_interface/msg/CommsStatusMessage";
            public rover2_control_interface.CommsStatusMessage data { get; set; }= new();
            public override string to_json(JsonSerializerOptions options = null) {
                return JsonSerializer.Serialize(this, options??defaultOptions);
            }
            
            public override CommsStatusMessage from_json(string json, JsonSerializerOptions options = null) {
                return JsonSerializer.Deserialize<CommsStatusMessage>(json, options??defaultOptions);
            }
        }
    }
}


