from . import ROS2CSharpBase, ROS2Record, get_legal_variable_name
import json
class ROS2CSharpService(ROS2CSharpBase):
    def jsonSerializableClass(self, request_data : dict, response_data : dict, className, srv : str) -> str:
            recordsString = ""
            classString = f"public class {className} : BaseService " + "{\n"
            data, records = ROS2Record("Request").fromLines(request_data)
            recordsString += data.toString()
            for i in records:
                recordsString += i.toString()
            data, records = ROS2Record("Response").fromLines(response_data)
            recordsString += data.toString()
            for i in records:
                recordsString += i.toString()
            classString += recordsString
            classString += "public string service = \"\";\n"
            classString += f"public string srvType = \"{srv}\";\n"
            classString += f"public Request request = new Request();\n"
            classString += f"public Response response = new Response();\n"
            classString += f"public {className}()" + "{" + "}\n"

            classString += f"public {className} from_json(string json)" + " {\n"
            classString += f"return JsonSerializer.Deserialize<{className}>(json);\n" +"}\n"

            classString += "}\n"
            
            return classString
    def godot_iter_vars(self, line_data : dict, namePrefix = "", recursion = 0): 
        returnString = ""
        for i in line_data.keys():
            if(type(line_data[i])== dict):
                newVars = self.godot_iter_vars(line_data[i], namePrefix + i +'_', recursion+1)
                if(recursion == 0):
                    returnString += f"[ExportGroup(\"{i}\")]\n{newVars}[ExportGroup(\"\")]\n"
                elif(recursion == 1):
                    returnString += f"[ExportSubgroup(\"{i}\")]\n{newVars}[ExportSubgroup(\"\")]\n"
                else:
                    returnString += newVars
                continue
            returnString += "[Export] " + self.create_cs_variable(line_data[i][0], namePrefix+i, line_data[i][1], jsonSerializable=False)
        return returnString
    def godot_iter_assignments(self, line_data : dict, className, jsonPath = "", gdNamePrefix = "", recursion = 0): 
        returnString = ""
        for i in line_data.keys():
            if(type(line_data[i])== dict):
                newVars = self.godot_iter_assignments(line_data[i], className, jsonPath + "." + i, gdNamePrefix + i +'_', recursion+1)
                returnString += newVars
                continue
            name = get_legal_variable_name(i)
            returnString += f"returnValue{jsonPath}.{name} = obj.{gdNamePrefix + str(name)};\n"
        return returnString
    def godotSerializableToJsonSerializableFunction(self, line_data : dict, className, srv : str):
        returnString = f"public static explicit operator BaseService(Exportable{className} obj)" + " {\n"
        returnString += f"{className} returnValue = new {className}()\n" +"{\n"
        returnString += "service = obj.service,\n"
        returnString += "srvType = obj.srvType\n};\n"
        returnString += self.godot_iter_assignments(line_data, className)
        returnString += "return returnValue;\n"
        returnString += "}\n"
        return returnString
        
    def godotSerializableClass(self, line_data : dict, className, srv : str) -> str:
        classString = "[GlobalClass]\n"
        classString += f"public partial class {"Exportable" + className} : BaseExportableService " + "{\n"
        
        classString += "[Export] public string service = \"\";\n"
        classString += f"[Export] public string srvType = \"{srv}\";\n"
        classString += self.godot_iter_vars(line_data)
        
        classString += f"public Exportable{className}()" + "{" + "}\n"
        classString += self.godotSerializableToJsonSerializableFunction(line_data,className,srv)
        classString += "}\n"
        
        return self.purgeDuplicateGroups(classString)

    def createServiceFile(self, request_data : dict, response_data : dict, className : str, srv : str, namespace : str = "") -> str:
        ros_json = self.simplifyLineData({
            "service": "",
            "srvType": srv,
            "request": request_data,
            "response": response_data
        })
                
        return "// JSON PREVIEW :\n" +  self.commment_string(json.dumps(ros_json, indent=3)) + "\n" +  self.do_indent(
            self.get_header(namespace) +
            self.jsonSerializableClass(request_data, response_data, className, srv) +'\n' + 
            self.godotSerializableClass({"request":request_data, "response":response_data}, className, srv))