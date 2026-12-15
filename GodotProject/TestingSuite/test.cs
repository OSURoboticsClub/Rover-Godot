using Godot;
using Gst;
using System;
using System.Text.Json;
using ROS2Messages.action_tutorials_interfaces.action;
using ROS2Messages.sensor_msgs;
using ROS2Messages.example_interfaces.srv;
public partial class test : Node
{
    Button actionTestButton;
    Button serviceTestButton;
    Button publishTestButton;
    Button subscribeTestButton;

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        actionTestButton = GetNode<Button>("ActionTestButton");
        serviceTestButton = GetNode<Button>("ServiceTestButton");
        publishTestButton = GetNode<Button>("PublishTestButton");
        subscribeTestButton = GetNode<Button>("SubscribeTestButton");

        actionTestButton.Pressed += ActionTutorialCall;
        serviceTestButton.Pressed += ServiceTutorialCall;
        publishTestButton.Pressed += MessageTutorialPublish;
        subscribeTestButton.Pressed += MessageTutorialSubscribe;

    }
    /** Calls the fibbonachi example action:
    ros2 run action_tutorials_py fibbonacci_action_server
    */
    public void ActionTutorialCall()
    {
        GD.Print("Now running Action Test");
        Fibonacci newAction = new()
        {
            action = "fibonacci",
            goal = new()
            {
                order = 20
            },
        };
        var actionListener = UdpController.inst.PublishActionReq(newAction);
        actionListener.on_feedback_recieved += (action) => {
            GD.Print("Feedback: " + string.Join(", ", action.feedback.partial_sequence));
        };
        actionListener.on_result_recieved += (action, timeout) => {
            GD.Print("Result: " + string.Join(", ", action.result.sequence));
        };
    }
    /** Calls the add_two_ints example service:
    ros2 run demo_nodes_py add_two_ints_server
    */
    public void ServiceTutorialCall()
    {
        GD.Print("Now running Serivice Test, adding 78 and 23");
        AddTwoInts newRequest = new()
        {
            service = "add_two_ints",
            request = new()
            {
                a = 78,
                b = 23
            }
        };
        GD.Print(newRequest.to_json());
        var serviceListener = UdpController.inst.PublishClientReq(newRequest);
        serviceListener.on_response_recieved += (service, timeout) => {
            if (timeout)
            {
                GD.Print("Request Timed out.");
                return;
            }
            GD.Print("Response: " + service.response.sum);
        };
    }

    /** Publishes to the example topic "chatter":
    ros2 run demo_nodes_py listener
    */
    public void MessageTutorialPublish()
    {
        GD.Print("Now running Message Publishing Test, chatting Hello, World, Its, Godot");

        ROS2Messages.std_msgs.msg.String newMessage = new()
        {
            topic = "chatter",
            data = new()
            {
                data = "Hello"
            }
        };
        newMessage.publish();
        newMessage.data.data = "World";
        newMessage.publish();
        newMessage.data.data = "Its";
        newMessage.publish();
        newMessage.data.data = "Godot";
        newMessage.publish();
    }

    /** Publishes to the example topic "chatter":
    ros2 run demo_nodes_py talker
    */
    public void MessageTutorialSubscribe()
    {
        GD.Print("Now running Message Subscribtion Test, subscribing to chatter");

        var listener = UdpController.inst.ConfigureSubscription<ROS2Messages.std_msgs.msg.String>("chatter");
        listener.on_recieve += (message) =>
        {
            GD.Print("Recieved: " + message.data.data);
        };
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
        
    }
}
