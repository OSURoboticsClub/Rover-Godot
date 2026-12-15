using Godot;
using Newtonsoft.Json.Linq;
using ROS2Messages;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using ROS2Messages.std_srvs.srv;
using System.Net.Cache;

// NOTE: this script uses an autoload! if it is removed using `free()` or `queue_free()`, Godot will crash!
// the reason autoloads are used here is because we need access to functions like _Ready() and _Process(), which would not be accessible with a static class

public partial class UdpController : Node
{
    public static UdpController inst { get; private set; }

    private PacketPeerUdp publishSend = new PacketPeerUdp();

    private PacketPeerUdp subscriptionSend = new PacketPeerUdp();
    private PacketPeerUdp subscriptionReceive = new PacketPeerUdp();

    private PacketPeerUdp serviceSend = new PacketPeerUdp();
    private PacketPeerUdp serviceReceive = new PacketPeerUdp();

    private PacketPeerUdp actionSend = new PacketPeerUdp();
    private PacketPeerUdp actionReceive = new PacketPeerUdp();

    private Dictionary<string, IROS2MessageSubscriber> subscriptionListeners = new Dictionary<string, IROS2MessageSubscriber>();
    private Dictionary<string, IROS2ServiceCall> serviceListeners = new Dictionary<string, IROS2ServiceCall>();
    private Dictionary<string, IROS2ActionCall> actionListeners = new Dictionary<string, IROS2ActionCall>();

    [ExportCategory("UDP Configuration")]
    [Export] string serverIP = "127.0.0.1";

    [ExportGroup("UDP Ports")]
    [Export] int publishSendPort = 65434;

    [Export] int subscriptionSendPort    = 65436;
    [Export] int subscriptionReceivePort = 65435;

    [Export] int serviceSendPort = 65437;
    [Export] int serviceReceivePort = 65438;

    [Export] int actionSendPort = 65439;
    [Export] int actionReceivePort = 65440;

    [ExportCategory("Timeout Configuration")]
    [Export] public ulong serviceCallTimeout = 5; // how long to wait before timing out a service request (in seconds)
    [Export] public ulong actionCallTimeout = 5; // how long to wait before timing out a action request (in seconds)

    [ExportCategory("Connection Status")]
    [Export] public bool showDebugLogs = true;

    /**
     * Initializes the UDP clients used to communicate with ROS
     */
    public override void _Ready()
    {
        inst = this;

        Error? err = Error.Ok;

        err = publishSend.SetDestAddress(serverIP, publishSendPort);
        if(err != Error.Ok)
        {
            publishSend = null;
            GD.PrintErr($"Couldn't configure UDP client for publishing: {err}");
        }

        err = subscriptionSend.SetDestAddress(serverIP, subscriptionSendPort);
        if(err != Error.Ok)
        {
            subscriptionSend = null;
            GD.PrintErr($"Couldn't configure UDP client for configuring subscription: {err}");
        }

        err = subscriptionReceive.Bind(subscriptionReceivePort);
        if(err != Error.Ok)
        {
            subscriptionReceive = null;
            GD.PrintErr($"Couldn't configure UDP client for receiving subscription: {err}");
        }

        err = serviceSend.SetDestAddress(serverIP, serviceSendPort);
        if(err != Error.Ok)
        {
            serviceSend = null;
            GD.PrintErr($"Couldn't configure UDP client for sending service request: {err}");
        }

        err = serviceReceive.Bind(serviceReceivePort);
        if(err != Error.Ok)
        {
            serviceReceive = null;
            GD.PrintErr($"Couldn't configure UDP client for receiving service response: {err}");
        }

        err = actionSend.SetDestAddress(serverIP, actionSendPort);
        if(err != Error.Ok)
        {
            actionSend = null;
            GD.PrintErr($"Couldn't configure UDP client for sending action request: {err}");
        }

        err = actionReceive.Bind(actionReceivePort);
        if(err != Error.Ok)
        {
            actionReceive = null;
            GD.PrintErr($"Couldn't configure UDP client for receiving action response: {err}");
        }

        if(showDebugLogs)
            GD.Print("UDP Controller initialized!");

    }

