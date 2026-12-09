// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "sensor_msgs/msg/PointField",
//   "data": {
//      "INT8": "byte",
//      "UINT8": "byte",
//      "INT16": "byte",
//      "UINT16": "byte",
//      "INT32": "byte",
//      "UINT32": "byte",
//      "FLOAT32": "byte",
//      "FLOAT64": "byte",
//      "name": "string",
//      "offset": "uint",
//      "datatype": "byte",
//      "count": "uint"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.sensor_msgs{
    /** This message holds the description of one point entry in the PointCloud2 message format. Common PointField names are x, y, z, intensity, rgb, rgba */
    
    public record PointField () {
        public byte INT8 { get; set; }= 0;
        public byte UINT8 { get; set; }= 0;
        public byte INT16 { get; set; }= 0;
        public byte UINT16 { get; set; }= 0;
        public byte INT32 { get; set; }= 0;
        public byte UINT32 { get; set; }= 0;
        public byte FLOAT32 { get; set; }= 0;
        public byte FLOAT64 { get; set; }= 0;
        /** Name of field */
        public string name { get; set; }= "";
        /** Offset from start of point struct */
        public uint offset { get; set; }= 0;
        /** Datatype enumeration, see above */
        public byte datatype { get; set; }= 0;
        /** How many elements in the field */
        public uint count { get; set; }= 0;
    }
    
     namespace msg {
        /** This message holds the description of one point entry in the PointCloud2 message format. Common PointField names are x, y, z, intensity, rgb, rgba */
        
        public class PointField : BaseMessage {
            
            /** The path to the topic you are sending to. */
            public override string topic { get; set; }= "";
            /** The type of topic you are sending. */
            public override string msgType { get; set; }= "sensor_msgs/msg/PointField";
            public sensor_msgs.PointField data { get; set; }= new();
            public override string to_json(JsonSerializerOptions options = null) {
                return JsonSerializer.Serialize(this, options??defaultOptions);
            }
            
            public override PointField from_json(string json, JsonSerializerOptions options = null) {
                return JsonSerializer.Deserialize<PointField>(json, options??defaultOptions);
            }
        }
    }
}


