using System;
using System.Reflection;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

// Token: 0x02000123 RID: 291
[ObfuscatedName("DOJIFNMNAPH")]
[DefaultMember("Item")]
public class ObjectPublicTBIInLHGPTUnique<T> : Object
{
	// Token: 0x0600381B RID: 14363 RVA: 0x0012D448 File Offset: 0x0012B648
	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 142553, RefRangeEnd = 142561, XrefRangeStart = 142553, XrefRangeEnd = 142553, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600381C RID: 14364 RVA: 0x0012D48C File Offset: 0x0012B68C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142561, XrefRangeEnd = 142564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe T Method_Public_T_T_PDM_0(T param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			ref IntPtr ptr2 = ref *ptr;
			IntPtr intPtr;
			if (!typeof(T).IsValueType)
			{
				T t = param_1;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref param_1;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Public_T_T_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return IL2CPP.PointerToValueGeneric<T>(intPtr2, false, true);
		}
	}

	// Token: 0x0600381D RID: 14365 RVA: 0x0012D530 File Offset: 0x0012B730
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142564, XrefRangeEnd = 142570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Private_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600381E RID: 14366 RVA: 0x0012D574 File Offset: 0x0012B774
	[CallerCount(0)]
	public unsafe T Method_Public_T_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Public_T_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
	}

	// Token: 0x0600381F RID: 14367 RVA: 0x0012D5C4 File Offset: 0x0012B7C4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142570, XrefRangeEnd = 142576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Private_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003820 RID: 14368 RVA: 0x0012D608 File Offset: 0x0012B808
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 142576, RefRangeEnd = 142577, XrefRangeStart = 142576, XrefRangeEnd = 142576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe T Method_Public_T_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Public_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
	}

	// Token: 0x06003821 RID: 14369 RVA: 0x0012D658 File Offset: 0x0012B858
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 142577, RefRangeEnd = 142578, XrefRangeStart = 142577, XrefRangeEnd = 142577, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe T Method_Public_T_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Public_T_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
	}

	// Token: 0x06003822 RID: 14370 RVA: 0x0012D6A8 File Offset: 0x0012B8A8
	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 142553, RefRangeEnd = 142561, XrefRangeStart = 142553, XrefRangeEnd = 142561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Public_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003823 RID: 14371 RVA: 0x0012D6EC File Offset: 0x0012B8EC
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 142578, RefRangeEnd = 142579, XrefRangeStart = 142578, XrefRangeEnd = 142578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe T Method_Public_T_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Public_T_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
	}

	// Token: 0x06003824 RID: 14372 RVA: 0x0012D73C File Offset: 0x0012B93C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142579, XrefRangeEnd = 142585, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Private_Void_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003825 RID: 14373 RVA: 0x0012D780 File Offset: 0x0012B980
	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 142553, RefRangeEnd = 142561, XrefRangeStart = 142553, XrefRangeEnd = 142561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Public_Void_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003826 RID: 14374 RVA: 0x0012D7C4 File Offset: 0x0012B9C4
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 142585, RefRangeEnd = 142586, XrefRangeStart = 142585, XrefRangeEnd = 142585, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_T_0(T param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			ref IntPtr ptr2 = ref *ptr;
			IntPtr intPtr;
			if (!typeof(T).IsValueType)
			{
				T t = param_1;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref param_1;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Public_Void_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}
	}

	// Token: 0x06003827 RID: 14375 RVA: 0x0012D85C File Offset: 0x0012BA5C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142586, XrefRangeEnd = 142592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Private_Void_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x17000B16 RID: 2838
	// (get) Token: 0x06003828 RID: 14376 RVA: 0x0012D8A0 File Offset: 0x0012BAA0
	// (set) Token: 0x0600382B RID: 14379 RVA: 0x0012D988 File Offset: 0x0012BB88
	public unsafe T prop_T_0
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Public_get_T_Int32_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}
		[CallerCount(0)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(T).IsValueType)
			{
				T t = value;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref value;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Public_set_Void_Int32_T_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}
	}

	// Token: 0x06003829 RID: 14377 RVA: 0x0012D900 File Offset: 0x0012BB00
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142592, XrefRangeEnd = 142598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_4()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Private_Void_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600382A RID: 14378 RVA: 0x0012D944 File Offset: 0x0012BB44
	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 142553, RefRangeEnd = 142561, XrefRangeStart = 142553, XrefRangeEnd = 142561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Public_Void_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600382C RID: 14380 RVA: 0x0012DA34 File Offset: 0x0012BC34
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142598, XrefRangeEnd = 142606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_5()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Private_Void_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600382D RID: 14381 RVA: 0x0012DA78 File Offset: 0x0012BC78
	[CallerCount(0)]
	public unsafe void Method_Public_Void_4()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Public_Void_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600382E RID: 14382 RVA: 0x0012DABC File Offset: 0x0012BCBC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142606, XrefRangeEnd = 142613, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_6()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Private_Void_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600382F RID: 14383 RVA: 0x0012DB00 File Offset: 0x0012BD00
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142613, XrefRangeEnd = 142619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_7()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Private_Void_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003830 RID: 14384 RVA: 0x0012DB44 File Offset: 0x0012BD44
	[CallerCount(0)]
	public unsafe void Method_Public_Void_T_Int32_PDM_0(T param_1, int param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			ref IntPtr ptr2 = ref *ptr;
			IntPtr intPtr;
			if (!typeof(T).IsValueType)
			{
				T t = param_1;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref param_1;
			}
			ptr2 = intPtr;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr3;
		IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Public_Void_T_Int32_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
		Il2CppException.RaiseExceptionIfNecessary(intPtr3);
	}

	// Token: 0x06003831 RID: 14385 RVA: 0x0012DBF0 File Offset: 0x0012BDF0
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 142619, RefRangeEnd = 142621, XrefRangeStart = 142619, XrefRangeEnd = 142619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_T_1(T param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			ref IntPtr ptr2 = ref *ptr;
			IntPtr intPtr;
			if (!typeof(T).IsValueType)
			{
				T t = param_1;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref param_1;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Public_Void_T_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}
	}

	// Token: 0x06003832 RID: 14386 RVA: 0x0012DC88 File Offset: 0x0012BE88
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142621, XrefRangeEnd = 142627, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_8()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Private_Void_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003833 RID: 14387 RVA: 0x0012DCCC File Offset: 0x0012BECC
	[CallerCount(2066)]
	[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ObjectPublicTBIInLHGPTUnique()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjectPublicTBIInLHGPTUnique<T>>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr__ctor_Public_Void_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003834 RID: 14388 RVA: 0x0012DD18 File Offset: 0x0012BF18
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142627, XrefRangeEnd = 142636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_9()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Private_Void_PDM_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003835 RID: 14389 RVA: 0x0012DD5C File Offset: 0x0012BF5C
	[CallerCount(0)]
	public unsafe T Method_Public_T_Int32_PDM_0(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Public_T_Int32_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}
	}

	// Token: 0x06003836 RID: 14390 RVA: 0x0012DDBC File Offset: 0x0012BFBC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142636, XrefRangeEnd = 142639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool Method_Public_Boolean_T_PDM_0(T param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			ref IntPtr ptr2 = ref *ptr;
			IntPtr intPtr;
			if (!typeof(T).IsValueType)
			{
				T t = param_1;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref param_1;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Public_Boolean_T_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}
	}

	// Token: 0x06003837 RID: 14391 RVA: 0x0012DE64 File Offset: 0x0012C064
	[CallerCount(0)]
	public unsafe void Method_Public_Void_5()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Public_Void_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003838 RID: 14392 RVA: 0x0012DEA8 File Offset: 0x0012C0A8
	[CallerCount(0)]
	public unsafe void Method_Public_Void_6()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Public_Void_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003839 RID: 14393 RVA: 0x0012DEEC File Offset: 0x0012C0EC
	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 142553, RefRangeEnd = 142561, XrefRangeStart = 142553, XrefRangeEnd = 142561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_7()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Public_Void_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600383A RID: 14394 RVA: 0x0012DF30 File Offset: 0x0012C130
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142639, XrefRangeEnd = 142645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_10()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Private_Void_PDM_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600383B RID: 14395 RVA: 0x0012DF74 File Offset: 0x0012C174
	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 142553, RefRangeEnd = 142561, XrefRangeStart = 142553, XrefRangeEnd = 142561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_8()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Public_Void_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600383C RID: 14396 RVA: 0x0012DFB8 File Offset: 0x0012C1B8
	// Note: this type is marked as 'beforefieldinit'.
	static ObjectPublicTBIInLHGPTUnique()
	{
		Il2CppClassPointerStore<ObjectPublicTBIInLHGPTUnique<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "DOJIFNMNAPH"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectPublicTBIInLHGPTUnique<T>>.NativeClassPtr);
		ObjectPublicTBIInLHGPTUnique<T>.NativeFieldInfoPtr_field_Public_Il2CppArrayBase_1_T_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPublicTBIInLHGPTUnique<T>>.NativeClassPtr, "BIIANEPOGPP");
		ObjectPublicTBIInLHGPTUnique<T>.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPublicTBIInLHGPTUnique<T>>.NativeClassPtr, "LHBICIBFBDB");
		ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicTBIInLHGPTUnique<T>>.NativeClassPtr, 100672243);
		ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Public_T_T_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicTBIInLHGPTUnique<T>>.NativeClassPtr, 100672244);
		ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Private_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicTBIInLHGPTUnique<T>>.NativeClassPtr, 100672245);
		ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Public_T_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicTBIInLHGPTUnique<T>>.NativeClassPtr, 100672246);
		ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Private_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicTBIInLHGPTUnique<T>>.NativeClassPtr, 100672247);
		ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Public_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicTBIInLHGPTUnique<T>>.NativeClassPtr, 100672248);
		ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Public_T_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicTBIInLHGPTUnique<T>>.NativeClassPtr, 100672249);
		ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Public_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicTBIInLHGPTUnique<T>>.NativeClassPtr, 100672250);
		ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Public_T_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicTBIInLHGPTUnique<T>>.NativeClassPtr, 100672251);
		ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Private_Void_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicTBIInLHGPTUnique<T>>.NativeClassPtr, 100672252);
		ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Public_Void_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicTBIInLHGPTUnique<T>>.NativeClassPtr, 100672253);
		ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Public_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicTBIInLHGPTUnique<T>>.NativeClassPtr, 100672254);
		ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Private_Void_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicTBIInLHGPTUnique<T>>.NativeClassPtr, 100672255);
		ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Public_get_T_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicTBIInLHGPTUnique<T>>.NativeClassPtr, 100672256);
		ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Private_Void_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicTBIInLHGPTUnique<T>>.NativeClassPtr, 100672257);
		ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Public_Void_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicTBIInLHGPTUnique<T>>.NativeClassPtr, 100672258);
		ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Public_set_Void_Int32_T_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicTBIInLHGPTUnique<T>>.NativeClassPtr, 100672259);
		ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Private_Void_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicTBIInLHGPTUnique<T>>.NativeClassPtr, 100672260);
		ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Public_Void_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicTBIInLHGPTUnique<T>>.NativeClassPtr, 100672261);
		ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Private_Void_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicTBIInLHGPTUnique<T>>.NativeClassPtr, 100672262);
		ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Private_Void_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicTBIInLHGPTUnique<T>>.NativeClassPtr, 100672263);
		ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Public_Void_T_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicTBIInLHGPTUnique<T>>.NativeClassPtr, 100672264);
		ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Public_Void_T_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicTBIInLHGPTUnique<T>>.NativeClassPtr, 100672265);
		ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Private_Void_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicTBIInLHGPTUnique<T>>.NativeClassPtr, 100672266);
		ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr__ctor_Public_Void_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicTBIInLHGPTUnique<T>>.NativeClassPtr, 100672267);
		ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Private_Void_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicTBIInLHGPTUnique<T>>.NativeClassPtr, 100672268);
		ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Public_T_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicTBIInLHGPTUnique<T>>.NativeClassPtr, 100672269);
		ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Public_Boolean_T_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicTBIInLHGPTUnique<T>>.NativeClassPtr, 100672270);
		ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Public_Void_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicTBIInLHGPTUnique<T>>.NativeClassPtr, 100672271);
		ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Public_Void_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicTBIInLHGPTUnique<T>>.NativeClassPtr, 100672272);
		ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Public_Void_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicTBIInLHGPTUnique<T>>.NativeClassPtr, 100672273);
		ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Private_Void_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicTBIInLHGPTUnique<T>>.NativeClassPtr, 100672274);
		ObjectPublicTBIInLHGPTUnique<T>.NativeMethodInfoPtr_Method_Public_Void_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicTBIInLHGPTUnique<T>>.NativeClassPtr, 100672275);
	}

	// Token: 0x0600383D RID: 14397 RVA: 0x00003C40 File Offset: 0x00001E40
	public ObjectPublicTBIInLHGPTUnique(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000B14 RID: 2836
	// (get) Token: 0x0600383E RID: 14398 RVA: 0x0012E2E0 File Offset: 0x0012C4E0
	// (set) Token: 0x0600383F RID: 14399 RVA: 0x0012E309 File Offset: 0x0012C509
	public unsafe Il2CppArrayBase<T> field_Public_Il2CppArrayBase_1_T_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicTBIInLHGPTUnique<T>.NativeFieldInfoPtr_field_Public_Il2CppArrayBase_1_T_0);
			return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicTBIInLHGPTUnique<T>.NativeFieldInfoPtr_field_Public_Il2CppArrayBase_1_T_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000B15 RID: 2837
	// (get) Token: 0x06003840 RID: 14400 RVA: 0x0012E330 File Offset: 0x0012C530
	// (set) Token: 0x06003841 RID: 14401 RVA: 0x0012E358 File Offset: 0x0012C558
	public unsafe int field_Public_Int32_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicTBIInLHGPTUnique<T>.NativeFieldInfoPtr_field_Public_Int32_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicTBIInLHGPTUnique<T>.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
		}
	}

	// Token: 0x04002D8D RID: 11661
	private static readonly IntPtr NativeFieldInfoPtr_field_Public_Il2CppArrayBase_1_T_0;

	// Token: 0x04002D8E RID: 11662
	private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

	// Token: 0x04002D8F RID: 11663
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_0;

	// Token: 0x04002D90 RID: 11664
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_T_T_PDM_0;

	// Token: 0x04002D91 RID: 11665
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_0;

	// Token: 0x04002D92 RID: 11666
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_T_PDM_0;

	// Token: 0x04002D93 RID: 11667
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_1;

	// Token: 0x04002D94 RID: 11668
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_T_0;

	// Token: 0x04002D95 RID: 11669
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_T_1;

	// Token: 0x04002D96 RID: 11670
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_1;

	// Token: 0x04002D97 RID: 11671
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_T_2;

	// Token: 0x04002D98 RID: 11672
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_2;

	// Token: 0x04002D99 RID: 11673
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_2;

	// Token: 0x04002D9A RID: 11674
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_T_0;

	// Token: 0x04002D9B RID: 11675
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_3;

	// Token: 0x04002D9C RID: 11676
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_get_T_Int32_PDM_0;

	// Token: 0x04002D9D RID: 11677
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_4;

	// Token: 0x04002D9E RID: 11678
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_3;

	// Token: 0x04002D9F RID: 11679
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_set_Void_Int32_T_PDM_0;

	// Token: 0x04002DA0 RID: 11680
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_5;

	// Token: 0x04002DA1 RID: 11681
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_4;

	// Token: 0x04002DA2 RID: 11682
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_6;

	// Token: 0x04002DA3 RID: 11683
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_7;

	// Token: 0x04002DA4 RID: 11684
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_T_Int32_PDM_0;

	// Token: 0x04002DA5 RID: 11685
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_T_1;

	// Token: 0x04002DA6 RID: 11686
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_8;

	// Token: 0x04002DA7 RID: 11687
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_9;

	// Token: 0x04002DA8 RID: 11688
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_9;

	// Token: 0x04002DA9 RID: 11689
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_T_Int32_PDM_0;

	// Token: 0x04002DAA RID: 11690
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_T_PDM_0;

	// Token: 0x04002DAB RID: 11691
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_5;

	// Token: 0x04002DAC RID: 11692
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_6;

	// Token: 0x04002DAD RID: 11693
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_7;

	// Token: 0x04002DAE RID: 11694
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_10;

	// Token: 0x04002DAF RID: 11695
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_8;
}
