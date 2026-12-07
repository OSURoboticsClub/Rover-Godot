
disallowedVarCharacters = {"=": "_EQUALS_", "+": "_PLUS_", "-":"_"}

class CSVar():
    def __init__(self, type: str, name: str, value : str = None, docs : str = ""):
        self.type = type
        self.name = name
        self.value = value
        self.defaultValue = value
        self.docs = docs
    def legal_name(varName):
        """Static function returning a legal CSharp variable name given any string (removes disallower characters like '=')"""
        name = varName
        if(any(c in name for c in disallowedVarCharacters.keys())):
            for i in disallowedVarCharacters.keys():
                name = name.replace(i, disallowedVarCharacters[i])
            print(name, varName)
        return name
    def definition_string(self, public :bool = True, jsonSerializable = True, getSet = True, override = False):
        """Returns a string that string that represents the definition of this variable in CSharp """
        returnValue = ""
        name = CSVar.legal_name(self.name)

        if(self.docs != ""):
            returnValue += f"/** <summary>{self.docs}</summary> */\n"
        
        if(jsonSerializable and name!=self.name): returnValue += f"[JsonPropertyName(\"{self.name}\")]\n"
        if(public): returnValue += "public "
        else: returnValue += "private "
        if(override): returnValue += "override "
        returnValue += f"{self.type} {name}"
        if(getSet): returnValue += " { get; set; }"
        if(self.value != None): returnValue += f"= {self.value};"
        elif(not getSet): returnValue += ";"
        return returnValue + "\n"
    def arguement_string(self):
        """Returns a string that string that represents this varible as an arguement of a function"""
        name = CSVar.legal_name(self.name)
        returnString = f"{self.type} {name}"
        if(self.value != None): returnString += f" = {self.value}"
        return returnString