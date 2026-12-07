// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "service": "",
//   "srvType": "example_interfaces/srv/SetBool",
//   "request": {
//      "data": "bool"
//   },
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

namespace ROS2Messages.example_interfaces.srv;

/** <summary>This is an example of a service to set a boolean value. This can be used for testing but a semantically meaningful one should be created to be built upon. </summary> */
public class SetBool : BaseService {
	public record Request () {
		/** <summary>e.g. for hardware enabling / disabling</summary> */
		public bool data { get; set; }= false;
	}
	
	public record Response () {
		/** <summary>indicate successful run of triggered service</summary> */
		public bool success { get; set; }= false;
		/** <summary>informational, e.g. for error messages</summary> */
		public string message { get; set; }= "";
	}
	
	
	/** <summary>The path to the service you are sending to.</summary> */
	public override string service { get; set; }= "";
	/** <summary>The type of service you are sending.</summary> */
	public override string srvType { get; set; }= "example_interfaces/srv/SetBool";
	public Request request { get; set; }= null;
	public Response response { get; set; }= null;
	public override string to_json(JsonSerializerOptions options = null) {
		return JsonSerializer.Serialize(this, options??defaultOptions);
	}
	
	public override SetBool from_json(string json, JsonSerializerOptions options = null) {
		return JsonSerializer.Deserialize<SetBool>(json, options??defaultOptions);
	}
}


