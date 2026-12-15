import os
from subprocess import run
import json
from pathlib import Path
from CSharpProcessing import ROS2CSharpMessage, ROS2CSharpService, ROS2CSharpAction

class Processes:
    def __init__(self):
        self.message_dict = {}
        self.action_dict = {}
        self.service_dict = {}

        self.message_libs = {}
        self.action_libs = {}
        self.service_libs = {}
        self.ros2Primitives = {
            # Boolean
            'bool': False,
            
            # Byte types
            'byte': 0,
            'char': 0,
            
            # Floating point
            'float32': 0.0,
            'float64': 0.0,
            
            # Signed integers
            'int8': 0,
            'int16': 0,
            'int32': 0,
            'int64': 0,
            
            # Unsigned integers
            'uint8': 0,
            'uint16': 0,
            'uint32': 0,
            'uint64': 0,
            
            # Strings
            'string': '',
            'wstring': ''
        }

    

        

    def assign_libs_and_count(self):
        for line in self.message_dict:
            lib = line.split("/")[0]
            self.message_libs[lib] = 0

        for line in self.action_dict:
            lib = line.split("/")[0]
            self.action_libs[lib] = 0

        for line in self.service_dict:
            lib = line.split("/")[0]
            self.service_libs[lib] = 0

            

    def process_msgs(self):
        output = run(["ros2", "interface", "list"], capture_output=True, text=True, check=True)
        output_str = output.stdout
        output_line_split = output_str.split("\n")

        add_message = False
        add_action = False
        add_service = False

        for line in output_line_split:
            if line == "Messages:":
                add_message = True
                add_action = False
                add_service = False
                continue

            elif line == "Actions:":
                add_message = False
                add_action = True
                add_service = False
                continue

            elif line == "Services:":
                add_message = False
                add_action = False
                add_service = True
                continue

            if add_message:
                self.message_dict[line[4:]] = 0 # remove leading spaces

            elif add_action:
                self.action_dict[line[4:]] = 0

            elif add_service:
                self.service_dict[line[4:]] = 0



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
            print(data_label)
            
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

    def parse_action_structure(self, lines):
        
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
        
        goal_msg, _ = self.parse_message_structure(goal_lines)
        result_msg, _ = self.parse_message_structure(result_lines)
        feedback_msg, _ = self.parse_message_structure(feedback_lines)
        
        return goal_msg, result_msg, feedback_msg


    def get_lines(self, ros2_interface_name):
        """Runs a console command to show the message structure of the given interface_name"""
        output = run(
            ["ros2", "interface", "show", ros2_interface_name], 
                        capture_output=True, text=True, check=True)
        lines = output.stdout.strip().split("\n")
        return lines
    def get_file_path(self, save_dir, ros2_interface_name, file_extension, fileName = ""):
        write_directory = Path(save_dir) / ros2_interface_name.split("/")[0] / ros2_interface_name.split("/")[1]
        write_directory.mkdir(parents=True, exist_ok=True)

        if (fileName == ""): fileName = f"{ros2_interface_name.split('/')[2]}"

        path = write_directory / (fileName + file_extension)
        return path



    def convert_to_json(self,save_dir):
        for msg in self.message_dict:
            if self.message_libs[msg.split("/")[0]]:
                line_data, _ = self.parse_message_structure(self.get_lines(srv))
                
                ros_json = {
                    "topic": "",
                    "msgType": msg,
                    "data": line_data
                }

                file_path = self.get_file_path(save_dir, msg, ".json")

                with open(file_path, "w") as json_file:
                    json.dump(ros_json, json_file, indent=4)
                print(json.dumps(ros_json, indent=4))


        for srv in self.service_dict:
            if not self.service_libs[srv.split("/")[0]]:
                continue

            request_data, response_data = self.parse_service_structure(self.get_lines(srv))

            ros_json = {
                "service": "",
                "srvType": srv,
                "request": request_data,
                "response": response_data
            }

            file_path = self.get_file_path(save_dir, srv, ".json")

            with open(file_path, "w") as json_file:
                json.dump(ros_json, json_file, indent=4)

            print(json.dumps(ros_json, indent=4))

        for act in self.action_dict:
            if not self.action_libs[act.split("/")[0]]:
                continue

            goal_msg, result_msg, feedback_msg = self.parse_action_structure(self.get_lines(act))

            ros_json = {
                "action": "",
                "actionType": act,
                "goal": goal_msg,
                "result": result_msg,
                "feedback": feedback_msg
            }

            file_path = self.get_file_path(save_dir, act, ".json")

            with open(file_path, "w") as json_file:
                json.dump(ros_json, json_file, indent=4)

            print(json.dumps(ros_json, indent=4))
    
            
    def convert_to_csharp(self,save_dir):
        save_dir = str(Path(save_dir) / "CSharp")
        for msg in self.message_dict:
            if self.message_libs[msg.split("/")[0]]:
                lines = self.get_lines(msg)

                newROS2SharpFile = ROS2CSharpMessage()

                namespace = f"ROS2Messages.{msg.split("/")[0]}.{msg.split("/")[1]}"
                className = msg.split('/')[2]
                
                file_path = self.get_file_path(save_dir, msg, ".cs")

                fileContent = newROS2SharpFile.createMessageFile(lines, className, msg, namespace, newROS2SharpFile.get_leading_comment(lines))

                with open(file_path, "w") as file:
                    file.write(fileContent)


        for srv in self.service_dict:
            if not self.service_libs[srv.split("/")[0]]:
                continue

            lines = self.get_lines(srv)

            newROS2SharpFile = ROS2CSharpService()

            namespace = f"ROS2Messages.{srv.split("/")[0]}.{srv.split("/")[1]}"
            className = srv.split('/')[2]
            file_path = self.get_file_path(save_dir, srv, ".cs")

            fileContent = newROS2SharpFile.createServiceFile(lines, className, srv, namespace, comment = newROS2SharpFile.get_leading_comment(lines))

            with open(file_path, "w") as file:
                file.write(fileContent)

        for act in self.action_dict:
            if not self.action_libs[act.split("/")[0]]:
                continue

            lines = self.get_lines(act)

            newROS2SharpFile = ROS2CSharpAction()

            namespace = f"ROS2Messages.{act.split("/")[0]}.{act.split("/")[1]}"
            className = act.split('/')[2]
            file_path = self.get_file_path(save_dir, act, ".cs")
            print(file_path)

            fileContent = newROS2SharpFile.createActionFile(lines, className, act, namespace, comment = newROS2SharpFile.get_leading_comment(lines))
            
            with open(file_path, "w") as file:
                file.write(fileContent)




    def is_primitive_type(self, type_string):
    
        base_type = type_string.split('[')[0]
        
        return base_type in self.ros2Primitives



    def get_default_value(self, type_string):
        base_type = type_string.split('[')[0]
        
        if base_type in self.ros2Primitives:
            # It's an array type
            if '[' in type_string:
                return []
            # It's a base type
            return self.ros2Primitives[base_type]
        
        return None


#Preprocess here (gui)




"""
for msg in message_dict:
    output = run(["ros2", "interface", "show", msg], capture_output=True, text=True, check=True)
    output_str = output.stdout
    #print(output_str)
"""
    


#Assumes input of type library/type/name
