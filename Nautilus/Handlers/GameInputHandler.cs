#if SUBNAUTICA
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
#endif

namespace Nautilus.Handlers;

/// <summary>
/// A handler class for dealing with the game's UnityEngine.InputSystem implementation.
/// </summary>
public static class GameInputHandler
{
    /// <summary>
    /// A super class that then refers to all valid buttons for a respective device.
    /// </summary>
    public static class Paths
    {
        /// <summary>
        /// A class containing all valid binding paths for keyboards.
        /// </summary>
        public static class Keyboard
        {
            /// <summary>
            /// Represents the 'Escape' in the Keyboard.
            /// </summary>
            public static readonly string Escape  = "<Keyboard>/escape";

            /// <summary>
            /// Represents the 'Space' in the Keyboard.
            /// </summary>
            public static readonly string Space  = "<Keyboard>/space";

            /// <summary>
            /// Represents the 'Enter' in the Keyboard.
            /// </summary>
            public static readonly string Enter  = "<Keyboard>/enter";

            /// <summary>
            /// Represents the 'Tab' in the Keyboard.
            /// </summary>
            public static readonly string Tab  = "<Keyboard>/tab";

            /// <summary>
            /// Represents the (`) in the Keyboard.
            /// </summary>
            public static readonly string Backquote  = "<Keyboard>/backquote";

            /// <summary>
            /// Represents the (') in the Keyboard.
            /// </summary>
            public static readonly string Quote  = "<Keyboard>/quote";

            /// <summary>
            /// Represents the (;) in the Keyboard.
            /// </summary>
            public static readonly string Semicolon  = "<Keyboard>/semicolon";

            /// <summary>
            /// Represents the (,) in the Keyboard.
            /// </summary>
            public static readonly string Comma  = "<Keyboard>/comma";

            /// <summary>
            /// Represents the (.) in the Keyboard.
            /// </summary>
            public static readonly string Period  = "<Keyboard>/period";

            /// <summary>
            /// Represents the (/) in the Keyboard.
            /// </summary>
            public static readonly string Slash  = "<Keyboard>/slash";

            /// <summary>
            /// Represents the (\) in the Keyboard.
            /// </summary>
            public static readonly string Backslash  = "<Keyboard>/backslash";

            /// <summary>
            /// Represents the '[' in the Keyboard.
            /// </summary>
            public static readonly string LeftBracket  = "<Keyboard>/leftBracket";

            /// <summary>
            /// Represents the ']' in the Keyboard.
            /// </summary>
            public static readonly string RightBracket  = "<Keyboard>/rightBracket";

            /// <summary>
            /// Represents the (-) in the Keyboard.
            /// </summary>
            public static readonly string Minus  = "<Keyboard>/minus";

            /// <summary>
            /// Represents the (=) in the Keyboard.
            /// </summary>
            public new static readonly string Equals  = "<Keyboard>/equals";

            /// <summary>
            /// Represents the 'Up Arrow' in the Keyboard.
            /// </summary>
            public static readonly string UpArrow  = "<Keyboard>/upArrow";

            /// <summary>
            /// Represents the 'Down Arrow' in the Keyboard.
            /// </summary>
            public static readonly string DownArrow  = "<Keyboard>/downArrow";

            /// <summary>
            /// Represents the 'Left Arrow' in the Keyboard.
            /// </summary>
            public static readonly string LeftArrow  = "<Keyboard>/leftArrow";

            /// <summary>
            /// Represents the 'Right Arrow' in the Keyboard.
            /// </summary>
            public static readonly string RightArrow  = "<Keyboard>/rightArrow";

            /// <summary>
            /// Represents the 'A' in the Keyboard.
            /// </summary>
            public static readonly string A  = "<Keyboard>/a";

            /// <summary>
            /// Represents the 'B' in the Keyboard.
            /// </summary>
            public static readonly string B  = "<Keyboard>/b";

            /// <summary>
            /// Represents the 'C' in the Keyboard.
            /// </summary>
            public static readonly string C  = "<Keyboard>/c";

            /// <summary>
            /// Represents the 'D' in the Keyboard.
            /// </summary>
            public static readonly string D  = "<Keyboard>/d";

            /// <summary>
            /// Represents the 'E' in the Keyboard.
            /// </summary>
            public static readonly string E  = "<Keyboard>/e";

