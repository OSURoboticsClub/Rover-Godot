

import os
from subprocess import run
import json
from pathlib import Path
from . import tabs, CSRecord, msgType, CSVar, CSFunction

godotHeader = """
using Godot;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using Godot.Collections;
using System.Linq;

"""




class ROS2CSharpBase:
    def __init__(self):
        self.vars: dict[tuple[str, any]] = {}
        self.disclaimer = "// THIS FILE IS AUTO GENERATED THROUGH THE SCRIPT IN ROVER-GODOT/godot_udp_ros_bridge/python_josn_tool\n" + "// DO NOT MANUALLY EDIT THE CONTENT OF THIS FILE, INSTEAD EDIT THE GENERATOR SCRIPT\n\n"

        self.ros2Primitives = {
                    # Boolean
                    'bool': ("bool", "false"),
                    
                    # Byte types
                    'byte': ("int", "0"),
                    'char': ("char", "\'0\'"),
                    
                    # Floating point
                    'float32': ("float","0.0f"),
                    'float64': ("double","0.0"),
                    
                    # Signed integers
                    'int8': ("sbyte", '0'),
                    'int16': ("short", '0'),
                    'int32': ('int', '0'),
                    'int64': ('long','0'),
                    
                    # Unsigned integers
                    'uint8': ("byte", '0'),
                    'uint16': ("ushort", '0'),
                    'uint32': ("uint", '0'),
                    'uint64': ("ulong",'0'),
                    
                    # Strings
                    'string': ('string','""'),
                    'wstring': ('string','""')
                }
    def purgeDuplicateGroups(self, string : str):
        newString = ""
        split = string.split("\n")
        for i in range(len(split)):
            if ("[ExportSub" in split[i] or "[ExportGroup" in split[i]) and not ("public " in split[i+1] and " = " in split[i+1] ):
                continue
            newString += split[i] + "\n"
        return newString

        
    def simplifyLineData(self, oldDict : dict):
        newDict = oldDict.copy()
        for i in newDict.keys():
            if(type(newDict[i]) == dict):
                newDict[i] = self.simplifyLineData(newDict[i])
            elif(type(newDict[i])==tuple):
                newDict[i] = newDict[i][0]
        return newDict

    def commment_string(self, string : str):
        split = string.split("\n")
        newString = ""
        for line in split:
            newString += "//" + line + "\n"
        return newString

    def is_primitive_type(self, type_string : str) -> bool:

        base_type = type_string.split('[')[0]
        
        return base_type in self.ros2Primitives
    
    
    
    def get_default_value(self, type_string : str) -> tuple[str,str]:
        base_type = type_string.split('[')[0]
        
        if base_type in self.ros2Primitives:
            # It's an array type
            if '[' in type_string:
                return (f"List<{self.ros2Primitives[base_type][0]}>", f"new()")
            # It's a base type
            return self.ros2Primitives[base_type]
        
        return None
    def parse_message_structure(self, lines : list[str], start_idx=0, indent_level=0):
        """
        Parses the message structure in a way condusive to converting into a C# class
        Returns a dictionary, where each key is the name of a variable, and its value is either a nested dictionary,
        or a tuple[tuple[str,str], str] where tuple[0][0] is the C# name of the type of the variable, tuple[0][1] is the
        default value for a variable of that type, and the tuple[1] is the comment associated with that variable 
        """
        result = {}
        nested = {}
        i = start_idx
        
        while i < len(lines):
            line = lines[i]
            
            if not line or line.strip()[0] == "#":
                i += 1
                continue
            
            current_indent = len(line) - len(line.lstrip('\t'))
            
            if current_indent < indent_level:
                return result, i, nested
            
            if current_indent > indent_level:
                i += 1
                continue
            
            parts = line.strip().split()
            if len(parts) < 2:
                i += 1
                continue
                
            data_type = parts[0]
            data_label = parts[1]
            comment = ""

            if(len(parts) > 2 and parts[2] == "#"):
                comment = str(" ".join(parts[3:]))

            
            if self.is_primitive_type(data_type):
                defVal = self.get_default_value(data_type)
                result[data_label] = CSVar(defVal[0], data_label, defVal[1], comment)
                nested[data_label] = self.get_default_value(data_type)[0]
                i += 1
            else:
                if '[' in data_type:
                    data_type=  f"List<{data_type[:-2]}>"
                result[data_label] = CSVar(data_type.replace("/", "."),data_label, "new()", comment)
                _, new_idx, nested_data= self.parse_message_structure(
                    lines, i + 1, indent_level + 1
                )
                nested[data_label] = nested_data
                i = new_idx
        
        return result, i, nested
    def parse_service_structure(self, lines : list[str]):
        """
        Parses the service structure in a way condusive to converting into a C# class
        Returns two dictionaries, one for request data, and the other for response data 
        where each key is the name of a variable, and its value is either a nested dictionary,
        or a tuple[tuple[str,str], str] where tuple[0][0] is the C# name of the type of the variable, tuple[0][1] is the
        default value for a variable of that type, and the tuple[1] is the comment associated with that variable 
        """
        if '---' not in lines:
            return {}, {}

        sep_index = lines.index('---')

        request_lines = lines[:sep_index]
        response_lines = lines[sep_index + 1:]

        request_data, _, nested_request = self.parse_message_structure(request_lines)
        response_data, _, nested_response = self.parse_message_structure(response_lines)

        return request_data, response_data, nested_request, nested_response

    def parse_action_structure(self, lines):
        """
        Parses the action structure in a way condusive to converting into a C# class
        Returns three dictionaries, goal data, result data, and feedback_data
        where each key is the name of a variable, and its value is either a nested dictionary,
        or a tuple[tuple[str,str], str] where tuple[0][0] is the C# name of the type of the variable, tuple[0][1] is the
        default value for a variable of that type, and the tuple[1] is the comment associated with that variable 
        """
            
        if '---' not in lines:
            return {}, {}, {}
        
        separators = []
        for i, line in enumerate(lines):
            if line.strip() == '---':
                separators.append(i)
        
        if len(separators) < 2:
            return {}, {}, {}
        
        first_separator = separators[0]
        second_separator = separators[1]
        
        goal_lines = lines[:first_separator]
        result_lines = lines[first_separator + 1:second_separator]
        feedback_lines = lines[second_separator + 1:]
        
        goal_msg, _, nested_goal = self.parse_message_structure(goal_lines)
        result_msg, _, nested_result = self.parse_message_structure(result_lines)
        feedback_msg, _, nested_feedback = self.parse_message_structure(feedback_lines)
        
        return goal_msg, result_msg, feedback_msg, nested_goal, nested_result, nested_feedback
    
    def do_indent(self, string : str):
        """Attempts to apply the proper indent formatting to the given string"""
        newStringArray = string.split("\n")
        newString = ""
        indent = 0
        for i in range(len(newStringArray)):
            if(newStringArray[i] != "}" and newStringArray[i] != "};" ): newString += tabs(indent) + newStringArray[i] + "\n"
            else: newString += tabs(indent-1) + newStringArray[i] + "\n"
            for char in newStringArray[i]:
                if(char == "{"): indent += 1
                elif(char == "}"): indent -= 1
        return newString
    def get_header(self, namespace):
        """Returns what should be at the header of the file (Not including the disclaimer and json example)"""
        if(namespace != ""): return godotHeader + f"namespace {namespace};\n\n"
        else: return godotHeader
    
    def get_leading_comment(self, lines : list[str]):
        returnValue = ""
        for line in lines:
            if(line.startswith("#")):
                returnValue += line[1:].strip() + " "
        return returnValue

    def generate_json_serializable_class(self, 
                                         className: str, 
                                         messageType : msgType, 
                                         typeValue : str,
                                         records : list[CSRecord], 
                                         leading_comment = "",
                                         variables : list[CSVar]=None,
                                         additionalFunctions : list[CSFunction] = []) -> str:
        if(messageType == msgType.MESSAGE):
            nameString = "topic"
            typeString = "msgType"
            baseClass = "BaseMessage"
            if(variables == None): variables = [CSVar("Data", "data", "new()")]
        elif(messageType == msgType.SERVICE):
            nameString = "service"
            typeString = "srvType"
            baseClass = "BaseService"
            if(variables == None): variables = [CSVar("Request","request", "null"), CSVar("Response","response", "null")]
        else:
            nameString = "action"
            typeString = "actionType"
            baseClass = "BaseAction"
            if(variables == None): variables = [CSVar("Goal","goal", "null"), CSVar("Result","result", "null"), CSVar("Feedback","feedback", "null")]

        classString = ""
        if(leading_comment != ""): classString += leading_comment + "\n"
        classString += f"public class {className} : {baseClass} " + "{\n"

        

        for i in records:
            classString += i.definition_string() + "\n"
        classString += "\n"
        # Add the message recipient, and message type
        destinationVar = CSVar("string", nameString, "\"\"", f"The path to the {nameString} you are sending to.")
        typeVar = CSVar("string", typeString, f"\"{typeValue}\"", f"The type of {nameString} you are sending.")

        # Add all of the variables
        for var in [destinationVar, typeVar]:
            classString += var.definition_string(override=True)
        for var in variables:
            classString += var.definition_string()

        # Define the to and from json functions
        to_json_function = CSFunction(type="string", 
                                        name="to_json", 
                                        args=[CSVar("JsonSerializerOptions", "options", "null")],
                                        content="return JsonSerializer.Serialize(this, options??defaultOptions);\n",
                                        override=True)
        from_json_function = CSFunction(type=className, 
                                        name="from_json", 
                                        args=[CSVar("string","json"), CSVar("JsonSerializerOptions", "options", "null")], 
                                        content=f"return JsonSerializer.Deserialize<{className}>(json, options??defaultOptions);\n",
                                        override=True)

        # Add all functions
        for function in [to_json_function, from_json_function] + additionalFunctions:
            classString += function.definition_string() + "\n"

        classString = classString[:-1] + "}\n"
        
        return classString
    
    # def godot_iter_vars(self, line_data : dict, namePrefix = "", recursion = 0): 
    #         returnString = ""
    #         for i in line_data.keys():
    #             if(type(line_data[i])== dict):
    #                 newVars = self.godot_iter_vars(line_data[i], namePrefix + i +'_', recursion+1)
    #                 if(recursion == 0):
    #                     returnString += f"[ExportGroup(\"{i}\")]\n{newVars}[ExportGroup(\"\")]\n"
    #                 elif(recursion == 1):
    #                     returnString += f"[ExportSubgroup(\"{i}\")]\n{newVars}[ExportSubgroup(\"\")]\n"
    #                 else:
    #                     returnString += newVars
    #                 continue
    #             returnString += f"[Export] public {line_data[i][0].replace("List", "Array")} {namePrefix+i} = {line_data[i][1]};\n"
    #         return returnString
    # def godot_iter_assignments(self, line_data : dict, className, jsonPath = ".data", gdNamePrefix = "", recursion = 0): 
    #     returnString = ""
    #     for i in line_data.keys():
    #         if(type(line_data[i])== dict):
    #             newVars = self.godot_iter_assignments(line_data[i], className, jsonPath + "." + i, gdNamePrefix + i +'_', recursion+1)
    #             returnString += newVars
    #             continue
    #         name = get_legal_variable_name(i)
    #         if(not "List<" in line_data[i][0]): returnString += f"returnValue{jsonPath}.{name} = obj.{gdNamePrefix + str(name)};\n"
    #         else: returnString += f"returnValue{jsonPath}.{name} = obj.{gdNamePrefix + str(name)}.ToList();\n"
    #     return returnString
    # def godotSerializableToJsonSerializableFunction(self, line_data : dict, className, msg : str):
    #     returnString = f"public static explicit operator BaseMessage(Exportable{className} obj)" + " {\n"
    #     returnString += f"{className} returnValue = new {className}()\n" +"{\n"
    #     returnString += "topic = obj.topic,\n"
    #     returnString += "msgType = obj.msgType\n};\n"
    #     returnString += self.godot_iter_assignments(line_data, className)
    #     returnString += "return returnValue;\n"
    #     returnString += "}\n"
    #     return returnString
        
        
    def generate_godot_serializable_class(self, line_data : dict, className, msg : str) -> str:
    #     classString = "[GlobalClass]\n"
    #     classString += f"public partial class {"Exportable" + className} : BaseExportableMessage " + "{\n"
        
    #     classString += "[Export] public string topic = \"\";\n"
    #     classString += f"[Export] public string msgType = \"{msg}\";\n"
    #     classString += self.godot_iter_vars(line_data)
        
    #     classString += f"public Exportable{className}()" + "{" + "}\n"
    #     classString += self.godotSerializableToJsonSerializableFunction(line_data,className,msg)
    #     classString += "}\n"
        
    #     return self.purgeDuplicateGroups(classString)
        return ""
            
