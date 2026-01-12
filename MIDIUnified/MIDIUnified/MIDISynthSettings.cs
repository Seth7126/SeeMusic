using System;
using ForieroEngine.MIDIUnified.Synthesizer;
using ForieroEngine.Settings;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

// Token: 0x0200007A RID: 122
public class MIDISynthSettings : Settings<MIDISynthSettings>
{
	// Token: 0x06000BA2 RID: 2978 RVA: 0x000343EC File Offset: 0x000325EC
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 949597, RefRangeEnd = 949598, XrefRangeStart = 949594, XrefRangeEnd = 949597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Synth.SynthSettings GetPlatformSettings()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDISynthSettings.NativeMethodInfoPtr_GetPlatformSettings_Public_Static_SynthSettings_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Synth.SynthSettings>(intPtr3) : null;
	}

	// Token: 0x06000BA3 RID: 2979 RVA: 0x00034434 File Offset: 0x00032634
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949598, XrefRangeEnd = 949601, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MIDISynthSettings()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MIDISynthSettings>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDISynthSettings.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000BA4 RID: 2980 RVA: 0x00034480 File Offset: 0x00032680
	// Note: this type is marked as 'beforefieldinit'.
	static MIDISynthSettings()
	{
		Il2CppClassPointerStore<MIDISynthSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "MIDISynthSettings");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MIDISynthSettings>.NativeClassPtr);
		MIDISynthSettings.NativeFieldInfoPtr_threaded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISynthSettings>.NativeClassPtr, "threaded");
		MIDISynthSettings.NativeFieldInfoPtr_sleep = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISynthSettings>.NativeClassPtr, "sleep");
		MIDISynthSettings.NativeFieldInfoPtr_active = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISynthSettings>.NativeClassPtr, "active");
		MIDISynthSettings.NativeFieldInfoPtr_wwise = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISynthSettings>.NativeClassPtr, "wwise");
		MIDISynthSettings.NativeFieldInfoPtr_android = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISynthSettings>.NativeClassPtr, "android");
		MIDISynthSettings.NativeFieldInfoPtr_ios = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISynthSettings>.NativeClassPtr, "ios");
		MIDISynthSettings.NativeFieldInfoPtr_osx = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISynthSettings>.NativeClassPtr, "osx");
		MIDISynthSettings.NativeFieldInfoPtr_linux = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISynthSettings>.NativeClassPtr, "linux");
		MIDISynthSettings.NativeFieldInfoPtr_win = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISynthSettings>.NativeClassPtr, "win");
		MIDISynthSettings.NativeFieldInfoPtr_wsa = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISynthSettings>.NativeClassPtr, "wsa");
		MIDISynthSettings.NativeFieldInfoPtr_webgl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISynthSettings>.NativeClassPtr, "webgl");
		MIDISynthSettings.NativeMethodInfoPtr_GetPlatformSettings_Public_Static_SynthSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDISynthSettings>.NativeClassPtr, 100664456);
		MIDISynthSettings.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDISynthSettings>.NativeClassPtr, 100664457);
	}

	// Token: 0x06000BA5 RID: 2981 RVA: 0x000345B4 File Offset: 0x000327B4
	public MIDISynthSettings(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x170003CE RID: 974
	// (get) Token: 0x06000BA6 RID: 2982 RVA: 0x000345C0 File Offset: 0x000327C0
	// (set) Token: 0x06000BA7 RID: 2983 RVA: 0x000345E8 File Offset: 0x000327E8
	public unsafe bool threaded
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISynthSettings.NativeFieldInfoPtr_threaded);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISynthSettings.NativeFieldInfoPtr_threaded)) = value;
		}
	}

	// Token: 0x170003CF RID: 975
	// (get) Token: 0x06000BA8 RID: 2984 RVA: 0x0003460C File Offset: 0x0003280C
	// (set) Token: 0x06000BA9 RID: 2985 RVA: 0x00034634 File Offset: 0x00032834
	public unsafe int sleep
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISynthSettings.NativeFieldInfoPtr_sleep);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISynthSettings.NativeFieldInfoPtr_sleep)) = value;
		}
	}

	// Token: 0x170003D0 RID: 976
	// (get) Token: 0x06000BAA RID: 2986 RVA: 0x00034658 File Offset: 0x00032858
	// (set) Token: 0x06000BAB RID: 2987 RVA: 0x00034680 File Offset: 0x00032880
	public unsafe bool active
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISynthSettings.NativeFieldInfoPtr_active);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISynthSettings.NativeFieldInfoPtr_active)) = value;
		}
	}

	// Token: 0x170003D1 RID: 977
	// (get) Token: 0x06000BAC RID: 2988 RVA: 0x000346A4 File Offset: 0x000328A4
	// (set) Token: 0x06000BAD RID: 2989 RVA: 0x000346CC File Offset: 0x000328CC
	public unsafe bool wwise
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISynthSettings.NativeFieldInfoPtr_wwise);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISynthSettings.NativeFieldInfoPtr_wwise)) = value;
		}
	}

	// Token: 0x170003D2 RID: 978
	// (get) Token: 0x06000BAE RID: 2990 RVA: 0x000346F0 File Offset: 0x000328F0
	// (set) Token: 0x06000BAF RID: 2991 RVA: 0x00034724 File Offset: 0x00032924
	public unsafe Synth.SynthSettingsANDROID android
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISynthSettings.NativeFieldInfoPtr_android);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Synth.SynthSettingsANDROID>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISynthSettings.NativeFieldInfoPtr_android), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170003D3 RID: 979
	// (get) Token: 0x06000BB0 RID: 2992 RVA: 0x0003474C File Offset: 0x0003294C
	// (set) Token: 0x06000BB1 RID: 2993 RVA: 0x00034780 File Offset: 0x00032980
	public unsafe Synth.SynthSettingsIOS ios
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISynthSettings.NativeFieldInfoPtr_ios);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Synth.SynthSettingsIOS>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISynthSettings.NativeFieldInfoPtr_ios), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170003D4 RID: 980
	// (get) Token: 0x06000BB2 RID: 2994 RVA: 0x000347A8 File Offset: 0x000329A8
	// (set) Token: 0x06000BB3 RID: 2995 RVA: 0x000347DC File Offset: 0x000329DC
	public unsafe Synth.SynthSettingsOSX osx
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISynthSettings.NativeFieldInfoPtr_osx);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Synth.SynthSettingsOSX>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISynthSettings.NativeFieldInfoPtr_osx), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170003D5 RID: 981
	// (get) Token: 0x06000BB4 RID: 2996 RVA: 0x00034804 File Offset: 0x00032A04
	// (set) Token: 0x06000BB5 RID: 2997 RVA: 0x00034838 File Offset: 0x00032A38
	public unsafe Synth.SynthSettingsLINUX linux
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISynthSettings.NativeFieldInfoPtr_linux);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Synth.SynthSettingsLINUX>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISynthSettings.NativeFieldInfoPtr_linux), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170003D6 RID: 982
	// (get) Token: 0x06000BB6 RID: 2998 RVA: 0x00034860 File Offset: 0x00032A60
	// (set) Token: 0x06000BB7 RID: 2999 RVA: 0x00034894 File Offset: 0x00032A94
	public unsafe Synth.SynthSettingsWIN win
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISynthSettings.NativeFieldInfoPtr_win);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Synth.SynthSettingsWIN>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISynthSettings.NativeFieldInfoPtr_win), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170003D7 RID: 983
	// (get) Token: 0x06000BB8 RID: 3000 RVA: 0x000348BC File Offset: 0x00032ABC
	// (set) Token: 0x06000BB9 RID: 3001 RVA: 0x000348F0 File Offset: 0x00032AF0
	public unsafe Synth.SynthSettingsWSA wsa
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISynthSettings.NativeFieldInfoPtr_wsa);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Synth.SynthSettingsWSA>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISynthSettings.NativeFieldInfoPtr_wsa), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170003D8 RID: 984
	// (get) Token: 0x06000BBA RID: 3002 RVA: 0x00034918 File Offset: 0x00032B18
	// (set) Token: 0x06000BBB RID: 3003 RVA: 0x0003494C File Offset: 0x00032B4C
	public unsafe Synth.SynthSettingsWEBGL webgl
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISynthSettings.NativeFieldInfoPtr_webgl);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Synth.SynthSettingsWEBGL>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISynthSettings.NativeFieldInfoPtr_webgl), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x040007E3 RID: 2019
	private static readonly IntPtr NativeFieldInfoPtr_threaded;

	// Token: 0x040007E4 RID: 2020
	private static readonly IntPtr NativeFieldInfoPtr_sleep;

	// Token: 0x040007E5 RID: 2021
	private static readonly IntPtr NativeFieldInfoPtr_active;

	// Token: 0x040007E6 RID: 2022
	private static readonly IntPtr NativeFieldInfoPtr_wwise;

	// Token: 0x040007E7 RID: 2023
	private static readonly IntPtr NativeFieldInfoPtr_android;

	// Token: 0x040007E8 RID: 2024
	private static readonly IntPtr NativeFieldInfoPtr_ios;

	// Token: 0x040007E9 RID: 2025
	private static readonly IntPtr NativeFieldInfoPtr_osx;

	// Token: 0x040007EA RID: 2026
	private static readonly IntPtr NativeFieldInfoPtr_linux;

	// Token: 0x040007EB RID: 2027
	private static readonly IntPtr NativeFieldInfoPtr_win;

	// Token: 0x040007EC RID: 2028
	private static readonly IntPtr NativeFieldInfoPtr_wsa;

	// Token: 0x040007ED RID: 2029
	private static readonly IntPtr NativeFieldInfoPtr_webgl;

	// Token: 0x040007EE RID: 2030
	private static readonly IntPtr NativeMethodInfoPtr_GetPlatformSettings_Public_Static_SynthSettings_0;

	// Token: 0x040007EF RID: 2031
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
