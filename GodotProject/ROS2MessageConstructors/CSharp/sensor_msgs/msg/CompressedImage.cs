// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "sensor_msgs/msg/CompressedImage",
//   "data": {
//      "header": {
//         "stamp": {
//            "sec": "int",
//            "nanosec": "uint"
//         },
//         "frame_id": "string"
//      },
//      "format": "string",
//      "data": "List<byte>"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.sensor_msgs{
    /** This message contains a compressed image. */
    
    public record CompressedImage () {
        /** Header timestamp should be acquisition time of image */
        public std_msgs.Header header { get; set; }= new();
        /** Specifies the format of the data */
        public string format { get; set; }= "";
        /** Compressed image buffer */
        public List<byte> data { get; set; }= new();
    }
    
     namespace msg {
        /** This message contains a compressed image. */
        
        public class CompressedImage : BaseMessage {
            
            /** The path to the topic you are sending to. */
            public override string topic { get; set; }= "";
            /** The type of topic you are sending. */
            public override string msgType { get; set; }= "sensor_msgs/msg/CompressedImage";
            public sensor_msgs.CompressedImage data { get; set; }= new();
            public override string to_json(JsonSerializerOptions options = null) {
                return JsonSerializer.Serialize(this, options??defaultOptions);
            }
            
            public override CompressedImage from_json(string json, JsonSerializerOptions options = null) {
                return JsonSerializer.Deserialize<CompressedImage>(json, options??defaultOptions);
            }
        }
    }
}


