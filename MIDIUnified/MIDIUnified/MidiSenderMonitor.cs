using System;
using ForieroEngine.MIDIUnified;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

// Token: 0x02000056 RID: 86
public class MidiSenderMonitor : MonoBehaviour
{
	// Token: 0x17000308 RID: 776
	// (get) Token: 0x06000933 RID: 2355 RVA: 0x0002A9DC File Offset: 0x00028BDC
	public unsafe IMidiSender MidiSender
	{
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948163, XrefRangeEnd = 948166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSenderMonitor.NativeMethodInfoPtr_get_MidiSender_Private_get_IMidiSender_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMidiSender>(intPtr3) : null;
		}
	}

	// Token: 0x06000934 RID: 2356 RVA: 0x0002AA34 File Offset: 0x00028C34
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948166, XrefRangeEnd = 948186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSenderMonitor.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000935 RID: 2357 RVA: 0x0002AA78 File Offset: 0x00028C78
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948186, XrefRangeEnd = 948188, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnDestroy()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSenderMonitor.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000936 RID: 2358 RVA: 0x0002AABC File Offset: 0x00028CBC
	[CallerCount(0)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSenderMonitor.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000937 RID: 2359 RVA: 0x0002AB00 File Offset: 0x00028D00
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948188, XrefRangeEnd = 948199, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MidiSenderMonitor()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSenderMonitor>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSenderMonitor.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000938 RID: 2360 RVA: 0x0002AB4C File Offset: 0x00028D4C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948199, XrefRangeEnd = 948238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void _Awake_b__7_0(string s)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSenderMonitor.NativeMethodInfoPtr__Awake_b__7_0_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000939 RID: 2361 RVA: 0x0002ABA8 File Offset: 0x00028DA8
	// Note: this type is marked as 'beforefieldinit'.
	static MidiSenderMonitor()
	{
		Il2CppClassPointerStore<MidiSenderMonitor>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "MidiSenderMonitor");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSenderMonitor>.NativeClassPtr);
		MidiSenderMonitor.NativeFieldInfoPtr_midiGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSenderMonitor>.NativeClassPtr, "midiGenerator");
		MidiSenderMonitor.NativeFieldInfoPtr_log = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSenderMonitor>.NativeClassPtr, "log");
		MidiSenderMonitor.NativeFieldInfoPtr_logName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSenderMonitor>.NativeClassPtr, "logName");
		MidiSenderMonitor.NativeFieldInfoPtr_logColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSenderMonitor>.NativeClassPtr, "logColor");
		MidiSenderMonitor.NativeFieldInfoPtr__midiEvents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSenderMonitor>.NativeClassPtr, "_midiEvents");
		MidiSenderMonitor.NativeMethodInfoPtr_get_MidiSender_Private_get_IMidiSender_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSenderMonitor>.NativeClassPtr, 100664262);
		MidiSenderMonitor.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSenderMonitor>.NativeClassPtr, 100664263);
		MidiSenderMonitor.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSenderMonitor>.NativeClassPtr, 100664264);
		MidiSenderMonitor.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSenderMonitor>.NativeClassPtr, 100664265);
		MidiSenderMonitor.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSenderMonitor>.NativeClassPtr, 100664266);
		MidiSenderMonitor.NativeMethodInfoPtr__Awake_b__7_0_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSenderMonitor>.NativeClassPtr, 100664267);
	}

	// Token: 0x0600093A RID: 2362 RVA: 0x00002160 File Offset: 0x00000360
	public MidiSenderMonitor(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000303 RID: 771
	// (get) Token: 0x0600093B RID: 2363 RVA: 0x0002ACB4 File Offset: 0x00028EB4
	// (set) Token: 0x0600093C RID: 2364 RVA: 0x0002ACE8 File Offset: 0x00028EE8
	public unsafe Object midiGenerator
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSenderMonitor.NativeFieldInfoPtr_midiGenerator);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSenderMonitor.NativeFieldInfoPtr_midiGenerator), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000304 RID: 772
	// (get) Token: 0x0600093D RID: 2365 RVA: 0x0002AD10 File Offset: 0x00028F10
	// (set) Token: 0x0600093E RID: 2366 RVA: 0x0002AD38 File Offset: 0x00028F38
	public unsafe bool log
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSenderMonitor.NativeFieldInfoPtr_log);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSenderMonitor.NativeFieldInfoPtr_log)) = value;
		}
	}

	// Token: 0x17000305 RID: 773
	// (get) Token: 0x0600093F RID: 2367 RVA: 0x0002AD5C File Offset: 0x00028F5C
	// (set) Token: 0x06000940 RID: 2368 RVA: 0x0002AD85 File Offset: 0x00028F85
	public unsafe string logName
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSenderMonitor.NativeFieldInfoPtr_logName);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSenderMonitor.NativeFieldInfoPtr_logName), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x17000306 RID: 774
	// (get) Token: 0x06000941 RID: 2369 RVA: 0x0002ADAC File Offset: 0x00028FAC
	// (set) Token: 0x06000942 RID: 2370 RVA: 0x0002ADD4 File Offset: 0x00028FD4
	public unsafe Color logColor
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSenderMonitor.NativeFieldInfoPtr_logColor);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSenderMonitor.NativeFieldInfoPtr_logColor)) = value;
		}
	}

	// Token: 0x17000307 RID: 775
	// (get) Token: 0x06000943 RID: 2371 RVA: 0x0002ADF8 File Offset: 0x00028FF8
	// (set) Token: 0x06000944 RID: 2372 RVA: 0x0002AE2C File Offset: 0x0002902C
	public unsafe MidiEvents _midiEvents
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSenderMonitor.NativeFieldInfoPtr__midiEvents);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSenderMonitor.NativeFieldInfoPtr__midiEvents), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x0400065A RID: 1626
	private static readonly IntPtr NativeFieldInfoPtr_midiGenerator;

	// Token: 0x0400065B RID: 1627
	private static readonly IntPtr NativeFieldInfoPtr_log;

	// Token: 0x0400065C RID: 1628
	private static readonly IntPtr NativeFieldInfoPtr_logName;

	// Token: 0x0400065D RID: 1629
	private static readonly IntPtr NativeFieldInfoPtr_logColor;

	// Token: 0x0400065E RID: 1630
	private static readonly IntPtr NativeFieldInfoPtr__midiEvents;

	// Token: 0x0400065F RID: 1631
	private static readonly IntPtr NativeMethodInfoPtr_get_MidiSender_Private_get_IMidiSender_0;

	// Token: 0x04000660 RID: 1632
	private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

	// Token: 0x04000661 RID: 1633
	private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

	// Token: 0x04000662 RID: 1634
	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	// Token: 0x04000663 RID: 1635
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x04000664 RID: 1636
	private static readonly IntPtr NativeMethodInfoPtr__Awake_b__7_0_Private_Void_String_0;
}
