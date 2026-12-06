// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "service": "",
//   "srvType": "std_srvs/srv/SetBool",
//   "request": {
//      "data": [
//         "bool",
//         "false"
//      ]
//   },
//   "response": {
//      "success": [
//         "bool",
//         "false"
//      ],
//      "message": [
//         "string",
//         "\"\""
//      ]
//   }
//}


using Godot;
using System.Text.Json;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.std_srvs.srv;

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
	public override string srvType { get; set; }= "std_srvs/srv/SetBool";
	public Request request { get; set; }= new();
	public Response response { get; set; }= new();
	public SetBool(){}
	public override string to_json() {
		return JsonSerializer.Serialize(this);
	}
	public override SetBool from_json(string json) {
		return JsonSerializer.Deserialize<SetBool>(json);
	}
}


