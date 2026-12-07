from . import CSVar

class CSRecord:
    def __init__(self, name):
        self.name = name
        self.vars: list[CSVar] = []

    def fromLines(self, line_data : dict, records : list):
        """Recursively interates through a dictionary, adding the variable to itself, and if a key is another dictionary, creates a new record for it"""
        match : CSRecord = next((self.name in record.name for record in records), None)
        
        if(match):
            while next((self.name in record.name for record in records), None):
                self.name += "_"
        
        records.insert(0, self)
        for i in line_data.keys():
            i:str
            if(type(line_data[i])==dict): 
                newRecord, records = CSRecord(i.capitalize()).fromLines(line_data[i], records)
                self.vars[i] = CSVar(i.capitalize(), "new()")
                continue
            self.vars.append(line_data[i])

        
        return self, records
    def definition_string(self):
        """Returns a string that represents this record's definition in C#"""
        returnString = f"public record {self.name} () " +"{\n"
        for var in self.vars:
            returnString += var.definition_string()
        return returnString + "}\n"
    