// JSON PREVIEW :
//{
//   "service": "",
//   "srvType": "std_srvs/srv/Trigger",
//   "request": {},
//   "response": {
//      "success": "bool",
//      "message": "string"
//   }
//}


using Godot;
using System.Text.Json;

namespace ROS2Messages.std_srvs.srv;

public class Trigger : BaseService {
	public record Request () {}
	public record Response () {public bool success= false; public string message= ""; }
	public string service = "";
	public string srvType = "std_srvs/srv/Trigger";
	public Request request = new Request();
	public Response response = new Response();
	public Trigger(){}
	public Trigger from_json(string json) {
		return JsonSerializer.Deserialize<Trigger>(json);
	}
}

[GlobalClass]
public partial class ExportableTrigger : BaseExportableService {
	[Export] public string service = "";
	[Export] public string srvType = "std_srvs/srv/Trigger";
	[Export] public bool response_success= false;
	[Export] public string response_message= "";
	public ExportableTrigger(){}
	public static explicit operator BaseService(ExportableTrigger obj) {
		Trigger returnValue = new Trigger()
		{
			service = obj.service,
			srvType = obj.srvType
		};
		returnValue.response.success = obj.response_success;
		returnValue.response.message = obj.response_message;
		return returnValue;
	}
}


