using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

// Token: 0x02000002 RID: 2
[ObfuscatedName("<>f__AnonymousType0`2")]
public sealed class __f__AnonymousType0<<constructor>j__TPar, <parameters>j__TPar> : Object
{
	// Token: 0x17000003 RID: 3
	// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
	public unsafe <constructor>j__TPar constructor
	{
		[CallerCount(55)]
		[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__f__AnonymousType0<<constructor>j__TPar, <parameters>j__TPar>.NativeMethodInfoPtr_get_constructor_Public_get_<constructor>j__TPar_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<<constructor>j__TPar>(intPtr, false, true);
		}
	}

	// Token: 0x17000004 RID: 4
	// (get) Token: 0x06000002 RID: 2 RVA: 0x000020A0 File Offset: 0x000002A0
	public unsafe <parameters>j__TPar parameters
	{
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__f__AnonymousType0<<constructor>j__TPar, <parameters>j__TPar>.NativeMethodInfoPtr_get_parameters_Public_get_<parameters>j__TPar_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<<parameters>j__TPar>(intPtr, false, true);
		}
	}

	// Token: 0x06000003 RID: 3 RVA: 0x000020F0 File Offset: 0x000002F0
	[CallerCount(45)]
	[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe __f__AnonymousType0(<constructor>j__TPar constructor, <parameters>j__TPar parameters)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<__f__AnonymousType0<<constructor>j__TPar, <parameters>j__TPar>>.NativeClassPtr))
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			ref IntPtr ptr2 = ref *ptr;
			IntPtr intPtr;
			if (!typeof(<constructor>j__TPar).IsValueType)
			{
				<constructor>j__TPar <constructor>j__TPar = constructor;
				intPtr = ((<constructor>j__TPar is string) ? IL2CPP.ManagedStringToIl2Cpp(<constructor>j__TPar as string) : IL2CPP.Il2CppObjectBaseToPtr(<constructor>j__TPar as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref constructor;
			}
			ptr2 = intPtr;
		}
		ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
		IntPtr intPtr2;
		if (!typeof(<parameters>j__TPar).IsValueType)
		{
			<parameters>j__TPar <parameters>j__TPar = parameters;
			intPtr2 = ((<parameters>j__TPar is string) ? IL2CPP.ManagedStringToIl2Cpp(<parameters>j__TPar as string) : IL2CPP.Il2CppObjectBaseToPtr(<parameters>j__TPar as Il2CppObjectBase));
		}
		else
		{
			intPtr2 = ref parameters;
		}
		ptr3 = intPtr2;
		IntPtr intPtr4;
		IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(__f__AnonymousType0<<constructor>j__TPar, <parameters>j__TPar>.NativeMethodInfoPtr__ctor_Public_Void_<constructor>j__TPar_<parameters>j__TPar_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
		Il2CppException.RaiseExceptionIfNecessary(intPtr4);
	}

	// Token: 0x06000004 RID: 4 RVA: 0x000021E8 File Offset: 0x000003E8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1007958, XrefRangeEnd = 1007960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override bool Equals(Object value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__f__AnonymousType0<<constructor>j__TPar, <parameters>j__TPar>.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x06000005 RID: 5 RVA: 0x00002250 File Offset: 0x00000450
	[CallerCount(0)]
	public unsafe override int GetHashCode()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__f__AnonymousType0<<constructor>j__TPar, <parameters>j__TPar>.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06000006 RID: 6 RVA: 0x000022A0 File Offset: 0x000004A0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1007960, XrefRangeEnd = 1007977, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override string ToString()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__f__AnonymousType0<<constructor>j__TPar, <parameters>j__TPar>.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x06000007 RID: 7 RVA: 0x000022EC File Offset: 0x000004EC
	// Note: this type is marked as 'beforefieldinit'.
	static __f__AnonymousType0()
	{
		Il2CppClassPointerStore<__f__AnonymousType0<<constructor>j__TPar, <parameters>j__TPar>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Parse.dll", "", "<>f__AnonymousType0`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
		{
			Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<<constructor>j__TPar>.NativeClassPtr)),
			Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<<parameters>j__TPar>.NativeClassPtr))
		})).TypeHandle.value);
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<__f__AnonymousType0<<constructor>j__TPar, <parameters>j__TPar>>.NativeClassPtr);
		__f__AnonymousType0<<constructor>j__TPar, <parameters>j__TPar>.NativeFieldInfoPtr__constructor_i__Field = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__f__AnonymousType0<<constructor>j__TPar, <parameters>j__TPar>>.NativeClassPtr, "<constructor>i__Field");
		__f__AnonymousType0<<constructor>j__TPar, <parameters>j__TPar>.NativeFieldInfoPtr__parameters_i__Field = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__f__AnonymousType0<<constructor>j__TPar, <parameters>j__TPar>>.NativeClassPtr, "<parameters>i__Field");
		__f__AnonymousType0<<constructor>j__TPar, <parameters>j__TPar>.NativeMethodInfoPtr_get_constructor_Public_get_<constructor>j__TPar_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__f__AnonymousType0<<constructor>j__TPar, <parameters>j__TPar>>.NativeClassPtr, 100663297);
		__f__AnonymousType0<<constructor>j__TPar, <parameters>j__TPar>.NativeMethodInfoPtr_get_parameters_Public_get_<parameters>j__TPar_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__f__AnonymousType0<<constructor>j__TPar, <parameters>j__TPar>>.NativeClassPtr, 100663298);
		__f__AnonymousType0<<constructor>j__TPar, <parameters>j__TPar>.NativeMethodInfoPtr__ctor_Public_Void_<constructor>j__TPar_<parameters>j__TPar_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__f__AnonymousType0<<constructor>j__TPar, <parameters>j__TPar>>.NativeClassPtr, 100663299);
		__f__AnonymousType0<<constructor>j__TPar, <parameters>j__TPar>.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__f__AnonymousType0<<constructor>j__TPar, <parameters>j__TPar>>.NativeClassPtr, 100663300);
		__f__AnonymousType0<<constructor>j__TPar, <parameters>j__TPar>.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__f__AnonymousType0<<constructor>j__TPar, <parameters>j__TPar>>.NativeClassPtr, 100663301);
		__f__AnonymousType0<<constructor>j__TPar, <parameters>j__TPar>.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__f__AnonymousType0<<constructor>j__TPar, <parameters>j__TPar>>.NativeClassPtr, 100663302);
	}

	// Token: 0x06000008 RID: 8 RVA: 0x00002409 File Offset: 0x00000609
	public __f__AnonymousType0(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000001 RID: 1
	// (get) Token: 0x06000009 RID: 9 RVA: 0x00002414 File Offset: 0x00000614
	// (set) Token: 0x0600000A RID: 10 RVA: 0x00002440 File Offset: 0x00000640
	public unsafe <constructor>j__TPar _constructor_i__Field
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(__f__AnonymousType0<<constructor>j__TPar, <parameters>j__TPar>.NativeFieldInfoPtr__constructor_i__Field);
			return IL2CPP.PointerToValueGeneric<<constructor>j__TPar>(intPtr, true, false);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(__f__AnonymousType0<<constructor>j__TPar, <parameters>j__TPar>.NativeFieldInfoPtr__constructor_i__Field);
			Type typeFromHandle = typeof(<constructor>j__TPar);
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

	// Token: 0x17000002 RID: 2
	// (get) Token: 0x0600000B RID: 11 RVA: 0x000024FC File Offset: 0x000006FC
	// (set) Token: 0x0600000C RID: 12 RVA: 0x00002528 File Offset: 0x00000728
	public unsafe <parameters>j__TPar _parameters_i__Field
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(__f__AnonymousType0<<constructor>j__TPar, <parameters>j__TPar>.NativeFieldInfoPtr__parameters_i__Field);
			return IL2CPP.PointerToValueGeneric<<parameters>j__TPar>(intPtr, true, false);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(__f__AnonymousType0<<constructor>j__TPar, <parameters>j__TPar>.NativeFieldInfoPtr__parameters_i__Field);
			Type typeFromHandle = typeof(<parameters>j__TPar);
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

	// Token: 0x04000001 RID: 1
	private static readonly IntPtr NativeFieldInfoPtr__constructor_i__Field;

	// Token: 0x04000002 RID: 2
	private static readonly IntPtr NativeFieldInfoPtr__parameters_i__Field;

	// Token: 0x04000003 RID: 3
	private static readonly IntPtr NativeMethodInfoPtr_get_constructor_Public_get_<constructor>j__TPar_0;

	// Token: 0x04000004 RID: 4
	private static readonly IntPtr NativeMethodInfoPtr_get_parameters_Public_get_<parameters>j__TPar_0;

	// Token: 0x04000005 RID: 5
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_<constructor>j__TPar_<parameters>j__TPar_0;

	// Token: 0x04000006 RID: 6
	private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

	// Token: 0x04000007 RID: 7
	private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

	// Token: 0x04000008 RID: 8
	private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
}
