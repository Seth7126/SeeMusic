using System;
using ForieroEngine.MIDIUnified;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

// Token: 0x02000058 RID: 88
public class MidiDispatcher : MonoBehaviour
{
	// Token: 0x1700031E RID: 798
	// (get) Token: 0x06000972 RID: 2418 RVA: 0x0002B9C8 File Offset: 0x00029BC8
	public unsafe virtual string Id
	{
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiDispatcher.NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
	}

	// Token: 0x06000973 RID: 2419 RVA: 0x0002BA14 File Offset: 0x00029C14
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948404, XrefRangeEnd = 948408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_ShortMessageEvent(ShortMessageEventHandler value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiDispatcher.NativeMethodInfoPtr_add_ShortMessageEvent_Public_Virtual_Final_New_add_Void_ShortMessageEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000974 RID: 2420 RVA: 0x0002BA70 File Offset: 0x00029C70
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948408, XrefRangeEnd = 948412, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_ShortMessageEvent(ShortMessageEventHandler value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiDispatcher.NativeMethodInfoPtr_remove_ShortMessageEvent_Public_Virtual_Final_New_rem_Void_ShortMessageEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000975 RID: 2421 RVA: 0x0002BACC File Offset: 0x00029CCC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948412, XrefRangeEnd = 948418, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnEnable()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiDispatcher.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000976 RID: 2422 RVA: 0x0002BB10 File Offset: 0x00029D10
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948418, XrefRangeEnd = 948424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiDispatcher.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000977 RID: 2423 RVA: 0x0002BB54 File Offset: 0x00029D54
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948424, XrefRangeEnd = 948430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnDestroy()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiDispatcher.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000978 RID: 2424 RVA: 0x0002BB98 File Offset: 0x00029D98
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 948471, RefRangeEnd = 948475, XrefRangeStart = 948430, XrefRangeEnd = 948471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void DispatchNote(int midiIndex, int volume, int channel, int deviceId = -1, float duration = 0f, float delay = 0f, Action started = null, Action finished = null)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref midiIndex;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref volume;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channel;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deviceId;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref duration;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delay;
		ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(started);
		ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(finished);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiDispatcher.NativeMethodInfoPtr_DispatchNote_Public_Static_Void_Int32_Int32_Int32_Int32_Single_Single_Action_Action_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000979 RID: 2425 RVA: 0x0002BC6C File Offset: 0x00029E6C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948475, XrefRangeEnd = 948499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetupDispatcher()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiDispatcher.NativeMethodInfoPtr_SetupDispatcher_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600097A RID: 2426 RVA: 0x0002BCA0 File Offset: 0x00029EA0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948499, XrefRangeEnd = 948541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiDispatcher.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600097B RID: 2427 RVA: 0x0002BCE4 File Offset: 0x00029EE4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948541, XrefRangeEnd = 948546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MidiDispatcher()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiDispatcher>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiDispatcher.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600097C RID: 2428 RVA: 0x0002BD30 File Offset: 0x00029F30
	// Note: this type is marked as 'beforefieldinit'.
	static MidiDispatcher()
	{
		Il2CppClassPointerStore<MidiDispatcher>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "MidiDispatcher");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiDispatcher>.NativeClassPtr);
		MidiDispatcher.NativeFieldInfoPtr_singleton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiDispatcher>.NativeClassPtr, "singleton");
		MidiDispatcher.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiDispatcher>.NativeClassPtr, "id");
		MidiDispatcher.NativeFieldInfoPtr_ShortMessageEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiDispatcher>.NativeClassPtr, "ShortMessageEvent");
		MidiDispatcher.NativeFieldInfoPtr_dispatchedNotes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiDispatcher>.NativeClassPtr, "dispatchedNotes");
		MidiDispatcher.NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiDispatcher>.NativeClassPtr, 100664277);
		MidiDispatcher.NativeMethodInfoPtr_add_ShortMessageEvent_Public_Virtual_Final_New_add_Void_ShortMessageEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiDispatcher>.NativeClassPtr, 100664278);
		MidiDispatcher.NativeMethodInfoPtr_remove_ShortMessageEvent_Public_Virtual_Final_New_rem_Void_ShortMessageEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiDispatcher>.NativeClassPtr, 100664279);
		MidiDispatcher.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiDispatcher>.NativeClassPtr, 100664280);
		MidiDispatcher.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiDispatcher>.NativeClassPtr, 100664281);
		MidiDispatcher.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiDispatcher>.NativeClassPtr, 100664282);
		MidiDispatcher.NativeMethodInfoPtr_DispatchNote_Public_Static_Void_Int32_Int32_Int32_Int32_Single_Single_Action_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiDispatcher>.NativeClassPtr, 100664283);
		MidiDispatcher.NativeMethodInfoPtr_SetupDispatcher_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiDispatcher>.NativeClassPtr, 100664284);
		MidiDispatcher.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiDispatcher>.NativeClassPtr, 100664285);
		MidiDispatcher.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiDispatcher>.NativeClassPtr, 100664286);
	}

	// Token: 0x0600097D RID: 2429 RVA: 0x00002160 File Offset: 0x00000360
	public MidiDispatcher(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x1700031A RID: 794
	// (get) Token: 0x0600097E RID: 2430 RVA: 0x0002BE78 File Offset: 0x0002A078
	// (set) Token: 0x0600097F RID: 2431 RVA: 0x0002BEA3 File Offset: 0x0002A0A3
	public unsafe static MidiDispatcher singleton
	{
		get
		{
			IntPtr intPtr;
			IL2CPP.il2cpp_field_static_get_value(MidiDispatcher.NativeFieldInfoPtr_singleton, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiDispatcher>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(MidiDispatcher.NativeFieldInfoPtr_singleton, IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700031B RID: 795
	// (get) Token: 0x06000980 RID: 2432 RVA: 0x0002BEB8 File Offset: 0x0002A0B8
	// (set) Token: 0x06000981 RID: 2433 RVA: 0x0002BEE1 File Offset: 0x0002A0E1
	public unsafe string id
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiDispatcher.NativeFieldInfoPtr_id);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiDispatcher.NativeFieldInfoPtr_id), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x1700031C RID: 796
	// (get) Token: 0x06000982 RID: 2434 RVA: 0x0002BF08 File Offset: 0x0002A108
	// (set) Token: 0x06000983 RID: 2435 RVA: 0x0002BF3C File Offset: 0x0002A13C
	public unsafe ShortMessageEventHandler ShortMessageEvent
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiDispatcher.NativeFieldInfoPtr_ShortMessageEvent);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<ShortMessageEventHandler>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiDispatcher.NativeFieldInfoPtr_ShortMessageEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700031D RID: 797
	// (get) Token: 0x06000984 RID: 2436 RVA: 0x0002BF64 File Offset: 0x0002A164
	// (set) Token: 0x06000985 RID: 2437 RVA: 0x0002BF8F File Offset: 0x0002A18F
	public unsafe static List<MidiDispatcher.MidiMessage> dispatchedNotes
	{
		get
		{
			IntPtr intPtr;
			IL2CPP.il2cpp_field_static_get_value(MidiDispatcher.NativeFieldInfoPtr_dispatchedNotes, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MidiDispatcher.MidiMessage>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(MidiDispatcher.NativeFieldInfoPtr_dispatchedNotes, IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x0400067F RID: 1663
	private static readonly IntPtr NativeFieldInfoPtr_singleton;

	// Token: 0x04000680 RID: 1664
	private static readonly IntPtr NativeFieldInfoPtr_id;

	// Token: 0x04000681 RID: 1665
	private static readonly IntPtr NativeFieldInfoPtr_ShortMessageEvent;

	// Token: 0x04000682 RID: 1666
	private static readonly IntPtr NativeFieldInfoPtr_dispatchedNotes;

	// Token: 0x04000683 RID: 1667
	private static readonly IntPtr NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0;

	// Token: 0x04000684 RID: 1668
	private static readonly IntPtr NativeMethodInfoPtr_add_ShortMessageEvent_Public_Virtual_Final_New_add_Void_ShortMessageEventHandler_0;

	// Token: 0x04000685 RID: 1669
	private static readonly IntPtr NativeMethodInfoPtr_remove_ShortMessageEvent_Public_Virtual_Final_New_rem_Void_ShortMessageEventHandler_0;

	// Token: 0x04000686 RID: 1670
	private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

	// Token: 0x04000687 RID: 1671
	private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

	// Token: 0x04000688 RID: 1672
	private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

	// Token: 0x04000689 RID: 1673
	private static readonly IntPtr NativeMethodInfoPtr_DispatchNote_Public_Static_Void_Int32_Int32_Int32_Int32_Single_Single_Action_Action_0;

	// Token: 0x0400068A RID: 1674
	private static readonly IntPtr NativeMethodInfoPtr_SetupDispatcher_Public_Static_Void_0;

	// Token: 0x0400068B RID: 1675
	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	// Token: 0x0400068C RID: 1676
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x02000059 RID: 89
	public class MidiMessage : global::Il2CppSystem.Object
	{
		// Token: 0x06000986 RID: 2438 RVA: 0x0002BFA4 File Offset: 0x0002A1A4
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiMessage()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiDispatcher.MidiMessage>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiDispatcher.MidiMessage.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000987 RID: 2439 RVA: 0x0002BFF0 File Offset: 0x0002A1F0
		// Note: this type is marked as 'beforefieldinit'.
		static MidiMessage()
		{
			Il2CppClassPointerStore<MidiDispatcher.MidiMessage>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiDispatcher>.NativeClassPtr, "MidiMessage");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiDispatcher.MidiMessage>.NativeClassPtr);
			MidiDispatcher.MidiMessage.NativeFieldInfoPtr_midiIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiDispatcher.MidiMessage>.NativeClassPtr, "midiIndex");
			MidiDispatcher.MidiMessage.NativeFieldInfoPtr_channel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiDispatcher.MidiMessage>.NativeClassPtr, "channel");
			MidiDispatcher.MidiMessage.NativeFieldInfoPtr_volume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiDispatcher.MidiMessage>.NativeClassPtr, "volume");
			MidiDispatcher.MidiMessage.NativeFieldInfoPtr_duration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiDispatcher.MidiMessage>.NativeClassPtr, "duration");
			MidiDispatcher.MidiMessage.NativeFieldInfoPtr_delay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiDispatcher.MidiMessage>.NativeClassPtr, "delay");
			MidiDispatcher.MidiMessage.NativeFieldInfoPtr_played = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiDispatcher.MidiMessage>.NativeClassPtr, "played");
			MidiDispatcher.MidiMessage.NativeFieldInfoPtr_started = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiDispatcher.MidiMessage>.NativeClassPtr, "started");
			MidiDispatcher.MidiMessage.NativeFieldInfoPtr_finished = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiDispatcher.MidiMessage>.NativeClassPtr, "finished");
			MidiDispatcher.MidiMessage.NativeFieldInfoPtr_remove = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiDispatcher.MidiMessage>.NativeClassPtr, "remove");
			MidiDispatcher.MidiMessage.NativeFieldInfoPtr_deviceId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiDispatcher.MidiMessage>.NativeClassPtr, "deviceId");
			MidiDispatcher.MidiMessage.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiDispatcher.MidiMessage>.NativeClassPtr, 100664288);
		}

		// Token: 0x06000988 RID: 2440 RVA: 0x000024BB File Offset: 0x000006BB
		public MidiMessage(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x06000989 RID: 2441 RVA: 0x0002C0F8 File Offset: 0x0002A2F8
		// (set) Token: 0x0600098A RID: 2442 RVA: 0x0002C120 File Offset: 0x0002A320
		public unsafe int midiIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiDispatcher.MidiMessage.NativeFieldInfoPtr_midiIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiDispatcher.MidiMessage.NativeFieldInfoPtr_midiIndex)) = value;
			}
		}

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x0600098B RID: 2443 RVA: 0x0002C144 File Offset: 0x0002A344
		// (set) Token: 0x0600098C RID: 2444 RVA: 0x0002C16C File Offset: 0x0002A36C
		public unsafe int channel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiDispatcher.MidiMessage.NativeFieldInfoPtr_channel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiDispatcher.MidiMessage.NativeFieldInfoPtr_channel)) = value;
			}
		}

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x0600098D RID: 2445 RVA: 0x0002C190 File Offset: 0x0002A390
		// (set) Token: 0x0600098E RID: 2446 RVA: 0x0002C1B8 File Offset: 0x0002A3B8
		public unsafe int volume
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiDispatcher.MidiMessage.NativeFieldInfoPtr_volume);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiDispatcher.MidiMessage.NativeFieldInfoPtr_volume)) = value;
			}
		}

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x0600098F RID: 2447 RVA: 0x0002C1DC File Offset: 0x0002A3DC
		// (set) Token: 0x06000990 RID: 2448 RVA: 0x0002C204 File Offset: 0x0002A404
		public unsafe float duration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiDispatcher.MidiMessage.NativeFieldInfoPtr_duration);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiDispatcher.MidiMessage.NativeFieldInfoPtr_duration)) = value;
			}
		}

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06000991 RID: 2449 RVA: 0x0002C228 File Offset: 0x0002A428
		// (set) Token: 0x06000992 RID: 2450 RVA: 0x0002C250 File Offset: 0x0002A450
		public unsafe float delay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiDispatcher.MidiMessage.NativeFieldInfoPtr_delay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiDispatcher.MidiMessage.NativeFieldInfoPtr_delay)) = value;
			}
		}

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06000993 RID: 2451 RVA: 0x0002C274 File Offset: 0x0002A474
		// (set) Token: 0x06000994 RID: 2452 RVA: 0x0002C29C File Offset: 0x0002A49C
		public unsafe bool played
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiDispatcher.MidiMessage.NativeFieldInfoPtr_played);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiDispatcher.MidiMessage.NativeFieldInfoPtr_played)) = value;
			}
		}

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06000995 RID: 2453 RVA: 0x0002C2C0 File Offset: 0x0002A4C0
		// (set) Token: 0x06000996 RID: 2454 RVA: 0x0002C2F4 File Offset: 0x0002A4F4
		public unsafe Action started
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiDispatcher.MidiMessage.NativeFieldInfoPtr_started);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiDispatcher.MidiMessage.NativeFieldInfoPtr_started), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06000997 RID: 2455 RVA: 0x0002C31C File Offset: 0x0002A51C
		// (set) Token: 0x06000998 RID: 2456 RVA: 0x0002C350 File Offset: 0x0002A550
		public unsafe Action finished
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiDispatcher.MidiMessage.NativeFieldInfoPtr_finished);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiDispatcher.MidiMessage.NativeFieldInfoPtr_finished), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06000999 RID: 2457 RVA: 0x0002C378 File Offset: 0x0002A578
		// (set) Token: 0x0600099A RID: 2458 RVA: 0x0002C3A0 File Offset: 0x0002A5A0
		public unsafe bool remove
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiDispatcher.MidiMessage.NativeFieldInfoPtr_remove);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiDispatcher.MidiMessage.NativeFieldInfoPtr_remove)) = value;
			}
		}

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x0600099B RID: 2459 RVA: 0x0002C3C4 File Offset: 0x0002A5C4
		// (set) Token: 0x0600099C RID: 2460 RVA: 0x0002C3EC File Offset: 0x0002A5EC
		public unsafe int deviceId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiDispatcher.MidiMessage.NativeFieldInfoPtr_deviceId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiDispatcher.MidiMessage.NativeFieldInfoPtr_deviceId)) = value;
			}
		}

		// Token: 0x0400068D RID: 1677
		private static readonly IntPtr NativeFieldInfoPtr_midiIndex;

		// Token: 0x0400068E RID: 1678
		private static readonly IntPtr NativeFieldInfoPtr_channel;

		// Token: 0x0400068F RID: 1679
		private static readonly IntPtr NativeFieldInfoPtr_volume;

		// Token: 0x04000690 RID: 1680
		private static readonly IntPtr NativeFieldInfoPtr_duration;

		// Token: 0x04000691 RID: 1681
		private static readonly IntPtr NativeFieldInfoPtr_delay;

		// Token: 0x04000692 RID: 1682
		private static readonly IntPtr NativeFieldInfoPtr_played;

		// Token: 0x04000693 RID: 1683
		private static readonly IntPtr NativeFieldInfoPtr_started;

		// Token: 0x04000694 RID: 1684
		private static readonly IntPtr NativeFieldInfoPtr_finished;

		// Token: 0x04000695 RID: 1685
		private static readonly IntPtr NativeFieldInfoPtr_remove;

		// Token: 0x04000696 RID: 1686
		private static readonly IntPtr NativeFieldInfoPtr_deviceId;

		// Token: 0x04000697 RID: 1687
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
