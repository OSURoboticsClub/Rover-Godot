// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "service": "",
//   "srvType": "rover2_control_interface/srv/HeistMechanismService",
//   "request": {
//      "command": [
//         "byte",
//         "0"
//      ],
//      "message": [
//         "string",
//         "\"\""
//      ]
//   },
//   "response": {
//      "success": [
//         "bool",
//         "false"
//      ],
//      "result_msg": [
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
	/** <summary>The path to the service you are sending to.</summary> */
	public override string service { get; set; }= "";
	/** <summary>The type of service you are sending.</summary> */
	public override string srvType { get; set; }= "rover2_control_interface/srv/HeistMechanismService";
	public Request request { get; set; }= new();
	public Response response { get; set; }= new();
	public HeistMechanismService(){}
	public override string to_json() {
		return JsonSerializer.Serialize(this);
	}
	public override HeistMechanismService from_json(string json) {
		return JsonSerializer.Deserialize<HeistMechanismService>(json);
	}
}


