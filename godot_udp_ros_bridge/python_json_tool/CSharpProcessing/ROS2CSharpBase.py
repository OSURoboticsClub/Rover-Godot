

import os
from subprocess import run
import json
from pathlib import Path

godotHeader = """
using Godot;
using System.Text.Json;

"""

disallowedVarCharacters = {"=": "_EQUALS_", "+": "_PLUS_", "-":"_"}

def get_legal_variable_name(varName):
    name = varName
    if(any(c in name for c in disallowedVarCharacters.keys())):
        for i in disallowedVarCharacters.keys():
            name = name.replace(i, disallowedVarCharacters[i])
        print(name, varName)
    return name

def tabs(num : int):
    v = ""
    for i in range(num):
        v+= "\t"
    return v

class ROS2Record:
    def __init__(self, name):
        self.name = name
        self.vars: dict[tuple[str, str]] = {}
    def fromLines(self, line_data : dict):
        otherRecords = []
        for i in line_data.keys():
            i:str
            if(type(line_data[i])==dict): 
                newRecord, newOtherRecords = ROS2Record(i.capitalize()).fromLines(line_data[i])
                otherRecords.append(newRecord)
                otherRecords += newOtherRecords
                self.vars[i] = (i.capitalize(), "new "  +i.capitalize() + "()")
                continue
            self.vars[i] = line_data[i]
        return self, otherRecords
    def create_cs_variable(self, varType : str, varName : str, varValue : str = None, jsonSerializable = True):
        returnValue = ""
        name = get_legal_variable_name(varName)
        
        if(jsonSerializable and name!=varName): returnValue += f"[JsonPropertyName(\"{varName}\")] "
        returnValue += f"public {varType} {name}"
        if(varValue == None): pass
        else: returnValue += f"= {varValue}"
        return returnValue + "; "
    def toString(self):
        returnString = f"public record {self.name} () " +"{"
        for i in self.vars.keys():
            returnString += self.create_cs_variable(self.vars[i][0], i, self.vars[i][1])
        return returnString + "}\n"
    

    

        

class ROS2CSharpBase:
    def __init__(self):
        self.vars: dict[tuple[str, any]] = {}
        self.ros2Primitives = {
                    # Boolean
                    'bool': ("bool", "false"),
                    
                    # Byte types
                    'byte': ("int", "0"),
                    'char': ("char", "0"),
                    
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
                return (f"List<{self.ros2Primitives[base_type][0]}>", f"new List<{self.ros2Primitives[base_type][0]}>()")
            # It's a base type
            return self.ros2Primitives[base_type]
        
        return None
    def parse_message_structure(self, lines : list[str], start_idx=0, indent_level=0):
        result = {}
        i = start_idx
        
        while i < len(lines):
            line = lines[i]
            
            if not line or line.strip()[0] == "#":
                i += 1
                continue
            
            current_indent = len(line) - len(line.lstrip('\t'))
            
            if current_indent < indent_level:
                return result, i
            
            if current_indent > indent_level:
                i += 1
                continue
            
            parts = line.strip().split()
            if len(parts) < 2:
                i += 1
                continue
                
            data_type = parts[0]
            data_label = parts[1]
            
            if self.is_primitive_type(data_type):
                result[data_label] = self.get_default_value(data_type)
                i += 1
            else:
                nested_data, new_idx = self.parse_message_structure(
                    lines, i + 1, indent_level + 1
                )
                result[data_label] = nested_data
                i = new_idx
        
        return result, i
    def parse_service_structure(self, lines : list[str]):
        if '---' not in lines:
            return {}, {}

        sep_index = lines.index('---')

        request_lines = lines[:sep_index]
        response_lines = lines[sep_index + 1:]

        request_data, _ = self.parse_message_structure(request_lines)
        response_data, _ = self.parse_message_structure(response_lines)

        return request_data, response_data
    def do_indent(self, string : str):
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
        if(namespace != ""): return godotHeader + f"namespace {namespace};\n\n"
        else: return godotHeader
    

    def create_cs_variable(self, varType : str, varName : str, varValue : str = None, public :bool = True, jsonSerializable = True):
        returnValue = ""
        name = get_legal_variable_name(varName)
        
        if(jsonSerializable and name!=varName): returnValue += f"[JsonPropertyName(\"{varName}\")]\n"
        if(public): returnValue += "public "
        else: returnValue += "private "
        returnValue += f"{varType} {name}"
        if(varValue == None): returnValue += ";"
        else: returnValue += f"= {varValue};"
        return returnValue + "\n"

            
