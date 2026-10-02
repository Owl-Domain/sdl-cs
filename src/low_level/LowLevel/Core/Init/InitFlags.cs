namespace OwlDomain.SDL3.LowLevel;

[Flags]
public enum InitFlags : uint
{
	None = 0,
	Audio = 0x10u,
	Video = 0x20u,
	Joystick = 0x200u,
	Haptic = 0x1000u,
	Gamepad = 0x2000u,
	Events = 0x4000u,
	Sensor = 0x8000u,
	Camera = 0x10000u
}
