// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "service": "",
//   "srvType": "example_interfaces/srv/AddTwoInts",
//   "request": {
//      "a": "long",
//      "b": "long"
//   },
//   "response": {
//      "sum": "long"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.example_interfaces.srv;

public class AddTwoInts : BaseService {
    public record Request () {
        public long a { get; set; }= 0;
        public long b { get; set; }= 0;
    }
    
    public record Response () {
        public long sum { get; set; }= 0;
    }
    
    
    /** The path to the service you are sending to. */
    public override string service { get; set; }= "";
    /** The type of service you are sending. */
    public override string srvType { get; set; }= "example_interfaces/srv/AddTwoInts";
    public Request request { get; set; }= null;
    public Response response { get; set; }= null;
    public override string to_json(JsonSerializerOptions options = null) {
        return JsonSerializer.Serialize(this, options??defaultOptions);
    }
    
    public override AddTwoInts from_json(string json, JsonSerializerOptions options = null) {
        return JsonSerializer.Deserialize<AddTwoInts>(json, options??defaultOptions);
    }
}


