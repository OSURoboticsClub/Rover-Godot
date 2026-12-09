// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "sensor_msgs/msg/RelativeHumidity",
//   "data": {
//      "header": {
//         "stamp": {
//            "sec": "int",
//            "nanosec": "uint"
//         },
//         "frame_id": "string"
//      },
//      "relative_humidity": "double",
//      "variance": "double"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.sensor_msgs{
    /** Single reading from a relative humidity sensor. Defines the ratio of partial pressure of water vapor to the saturated vapor pressure at a temperature. */
    
    public record RelativeHumidity () {
        /** timestamp of the measurement */
        public std_msgs.Header header { get; set; }= new();
        /** Expression of the relative humidity */
        public double relative_humidity { get; set; }= 0.0;
        /** 0 is interpreted as variance unknown */
        public double variance { get; set; }= 0.0;
    }
    
     namespace msg {
        /** Single reading from a relative humidity sensor. Defines the ratio of partial pressure of water vapor to the saturated vapor pressure at a temperature. */
        
        public class RelativeHumidity : BaseMessage {
            
            /** The path to the topic you are sending to. */
            public override string topic { get; set; }= "";
            /** The type of topic you are sending. */
            public override string msgType { get; set; }= "sensor_msgs/msg/RelativeHumidity";
            public sensor_msgs.RelativeHumidity data { get; set; }= new();
            public override string to_json(JsonSerializerOptions options = null) {
                return JsonSerializer.Serialize(this, options??defaultOptions);
            }
            
            public override RelativeHumidity from_json(string json, JsonSerializerOptions options = null) {
                return JsonSerializer.Deserialize<RelativeHumidity>(json, options??defaultOptions);
            }
        }
    }
}


