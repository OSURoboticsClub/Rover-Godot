from . import ROS2CSharpBase, ROS2Record, get_legal_variable_name, msgType
import json
class ROS2CSharpAction(ROS2CSharpBase):
    def createActioionFile(self, lines:list[str], className : str, srv : str, namespace : str = "", comment : str = "") -> str:
        goal_msg, result_msg, feedback_msg, nested_goal, nested_msg, nested_feedback = self.parse_action_structure(lines)
        
        ros_json = {
            "action": "",
            "actionType": srv,
            "goal": nested_goal,
            "result": nested_msg,
            "feedback": nested_feedback
        }

        _, goalRecords = ROS2Record("Goal").fromLines(goal_msg, [])  
        _, resultRecords = ROS2Record("Result").fromLines(result_msg, [])
        _, feedbackRecords = ROS2Record("Feedback").fromLines(feedback_msg, [])
    
        if(comment != ""): comment = f"/** <summary>{comment}</summary> */"

        jsonClass = self.generate_json_serializable_class(className, msgType.ACTION, srv, goalRecords + resultRecords + feedbackRecords, comment)

        return self.disclaimer + "// JSON PREVIEW :\n" +  self.commment_string(json.dumps(ros_json, indent=3)) + "\n" +  self.do_indent(
            self.get_header(namespace) +
            jsonClass +'\n')
        