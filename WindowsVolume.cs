using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Meower;

internal static class WindowsVolume
{
    private const float MaximumVolume = 1.0f;
    private const uint AnyComActivationContext = 23; // CLSCTX_ALL

    internal static void CapAtHalf()
    {
        IMMDeviceEnumerator? enumerator = null;
        IMMDevice? device = null;
        object? endpoint = null;

        try
        {
            enumerator = (IMMDeviceEnumerator)new MMDeviceEnumerator();
            enumerator.GetDefaultAudioEndpoint(DataFlow.Render, DeviceRole.Console, out device);

            var volumeInterfaceId = typeof(IAudioEndpointVolume).GUID;
            device.Activate(in volumeInterfaceId, AnyComActivationContext, IntPtr.Zero, out endpoint);
            var volume = (IAudioEndpointVolume)endpoint;

            volume.GetMasterVolumeLevelScalar(out float currentVolume);
            if (currentVolume < MaximumVolume)
                volume.SetMasterVolumeLevelScalar(MaximumVolume, IntPtr.Zero);
        }
        catch (Exception exception) when (exception is COMException or UnauthorizedAccessException)
        {
            Debug.WriteLine($"Unable to cap the Windows volume: {exception.Message}");
        }
        finally
        {
            if (endpoint is not null)
                Marshal.ReleaseComObject(endpoint);
            if (device is not null)
                Marshal.ReleaseComObject(device);
            if (enumerator is not null)
                Marshal.ReleaseComObject(enumerator);
        }
    }

    private enum DataFlow
    {
        Render
    }

    private enum DeviceRole
    {
        Console
    }

    [ComImport, Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")]
    private class MMDeviceEnumerator { }

    // Keep unused methods that precede the called methods in the native vtables.
    [ComImport, Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IMMDeviceEnumerator
    {
        void EnumAudioEndpoints(DataFlow dataFlow, uint stateMask, out IntPtr devices);
        void GetDefaultAudioEndpoint(DataFlow dataFlow, DeviceRole role, out IMMDevice device);
    }

    [ComImport, Guid("D666063F-1587-4E43-81F1-B948E807363F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IMMDevice
    {
        void Activate(in Guid interfaceId, uint context, IntPtr activationParameters,
            [MarshalAs(UnmanagedType.IUnknown)] out object instance);
    }

    [ComImport, Guid("5CDF2C82-841E-4546-9722-0CF74078229A"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IAudioEndpointVolume
    {
        void RegisterControlChangeNotify(IntPtr callback);
        void UnregisterControlChangeNotify(IntPtr callback);
        void GetChannelCount(out uint channelCount);
        void SetMasterVolumeLevel(float levelInDecibels, IntPtr eventContext);
        void SetMasterVolumeLevelScalar(float level, IntPtr eventContext);
        void GetMasterVolumeLevel(out float levelInDecibels);
        void GetMasterVolumeLevelScalar(out float level);
    }
}
