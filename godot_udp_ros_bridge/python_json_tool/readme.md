# Python Json Tool
This tool was originally made for the Unity Rover UI, which used JSON textassets to send messages, but has since been updated for Godot to instead use C# JSon serializable functions.

## Running this code
These instructions are for linux distrobutions.

### Setup a .venv
1. Navigate to the python_json_tool directory (ie. `cd rover-godot/godot_udp_ros_bridge/python_json_tool`)
2. Run `python -m venv .venv` to create the venv
3. Source the venv `source .venv/bin/activate`
4. Install the requirements `pip install -r requirements.txt`

### How to Use
1. After setting up a .venv, be sure to source it every time you want to run the application `source .venv/bin/activate`
2. Make sure to source any ROS2 modules whose messages you want to import (ie. `source Rover2026-2027/software/install/setup.bash`)
3. Run `python3 jsonGenGUI.py`
4. Select a dicrectory (Note: if you are saving them as CSharp files, it will create a subfolder named `CSharp` where the messages are stored, while for json it will be directly in the directory you chose). (Also the default directory is `../../GodotProject/ROS2MessageConstructors/`, which is the correct directory)
5. Locate the messages/actions/services you want to import, check them
6. Click `Process messages CSharp`
7. Profit

## How the code works
The `jsonGenGUI.py` file handles all of the frontend UI, while the `processes.py` is responsible for running ROS2 commands to query message types and layouts, and parsing those.

When the program starts, the Process class runs the `ros2 interface list` command to generate a list of all sourced ROS2 modules and their messages. The UI then reads the module names and lists them for you to import all messages from that module at once.

When you select `Process messages`, the Process class will iterate through each of the messages in the selected modules, and run the `ros2 interface show ${message name}`, which lookes something like this:
```ros2 interface show geometry_msgs/msg/Accel`
#This expresses acceleration in free space broken into its linear and angular parts.
Vector3  linear
        float64 x
        float64 y
        float64 z
Vector3  angular
        float64 x
        float64 y
        float64 z```
The JSON export method will look to see if the variable type is a standard one, and add the variable name as a key with a value of the default value for that data type, or a nested dictionary if that datatype is not standard, then add the content in the next indentation as a nested dictionary.

The Csharp export method will add the variable type and variable name to the class, however will not create a nested class for each data type, and will instead assume that the class type has already been imported and that it can be referenced using the given ROS2 module path (it will also set the variable to a default value determined by the type, or new() for an object)
The CSharp export method will also try to add the comments from the inteface show command to the exported CSHarp file
An important quirk to the CSharp export method is that when exporting messages, it will export two different classes of the same name under different namespaces
The base class containing the actual data is stored under `ROS2MessageConstructors.{modulename}`, while a second class with the `topic` and `msgType` attributes, along with a `data` atrribute, under `ROS2MessageConstructors.{modulename}.msg`.
This is because some ros2 messages/services/actions include other messages in their data (ie. the above example is using the `Vector3` type, that is defined by another message), thus we need to have a class type accessible for other messages to use when defining themselves, without the topic and msgType so it serializes correctly.

### Dependencies
PyQt 6.4.2

### Development Date
Start Date: Unknown
Last Updated: December 2026, added C# functionality

### Developers