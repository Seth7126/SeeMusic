using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

// Token: 0x020000E3 RID: 227
[ObfuscatedName("BKAGCGGHEBP")]
public static class ObjectPublicAbstractSealedGC53HBStCN23HBStUnique : Object
{
	// Token: 0x06002678 RID: 9848 RVA: 0x000D79F8 File Offset: 0x000D5BF8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 105394, XrefRangeEnd = 105400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ObjectPublicStBoStLi1ObCMOCECStUnique Method_Public_Static_ObjectPublicStBoStLi1ObCMOCECStUnique_String_PDM_0(string param_0)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractSealedGC53HBStCN23HBStUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicStBoStLi1ObCMOCECStUnique_String_PDM_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicStBoStLi1ObCMOCECStUnique>(intPtr3) : null;
		}
	}

	// Token: 0x06002679 RID: 9849 RVA: 0x000D7A58 File Offset: 0x000D5C58
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 105400, XrefRangeEnd = 105406, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Object1PublicLi1ObCGLi1ObDAHFLiUnique Method_Public_Static_Object1PublicLi1ObCGLi1ObDAHFLiUnique_String_PDM_0(string param_0)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractSealedGC53HBStCN23HBStUnique.NativeMethodInfoPtr_Method_Public_Static_Object1PublicLi1ObCGLi1ObDAHFLiUnique_String_PDM_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object1PublicLi1ObCGLi1ObDAHFLiUnique>(intPtr3) : null;
		}
	}

	// Token: 0x0600267A RID: 9850 RVA: 0x000D7AB8 File Offset: 0x000D5CB8
	// Note: this type is marked as 'beforefieldinit'.
	static ObjectPublicAbstractSealedGC53HBStCN23HBStUnique()
	{
		Il2CppClassPointerStore<ObjectPublicAbstractSealedGC53HBStCN23HBStUnique>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "BKAGCGGHEBP");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectPublicAbstractSealedGC53HBStCN23HBStUnique>.NativeClassPtr);
		ObjectPublicAbstractSealedGC53HBStCN23HBStUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicStBoStLi1ObCMOCECStUnique_String_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractSealedGC53HBStCN23HBStUnique>.NativeClassPtr, 100669826);
		ObjectPublicAbstractSealedGC53HBStCN23HBStUnique.NativeMethodInfoPtr_Method_Public_Static_Object1PublicLi1ObCGLi1ObDAHFLiUnique_String_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractSealedGC53HBStCN23HBStUnique>.NativeClassPtr, 100669827);
	}

	// Token: 0x0600267B RID: 9851 RVA: 0x00003C40 File Offset: 0x00001E40
	public ObjectPublicAbstractSealedGC53HBStCN23HBStUnique(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x04001FE3 RID: 8163
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectPublicStBoStLi1ObCMOCECStUnique_String_PDM_0;

	// Token: 0x04001FE4 RID: 8164
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Object1PublicLi1ObCGLi1ObDAHFLiUnique_String_PDM_0;
}
