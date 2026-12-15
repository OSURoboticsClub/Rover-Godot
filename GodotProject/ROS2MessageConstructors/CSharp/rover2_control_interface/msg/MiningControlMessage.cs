// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "rover2_control_interface/msg/MiningControlMessage",
//   "data": {
//      "motor_set_position_positive": "int",
//      "motor_set_position_negative": "int",
//      "motor_set_position_absolute": "int",
//      "motor_go_home": "bool",
//      "motor_stop": "bool",
//      "linear_set_position_positive": "int",
//      "linear_set_position_negative": "int",
//      "linear_set_position_absolute": "int",
//      "linear_stop": "bool",
//      "servo1_target": "ushort",
//      "servo2_target": "ushort",
//      "probe_take_reading": "bool",
//      "overtravel": "bool",
//      "compartment": "byte"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.rover2_control_interface{
    
    public record MiningControlMessage () {
        public int motor_set_position_positive { get; set; }= 0;
        public int motor_set_position_negative { get; set; }= 0;
        public int motor_set_position_absolute { get; set; }= 0;
        public bool motor_go_home { get; set; }= false;
        public bool motor_stop { get; set; }= false;
        public int linear_set_position_positive { get; set; }= 0;
        public int linear_set_position_negative { get; set; }= 0;
        public int linear_set_position_absolute { get; set; }= 0;
        public bool linear_stop { get; set; }= false;
        public ushort servo1_target { get; set; }= 0;
        public ushort servo2_target { get; set; }= 0;
        public bool probe_take_reading { get; set; }= false;
        public bool overtravel { get; set; }= false;
        public byte compartment { get; set; }= 0;
    }
    
     namespace msg {
        public class MiningControlMessage : BaseMessage {
            
            /** The path to the topic you are sending to. */
            public override string topic { get; set; }= "";
            /** The type of topic you are sending. */
            public override string msgType { get; set; }= "rover2_control_interface/msg/MiningControlMessage";
            public rover2_control_interface.MiningControlMessage data { get; set; }= new();
            public override string to_json(JsonSerializerOptions options = null) {
                return JsonSerializer.Serialize(this, options??defaultOptions);
            }
            
            public override MiningControlMessage from_json(string json, JsonSerializerOptions options = null) {
                return JsonSerializer.Deserialize<MiningControlMessage>(json, options??defaultOptions);
            }
        }
    }
}


