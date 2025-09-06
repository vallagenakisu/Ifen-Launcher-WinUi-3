using System;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace IfenLauncher.Server
{
    class IpDetect
    {
        IpDetectListener listener;

        public IpDetect(IpDetectListener listener)
        {
            this.listener = listener;
        }

        /**
         * Link: https://stackoverflow.com/questions/6803073/get-local-ip-address
         */
        internal static string GetLocalIPv4(NetworkInterfaceType _type)
        {  // Checks your IP adress from the local network connected to a gateway. This to avoid issues with double network cards
            string output = "";  // default output
            foreach (NetworkInterface item in NetworkInterface.GetAllNetworkInterfaces()) // Iterate over each network interface
            {  // Find the network interface which has been provided in the arguments, break the loop if found
                if (item.NetworkInterfaceType == _type && item.OperationalStatus == OperationalStatus.Up)
                {   // Fetch the properties of this adapter
                    IPInterfaceProperties adapterProperties = item.GetIPProperties();
                    // Check if the gateway adress exist, if not its most likley a virtual network or smth
                    if (adapterProperties.GatewayAddresses.FirstOrDefault() != null)
                    {   // Iterate over each available unicast adresses
                        foreach (UnicastIPAddressInformation ip in adapterProperties.UnicastAddresses)
                        {   // If the IP is a local IPv4 adress
                            if (ip.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                            {   // we got a match!
                                output = ip.Address.ToString();
                                break;  // break the loop!!
                            }
                        }
                    }
                }
                // Check if we got a result if so break this method
                if (output != "") { break; }
            }
            // Return results
            return output;
        }

        public void RefreshIpAddress()
        {
            try
            {
                string ipAddress = GetLocalIPv4(NetworkInterfaceType.Wireless80211);
                if (string.IsNullOrEmpty(ipAddress))
                {
                    ipAddress = GetLocalIPv4(NetworkInterfaceType.Ethernet);
                }
                if (string.IsNullOrEmpty(ipAddress))
                {
                    ipAddress = GetLocalIPv4(NetworkInterfaceType.GigabitEthernet);
                }
                if (string.IsNullOrEmpty(ipAddress)) listener.IpAddressNotFound();
                else listener.IpAddressFound(ipAddress);
            }
            catch
            {
                listener.IpAddressNotFound();
            }
        }

        private void FindIPAddress(string defaultGatewayIdentifier)
        {
            IPAddress[] hostAddresses = Dns.GetHostAddresses("");

            foreach (IPAddress hostAddress in hostAddresses)
            {
                if (hostAddress.AddressFamily == AddressFamily.InterNetwork &&
                    !IPAddress.IsLoopback(hostAddress) &&  // ignore loopback addresses
                    !hostAddress.ToString().StartsWith("169.254.") && // ignore link-local addresses
                    hostAddress.ToString().StartsWith(defaultGatewayIdentifier)) // matches with default gateway
                {
                    Console.WriteLine("Found!");
                    listener.IpAddressFound(hostAddress.ToString());
                }
                else
                {
                    listener.IpAddressNotFound();
                }
            }
        }

        private IPAddress GetDefaultGateway()
        {
            return NetworkInterface
                .GetAllNetworkInterfaces()
                .Where(n => n.OperationalStatus == OperationalStatus.Up)
                .Where(n => n.NetworkInterfaceType != NetworkInterfaceType.Loopback)
                .SelectMany(n => n.GetIPProperties()?.GatewayAddresses)
                .Select(g => g?.Address)
                .Where(a => a != null)
                // .Where(a => a.AddressFamily == AddressFamily.InterNetwork)
                // .Where(a => Array.FindIndex(a.GetAddressBytes(), b => b != 0) >= 0)
                .FirstOrDefault();
        }
    }
}
