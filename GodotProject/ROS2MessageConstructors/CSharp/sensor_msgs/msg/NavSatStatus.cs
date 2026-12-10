// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "sensor_msgs/msg/NavSatStatus",
//   "data": {
//      "STATUS_UNKNOWN": "sbyte",
//      "STATUS_NO_FIX": "sbyte",
//      "STATUS_FIX": "sbyte",
//      "STATUS_SBAS_FIX": "sbyte",
//      "STATUS_GBAS_FIX": "sbyte",
//      "status": "sbyte",
//      "SERVICE_UNKNOWN": "ushort",
//      "SERVICE_GPS": "ushort",
//      "SERVICE_GLONASS": "ushort",
//      "SERVICE_COMPASS": "ushort",
//      "SERVICE_GALILEO": "ushort",
//      "service": "ushort"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.sensor_msgs{
    /** Navigation Satellite fix status for any Global Navigation Satellite System.  Whether to output an augmented fix is determined by both the fix type and the last time differential corrections were received.  A fix is valid when status >= STATUS_FIX. Bits defining which Global Navigation Satellite System signals were used by the receiver. */
    
    public record NavSatStatus () {
        public sbyte STATUS_UNKNOWN { get; set; }= 0;
        public sbyte STATUS_NO_FIX { get; set; }= 0;
        public sbyte STATUS_FIX { get; set; }= 0;
        public sbyte STATUS_SBAS_FIX { get; set; }= 0;
        public sbyte STATUS_GBAS_FIX { get; set; }= 0;
        public sbyte status { get; set; }= 0;
        public ushort SERVICE_UNKNOWN { get; set; }= 0;
        public ushort SERVICE_GPS { get; set; }= 0;
        public ushort SERVICE_GLONASS { get; set; }= 0;
        public ushort SERVICE_COMPASS { get; set; }= 0;
        public ushort SERVICE_GALILEO { get; set; }= 0;
        public ushort service { get; set; }= 0;
    }
    
     namespace msg {
        /** Navigation Satellite fix status for any Global Navigation Satellite System.  Whether to output an augmented fix is determined by both the fix type and the last time differential corrections were received.  A fix is valid when status >= STATUS_FIX. Bits defining which Global Navigation Satellite System signals were used by the receiver. */
        
        public class NavSatStatus : BaseMessage {
            
            /** The path to the topic you are sending to. */
            public override string topic { get; set; }= "";
            /** The type of topic you are sending. */
            public override string msgType { get; set; }= "sensor_msgs/msg/NavSatStatus";
            public sensor_msgs.NavSatStatus data { get; set; }= new();
            public override string to_json(JsonSerializerOptions options = null) {
                return JsonSerializer.Serialize(this, options??defaultOptions);
            }
            
            public override NavSatStatus from_json(string json, JsonSerializerOptions options = null) {
                return JsonSerializer.Deserialize<NavSatStatus>(json, options??defaultOptions);
            }
        }
    }
}


