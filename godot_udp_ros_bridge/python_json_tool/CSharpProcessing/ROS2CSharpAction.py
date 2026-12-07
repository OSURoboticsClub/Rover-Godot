from . import ROS2CSharpBase, CSRecord, msgType, CSFunction
import json
class ROS2CSharpAction(ROS2CSharpBase):
    def createActionFile(self, lines:list[str], className : str, srv : str, namespace : str = "", comment : str = "") -> str:
        goal_msg, result_msg, feedback_msg, nested_goal, nested_msg, nested_feedback = self.parse_action_structure(lines)
        
        ros_json = {
            "action": "",
            "actionType": srv,
            "goal": nested_goal,
            "result": nested_msg,
            "feedback": nested_feedback
        }

        _, goalRecords = CSRecord("Goal").fromLines(goal_msg, [])  
        _, resultRecords = CSRecord("Result").fromLines(result_msg, [])
        _, feedbackRecords = CSRecord("Feedback").fromLines(feedback_msg, [])

        has_feedback_function = CSFunction(
            type="bool",
            name="has_feedback",
            content="return feedback != null;",
            docs="Returns whether feedback is null, which represents if feedback has been recieved yet.",
            override=True
        )
        has_result_function = CSFunction(
            type="bool",
            name="has_result",
            content="return result != null;",
            docs="Returns whether result is null, which represents if the action has concluded.",
            override=True
        )
    
        if(comment != ""): comment = f"/** <summary>{comment}</summary> */"

        jsonClass = self.generate_json_serializable_class(className, 
                                                          msgType.ACTION, 
                                                          srv, 
                                                          goalRecords + resultRecords + feedbackRecords, 
                                                          comment, 
                                                          additionalFunctions=[has_feedback_function, has_result_function])

        return self.disclaimer + "// JSON PREVIEW :\n" +  self.commment_string(json.dumps(ros_json, indent=3)) + "\n" +  self.do_indent(
            self.get_header(namespace) +
            jsonClass +'\n')
        