// JSON PREVIEW :
//{
//   "service": "",
//   "srvType": "std_srvs/srv/SetBool",
//   "request": {
//      "data": "bool"
//   },
//   "response": {
//      "success": "bool",
//      "message": "string"
//   }
//}


using Godot;
using System.Text.Json;

namespace ROS2Messages.std_srvs.srv;

public class SetBool : BaseService {
	public record Request () {public bool data= false; }
	public record Response () {public bool success= false; public string message= ""; }
	public string service = "";
	public string srvType = "std_srvs/srv/SetBool";
	public Request request = new Request();
	public Response response = new Response();
	public SetBool(){}
	public SetBool from_json(string json) {
		return JsonSerializer.Deserialize<SetBool>(json);
	}
}

[GlobalClass]
public partial class ExportableSetBool : BaseExportableService {
	[Export] public string service = "";
	[Export] public string srvType = "std_srvs/srv/SetBool";
	[Export] public bool request_data= false;
	[Export] public bool response_success= false;
	[Export] public string response_message= "";
	public ExportableSetBool(){}
	public static explicit operator BaseService(ExportableSetBool obj) {
		SetBool returnValue = new SetBool()
		{
			service = obj.service,
			srvType = obj.srvType
		};
		returnValue.request.data = obj.request_data;
		returnValue.response.success = obj.response_success;
		returnValue.response.message = obj.response_message;
		return returnValue;
	}
}