            /// <summary>
            /// Represents the 'F' in the Keyboard.
            /// </summary>
            public static readonly string F  = "<Keyboard>/f";

            /// <summary>
            /// Represents the 'G' in the Keyboard.
            /// </summary>
            public static readonly string G  = "<Keyboard>/g";

            /// <summary>
            /// Represents the 'H' in the Keyboard.
            /// </summary>
            public static readonly string H  = "<Keyboard>/h";

            /// <summary>
            /// Represents the 'I' in the Keyboard.
            /// </summary>
            public static readonly string I  = "<Keyboard>/i";

            /// <summary>
            /// Represents the 'J' in the Keyboard.
            /// </summary>
            public static readonly string J  = "<Keyboard>/j";

            /// <summary>
            /// Represents the 'K' in the Keyboard.
            /// </summary>
            public static readonly string K  = "<Keyboard>/k";

            /// <summary>
            /// Represents the 'L' in the Keyboard.
            /// </summary>
            public static readonly string L  = "<Keyboard>/l";

            /// <summary>
            /// Represents the 'M' in the Keyboard.
            /// </summary>
            public static readonly string M  = "<Keyboard>/m";

            /// <summary>
            /// Represents the 'N' in the Keyboard.
            /// </summary>
            public static readonly string N  = "<Keyboard>/n";

            /// <summary>
            /// Represents the 'O' in the Keyboard.
            /// </summary>
            public static readonly string O  = "<Keyboard>/o";

            /// <summary>
            /// Represents the 'P' in the Keyboard.
            /// </summary>
            public static readonly string P  = "<Keyboard>/p";

            /// <summary>
            /// Represents the 'Q' in the Keyboard.
            /// </summary>
            public static readonly string Q  = "<Keyboard>/q";

            /// <summary>
            /// Represents the 'R' in the Keyboard.
            /// </summary>
            public static readonly string R  = "<Keyboard>/r";

            /// <summary>
            /// Represents the 'S' in the Keyboard.
            /// </summary>
            public static readonly string S  = "<Keyboard>/s";

            /// <summary>
            /// Represents the 'T' in the Keyboard.
            /// </summary>
            public static readonly string T  = "<Keyboard>/t";

            /// <summary>
            /// Represents the 'U' in the Keyboard.
            /// </summary>
            public static readonly string U  = "<Keyboard>/u";

            /// <summary>
            /// Represents the 'V' in the Keyboard.
            /// </summary>
            public static readonly string V  = "<Keyboard>/v";

            /// <summary>
            /// Represents the 'W' in the Keyboard.
            /// </summary>
            public static readonly string W  = "<Keyboard>/w";

            /// <summary>
            /// Represents the 'X' in the Keyboard.
            /// </summary>
            public static readonly string X  = "<Keyboard>/x";

            /// <summary>
            /// Represents the 'Y' in the Keyboard.
            /// </summary>
            public static readonly string Y  = "<Keyboard>/y";

            /// <summary>
            /// Represents the 'Z' in the Keyboard.
            /// </summary>
            public static readonly string Z  = "<Keyboard>/z";

            /// <summary>
            /// Represents the '1' in the Keyboard.
            /// </summary>
            public static readonly string Key1 = "<Keyboard>/1";

            /// <summary>
            /// Represents the '2' in the Keyboard.
            /// </summary>
            public static readonly string Key2 = "<Keyboard>/2";

            /// <summary>
            /// Represents the '3' in the Keyboard.
            /// </summary>
            public static readonly string Key3 = "<Keyboard>/3";

            /// <summary>
            /// Represents the '4' in the Keyboard.
            /// </summary>
            public static readonly string Key4 = "<Keyboard>/4";

            /// <summary>
            /// Represents the '5' in the Keyboard.
            /// </summary>
            public static readonly string Key5 = "<Keyboard>/5";

            /// <summary>
            /// Represents the '6' in the Keyboard.
            /// </summary>
            public static readonly string Key6 = "<Keyboard>/6";

            /// <summary>
            /// Represents the '7' in the Keyboard.
            /// </summary>
            public static readonly string Key7 = "<Keyboard>/7";

            /// <summary>
            /// Represents the '8' in the Keyboard.
            /// </summary>
            public static readonly string Key8 = "<Keyboard>/8";

            /// <summary>
            /// Represents the '9' in the Keyboard.
            /// </summary>
            public static readonly string Key9 = "<Keyboard>/9";

