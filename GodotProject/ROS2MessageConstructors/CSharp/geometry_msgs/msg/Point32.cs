// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "geometry_msgs/msg/Point32",
//   "data": {
//      "x": "float",
//      "y": "float",
//      "z": "float"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.geometry_msgs{
    /** This contains the position of a point in free space(with 32 bits of precision). It is recommended to use Point wherever possible instead of Point32.  This recommendation is to promote interoperability.  This message is designed to take up less space when sending lots of points at once, as in the case of a PointCloud. */
    
    public record Point32 () {
        public float x { get; set; }= 0.0f;
        public float y { get; set; }= 0.0f;
        public float z { get; set; }= 0.0f;
    }
    
     namespace msg {
        /** This contains the position of a point in free space(with 32 bits of precision). It is recommended to use Point wherever possible instead of Point32.  This recommendation is to promote interoperability.  This message is designed to take up less space when sending lots of points at once, as in the case of a PointCloud. */
        
        public class Point32 : BaseMessage {
            
            /** The path to the topic you are sending to. */
            public override string topic { get; set; }= "";
            /** The type of topic you are sending. */
            public override string msgType { get; set; }= "geometry_msgs/msg/Point32";
            public geometry_msgs.Point32 data { get; set; }= new();
            public override string to_json(JsonSerializerOptions options = null) {
                return JsonSerializer.Serialize(this, options??defaultOptions);
            }
            
            public override Point32 from_json(string json, JsonSerializerOptions options = null) {
                return JsonSerializer.Deserialize<Point32>(json, options??defaultOptions);
            }
        }
    }
}


