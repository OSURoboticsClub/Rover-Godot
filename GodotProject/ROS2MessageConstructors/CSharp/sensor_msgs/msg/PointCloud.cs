// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "sensor_msgs/msg/PointCloud",
//   "data": {
//      "header": {
//         "stamp": {
//            "sec": "int",
//            "nanosec": "uint"
//         },
//         "frame_id": "string"
//      },
//      "points": {
//         "x": "float",
//         "y": "float",
//         "z": "float"
//      },
//      "channels": {
//         "name": "string",
//         "values": "List<float>"
//      }
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.sensor_msgs{
    /** # THIS MESSAGE IS DEPRECATED AS OF FOXY # Please use sensor_msgs/PointCloud2 This message holds a collection of 3d points, plus optional additional information about each point. Time of sensor data acquisition, coordinate frame ID. Array of 3d points. Each Point32 should be interpreted as a 3d point in the frame given in the header. Each channel should have the same number of elements as points array, and the data in each channel should correspond 1:1 with each point. Channel names in common practice are listed in ChannelFloat32.msg. */
    
    public record PointCloud () {
        public std_msgs.Header header { get; set; }= new();
        public List<geometry_msgs.Point32> points { get; set; }= new();
        public List<ChannelFloat32> channels { get; set; }= new();
    }
    
     namespace msg {
        /** # THIS MESSAGE IS DEPRECATED AS OF FOXY # Please use sensor_msgs/PointCloud2 This message holds a collection of 3d points, plus optional additional information about each point. Time of sensor data acquisition, coordinate frame ID. Array of 3d points. Each Point32 should be interpreted as a 3d point in the frame given in the header. Each channel should have the same number of elements as points array, and the data in each channel should correspond 1:1 with each point. Channel names in common practice are listed in ChannelFloat32.msg. */
        
        public class PointCloud : BaseMessage {
            
            /** The path to the topic you are sending to. */
            public override string topic { get; set; }= "";
            /** The type of topic you are sending. */
            public override string msgType { get; set; }= "sensor_msgs/msg/PointCloud";
            public sensor_msgs.PointCloud data { get; set; }= new();
            public override string to_json(JsonSerializerOptions options = null) {
                return JsonSerializer.Serialize(this, options??defaultOptions);
            }
            
            public override PointCloud from_json(string json, JsonSerializerOptions options = null) {
                return JsonSerializer.Deserialize<PointCloud>(json, options??defaultOptions);
            }
        }
    }
}


