using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

// Token: 0x02000008 RID: 8
[ObfuscatedName("<>f__AnonymousType6`2")]
public sealed class __f__AnonymousType6<<obj>j__TPar, <result>j__TPar> : Object
{
	// Token: 0x1700001B RID: 27
	// (get) Token: 0x06000049 RID: 73 RVA: 0x000041A0 File Offset: 0x000023A0
	public unsafe <obj>j__TPar obj
	{
		[CallerCount(55)]
		[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__f__AnonymousType6<<obj>j__TPar, <result>j__TPar>.NativeMethodInfoPtr_get_obj_Public_get_<obj>j__TPar_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<<obj>j__TPar>(intPtr, false, true);
		}
	}

	// Token: 0x1700001C RID: 28
	// (get) Token: 0x0600004A RID: 74 RVA: 0x000041F0 File Offset: 0x000023F0
	public unsafe <result>j__TPar result
	{
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__f__AnonymousType6<<obj>j__TPar, <result>j__TPar>.NativeMethodInfoPtr_get_result_Public_get_<result>j__TPar_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<<result>j__TPar>(intPtr, false, true);
		}
	}

	// Token: 0x0600004B RID: 75 RVA: 0x00004240 File Offset: 0x00002440
	[CallerCount(45)]
	[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe __f__AnonymousType6(<obj>j__TPar obj, <result>j__TPar result)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<__f__AnonymousType6<<obj>j__TPar, <result>j__TPar>>.NativeClassPtr))
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			ref IntPtr ptr2 = ref *ptr;
			IntPtr intPtr;
			if (!typeof(<obj>j__TPar).IsValueType)
			{
				<obj>j__TPar <obj>j__TPar = obj;
				intPtr = ((<obj>j__TPar is string) ? IL2CPP.ManagedStringToIl2Cpp(<obj>j__TPar as string) : IL2CPP.Il2CppObjectBaseToPtr(<obj>j__TPar as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref obj;
			}
			ptr2 = intPtr;
		}
		ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
		IntPtr intPtr2;
		if (!typeof(<result>j__TPar).IsValueType)
		{
			<result>j__TPar <result>j__TPar = result;
			intPtr2 = ((<result>j__TPar is string) ? IL2CPP.ManagedStringToIl2Cpp(<result>j__TPar as string) : IL2CPP.Il2CppObjectBaseToPtr(<result>j__TPar as Il2CppObjectBase));
		}
		else
		{
			intPtr2 = ref result;
		}
		ptr3 = intPtr2;
		IntPtr intPtr4;
		IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(__f__AnonymousType6<<obj>j__TPar, <result>j__TPar>.NativeMethodInfoPtr__ctor_Public_Void_<obj>j__TPar_<result>j__TPar_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
		Il2CppException.RaiseExceptionIfNecessary(intPtr4);
	}

	// Token: 0x0600004C RID: 76 RVA: 0x00004338 File Offset: 0x00002538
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__f__AnonymousType6<<obj>j__TPar, <result>j__TPar>.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600004D RID: 77 RVA: 0x000043A0 File Offset: 0x000025A0
	[CallerCount(0)]
	public unsafe override int GetHashCode()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__f__AnonymousType6<<obj>j__TPar, <result>j__TPar>.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600004E RID: 78 RVA: 0x000043F0 File Offset: 0x000025F0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008063, XrefRangeEnd = 1008083, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override string ToString()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__f__AnonymousType6<<obj>j__TPar, <result>j__TPar>.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x0600004F RID: 79 RVA: 0x0000443C File Offset: 0x0000263C
	// Note: this type is marked as 'beforefieldinit'.
	static __f__AnonymousType6()
	{
		Il2CppClassPointerStore<__f__AnonymousType6<<obj>j__TPar, <result>j__TPar>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Parse.dll", "", "<>f__AnonymousType6`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
		{
			Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<<obj>j__TPar>.NativeClassPtr)),
			Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<<result>j__TPar>.NativeClassPtr))
		})).TypeHandle.value);
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<__f__AnonymousType6<<obj>j__TPar, <result>j__TPar>>.NativeClassPtr);
		__f__AnonymousType6<<obj>j__TPar, <result>j__TPar>.NativeFieldInfoPtr__obj_i__Field = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__f__AnonymousType6<<obj>j__TPar, <result>j__TPar>>.NativeClassPtr, "<obj>i__Field");
		__f__AnonymousType6<<obj>j__TPar, <result>j__TPar>.NativeFieldInfoPtr__result_i__Field = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__f__AnonymousType6<<obj>j__TPar, <result>j__TPar>>.NativeClassPtr, "<result>i__Field");
		__f__AnonymousType6<<obj>j__TPar, <result>j__TPar>.NativeMethodInfoPtr_get_obj_Public_get_<obj>j__TPar_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__f__AnonymousType6<<obj>j__TPar, <result>j__TPar>>.NativeClassPtr, 100663333);
		__f__AnonymousType6<<obj>j__TPar, <result>j__TPar>.NativeMethodInfoPtr_get_result_Public_get_<result>j__TPar_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__f__AnonymousType6<<obj>j__TPar, <result>j__TPar>>.NativeClassPtr, 100663334);
		__f__AnonymousType6<<obj>j__TPar, <result>j__TPar>.NativeMethodInfoPtr__ctor_Public_Void_<obj>j__TPar_<result>j__TPar_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__f__AnonymousType6<<obj>j__TPar, <result>j__TPar>>.NativeClassPtr, 100663335);
		__f__AnonymousType6<<obj>j__TPar, <result>j__TPar>.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__f__AnonymousType6<<obj>j__TPar, <result>j__TPar>>.NativeClassPtr, 100663336);
		__f__AnonymousType6<<obj>j__TPar, <result>j__TPar>.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__f__AnonymousType6<<obj>j__TPar, <result>j__TPar>>.NativeClassPtr, 100663337);
		__f__AnonymousType6<<obj>j__TPar, <result>j__TPar>.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__f__AnonymousType6<<obj>j__TPar, <result>j__TPar>>.NativeClassPtr, 100663338);
	}

	// Token: 0x06000050 RID: 80 RVA: 0x00002409 File Offset: 0x00000609
	public __f__AnonymousType6(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000019 RID: 25
	// (get) Token: 0x06000051 RID: 81 RVA: 0x0000455C File Offset: 0x0000275C
	// (set) Token: 0x06000052 RID: 82 RVA: 0x00004588 File Offset: 0x00002788
	public unsafe <obj>j__TPar _obj_i__Field
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(__f__AnonymousType6<<obj>j__TPar, <result>j__TPar>.NativeFieldInfoPtr__obj_i__Field);
			return IL2CPP.PointerToValueGeneric<<obj>j__TPar>(intPtr, true, false);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(__f__AnonymousType6<<obj>j__TPar, <result>j__TPar>.NativeFieldInfoPtr__obj_i__Field);
			Type typeFromHandle = typeof(<obj>j__TPar);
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

	// Token: 0x1700001A RID: 26
	// (get) Token: 0x06000053 RID: 83 RVA: 0x00004644 File Offset: 0x00002844
	// (set) Token: 0x06000054 RID: 84 RVA: 0x00004670 File Offset: 0x00002870
	public unsafe <result>j__TPar _result_i__Field
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(__f__AnonymousType6<<obj>j__TPar, <result>j__TPar>.NativeFieldInfoPtr__result_i__Field);
			return IL2CPP.PointerToValueGeneric<<result>j__TPar>(intPtr, true, false);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(__f__AnonymousType6<<obj>j__TPar, <result>j__TPar>.NativeFieldInfoPtr__result_i__Field);
			Type typeFromHandle = typeof(<result>j__TPar);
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

	// Token: 0x04000031 RID: 49
	private static readonly IntPtr NativeFieldInfoPtr__obj_i__Field;

	// Token: 0x04000032 RID: 50
	private static readonly IntPtr NativeFieldInfoPtr__result_i__Field;

	// Token: 0x04000033 RID: 51
	private static readonly IntPtr NativeMethodInfoPtr_get_obj_Public_get_<obj>j__TPar_0;

	// Token: 0x04000034 RID: 52
	private static readonly IntPtr NativeMethodInfoPtr_get_result_Public_get_<result>j__TPar_0;

	// Token: 0x04000035 RID: 53
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_<obj>j__TPar_<result>j__TPar_0;

	// Token: 0x04000036 RID: 54
	private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

	// Token: 0x04000037 RID: 55
	private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

	// Token: 0x04000038 RID: 56
	private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
}
