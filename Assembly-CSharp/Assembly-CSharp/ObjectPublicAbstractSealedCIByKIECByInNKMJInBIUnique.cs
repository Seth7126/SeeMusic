using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

// Token: 0x020003B5 RID: 949
[ObfuscatedName("FLJBNCBLPAO")]
public static class ObjectPublicAbstractSealedCIByKIECByInNKMJInBIUnique : Object
{
	// Token: 0x0600A888 RID: 43144 RVA: 0x0037BA90 File Offset: 0x00379C90
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 396091, XrefRangeEnd = 396094, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppStructArray<byte> Method_Private_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_Int32_Int32_PDM_0(Il2CppStructArray<byte> param_0, int param_1, int param_2)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractSealedCIByKIECByInNKMJInBIUnique.NativeMethodInfoPtr_Method_Private_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_Int32_Int32_PDM_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
	}

	// Token: 0x0600A889 RID: 43145 RVA: 0x0037BB14 File Offset: 0x00379D14
	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 396109, RefRangeEnd = 396114, XrefRangeStart = 396094, XrefRangeEnd = 396109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int Method_Public_Static_Int32_String_PDM_0(string param_0)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractSealedCIByKIECByInNKMJInBIUnique.NativeMethodInfoPtr_Method_Public_Static_Int32_String_PDM_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600A88A RID: 43146 RVA: 0x0037BB6C File Offset: 0x00379D6C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 396129, RefRangeEnd = 396130, XrefRangeStart = 396114, XrefRangeEnd = 396129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int Method_Public_Static_Int32_String_PDM_1(string param_0)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractSealedCIByKIECByInNKMJInBIUnique.NativeMethodInfoPtr_Method_Public_Static_Int32_String_PDM_1, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600A88B RID: 43147 RVA: 0x0037BBC4 File Offset: 0x00379DC4
	// Note: this type is marked as 'beforefieldinit'.
	static ObjectPublicAbstractSealedCIByKIECByInNKMJInBIUnique()
	{
		Il2CppClassPointerStore<ObjectPublicAbstractSealedCIByKIECByInNKMJInBIUnique>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "FLJBNCBLPAO");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectPublicAbstractSealedCIByKIECByInNKMJInBIUnique>.NativeClassPtr);
		ObjectPublicAbstractSealedCIByKIECByInNKMJInBIUnique.NativeMethodInfoPtr_Method_Private_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_Int32_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractSealedCIByKIECByInNKMJInBIUnique>.NativeClassPtr, 100689757);
		ObjectPublicAbstractSealedCIByKIECByInNKMJInBIUnique.NativeMethodInfoPtr_Method_Public_Static_Int32_String_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractSealedCIByKIECByInNKMJInBIUnique>.NativeClassPtr, 100689758);
		ObjectPublicAbstractSealedCIByKIECByInNKMJInBIUnique.NativeMethodInfoPtr_Method_Public_Static_Int32_String_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractSealedCIByKIECByInNKMJInBIUnique>.NativeClassPtr, 100689759);
	}

	// Token: 0x0600A88C RID: 43148 RVA: 0x00003C40 File Offset: 0x00001E40
	public ObjectPublicAbstractSealedCIByKIECByInNKMJInBIUnique(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x0400881F RID: 34847
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_Int32_Int32_PDM_0;

	// Token: 0x04008820 RID: 34848
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Int32_String_PDM_0;

	// Token: 0x04008821 RID: 34849
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Int32_String_PDM_1;
}
