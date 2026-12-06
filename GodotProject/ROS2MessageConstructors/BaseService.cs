using Godot;
using System.Text.Json;

namespace ROS2Messages;

public abstract class BaseService {
    public abstract string service {get; set; }
    public abstract string srvType {get; set; }
    public abstract string to_json();
    public abstract BaseService from_json(string json);
    public void send_request()
    {
        UdpController.inst.SendClientReq(this);
    }
}
