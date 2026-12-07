// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "service": "",
//   "srvType": "sensor_msgs/srv/SetCameraInfo",
//   "request": {
//      "camera_info": {
//         "header": {
//            "stamp": {
//               "sec": "int",
//               "nanosec": "uint"
//            },
//            "frame_id": "string"
//         },
//         "height": "uint",
//         "width": "uint",
//         "distortion_model": "string",
//         "d": "List<double>",
//         "k": "List<double>",
//         "r": "List<double>",
//         "p": "List<double>",
//         "binning_x": "uint",
//         "binning_y": "uint",
//         "roi": {
//            "x_offset": "uint",
//            "y_offset": "uint",
//            "height": "uint",
//            "width": "uint",
//            "do_rectify": "bool"
//         }
//      }
//   },
//   "response": {
//      "success": "bool",
//      "status_message": "string"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.sensor_msgs.srv;

/** <summary>This service requests that a camera stores the given CameraInfo as that camera's calibration information.  The width and height in the camera_info field should match what the camera is currently outputting on its camera_info topic, and the camera will assume that the region of the imager that is being referred to is the region that the camera is currently capturing. </summary> */
public class SetCameraInfo : BaseService {
	public record Request () {
		/** <summary>The camera_info to store</summary> */
		public sensor_msgs.CameraInfo camera_info { get; set; }= new();
	}
	
	public record Response () {
		/** <summary>True if the call succeeded</summary> */
		public bool success { get; set; }= false;
		/** <summary>Used to give details about success</summary> */
		public string status_message { get; set; }= "";
	}
	
	
	/** <summary>The path to the service you are sending to.</summary> */
	public override string service { get; set; }= "";
	/** <summary>The type of service you are sending.</summary> */
	public override string srvType { get; set; }= "sensor_msgs/srv/SetCameraInfo";
	public Request request { get; set; }= null;
	public Response response { get; set; }= null;
	public override string to_json(JsonSerializerOptions options = null) {
		return JsonSerializer.Serialize(this, options??defaultOptions);
	}
	
	public override SetCameraInfo from_json(string json, JsonSerializerOptions options = null) {
		return JsonSerializer.Deserialize<SetCameraInfo>(json, options??defaultOptions);
	}
}


