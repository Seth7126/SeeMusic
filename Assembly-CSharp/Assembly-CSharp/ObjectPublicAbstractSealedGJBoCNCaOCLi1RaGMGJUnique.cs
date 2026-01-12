using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

// Token: 0x0200046F RID: 1135
[ObfuscatedName("AIHAGFFJFGG")]
public static class ObjectPublicAbstractSealedGJBoCNCaOCLi1RaGMGJUnique : global::Il2CppSystem.Object
{
	// Token: 0x0600D00D RID: 53261 RVA: 0x0044CB4C File Offset: 0x0044AD4C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 490968, XrefRangeEnd = 490977, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool Method_Public_Static_Boolean_Canvas_List_1_RaycastResult_PDM_0(this Canvas param_0, List<RaycastResult> param_1)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractSealedGJBoCNCaOCLi1RaGMGJUnique.NativeMethodInfoPtr_Method_Public_Static_Boolean_Canvas_List_1_RaycastResult_PDM_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600D00E RID: 53262 RVA: 0x0044CBBC File Offset: 0x0044ADBC
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 491003, RefRangeEnd = 491004, XrefRangeStart = 490977, XrefRangeEnd = 491003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool Method_Public_Static_Boolean_Canvas_0(this Canvas param_0)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractSealedGJBoCNCaOCLi1RaGMGJUnique.NativeMethodInfoPtr_Method_Public_Static_Boolean_Canvas_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600D00F RID: 53263 RVA: 0x0044CC14 File Offset: 0x0044AE14
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 491004, XrefRangeEnd = 491021, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static List<RaycastResult> Method_Private_Static_List_1_RaycastResult_Canvas_PDM_0(this Canvas param_0)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractSealedGJBoCNCaOCLi1RaGMGJUnique.NativeMethodInfoPtr_Method_Private_Static_List_1_RaycastResult_Canvas_PDM_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<RaycastResult>>(intPtr3) : null;
		}
	}

	// Token: 0x0600D010 RID: 53264 RVA: 0x0044CC74 File Offset: 0x0044AE74
	// Note: this type is marked as 'beforefieldinit'.
	static ObjectPublicAbstractSealedGJBoCNCaOCLi1RaGMGJUnique()
	{
		Il2CppClassPointerStore<ObjectPublicAbstractSealedGJBoCNCaOCLi1RaGMGJUnique>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "AIHAGFFJFGG");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectPublicAbstractSealedGJBoCNCaOCLi1RaGMGJUnique>.NativeClassPtr);
		ObjectPublicAbstractSealedGJBoCNCaOCLi1RaGMGJUnique.NativeMethodInfoPtr_Method_Public_Static_Boolean_Canvas_List_1_RaycastResult_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractSealedGJBoCNCaOCLi1RaGMGJUnique>.NativeClassPtr, 100696166);
		ObjectPublicAbstractSealedGJBoCNCaOCLi1RaGMGJUnique.NativeMethodInfoPtr_Method_Public_Static_Boolean_Canvas_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractSealedGJBoCNCaOCLi1RaGMGJUnique>.NativeClassPtr, 100696167);
		ObjectPublicAbstractSealedGJBoCNCaOCLi1RaGMGJUnique.NativeMethodInfoPtr_Method_Private_Static_List_1_RaycastResult_Canvas_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractSealedGJBoCNCaOCLi1RaGMGJUnique>.NativeClassPtr, 100696168);
	}

	// Token: 0x0600D011 RID: 53265 RVA: 0x00003C40 File Offset: 0x00001E40
	public ObjectPublicAbstractSealedGJBoCNCaOCLi1RaGMGJUnique(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x0400A888 RID: 43144
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_Canvas_List_1_RaycastResult_PDM_0;

	// Token: 0x0400A889 RID: 43145
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_Canvas_0;

	// Token: 0x0400A88A RID: 43146
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_List_1_RaycastResult_Canvas_PDM_0;
}
