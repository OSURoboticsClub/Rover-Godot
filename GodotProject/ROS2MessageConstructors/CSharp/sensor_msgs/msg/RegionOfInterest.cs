// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "sensor_msgs/msg/RegionOfInterest",
//   "data": {
//      "x_offset": "uint",
//      "y_offset": "uint",
//      "height": "uint",
//      "width": "uint",
//      "do_rectify": "bool"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.sensor_msgs{
	/** <summary>This message is used to specify a region of interest within an image.  When used to specify the ROI setting of the camera when the image was taken, the height and width fields should either match the height and width fields for the associated image; or height = width = 0 indicates that the full resolution image was captured. True if a distinct rectified ROI should be calculated from the "raw" ROI in this message. Typically this should be False if the full image is captured (ROI not used), and True if a subwindow is captured (ROI used). </summary> */
	public record RegionOfInterest () {
		/** <summary>Leftmost pixel of the ROI</summary> */
		public uint x_offset { get; set; }= 0;
		/** <summary>Topmost pixel of the ROI</summary> */
		public uint y_offset { get; set; }= 0;
		/** <summary>Height of ROI</summary> */
		public uint height { get; set; }= 0;
		/** <summary>Width of ROI</summary> */
		public uint width { get; set; }= 0;
		public bool do_rectify { get; set; }= false;
	}
	
	 namespace msg {
		/** <summary>This message is used to specify a region of interest within an image.  When used to specify the ROI setting of the camera when the image was taken, the height and width fields should either match the height and width fields for the associated image; or height = width = 0 indicates that the full resolution image was captured. True if a distinct rectified ROI should be calculated from the "raw" ROI in this message. Typically this should be False if the full image is captured (ROI not used), and True if a subwindow is captured (ROI used). </summary> */
		public class RegionOfInterest : BaseMessage {
			
			/** <summary>The path to the topic you are sending to.</summary> */
			public override string topic { get; set; }= "";
			/** <summary>The type of topic you are sending.</summary> */
			public override string msgType { get; set; }= "sensor_msgs/msg/RegionOfInterest";
			public sensor_msgs.RegionOfInterest data { get; set; }= new();
			public override string to_json(JsonSerializerOptions options = null) {
				return JsonSerializer.Serialize(this, options??defaultOptions);
			}
			
			public override RegionOfInterest from_json(string json, JsonSerializerOptions options = null) {
				return JsonSerializer.Deserialize<RegionOfInterest>(json, options??defaultOptions);
			}
		}
	}
}


