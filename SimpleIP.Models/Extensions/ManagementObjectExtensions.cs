using System.Management;

namespace SimpleIP.Extensions;

public static class ManagementObjectExtensions
{
    public static uint InvokeMethod(this ManagementObject managementObject, string methodName)
    {
        return managementObject.InvokeMethod(methodName, null) is not Dictionary<string, object> result ? 0 : (uint)result["ReturnValue"];
    }

    public static uint InvokeMethod(this ManagementObject managementObject, string methodName, params object[] args)
    {
        return managementObject.InvokeMethod(methodName, args) is not Dictionary<string, object> result ? 0 : (uint)result["ReturnValue"];
    }
}