    /**
     * Checks for data sent from ROS and stores it in the appropriate dictionary
     */
    public override void _Process(double delta)
    {
        while(subscriptionReceive != null && subscriptionReceive.GetAvailablePacketCount() > 0)
        {
            try
            {
                byte[] data = subscriptionReceive.GetPacket();
                string jsonString = Encoding.UTF8.GetString(data);
                JObject message = JObject.Parse(jsonString);
                string topic = message["topic"]?.ToString();
                if(!string.IsNullOrEmpty(topic))
                {
                    if(showDebugLogs)
                        GD.Print($"Received new data for subscription to topic {topic}");
                    subscriptionListeners[topic].add_message(jsonString);
                }
            }
            catch(System.Exception e)
            {
                GD.PrintErr($"Failed to receive/parse UDP message: {e.Message}");
            }
        }

        while(serviceReceive != null && serviceReceive.GetAvailablePacketCount() > 0)
        {
            try
            {
                byte[] data = serviceReceive.GetPacket();
                string jsonString = Encoding.UTF8.GetString(data);
                Empty message = JsonSerializer.Deserialize<Empty>(jsonString);

                if(string.IsNullOrEmpty(message.service)) continue;

                if(showDebugLogs)
                {
                    GD.Print($"Updated response for service {message.service}");
                    GD.Print($"Service Respose: ", jsonString);
                }

                serviceListeners[message.service].addResponse(jsonString);
                serviceListeners.Remove(message.service);

            }
            catch(System.Exception e)
            {
                GD.PrintErr($"Failed to receive/parse UDP service: {e.Message}");
            }
        }

        while(actionReceive != null && actionReceive.GetAvailablePacketCount() > 0)
        {
            try
            {
                byte[] data = actionReceive.GetPacket();
                if (data == null || data.Length == 0)
                    continue;
                string jsonString = Encoding.UTF8.GetString(data);
                JObject message = JObject.Parse(jsonString);

                string actionName = message["action"]?.ToString();
                if(string.IsNullOrEmpty(actionName))
                    continue;

                if(message.ContainsKey("accepted"))
                {
                    if(message["accepted"].Value<bool>())
                    {
                        if(showDebugLogs)
                            GD.Print($"Request for action {actionName} succeeded");
                        actionListeners[actionName].accepted = true;
                    }
                    else
                    {
                        if(showDebugLogs)
                            GD.Print($"Request for action {actionName} failed");
                        actionListeners[actionName].timeout();
                    }
                }
                else if(message.ContainsKey("cancel") && message["cancel"].Value<bool>())
                {
                    if(showDebugLogs)
                        GD.Print($"Cancellation for action {actionName} succeeded");
                    actionListeners[actionName].timeout();
                }
                else
                {
                    if(showDebugLogs)
                        GD.Print($"Updated response for action {actionName}");
                    if (actionListeners[actionName].add_update(jsonString))
                        actionListeners.Remove(actionName);
                }
            }
            catch(System.Exception e)
            {
                GD.PrintErr($"Failed to receive/parse UDP message: {e.Message}");
            }
        }

        // Check for service timeouts. TODO: Use a timer instead to handle timeouts
        foreach (var (serviceKey, serviceCall) in serviceListeners)
        {
            if(serviceCall.resolved) {
                serviceListeners.Remove(serviceKey);
                continue;
            }

            if(Time.GetTicksMsec() - serviceCall.sent_timestamp > serviceCallTimeout * 1000)
            {
                serviceCall.timeout();
                serviceListeners.Remove(serviceKey);
                continue;
            }
        }

        foreach (var (actionKey, actionCall) in actionListeners)
        {
            if(actionCall.resolved) {
                actionListeners.Remove(actionKey);
                continue;
            }

            if(!actionCall.accepted && Time.GetTicksMsec() - actionCall.last_update_timestamp > actionCallTimeout * 1000)
            {
                actionCall.timeout();
                actionListeners.Remove(actionKey);
                continue;
            }
        }
    }

    /**
     * Creates a subscription to a ROS topic
     *
     * @param topic the topic to subscribe to
     * @param msgType a ROS interface string describing the type of data that will be received
     */
    public ROS2MessageSubscriber<T> ConfigureSubscription<T>(string topic, string msgType="") where T : BaseMessage, new()
    {
        if(string.IsNullOrEmpty(msgType)) msgType = new T().msgType;
        string message = topic + ";" + msgType;

        if(subscriptionSend == null)
        {
            GD.PrintErr($"Connection for configuring subscriptions not established");
            return null;
        }

        try
        {
            if(subscriptionListeners.ContainsKey(topic))
            {
                return (ROS2MessageSubscriber<T>) subscriptionListeners[topic];
            }

            byte[] data = Encoding.UTF8.GetBytes(message);
            subscriptionSend.PutPacket(data);
            GD.Print(message);

            var newSubscriber = new ROS2MessageSubscriber<T>(new T())
            {
                last_update_timestamp = Time.GetTicksMsec()
            };
            GD.Print(newSubscriber.message.msgType);
            subscriptionListeners[topic] = newSubscriber;


            if(showDebugLogs)
                GD.Print($"Configured subscription for {topic}");
            return newSubscriber;
        }
        catch(System.Exception e)
        {
            GD.PrintErr($"Failed to configure subscription for {topic}: {e.Message}");
        }
        return null;
    }

