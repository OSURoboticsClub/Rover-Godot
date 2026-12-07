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

    private Dictionary<string, JObject> latestMessages         = new Dictionary<string, JObject>();
    private Dictionary<string, IROS2ServiceCall> serviceListeners = new Dictionary<string, IROS2ServiceCall>();
    private Dictionary<string, IROS2ActionCall> actionListeners = new Dictionary<string, IROS2ActionCall>();

    private Dictionary<string, JObject> latestActionResponses  = new Dictionary<string, JObject>();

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
    [Export] public ulong serviceCallTimeout = 5; 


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
                    latestMessages[topic] = message;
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
                    GD.Print($"Updated response for service {message.service}");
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
                if(!string.IsNullOrEmpty(actionName))
                {
                    if(showDebugLogs)
                        GD.Print($"Updated response for action {actionName}");
                    latestActionResponses[actionName] = message;
                    actionListeners[actionName].add_update(jsonString);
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
            if(Time.GetTicksMsec() - serviceCall.sentTimestamp > serviceCallTimeout * 1000)
            {
                serviceCall.timeout();
                serviceListeners.Remove(serviceKey);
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
    public void ConfigureSubscription(string topic, string msgType)
    {
        string message = topic + ";" + msgType;

        if(subscriptionSend == null)
        {
            GD.PrintErr($"Connection for configuring subscriptions not established");
            return;
        }

        try
        {
            byte[] data = Encoding.UTF8.GetBytes(message);
            subscriptionSend.PutPacket(data);
            
            if(showDebugLogs)
                GD.Print($"Configured subscription for {topic}");
        }
        catch(System.Exception e)
        {
            GD.PrintErr($"Failed to configure subscription for {topic}: {e.Message}");
        }
    }

    /**
     * Publishes to a ROS topic
     *
     * @param message a string containing the JSON to be sent to ROS, in the format specified in README.md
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
                GD.Print($"Published: {message}");
        }
        catch(System.Exception e)
        {
            GD.PrintErr($"Failed to publish data: {e.Message}");
        }
    }

    /**
     * Makes a request to a ROS service and waits for a response
     *
     * @param message a string containing the JSON to be sent to ROS, in the format specified in README.md
     * @param serviceKey an optional parameter containing the key for the service the request is being made to
     * @return a JObject representing the response if recieved, or an empty JObject if the function times out
     */
    public ROS2ServiceCall<T> PublishClientReq<T>(T message, string serviceKey = null) where T : BaseService
    {
        if(serviceSend == null)
        {
            GD.PrintErr("Connection for making service requests not established");
        }

        try
        {
            var call = new ROS2ServiceCall<T>(message);
            if(string.IsNullOrEmpty(serviceKey)) 
                serviceKey = message.service;

            byte[] data = Encoding.UTF8.GetBytes(message.to_json());
            serviceSend.PutPacket(data);

            if(showDebugLogs)
                GD.Print($"Made service request for {serviceKey} (will wait for response)");
            
            call.sentTimestamp = Time.GetTicksMsec();
            call.resolved = false;
            if(serviceListeners.ContainsKey(serviceKey)) serviceListeners[serviceKey].timeout();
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
     * @param message a string containing the JSON to be sent to ROS, in the format specified in README.md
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
     * @param message a string containing the JSON to be sent to ROS, in the format specified in README.md
     * @param actionName an optional parameter containing the name for the action the request is being made to
     */
    public ROS2ActionCall<T> PublishActionReq<T>(T message, string actionName = null) where T : BaseAction
    {
        if(actionSend == null)
        {
            GD.PrintErr("Connection for making service requests not established");
            return null;
        }

        try
        {
            var call = new ROS2ActionCall<T>(message);
            if(string.IsNullOrEmpty(actionName))
            {
                actionName = message.action;
            }

            GD.Print("Sent action", message.to_json());

            byte[] data = Encoding.UTF8.GetBytes(message.to_json());
            actionSend.PutPacket(data);

            if(showDebugLogs)
                GD.Print($"Made action request for {actionName}");

            call.sentTimestamp = Time.GetTicksMsec();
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
     * Gets the latest message for a ROS topic
     *
     * @param topic the ROS topic
     * @return a JObject representing the latest message if any have been recieved, or an empty JObject otherwise
     */
    public JObject GetLatestMessage(string topic)
    {
        latestMessages.TryGetValue(topic, out JObject msg);
        return msg;
    }

    /**
     * Gets the latest feedback or results for a ROS action
     *
     * @param actionName the name of the action
     * @return a JObject representing the latest feedback or result if either have been recieved, or an empty JObject otherwise
     */
    public JObject GetLatestActionResponse(string actionName)
    {
        latestActionResponses.TryGetValue(actionName, out JObject msg);
        return msg;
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
