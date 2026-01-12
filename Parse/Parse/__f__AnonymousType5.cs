using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

// Token: 0x02000007 RID: 7
[ObfuscatedName("<>f__AnonymousType5`2")]
public sealed class __f__AnonymousType5<<ClassName>j__TPar, <FindTask>j__TPar> : Object
{
	// Token: 0x17000017 RID: 23
	// (get) Token: 0x0600003D RID: 61 RVA: 0x00003C14 File Offset: 0x00001E14
	public unsafe <ClassName>j__TPar ClassName
	{
		[CallerCount(55)]
		[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__f__AnonymousType5<<ClassName>j__TPar, <FindTask>j__TPar>.NativeMethodInfoPtr_get_ClassName_Public_get_<ClassName>j__TPar_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<<ClassName>j__TPar>(intPtr, false, true);
		}
	}

	// Token: 0x17000018 RID: 24
	// (get) Token: 0x0600003E RID: 62 RVA: 0x00003C64 File Offset: 0x00001E64
	public unsafe <FindTask>j__TPar FindTask
	{
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__f__AnonymousType5<<ClassName>j__TPar, <FindTask>j__TPar>.NativeMethodInfoPtr_get_FindTask_Public_get_<FindTask>j__TPar_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<<FindTask>j__TPar>(intPtr, false, true);
		}
	}

	// Token: 0x0600003F RID: 63 RVA: 0x00003CB4 File Offset: 0x00001EB4
	[CallerCount(45)]
	[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe __f__AnonymousType5(<ClassName>j__TPar ClassName, <FindTask>j__TPar FindTask)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<__f__AnonymousType5<<ClassName>j__TPar, <FindTask>j__TPar>>.NativeClassPtr))
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			ref IntPtr ptr2 = ref *ptr;
			IntPtr intPtr;
			if (!typeof(<ClassName>j__TPar).IsValueType)
			{
				<ClassName>j__TPar <ClassName>j__TPar = ClassName;
				intPtr = ((<ClassName>j__TPar is string) ? IL2CPP.ManagedStringToIl2Cpp(<ClassName>j__TPar as string) : IL2CPP.Il2CppObjectBaseToPtr(<ClassName>j__TPar as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref ClassName;
			}
			ptr2 = intPtr;
		}
		ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
		IntPtr intPtr2;
		if (!typeof(<FindTask>j__TPar).IsValueType)
		{
			<FindTask>j__TPar <FindTask>j__TPar = FindTask;
			intPtr2 = ((<FindTask>j__TPar is string) ? IL2CPP.ManagedStringToIl2Cpp(<FindTask>j__TPar as string) : IL2CPP.Il2CppObjectBaseToPtr(<FindTask>j__TPar as Il2CppObjectBase));
		}
		else
		{
			intPtr2 = ref FindTask;
		}
		ptr3 = intPtr2;
		IntPtr intPtr4;
		IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(__f__AnonymousType5<<ClassName>j__TPar, <FindTask>j__TPar>.NativeMethodInfoPtr__ctor_Public_Void_<ClassName>j__TPar_<FindTask>j__TPar_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
		Il2CppException.RaiseExceptionIfNecessary(intPtr4);
	}

	// Token: 0x06000040 RID: 64 RVA: 0x00003DAC File Offset: 0x00001FAC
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__f__AnonymousType5<<ClassName>j__TPar, <FindTask>j__TPar>.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x06000041 RID: 65 RVA: 0x00003E14 File Offset: 0x00002014
	[CallerCount(0)]
	public unsafe override int GetHashCode()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__f__AnonymousType5<<ClassName>j__TPar, <FindTask>j__TPar>.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06000042 RID: 66 RVA: 0x00003E64 File Offset: 0x00002064
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008046, XrefRangeEnd = 1008063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override string ToString()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__f__AnonymousType5<<ClassName>j__TPar, <FindTask>j__TPar>.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x06000043 RID: 67 RVA: 0x00003EB0 File Offset: 0x000020B0
	// Note: this type is marked as 'beforefieldinit'.
	static __f__AnonymousType5()
	{
		Il2CppClassPointerStore<__f__AnonymousType5<<ClassName>j__TPar, <FindTask>j__TPar>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Parse.dll", "", "<>f__AnonymousType5`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
		{
			Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<<ClassName>j__TPar>.NativeClassPtr)),
			Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<<FindTask>j__TPar>.NativeClassPtr))
		})).TypeHandle.value);
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<__f__AnonymousType5<<ClassName>j__TPar, <FindTask>j__TPar>>.NativeClassPtr);
		__f__AnonymousType5<<ClassName>j__TPar, <FindTask>j__TPar>.NativeFieldInfoPtr__ClassName_i__Field = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__f__AnonymousType5<<ClassName>j__TPar, <FindTask>j__TPar>>.NativeClassPtr, "<ClassName>i__Field");
		__f__AnonymousType5<<ClassName>j__TPar, <FindTask>j__TPar>.NativeFieldInfoPtr__FindTask_i__Field = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__f__AnonymousType5<<ClassName>j__TPar, <FindTask>j__TPar>>.NativeClassPtr, "<FindTask>i__Field");
		__f__AnonymousType5<<ClassName>j__TPar, <FindTask>j__TPar>.NativeMethodInfoPtr_get_ClassName_Public_get_<ClassName>j__TPar_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__f__AnonymousType5<<ClassName>j__TPar, <FindTask>j__TPar>>.NativeClassPtr, 100663327);
		__f__AnonymousType5<<ClassName>j__TPar, <FindTask>j__TPar>.NativeMethodInfoPtr_get_FindTask_Public_get_<FindTask>j__TPar_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__f__AnonymousType5<<ClassName>j__TPar, <FindTask>j__TPar>>.NativeClassPtr, 100663328);
		__f__AnonymousType5<<ClassName>j__TPar, <FindTask>j__TPar>.NativeMethodInfoPtr__ctor_Public_Void_<ClassName>j__TPar_<FindTask>j__TPar_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__f__AnonymousType5<<ClassName>j__TPar, <FindTask>j__TPar>>.NativeClassPtr, 100663329);
		__f__AnonymousType5<<ClassName>j__TPar, <FindTask>j__TPar>.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__f__AnonymousType5<<ClassName>j__TPar, <FindTask>j__TPar>>.NativeClassPtr, 100663330);
		__f__AnonymousType5<<ClassName>j__TPar, <FindTask>j__TPar>.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__f__AnonymousType5<<ClassName>j__TPar, <FindTask>j__TPar>>.NativeClassPtr, 100663331);
		__f__AnonymousType5<<ClassName>j__TPar, <FindTask>j__TPar>.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__f__AnonymousType5<<ClassName>j__TPar, <FindTask>j__TPar>>.NativeClassPtr, 100663332);
	}

	// Token: 0x06000044 RID: 68 RVA: 0x00002409 File Offset: 0x00000609
	public __f__AnonymousType5(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000015 RID: 21
	// (get) Token: 0x06000045 RID: 69 RVA: 0x00003FD0 File Offset: 0x000021D0
	// (set) Token: 0x06000046 RID: 70 RVA: 0x00003FFC File Offset: 0x000021FC
	public unsafe <ClassName>j__TPar _ClassName_i__Field
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(__f__AnonymousType5<<ClassName>j__TPar, <FindTask>j__TPar>.NativeFieldInfoPtr__ClassName_i__Field);
			return IL2CPP.PointerToValueGeneric<<ClassName>j__TPar>(intPtr, true, false);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(__f__AnonymousType5<<ClassName>j__TPar, <FindTask>j__TPar>.NativeFieldInfoPtr__ClassName_i__Field);
			Type typeFromHandle = typeof(<ClassName>j__TPar);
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

	// Token: 0x17000016 RID: 22
	// (get) Token: 0x06000047 RID: 71 RVA: 0x000040B8 File Offset: 0x000022B8
	// (set) Token: 0x06000048 RID: 72 RVA: 0x000040E4 File Offset: 0x000022E4
	public unsafe <FindTask>j__TPar _FindTask_i__Field
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(__f__AnonymousType5<<ClassName>j__TPar, <FindTask>j__TPar>.NativeFieldInfoPtr__FindTask_i__Field);
			return IL2CPP.PointerToValueGeneric<<FindTask>j__TPar>(intPtr, true, false);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(__f__AnonymousType5<<ClassName>j__TPar, <FindTask>j__TPar>.NativeFieldInfoPtr__FindTask_i__Field);
			Type typeFromHandle = typeof(<FindTask>j__TPar);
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

	// Token: 0x04000029 RID: 41
	private static readonly IntPtr NativeFieldInfoPtr__ClassName_i__Field;

	// Token: 0x0400002A RID: 42
	private static readonly IntPtr NativeFieldInfoPtr__FindTask_i__Field;

	// Token: 0x0400002B RID: 43
	private static readonly IntPtr NativeMethodInfoPtr_get_ClassName_Public_get_<ClassName>j__TPar_0;

	// Token: 0x0400002C RID: 44
	private static readonly IntPtr NativeMethodInfoPtr_get_FindTask_Public_get_<FindTask>j__TPar_0;

	// Token: 0x0400002D RID: 45
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_<ClassName>j__TPar_<FindTask>j__TPar_0;

	// Token: 0x0400002E RID: 46
	private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

	// Token: 0x0400002F RID: 47
	private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

	// Token: 0x04000030 RID: 48
	private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
}
