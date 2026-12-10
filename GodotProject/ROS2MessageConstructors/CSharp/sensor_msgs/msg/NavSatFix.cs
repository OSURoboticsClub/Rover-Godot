// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "sensor_msgs/msg/NavSatFix",
//   "data": {
//      "header": {
//         "stamp": {
//            "sec": "int",
//            "nanosec": "uint"
//         },
//         "frame_id": "string"
//      },
//      "status": {
//         "STATUS_UNKNOWN": "sbyte",
//         "STATUS_NO_FIX": "sbyte",
//         "STATUS_FIX": "sbyte",
//         "STATUS_SBAS_FIX": "sbyte",
//         "STATUS_GBAS_FIX": "sbyte",
//         "status": "sbyte",
//         "SERVICE_UNKNOWN": "ushort",
//         "SERVICE_GPS": "ushort",
//         "SERVICE_GLONASS": "ushort",
//         "SERVICE_COMPASS": "ushort",
//         "SERVICE_GALILEO": "ushort",
//         "service": "ushort"
//      },
//      "latitude": "double",
//      "longitude": "double",
//      "altitude": "double",
//      "position_covariance": "List<double>",
//      "COVARIANCE_TYPE_UNKNOWN": "byte",
//      "COVARIANCE_TYPE_APPROXIMATED": "byte",
//      "COVARIANCE_TYPE_DIAGONAL_KNOWN": "byte",
//      "COVARIANCE_TYPE_KNOWN": "byte",
//      "position_covariance_type": "byte"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.sensor_msgs{
    /** Navigation Satellite fix for any Global Navigation Satellite System  Specified using the WGS 84 reference ellipsoid header.stamp specifies the ROS time for this measurement (the corresponding satellite time may be reported using the sensor_msgs/TimeReference message).  header.frame_id is the frame of reference reported by the satellite receiver, usually the location of the antenna.  This is a Euclidean frame relative to the vehicle, not a reference ellipsoid. Satellite fix status information. Latitude [degrees]. Positive is north of equator; negative is south. Longitude [degrees]. Positive is east of prime meridian; negative is west. Altitude [m]. Positive is above the WGS 84 ellipsoid (quiet NaN if no altitude is available). Position covariance [m^2] defined relative to a tangential plane through the reported position. The components are East, North, and Up (ENU), in row-major order.  Beware: this coordinate system exhibits singularities at the poles. If the covariance of the fix is known, fill it in completely. If the GPS receiver provides the variance of each measurement, put them along the diagonal. If only Dilution of Precision is available, estimate an approximate covariance from that. */
    
    public record NavSatFix () {
        public std_msgs.Header header { get; set; }= new();
        public NavSatStatus status { get; set; }= new();
        public double latitude { get; set; }= 0.0;
        public double longitude { get; set; }= 0.0;
        public double altitude { get; set; }= 0.0;
        public List<double> position_covariance { get; set; }= new();
        public byte COVARIANCE_TYPE_UNKNOWN { get; set; }= 0;
        public byte COVARIANCE_TYPE_APPROXIMATED { get; set; }= 0;
        public byte COVARIANCE_TYPE_DIAGONAL_KNOWN { get; set; }= 0;
        public byte COVARIANCE_TYPE_KNOWN { get; set; }= 0;
        public byte position_covariance_type { get; set; }= 0;
    }
    
     namespace msg {
        /** Navigation Satellite fix for any Global Navigation Satellite System  Specified using the WGS 84 reference ellipsoid header.stamp specifies the ROS time for this measurement (the corresponding satellite time may be reported using the sensor_msgs/TimeReference message).  header.frame_id is the frame of reference reported by the satellite receiver, usually the location of the antenna.  This is a Euclidean frame relative to the vehicle, not a reference ellipsoid. Satellite fix status information. Latitude [degrees]. Positive is north of equator; negative is south. Longitude [degrees]. Positive is east of prime meridian; negative is west. Altitude [m]. Positive is above the WGS 84 ellipsoid (quiet NaN if no altitude is available). Position covariance [m^2] defined relative to a tangential plane through the reported position. The components are East, North, and Up (ENU), in row-major order.  Beware: this coordinate system exhibits singularities at the poles. If the covariance of the fix is known, fill it in completely. If the GPS receiver provides the variance of each measurement, put them along the diagonal. If only Dilution of Precision is available, estimate an approximate covariance from that. */
        
        public class NavSatFix : BaseMessage {
            
            /** The path to the topic you are sending to. */
            public override string topic { get; set; }= "";
            /** The type of topic you are sending. */
            public override string msgType { get; set; }= "sensor_msgs/msg/NavSatFix";
            public sensor_msgs.NavSatFix data { get; set; }= new();
            public override string to_json(JsonSerializerOptions options = null) {
                return JsonSerializer.Serialize(this, options??defaultOptions);
            }
            
            public override NavSatFix from_json(string json, JsonSerializerOptions options = null) {
                return JsonSerializer.Deserialize<NavSatFix>(json, options??defaultOptions);
            }
        }
    }
}


