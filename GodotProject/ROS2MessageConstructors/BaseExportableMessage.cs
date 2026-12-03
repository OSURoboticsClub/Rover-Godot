using Godot;
using Newtonsoft.Json.Linq;
using System;

namespace ROS2Messages;

[Tool]
[GlobalClass]
public abstract partial class BaseExportableMessage : Resource {
    // public abstract JObject toJson();
    // public abstract BaseExportableMessage loadJson(JObject json);
}
