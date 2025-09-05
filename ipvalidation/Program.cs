string ipv4 = "192.168.1.109";

//is_valid_ip(ipv4);
Console.WriteLine(ipv4+":is valid:"+is_valid_ip(ipv4));
// Test various IP addresses
string[] testIPs = {
    "192.168.1.109",    // Valid
    "192.168.1.1",      // Valid
    "0.0.0.0",          // Valid
    "255.255.255.255",  // Valid
    "192.168.01.109",   // Invalid (leading zero)
    "192.168.1.256",    // Invalid (out of range)
    "192.168.1",        // Invalid (only 3 segments)
    "192.168.1.109.1",  // Invalid (5 segments)
    "192.168.1.-1",     // Invalid (negative)
    "192.168.1.abc",    // Invalid (not numeric)
    "",                 // Invalid (empty)
    null ,               // Invalid (null)
    "test"                // Invalid (non-numeric)
};

foreach (string ip in testIPs)
{
    Console.WriteLine($"{ip ?? "null"}: is valid: {is_valid_ip(ip)}");
}

bool is_valid_ip(string ipadd)
{
    //if (ipadd == null || ipadd.Length<1)
    //{
    //    return false;
    //}
    if (string.IsNullOrEmpty(ipadd)) { 
        return false;
    }
    string[] validIp = ipadd.Split(".");
    int scount = validIp.Length;
    if(scount != 4)
    {
        return false;
    }

    foreach (string s in validIp)
    {
        if(string.IsNullOrEmpty(s))
        {
            return false;
        }
        if (s.Length>1 && s[0]=='0')
        {
            return false;
        }
        //for each segement form 0-256
        if(!int.TryParse(s, out int n) || n<0 || n>255)
        {
            return false;
        }
       // Console.WriteLine(s);
    }
    return true;

}
