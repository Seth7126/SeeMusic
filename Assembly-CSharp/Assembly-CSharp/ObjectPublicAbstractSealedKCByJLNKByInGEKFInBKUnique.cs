using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

// Token: 0x0200014C RID: 332
[ObfuscatedName("HGKCEFFNDGL")]
public static class ObjectPublicAbstractSealedKCByJLNKByInGEKFInBKUnique : Object
{
	// Token: 0x06003F79 RID: 16249 RVA: 0x00155728 File Offset: 0x00153928
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 153068, RefRangeEnd = 153069, XrefRangeStart = 153060, XrefRangeEnd = 153068, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppStructArray<byte> Method_Public_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_Int32_Int32_Int32_byref_Int32_PDM_0(Il2CppStructArray<byte> param_0, int param_1, int param_2, int param_3, out int param_4)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &param_4;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractSealedKCByJLNKByInGEKFInBKUnique.NativeMethodInfoPtr_Method_Public_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_Int32_Int32_Int32_byref_Int32_PDM_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
	}

	// Token: 0x06003F7A RID: 16250 RVA: 0x001557D3 File Offset: 0x001539D3
	// Note: this type is marked as 'beforefieldinit'.
	static ObjectPublicAbstractSealedKCByJLNKByInGEKFInBKUnique()
	{
		Il2CppClassPointerStore<ObjectPublicAbstractSealedKCByJLNKByInGEKFInBKUnique>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "HGKCEFFNDGL");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectPublicAbstractSealedKCByJLNKByInGEKFInBKUnique>.NativeClassPtr);
		ObjectPublicAbstractSealedKCByJLNKByInGEKFInBKUnique.NativeMethodInfoPtr_Method_Public_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_Int32_Int32_Int32_byref_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractSealedKCByJLNKByInGEKFInBKUnique>.NativeClassPtr, 100673569);
	}

	// Token: 0x06003F7B RID: 16251 RVA: 0x00003C40 File Offset: 0x00001E40
	public ObjectPublicAbstractSealedKCByJLNKByInGEKFInBKUnique(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x04003403 RID: 13315
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_Int32_Int32_Int32_byref_Int32_PDM_0;
}
