using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

// Token: 0x02000011 RID: 17
public class FMODTimelineMarkers : Object
{
	// Token: 0x17000047 RID: 71
	// (get) Token: 0x060000F3 RID: 243 RVA: 0x00005E0C File Offset: 0x0000400C
	// (set) Token: 0x060000F4 RID: 244 RVA: 0x00005E58 File Offset: 0x00004058
	public unsafe string Id
	{
		[CallerCount(55)]
		[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMarkers.NativeMethodInfoPtr_get_Id_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMarkers.NativeMethodInfoPtr_set_Id_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000048 RID: 72
	// (get) Token: 0x060000F5 RID: 245 RVA: 0x00005EB4 File Offset: 0x000040B4
	// (set) Token: 0x060000F6 RID: 246 RVA: 0x00005F0C File Offset: 0x0000410C
	public unsafe List<FMODTimelineMarkers.Marker> Markers
	{
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMarkers.NativeMethodInfoPtr_get_Markers_Public_get_List_1_Marker_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<FMODTimelineMarkers.Marker>>(intPtr3) : null;
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMarkers.NativeMethodInfoPtr_set_Markers_Public_set_Void_List_1_Marker_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x060000F7 RID: 247 RVA: 0x00005F68 File Offset: 0x00004168
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 942559, RefRangeEnd = 942561, XrefRangeStart = 942549, XrefRangeEnd = 942559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static FMODTimelineMarkers FromJSON(string json)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(json);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMarkers.NativeMethodInfoPtr_FromJSON_Public_Static_FMODTimelineMarkers_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<FMODTimelineMarkers>(intPtr3) : null;
		}
	}

	// Token: 0x060000F8 RID: 248 RVA: 0x00005FC8 File Offset: 0x000041C8
	[CallerCount(2066)]
	[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe FMODTimelineMarkers()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FMODTimelineMarkers>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMarkers.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060000F9 RID: 249 RVA: 0x00006014 File Offset: 0x00004214
	// Note: this type is marked as 'beforefieldinit'.
	static FMODTimelineMarkers()
	{
		Il2CppClassPointerStore<FMODTimelineMarkers>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "FMODTimelineMarkers");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FMODTimelineMarkers>.NativeClassPtr);
		FMODTimelineMarkers.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FMODTimelineMarkers>.NativeClassPtr, "<Id>k__BackingField");
		FMODTimelineMarkers.NativeFieldInfoPtr_field_Private_List_1_Marker_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FMODTimelineMarkers>.NativeClassPtr, "<Markers>k__BackingField");
		FMODTimelineMarkers.NativeMethodInfoPtr_get_Id_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMarkers>.NativeClassPtr, 100663384);
		FMODTimelineMarkers.NativeMethodInfoPtr_set_Id_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMarkers>.NativeClassPtr, 100663385);
		FMODTimelineMarkers.NativeMethodInfoPtr_get_Markers_Public_get_List_1_Marker_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMarkers>.NativeClassPtr, 100663386);
		FMODTimelineMarkers.NativeMethodInfoPtr_set_Markers_Public_set_Void_List_1_Marker_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMarkers>.NativeClassPtr, 100663387);
		FMODTimelineMarkers.NativeMethodInfoPtr_FromJSON_Public_Static_FMODTimelineMarkers_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMarkers>.NativeClassPtr, 100663388);
		FMODTimelineMarkers.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMarkers>.NativeClassPtr, 100663389);
	}

	// Token: 0x060000FA RID: 250 RVA: 0x000024BB File Offset: 0x000006BB
	public FMODTimelineMarkers(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000045 RID: 69
	// (get) Token: 0x060000FB RID: 251 RVA: 0x000060E4 File Offset: 0x000042E4
	// (set) Token: 0x060000FC RID: 252 RVA: 0x0000610D File Offset: 0x0000430D
	public unsafe string field_Private_String_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMarkers.NativeFieldInfoPtr_field_Private_String_0);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMarkers.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x17000046 RID: 70
	// (get) Token: 0x060000FD RID: 253 RVA: 0x00006134 File Offset: 0x00004334
	// (set) Token: 0x060000FE RID: 254 RVA: 0x00006168 File Offset: 0x00004368
	public unsafe List<FMODTimelineMarkers.Marker> field_Private_List_1_Marker_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMarkers.NativeFieldInfoPtr_field_Private_List_1_Marker_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<FMODTimelineMarkers.Marker>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMarkers.NativeFieldInfoPtr_field_Private_List_1_Marker_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x04000096 RID: 150
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

	// Token: 0x04000097 RID: 151
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_List_1_Marker_0;

	// Token: 0x04000098 RID: 152
	private static readonly IntPtr NativeMethodInfoPtr_get_Id_Public_get_String_0;

	// Token: 0x04000099 RID: 153
	private static readonly IntPtr NativeMethodInfoPtr_set_Id_Public_set_Void_String_0;

	// Token: 0x0400009A RID: 154
	private static readonly IntPtr NativeMethodInfoPtr_get_Markers_Public_get_List_1_Marker_0;

	// Token: 0x0400009B RID: 155
	private static readonly IntPtr NativeMethodInfoPtr_set_Markers_Public_set_Void_List_1_Marker_0;

	// Token: 0x0400009C RID: 156
	private static readonly IntPtr NativeMethodInfoPtr_FromJSON_Public_Static_FMODTimelineMarkers_String_0;

	// Token: 0x0400009D RID: 157
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x02000012 RID: 18
	public class TriggerCondition : Object
	{
		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000FF RID: 255 RVA: 0x00006190 File Offset: 0x00004390
		// (set) Token: 0x06000100 RID: 256 RVA: 0x000061E0 File Offset: 0x000043E0
		public unsafe int ParameterIndex
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMarkers.TriggerCondition.NativeMethodInfoPtr_get_ParameterIndex_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 277378, RefRangeEnd = 277382, XrefRangeStart = 277378, XrefRangeEnd = 277382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMarkers.TriggerCondition.NativeMethodInfoPtr_set_ParameterIndex_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000101 RID: 257 RVA: 0x00006234 File Offset: 0x00004434
		// (set) Token: 0x06000102 RID: 258 RVA: 0x00006284 File Offset: 0x00004484
		public unsafe int Minimum
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMarkers.TriggerCondition.NativeMethodInfoPtr_get_Minimum_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 442484, RefRangeEnd = 442492, XrefRangeStart = 442484, XrefRangeEnd = 442492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMarkers.TriggerCondition.NativeMethodInfoPtr_set_Minimum_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000103 RID: 259 RVA: 0x000062D8 File Offset: 0x000044D8
		// (set) Token: 0x06000104 RID: 260 RVA: 0x00006328 File Offset: 0x00004528
		public unsafe int Maximum
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMarkers.TriggerCondition.NativeMethodInfoPtr_get_Maximum_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 29394, RefRangeEnd = 29396, XrefRangeStart = 29394, XrefRangeEnd = 29396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMarkers.TriggerCondition.NativeMethodInfoPtr_set_Maximum_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000105 RID: 261 RVA: 0x0000637C File Offset: 0x0000457C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TriggerCondition()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FMODTimelineMarkers.TriggerCondition>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMarkers.TriggerCondition.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000106 RID: 262 RVA: 0x000063C8 File Offset: 0x000045C8
		// Note: this type is marked as 'beforefieldinit'.
		static TriggerCondition()
		{
			Il2CppClassPointerStore<FMODTimelineMarkers.TriggerCondition>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FMODTimelineMarkers>.NativeClassPtr, "TriggerCondition");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FMODTimelineMarkers.TriggerCondition>.NativeClassPtr);
			FMODTimelineMarkers.TriggerCondition.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FMODTimelineMarkers.TriggerCondition>.NativeClassPtr, "<ParameterIndex>k__BackingField");
			FMODTimelineMarkers.TriggerCondition.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FMODTimelineMarkers.TriggerCondition>.NativeClassPtr, "<Minimum>k__BackingField");
			FMODTimelineMarkers.TriggerCondition.NativeFieldInfoPtr_field_Private_Int32_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FMODTimelineMarkers.TriggerCondition>.NativeClassPtr, "<Maximum>k__BackingField");
			FMODTimelineMarkers.TriggerCondition.NativeMethodInfoPtr_get_ParameterIndex_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMarkers.TriggerCondition>.NativeClassPtr, 100663390);
			FMODTimelineMarkers.TriggerCondition.NativeMethodInfoPtr_set_ParameterIndex_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMarkers.TriggerCondition>.NativeClassPtr, 100663391);
			FMODTimelineMarkers.TriggerCondition.NativeMethodInfoPtr_get_Minimum_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMarkers.TriggerCondition>.NativeClassPtr, 100663392);
			FMODTimelineMarkers.TriggerCondition.NativeMethodInfoPtr_set_Minimum_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMarkers.TriggerCondition>.NativeClassPtr, 100663393);
			FMODTimelineMarkers.TriggerCondition.NativeMethodInfoPtr_get_Maximum_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMarkers.TriggerCondition>.NativeClassPtr, 100663394);
			FMODTimelineMarkers.TriggerCondition.NativeMethodInfoPtr_set_Maximum_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMarkers.TriggerCondition>.NativeClassPtr, 100663395);
			FMODTimelineMarkers.TriggerCondition.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMarkers.TriggerCondition>.NativeClassPtr, 100663396);
		}

		// Token: 0x06000107 RID: 263 RVA: 0x000024BB File Offset: 0x000006BB
		public TriggerCondition(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000108 RID: 264 RVA: 0x000064BC File Offset: 0x000046BC
		// (set) Token: 0x06000109 RID: 265 RVA: 0x000064E4 File Offset: 0x000046E4
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMarkers.TriggerCondition.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMarkers.TriggerCondition.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600010A RID: 266 RVA: 0x00006508 File Offset: 0x00004708
		// (set) Token: 0x0600010B RID: 267 RVA: 0x00006530 File Offset: 0x00004730
		public unsafe int field_Private_Int32_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMarkers.TriggerCondition.NativeFieldInfoPtr_field_Private_Int32_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMarkers.TriggerCondition.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600010C RID: 268 RVA: 0x00006554 File Offset: 0x00004754
		// (set) Token: 0x0600010D RID: 269 RVA: 0x0000657C File Offset: 0x0000477C
		public unsafe int field_Private_Int32_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMarkers.TriggerCondition.NativeFieldInfoPtr_field_Private_Int32_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMarkers.TriggerCondition.NativeFieldInfoPtr_field_Private_Int32_2)) = value;
			}
		}

		// Token: 0x0400009E RID: 158
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x0400009F RID: 159
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

		// Token: 0x040000A0 RID: 160
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_2;

		// Token: 0x040000A1 RID: 161
		private static readonly IntPtr NativeMethodInfoPtr_get_ParameterIndex_Public_get_Int32_0;

		// Token: 0x040000A2 RID: 162
		private static readonly IntPtr NativeMethodInfoPtr_set_ParameterIndex_Public_set_Void_Int32_0;

		// Token: 0x040000A3 RID: 163
		private static readonly IntPtr NativeMethodInfoPtr_get_Minimum_Public_get_Int32_0;

		// Token: 0x040000A4 RID: 164
		private static readonly IntPtr NativeMethodInfoPtr_set_Minimum_Public_set_Void_Int32_0;

		// Token: 0x040000A5 RID: 165
		private static readonly IntPtr NativeMethodInfoPtr_get_Maximum_Public_get_Int32_0;

		// Token: 0x040000A6 RID: 166
		private static readonly IntPtr NativeMethodInfoPtr_set_Maximum_Public_set_Void_Int32_0;

		// Token: 0x040000A7 RID: 167
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}

	// Token: 0x02000013 RID: 19
	public class Marker : Object
	{
		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600010E RID: 270 RVA: 0x000065A0 File Offset: 0x000047A0
		// (set) Token: 0x0600010F RID: 271 RVA: 0x000065F0 File Offset: 0x000047F0
		public unsafe FMODTimelineMarkers.Marker.MTypeEnum MType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMarkers.Marker.NativeMethodInfoPtr_get_MType_Public_get_MTypeEnum_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 277378, RefRangeEnd = 277382, XrefRangeStart = 277378, XrefRangeEnd = 277382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMarkers.Marker.NativeMethodInfoPtr_set_MType_Public_set_Void_MTypeEnum_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000110 RID: 272 RVA: 0x00006644 File Offset: 0x00004844
		// (set) Token: 0x06000111 RID: 273 RVA: 0x00006694 File Offset: 0x00004894
		public unsafe double Length
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMarkers.Marker.NativeMethodInfoPtr_get_Length_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMarkers.Marker.NativeMethodInfoPtr_set_Length_Public_set_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000112 RID: 274 RVA: 0x000066E8 File Offset: 0x000048E8
		// (set) Token: 0x06000113 RID: 275 RVA: 0x00006738 File Offset: 0x00004938
		public unsafe int Looping
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMarkers.Marker.NativeMethodInfoPtr_get_Looping_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMarkers.Marker.NativeMethodInfoPtr_set_Looping_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000114 RID: 276 RVA: 0x0000678C File Offset: 0x0000498C
		// (set) Token: 0x06000115 RID: 277 RVA: 0x000067D8 File Offset: 0x000049D8
		public unsafe Nullable<double> Position
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMarkers.Marker.NativeMethodInfoPtr_get_Position_Public_get_Nullable_1_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<double>(intPtr);
			}
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 722833, RefRangeEnd = 722838, XrefRangeStart = 722833, XrefRangeEnd = 722838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMarkers.Marker.NativeMethodInfoPtr_set_Position_Public_set_Void_Nullable_1_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000116 RID: 278 RVA: 0x00006838 File Offset: 0x00004A38
		public unsafe string PositionString
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942497, XrefRangeEnd = 942503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMarkers.Marker.NativeMethodInfoPtr_get_PositionString_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000117 RID: 279 RVA: 0x00006884 File Offset: 0x00004A84
		// (set) Token: 0x06000118 RID: 280 RVA: 0x000068D0 File Offset: 0x00004AD0
		public unsafe Nullable<int> DestinationIndex
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMarkers.Marker.NativeMethodInfoPtr_get_DestinationIndex_Public_get_Nullable_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<int>(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMarkers.Marker.NativeMethodInfoPtr_set_DestinationIndex_Public_set_Void_Nullable_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000119 RID: 281 RVA: 0x00006930 File Offset: 0x00004B30
		// (set) Token: 0x0600011A RID: 282 RVA: 0x0000697C File Offset: 0x00004B7C
		public unsafe Nullable<int> QuantizationInterval
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMarkers.Marker.NativeMethodInfoPtr_get_QuantizationInterval_Public_get_Nullable_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<int>(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMarkers.Marker.NativeMethodInfoPtr_set_QuantizationInterval_Public_set_Void_Nullable_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600011B RID: 283 RVA: 0x000069DC File Offset: 0x00004BDC
		// (set) Token: 0x0600011C RID: 284 RVA: 0x00006A34 File Offset: 0x00004C34
		public unsafe List<FMODTimelineMarkers.TriggerCondition> TriggerConditions
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMarkers.Marker.NativeMethodInfoPtr_get_TriggerConditions_Public_get_List_1_TriggerCondition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<FMODTimelineMarkers.TriggerCondition>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMarkers.Marker.NativeMethodInfoPtr_set_TriggerConditions_Public_set_Void_List_1_TriggerCondition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600011D RID: 285 RVA: 0x00006A90 File Offset: 0x00004C90
		// (set) Token: 0x0600011E RID: 286 RVA: 0x00006ADC File Offset: 0x00004CDC
		public unsafe Nullable<int> Tempo
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMarkers.Marker.NativeMethodInfoPtr_get_Tempo_Public_get_Nullable_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<int>(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMarkers.Marker.NativeMethodInfoPtr_set_Tempo_Public_set_Void_Nullable_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600011F RID: 287 RVA: 0x00006B3C File Offset: 0x00004D3C
		// (set) Token: 0x06000120 RID: 288 RVA: 0x00006B88 File Offset: 0x00004D88
		public unsafe string Name
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMarkers.Marker.NativeMethodInfoPtr_get_Name_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMarkers.Marker.NativeMethodInfoPtr_set_Name_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00006BE4 File Offset: 0x00004DE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942503, XrefRangeEnd = 942549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FMODTimelineMarkers.Marker.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00006C3C File Offset: 0x00004E3C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Marker()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FMODTimelineMarkers.Marker>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMarkers.Marker.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00006C88 File Offset: 0x00004E88
		// Note: this type is marked as 'beforefieldinit'.
		static Marker()
		{
			Il2CppClassPointerStore<FMODTimelineMarkers.Marker>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FMODTimelineMarkers>.NativeClassPtr, "Marker");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FMODTimelineMarkers.Marker>.NativeClassPtr);
			FMODTimelineMarkers.Marker.NativeFieldInfoPtr_field_Private_MTypeEnum_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FMODTimelineMarkers.Marker>.NativeClassPtr, "<MType>k__BackingField");
			FMODTimelineMarkers.Marker.NativeFieldInfoPtr_field_Private_Double_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FMODTimelineMarkers.Marker>.NativeClassPtr, "<Length>k__BackingField");
			FMODTimelineMarkers.Marker.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FMODTimelineMarkers.Marker>.NativeClassPtr, "<Looping>k__BackingField");
			FMODTimelineMarkers.Marker.NativeFieldInfoPtr_field_Private_Nullable_1_Double_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FMODTimelineMarkers.Marker>.NativeClassPtr, "<Position>k__BackingField");
			FMODTimelineMarkers.Marker.NativeFieldInfoPtr_field_Private_Nullable_1_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FMODTimelineMarkers.Marker>.NativeClassPtr, "<DestinationIndex>k__BackingField");
			FMODTimelineMarkers.Marker.NativeFieldInfoPtr_field_Private_Nullable_1_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FMODTimelineMarkers.Marker>.NativeClassPtr, "<QuantizationInterval>k__BackingField");
			FMODTimelineMarkers.Marker.NativeFieldInfoPtr_field_Private_List_1_TriggerCondition_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FMODTimelineMarkers.Marker>.NativeClassPtr, "<TriggerConditions>k__BackingField");
			FMODTimelineMarkers.Marker.NativeFieldInfoPtr_field_Private_Nullable_1_Int32_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FMODTimelineMarkers.Marker>.NativeClassPtr, "<Tempo>k__BackingField");
			FMODTimelineMarkers.Marker.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FMODTimelineMarkers.Marker>.NativeClassPtr, "<Name>k__BackingField");
			FMODTimelineMarkers.Marker.NativeMethodInfoPtr_get_MType_Public_get_MTypeEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMarkers.Marker>.NativeClassPtr, 100663397);
			FMODTimelineMarkers.Marker.NativeMethodInfoPtr_set_MType_Public_set_Void_MTypeEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMarkers.Marker>.NativeClassPtr, 100663398);
			FMODTimelineMarkers.Marker.NativeMethodInfoPtr_get_Length_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMarkers.Marker>.NativeClassPtr, 100663399);
			FMODTimelineMarkers.Marker.NativeMethodInfoPtr_set_Length_Public_set_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMarkers.Marker>.NativeClassPtr, 100663400);
			FMODTimelineMarkers.Marker.NativeMethodInfoPtr_get_Looping_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMarkers.Marker>.NativeClassPtr, 100663401);
			FMODTimelineMarkers.Marker.NativeMethodInfoPtr_set_Looping_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMarkers.Marker>.NativeClassPtr, 100663402);
			FMODTimelineMarkers.Marker.NativeMethodInfoPtr_get_Position_Public_get_Nullable_1_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMarkers.Marker>.NativeClassPtr, 100663403);
			FMODTimelineMarkers.Marker.NativeMethodInfoPtr_set_Position_Public_set_Void_Nullable_1_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMarkers.Marker>.NativeClassPtr, 100663404);
			FMODTimelineMarkers.Marker.NativeMethodInfoPtr_get_PositionString_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMarkers.Marker>.NativeClassPtr, 100663405);
			FMODTimelineMarkers.Marker.NativeMethodInfoPtr_get_DestinationIndex_Public_get_Nullable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMarkers.Marker>.NativeClassPtr, 100663406);
			FMODTimelineMarkers.Marker.NativeMethodInfoPtr_set_DestinationIndex_Public_set_Void_Nullable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMarkers.Marker>.NativeClassPtr, 100663407);
			FMODTimelineMarkers.Marker.NativeMethodInfoPtr_get_QuantizationInterval_Public_get_Nullable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMarkers.Marker>.NativeClassPtr, 100663408);
			FMODTimelineMarkers.Marker.NativeMethodInfoPtr_set_QuantizationInterval_Public_set_Void_Nullable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMarkers.Marker>.NativeClassPtr, 100663409);
			FMODTimelineMarkers.Marker.NativeMethodInfoPtr_get_TriggerConditions_Public_get_List_1_TriggerCondition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMarkers.Marker>.NativeClassPtr, 100663410);
			FMODTimelineMarkers.Marker.NativeMethodInfoPtr_set_TriggerConditions_Public_set_Void_List_1_TriggerCondition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMarkers.Marker>.NativeClassPtr, 100663411);
			FMODTimelineMarkers.Marker.NativeMethodInfoPtr_get_Tempo_Public_get_Nullable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMarkers.Marker>.NativeClassPtr, 100663412);
			FMODTimelineMarkers.Marker.NativeMethodInfoPtr_set_Tempo_Public_set_Void_Nullable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMarkers.Marker>.NativeClassPtr, 100663413);
			FMODTimelineMarkers.Marker.NativeMethodInfoPtr_get_Name_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMarkers.Marker>.NativeClassPtr, 100663414);
			FMODTimelineMarkers.Marker.NativeMethodInfoPtr_set_Name_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMarkers.Marker>.NativeClassPtr, 100663415);
			FMODTimelineMarkers.Marker.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMarkers.Marker>.NativeClassPtr, 100663416);
			FMODTimelineMarkers.Marker.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMarkers.Marker>.NativeClassPtr, 100663417);
		}

		// Token: 0x06000124 RID: 292 RVA: 0x000024BB File Offset: 0x000006BB
		public Marker(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000125 RID: 293 RVA: 0x00006F0C File Offset: 0x0000510C
		// (set) Token: 0x06000126 RID: 294 RVA: 0x00006F34 File Offset: 0x00005134
		public unsafe FMODTimelineMarkers.Marker.MTypeEnum field_Private_MTypeEnum_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMarkers.Marker.NativeFieldInfoPtr_field_Private_MTypeEnum_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMarkers.Marker.NativeFieldInfoPtr_field_Private_MTypeEnum_0)) = value;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000127 RID: 295 RVA: 0x00006F58 File Offset: 0x00005158
		// (set) Token: 0x06000128 RID: 296 RVA: 0x00006F80 File Offset: 0x00005180
		public unsafe double field_Private_Double_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMarkers.Marker.NativeFieldInfoPtr_field_Private_Double_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMarkers.Marker.NativeFieldInfoPtr_field_Private_Double_0)) = value;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000129 RID: 297 RVA: 0x00006FA4 File Offset: 0x000051A4
		// (set) Token: 0x0600012A RID: 298 RVA: 0x00006FCC File Offset: 0x000051CC
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMarkers.Marker.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMarkers.Marker.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600012B RID: 299 RVA: 0x00006FF0 File Offset: 0x000051F0
		// (set) Token: 0x0600012C RID: 300 RVA: 0x00007024 File Offset: 0x00005224
		public unsafe Nullable<double> field_Private_Nullable_1_Double_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMarkers.Marker.NativeFieldInfoPtr_field_Private_Nullable_1_Double_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<double>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMarkers.Marker.NativeFieldInfoPtr_field_Private_Nullable_1_Double_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600012D RID: 301 RVA: 0x0000704C File Offset: 0x0000524C
		// (set) Token: 0x0600012E RID: 302 RVA: 0x00007080 File Offset: 0x00005280
		public unsafe Nullable<int> field_Private_Nullable_1_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMarkers.Marker.NativeFieldInfoPtr_field_Private_Nullable_1_Int32_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMarkers.Marker.NativeFieldInfoPtr_field_Private_Nullable_1_Int32_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x0600012F RID: 303 RVA: 0x000070A8 File Offset: 0x000052A8
		// (set) Token: 0x06000130 RID: 304 RVA: 0x000070DC File Offset: 0x000052DC
		public unsafe Nullable<int> field_Private_Nullable_1_Int32_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMarkers.Marker.NativeFieldInfoPtr_field_Private_Nullable_1_Int32_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMarkers.Marker.NativeFieldInfoPtr_field_Private_Nullable_1_Int32_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000131 RID: 305 RVA: 0x00007104 File Offset: 0x00005304
		// (set) Token: 0x06000132 RID: 306 RVA: 0x00007138 File Offset: 0x00005338
		public unsafe List<FMODTimelineMarkers.TriggerCondition> field_Private_List_1_TriggerCondition_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMarkers.Marker.NativeFieldInfoPtr_field_Private_List_1_TriggerCondition_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<FMODTimelineMarkers.TriggerCondition>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMarkers.Marker.NativeFieldInfoPtr_field_Private_List_1_TriggerCondition_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000133 RID: 307 RVA: 0x00007160 File Offset: 0x00005360
		// (set) Token: 0x06000134 RID: 308 RVA: 0x00007194 File Offset: 0x00005394
		public unsafe Nullable<int> field_Private_Nullable_1_Int32_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMarkers.Marker.NativeFieldInfoPtr_field_Private_Nullable_1_Int32_2);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMarkers.Marker.NativeFieldInfoPtr_field_Private_Nullable_1_Int32_2), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000135 RID: 309 RVA: 0x000071BC File Offset: 0x000053BC
		// (set) Token: 0x06000136 RID: 310 RVA: 0x000071E5 File Offset: 0x000053E5
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMarkers.Marker.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMarkers.Marker.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040000A8 RID: 168
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_MTypeEnum_0;

		// Token: 0x040000A9 RID: 169
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Double_0;

		// Token: 0x040000AA RID: 170
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x040000AB RID: 171
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Nullable_1_Double_0;

		// Token: 0x040000AC RID: 172
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Nullable_1_Int32_0;

		// Token: 0x040000AD RID: 173
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Nullable_1_Int32_1;

		// Token: 0x040000AE RID: 174
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_List_1_TriggerCondition_0;

		// Token: 0x040000AF RID: 175
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Nullable_1_Int32_2;

		// Token: 0x040000B0 RID: 176
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x040000B1 RID: 177
		private static readonly IntPtr NativeMethodInfoPtr_get_MType_Public_get_MTypeEnum_0;

		// Token: 0x040000B2 RID: 178
		private static readonly IntPtr NativeMethodInfoPtr_set_MType_Public_set_Void_MTypeEnum_0;

		// Token: 0x040000B3 RID: 179
		private static readonly IntPtr NativeMethodInfoPtr_get_Length_Public_get_Double_0;

		// Token: 0x040000B4 RID: 180
		private static readonly IntPtr NativeMethodInfoPtr_set_Length_Public_set_Void_Double_0;

		// Token: 0x040000B5 RID: 181
		private static readonly IntPtr NativeMethodInfoPtr_get_Looping_Public_get_Int32_0;

		// Token: 0x040000B6 RID: 182
		private static readonly IntPtr NativeMethodInfoPtr_set_Looping_Public_set_Void_Int32_0;

		// Token: 0x040000B7 RID: 183
		private static readonly IntPtr NativeMethodInfoPtr_get_Position_Public_get_Nullable_1_Double_0;

		// Token: 0x040000B8 RID: 184
		private static readonly IntPtr NativeMethodInfoPtr_set_Position_Public_set_Void_Nullable_1_Double_0;

		// Token: 0x040000B9 RID: 185
		private static readonly IntPtr NativeMethodInfoPtr_get_PositionString_Public_get_String_0;

		// Token: 0x040000BA RID: 186
		private static readonly IntPtr NativeMethodInfoPtr_get_DestinationIndex_Public_get_Nullable_1_Int32_0;

		// Token: 0x040000BB RID: 187
		private static readonly IntPtr NativeMethodInfoPtr_set_DestinationIndex_Public_set_Void_Nullable_1_Int32_0;

		// Token: 0x040000BC RID: 188
		private static readonly IntPtr NativeMethodInfoPtr_get_QuantizationInterval_Public_get_Nullable_1_Int32_0;

		// Token: 0x040000BD RID: 189
		private static readonly IntPtr NativeMethodInfoPtr_set_QuantizationInterval_Public_set_Void_Nullable_1_Int32_0;

		// Token: 0x040000BE RID: 190
		private static readonly IntPtr NativeMethodInfoPtr_get_TriggerConditions_Public_get_List_1_TriggerCondition_0;

		// Token: 0x040000BF RID: 191
		private static readonly IntPtr NativeMethodInfoPtr_set_TriggerConditions_Public_set_Void_List_1_TriggerCondition_0;

		// Token: 0x040000C0 RID: 192
		private static readonly IntPtr NativeMethodInfoPtr_get_Tempo_Public_get_Nullable_1_Int32_0;

		// Token: 0x040000C1 RID: 193
		private static readonly IntPtr NativeMethodInfoPtr_set_Tempo_Public_set_Void_Nullable_1_Int32_0;

		// Token: 0x040000C2 RID: 194
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_get_String_0;

		// Token: 0x040000C3 RID: 195
		private static readonly IntPtr NativeMethodInfoPtr_set_Name_Public_set_Void_String_0;

		// Token: 0x040000C4 RID: 196
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040000C5 RID: 197
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000014 RID: 20
		public enum MTypeEnum
		{
			// Token: 0x040000C7 RID: 199
			Region,
			// Token: 0x040000C8 RID: 200
			TransitionRegion,
			// Token: 0x040000C9 RID: 201
			TempoMarker,
			// Token: 0x040000CA RID: 202
			DestinationMarker,
			// Token: 0x040000CB RID: 203
			TransitionMarker
		}
	}
}
