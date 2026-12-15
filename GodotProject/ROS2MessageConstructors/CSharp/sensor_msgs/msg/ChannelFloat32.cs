// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "sensor_msgs/msg/ChannelFloat32",
//   "data": {
//      "name": "string",
//      "values": "List<float>"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.sensor_msgs{
    /** This message is used by the PointCloud message to hold optional data associated with each point in the cloud. The length of the values array should be the same as the length of the points array in the PointCloud, and each value should be associated with the corresponding point.  Channel names in existing practice include: "u", "v" - row and column (respectively) in the left stereo image. This is opposite to usual conventions but remains for historical reasons. The newer PointCloud2 message has no such problem. "rgb" - For point clouds produced by color stereo cameras. uint8 (R,G,B) values packed into the least significant 24 bits, in order. "intensity" - laser or pixel intensity. "distance" The channel name should give semantics of the channel (e.g. "intensity" instead of "value"). The values array should be 1-1 with the elements of the associated PointCloud. */
    
    public record ChannelFloat32 () {
        public string name { get; set; }= "";
        public List<float> values { get; set; }= new();
    }
    
     namespace msg {
        /** This message is used by the PointCloud message to hold optional data associated with each point in the cloud. The length of the values array should be the same as the length of the points array in the PointCloud, and each value should be associated with the corresponding point.  Channel names in existing practice include: "u", "v" - row and column (respectively) in the left stereo image. This is opposite to usual conventions but remains for historical reasons. The newer PointCloud2 message has no such problem. "rgb" - For point clouds produced by color stereo cameras. uint8 (R,G,B) values packed into the least significant 24 bits, in order. "intensity" - laser or pixel intensity. "distance" The channel name should give semantics of the channel (e.g. "intensity" instead of "value"). The values array should be 1-1 with the elements of the associated PointCloud. */
        
        public class ChannelFloat32 : BaseMessage {
            
            /** The path to the topic you are sending to. */
            public override string topic { get; set; }= "";
            /** The type of topic you are sending. */
            public override string msgType { get; set; }= "sensor_msgs/msg/ChannelFloat32";
            public sensor_msgs.ChannelFloat32 data { get; set; }= new();
            public override string to_json(JsonSerializerOptions options = null) {
                return JsonSerializer.Serialize(this, options??defaultOptions);
            }
            
            public override ChannelFloat32 from_json(string json, JsonSerializerOptions options = null) {
                return JsonSerializer.Deserialize<ChannelFloat32>(json, options??defaultOptions);
            }
        }
    }
}


