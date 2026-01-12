using System;
using ForieroEngine.MIDIUnified;
using ForieroEngine.Settings;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

// Token: 0x0200007B RID: 123
public class MIDITheorySettings : Settings<MIDITheorySettings>
{
	// Token: 0x06000BBC RID: 3004 RVA: 0x00034974 File Offset: 0x00032B74
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949601, XrefRangeEnd = 949604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MIDITheorySettings()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MIDITheorySettings>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDITheorySettings.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000BBD RID: 3005 RVA: 0x000349C0 File Offset: 0x00032BC0
	// Note: this type is marked as 'beforefieldinit'.
	static MIDITheorySettings()
	{
		Il2CppClassPointerStore<MIDITheorySettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "MIDITheorySettings");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MIDITheorySettings>.NativeClassPtr);
		MIDITheorySettings.NativeFieldInfoPtr_keySignature = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDITheorySettings>.NativeClassPtr, "keySignature");
		MIDITheorySettings.NativeFieldInfoPtr_theorySystem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDITheorySettings>.NativeClassPtr, "theorySystem");
		MIDITheorySettings.NativeFieldInfoPtr_tonesSystem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDITheorySettings>.NativeClassPtr, "tonesSystem");
		MIDITheorySettings.NativeFieldInfoPtr_solfegeSystem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDITheorySettings>.NativeClassPtr, "solfegeSystem");
		MIDITheorySettings.NativeFieldInfoPtr_solfegeDisplay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDITheorySettings>.NativeClassPtr, "solfegeDisplay");
		MIDITheorySettings.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDITheorySettings>.NativeClassPtr, 100664458);
	}

	// Token: 0x06000BBE RID: 3006 RVA: 0x00034A68 File Offset: 0x00032C68
	public MIDITheorySettings(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x170003D9 RID: 985
	// (get) Token: 0x06000BBF RID: 3007 RVA: 0x00034A74 File Offset: 0x00032C74
	// (set) Token: 0x06000BC0 RID: 3008 RVA: 0x00034A9C File Offset: 0x00032C9C
	public unsafe KeySignatureEnum keySignature
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDITheorySettings.NativeFieldInfoPtr_keySignature);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDITheorySettings.NativeFieldInfoPtr_keySignature)) = value;
		}
	}

	// Token: 0x170003DA RID: 986
	// (get) Token: 0x06000BC1 RID: 3009 RVA: 0x00034AC0 File Offset: 0x00032CC0
	// (set) Token: 0x06000BC2 RID: 3010 RVA: 0x00034AE8 File Offset: 0x00032CE8
	public unsafe TheorySystemEnum theorySystem
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDITheorySettings.NativeFieldInfoPtr_theorySystem);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDITheorySettings.NativeFieldInfoPtr_theorySystem)) = value;
		}
	}

	// Token: 0x170003DB RID: 987
	// (get) Token: 0x06000BC3 RID: 3011 RVA: 0x00034B0C File Offset: 0x00032D0C
	// (set) Token: 0x06000BC4 RID: 3012 RVA: 0x00034B34 File Offset: 0x00032D34
	public unsafe TonesSystemEnum tonesSystem
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDITheorySettings.NativeFieldInfoPtr_tonesSystem);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDITheorySettings.NativeFieldInfoPtr_tonesSystem)) = value;
		}
	}

	// Token: 0x170003DC RID: 988
	// (get) Token: 0x06000BC5 RID: 3013 RVA: 0x00034B58 File Offset: 0x00032D58
	// (set) Token: 0x06000BC6 RID: 3014 RVA: 0x00034B80 File Offset: 0x00032D80
	public unsafe SolfegeSystemEnum solfegeSystem
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDITheorySettings.NativeFieldInfoPtr_solfegeSystem);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDITheorySettings.NativeFieldInfoPtr_solfegeSystem)) = value;
		}
	}

	// Token: 0x170003DD RID: 989
	// (get) Token: 0x06000BC7 RID: 3015 RVA: 0x00034BA4 File Offset: 0x00032DA4
	// (set) Token: 0x06000BC8 RID: 3016 RVA: 0x00034BCC File Offset: 0x00032DCC
	public unsafe SolfegeDisplayEnum solfegeDisplay
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDITheorySettings.NativeFieldInfoPtr_solfegeDisplay);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDITheorySettings.NativeFieldInfoPtr_solfegeDisplay)) = value;
		}
	}

	// Token: 0x040007F0 RID: 2032
	private static readonly IntPtr NativeFieldInfoPtr_keySignature;

	// Token: 0x040007F1 RID: 2033
	private static readonly IntPtr NativeFieldInfoPtr_theorySystem;

	// Token: 0x040007F2 RID: 2034
	private static readonly IntPtr NativeFieldInfoPtr_tonesSystem;

	// Token: 0x040007F3 RID: 2035
	private static readonly IntPtr NativeFieldInfoPtr_solfegeSystem;

	// Token: 0x040007F4 RID: 2036
	private static readonly IntPtr NativeFieldInfoPtr_solfegeDisplay;

	// Token: 0x040007F5 RID: 2037
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
