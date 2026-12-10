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
    /** This message is used to specify a region of interest within an image.  When used to specify the ROI setting of the camera when the image was taken, the height and width fields should either match the height and width fields for the associated image; or height = width = 0 indicates that the full resolution image was captured. True if a distinct rectified ROI should be calculated from the "raw" ROI in this message. Typically this should be False if the full image is captured (ROI not used), and True if a subwindow is captured (ROI used). */
    
    public record RegionOfInterest () {
        /** Leftmost pixel of the ROI */
        public uint x_offset { get; set; }= 0;
        /** Topmost pixel of the ROI */
        public uint y_offset { get; set; }= 0;
        /** Height of ROI */
        public uint height { get; set; }= 0;
        /** Width of ROI */
        public uint width { get; set; }= 0;
        public bool do_rectify { get; set; }= false;
    }
    
     namespace msg {
        /** This message is used to specify a region of interest within an image.  When used to specify the ROI setting of the camera when the image was taken, the height and width fields should either match the height and width fields for the associated image; or height = width = 0 indicates that the full resolution image was captured. True if a distinct rectified ROI should be calculated from the "raw" ROI in this message. Typically this should be False if the full image is captured (ROI not used), and True if a subwindow is captured (ROI used). */
        
        public class RegionOfInterest : BaseMessage {
            
            /** The path to the topic you are sending to. */
            public override string topic { get; set; }= "";
            /** The type of topic you are sending. */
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


