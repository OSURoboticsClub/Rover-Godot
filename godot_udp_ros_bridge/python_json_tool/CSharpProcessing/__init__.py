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
from enum import Enum

class msgType(Enum):
    MESSAGE = 1
    SERVICE = 2
    ACTION = 3

def create_cs_variable(varType : str, varName : str, varValue : str = None, public :bool = True, jsonSerializable = True, getSet = True, override = False, comment = ""):
    returnValue = ""
    name = get_legal_variable_name(varName)

    if(comment != ""):
        returnValue += f"/** <summary>{comment}</summary> */\n"
    
    if(jsonSerializable and name!=varName): returnValue += f"[JsonPropertyName(\"{varName}\")]\n"
    if(public): returnValue += "public "
    else: returnValue += "private "
    if(override): returnValue += "override "
    returnValue += f"{varType} {name}"
    if(getSet): returnValue += " { get; set; }"
    if(varValue != None): returnValue += f"= {varValue};"
    elif(not getSet): returnValue += ";"
    return returnValue + "\n"

from CSharpProcessing.ROS2CsharpRecord import ROS2Record
from CSharpProcessing.ROS2CSharpBase import ROS2CSharpBase, ROS2Record, get_legal_variable_name
from CSharpProcessing.ROS2CSharpMessage import ROS2CSharpMessage
from CSharpProcessing.ROS2CSharpService import ROS2CSharpService
from CSharpProcessing.ROS2CSharpAction import ROS2CSharpAction
