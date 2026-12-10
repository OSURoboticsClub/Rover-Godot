def tabs(num : int):
    v = ""
    for i in range(num):
        v+= "    "
    return v
from CSharpProcessing.CSComponenets import createComment

from enum import Enum

class msgType(Enum):
    MESSAGE = 1
    SERVICE = 2
    ACTION = 3


from CSharpProcessing.CSComponenets import CSVar, CSRecord, CSFunction
from CSharpProcessing.ROS2CSharpBase import ROS2CSharpBase
from CSharpProcessing.ROS2CSharpMessage import ROS2CSharpMessage
from CSharpProcessing.ROS2CSharpService import ROS2CSharpService
from CSharpProcessing.ROS2CSharpAction import ROS2CSharpAction
