// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "rover2_control_interface/msg/GPSStatusMessage",
//   "data": {
//      "rover_latitude": "double",
//      "rover_longitude": "double",
//      "astronaut_latitude": "float",
//      "astronaut_longitude": "float"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.rover2_control_interface{
    
    public record GPSStatusMessage () {
        public double rover_latitude { get; set; }= 0.0;
        public double rover_longitude { get; set; }= 0.0;
        public float astronaut_latitude { get; set; }= 0.0f;
        public float astronaut_longitude { get; set; }= 0.0f;
    }
    
     namespace msg {
        public class GPSStatusMessage : BaseMessage {
            
            /** The path to the topic you are sending to. */
            public override string topic { get; set; }= "";
            /** The type of topic you are sending. */
            public override string msgType { get; set; }= "rover2_control_interface/msg/GPSStatusMessage";
            public rover2_control_interface.GPSStatusMessage data { get; set; }= new();
            public override string to_json(JsonSerializerOptions options = null) {
                return JsonSerializer.Serialize(this, options??defaultOptions);
            }
            
            public override GPSStatusMessage from_json(string json, JsonSerializerOptions options = null) {
                return JsonSerializer.Deserialize<GPSStatusMessage>(json, options??defaultOptions);
            }
        }
    }
}


