using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

// Token: 0x020001A2 RID: 418
[ObfuscatedName("EJBGNHOINIA")]
public static class ObjectPublicAbstractSealedBCMeHHSiMHAOSiSiUnique : global::Il2CppSystem.Object
{
	// Token: 0x06004AFD RID: 19197 RVA: 0x001964D8 File Offset: 0x001946D8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 174934, XrefRangeEnd = 174972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Mesh Method_Public_Static_Mesh_Single_Single_Single_PDM_0(float param_0, float param_1, float param_2)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractSealedBCMeHHSiMHAOSiSiUnique.NativeMethodInfoPtr_Method_Public_Static_Mesh_Single_Single_Single_PDM_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr3) : null;
	}

	// Token: 0x06004AFE RID: 19198 RVA: 0x00196557 File Offset: 0x00194757
	// Note: this type is marked as 'beforefieldinit'.
	static ObjectPublicAbstractSealedBCMeHHSiMHAOSiSiUnique()
	{
		Il2CppClassPointerStore<ObjectPublicAbstractSealedBCMeHHSiMHAOSiSiUnique>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "EJBGNHOINIA");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectPublicAbstractSealedBCMeHHSiMHAOSiSiUnique>.NativeClassPtr);
		ObjectPublicAbstractSealedBCMeHHSiMHAOSiSiUnique.NativeMethodInfoPtr_Method_Public_Static_Mesh_Single_Single_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractSealedBCMeHHSiMHAOSiSiUnique>.NativeClassPtr, 100675474);
	}

	// Token: 0x06004AFF RID: 19199 RVA: 0x00003C40 File Offset: 0x00001E40
	public ObjectPublicAbstractSealedBCMeHHSiMHAOSiSiUnique(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x04003D7F RID: 15743
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Mesh_Single_Single_Single_PDM_0;
}
