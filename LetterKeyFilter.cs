using System;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace Meower;

internal sealed class LetterKeyFilter : IDisposable
{
    private const int VirtualKeyF = 0x46;
    private const int VirtualKeyK = 0x4B;
    private const int VK_LWIN = 0x5B;
    private const int VK_RWIN = 0x5C;
    private const int VK_LSHIFT = 0xA0;
    private const int VK_RSHIFT = 0xA1;
    private const int VK_MENU = 0x12;
    private const int VK_LMENU = 0xA4;
    private const int VK_RMENU = 0xA5;
    private const int VK_TAB = 0x09;
    private const int VK_LCONTROL = 0xA2;
    private const int VK_RCONTROL = 0xA3;
    private const int VK_ESCAPE = 0x1B;
    private const int VK_F4 = 0x73;
    private const int VK_F10 = 0x79;
    private const int VK_F11 = 0x7A;

    private const int LowLevelKeyboardHook = 13;
    private const int HookAction = 0;

    // Keep the delegate rooted for as long as Windows can call it.
    private static readonly KeyboardHookProcedure HookProcedure = FilterKey;
    private nint hookHandle;

    internal LetterKeyFilter()
    {
        hookHandle = SetWindowsHookExW(LowLevelKeyboardHook, HookProcedure, GetModuleHandleW(null), 0);
        if (hookHandle == 0)
            throw new Win32Exception(Marshal.GetLastWin32Error());
    }

    public void Dispose()
    {
        if (hookHandle == 0)
            return;

        UnhookWindowsHookEx(hookHandle);
        hookHandle = 0;
    }

    private static nint FilterKey(int code, nuint message, nint keyboardData)
    {
        if (code == HookAction)
        {
            // vkCode is the first field of KBDLLHOOKSTRUCT for both key-down and key-up.
            int virtualKey = Marshal.ReadInt32(keyboardData);
            if (virtualKey is VK_LWIN or VK_RWIN or VK_LSHIFT or VK_RSHIFT or VK_MENU or VK_LMENU or VK_RMENU or VK_TAB or VK_LCONTROL or VK_RCONTROL or VK_ESCAPE or VK_F4 or VK_F10 or VK_F11)
                return 1;
        }

        return CallNextHookEx(0, code, message, keyboardData);
    }

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate nint KeyboardHookProcedure(int code, nuint message, nint keyboardData);

    [DllImport("user32.dll", ExactSpelling = true, SetLastError = true)]
    private static extern nint SetWindowsHookExW(int hookType, KeyboardHookProcedure callback, nint module, uint threadId);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
    private static extern nint GetModuleHandleW(string? moduleName);

    [DllImport("user32.dll", ExactSpelling = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool UnhookWindowsHookEx(nint hook);

    [DllImport("user32.dll", ExactSpelling = true)]
    private static extern nint CallNextHookEx(nint hook, int code, nuint message, nint keyboardData);
}
