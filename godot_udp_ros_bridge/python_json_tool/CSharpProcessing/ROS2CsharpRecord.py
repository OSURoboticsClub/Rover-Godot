from . import get_legal_variable_name, create_cs_variable


class ROS2Record:
    def __init__(self, name):
        self.name = name
        self.vars: dict[tuple[str, str]] = {}

    def fromLines(self, line_data : dict, records : list):
        match : ROS2Record = next((self.name in record.name for record in records), None)
        
        if(match):
            while next((self.name in record.name for record in records), None):
                self.name += "_"
        
        records.insert(0, self)
        for i in line_data.keys():
            i:str
            if(type(line_data[i])==dict): 
                print("new record just dropped")
                newRecord, records = ROS2Record(i.capitalize()).fromLines(line_data[i], records)
                self.vars[i] = ((i.capitalize(), "new()"), "")
                continue
            self.vars[i] = line_data[i]

        
        return self, records
    def toString(self):
        returnString = f"public record {self.name} () " +"{\n"
        for i in self.vars.keys():
            returnString += create_cs_variable(self.vars[i][0][0], i, self.vars[i][0][1], comment=self.vars[i][1])
        return returnString + "}\n"
    