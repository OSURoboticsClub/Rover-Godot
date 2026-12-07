from . import CSVar

class CSFunction():
    def __init__(self, type:str, name:str, args:list[CSVar]=[], content:str = "", docs : str = "", override = False):
        self.type = type
        self.name = name
        self.args = args
        self.content = content
        self.docs = docs
        self.override = override
    def definition_string(self, public = True):
        """Returns a string representing the definition of this function"""
        returnString = ""

        if(self.docs != ""):
            returnString += f"/** <summary>{self.docs}</summary> */\n"
        # Is it public?
        if(public): returnString += "public "
        else: returnString += "private "
        # Is it overriding another function?
        if(self.override): returnString += "override "
        # Insert type and name
        returnString += f"{self.type} {self.name}("
        # Add arguements
        for i in range(len(self.args)):
            returnString += f"{self.args[i].arguement_string()}"
            if(i != len(self.args)-1): returnString += ", "
        returnString += ") {\n"
        # Add the content of the function
        returnString += self.content
        if(not self.content.endswith("\n")): returnString += "\n"
        # Adds the closing curly brace
        return returnString + "}\n"
