// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "rover2_control_interface/msg/MiningStatusMessage",
//   "data": {
//      "probe_temp_c": "float",
//      "probe_moisture": "float",
//      "probe_loss_tangent": "float",
//      "probe_soil_elec_cond": "float",
//      "probe_real_dielec_perm": "float",
//      "probe_imag_dielec_perm": "float",
//      "motor_current_position": "int",
//      "linear_current_position": "int",
//      "temp1": "ushort",
//      "temp2": "ushort",
//      "motor_current": "float",
//      "linear_current": "float",
//      "switch1_out": "bool",
//      "switch2_out": "bool",
//      "homing_needed": "bool"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.rover2_control_interface{
    
    public record MiningStatusMessage () {
        public float probe_temp_c { get; set; }= 0.0f;
        public float probe_moisture { get; set; }= 0.0f;
        public float probe_loss_tangent { get; set; }= 0.0f;
        public float probe_soil_elec_cond { get; set; }= 0.0f;
        public float probe_real_dielec_perm { get; set; }= 0.0f;
        public float probe_imag_dielec_perm { get; set; }= 0.0f;
        public int motor_current_position { get; set; }= 0;
        public int linear_current_position { get; set; }= 0;
        public ushort temp1 { get; set; }= 0;
        public ushort temp2 { get; set; }= 0;
        public float motor_current { get; set; }= 0.0f;
        public float linear_current { get; set; }= 0.0f;
        public bool switch1_out { get; set; }= false;
        public bool switch2_out { get; set; }= false;
        public bool homing_needed { get; set; }= false;
    }
    
     namespace msg {
        public class MiningStatusMessage : BaseMessage {
            
            /** The path to the topic you are sending to. */
            public override string topic { get; set; }= "";
            /** The type of topic you are sending. */
            public override string msgType { get; set; }= "rover2_control_interface/msg/MiningStatusMessage";
            public rover2_control_interface.MiningStatusMessage data { get; set; }= new();
            public override string to_json(JsonSerializerOptions options = null) {
                return JsonSerializer.Serialize(this, options??defaultOptions);
            }
            
            public override MiningStatusMessage from_json(string json, JsonSerializerOptions options = null) {
                return JsonSerializer.Deserialize<MiningStatusMessage>(json, options??defaultOptions);
            }
        }
    }
}


