from . import ROS2CSharpBase, ROS2Record, get_legal_variable_name, msgType
import json
class ROS2CSharpService(ROS2CSharpBase):

    def createServiceFile(self, request_data : dict, response_data : dict, className : str, srv : str, namespace : str = "", comment = "") -> str:
        ros_json = self.simplifyLineData({
            "service": "",
            "srvType": srv,
            "request": request_data,
            "response": response_data
        })

        _, reqRecords = ROS2Record("Request").fromLines(request_data, [])
        _, respRecords = ROS2Record("Response").fromLines(response_data, [])
    
        if(comment != ""): comment = f"/** <summary>{comment}</summary> */"

        jsonClass = self.generate_json_serializable_class(className, msgType.SERVICE, srv, reqRecords + respRecords, comment)

        print("req", reqRecords)
        return self.disclaimer + "// JSON PREVIEW :\n" +  self.commment_string(json.dumps(ros_json, indent=3)) + "\n" +  self.do_indent(
            self.get_header(namespace) +
            jsonClass +'\n' + 
            self.generate_godot_serializable_class({"request":request_data, "response":response_data}, className, srv))