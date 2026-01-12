using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

// Token: 0x02000004 RID: 4
[ObfuscatedName("<>f__AnonymousType2`2")]
public sealed class __f__AnonymousType2<<pair>j__TPar, <valueString>j__TPar> : Object
{
	// Token: 0x1700000B RID: 11
	// (get) Token: 0x06000019 RID: 25 RVA: 0x00002B70 File Offset: 0x00000D70
	public unsafe <pair>j__TPar pair
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__f__AnonymousType2<<pair>j__TPar, <valueString>j__TPar>.NativeMethodInfoPtr_get_pair_Public_get_<pair>j__TPar_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<<pair>j__TPar>(intPtr, false, true);
		}
	}

	// Token: 0x1700000C RID: 12
	// (get) Token: 0x0600001A RID: 26 RVA: 0x00002BC0 File Offset: 0x00000DC0
	public unsafe <valueString>j__TPar valueString
	{
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__f__AnonymousType2<<pair>j__TPar, <valueString>j__TPar>.NativeMethodInfoPtr_get_valueString_Public_get_<valueString>j__TPar_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<<valueString>j__TPar>(intPtr, false, true);
		}
	}

	// Token: 0x0600001B RID: 27 RVA: 0x00002C10 File Offset: 0x00000E10
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 1007997, RefRangeEnd = 1007998, XrefRangeStart = 1007994, XrefRangeEnd = 1007997, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe __f__AnonymousType2(<pair>j__TPar pair, <valueString>j__TPar valueString)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<__f__AnonymousType2<<pair>j__TPar, <valueString>j__TPar>>.NativeClassPtr))
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			ref IntPtr ptr2 = ref *ptr;
			IntPtr intPtr;
			if (!typeof(<pair>j__TPar).IsValueType)
			{
				<pair>j__TPar <pair>j__TPar = pair;
				intPtr = ((<pair>j__TPar is string) ? IL2CPP.ManagedStringToIl2Cpp(<pair>j__TPar as string) : IL2CPP.Il2CppObjectBaseToPtr(<pair>j__TPar as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref pair;
			}
			ptr2 = intPtr;
		}
		ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
		IntPtr intPtr2;
		if (!typeof(<valueString>j__TPar).IsValueType)
		{
			<valueString>j__TPar <valueString>j__TPar = valueString;
			intPtr2 = ((<valueString>j__TPar is string) ? IL2CPP.ManagedStringToIl2Cpp(<valueString>j__TPar as string) : IL2CPP.Il2CppObjectBaseToPtr(<valueString>j__TPar as Il2CppObjectBase));
		}
		else
		{
			intPtr2 = ref valueString;
		}
		ptr3 = intPtr2;
		IntPtr intPtr4;
		IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(__f__AnonymousType2<<pair>j__TPar, <valueString>j__TPar>.NativeMethodInfoPtr__ctor_Public_Void_<pair>j__TPar_<valueString>j__TPar_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
		Il2CppException.RaiseExceptionIfNecessary(intPtr4);
	}

	// Token: 0x0600001C RID: 28 RVA: 0x00002D08 File Offset: 0x00000F08
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1007998, XrefRangeEnd = 1008000, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override bool Equals(Object value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__f__AnonymousType2<<pair>j__TPar, <valueString>j__TPar>.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600001D RID: 29 RVA: 0x00002D70 File Offset: 0x00000F70
	[CallerCount(0)]
	public unsafe override int GetHashCode()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__f__AnonymousType2<<pair>j__TPar, <valueString>j__TPar>.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600001E RID: 30 RVA: 0x00002DC0 File Offset: 0x00000FC0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008000, XrefRangeEnd = 1008012, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override string ToString()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__f__AnonymousType2<<pair>j__TPar, <valueString>j__TPar>.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x0600001F RID: 31 RVA: 0x00002E0C File Offset: 0x0000100C
	// Note: this type is marked as 'beforefieldinit'.
	static __f__AnonymousType2()
	{
		Il2CppClassPointerStore<__f__AnonymousType2<<pair>j__TPar, <valueString>j__TPar>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Parse.dll", "", "<>f__AnonymousType2`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
		{
			Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<<pair>j__TPar>.NativeClassPtr)),
			Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<<valueString>j__TPar>.NativeClassPtr))
		})).TypeHandle.value);
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<__f__AnonymousType2<<pair>j__TPar, <valueString>j__TPar>>.NativeClassPtr);
		__f__AnonymousType2<<pair>j__TPar, <valueString>j__TPar>.NativeFieldInfoPtr__pair_i__Field = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__f__AnonymousType2<<pair>j__TPar, <valueString>j__TPar>>.NativeClassPtr, "<pair>i__Field");
		__f__AnonymousType2<<pair>j__TPar, <valueString>j__TPar>.NativeFieldInfoPtr__valueString_i__Field = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__f__AnonymousType2<<pair>j__TPar, <valueString>j__TPar>>.NativeClassPtr, "<valueString>i__Field");
		__f__AnonymousType2<<pair>j__TPar, <valueString>j__TPar>.NativeMethodInfoPtr_get_pair_Public_get_<pair>j__TPar_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__f__AnonymousType2<<pair>j__TPar, <valueString>j__TPar>>.NativeClassPtr, 100663309);
		__f__AnonymousType2<<pair>j__TPar, <valueString>j__TPar>.NativeMethodInfoPtr_get_valueString_Public_get_<valueString>j__TPar_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__f__AnonymousType2<<pair>j__TPar, <valueString>j__TPar>>.NativeClassPtr, 100663310);
		__f__AnonymousType2<<pair>j__TPar, <valueString>j__TPar>.NativeMethodInfoPtr__ctor_Public_Void_<pair>j__TPar_<valueString>j__TPar_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__f__AnonymousType2<<pair>j__TPar, <valueString>j__TPar>>.NativeClassPtr, 100663311);
		__f__AnonymousType2<<pair>j__TPar, <valueString>j__TPar>.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__f__AnonymousType2<<pair>j__TPar, <valueString>j__TPar>>.NativeClassPtr, 100663312);
		__f__AnonymousType2<<pair>j__TPar, <valueString>j__TPar>.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__f__AnonymousType2<<pair>j__TPar, <valueString>j__TPar>>.NativeClassPtr, 100663313);
		__f__AnonymousType2<<pair>j__TPar, <valueString>j__TPar>.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__f__AnonymousType2<<pair>j__TPar, <valueString>j__TPar>>.NativeClassPtr, 100663314);
	}

	// Token: 0x06000020 RID: 32 RVA: 0x00002409 File Offset: 0x00000609
	public __f__AnonymousType2(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000009 RID: 9
	// (get) Token: 0x06000021 RID: 33 RVA: 0x00002F2C File Offset: 0x0000112C
	// (set) Token: 0x06000022 RID: 34 RVA: 0x00002F58 File Offset: 0x00001158
	public unsafe <pair>j__TPar _pair_i__Field
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(__f__AnonymousType2<<pair>j__TPar, <valueString>j__TPar>.NativeFieldInfoPtr__pair_i__Field);
			return IL2CPP.PointerToValueGeneric<<pair>j__TPar>(intPtr, true, false);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(__f__AnonymousType2<<pair>j__TPar, <valueString>j__TPar>.NativeFieldInfoPtr__pair_i__Field);
			Type typeFromHandle = typeof(<pair>j__TPar);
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

	// Token: 0x1700000A RID: 10
	// (get) Token: 0x06000023 RID: 35 RVA: 0x00003014 File Offset: 0x00001214
	// (set) Token: 0x06000024 RID: 36 RVA: 0x00003040 File Offset: 0x00001240
	public unsafe <valueString>j__TPar _valueString_i__Field
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(__f__AnonymousType2<<pair>j__TPar, <valueString>j__TPar>.NativeFieldInfoPtr__valueString_i__Field);
			return IL2CPP.PointerToValueGeneric<<valueString>j__TPar>(intPtr, true, false);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(__f__AnonymousType2<<pair>j__TPar, <valueString>j__TPar>.NativeFieldInfoPtr__valueString_i__Field);
			Type typeFromHandle = typeof(<valueString>j__TPar);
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

	// Token: 0x04000011 RID: 17
	private static readonly IntPtr NativeFieldInfoPtr__pair_i__Field;

	// Token: 0x04000012 RID: 18
	private static readonly IntPtr NativeFieldInfoPtr__valueString_i__Field;

	// Token: 0x04000013 RID: 19
	private static readonly IntPtr NativeMethodInfoPtr_get_pair_Public_get_<pair>j__TPar_0;

	// Token: 0x04000014 RID: 20
	private static readonly IntPtr NativeMethodInfoPtr_get_valueString_Public_get_<valueString>j__TPar_0;

	// Token: 0x04000015 RID: 21
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_<pair>j__TPar_<valueString>j__TPar_0;

	// Token: 0x04000016 RID: 22
	private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

	// Token: 0x04000017 RID: 23
	private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

	// Token: 0x04000018 RID: 24
	private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
}
