using Godot;
using Newtonsoft.Json.Linq;
using System;

namespace ROS2Messages;

[Tool]
[GlobalClass]
public abstract partial class BaseExportableService  : Resource {
    // public abstract JObject toJson();
    // public abstract BaseExportableService loadJson(JObject json);
}
