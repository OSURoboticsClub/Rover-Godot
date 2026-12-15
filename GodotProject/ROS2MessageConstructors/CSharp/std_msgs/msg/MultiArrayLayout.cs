// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "std_msgs/msg/MultiArrayLayout",
//   "data": {
//      "dim": {
//         "label": "string",
//         "size": "uint",
//         "stride": "uint"
//      },
//      "data_offset": "uint"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.std_msgs{
    /** This was originally provided as an example message. It is deprecated as of Foxy It is recommended to create your own semantically meaningful message. However if you would like to continue using this please use the equivalent in example_msgs. The multiarray declares a generic multi-dimensional array of a particular data type.  Dimensions are ordered from outer most to inner most.  Accessors should ALWAYS be written in terms of dimension stride and specified outer-most dimension first.  multiarray(i,j,k) = data[data_offset + dim_stride[1]*i + dim_stride[2]*j + k]  A standard, 3-channel 640x480 image with interleaved color channels would be specified as:  dim[0].label  = "height" dim[0].size   = 480 dim[0].stride = 3*640*480 = 921600  (note dim[0] stride is just size of image) dim[1].label  = "width" dim[1].size   = 640 dim[1].stride = 3*640 = 1920 dim[2].label  = "channel" dim[2].size   = 3 dim[2].stride = 3  multiarray(i,j,k) refers to the ith row, jth column, and kth channel. */
    
    public record MultiArrayLayout () {
        /** Array of dimension properties */
        public List<MultiArrayDimension> dim { get; set; }= new();
        /** padding bytes at front of data */
        public uint data_offset { get; set; }= 0;
    }
    
     namespace msg {
        /** This was originally provided as an example message. It is deprecated as of Foxy It is recommended to create your own semantically meaningful message. However if you would like to continue using this please use the equivalent in example_msgs. The multiarray declares a generic multi-dimensional array of a particular data type.  Dimensions are ordered from outer most to inner most.  Accessors should ALWAYS be written in terms of dimension stride and specified outer-most dimension first.  multiarray(i,j,k) = data[data_offset + dim_stride[1]*i + dim_stride[2]*j + k]  A standard, 3-channel 640x480 image with interleaved color channels would be specified as:  dim[0].label  = "height" dim[0].size   = 480 dim[0].stride = 3*640*480 = 921600  (note dim[0] stride is just size of image) dim[1].label  = "width" dim[1].size   = 640 dim[1].stride = 3*640 = 1920 dim[2].label  = "channel" dim[2].size   = 3 dim[2].stride = 3  multiarray(i,j,k) refers to the ith row, jth column, and kth channel. */
        
        public class MultiArrayLayout : BaseMessage {
            
            /** The path to the topic you are sending to. */
            public override string topic { get; set; }= "";
            /** The type of topic you are sending. */
            public override string msgType { get; set; }= "std_msgs/msg/MultiArrayLayout";
            public std_msgs.MultiArrayLayout data { get; set; }= new();
            public override string to_json(JsonSerializerOptions options = null) {
                return JsonSerializer.Serialize(this, options??defaultOptions);
            }
            
            public override MultiArrayLayout from_json(string json, JsonSerializerOptions options = null) {
                return JsonSerializer.Deserialize<MultiArrayLayout>(json, options??defaultOptions);
            }
        }
    }
}