            /// <summary>
            /// Represents the '0' in the Keyboard.
            /// </summary>
            public static readonly string Key0 = "<Keyboard>/0";

            /// <summary>
            /// Represents the 'Shift' in the Keyboard. This is triggered when either left shift or right shift are pressed.
            /// </summary>
            public static readonly string Shift = "<Keyboard>/shift";
            
            /// <summary>
            /// Represents the 'Left Shift' in the Keyboard.
            /// </summary>
            public static readonly string LeftShift = "<Keyboard>/leftShift";
            
            /// <summary>
            /// Represents the 'Right Shift' in the Keyboard.
            /// </summary>
            public static readonly string RightShift = "<Keyboard>/rightShift";

            /// <summary>
            /// Represents the 'Alt' in the Keyboard. This is triggered when either left alt or right alt are pressed.
            /// </summary>
            public static readonly string Alt = "<Keyboard>/alt";
            
            /// <summary>
            /// Represents the 'Left Alt' in the Keyboard.
            /// </summary>
            public static readonly string LeftAlt = "<Keyboard>/leftAlt";
            
            /// <summary>
            /// Represents the 'Right Alt' in the Keyboard.
            /// </summary>
            public static readonly string RightAlt = "<Keyboard>/rightAlt";

            /// <summary>
            /// Represents the 'Control' in the Keyboard. This is triggered when either left ctrl or right ctrl are pressed.
            /// </summary>
            public static readonly string Ctrl = "<Keyboard>/ctrl";
            
            /// <summary>
            /// Represents the 'Left Ctrl' in the Keyboard.
            /// </summary>
            public static readonly string LeftCtrl = "<Keyboard>/leftCtrl";
            
            /// <summary>
            /// Represents the 'Right Ctrl' in the Keyboard.
            /// </summary>
            public static readonly string RightCtrl = "<Keyboard>/rightCtrl";

            /// <summary>
            /// Represents the 'Left System' in the Keyboard.
            /// </summary>
            public static readonly string LeftMeta = "<Keyboard>/leftMeta";

            /// <summary>
            /// Represents the 'Right System' in the Keyboard.
            /// </summary>
            public static readonly string RightMeta = "<Keyboard>/rightMeta";

            /// <summary>
            /// Represents the 'Context Menu' in the Keyboard.
            /// </summary>
            public static readonly string ContextMenu = "<Keyboard>/contextMenu";

            /// <summary>
            /// Represents the 'Backspace' in the Keyboard.
            /// </summary>
            public static readonly string Backspace = "<Keyboard>/backspace";

            /// <summary>
            /// Represents the 'Page Down' in the Keyboard.
            /// </summary>
            public static readonly string PageDown = "<Keyboard>/pageDown";

            /// <summary>
            /// Represents the 'Page Up' in the Keyboard.
            /// </summary>
            public static readonly string PageUp = "<Keyboard>/pageUp";

            /// <summary>
            /// Represents the 'Home' in the Keyboard.
            /// </summary>
            public static readonly string Home = "<Keyboard>/home";

            /// <summary>
            /// Represents the 'End' in the Keyboard.
            /// </summary>
            public static readonly string End = "<Keyboard>/end";

            /// <summary>
            /// Represents the 'Insert' in the Keyboard.
            /// </summary>
            public static readonly string Insert = "<Keyboard>/insert";

            /// <summary>
            /// Represents the 'Delete' in the Keyboard.
            /// </summary>
            public static readonly string Delete = "<Keyboard>/delete";

            /// <summary>
            /// Represents the 'Caps Lock' in the Keyboard.
            /// </summary>
            public static readonly string CapsLock = "<Keyboard>/capsLock";

            /// <summary>
            /// Represents the 'Num Lock' in the Keyboard.
            /// </summary>
            public static readonly string NumLock = "<Keyboard>/numLock";

            /// <summary>
            /// Represents the 'Print Screen' in the Keyboard.
            /// </summary>
            public static readonly string PrintScreen = "<Keyboard>/printScreen";

            /// <summary>
            /// Represents the 'Scroll Lock' in the Keyboard.
            /// </summary>
            public static readonly string ScrollLock = "<Keyboard>/scrollLock";

            /// <summary>
            /// Represents the 'Pause/Break' in the Keyboard.
            /// </summary>
            public static readonly string Pause = "<Keyboard>/pause";

