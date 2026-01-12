using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;

// Token: 0x02000096 RID: 150
[ObfuscatedName("NJKPCOCPIFA")]
public class Object1PublicInBBJNInEFStHHInBEDLUnique : ObjectPublicICloneableObALInMDENInBPSiMHInUnique
{
	// Token: 0x06001B88 RID: 7048 RVA: 0x0009D8F8 File Offset: 0x0009BAF8
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 72263, RefRangeEnd = 72264, XrefRangeStart = 72263, XrefRangeEnd = 72263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public new unsafe virtual void Method_Public_Virtual_New_Void_Int32_0(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06001B89 RID: 7049 RVA: 0x0009D958 File Offset: 0x0009BB58
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 72264, RefRangeEnd = 72267, XrefRangeStart = 72264, XrefRangeEnd = 72264, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public new unsafe virtual int Method_Public_Virtual_New_Int32_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_Method_Public_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x170004C7 RID: 1223
	// (get) Token: 0x06001B8A RID: 7050 RVA: 0x0009D9B4 File Offset: 0x0009BBB4
	// (set) Token: 0x06001B94 RID: 7060 RVA: 0x0009DD24 File Offset: 0x0009BF24
	public new unsafe virtual int prop_Int32_0
	{
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 72264, RefRangeEnd = 72267, XrefRangeStart = 72264, XrefRangeEnd = 72267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_Method_Public_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 72263, RefRangeEnd = 72264, XrefRangeStart = 72263, XrefRangeEnd = 72264, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_Method_Public_Virtual_New_set_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x06001B8B RID: 7051 RVA: 0x0009DA10 File Offset: 0x0009BC10
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 72267, XrefRangeEnd = 72269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void Method_Public_Virtual_Void_byref_Int64_BinaryWriter_0(ref long param_1, BinaryWriter param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = &param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_Method_Public_Virtual_Void_byref_Int64_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06001B8C RID: 7052 RVA: 0x0009DA88 File Offset: 0x0009BC88
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 72269, XrefRangeEnd = 72326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string Method_Public_String_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_Method_Public_String_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x06001B8D RID: 7053 RVA: 0x0009DAD4 File Offset: 0x0009BCD4
	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 72326, RefRangeEnd = 72331, XrefRangeStart = 72326, XrefRangeEnd = 72326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public new unsafe int Method_Public_Int32_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_Method_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06001B8E RID: 7054 RVA: 0x0009DB24 File Offset: 0x0009BD24
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 72331, XrefRangeEnd = 72383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string Method_Public_String_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_Method_Public_String_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x170004C9 RID: 1225
	// (get) Token: 0x06001B8F RID: 7055 RVA: 0x0009DB70 File Offset: 0x0009BD70
	public unsafe string prop_String_0
	{
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 72441, RefRangeEnd = 72445, XrefRangeStart = 72383, XrefRangeEnd = 72441, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_Method_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
	}

	// Token: 0x06001B90 RID: 7056 RVA: 0x0009DBBC File Offset: 0x0009BDBC
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 72264, RefRangeEnd = 72267, XrefRangeStart = 72264, XrefRangeEnd = 72267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public new unsafe virtual int Method_Public_Virtual_New_Int32_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_Method_Public_Virtual_New_Int32_1), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06001B91 RID: 7057 RVA: 0x0009DC18 File Offset: 0x0009BE18
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 72453, RefRangeEnd = 72454, XrefRangeStart = 72445, XrefRangeEnd = 72453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override string ToString()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x06001B92 RID: 7058 RVA: 0x0009DC70 File Offset: 0x0009BE70
	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 72326, RefRangeEnd = 72331, XrefRangeStart = 72326, XrefRangeEnd = 72331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int Method_Public_Int32_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_Method_Public_Int32_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06001B93 RID: 7059 RVA: 0x0009DCC0 File Offset: 0x0009BEC0
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 72455, RefRangeEnd = 72457, XrefRangeStart = 72454, XrefRangeEnd = 72455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Object1PublicInBBJNInEFStHHInBEDLUnique(BinaryReader param_1)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Object1PublicInBBJNInEFStHHInBEDLUnique>.NativeClassPtr))
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06001B95 RID: 7061 RVA: 0x0009DD84 File Offset: 0x0009BF84
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 72264, RefRangeEnd = 72267, XrefRangeStart = 72264, XrefRangeEnd = 72267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public new unsafe virtual int Method_Public_Virtual_New_Int32_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_Method_Public_Virtual_New_Int32_2), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06001B96 RID: 7062 RVA: 0x0009DDE0 File Offset: 0x0009BFE0
	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 72458, RefRangeEnd = 72466, XrefRangeStart = 72457, XrefRangeEnd = 72458, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Object1PublicInBBJNInEFStHHInBEDLUnique(long param_1, int param_2, EnumPublicSealedvaNoKeNoCoPaChPiSyEoUnique param_3, int param_4, int param_5)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Object1PublicInBBJNInEFStHHInBEDLUnique>.NativeClassPtr))
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr__ctor_Public_Void_Int64_Int32_EnumPublicSealedvaNoKeNoCoPaChPiSyEoUnique_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06001B97 RID: 7063 RVA: 0x0009DE8C File Offset: 0x0009C08C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 72466, RefRangeEnd = 72467, XrefRangeStart = 72466, XrefRangeEnd = 72466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Int32_0(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_Method_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06001B98 RID: 7064 RVA: 0x0009DEE0 File Offset: 0x0009C0E0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 72467, XrefRangeEnd = 72468, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override int Method_Public_Virtual_Int32_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_Method_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06001B99 RID: 7065 RVA: 0x0009DF3C File Offset: 0x0009C13C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 72468, XrefRangeEnd = 72521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string Method_Public_String_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_Method_Public_String_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x06001B9A RID: 7066 RVA: 0x0009DF88 File Offset: 0x0009C188
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 72263, RefRangeEnd = 72264, XrefRangeStart = 72263, XrefRangeEnd = 72264, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public new unsafe virtual void Method_Public_Virtual_New_Void_Int32_1(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_Int32_1), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06001B9B RID: 7067 RVA: 0x0009DFE8 File Offset: 0x0009C1E8
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 72263, RefRangeEnd = 72264, XrefRangeStart = 72263, XrefRangeEnd = 72264, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void Method_Public_Virtual_New_Void_Int32_2(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_Int32_2), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06001B9C RID: 7068 RVA: 0x0009E048 File Offset: 0x0009C248
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 72466, RefRangeEnd = 72467, XrefRangeStart = 72466, XrefRangeEnd = 72467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Int32_1(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_Method_Public_Void_Int32_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06001B9D RID: 7069 RVA: 0x0009E09C File Offset: 0x0009C29C
	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 72326, RefRangeEnd = 72331, XrefRangeStart = 72326, XrefRangeEnd = 72331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int Method_Public_Int32_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_Method_Public_Int32_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06001B9E RID: 7070 RVA: 0x0009E0EC File Offset: 0x0009C2EC
	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 72326, RefRangeEnd = 72331, XrefRangeStart = 72326, XrefRangeEnd = 72331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int Method_Public_Int32_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_Method_Public_Int32_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x170004C8 RID: 1224
	// (get) Token: 0x06001B9F RID: 7071 RVA: 0x0009E13C File Offset: 0x0009C33C
	// (set) Token: 0x06001BA0 RID: 7072 RVA: 0x0009E18C File Offset: 0x0009C38C
	public new unsafe int prop_Int32_1
	{
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 72326, RefRangeEnd = 72331, XrefRangeStart = 72326, XrefRangeEnd = 72331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_Method_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 72466, RefRangeEnd = 72467, XrefRangeStart = 72466, XrefRangeEnd = 72467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_Method_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x06001BA1 RID: 7073 RVA: 0x0009E1E0 File Offset: 0x0009C3E0
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 72264, RefRangeEnd = 72267, XrefRangeStart = 72264, XrefRangeEnd = 72267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual int Method_Public_Virtual_New_Int32_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_Method_Public_Virtual_New_Int32_3), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06001BA2 RID: 7074 RVA: 0x0009E23C File Offset: 0x0009C43C
	// Note: this type is marked as 'beforefieldinit'.
	static Object1PublicInBBJNInEFStHHInBEDLUnique()
	{
		Il2CppClassPointerStore<Object1PublicInBBJNInEFStHHInBEDLUnique>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "NJKPCOCPIFA");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Object1PublicInBBJNInEFStHHInBEDLUnique>.NativeClassPtr);
		Object1PublicInBBJNInEFStHHInBEDLUnique.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Object1PublicInBBJNInEFStHHInBEDLUnique>.NativeClassPtr, "BBHDJDMOBLF");
		Object1PublicInBBJNInEFStHHInBEDLUnique.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Object1PublicInBBJNInEFStHHInBEDLUnique>.NativeClassPtr, "JNIEKBDGFHN");
		Object1PublicInBBJNInEFStHHInBEDLUnique.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Object1PublicInBBJNInEFStHHInBEDLUnique>.NativeClassPtr, "EFJHPCNDHIF");
		Object1PublicInBBJNInEFStHHInBEDLUnique.NativeFieldInfoPtr_field_Public_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Object1PublicInBBJNInEFStHHInBEDLUnique>.NativeClassPtr, "HHHMHDLGBGC");
		Object1PublicInBBJNInEFStHHInBEDLUnique.NativeFieldInfoPtr_field_Public_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Object1PublicInBBJNInEFStHHInBEDLUnique>.NativeClassPtr, "BELKMNKKAMM");
		Object1PublicInBBJNInEFStHHInBEDLUnique.NativeFieldInfoPtr_field_Private_Static_Il2CppStringArray_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Object1PublicInBBJNInEFStHHInBEDLUnique>.NativeClassPtr, "DLDFKBLOJDA");
		Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicInBBJNInEFStHHInBEDLUnique>.NativeClassPtr, 100667995);
		Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_Method_Public_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicInBBJNInEFStHHInBEDLUnique>.NativeClassPtr, 100667996);
		Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_Method_Public_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicInBBJNInEFStHHInBEDLUnique>.NativeClassPtr, 100667997);
		Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_Method_Public_Virtual_Void_byref_Int64_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicInBBJNInEFStHHInBEDLUnique>.NativeClassPtr, 100667998);
		Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_Method_Public_String_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicInBBJNInEFStHHInBEDLUnique>.NativeClassPtr, 100667999);
		Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_Method_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicInBBJNInEFStHHInBEDLUnique>.NativeClassPtr, 100668000);
		Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_Method_Public_String_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicInBBJNInEFStHHInBEDLUnique>.NativeClassPtr, 100668001);
		Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_Method_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicInBBJNInEFStHHInBEDLUnique>.NativeClassPtr, 100668002);
		Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_Method_Public_Virtual_New_Int32_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicInBBJNInEFStHHInBEDLUnique>.NativeClassPtr, 100668003);
		Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicInBBJNInEFStHHInBEDLUnique>.NativeClassPtr, 100668004);
		Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_Method_Public_Int32_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicInBBJNInEFStHHInBEDLUnique>.NativeClassPtr, 100668005);
		Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicInBBJNInEFStHHInBEDLUnique>.NativeClassPtr, 100668006);
		Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_Method_Public_Virtual_New_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicInBBJNInEFStHHInBEDLUnique>.NativeClassPtr, 100668007);
		Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_Method_Public_Virtual_New_Int32_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicInBBJNInEFStHHInBEDLUnique>.NativeClassPtr, 100668008);
		Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr__ctor_Public_Void_Int64_Int32_EnumPublicSealedvaNoKeNoCoPaChPiSyEoUnique_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicInBBJNInEFStHHInBEDLUnique>.NativeClassPtr, 100668009);
		Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_Method_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicInBBJNInEFStHHInBEDLUnique>.NativeClassPtr, 100668010);
		Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_Method_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicInBBJNInEFStHHInBEDLUnique>.NativeClassPtr, 100668011);
		Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_Method_Public_String_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicInBBJNInEFStHHInBEDLUnique>.NativeClassPtr, 100668012);
		Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_Int32_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicInBBJNInEFStHHInBEDLUnique>.NativeClassPtr, 100668013);
		Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_Int32_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicInBBJNInEFStHHInBEDLUnique>.NativeClassPtr, 100668014);
		Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_Method_Public_Void_Int32_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicInBBJNInEFStHHInBEDLUnique>.NativeClassPtr, 100668015);
		Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_Method_Public_Int32_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicInBBJNInEFStHHInBEDLUnique>.NativeClassPtr, 100668016);
		Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_Method_Public_Int32_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicInBBJNInEFStHHInBEDLUnique>.NativeClassPtr, 100668017);
		Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_Method_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicInBBJNInEFStHHInBEDLUnique>.NativeClassPtr, 100668018);
		Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_Method_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicInBBJNInEFStHHInBEDLUnique>.NativeClassPtr, 100668019);
		Object1PublicInBBJNInEFStHHInBEDLUnique.NativeMethodInfoPtr_Method_Public_Virtual_New_Int32_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicInBBJNInEFStHHInBEDLUnique>.NativeClassPtr, 100668021);
	}

	// Token: 0x06001BA3 RID: 7075 RVA: 0x00077F44 File Offset: 0x00076144
	public Object1PublicInBBJNInEFStHHInBEDLUnique(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x170004C1 RID: 1217
	// (get) Token: 0x06001BA4 RID: 7076 RVA: 0x0009E4EC File Offset: 0x0009C6EC
	// (set) Token: 0x06001BA5 RID: 7077 RVA: 0x0009E514 File Offset: 0x0009C714
	public new unsafe int field_Private_Int32_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicInBBJNInEFStHHInBEDLUnique.NativeFieldInfoPtr_field_Private_Int32_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicInBBJNInEFStHHInBEDLUnique.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
		}
	}

	// Token: 0x170004C2 RID: 1218
	// (get) Token: 0x06001BA6 RID: 7078 RVA: 0x0009E538 File Offset: 0x0009C738
	// (set) Token: 0x06001BA7 RID: 7079 RVA: 0x0009E560 File Offset: 0x0009C760
	public new unsafe int field_Private_Int32_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicInBBJNInEFStHHInBEDLUnique.NativeFieldInfoPtr_field_Private_Int32_1);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicInBBJNInEFStHHInBEDLUnique.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
		}
	}

	// Token: 0x170004C3 RID: 1219
	// (get) Token: 0x06001BA8 RID: 7080 RVA: 0x0009E584 File Offset: 0x0009C784
	// (set) Token: 0x06001BA9 RID: 7081 RVA: 0x0009E5AC File Offset: 0x0009C7AC
	public unsafe int field_Public_Int32_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicInBBJNInEFStHHInBEDLUnique.NativeFieldInfoPtr_field_Public_Int32_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicInBBJNInEFStHHInBEDLUnique.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
		}
	}

	// Token: 0x170004C4 RID: 1220
	// (get) Token: 0x06001BAA RID: 7082 RVA: 0x0009E5D0 File Offset: 0x0009C7D0
	// (set) Token: 0x06001BAB RID: 7083 RVA: 0x0009E5F9 File Offset: 0x0009C7F9
	public unsafe string field_Public_String_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicInBBJNInEFStHHInBEDLUnique.NativeFieldInfoPtr_field_Public_String_0);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicInBBJNInEFStHHInBEDLUnique.NativeFieldInfoPtr_field_Public_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170004C5 RID: 1221
	// (get) Token: 0x06001BAC RID: 7084 RVA: 0x0009E620 File Offset: 0x0009C820
	// (set) Token: 0x06001BAD RID: 7085 RVA: 0x0009E648 File Offset: 0x0009C848
	public unsafe int field_Public_Int32_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicInBBJNInEFStHHInBEDLUnique.NativeFieldInfoPtr_field_Public_Int32_1);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicInBBJNInEFStHHInBEDLUnique.NativeFieldInfoPtr_field_Public_Int32_1)) = value;
		}
	}

	// Token: 0x170004C6 RID: 1222
	// (get) Token: 0x06001BAE RID: 7086 RVA: 0x0009E66C File Offset: 0x0009C86C
	// (set) Token: 0x06001BAF RID: 7087 RVA: 0x0009E697 File Offset: 0x0009C897
	public unsafe static Il2CppStringArray field_Private_Static_Il2CppStringArray_0
	{
		get
		{
			IntPtr intPtr;
			IL2CPP.il2cpp_field_static_get_value(Object1PublicInBBJNInEFStHHInBEDLUnique.NativeFieldInfoPtr_field_Private_Static_Il2CppStringArray_0, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(Object1PublicInBBJNInEFStHHInBEDLUnique.NativeFieldInfoPtr_field_Private_Static_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x040016F5 RID: 5877
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

	// Token: 0x040016F6 RID: 5878
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

	// Token: 0x040016F7 RID: 5879
	private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

	// Token: 0x040016F8 RID: 5880
	private static readonly IntPtr NativeFieldInfoPtr_field_Public_String_0;

	// Token: 0x040016F9 RID: 5881
	private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_1;

	// Token: 0x040016FA RID: 5882
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_Il2CppStringArray_0;

	// Token: 0x040016FB RID: 5883
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_New_Void_Int32_0;

	// Token: 0x040016FC RID: 5884
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_New_Int32_0;

	// Token: 0x040016FD RID: 5885
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_New_get_Int32_0;

	// Token: 0x040016FE RID: 5886
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Void_byref_Int64_BinaryWriter_0;

	// Token: 0x040016FF RID: 5887
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_String_PDM_0;

	// Token: 0x04001700 RID: 5888
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_0;

	// Token: 0x04001701 RID: 5889
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_String_PDM_1;

	// Token: 0x04001702 RID: 5890
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_get_String_0;

	// Token: 0x04001703 RID: 5891
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_New_Int32_1;

	// Token: 0x04001704 RID: 5892
	private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

	// Token: 0x04001705 RID: 5893
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_1;

	// Token: 0x04001706 RID: 5894
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_0;

	// Token: 0x04001707 RID: 5895
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_New_set_Void_Int32_0;

	// Token: 0x04001708 RID: 5896
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_New_Int32_2;

	// Token: 0x04001709 RID: 5897
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int64_Int32_EnumPublicSealedvaNoKeNoCoPaChPiSyEoUnique_Int32_Int32_0;

	// Token: 0x0400170A RID: 5898
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_0;

	// Token: 0x0400170B RID: 5899
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Int32_0;

	// Token: 0x0400170C RID: 5900
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_String_PDM_2;

	// Token: 0x0400170D RID: 5901
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_New_Void_Int32_1;

	// Token: 0x0400170E RID: 5902
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_New_Void_Int32_2;

	// Token: 0x0400170F RID: 5903
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_1;

	// Token: 0x04001710 RID: 5904
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_2;

	// Token: 0x04001711 RID: 5905
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_3;

	// Token: 0x04001712 RID: 5906
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_get_Int32_0;

	// Token: 0x04001713 RID: 5907
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_set_Void_Int32_0;

	// Token: 0x04001714 RID: 5908
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_New_Int32_3;
}
