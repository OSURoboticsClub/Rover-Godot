// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "service": "",
//   "srvType": "rover2_control_interface/srv/HeistMechanismService",
//   "request": {
//      "command": "byte",
//      "message": "string"
//   },
//   "response": {
//      "success": "bool",
//      "result_msg": "string"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.rover2_control_interface.srv;

public class HeistMechanismService : BaseService {
    public record Request () {
        public byte command { get; set; }= 0;
        public string message { get; set; }= "";
    }
    
    public record Response () {
        public bool success { get; set; }= false;
        public string result_msg { get; set; }= "";
    }
    
    
    /** The path to the service you are sending to. */
    public override string service { get; set; }= "";
    /** The type of service you are sending. */
    public override string srvType { get; set; }= "rover2_control_interface/srv/HeistMechanismService";
    public Request request { get; set; }= null;
    public Response response { get; set; }= null;
    public override string to_json(JsonSerializerOptions options = null) {
        return JsonSerializer.Serialize(this, options??defaultOptions);
    }
    
    public override HeistMechanismService from_json(string json, JsonSerializerOptions options = null) {
        return JsonSerializer.Deserialize<HeistMechanismService>(json, options??defaultOptions);
    }
}


