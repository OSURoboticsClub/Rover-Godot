from . import ROS2CSharpBase, ROS2Record
import json
class ROS2CSharpMessage(ROS2CSharpBase):
    def jsonSerializableClass(self, line_data : dict, className, msg : str) -> str:
            recordsString = ""
            classString = f"public class {className} : BaseMessage " + "{\n"
            data, records = ROS2Record("Data").fromLines(line_data)
            recordsString += data.toString()
            for i in records:
                recordsString += i.toString()
            classString += recordsString
            classString += "public string topic = \"\";\n"
            classString += f"public string msgType = \"{msg}\";\n"
            classString += f"public Data data = new Data();\n"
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
            returnString += f"[Export] public {line_data[i][0]} {namePrefix+i} = {line_data[i][1]};\n"
        return returnString
    def godot_iter_assignments(self, line_data : dict, className, jsonPath = ".data", gdNamePrefix = "", recursion = 0): 
        returnString = ""
        for i in line_data.keys():
            if(type(line_data[i])== dict):
                newVars = self.godot_iter_assignments(line_data[i], className, jsonPath + "." + i, gdNamePrefix + i +'_', recursion+1)
                returnString += newVars
                continue
            returnString += f"returnValue{jsonPath}.{i} = obj.{gdNamePrefix + i};\n"
        return returnString
    def godotSerializableToJsonSerializableFunction(self, line_data : dict, className, msg : str):
        returnString = f"public static explicit operator BaseMessage(Exportable{className} obj)" + " {\n"
        returnString += f"{className} returnValue = new {className}()\n" +"{\n"
        returnString += "topic = obj.topic,\n"
        returnString += "msgType = obj.msgType\n};\n"
        returnString += self.godot_iter_assignments(line_data, className)
        returnString += "return returnValue;\n"
        returnString += "}\n"
        return returnString
        
        
    def godotSerializableClass(self, line_data : dict, className, msg : str) -> str:
        classString = "[GlobalClass]\n"
        classString += f"public partial class {"Exportable" + className} : BaseExportableMessage " + "{\n"
        
        classString += "[Export] public string topic = \"\";\n"
        classString += f"[Export] public string msgType = \"{msg}\";\n"
        classString += self.godot_iter_vars(line_data)
        
        classString += f"public Exportable{className}()" + "{" + "}\n"
        classString += self.godotSerializableToJsonSerializableFunction(line_data,className,msg)
        classString += "}\n"
        
        return self.purgeDuplicateGroups(classString)

    def createMessageFile(self, line_data : dict, className : str, msg : str, namespace : str = "") -> str:
        
        ros_json = {
            "topic": "",
            "msgType": msg,
            "data": self.simplifyLineData(line_data)
        }
        
        return "// JSON PREVIEW :\n" + self.commment_string(json.dumps(ros_json, indent=3)) + "\n" + self.do_indent(
            self.get_header(namespace) +
            self.jsonSerializableClass(line_data, className, msg) +'\n' + 
            self.godotSerializableClass(line_data, className, msg))