            /// <summary>
            /// Represents the 'Numpad Enter' in the Keyboard.
            /// </summary>
            public static readonly string NumpadEnter = "<Keyboard>/numpadEnter";

            /// <summary>
            /// Represents the 'Numpad /' in the Keyboard.
            /// </summary>
            public static readonly string NumpadDivide = "<Keyboard>/numpadDivide";

            /// <summary>
            /// Represents the 'Numpad *' in the Keyboard.
            /// </summary>
            public static readonly string NumpadMultiply = "<Keyboard>/numpadMultiply";

            /// <summary>
            /// Represents the 'Numpad +' in the Keyboard.
            /// </summary>
            public static readonly string NumpadPlus = "<Keyboard>/numpadPlus";

            /// <summary>
            /// Represents the 'Numpad -' in the Keyboard.
            /// </summary>
            public static readonly string NumpadMinus = "<Keyboard>/numpadMinus";

            /// <summary>
            /// Represents the 'Numpad .' in the Keyboard.
            /// </summary>
            public static readonly string NumpadPeriod = "<Keyboard>/numpadPeriod";

            /// <summary>
            /// Represents the 'Numpad =' in the Keyboard.
            /// </summary>
            public static readonly string NumpadEquals = "<Keyboard>/numpadEquals";

            /// <summary>
            /// Represents the 'Numpad 1' in the Keyboard.
            /// </summary>
            public static readonly string Numpad1 = "<Keyboard>/numpad1";

            /// <summary>
            /// Represents the 'Numpad 2' in the Keyboard.
            /// </summary>
            public static readonly string Numpad2 = "<Keyboard>/numpad2";

            /// <summary>
            /// Represents the 'Numpad 3' in the Keyboard.
            /// </summary>
            public static readonly string Numpad3 = "<Keyboard>/numpad3";

            /// <summary>
            /// Represents the 'Numpad 4' in the Keyboard.
            /// </summary>
            public static readonly string Numpad4 = "<Keyboard>/numpad4";

            /// <summary>
            /// Represents the 'Numpad 5' in the Keyboard.
            /// </summary>
            public static readonly string Numpad5 = "<Keyboard>/numpad5";

            /// <summary>
            /// Represents the 'Numpad 6' in the Keyboard.
            /// </summary>
            public static readonly string Numpad6 = "<Keyboard>/numpad6";

            /// <summary>
            /// Represents the 'Numpad 7' in the Keyboard.
            /// </summary>
            public static readonly string Numpad7 = "<Keyboard>/numpad7";

            /// <summary>
            /// Represents the 'Numpad 8' in the Keyboard.
            /// </summary>
            public static readonly string Numpad8 = "<Keyboard>/numpad8";

            /// <summary>
            /// Represents the 'Numpad 9' in the Keyboard.
            /// </summary>
            public static readonly string Numpad9 = "<Keyboard>/numpad9";

            /// <summary>
            /// Represents the 'Numpad 0' in the Keyboard.
            /// </summary>
            public static readonly string Numpad0 = "<Keyboard>/numpad0";

            /// <summary>
            /// Represents the 'F1' in the Keyboard.
            /// </summary>
            public static readonly string F1 = "<Keyboard>/f1";

            /// <summary>
            /// Represents the 'F2' in the Keyboard.
            /// </summary>
            public static readonly string F2 = "<Keyboard>/f2";

            /// <summary>
            /// Represents the 'F3' in the Keyboard.
            /// </summary>
            public static readonly string F3 = "<Keyboard>/f3";

            /// <summary>
            /// Represents the 'F4' in the Keyboard.
            /// </summary>
            public static readonly string F4 = "<Keyboard>/f4";

            /// <summary>
            /// Represents the 'F5' in the Keyboard.
            /// </summary>
            public static readonly string F5 = "<Keyboard>/f5";

            /// <summary>
            /// Represents the 'F6' in the Keyboard.
            /// </summary>
            public static readonly string F6 = "<Keyboard>/f6";

            /// <summary>
            /// Represents the 'F7' in the Keyboard.
            /// </summary>
            public static readonly string F7 = "<Keyboard>/f7";

            /// <summary>
            /// Represents the 'F8' in the Keyboard.
            /// </summary>
            public static readonly string F8 = "<Keyboard>/f8";

