// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "geometry_msgs/msg/Polygon",
//   "data": {
//      "points": {
//         "x": "float",
//         "y": "float",
//         "z": "float"
//      }
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.geometry_msgs{
    /** A specification of a polygon where the first and last points are assumed to be connected */
    
    public record Polygon () {
        public List<Point32> points { get; set; }= new();
    }
    
     namespace msg {
        /** A specification of a polygon where the first and last points are assumed to be connected */
        
        public class Polygon : BaseMessage {
            
            /** The path to the topic you are sending to. */
            public override string topic { get; set; }= "";
            /** The type of topic you are sending. */
            public override string msgType { get; set; }= "geometry_msgs/msg/Polygon";
            public geometry_msgs.Polygon data { get; set; }= new();
            public override string to_json(JsonSerializerOptions options = null) {
                return JsonSerializer.Serialize(this, options??defaultOptions);
            }
            
            public override Polygon from_json(string json, JsonSerializerOptions options = null) {
                return JsonSerializer.Deserialize<Polygon>(json, options??defaultOptions);
            }
        }
    }
}


