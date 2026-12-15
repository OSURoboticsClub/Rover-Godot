// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "rover2_control_interface/msg/DriveStatusMessage",
//   "data": {
//      "first_motor_connected": "bool",
//      "second_motor_connected": "bool",
//      "third_motor_connected": "bool",
//      "first_motor_current": "float",
//      "second_motor_current": "float",
//      "third_motor_current": "float",
//      "first_motor_fault": "bool",
//      "second_motor_fault": "bool",
//      "third_motor_fault": "bool",
//      "first_motor_temp": "float",
//      "second_motor_temp": "float",
//      "third_motor_temp": "float"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.rover2_control_interface{
    
    public record DriveStatusMessage () {
        public bool first_motor_connected { get; set; }= false;
        public bool second_motor_connected { get; set; }= false;
        public bool third_motor_connected { get; set; }= false;
        public float first_motor_current { get; set; }= 0.0f;
        public float second_motor_current { get; set; }= 0.0f;
        public float third_motor_current { get; set; }= 0.0f;
        public bool first_motor_fault { get; set; }= false;
        public bool second_motor_fault { get; set; }= false;
        public bool third_motor_fault { get; set; }= false;
        public float first_motor_temp { get; set; }= 0.0f;
        public float second_motor_temp { get; set; }= 0.0f;
        public float third_motor_temp { get; set; }= 0.0f;
    }
    
     namespace msg {
        public class DriveStatusMessage : BaseMessage {
            
            /** The path to the topic you are sending to. */
            public override string topic { get; set; }= "";
            /** The type of topic you are sending. */
            public override string msgType { get; set; }= "rover2_control_interface/msg/DriveStatusMessage";
            public rover2_control_interface.DriveStatusMessage data { get; set; }= new();
            public override string to_json(JsonSerializerOptions options = null) {
                return JsonSerializer.Serialize(this, options??defaultOptions);
            }
            
            public override DriveStatusMessage from_json(string json, JsonSerializerOptions options = null) {
                return JsonSerializer.Deserialize<DriveStatusMessage>(json, options??defaultOptions);
            }
        }
    }
}


