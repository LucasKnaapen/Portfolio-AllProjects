using System.Net;
using System.Net.Sockets;
using System.Text;
using UnityEngine;
using System.Collections;

public class ArduinoUdpReceiver : MonoBehaviour
{
    private UdpClient client;
    public int port = 8888; // moet overeenkomen met Python script
    public Bird bird;

    private bool canJump = true;
    public float jumpCooldown = 0.5f; // halve seconde pauze tussen sprongen

    void Start()
    {
        try
        {
            client = new UdpClient();
            client.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
            client.Client.Bind(new IPEndPoint(IPAddress.Any, port));
            client.Client.ReceiveTimeout = 10;
            Debug.Log("[UDP] Listener started on port " + port);
        }
        catch (SocketException e)
        {
            Debug.LogError("[UDP] Init failed: " + e.Message);
        }
    }

    void Update()
    {
        try
        {
            while (client.Available > 0)
            {
                IPEndPoint anyIP = new IPEndPoint(IPAddress.Any, port);
                byte[] data = client.Receive(ref anyIP);

                string text = Encoding.ASCII.GetString(data).Trim();
                Debug.Log("[UDP] Received: " + text);

                // Als Python "1" stuurt -> jump
                if (text == "1")
                {
                    if (canJump && bird != null && bird.IsAlive())
                    {
                        Debug.Log("[Game] Jump triggered by camera!");
                        bird.JumpFromSensor();
                        StartCoroutine(JumpCooldownRoutine());
                    }
                    else
                    {
                        if (!canJump) Debug.Log("[Game] Jump on cooldown.");
                        if (bird == null) Debug.Log("[Game] Bird reference missing.");
                        else if (!bird.IsAlive()) Debug.Log("[Game] Bird is dead.");
                    }
                }
            }
        }
        catch (SocketException ex)
        {
            if (ex.SocketErrorCode != SocketError.TimedOut)
                Debug.LogWarning("[UDP] Read error: " + ex.Message);
        }
    }

    IEnumerator JumpCooldownRoutine()
    {
        canJump = false;
        yield return new WaitForSeconds(jumpCooldown);
        canJump = true;
    }

    void OnDestroy()
    {
        if (client != null)
        {
            client.Close();
            client = null;
        }
    }

    void OnApplicationQuit()
    {
        if (client != null)
        {
            client.Close();
            client = null;
        }
    }
}
