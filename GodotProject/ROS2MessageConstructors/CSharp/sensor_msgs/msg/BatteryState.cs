// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool
// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT

// JSON PREVIEW :
//{
//   "topic": "",
//   "msgType": "sensor_msgs/msg/BatteryState",
//   "data": {
//      "POWER_SUPPLY_STATUS_UNKNOWN": "byte",
//      "POWER_SUPPLY_STATUS_CHARGING": "byte",
//      "POWER_SUPPLY_STATUS_DISCHARGING": "byte",
//      "POWER_SUPPLY_STATUS_NOT_CHARGING": "byte",
//      "POWER_SUPPLY_STATUS_FULL": "byte",
//      "POWER_SUPPLY_HEALTH_UNKNOWN": "byte",
//      "POWER_SUPPLY_HEALTH_GOOD": "byte",
//      "POWER_SUPPLY_HEALTH_OVERHEAT": "byte",
//      "POWER_SUPPLY_HEALTH_DEAD": "byte",
//      "POWER_SUPPLY_HEALTH_OVERVOLTAGE": "byte",
//      "POWER_SUPPLY_HEALTH_UNSPEC_FAILURE": "byte",
//      "POWER_SUPPLY_HEALTH_COLD": "byte",
//      "POWER_SUPPLY_HEALTH_WATCHDOG_TIMER_EXPIRE": "byte",
//      "POWER_SUPPLY_HEALTH_SAFETY_TIMER_EXPIRE": "byte",
//      "POWER_SUPPLY_TECHNOLOGY_UNKNOWN": "byte",
//      "POWER_SUPPLY_TECHNOLOGY_NIMH": "byte",
//      "POWER_SUPPLY_TECHNOLOGY_LION": "byte",
//      "POWER_SUPPLY_TECHNOLOGY_LIPO": "byte",
//      "POWER_SUPPLY_TECHNOLOGY_LIFE": "byte",
//      "POWER_SUPPLY_TECHNOLOGY_NICD": "byte",
//      "POWER_SUPPLY_TECHNOLOGY_LIMN": "byte",
//      "POWER_SUPPLY_TECHNOLOGY_TERNARY": "byte",
//      "POWER_SUPPLY_TECHNOLOGY_VRLA": "byte",
//      "header": {
//         "stamp": {
//            "sec": "int",
//            "nanosec": "uint"
//         },
//         "frame_id": "string"
//      },
//      "voltage": "float",
//      "temperature": "float",
//      "current": "float",
//      "charge": "float",
//      "capacity": "float",
//      "design_capacity": "float",
//      "percentage": "float",
//      "power_supply_status": "byte",
//      "power_supply_health": "byte",
//      "power_supply_technology": "byte",
//      "present": "bool",
//      "cell_voltage": "List<float>",
//      "cell_temperature": "List<float>",
//      "location": "string",
//      "serial_number": "string"
//   }
//}


using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