            /// <summary>
            /// Represents the 'F9' in the Keyboard.
            /// </summary>
            public static readonly string F9 = "<Keyboard>/f9";

            /// <summary>
            /// Represents the 'F10' in the Keyboard.
            /// </summary>
            public static readonly string F10 = "<Keyboard>/f10";

            /// <summary>
            /// Represents the 'F11' in the Keyboard.
            /// </summary>
            public static readonly string F11 = "<Keyboard>/f11";

            /// <summary>
            /// Represents the 'F12' in the Keyboard.
            /// </summary>
            public static readonly string F12 = "<Keyboard>/f12";

            /// <summary>
            /// Represents the 'OEM1' in the Keyboard.
            /// </summary>
            public static readonly string Oem1 = "<Keyboard>/OEM1";

            /// <summary>
            /// Represents the 'OEM2' in the Keyboard.
            /// </summary>
            public static readonly string Oem2 = "<Keyboard>/OEM2";

            /// <summary>
            /// Represents the 'OEM3' in the Keyboard.
            /// </summary>
            public static readonly string Oem3 = "<Keyboard>/OEM3";

            /// <summary>
            /// Represents the 'OEM4' in the Keyboard.
            /// </summary>
            public static readonly string Oem4 = "<Keyboard>/OEM4";

            /// <summary>
            /// Represents the 'OEM5' in the Keyboard.
            /// </summary>
            public static readonly string Oem5 = "<Keyboard>/OEM5";

            /// <summary>
            /// Represents the 'IMESelected' in the Keyboard.
            /// </summary>
            public static readonly string ImeSelected = "<Keyboard>/IMESelected";
        }

        /// <summary>
        /// A class containing all valid binding paths for mice.
        /// </summary>
        public static class Mouse
        {
            /// <summary>
            /// Represents the 'Scroll' in the Mouse.
            /// </summary>
            public static readonly string ScrollUp = "<Mouse>/scroll/up";
            
            /// <summary>
            /// Represents the 'Scroll' in the Mouse.
            /// </summary>
            public static readonly string ScrollDown = "<Mouse>/scroll/down";

            /// <summary>
            /// Represents the 'Left Button' in the Mouse.
            /// </summary>
            public static readonly string LeftButton = "<Mouse>/leftButton";

            /// <summary>
            /// Represents the 'Right Button' in the Mouse.
            /// </summary>
            public static readonly string RightButton = "<Mouse>/rightButton";

            /// <summary>
            /// Represents the 'Middle Button' in the Mouse.
            /// </summary>
            public static readonly string MiddleButton = "<Mouse>/middleButton";

            /// <summary>
            /// Represents the 'Northern button' in the Mouse.
            /// </summary>
            /// <remarks>Only some mouse, especially macro mouse have this button.</remarks>
            public static readonly string ForwardButton = "<Mouse>/forwardButton";

            /// <summary>
            /// Represents the 'Southern button' in the Mouse.
            /// </summary>
            /// <remarks>Only some mouse, especially macro mouse have this button.</remarks>
            public static readonly string BackButton = "<Mouse>/backButton";
        }

        /// <summary>
        /// A class containing all valid binding paths for controllers.
        /// </summary>
        public static class Gamepad
        {
            /// <summary>
            /// Represents the 'D-Pad Up' in the Gamepad.
            /// </summary>
            public static readonly string DpadUp = "<Gamepad>/dpad/up";

            /// <summary>
            /// Represents the 'D-Pad Down' in the Gamepad.
            /// </summary>
            public static readonly string DpadDown = "<Gamepad>/dpad/down";

            /// <summary>
            /// Represents the 'D-Pad Left' in the Gamepad.
            /// </summary>
            public static readonly string DpadLeft = "<Gamepad>/dpad/left";

            /// <summary>
            /// Represents the 'D-Pad Right' in the Gamepad.
            /// </summary>
            public static readonly string DpadRight = "<Gamepad>/dpad/right";

            /// <summary>
            /// Represents the 'Start' in the Gamepad.
            /// </summary>
            public static readonly string Start = "<Gamepad>/start";

            /// <summary>
            /// Represents the 'Select' in the Gamepad.
            /// </summary>
            public static readonly string Select = "<Gamepad>/select";

            /// <summary>
            /// Represents the 'Left Stick' in the Gamepad.
            /// </summary>
            public static readonly string LeftStick = "<Gamepad>/leftStickPress";

