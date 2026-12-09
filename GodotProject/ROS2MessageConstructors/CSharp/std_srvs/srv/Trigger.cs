// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "service": "",
//   "srvType": "std_srvs/srv/Trigger",
//   "request": {},
//   "response": {
//      "success": "bool",
//      "message": "string"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.std_srvs.srv;

public class Trigger : BaseService {
    public record Request () {
    }
    
    public record Response () {
        /** indicate successful run of triggered service */
        public bool success { get; set; }= false;
        /** informational, e.g. for error messages */
        public string message { get; set; }= "";
    }
    
    
    /** The path to the service you are sending to. */
    public override string service { get; set; }= "";
    /** The type of service you are sending. */
    public override string srvType { get; set; }= "std_srvs/srv/Trigger";
    public Request request { get; set; }= null;
    public Response response { get; set; }= null;
    public override string to_json(JsonSerializerOptions options = null) {
        return JsonSerializer.Serialize(this, options??defaultOptions);
    }
    
    public override Trigger from_json(string json, JsonSerializerOptions options = null) {
        return JsonSerializer.Deserialize<Trigger>(json, options??defaultOptions);
    }
}