namespace ROS2Messages.sensor_msgs{
	/** <summary>Constants are chosen to match the enums in the linux kernel defined in include/linux/power_supply.h as of version 3.7 The one difference is for style reasons the constants are all uppercase not mixed case. Power supply status constants Power supply health constants Power supply technology (chemistry) constants </summary> */
	public record BatteryState () {
		public byte POWER_SUPPLY_STATUS_UNKNOWN { get; set; }= 0;
		public byte POWER_SUPPLY_STATUS_CHARGING { get; set; }= 0;
		public byte POWER_SUPPLY_STATUS_DISCHARGING { get; set; }= 0;
		public byte POWER_SUPPLY_STATUS_NOT_CHARGING { get; set; }= 0;
		public byte POWER_SUPPLY_STATUS_FULL { get; set; }= 0;
		public byte POWER_SUPPLY_HEALTH_UNKNOWN { get; set; }= 0;
		public byte POWER_SUPPLY_HEALTH_GOOD { get; set; }= 0;
		public byte POWER_SUPPLY_HEALTH_OVERHEAT { get; set; }= 0;
		public byte POWER_SUPPLY_HEALTH_DEAD { get; set; }= 0;
		public byte POWER_SUPPLY_HEALTH_OVERVOLTAGE { get; set; }= 0;
		public byte POWER_SUPPLY_HEALTH_UNSPEC_FAILURE { get; set; }= 0;
		public byte POWER_SUPPLY_HEALTH_COLD { get; set; }= 0;
		public byte POWER_SUPPLY_HEALTH_WATCHDOG_TIMER_EXPIRE { get; set; }= 0;
		public byte POWER_SUPPLY_HEALTH_SAFETY_TIMER_EXPIRE { get; set; }= 0;
		public byte POWER_SUPPLY_TECHNOLOGY_UNKNOWN { get; set; }= 0;
		public byte POWER_SUPPLY_TECHNOLOGY_NIMH { get; set; }= 0;
		public byte POWER_SUPPLY_TECHNOLOGY_LION { get; set; }= 0;
		public byte POWER_SUPPLY_TECHNOLOGY_LIPO { get; set; }= 0;
		public byte POWER_SUPPLY_TECHNOLOGY_LIFE { get; set; }= 0;
		public byte POWER_SUPPLY_TECHNOLOGY_NICD { get; set; }= 0;
		public byte POWER_SUPPLY_TECHNOLOGY_LIMN { get; set; }= 0;
		public byte POWER_SUPPLY_TECHNOLOGY_TERNARY { get; set; }= 0;
		public byte POWER_SUPPLY_TECHNOLOGY_VRLA { get; set; }= 0;
		public std_msgs.Header header { get; set; }= new();
		/** <summary>Voltage in Volts (Mandatory)</summary> */
		public float voltage { get; set; }= 0.0f;
		/** <summary>Temperature in Degrees Celsius (If unmeasured NaN)</summary> */
		public float temperature { get; set; }= 0.0f;
		/** <summary>Negative when discharging (A) (If unmeasured NaN)</summary> */
		public float current { get; set; }= 0.0f;
		/** <summary>Current charge in Ah (If unmeasured NaN)</summary> */
		public float charge { get; set; }= 0.0f;
		/** <summary>Capacity in Ah (last full capacity) (If unmeasured NaN)</summary> */
		public float capacity { get; set; }= 0.0f;
		/** <summary>Capacity in Ah (design capacity) (If unmeasured NaN)</summary> */
		public float design_capacity { get; set; }= 0.0f;
		/** <summary>Charge percentage on 0 to 1 range (If unmeasured NaN)</summary> */
		public float percentage { get; set; }= 0.0f;
		/** <summary>The charging status as reported. Values defined above</summary> */
		public byte power_supply_status { get; set; }= 0;
		/** <summary>The battery health metric. Values defined above</summary> */
		public byte power_supply_health { get; set; }= 0;
		/** <summary>The battery chemistry. Values defined above</summary> */
		public byte power_supply_technology { get; set; }= 0;
		/** <summary>True if the battery is present</summary> */
		public bool present { get; set; }= false;
		/** <summary>An array of individual cell voltages for each cell in the pack</summary> */
		public List<float> cell_voltage { get; set; }= new();
		/** <summary>An array of individual cell temperatures for each cell in the pack</summary> */
		public List<float> cell_temperature { get; set; }= new();
		/** <summary>The location into which the battery is inserted. (slot number or plug)</summary> */
		public string location { get; set; }= "";
		/** <summary>The best approximation of the battery serial number</summary> */
		public string serial_number { get; set; }= "";
	}
	
	 namespace msg {
		/** <summary>Constants are chosen to match the enums in the linux kernel defined in include/linux/power_supply.h as of version 3.7 The one difference is for style reasons the constants are all uppercase not mixed case. Power supply status constants Power supply health constants Power supply technology (chemistry) constants </summary> */
		public class BatteryState : BaseMessage {
			
			/** <summary>The path to the topic you are sending to.</summary> */
			public override string topic { get; set; }= "";
			/** <summary>The type of topic you are sending.</summary> */
			public override string msgType { get; set; }= "sensor_msgs/msg/BatteryState";
			public sensor_msgs.BatteryState data { get; set; }= new();
			public override string to_json(JsonSerializerOptions options = null) {
				return JsonSerializer.Serialize(this, options??defaultOptions);
			}
			
			public override BatteryState from_json(string json, JsonSerializerOptions options = null) {
				return JsonSerializer.Deserialize<BatteryState>(json, options??defaultOptions);
			}
		}
	}
}


