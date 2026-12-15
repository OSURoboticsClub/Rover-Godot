// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "sensor_msgs/msg/Range",
//   "data": {
//      "header": {
//         "stamp": {
//            "sec": "int",
//            "nanosec": "uint"
//         },
//         "frame_id": "string"
//      },
//      "ULTRASOUND=0": "byte",
//      "INFRARED=1": "byte",
//      "radiation_type": "byte",
//      "field_of_view": "float",
//      "min_range": "float",
//      "max_range": "float",
//      "range": "float",
//      "variance": "float"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.sensor_msgs{
    /** Single range reading from an active ranger that emits energy and reports one range reading that is valid along an arc at the distance measured. This message is  not appropriate for laser scanners. See the LaserScan message if you are working with a laser scanner.  This message also can represent a fixed-distance (binary) ranger.  This sensor will have min_range===max_range===distance of detection. These sensors follow REP 117 and will output -Inf if the object is detected and +Inf if the object is outside of the detection range. Radiation type enums If you want a value added to this list, send an email to the ros-users list */
    
    public record Range () {
        /** timestamp in the header is the time the ranger */
        public std_msgs.Header header { get; set; }= new();
        [JsonPropertyName("ULTRASOUND=0")]
        public byte ULTRASOUND_EQUALS_0 { get; set; }= 0;
        [JsonPropertyName("INFRARED=1")]
        public byte INFRARED_EQUALS_1 { get; set; }= 0;
        /** the type of radiation used by the sensor */
        public byte radiation_type { get; set; }= 0;
        /** the size of the arc that the distance reading is */
        public float field_of_view { get; set; }= 0.0f;
        /** minimum range value [m] */
        public float min_range { get; set; }= 0.0f;
        /** maximum range value [m] */
        public float max_range { get; set; }= 0.0f;
        /** range data [m] */
        public float range { get; set; }= 0.0f;
        /** variance of the range sensor */
        public float variance { get; set; }= 0.0f;
    }
    
     namespace msg {
        /** Single range reading from an active ranger that emits energy and reports one range reading that is valid along an arc at the distance measured. This message is  not appropriate for laser scanners. See the LaserScan message if you are working with a laser scanner.  This message also can represent a fixed-distance (binary) ranger.  This sensor will have min_range===max_range===distance of detection. These sensors follow REP 117 and will output -Inf if the object is detected and +Inf if the object is outside of the detection range. Radiation type enums If you want a value added to this list, send an email to the ros-users list */
        
        public class Range : BaseMessage {
            
            /** The path to the topic you are sending to. */
            public override string topic { get; set; }= "";
            /** The type of topic you are sending. */
            public override string msgType { get; set; }= "sensor_msgs/msg/Range";
            public sensor_msgs.Range data { get; set; }= new();
            public override string to_json(JsonSerializerOptions options = null) {
                return JsonSerializer.Serialize(this, options??defaultOptions);
            }
            
            public override Range from_json(string json, JsonSerializerOptions options = null) {
                return JsonSerializer.Deserialize<Range>(json, options??defaultOptions);
            }
        }
    }
}


