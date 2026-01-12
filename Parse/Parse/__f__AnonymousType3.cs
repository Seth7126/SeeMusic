using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

// Token: 0x02000005 RID: 5
[ObfuscatedName("<>f__AnonymousType3`2")]
public sealed class __f__AnonymousType3<<item>j__TPar, <ops>j__TPar> : Object
{
	// Token: 0x1700000F RID: 15
	// (get) Token: 0x06000025 RID: 37 RVA: 0x000030FC File Offset: 0x000012FC
	public unsafe <item>j__TPar item
	{
		[CallerCount(55)]
		[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__f__AnonymousType3<<item>j__TPar, <ops>j__TPar>.NativeMethodInfoPtr_get_item_Public_get_<item>j__TPar_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<<item>j__TPar>(intPtr, false, true);
		}
	}

	// Token: 0x17000010 RID: 16
	// (get) Token: 0x06000026 RID: 38 RVA: 0x0000314C File Offset: 0x0000134C
	public unsafe <ops>j__TPar ops
	{
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__f__AnonymousType3<<item>j__TPar, <ops>j__TPar>.NativeMethodInfoPtr_get_ops_Public_get_<ops>j__TPar_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<<ops>j__TPar>(intPtr, false, true);
		}
	}

	// Token: 0x06000027 RID: 39 RVA: 0x0000319C File Offset: 0x0000139C
	[CallerCount(45)]
	[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe __f__AnonymousType3(<item>j__TPar item, <ops>j__TPar ops)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<__f__AnonymousType3<<item>j__TPar, <ops>j__TPar>>.NativeClassPtr))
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
		if (!typeof(<ops>j__TPar).IsValueType)
		{
			<ops>j__TPar <ops>j__TPar = ops;
			intPtr2 = ((<ops>j__TPar is string) ? IL2CPP.ManagedStringToIl2Cpp(<ops>j__TPar as string) : IL2CPP.Il2CppObjectBaseToPtr(<ops>j__TPar as Il2CppObjectBase));
		}
		else
		{
			intPtr2 = ref ops;
		}
		ptr3 = intPtr2;
		IntPtr intPtr4;
		IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(__f__AnonymousType3<<item>j__TPar, <ops>j__TPar>.NativeMethodInfoPtr__ctor_Public_Void_<item>j__TPar_<ops>j__TPar_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
		Il2CppException.RaiseExceptionIfNecessary(intPtr4);
	}

	// Token: 0x06000028 RID: 40 RVA: 0x00003294 File Offset: 0x00001494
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__f__AnonymousType3<<item>j__TPar, <ops>j__TPar>.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x06000029 RID: 41 RVA: 0x000032FC File Offset: 0x000014FC
	[CallerCount(0)]
	public unsafe override int GetHashCode()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__f__AnonymousType3<<item>j__TPar, <ops>j__TPar>.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600002A RID: 42 RVA: 0x0000334C File Offset: 0x0000154C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008012, XrefRangeEnd = 1008029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override string ToString()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__f__AnonymousType3<<item>j__TPar, <ops>j__TPar>.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x0600002B RID: 43 RVA: 0x00003398 File Offset: 0x00001598
	// Note: this type is marked as 'beforefieldinit'.
	static __f__AnonymousType3()
	{
		Il2CppClassPointerStore<__f__AnonymousType3<<item>j__TPar, <ops>j__TPar>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Parse.dll", "", "<>f__AnonymousType3`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
		{
			Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<<item>j__TPar>.NativeClassPtr)),
			Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<<ops>j__TPar>.NativeClassPtr))
		})).TypeHandle.value);
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<__f__AnonymousType3<<item>j__TPar, <ops>j__TPar>>.NativeClassPtr);
		__f__AnonymousType3<<item>j__TPar, <ops>j__TPar>.NativeFieldInfoPtr__item_i__Field = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__f__AnonymousType3<<item>j__TPar, <ops>j__TPar>>.NativeClassPtr, "<item>i__Field");
		__f__AnonymousType3<<item>j__TPar, <ops>j__TPar>.NativeFieldInfoPtr__ops_i__Field = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__f__AnonymousType3<<item>j__TPar, <ops>j__TPar>>.NativeClassPtr, "<ops>i__Field");
		__f__AnonymousType3<<item>j__TPar, <ops>j__TPar>.NativeMethodInfoPtr_get_item_Public_get_<item>j__TPar_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__f__AnonymousType3<<item>j__TPar, <ops>j__TPar>>.NativeClassPtr, 100663315);
		__f__AnonymousType3<<item>j__TPar, <ops>j__TPar>.NativeMethodInfoPtr_get_ops_Public_get_<ops>j__TPar_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__f__AnonymousType3<<item>j__TPar, <ops>j__TPar>>.NativeClassPtr, 100663316);
		__f__AnonymousType3<<item>j__TPar, <ops>j__TPar>.NativeMethodInfoPtr__ctor_Public_Void_<item>j__TPar_<ops>j__TPar_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__f__AnonymousType3<<item>j__TPar, <ops>j__TPar>>.NativeClassPtr, 100663317);
		__f__AnonymousType3<<item>j__TPar, <ops>j__TPar>.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__f__AnonymousType3<<item>j__TPar, <ops>j__TPar>>.NativeClassPtr, 100663318);
		__f__AnonymousType3<<item>j__TPar, <ops>j__TPar>.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__f__AnonymousType3<<item>j__TPar, <ops>j__TPar>>.NativeClassPtr, 100663319);
		__f__AnonymousType3<<item>j__TPar, <ops>j__TPar>.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__f__AnonymousType3<<item>j__TPar, <ops>j__TPar>>.NativeClassPtr, 100663320);
	}

	// Token: 0x0600002C RID: 44 RVA: 0x00002409 File Offset: 0x00000609
	public __f__AnonymousType3(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x1700000D RID: 13
	// (get) Token: 0x0600002D RID: 45 RVA: 0x000034B8 File Offset: 0x000016B8
	// (set) Token: 0x0600002E RID: 46 RVA: 0x000034E4 File Offset: 0x000016E4
	public unsafe <item>j__TPar _item_i__Field
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(__f__AnonymousType3<<item>j__TPar, <ops>j__TPar>.NativeFieldInfoPtr__item_i__Field);
			return IL2CPP.PointerToValueGeneric<<item>j__TPar>(intPtr, true, false);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(__f__AnonymousType3<<item>j__TPar, <ops>j__TPar>.NativeFieldInfoPtr__item_i__Field);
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

	// Token: 0x1700000E RID: 14
	// (get) Token: 0x0600002F RID: 47 RVA: 0x000035A0 File Offset: 0x000017A0
	// (set) Token: 0x06000030 RID: 48 RVA: 0x000035CC File Offset: 0x000017CC
	public unsafe <ops>j__TPar _ops_i__Field
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(__f__AnonymousType3<<item>j__TPar, <ops>j__TPar>.NativeFieldInfoPtr__ops_i__Field);
			return IL2CPP.PointerToValueGeneric<<ops>j__TPar>(intPtr, true, false);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(__f__AnonymousType3<<item>j__TPar, <ops>j__TPar>.NativeFieldInfoPtr__ops_i__Field);
			Type typeFromHandle = typeof(<ops>j__TPar);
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

	// Token: 0x04000019 RID: 25
	private static readonly IntPtr NativeFieldInfoPtr__item_i__Field;

	// Token: 0x0400001A RID: 26
	private static readonly IntPtr NativeFieldInfoPtr__ops_i__Field;

	// Token: 0x0400001B RID: 27
	private static readonly IntPtr NativeMethodInfoPtr_get_item_Public_get_<item>j__TPar_0;

	// Token: 0x0400001C RID: 28
	private static readonly IntPtr NativeMethodInfoPtr_get_ops_Public_get_<ops>j__TPar_0;

	// Token: 0x0400001D RID: 29
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_<item>j__TPar_<ops>j__TPar_0;

	// Token: 0x0400001E RID: 30
	private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

	// Token: 0x0400001F RID: 31
	private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

	// Token: 0x04000020 RID: 32
	private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
}
