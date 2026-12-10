// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "sensor_msgs/msg/Imu",
//   "data": {
//      "header": {
//         "stamp": {
//            "sec": "int",
//            "nanosec": "uint"
//         },
//         "frame_id": "string"
//      },
//      "orientation": {
//         "x": "double",
//         "y": "double",
//         "z": "double",
//         "w": "double"
//      },
//      "orientation_covariance": "List<double>",
//      "angular_velocity": {
//         "x": "double",
//         "y": "double",
//         "z": "double"
//      },
//      "angular_velocity_covariance": "List<double>",
//      "linear_acceleration": {
//         "x": "double",
//         "y": "double",
//         "z": "double"
//      },
//      "linear_acceleration_covariance": "List<double>"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.sensor_msgs{
    /** This is a message to hold data from an IMU (Inertial Measurement Unit)  Accelerations should be in m/s^2 (not in g's), and rotational velocity should be in rad/sec  If the covariance of the measurement is known, it should be filled in (if all you know is the variance of each measurement, e.g. from the datasheet, just put those along the diagonal) A covariance matrix of all zeros will be interpreted as "covariance unknown", and to use the data a covariance will have to be assumed or gotten from some other source  If you have no estimate for one of the data elements (e.g. your IMU doesn't produce an orientation estimate), please set element 0 of the associated covariance matrix to -1 If you are interpreting this message, please check for a value of -1 in the first element of each covariance matrix, and disregard the associated estimate. */
    
    public record Imu () {
        public std_msgs.Header header { get; set; }= new();
        public geometry_msgs.Quaternion orientation { get; set; }= new();
        /** Row major about x, y, z axes */
        public List<double> orientation_covariance { get; set; }= new();
        public geometry_msgs.Vector3 angular_velocity { get; set; }= new();
        /** Row major about x, y, z axes */
        public List<double> angular_velocity_covariance { get; set; }= new();
        public geometry_msgs.Vector3 linear_acceleration { get; set; }= new();
        /** Row major x, y z */
        public List<double> linear_acceleration_covariance { get; set; }= new();
    }
    
     namespace msg {
        /** This is a message to hold data from an IMU (Inertial Measurement Unit)  Accelerations should be in m/s^2 (not in g's), and rotational velocity should be in rad/sec  If the covariance of the measurement is known, it should be filled in (if all you know is the variance of each measurement, e.g. from the datasheet, just put those along the diagonal) A covariance matrix of all zeros will be interpreted as "covariance unknown", and to use the data a covariance will have to be assumed or gotten from some other source  If you have no estimate for one of the data elements (e.g. your IMU doesn't produce an orientation estimate), please set element 0 of the associated covariance matrix to -1 If you are interpreting this message, please check for a value of -1 in the first element of each covariance matrix, and disregard the associated estimate. */
        
        public class Imu : BaseMessage {
            
            /** The path to the topic you are sending to. */
            public override string topic { get; set; }= "";
            /** The type of topic you are sending. */
            public override string msgType { get; set; }= "sensor_msgs/msg/Imu";
            public sensor_msgs.Imu data { get; set; }= new();
            public override string to_json(JsonSerializerOptions options = null) {
                return JsonSerializer.Serialize(this, options??defaultOptions);
            }
            
            public override Imu from_json(string json, JsonSerializerOptions options = null) {
                return JsonSerializer.Deserialize<Imu>(json, options??defaultOptions);
            }
        }
    }
}