    /**
     * Publishes to a ROS topic
     *
     * @param message any ROS2 Message class
     */
    public void PublishMessage(BaseMessage message)
    {
        if(publishSend == null)
        {
            GD.PrintErr($"Connection for publishing not established");
            return;
        }

        try
        {
            string json_string = message.to_json();
            byte[] data = Encoding.UTF8.GetBytes(json_string);
            publishSend.PutPacket(data);

            if(showDebugLogs)
                GD.Print($"Published: {json_string}");
        }
        catch(System.Exception e)
        {
            GD.PrintErr($"Failed to publish data: {e.Message}");
        }
    }

    /**
     * Makes a request to a ROS service and waits for a response
     *
     * @param message any ROS2 Service class
     * @param serviceKey an optional parameter containing the key for the service the request is being made to
     * @return a ROS2ServiceCall containing the information for the service
     */
    public ROS2ServiceCall<T> PublishClientReq<T>(T message, string serviceKey = null) where T : BaseService
    {
        if(serviceSend == null)
        {
            GD.PrintErr("Connection for making service requests not established");
        }

        try
        {
            ROS2ServiceCall<T> call = new ROS2ServiceCall<T>(message);
            if(string.IsNullOrEmpty(serviceKey))
                serviceKey = message.service;

            byte[] data = Encoding.UTF8.GetBytes(message.to_json());
            serviceSend.PutPacket(data);

            if(showDebugLogs)
                GD.Print($"Made service request for {serviceKey} (will wait for response)");

            call.sent_timestamp = Time.GetTicksMsec();
            call.resolved = false;

            if(serviceListeners.ContainsKey(serviceKey))
                serviceListeners[serviceKey].timeout();

            serviceListeners[serviceKey] = call;

            return call;
        }
        catch(System.Exception e)
        {
            GD.PrintErr($"Failed to make service request: {e.Message}");
        }
        return null;

    }


    /**
    * Makes a request to a ROS service and does not wait for a response
    *
    * @param message any ROS2 Service class
    */
    public void SendClientReq(BaseService message)
    {
        if(serviceSend == null)
        {
            GD.PrintErr("Connection for making service requests not established");
            return;
        }

        try
        {
            byte[] data = Encoding.UTF8.GetBytes(message.to_json());
            serviceSend.PutPacket(data);
        }
        catch(System.Exception e)
        {
            GD.PrintErr($"Failed to make service request: {e.Message}");
        }
    }

    /**
    * Requests ROS to start an action
    *
    * @param message any ROS2 Action class
    * @param actionName an optional parameter containing the name for the action the request is being made to
    * @return a ROS2ActionCall containing the information for the service
    */
    public ROS2ActionCall<T> PublishActionReq<T>(T message, string actionName = null) where T : BaseAction
    {
        if(actionSend == null)
        {
            GD.PrintErr("Connection for making action requests not established");
            return null;
        }

        try
        {
            var call = new ROS2ActionCall<T>(message);
            if(string.IsNullOrEmpty(actionName))
                actionName = message.action;

            GD.Print("Sent action", message.to_json());

            byte[] data = Encoding.UTF8.GetBytes(message.to_json());
            actionSend.PutPacket(data);

            if(showDebugLogs)
                GD.Print($"Made action request for {actionName}");

            call.last_update_timestamp = Time.GetTicksMsec();
            call.resolved = false;
            if(serviceListeners.ContainsKey(actionName)) serviceListeners[actionName].timeout();
            actionListeners[actionName] = call;

            return call;
        }
        catch(System.Exception e)
        {
            GD.PrintErr($"Failed to make action request: {e.Message}");
        }
        return null;
    }

    /**
     * Request ROS to cancel an action
     *
     * @param actionName the name of the action being cancelled
     */
    public void CancelAction(string actionName)
    {
        if(actionSend == null)
        {
            GD.PrintErr("Connection for making action requests not established");
            return;
        }

        try
        {
            byte[] data = Encoding.UTF8.GetBytes($"{{\"action\": \"{actionName}\", \"cancel\": true}}");
            actionSend.PutPacket(data);

            if(showDebugLogs)
                GD.Print($"Made cancel request for {actionName}");

            return;
        }
        catch(System.Exception e)
        {
            GD.PrintErr($"Failed to make action request: {e.Message}");
        }
    }

    public void _Exit_Tree()
    {
        if(publishSend != null)
            publishSend.Close();
        if(subscriptionSend != null)
            subscriptionSend.Close();
        if(subscriptionReceive != null)
            subscriptionReceive.Close();
        if(serviceSend != null)
            serviceSend.Close();
        if(serviceReceive != null)
            serviceReceive.Close();
        if(actionSend != null)
            actionSend.Close();
        if(actionReceive != null)
            actionReceive.Close();

        if(showDebugLogs)
            GD.Print("UdpController closed");
    }
}
