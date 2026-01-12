using System;
using ForieroEngine.Settings;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

// Token: 0x02000076 RID: 118
public class MIDISoundSettings : Settings<MIDISoundSettings>
{
	// Token: 0x170003C8 RID: 968
	// (get) Token: 0x06000B74 RID: 2932 RVA: 0x000339BC File Offset: 0x00031BBC
	public unsafe static MIDISoundSettings.PlatformSettings settings
	{
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949503, XrefRangeEnd = 949510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDISoundSettings.NativeMethodInfoPtr_get_settings_Public_Static_get_PlatformSettings_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MIDISoundSettings.PlatformSettings>(intPtr3) : null;
		}
	}

	// Token: 0x06000B75 RID: 2933 RVA: 0x00033A04 File Offset: 0x00031C04
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949510, XrefRangeEnd = 949555, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void AutoInit()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDISoundSettings.NativeMethodInfoPtr_AutoInit_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000B76 RID: 2934 RVA: 0x00033A38 File Offset: 0x00031C38
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949555, XrefRangeEnd = 949567, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Init(int frequency = -1)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref frequency;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDISoundSettings.NativeMethodInfoPtr_Init_Public_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000B77 RID: 2935 RVA: 0x00033A80 File Offset: 0x00031C80
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949567, XrefRangeEnd = 949579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Register(string userName, string regKey)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(userName);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(regKey);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDISoundSettings.NativeMethodInfoPtr_Register_Public_Static_Void_String_String_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000B78 RID: 2936 RVA: 0x00033AE4 File Offset: 0x00031CE4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949579, XrefRangeEnd = 949591, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Free()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDISoundSettings.NativeMethodInfoPtr_Free_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000B79 RID: 2937 RVA: 0x00033B18 File Offset: 0x00031D18
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949591, XrefRangeEnd = 949594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MIDISoundSettings()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MIDISoundSettings>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDISoundSettings.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000B7A RID: 2938 RVA: 0x00033B64 File Offset: 0x00031D64
	// Note: this type is marked as 'beforefieldinit'.
	static MIDISoundSettings()
	{
		Il2CppClassPointerStore<MIDISoundSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "MIDISoundSettings");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MIDISoundSettings>.NativeClassPtr);
		MIDISoundSettings.NativeFieldInfoPtr_init = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISoundSettings>.NativeClassPtr, "init");
		MIDISoundSettings.NativeFieldInfoPtr_userName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISoundSettings>.NativeClassPtr, "userName");
		MIDISoundSettings.NativeFieldInfoPtr_regKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISoundSettings>.NativeClassPtr, "regKey");
		MIDISoundSettings.NativeFieldInfoPtr_android = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISoundSettings>.NativeClassPtr, "android");
		MIDISoundSettings.NativeFieldInfoPtr_ios = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISoundSettings>.NativeClassPtr, "ios");
		MIDISoundSettings.NativeFieldInfoPtr_wsa = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISoundSettings>.NativeClassPtr, "wsa");
		MIDISoundSettings.NativeFieldInfoPtr_windows = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISoundSettings>.NativeClassPtr, "windows");
		MIDISoundSettings.NativeFieldInfoPtr_linux = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISoundSettings>.NativeClassPtr, "linux");
		MIDISoundSettings.NativeFieldInfoPtr_osx = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISoundSettings>.NativeClassPtr, "osx");
		MIDISoundSettings.NativeFieldInfoPtr_other = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISoundSettings>.NativeClassPtr, "other");
		MIDISoundSettings.NativeFieldInfoPtr_initialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISoundSettings>.NativeClassPtr, "initialized");
		MIDISoundSettings.NativeMethodInfoPtr_get_settings_Public_Static_get_PlatformSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDISoundSettings>.NativeClassPtr, 100664446);
		MIDISoundSettings.NativeMethodInfoPtr_AutoInit_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDISoundSettings>.NativeClassPtr, 100664447);
		MIDISoundSettings.NativeMethodInfoPtr_Init_Public_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDISoundSettings>.NativeClassPtr, 100664448);
		MIDISoundSettings.NativeMethodInfoPtr_Register_Public_Static_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDISoundSettings>.NativeClassPtr, 100664449);
		MIDISoundSettings.NativeMethodInfoPtr_Free_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDISoundSettings>.NativeClassPtr, 100664450);
		MIDISoundSettings.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDISoundSettings>.NativeClassPtr, 100664451);
	}

	// Token: 0x06000B7B RID: 2939 RVA: 0x00033CE8 File Offset: 0x00031EE8
	public MIDISoundSettings(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x170003BD RID: 957
	// (get) Token: 0x06000B7C RID: 2940 RVA: 0x00033CF4 File Offset: 0x00031EF4
	// (set) Token: 0x06000B7D RID: 2941 RVA: 0x00033D1C File Offset: 0x00031F1C
	public unsafe bool init
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISoundSettings.NativeFieldInfoPtr_init);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISoundSettings.NativeFieldInfoPtr_init)) = value;
		}
	}

	// Token: 0x170003BE RID: 958
	// (get) Token: 0x06000B7E RID: 2942 RVA: 0x00033D40 File Offset: 0x00031F40
	// (set) Token: 0x06000B7F RID: 2943 RVA: 0x00033D69 File Offset: 0x00031F69
	public unsafe string userName
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISoundSettings.NativeFieldInfoPtr_userName);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISoundSettings.NativeFieldInfoPtr_userName), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170003BF RID: 959
	// (get) Token: 0x06000B80 RID: 2944 RVA: 0x00033D90 File Offset: 0x00031F90
	// (set) Token: 0x06000B81 RID: 2945 RVA: 0x00033DB9 File Offset: 0x00031FB9
	public unsafe string regKey
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISoundSettings.NativeFieldInfoPtr_regKey);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISoundSettings.NativeFieldInfoPtr_regKey), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170003C0 RID: 960
	// (get) Token: 0x06000B82 RID: 2946 RVA: 0x00033DE0 File Offset: 0x00031FE0
	// (set) Token: 0x06000B83 RID: 2947 RVA: 0x00033E14 File Offset: 0x00032014
	public unsafe MIDISoundSettings.PlatformSettings android
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISoundSettings.NativeFieldInfoPtr_android);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MIDISoundSettings.PlatformSettings>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISoundSettings.NativeFieldInfoPtr_android), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170003C1 RID: 961
	// (get) Token: 0x06000B84 RID: 2948 RVA: 0x00033E3C File Offset: 0x0003203C
	// (set) Token: 0x06000B85 RID: 2949 RVA: 0x00033E70 File Offset: 0x00032070
	public unsafe MIDISoundSettings.PlatformSettings ios
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISoundSettings.NativeFieldInfoPtr_ios);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MIDISoundSettings.PlatformSettings>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISoundSettings.NativeFieldInfoPtr_ios), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170003C2 RID: 962
	// (get) Token: 0x06000B86 RID: 2950 RVA: 0x00033E98 File Offset: 0x00032098
	// (set) Token: 0x06000B87 RID: 2951 RVA: 0x00033ECC File Offset: 0x000320CC
	public unsafe MIDISoundSettings.PlatformSettings wsa
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISoundSettings.NativeFieldInfoPtr_wsa);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MIDISoundSettings.PlatformSettings>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISoundSettings.NativeFieldInfoPtr_wsa), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170003C3 RID: 963
	// (get) Token: 0x06000B88 RID: 2952 RVA: 0x00033EF4 File Offset: 0x000320F4
	// (set) Token: 0x06000B89 RID: 2953 RVA: 0x00033F28 File Offset: 0x00032128
	public unsafe MIDISoundSettings.PlatformSettings windows
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISoundSettings.NativeFieldInfoPtr_windows);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MIDISoundSettings.PlatformSettings>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISoundSettings.NativeFieldInfoPtr_windows), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170003C4 RID: 964
	// (get) Token: 0x06000B8A RID: 2954 RVA: 0x00033F50 File Offset: 0x00032150
	// (set) Token: 0x06000B8B RID: 2955 RVA: 0x00033F84 File Offset: 0x00032184
	public unsafe MIDISoundSettings.PlatformSettings linux
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISoundSettings.NativeFieldInfoPtr_linux);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MIDISoundSettings.PlatformSettings>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISoundSettings.NativeFieldInfoPtr_linux), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170003C5 RID: 965
	// (get) Token: 0x06000B8C RID: 2956 RVA: 0x00033FAC File Offset: 0x000321AC
	// (set) Token: 0x06000B8D RID: 2957 RVA: 0x00033FE0 File Offset: 0x000321E0
	public unsafe MIDISoundSettings.PlatformSettings osx
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISoundSettings.NativeFieldInfoPtr_osx);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MIDISoundSettings.PlatformSettings>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISoundSettings.NativeFieldInfoPtr_osx), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170003C6 RID: 966
	// (get) Token: 0x06000B8E RID: 2958 RVA: 0x00034008 File Offset: 0x00032208
	// (set) Token: 0x06000B8F RID: 2959 RVA: 0x0003403C File Offset: 0x0003223C
	public unsafe MIDISoundSettings.PlatformSettings other
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISoundSettings.NativeFieldInfoPtr_other);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MIDISoundSettings.PlatformSettings>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISoundSettings.NativeFieldInfoPtr_other), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170003C7 RID: 967
	// (get) Token: 0x06000B90 RID: 2960 RVA: 0x00034064 File Offset: 0x00032264
	// (set) Token: 0x06000B91 RID: 2961 RVA: 0x00034082 File Offset: 0x00032282
	public unsafe static bool initialized
	{
		get
		{
			bool flag;
			IL2CPP.il2cpp_field_static_get_value(MIDISoundSettings.NativeFieldInfoPtr_initialized, (void*)(&flag));
			return flag;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(MIDISoundSettings.NativeFieldInfoPtr_initialized, (void*)(&value));
		}
	}

	// Token: 0x040007C6 RID: 1990
	private static readonly IntPtr NativeFieldInfoPtr_init;

	// Token: 0x040007C7 RID: 1991
	private static readonly IntPtr NativeFieldInfoPtr_userName;

	// Token: 0x040007C8 RID: 1992
	private static readonly IntPtr NativeFieldInfoPtr_regKey;

	// Token: 0x040007C9 RID: 1993
	private static readonly IntPtr NativeFieldInfoPtr_android;

	// Token: 0x040007CA RID: 1994
	private static readonly IntPtr NativeFieldInfoPtr_ios;

	// Token: 0x040007CB RID: 1995
	private static readonly IntPtr NativeFieldInfoPtr_wsa;

	// Token: 0x040007CC RID: 1996
	private static readonly IntPtr NativeFieldInfoPtr_windows;

	// Token: 0x040007CD RID: 1997
	private static readonly IntPtr NativeFieldInfoPtr_linux;

	// Token: 0x040007CE RID: 1998
	private static readonly IntPtr NativeFieldInfoPtr_osx;

	// Token: 0x040007CF RID: 1999
	private static readonly IntPtr NativeFieldInfoPtr_other;

	// Token: 0x040007D0 RID: 2000
	private static readonly IntPtr NativeFieldInfoPtr_initialized;

	// Token: 0x040007D1 RID: 2001
	private static readonly IntPtr NativeMethodInfoPtr_get_settings_Public_Static_get_PlatformSettings_0;

	// Token: 0x040007D2 RID: 2002
	private static readonly IntPtr NativeMethodInfoPtr_AutoInit_Private_Static_Void_0;

	// Token: 0x040007D3 RID: 2003
	private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Static_Void_Int32_0;

	// Token: 0x040007D4 RID: 2004
	private static readonly IntPtr NativeMethodInfoPtr_Register_Public_Static_Void_String_String_0;

	// Token: 0x040007D5 RID: 2005
	private static readonly IntPtr NativeMethodInfoPtr_Free_Public_Static_Void_0;

	// Token: 0x040007D6 RID: 2006
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x02000077 RID: 119
	[Serializable]
	public class PlatformSettings : Object
	{
		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06000B92 RID: 2962 RVA: 0x00034094 File Offset: 0x00032294
		public unsafe int sampleRate
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 949501, RefRangeEnd = 949502, XrefRangeStart = 949500, XrefRangeEnd = 949501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDISoundSettings.PlatformSettings.NativeMethodInfoPtr_get_sampleRate_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B93 RID: 2963 RVA: 0x000340E4 File Offset: 0x000322E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949502, XrefRangeEnd = 949503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlatformSettings()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MIDISoundSettings.PlatformSettings>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDISoundSettings.PlatformSettings.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B94 RID: 2964 RVA: 0x00034130 File Offset: 0x00032330
		// Note: this type is marked as 'beforefieldinit'.
		static PlatformSettings()
		{
			Il2CppClassPointerStore<MIDISoundSettings.PlatformSettings>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MIDISoundSettings>.NativeClassPtr, "PlatformSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MIDISoundSettings.PlatformSettings>.NativeClassPtr);
			MIDISoundSettings.PlatformSettings.NativeFieldInfoPtr_outputSampleRateDivider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISoundSettings.PlatformSettings>.NativeClassPtr, "outputSampleRateDivider");
			MIDISoundSettings.PlatformSettings.NativeFieldInfoPtr_BASS_CONFIG_UPDATEPERIOD = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISoundSettings.PlatformSettings>.NativeClassPtr, "BASS_CONFIG_UPDATEPERIOD");
			MIDISoundSettings.PlatformSettings.NativeFieldInfoPtr_BASS_CONFIG_BUFFER = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISoundSettings.PlatformSettings>.NativeClassPtr, "BASS_CONFIG_BUFFER");
			MIDISoundSettings.PlatformSettings.NativeFieldInfoPtr_BASS_INFO_MIN_BUFFER = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISoundSettings.PlatformSettings>.NativeClassPtr, "BASS_INFO_MIN_BUFFER");
			MIDISoundSettings.PlatformSettings.NativeMethodInfoPtr_get_sampleRate_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDISoundSettings.PlatformSettings>.NativeClassPtr, 100664452);
			MIDISoundSettings.PlatformSettings.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDISoundSettings.PlatformSettings>.NativeClassPtr, 100664453);
		}

		// Token: 0x06000B95 RID: 2965 RVA: 0x000024BB File Offset: 0x000006BB
		public PlatformSettings(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x06000B96 RID: 2966 RVA: 0x000341D4 File Offset: 0x000323D4
		// (set) Token: 0x06000B97 RID: 2967 RVA: 0x000341FC File Offset: 0x000323FC
		public unsafe MIDISoundSettings.PlatformSettings.OutputSampleRateDividerEnum outputSampleRateDivider
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISoundSettings.PlatformSettings.NativeFieldInfoPtr_outputSampleRateDivider);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISoundSettings.PlatformSettings.NativeFieldInfoPtr_outputSampleRateDivider)) = value;
			}
		}

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x06000B98 RID: 2968 RVA: 0x00034220 File Offset: 0x00032420
		// (set) Token: 0x06000B99 RID: 2969 RVA: 0x00034248 File Offset: 0x00032448
		public unsafe int BASS_CONFIG_UPDATEPERIOD
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISoundSettings.PlatformSettings.NativeFieldInfoPtr_BASS_CONFIG_UPDATEPERIOD);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISoundSettings.PlatformSettings.NativeFieldInfoPtr_BASS_CONFIG_UPDATEPERIOD)) = value;
			}
		}

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x06000B9A RID: 2970 RVA: 0x0003426C File Offset: 0x0003246C
		// (set) Token: 0x06000B9B RID: 2971 RVA: 0x00034294 File Offset: 0x00032494
		public unsafe int BASS_CONFIG_BUFFER
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISoundSettings.PlatformSettings.NativeFieldInfoPtr_BASS_CONFIG_BUFFER);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISoundSettings.PlatformSettings.NativeFieldInfoPtr_BASS_CONFIG_BUFFER)) = value;
			}
		}

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x06000B9C RID: 2972 RVA: 0x000342B8 File Offset: 0x000324B8
		// (set) Token: 0x06000B9D RID: 2973 RVA: 0x000342E0 File Offset: 0x000324E0
		public unsafe bool BASS_INFO_MIN_BUFFER
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISoundSettings.PlatformSettings.NativeFieldInfoPtr_BASS_INFO_MIN_BUFFER);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISoundSettings.PlatformSettings.NativeFieldInfoPtr_BASS_INFO_MIN_BUFFER)) = value;
			}
		}

		// Token: 0x040007D7 RID: 2007
		private static readonly IntPtr NativeFieldInfoPtr_outputSampleRateDivider;

		// Token: 0x040007D8 RID: 2008
		private static readonly IntPtr NativeFieldInfoPtr_BASS_CONFIG_UPDATEPERIOD;

		// Token: 0x040007D9 RID: 2009
		private static readonly IntPtr NativeFieldInfoPtr_BASS_CONFIG_BUFFER;

		// Token: 0x040007DA RID: 2010
		private static readonly IntPtr NativeFieldInfoPtr_BASS_INFO_MIN_BUFFER;

		// Token: 0x040007DB RID: 2011
		private static readonly IntPtr NativeMethodInfoPtr_get_sampleRate_Public_get_Int32_0;

		// Token: 0x040007DC RID: 2012
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000078 RID: 120
		public enum OutputSampleRateDividerEnum
		{
			// Token: 0x040007DE RID: 2014
			One = 1,
			// Token: 0x040007DF RID: 2015
			Two,
			// Token: 0x040007E0 RID: 2016
			Four = 4
		}
	}
}
