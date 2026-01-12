using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

// Token: 0x02000006 RID: 6
[ObfuscatedName("<>f__AnonymousType4`2")]
public sealed class __f__AnonymousType4<<item>j__TPar, <state>j__TPar> : Object
{
	// Token: 0x17000013 RID: 19
	// (get) Token: 0x06000031 RID: 49 RVA: 0x00003688 File Offset: 0x00001888
	public unsafe <item>j__TPar item
	{
		[CallerCount(55)]
		[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__f__AnonymousType4<<item>j__TPar, <state>j__TPar>.NativeMethodInfoPtr_get_item_Public_get_<item>j__TPar_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<<item>j__TPar>(intPtr, false, true);
		}
	}

	// Token: 0x17000014 RID: 20
	// (get) Token: 0x06000032 RID: 50 RVA: 0x000036D8 File Offset: 0x000018D8
	public unsafe <state>j__TPar state
	{
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__f__AnonymousType4<<item>j__TPar, <state>j__TPar>.NativeMethodInfoPtr_get_state_Public_get_<state>j__TPar_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<<state>j__TPar>(intPtr, false, true);
		}
	}

	// Token: 0x06000033 RID: 51 RVA: 0x00003728 File Offset: 0x00001928
	[CallerCount(45)]
	[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe __f__AnonymousType4(<item>j__TPar item, <state>j__TPar state)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<__f__AnonymousType4<<item>j__TPar, <state>j__TPar>>.NativeClassPtr))
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			ref IntPtr ptr2 = ref *ptr;
			IntPtr intPtr;
			if (!typeof(<item>j__TPar).IsValueType)
			{
				<item>j__TPar <item>j__TPar = item;
				intPtr = ((<item>j__TPar is string) ? IL2CPP.ManagedStringToIl2Cpp(<item>j__TPar as string) : IL2CPP.Il2CppObjectBaseToPtr(<item>j__TPar as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref item;
			}
			ptr2 = intPtr;
		}
		ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
		IntPtr intPtr2;
		if (!typeof(<state>j__TPar).IsValueType)
		{
			<state>j__TPar <state>j__TPar = state;
			intPtr2 = ((<state>j__TPar is string) ? IL2CPP.ManagedStringToIl2Cpp(<state>j__TPar as string) : IL2CPP.Il2CppObjectBaseToPtr(<state>j__TPar as Il2CppObjectBase));
		}
		else
		{
			intPtr2 = ref state;
		}
		ptr3 = intPtr2;
		IntPtr intPtr4;
		IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(__f__AnonymousType4<<item>j__TPar, <state>j__TPar>.NativeMethodInfoPtr__ctor_Public_Void_<item>j__TPar_<state>j__TPar_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
		Il2CppException.RaiseExceptionIfNecessary(intPtr4);
	}

	// Token: 0x06000034 RID: 52 RVA: 0x00003820 File Offset: 0x00001A20
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override bool Equals(Object value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__f__AnonymousType4<<item>j__TPar, <state>j__TPar>.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x06000035 RID: 53 RVA: 0x00003888 File Offset: 0x00001A88
	[CallerCount(0)]
	public unsafe override int GetHashCode()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__f__AnonymousType4<<item>j__TPar, <state>j__TPar>.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06000036 RID: 54 RVA: 0x000038D8 File Offset: 0x00001AD8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008029, XrefRangeEnd = 1008046, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override string ToString()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__f__AnonymousType4<<item>j__TPar, <state>j__TPar>.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x06000037 RID: 55 RVA: 0x00003924 File Offset: 0x00001B24
	// Note: this type is marked as 'beforefieldinit'.
	static __f__AnonymousType4()
	{
		Il2CppClassPointerStore<__f__AnonymousType4<<item>j__TPar, <state>j__TPar>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Parse.dll", "", "<>f__AnonymousType4`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
		{
			Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<<item>j__TPar>.NativeClassPtr)),
			Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<<state>j__TPar>.NativeClassPtr))
		})).TypeHandle.value);
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<__f__AnonymousType4<<item>j__TPar, <state>j__TPar>>.NativeClassPtr);
		__f__AnonymousType4<<item>j__TPar, <state>j__TPar>.NativeFieldInfoPtr__item_i__Field = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__f__AnonymousType4<<item>j__TPar, <state>j__TPar>>.NativeClassPtr, "<item>i__Field");
		__f__AnonymousType4<<item>j__TPar, <state>j__TPar>.NativeFieldInfoPtr__state_i__Field = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__f__AnonymousType4<<item>j__TPar, <state>j__TPar>>.NativeClassPtr, "<state>i__Field");
		__f__AnonymousType4<<item>j__TPar, <state>j__TPar>.NativeMethodInfoPtr_get_item_Public_get_<item>j__TPar_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__f__AnonymousType4<<item>j__TPar, <state>j__TPar>>.NativeClassPtr, 100663321);
		__f__AnonymousType4<<item>j__TPar, <state>j__TPar>.NativeMethodInfoPtr_get_state_Public_get_<state>j__TPar_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__f__AnonymousType4<<item>j__TPar, <state>j__TPar>>.NativeClassPtr, 100663322);
		__f__AnonymousType4<<item>j__TPar, <state>j__TPar>.NativeMethodInfoPtr__ctor_Public_Void_<item>j__TPar_<state>j__TPar_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__f__AnonymousType4<<item>j__TPar, <state>j__TPar>>.NativeClassPtr, 100663323);
		__f__AnonymousType4<<item>j__TPar, <state>j__TPar>.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__f__AnonymousType4<<item>j__TPar, <state>j__TPar>>.NativeClassPtr, 100663324);
		__f__AnonymousType4<<item>j__TPar, <state>j__TPar>.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__f__AnonymousType4<<item>j__TPar, <state>j__TPar>>.NativeClassPtr, 100663325);
		__f__AnonymousType4<<item>j__TPar, <state>j__TPar>.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__f__AnonymousType4<<item>j__TPar, <state>j__TPar>>.NativeClassPtr, 100663326);
	}

	// Token: 0x06000038 RID: 56 RVA: 0x00002409 File Offset: 0x00000609
	public __f__AnonymousType4(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000011 RID: 17
	// (get) Token: 0x06000039 RID: 57 RVA: 0x00003A44 File Offset: 0x00001C44
	// (set) Token: 0x0600003A RID: 58 RVA: 0x00003A70 File Offset: 0x00001C70
	public unsafe <item>j__TPar _item_i__Field
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(__f__AnonymousType4<<item>j__TPar, <state>j__TPar>.NativeFieldInfoPtr__item_i__Field);
			return IL2CPP.PointerToValueGeneric<<item>j__TPar>(intPtr, true, false);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(__f__AnonymousType4<<item>j__TPar, <state>j__TPar>.NativeFieldInfoPtr__item_i__Field);
			Type typeFromHandle = typeof(<item>j__TPar);
			if (!typeFromHandle.IsValueType)
			{
				if (!string.Equals(typeFromHandle.FullName, "System.String"))
				{
					IntPtr intPtr4;
					IntPtr intPtr3 = (intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(value as Il2CppObjectBase));
					if (intPtr3 != 0)
					{
						intPtr4 = intPtr3;
						if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(intPtr3)))
						{
							IntPtr intPtr5 = intPtr3;
							cpblk(intPtr2, IL2CPP.il2cpp_object_unbox(intPtr3), IL2CPP.il2cpp_class_value_size(IL2CPP.il2cpp_object_get_class(intPtr5), (UIntPtr)0));
							return;
						}
					}
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, intPtr4);
				}
				else
				{
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, IL2CPP.ManagedStringToIl2Cpp(value as string));
				}
			}
			else
			{
				*intPtr2 = value;
			}
		}
	}

	// Token: 0x17000012 RID: 18
	// (get) Token: 0x0600003B RID: 59 RVA: 0x00003B2C File Offset: 0x00001D2C
	// (set) Token: 0x0600003C RID: 60 RVA: 0x00003B58 File Offset: 0x00001D58
	public unsafe <state>j__TPar _state_i__Field
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(__f__AnonymousType4<<item>j__TPar, <state>j__TPar>.NativeFieldInfoPtr__state_i__Field);
			return IL2CPP.PointerToValueGeneric<<state>j__TPar>(intPtr, true, false);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(__f__AnonymousType4<<item>j__TPar, <state>j__TPar>.NativeFieldInfoPtr__state_i__Field);
			Type typeFromHandle = typeof(<state>j__TPar);
			if (!typeFromHandle.IsValueType)
			{
				if (!string.Equals(typeFromHandle.FullName, "System.String"))
				{
					IntPtr intPtr4;
					IntPtr intPtr3 = (intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(value as Il2CppObjectBase));
					if (intPtr3 != 0)
					{
						intPtr4 = intPtr3;
						if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(intPtr3)))
						{
							IntPtr intPtr5 = intPtr3;
							cpblk(intPtr2, IL2CPP.il2cpp_object_unbox(intPtr3), IL2CPP.il2cpp_class_value_size(IL2CPP.il2cpp_object_get_class(intPtr5), (UIntPtr)0));
							return;
						}
					}
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, intPtr4);
				}
				else
				{
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, IL2CPP.ManagedStringToIl2Cpp(value as string));
				}
			}
			else
			{
				*intPtr2 = value;
			}
		}
	}

	// Token: 0x04000021 RID: 33
	private static readonly IntPtr NativeFieldInfoPtr__item_i__Field;

	// Token: 0x04000022 RID: 34
	private static readonly IntPtr NativeFieldInfoPtr__state_i__Field;

	// Token: 0x04000023 RID: 35
	private static readonly IntPtr NativeMethodInfoPtr_get_item_Public_get_<item>j__TPar_0;

	// Token: 0x04000024 RID: 36
	private static readonly IntPtr NativeMethodInfoPtr_get_state_Public_get_<state>j__TPar_0;

	// Token: 0x04000025 RID: 37
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_<item>j__TPar_<state>j__TPar_0;

	// Token: 0x04000026 RID: 38
	private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

	// Token: 0x04000027 RID: 39
	private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

	// Token: 0x04000028 RID: 40
	private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
}
