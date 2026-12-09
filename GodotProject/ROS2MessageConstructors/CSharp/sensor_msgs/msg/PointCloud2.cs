// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "sensor_msgs/msg/PointCloud2",
//   "data": {
//      "header": {
//         "stamp": {
//            "sec": "int",
//            "nanosec": "uint"
//         },
//         "frame_id": "string"
//      },
//      "height": "uint",
//      "width": "uint",
//      "fields": {
//         "INT8": "byte",
//         "UINT8": "byte",
//         "INT16": "byte",
//         "UINT16": "byte",
//         "INT32": "byte",
//         "UINT32": "byte",
//         "FLOAT32": "byte",
//         "FLOAT64": "byte",
//         "name": "string",
//         "offset": "uint",
//         "datatype": "byte",
//         "count": "uint"
//      },
//      "is_bigendian": "bool",
//      "point_step": "uint",
//      "row_step": "uint",
//      "data": "List<byte>",
//      "is_dense": "bool"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.sensor_msgs{
    /** This message holds a collection of N-dimensional points, which may contain additional information such as normals, intensity, etc. The point data is stored as a binary blob, its layout described by the contents of the "fields" array.  The point cloud data may be organized 2d (image-like) or 1d (unordered). Point clouds organized as 2d images may be produced by camera depth sensors such as stereo or time-of-flight. Time of sensor data acquisition, and the coordinate frame ID (for 3d points). 2D structure of the point cloud. If the cloud is unordered, height is 1 and width is the length of the point cloud. Describes the channels and their layout in the binary data blob. */
    
    public record PointCloud2 () {
        public std_msgs.Header header { get; set; }= new();
        public uint height { get; set; }= 0;
        public uint width { get; set; }= 0;
        public List<PointField> fields { get; set; }= new();
        /** Is this data bigendian? */
        public bool is_bigendian { get; set; }= false;
        /** Length of a point in bytes */
        public uint point_step { get; set; }= 0;
        /** Length of a row in bytes */
        public uint row_step { get; set; }= 0;
        /** Actual point data, size is (row_step*height) */
        public List<byte> data { get; set; }= new();
        /** True if there are no invalid points */
        public bool is_dense { get; set; }= false;
    }
    
     namespace msg {
        /** This message holds a collection of N-dimensional points, which may contain additional information such as normals, intensity, etc. The point data is stored as a binary blob, its layout described by the contents of the "fields" array.  The point cloud data may be organized 2d (image-like) or 1d (unordered). Point clouds organized as 2d images may be produced by camera depth sensors such as stereo or time-of-flight. Time of sensor data acquisition, and the coordinate frame ID (for 3d points). 2D structure of the point cloud. If the cloud is unordered, height is 1 and width is the length of the point cloud. Describes the channels and their layout in the binary data blob. */
        
        public class PointCloud2 : BaseMessage {
            
            /** The path to the topic you are sending to. */
            public override string topic { get; set; }= "";
            /** The type of topic you are sending. */
            public override string msgType { get; set; }= "sensor_msgs/msg/PointCloud2";
            public sensor_msgs.PointCloud2 data { get; set; }= new();
            public override string to_json(JsonSerializerOptions options = null) {
                return JsonSerializer.Serialize(this, options??defaultOptions);
            }
            
            public override PointCloud2 from_json(string json, JsonSerializerOptions options = null) {
                return JsonSerializer.Deserialize<PointCloud2>(json, options??defaultOptions);
            }
        }
    }
}


