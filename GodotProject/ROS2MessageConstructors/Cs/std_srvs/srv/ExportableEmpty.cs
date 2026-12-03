// JSON PREVIEW :
//{
//   "service": "",
//   "srvType": "std_srvs/srv/Empty",
//   "request": {},
//   "response": {}
//}


using Godot;
using System.Text.Json;

namespace ROS2Messages.std_srvs.srv;

public class Empty : BaseService {
	public record Request () {}
	public record Response () {}
	public string service = "";
	public string srvType = "std_srvs/srv/Empty";
	public Request request = new Request();
	public Response response = new Response();
	public Empty(){}
	public Empty from_json(string json) {
		return JsonSerializer.Deserialize<Empty>(json);
	}
}

[GlobalClass]
public partial class ExportableEmpty : BaseExportableService {
	[Export] public string service = "";
	[Export] public string srvType = "std_srvs/srv/Empty";
	public ExportableEmpty(){}
	public static explicit operator BaseService(ExportableEmpty obj) {
		Empty returnValue = new Empty()
		{
			service = obj.service,
			srvType = obj.srvType
		};
		return returnValue;
	}
}