            /// <summary>
            /// Represents the 'Right Stick' in the Gamepad.
            /// </summary>
            public static readonly string RightStick = "<Gamepad>/rightStickPress";

            /// <summary>
            /// Represents the 'Left Bumper' in the Gamepad.
            /// </summary>
            public static readonly string LeftBumper = "<Gamepad>/leftShoulder";

            /// <summary>
            /// Represents the 'Right Bumper' in the Gamepad.
            /// </summary>
            public static readonly string RightBumper = "<Gamepad>/rightShoulder";

            /// <summary>
            /// Represents the 'A' or 'Cross' in the Gamepad.
            /// </summary>
            public static readonly string ButtonSouth = "<Gamepad>/buttonSouth";

            /// <summary>
            /// Represents the 'B' or 'Cricle' in the Gamepad.
            /// </summary>
            public static readonly string ButtonEas  = "<Gamepad>/buttonEast";

            /// <summary>
            /// Represents the 'X' or 'Square' in the Gamepad.
            /// </summary>
            public static readonly string ButtonWest = "<Gamepad>/buttonWest";

            /// <summary>
            /// Represents the 'Y' 'Triangle' in the Gamepad.
            /// </summary>
            public static readonly string ButtonNorth = "<Gamepad>/buttonNorth";

            /// <summary>
            /// Represents the 'Left Trigger' in the Gamepad.
            /// </summary>
            public static readonly string LeftTrigger = "<Gamepad>/leftTrigger";

            /// <summary>
            /// Represents the 'Right Trigger' in the Gamepad.
            /// </summary>
            public static readonly string RightTrigger = "<Gamepad>/rightTrigger";
        }
    }

#if SUBNAUTICA

    private sealed class BindingState
    {
        public int Frame;
        public bool Held;
        public bool Down;
        public bool Up;
    }


    private static readonly Dictionary<(GameInput.Button Button, GameInput.Device Device, GameInput.BindingSet BindingSet), BindingState> _states = [];


    // Check if a button is bound for a specific device and binding set (primary or secondary)
    //  specific device, specific binding set
    public static bool IsBound(GameInput.Button button, GameInput.Device device, GameInput.BindingSet bindingSet) => !string.IsNullOrWhiteSpace(GameInput.GetBinding(device, button, bindingSet));

    // Check if a button is bound for a specific device, but any binding set (primary or secondary)
    //  specific device, any binding set
    public static bool IsBound(GameInput.Button button, GameInput.Device device) => GameInput.AllBindingSets.Any(bindingSet => IsBound(button, device, bindingSet));

    // Check if a button is bound for a specific binding set (primary or secondary), but any device
    //  any device, specific binding set
    public static bool IsBound(GameInput.Button button, GameInput.BindingSet bindingSet) => GameInput.AllDevices.Any(device => IsBound(button, device, bindingSet));

    // Check if a button is bound for any device and any binding set (either primary or secondary, not specific)
    //  any device, any binding set
    public static bool IsBound(GameInput.Button button) => GameInput.AllBindingSets.Any(bindingSet => IsBound(button, bindingSet));


    // True when both primary and secondary bindings are held down for a given button, but for a specific device
    // If only a primary, or only a secondary is bound, falls back to just checking whichever one is bound
    private static bool IsDeviceFullyHeld(GameInput.Button button, GameInput.Device device)
    {
        var states = GameInput.AllBindingSets.Select(bindingSet => GetBindingState(button, device, bindingSet)).OfType<BindingState>().ToArray();
        return states.Length > 0 && states.All(state => state.Held);
    }


    // True when both primary and secondary bindings are held down for a given button
    // If only a primary, or only a secondary is bound, falls back to just checking whichever one is bound
    public static bool GetAllBindingsHeld(GameInput.Button button) => GameInput.AllDevices.Any(device => IsDeviceFullyHeld(button, device));
    public static bool GetAllBindingsHeld(GameInput.Button button, GameInput.Device device) => IsDeviceFullyHeld(button, device);


    // True on the frame that both primary and secondary are down at the same time for a given button
    // If only a primary, or only a secondary is bound, falls back to just checking whichever one is bound
    public static bool GetAllBindingsDown(GameInput.Button button) => GameInput.AllDevices.Any(device => GetAllBindingsDown(button, device));
    public static bool GetAllBindingsDown(GameInput.Button button, GameInput.Device device) => IsDeviceFullyHeld(button, device) && GameInput.AllBindingSets.Any(bindingSet => GetButtonDown(button, device, bindingSet));


