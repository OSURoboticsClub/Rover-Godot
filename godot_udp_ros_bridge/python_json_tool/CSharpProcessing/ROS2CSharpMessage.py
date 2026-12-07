from . import ROS2CSharpBase, ROS2Record, get_legal_variable_name, msgType, create_cs_variable
import json
class ROS2CSharpMessage(ROS2CSharpBase):
    def generate_json_serializable_message(self, 
                                                 className: str, 
                                                 typeValue : str,
                                                 record : ROS2Record, leading_comment = "", namespace = ""
                                                 ) -> str:
        returnValue = f"namespace {str(".".join(namespace[:-1]))}" + "{\n"
        returnValue += leading_comment + "\n"
        returnValue += record.toString()
        returnValue += "\n namespace msg {\n"
        returnValue += self.generate_json_serializable_class(className, 
                                                             msgType.MESSAGE, 
                                                             typeValue, 
                                                             [], 
                                                             leading_comment, 
                                                             topLevelRecords=[(f"{namespace[1]}.{className}",f"data")]
                                                            )
    
        returnValue += "}\n}\n"
        
        return returnValue
    def createMessageFile(self, lines : list[str], className : str, msg : str, namespace : str = "", comment = "") -> str:
        line_data, _, nested_data = self.parse_message_structure(lines)

        ros_json = self.simplifyLineData({
            "topic": "",
            "msgType": msg,
            "data": self.simplifyLineData(nested_data)
        })

        if(comment != ""): comment = f"/** <summary>{comment}</summary> */"

        jsonClass = self.generate_json_serializable_message(className, msg, record, comment, namespace=namespace.split("."))
    
        return self.disclaimer + "// JSON PREVIEW :\n" + self.commment_string(json.dumps(ros_json, indent=3)) + "\n" + self.do_indent(
            self.get_header("") +
            jsonClass +'\n' + 
            self.generate_godot_serializable_class(line_data, className, msg))