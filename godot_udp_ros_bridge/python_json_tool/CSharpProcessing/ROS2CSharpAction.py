from . import ROS2CSharpBase, ROS2Record, get_legal_variable_name
import json
class ROS2CSharpService(ROS2CSharpBase):
    def createServiceFile(self, request_data : dict, response_data : dict, className : str, srv : str, namespace : str = "") -> str:
        ros_json = self.simplifyLineData({
            "service": "",
            "srvType": srv,
            "request": request_data,
            "response": response_data
        })
                
        return self.disclaimer + "// JSON PREVIEW :\n" +  self.commment_string(json.dumps(ros_json, indent=3)) + "\n" +  self.do_indent(
            self.get_header(namespace) +
            self.jsonSerializableClass(request_data, response_data, className, srv) +'\n' + 
            self.godotSerializableClass({"request":request_data, "response":response_data}, className, srv))