    // True on the frame that both primary and secondary bindings were being held, but then either of them were released
    // True when both primary and secondary are released in the same frame, but a lot less likely to happen
    // If only a primary, or only a secondary is bound, falls back to just checking whichever one is bound
    public static bool GetAllBindingsUp(GameInput.Button button, GameInput.Device device) => (GetButtonUp(button, device, GameInput.BindingSet.Primary) 
        && (!IsBound(button, device, GameInput.BindingSet.Secondary) 
        || GetButtonHeld(button, device, GameInput.BindingSet.Secondary) 
        || GetButtonUp(button, device, GameInput.BindingSet.Secondary))) 
        || (GetButtonUp(button, device, GameInput.BindingSet.Secondary) 
        && (!IsBound(button, device, GameInput.BindingSet.Primary) 
        || GetButtonHeld(button, device, GameInput.BindingSet.Primary) 
        || GetButtonUp(button, device, GameInput.BindingSet.Primary)));
    public static bool GetAllBindingsUp(GameInput.Button button) => GameInput.AllDevices.Any(device => GetAllBindingsUp(button, device));


    // These are just like the vanilla methods except let you specify device, and check primary/secondary states independently

    // any device, specific binding set
    public static bool GetButtonHeld(GameInput.Button button, GameInput.BindingSet bindingSet) => GameInput.AllDevices.Any(device => GetButtonHeld(button, device, bindingSet));
    public static bool GetButtonDown(GameInput.Button button, GameInput.BindingSet bindingSet) => GameInput.AllDevices.Any(device => GetButtonDown(button, device, bindingSet));
    public static bool GetButtonUp(GameInput.Button button, GameInput.BindingSet bindingSet) => GameInput.AllDevices.Any(device => GetButtonUp(button, device, bindingSet));

    // specific device, any binding set
    public static bool GetButtonHeld(GameInput.Button button, GameInput.Device device) => GameInput.AllBindingSets.Any(bindingSet => GetButtonHeld(button, device, bindingSet));
    public static bool GetButtonDown(GameInput.Button button, GameInput.Device device) => GameInput.AllBindingSets.Any(bindingSet => GetButtonDown(button, device, bindingSet));
    public static bool GetButtonUp(GameInput.Button button, GameInput.Device device) => GameInput.AllBindingSets.Any(bindingSet => GetButtonUp(button, device, bindingSet));

    // specific device, specific binding set
    public static bool GetButtonHeld(GameInput.Button button, GameInput.Device device, GameInput.BindingSet bindingSet) => GetBindingState(button, device, bindingSet)?.Held ?? false;
    public static bool GetButtonDown(GameInput.Button button, GameInput.Device device, GameInput.BindingSet bindingSet) => GetBindingState(button, device, bindingSet)?.Down ?? false;
    public static bool GetButtonUp(GameInput.Button button, GameInput.Device device, GameInput.BindingSet bindingSet) => GetBindingState(button, device, bindingSet)?.Up ?? false;


    private static BindingState GetBindingState(GameInput.Button button, GameInput.Device device, GameInput.BindingSet bindingSet)
    {
        if(!GameInput.IsInitialized)
            return null;

        var path = GameInput.GetBinding(device, button, bindingSet);

        if(string.IsNullOrWhiteSpace(path))
            return null;

        var key = (button, device, bindingSet);
        var frame = Time.frameCount;
        var beingIgnored = GameInput.clearInput || GameInput.IsRebinding;

        // If already has a state for this frame return it
        if(_states.TryGetValue(key, out var state) && state.Frame == frame && !beingIgnored)
            return state;

        var held = InputSystem.FindControl(path)?.IsPressed() ?? false;

        if(beingIgnored)
        {
            // Keep the held state while input is being ignored by the game
            if(state != null)
                state.Held = held;

            return null;
        }

        // Doesn't have BindingState yet, create it
        if(state == null)
        {
            _states[key] = state = new BindingState { Frame = frame, Held = held };
        }
        // Already has an existing BindingState, update it
        else
        {
            state.Frame = frame;
            state.Down = held && !state.Held;
            state.Up = !held && state.Held;
            state.Held = held;
        }

        return state;
    }
#endif
}
