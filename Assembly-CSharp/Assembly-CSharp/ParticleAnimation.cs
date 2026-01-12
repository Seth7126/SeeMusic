using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;
using UnityEngine.VFX.Utility;

// Token: 0x0200031E RID: 798
public class ParticleAnimation : MonoBehaviour
{
	// Token: 0x06008FDD RID: 36829 RVA: 0x002F7808 File Offset: 0x002F5A08
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 330680, XrefRangeEnd = 330692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void LayoutKeyboardEmitters()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_LayoutKeyboardEmitters_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06008FDE RID: 36830 RVA: 0x002F784C File Offset: 0x002F5A4C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 330692, XrefRangeEnd = 330710, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06008FDF RID: 36831 RVA: 0x002F7890 File Offset: 0x002F5A90
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 330738, RefRangeEnd = 330739, XrefRangeStart = 330710, XrefRangeEnd = 330738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Int32_PDM_0(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06008FE0 RID: 36832 RVA: 0x002F78E4 File Offset: 0x002F5AE4
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 330767, RefRangeEnd = 330769, XrefRangeStart = 330739, XrefRangeEnd = 330767, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetParticleCustomData(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_SetParticleCustomData_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06008FE1 RID: 36833 RVA: 0x002F7938 File Offset: 0x002F5B38
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 330774, RefRangeEnd = 330775, XrefRangeStart = 330769, XrefRangeEnd = 330774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x06008FE2 RID: 36834 RVA: 0x002F7990 File Offset: 0x002F5B90
	[CallerCount(11)]
	[CachedScanResults(RefRangeStart = 330780, RefRangeEnd = 330791, XrefRangeStart = 330775, XrefRangeEnd = 330780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator ClearParticles()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_ClearParticles_Public_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x06008FE3 RID: 36835 RVA: 0x002F79E8 File Offset: 0x002F5BE8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 330791, XrefRangeEnd = 330795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Method_Private_Static_Void_ParticleAnimation_PDM_0(ParticleAnimation param_0)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_Static_Void_ParticleAnimation_PDM_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06008FE4 RID: 36836 RVA: 0x002F7A34 File Offset: 0x002F5C34
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 330795, XrefRangeEnd = 330800, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06008FE5 RID: 36837 RVA: 0x002F7A78 File Offset: 0x002F5C78
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 330800, XrefRangeEnd = 330828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Int32_PDM_1(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06008FE6 RID: 36838 RVA: 0x002F7ACC File Offset: 0x002F5CCC
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 330833, RefRangeEnd = 330835, XrefRangeStart = 330828, XrefRangeEnd = 330833, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06008FE7 RID: 36839 RVA: 0x002F7B10 File Offset: 0x002F5D10
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 330835, XrefRangeEnd = 330845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06008FE8 RID: 36840 RVA: 0x002F7B54 File Offset: 0x002F5D54
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 330872, RefRangeEnd = 330874, XrefRangeStart = 330845, XrefRangeEnd = 330872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_ObjectNPublicArEIUnique_ObjectNPublicArEIUnique_ObjectPublicArEIIEObBNVeCDKJObBNUnique_Int32_Object1PublicSiGIVoKBObIBVeFNCAObUnique_Object1PublicSiGIOOObIBVeNMKFObIBUnique_Single_Boolean_PDM_0(ParticleAnimation.ObjectNPublicArEIUnique param_1, ParticleAnimation.ObjectNPublicArEIUnique param_2, ObjectPublicArEIIEObBNVeCDKJObBNUnique param_3, int param_4, Object1PublicSiGIVoKBObIBVeFNCAObUnique param_5, Object1PublicSiGIOOObIBVeNMKFObIBUnique param_6, float param_7, bool param_8 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_5);
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_6);
		ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_7;
		ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_8;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_ObjectNPublicArEIUnique_ObjectNPublicArEIUnique_ObjectPublicArEIIEObBNVeCDKJObBNUnique_Int32_Object1PublicSiGIVoKBObIBVeFNCAObUnique_Object1PublicSiGIOOObIBVeNMKFObIBUnique_Single_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06008FE9 RID: 36841 RVA: 0x002F7C48 File Offset: 0x002F5E48
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 330906, RefRangeEnd = 330907, XrefRangeStart = 330874, XrefRangeEnd = 330906, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_Single_Single_EmitParams_Int32_Single_Single_Single_byref_ValueTypeNPrivateSealedPaIntoIntoUnique_PDM_0(float param_1, float param_2, ParticleSystem.EmitParams param_3, int param_4, float param_5, float param_6, float param_7, ref ParticleAnimation.ValueTypeNPrivateSealedPaIntoIntoUnique A_8)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_7;
		ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(A_8);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_Single_Single_EmitParams_Int32_Single_Single_Single_byref_ValueTypeNPrivateSealedPaIntoIntoUnique_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06008FEA RID: 36842 RVA: 0x002F7D28 File Offset: 0x002F5F28
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 330907, XrefRangeEnd = 330909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ParticleAnimation Method_Public_Static_ParticleAnimation_PDM_0()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Static_ParticleAnimation_PDM_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParticleAnimation>(intPtr3) : null;
	}

	// Token: 0x06008FEB RID: 36843 RVA: 0x002F7D70 File Offset: 0x002F5F70
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 330952, RefRangeEnd = 330956, XrefRangeStart = 330909, XrefRangeEnd = 330952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Single_PDM_0(float param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06008FEC RID: 36844 RVA: 0x002F7DC4 File Offset: 0x002F5FC4
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 330957, RefRangeEnd = 330959, XrefRangeStart = 330956, XrefRangeEnd = 330957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_Single_Int32_PDM_0(float param_1, int param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Single_Single_Int32_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06008FED RID: 36845 RVA: 0x002F7E3C File Offset: 0x002F603C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 330959, XrefRangeEnd = 330987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Int32_PDM_2(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06008FEE RID: 36846 RVA: 0x002F7E90 File Offset: 0x002F6090
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 330987, XrefRangeEnd = 331014, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06008FEF RID: 36847 RVA: 0x002F7ED4 File Offset: 0x002F60D4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 331014, XrefRangeEnd = 331039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06008FF0 RID: 36848 RVA: 0x002F7F18 File Offset: 0x002F6118
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 331066, RefRangeEnd = 331068, XrefRangeStart = 331039, XrefRangeEnd = 331066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_ObjectNPublicArEIUnique_ObjectNPublicArEIUnique_ObjectPublicArEIIEObBNVeCDKJObBNUnique_Int32_Object1PublicSiGIVoKBObIBVeFNCAObUnique_Object1PublicSiGIOOObIBVeNMKFObIBUnique_Single_Boolean_PDM_1(ParticleAnimation.ObjectNPublicArEIUnique param_1, ParticleAnimation.ObjectNPublicArEIUnique param_2, ObjectPublicArEIIEObBNVeCDKJObBNUnique param_3, int param_4, Object1PublicSiGIVoKBObIBVeFNCAObUnique param_5, Object1PublicSiGIOOObIBVeNMKFObIBUnique param_6, float param_7, bool param_8 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_5);
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_6);
		ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_7;
		ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_8;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_ObjectNPublicArEIUnique_ObjectNPublicArEIUnique_ObjectPublicArEIIEObBNVeCDKJObBNUnique_Int32_Object1PublicSiGIVoKBObIBVeFNCAObUnique_Object1PublicSiGIOOObIBVeNMKFObIBUnique_Single_Boolean_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06008FF1 RID: 36849 RVA: 0x002F800C File Offset: 0x002F620C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 331068, XrefRangeEnd = 331069, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_Single_Int32_PDM_1(float param_1, int param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Single_Single_Int32_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06008FF2 RID: 36850 RVA: 0x002F8084 File Offset: 0x002F6284
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 331146, RefRangeEnd = 331148, XrefRangeStart = 331069, XrefRangeEnd = 331146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06008FF3 RID: 36851 RVA: 0x002F80C8 File Offset: 0x002F62C8
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06008FF4 RID: 36852 RVA: 0x002F810C File Offset: 0x002F630C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 331148, XrefRangeEnd = 331227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_4()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06008FF5 RID: 36853 RVA: 0x002F8150 File Offset: 0x002F6350
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 331247, RefRangeEnd = 331248, XrefRangeStart = 331227, XrefRangeEnd = 331247, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ComputeBuffer Method_Private_ComputeBuffer_ComputeShader_Int32_Array_Array_Array_PDM_0(ComputeShader param_1, int param_2, Array param_3, Array param_4, Array param_5)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_4);
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_5);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_ComputeBuffer_ComputeShader_Int32_Array_Array_Array_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ComputeBuffer>(intPtr3) : null;
	}

	// Token: 0x06008FF6 RID: 36854 RVA: 0x002F8218 File Offset: 0x002F6418
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 331267, RefRangeEnd = 331271, XrefRangeStart = 331248, XrefRangeEnd = 331267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ComputeBuffer Method_Private_ComputeBuffer_Int32_Int32_EnumNPrivateSealedvakIkOkI5vkOUnique_PDM_0(int param_1, int param_2, ParticleAnimation.EnumNPrivateSealedvakIkOkI5vkOUnique param_3)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_ComputeBuffer_Int32_Int32_EnumNPrivateSealedvakIkOkI5vkOUnique_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ComputeBuffer>(intPtr3) : null;
	}

	// Token: 0x06008FF7 RID: 36855 RVA: 0x002F82A8 File Offset: 0x002F64A8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 331271, XrefRangeEnd = 331277, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_GameObject_Color_Single_Single_PDM_0(GameObject param_1, Color param_2, float param_3, float param_4)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_GameObject_Color_Single_Single_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06008FF8 RID: 36856 RVA: 0x002F833C File Offset: 0x002F653C
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 331282, RefRangeEnd = 331285, XrefRangeStart = 331277, XrefRangeEnd = 331282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetParticleTurbulenceFactor()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_SetParticleTurbulenceFactor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06008FF9 RID: 36857 RVA: 0x002F8380 File Offset: 0x002F6580
	[CallerCount(0)]
	public unsafe void Method_Public_Void_PDM_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06008FFA RID: 36858 RVA: 0x002F83C4 File Offset: 0x002F65C4
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 331305, RefRangeEnd = 331306, XrefRangeStart = 331285, XrefRangeEnd = 331305, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ComputeBuffer Method_Private_ComputeBuffer_ComputeShader_Int32_Array_Array_Array_PDM_1(ComputeShader param_1, int param_2, Array param_3, Array param_4, Array param_5)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_4);
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_5);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_ComputeBuffer_ComputeShader_Int32_Array_Array_Array_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ComputeBuffer>(intPtr3) : null;
	}

	// Token: 0x06008FFB RID: 36859 RVA: 0x002F848C File Offset: 0x002F668C
	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 331354, RefRangeEnd = 331362, XrefRangeStart = 331306, XrefRangeEnd = 331354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Single_PDM_1(float param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06008FFC RID: 36860 RVA: 0x002F84E0 File Offset: 0x002F66E0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 331362, XrefRangeEnd = 331389, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_ObjectNPublicArEIUnique_ObjectNPublicArEIUnique_ObjectPublicArEIIEObBNVeCDKJObBNUnique_Int32_Object1PublicSiGIVoKBObIBVeFNCAObUnique_Object1PublicSiGIOOObIBVeNMKFObIBUnique_Single_Boolean_PDM_2(ParticleAnimation.ObjectNPublicArEIUnique param_1, ParticleAnimation.ObjectNPublicArEIUnique param_2, ObjectPublicArEIIEObBNVeCDKJObBNUnique param_3, int param_4, Object1PublicSiGIVoKBObIBVeFNCAObUnique param_5, Object1PublicSiGIOOObIBVeNMKFObIBUnique param_6, float param_7, bool param_8 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_5);
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_6);
		ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_7;
		ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_8;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_ObjectNPublicArEIUnique_ObjectNPublicArEIUnique_ObjectPublicArEIIEObBNVeCDKJObBNUnique_Int32_Object1PublicSiGIVoKBObIBVeFNCAObUnique_Object1PublicSiGIOOObIBVeNMKFObIBUnique_Single_Boolean_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06008FFD RID: 36861 RVA: 0x002F85D4 File Offset: 0x002F67D4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 331389, XrefRangeEnd = 331398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_5()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06008FFE RID: 36862 RVA: 0x002F8618 File Offset: 0x002F6818
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 331398, XrefRangeEnd = 331401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_Int32_PDM_0(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Single_Int32_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x06008FFF RID: 36863 RVA: 0x002F867C File Offset: 0x002F687C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 331479, RefRangeEnd = 331480, XrefRangeStart = 331401, XrefRangeEnd = 331479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_6()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06009000 RID: 36864 RVA: 0x002F86C0 File Offset: 0x002F68C0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 331480, XrefRangeEnd = 331532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Int32_Single_Single_Single_Single_Single_Single_Single_Single_Color_PDM_0(int param_1, float param_2, float param_3, float param_4, float param_5, float param_6, float param_7, float param_8, float param_9, Color param_10)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_7;
		ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_8;
		ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_9;
		ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_10;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_Int32_Single_Single_Single_Single_Single_Single_Single_Single_Color_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06009001 RID: 36865 RVA: 0x002F87C4 File Offset: 0x002F69C4
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 331552, RefRangeEnd = 331554, XrefRangeStart = 331532, XrefRangeEnd = 331552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ComputeBuffer Method_Private_ComputeBuffer_ComputeShader_Int32_Array_Array_Array_PDM_2(ComputeShader param_1, int param_2, Array param_3, Array param_4, Array param_5)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_4);
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_5);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_ComputeBuffer_ComputeShader_Int32_Array_Array_Array_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ComputeBuffer>(intPtr3) : null;
	}

	// Token: 0x06009002 RID: 36866 RVA: 0x002F888C File Offset: 0x002F6A8C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 331554, XrefRangeEnd = 331557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_Int32_PDM_1(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Single_Int32_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x06009003 RID: 36867 RVA: 0x002F88F0 File Offset: 0x002F6AF0
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06009004 RID: 36868 RVA: 0x002F8934 File Offset: 0x002F6B34
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 331562, RefRangeEnd = 331563, XrefRangeStart = 331557, XrefRangeEnd = 331562, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x06009005 RID: 36869 RVA: 0x002F898C File Offset: 0x002F6B8C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 331582, RefRangeEnd = 331583, XrefRangeStart = 331563, XrefRangeEnd = 331582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ComputeBuffer Method_Private_ComputeBuffer_Int32_Int32_EnumNPrivateSealedvakIkOkI5vkOUnique_PDM_1(int param_1, int param_2, ParticleAnimation.EnumNPrivateSealedvakIkOkI5vkOUnique param_3)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_ComputeBuffer_Int32_Int32_EnumNPrivateSealedvakIkOkI5vkOUnique_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ComputeBuffer>(intPtr3) : null;
	}

	// Token: 0x06009006 RID: 36870 RVA: 0x002F8A1C File Offset: 0x002F6C1C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 331583, XrefRangeEnd = 331586, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_Int32_PDM_2(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Single_Int32_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x06009007 RID: 36871 RVA: 0x002F8A80 File Offset: 0x002F6C80
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 331637, RefRangeEnd = 331641, XrefRangeStart = 331586, XrefRangeEnd = 331637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_4()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06009008 RID: 36872 RVA: 0x002F8AC4 File Offset: 0x002F6CC4
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06009009 RID: 36873 RVA: 0x002F8B08 File Offset: 0x002F6D08
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 331641, XrefRangeEnd = 331642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_Single_Int32_PDM_2(float param_1, int param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Single_Single_Int32_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600900A RID: 36874 RVA: 0x002F8B80 File Offset: 0x002F6D80
	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 331750, RefRangeEnd = 331757, XrefRangeStart = 331642, XrefRangeEnd = 331750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetParticlePosition(float param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_SetParticlePosition_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600900B RID: 36875 RVA: 0x002F8BD4 File Offset: 0x002F6DD4
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 331758, RefRangeEnd = 331761, XrefRangeStart = 331757, XrefRangeEnd = 331758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Private_Single_Int32_0(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600900C RID: 36876 RVA: 0x002F8C38 File Offset: 0x002F6E38
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 331761, XrefRangeEnd = 331789, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Int32_PDM_3(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600900D RID: 36877 RVA: 0x002F8C8C File Offset: 0x002F6E8C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 331790, RefRangeEnd = 331791, XrefRangeStart = 331789, XrefRangeEnd = 331790, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_Single_Int32_PDM_3(float param_1, int param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Single_Single_Int32_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600900E RID: 36878 RVA: 0x002F8D04 File Offset: 0x002F6F04
	[CallerCount(9)]
	[CachedScanResults(RefRangeStart = 331839, RefRangeEnd = 331848, XrefRangeStart = 331791, XrefRangeEnd = 331839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void EmitParticles(float param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_EmitParticles_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600900F RID: 36879 RVA: 0x002F8D58 File Offset: 0x002F6F58
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 331848, XrefRangeEnd = 331854, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_GameObject_Color_Single_Single_PDM_1(GameObject param_1, Color param_2, float param_3, float param_4)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_GameObject_Color_Single_Single_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06009010 RID: 36880 RVA: 0x002F8DEC File Offset: 0x002F6FEC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 331854, XrefRangeEnd = 331855, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_Single_Int32_PDM_4(float param_1, int param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Single_Single_Int32_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06009011 RID: 36881 RVA: 0x002F8E64 File Offset: 0x002F7064
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 331905, RefRangeEnd = 331906, XrefRangeStart = 331855, XrefRangeEnd = 331905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void EmitParticlesVFX(int param_1, float param_2, float param_3, float param_4, float param_5, float param_6, float param_7, float param_8, float param_9, Color param_10)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_7;
		ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_8;
		ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_9;
		ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_10;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_EmitParticlesVFX_Public_Void_Int32_Single_Single_Single_Single_Single_Single_Single_Single_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06009012 RID: 36882 RVA: 0x002F8F68 File Offset: 0x002F7168
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 331906, XrefRangeEnd = 331931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_7()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06009013 RID: 36883 RVA: 0x002F8FAC File Offset: 0x002F71AC
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 331950, RefRangeEnd = 331954, XrefRangeStart = 331931, XrefRangeEnd = 331950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ComputeBuffer Method_Private_ComputeBuffer_Int32_Int32_EnumNPrivateSealedvakIkOkI5vkOUnique_0(int param_1, int param_2, ParticleAnimation.EnumNPrivateSealedvakIkOkI5vkOUnique param_3)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_ComputeBuffer_Int32_Int32_EnumNPrivateSealedvakIkOkI5vkOUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ComputeBuffer>(intPtr3) : null;
	}

	// Token: 0x06009014 RID: 36884 RVA: 0x002F903C File Offset: 0x002F723C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 331982, RefRangeEnd = 331983, XrefRangeStart = 331954, XrefRangeEnd = 331982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Int32_PDM_4(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06009015 RID: 36885 RVA: 0x002F9090 File Offset: 0x002F7290
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 331983, XrefRangeEnd = 332010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_ObjectNPublicArEIUnique_ObjectNPublicArEIUnique_ObjectPublicArEIIEObBNVeCDKJObBNUnique_Int32_Object1PublicSiGIVoKBObIBVeFNCAObUnique_Object1PublicSiGIOOObIBVeNMKFObIBUnique_Single_Boolean_PDM_3(ParticleAnimation.ObjectNPublicArEIUnique param_1, ParticleAnimation.ObjectNPublicArEIUnique param_2, ObjectPublicArEIIEObBNVeCDKJObBNUnique param_3, int param_4, Object1PublicSiGIVoKBObIBVeFNCAObUnique param_5, Object1PublicSiGIOOObIBVeNMKFObIBUnique param_6, float param_7, bool param_8 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_5);
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_6);
		ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_7;
		ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_8;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_ObjectNPublicArEIUnique_ObjectNPublicArEIUnique_ObjectPublicArEIIEObBNVeCDKJObBNUnique_Int32_Object1PublicSiGIVoKBObIBVeFNCAObUnique_Object1PublicSiGIOOObIBVeNMKFObIBUnique_Single_Boolean_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06009016 RID: 36886 RVA: 0x002F9184 File Offset: 0x002F7384
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 332015, RefRangeEnd = 332019, XrefRangeStart = 332010, XrefRangeEnd = 332015, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x06009017 RID: 36887 RVA: 0x002F91DC File Offset: 0x002F73DC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 332019, XrefRangeEnd = 332047, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Int32_PDM_5(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06009018 RID: 36888 RVA: 0x002F9230 File Offset: 0x002F7430
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 332048, RefRangeEnd = 332049, XrefRangeStart = 332047, XrefRangeEnd = 332048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_Single_Int32_PDM_5(float param_1, int param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Single_Single_Int32_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06009019 RID: 36889 RVA: 0x002F92A8 File Offset: 0x002F74A8
	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 332068, RefRangeEnd = 332074, XrefRangeStart = 332049, XrefRangeEnd = 332068, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ComputeBuffer Method_Private_ComputeBuffer_Int32_Int32_EnumNPrivateSealedvakIkOkI5vkOUnique_PDM_2(int param_1, int param_2, ParticleAnimation.EnumNPrivateSealedvakIkOkI5vkOUnique param_3)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_ComputeBuffer_Int32_Int32_EnumNPrivateSealedvakIkOkI5vkOUnique_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ComputeBuffer>(intPtr3) : null;
	}

	// Token: 0x0600901A RID: 36890 RVA: 0x002F9338 File Offset: 0x002F7538
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Start()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Start_Private_Void_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600901B RID: 36891 RVA: 0x002F937C File Offset: 0x002F757C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 332074, XrefRangeEnd = 332083, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_8()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600901C RID: 36892 RVA: 0x002F93C0 File Offset: 0x002F75C0
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 332135, RefRangeEnd = 332136, XrefRangeStart = 332083, XrefRangeEnd = 332135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Int32_Single_Single_Single_Single_Single_Single_Single_Single_Color_PDM_1(int param_1, float param_2, float param_3, float param_4, float param_5, float param_6, float param_7, float param_8, float param_9, Color param_10)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_7;
		ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_8;
		ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_9;
		ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_10;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_Int32_Single_Single_Single_Single_Single_Single_Single_Single_Color_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600901D RID: 36893 RVA: 0x002F94C4 File Offset: 0x002F76C4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 332136, XrefRangeEnd = 332139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_Int32_PDM_3(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Single_Int32_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600901E RID: 36894 RVA: 0x002F9528 File Offset: 0x002F7728
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 332139, XrefRangeEnd = 332142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_Int32_PDM_4(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Single_Int32_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600901F RID: 36895 RVA: 0x002F958C File Offset: 0x002F778C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 332142, XrefRangeEnd = 332143, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_Single_Int32_PDM_6(float param_1, int param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Single_Single_Int32_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06009020 RID: 36896 RVA: 0x002F9604 File Offset: 0x002F7804
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 332143, XrefRangeEnd = 332146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_Int32_PDM_5(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Single_Int32_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x06009021 RID: 36897 RVA: 0x002F9668 File Offset: 0x002F7868
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 332227, RefRangeEnd = 332228, XrefRangeStart = 332146, XrefRangeEnd = 332227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_9()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_PDM_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06009022 RID: 36898 RVA: 0x002F96AC File Offset: 0x002F78AC
	[CallerCount(0)]
	public unsafe void Method_Public_Void_PDM_5()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06009023 RID: 36899 RVA: 0x002F96F0 File Offset: 0x002F78F0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 332228, XrefRangeEnd = 332233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_PDM_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x06009024 RID: 36900 RVA: 0x002F9748 File Offset: 0x002F7948
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 332261, RefRangeEnd = 332263, XrefRangeStart = 332233, XrefRangeEnd = 332261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetSmokeCustomData(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_SetSmokeCustomData_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06009025 RID: 36901 RVA: 0x002F979C File Offset: 0x002F799C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 332263, XrefRangeEnd = 332290, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_ObjectNPublicArEIUnique_ObjectNPublicArEIUnique_ObjectPublicArEIIEObBNVeCDKJObBNUnique_Int32_Object1PublicSiGIVoKBObIBVeFNCAObUnique_Object1PublicSiGIOOObIBVeNMKFObIBUnique_Single_Boolean_PDM_4(ParticleAnimation.ObjectNPublicArEIUnique param_1, ParticleAnimation.ObjectNPublicArEIUnique param_2, ObjectPublicArEIIEObBNVeCDKJObBNUnique param_3, int param_4, Object1PublicSiGIVoKBObIBVeFNCAObUnique param_5, Object1PublicSiGIOOObIBVeNMKFObIBUnique param_6, float param_7, bool param_8 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_5);
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_6);
		ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_7;
		ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_8;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_ObjectNPublicArEIUnique_ObjectNPublicArEIUnique_ObjectPublicArEIIEObBNVeCDKJObBNUnique_Int32_Object1PublicSiGIVoKBObIBVeFNCAObUnique_Object1PublicSiGIOOObIBVeNMKFObIBUnique_Single_Boolean_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06009026 RID: 36902 RVA: 0x002F9890 File Offset: 0x002F7A90
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 332290, XrefRangeEnd = 332296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_GameObject_Color_Single_Single_PDM_2(GameObject param_1, Color param_2, float param_3, float param_4)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_GameObject_Color_Single_Single_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06009027 RID: 36903 RVA: 0x002F9924 File Offset: 0x002F7B24
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 332296, XrefRangeEnd = 332299, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_Int32_PDM_6(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Single_Int32_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x06009028 RID: 36904 RVA: 0x002F9988 File Offset: 0x002F7B88
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 332299, XrefRangeEnd = 332331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_Single_Single_EmitParams_Int32_Single_Single_Single_byref_ValueTypeNPrivateSealedPaIntoIntoUnique_PDM_1(float param_1, float param_2, ParticleSystem.EmitParams param_3, int param_4, float param_5, float param_6, float param_7, ref ParticleAnimation.ValueTypeNPrivateSealedPaIntoIntoUnique A_8)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_7;
		ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(A_8);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_Single_Single_EmitParams_Int32_Single_Single_Single_byref_ValueTypeNPrivateSealedPaIntoIntoUnique_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06009029 RID: 36905 RVA: 0x002F9A68 File Offset: 0x002F7C68
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 332331, XrefRangeEnd = 332332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_Single_Int32_PDM_7(float param_1, int param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Single_Single_Int32_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600902A RID: 36906 RVA: 0x002F9AE0 File Offset: 0x002F7CE0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 332332, XrefRangeEnd = 332342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_10()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_PDM_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600902B RID: 36907 RVA: 0x002F9B24 File Offset: 0x002F7D24
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 332342, XrefRangeEnd = 332348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_GameObject_Color_Single_Single_PDM_3(GameObject param_1, Color param_2, float param_3, float param_4)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_GameObject_Color_Single_Single_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600902C RID: 36908 RVA: 0x002F9BB8 File Offset: 0x002F7DB8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 332348, XrefRangeEnd = 332353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_PDM_4()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x0600902D RID: 36909 RVA: 0x002F9C10 File Offset: 0x002F7E10
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 332353, XrefRangeEnd = 332404, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ParticleAnimation()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600902E RID: 36910 RVA: 0x002F9C5C File Offset: 0x002F7E5C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 332404, XrefRangeEnd = 332410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetKeyboardEmitterColor(GameObject param_1, Color param_2, float param_3, float param_4)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_SetKeyboardEmitterColor_Public_Void_GameObject_Color_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600902F RID: 36911 RVA: 0x002F9CF0 File Offset: 0x002F7EF0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 332410, XrefRangeEnd = 332412, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ParticleAnimation Method_Public_Static_ParticleAnimation_PDM_1()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Static_ParticleAnimation_PDM_1, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParticleAnimation>(intPtr3) : null;
	}

	// Token: 0x06009030 RID: 36912 RVA: 0x002F9D38 File Offset: 0x002F7F38
	[CallerCount(0)]
	public unsafe void SetParticleCountFactor()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_SetParticleCountFactor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06009031 RID: 36913 RVA: 0x002F9D7C File Offset: 0x002F7F7C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 332412, XrefRangeEnd = 332417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_PDM_5()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x06009032 RID: 36914 RVA: 0x002F9DD4 File Offset: 0x002F7FD4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 332417, XrefRangeEnd = 332420, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float GetParticleRand(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_GetParticleRand_Public_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x06009033 RID: 36915 RVA: 0x002F9E38 File Offset: 0x002F8038
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 332454, RefRangeEnd = 332458, XrefRangeStart = 332420, XrefRangeEnd = 332454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_Single_Single_EmitParams_Int32_Single_Single_Single_byref_ValueTypeNPrivateSealedPaIntoIntoUnique_0(float param_1, float param_2, ParticleSystem.EmitParams param_3, int param_4, float param_5, float param_6, float param_7, ref ParticleAnimation.ValueTypeNPrivateSealedPaIntoIntoUnique A_8)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_7;
		ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(A_8);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_Single_Single_EmitParams_Int32_Single_Single_Single_byref_ValueTypeNPrivateSealedPaIntoIntoUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06009034 RID: 36916 RVA: 0x002F9F18 File Offset: 0x002F8118
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 332458, XrefRangeEnd = 332462, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Method_Private_Static_Void_ParticleAnimation_PDM_1(ParticleAnimation param_0)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_Static_Void_ParticleAnimation_PDM_1, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06009035 RID: 36917 RVA: 0x002F9F64 File Offset: 0x002F8164
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 332467, RefRangeEnd = 332468, XrefRangeStart = 332462, XrefRangeEnd = 332467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_PDM_6()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x06009036 RID: 36918 RVA: 0x002F9FBC File Offset: 0x002F81BC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 332468, XrefRangeEnd = 332480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_6()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06009037 RID: 36919 RVA: 0x002FA000 File Offset: 0x002F8200
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 332480, XrefRangeEnd = 332490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_11()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_PDM_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06009038 RID: 36920 RVA: 0x002FA044 File Offset: 0x002F8244
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 332569, RefRangeEnd = 332570, XrefRangeStart = 332490, XrefRangeEnd = 332569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_12()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_PDM_12, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x17001CCD RID: 7373
	// (get) Token: 0x06009039 RID: 36921 RVA: 0x002FA088 File Offset: 0x002F8288
	// (set) Token: 0x06009045 RID: 36933 RVA: 0x002FA51C File Offset: 0x002F871C
	public unsafe static ParticleAnimation prop_ParticleAnimation_0
	{
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 332570, XrefRangeEnd = 332572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_get_Instance_Public_Static_get_ParticleAnimation_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParticleAnimation>(intPtr3) : null;
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 332862, XrefRangeEnd = 332866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_Static_set_Void_ParticleAnimation_PDM_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x0600903A RID: 36922 RVA: 0x002FA0D0 File Offset: 0x002F82D0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 332572, XrefRangeEnd = 332599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_ObjectNPublicArEIUnique_ObjectNPublicArEIUnique_ObjectPublicArEIIEObBNVeCDKJObBNUnique_Int32_Object1PublicSiGIVoKBObIBVeFNCAObUnique_Object1PublicSiGIOOObIBVeNMKFObIBUnique_Single_Boolean_PDM_5(ParticleAnimation.ObjectNPublicArEIUnique param_1, ParticleAnimation.ObjectNPublicArEIUnique param_2, ObjectPublicArEIIEObBNVeCDKJObBNUnique param_3, int param_4, Object1PublicSiGIVoKBObIBVeFNCAObUnique param_5, Object1PublicSiGIOOObIBVeNMKFObIBUnique param_6, float param_7, bool param_8 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_5);
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_6);
		ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_7;
		ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_8;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_ObjectNPublicArEIUnique_ObjectNPublicArEIUnique_ObjectPublicArEIIEObBNVeCDKJObBNUnique_Int32_Object1PublicSiGIVoKBObIBVeFNCAObUnique_Object1PublicSiGIOOObIBVeNMKFObIBUnique_Single_Boolean_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600903B RID: 36923 RVA: 0x002FA1C4 File Offset: 0x002F83C4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 332599, XrefRangeEnd = 332605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_GameObject_Color_Single_Single_PDM_4(GameObject param_1, Color param_2, float param_3, float param_4)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_GameObject_Color_Single_Single_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600903C RID: 36924 RVA: 0x002FA258 File Offset: 0x002F8458
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 332661, RefRangeEnd = 332664, XrefRangeStart = 332605, XrefRangeEnd = 332661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_7()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600903D RID: 36925 RVA: 0x002FA29C File Offset: 0x002F849C
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600903E RID: 36926 RVA: 0x002FA2E0 File Offset: 0x002F84E0
	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 332711, RefRangeEnd = 332718, XrefRangeStart = 332664, XrefRangeEnd = 332711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetEmitterProperties()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_SetEmitterProperties_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600903F RID: 36927 RVA: 0x002FA324 File Offset: 0x002F8524
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 332718, XrefRangeEnd = 332736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_8()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06009040 RID: 36928 RVA: 0x002FA368 File Offset: 0x002F8568
	[CallerCount(9)]
	[CachedScanResults(RefRangeStart = 332783, RefRangeEnd = 332792, XrefRangeStart = 332736, XrefRangeEnd = 332783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetParticleTurbulence()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_SetParticleTurbulence_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06009041 RID: 36929 RVA: 0x002FA3AC File Offset: 0x002F85AC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 332792, XrefRangeEnd = 332819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Awake_Private_Void_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06009042 RID: 36930 RVA: 0x002FA3F0 File Offset: 0x002F85F0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 332819, XrefRangeEnd = 332847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Int32_PDM_6(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06009043 RID: 36931 RVA: 0x002FA444 File Offset: 0x002F8644
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 332847, XrefRangeEnd = 332856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_13()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_PDM_13, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06009044 RID: 36932 RVA: 0x002FA488 File Offset: 0x002F8688
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 332856, XrefRangeEnd = 332862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_GameObject_Color_Single_Single_PDM_5(GameObject param_1, Color param_2, float param_3, float param_4)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_GameObject_Color_Single_Single_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06009046 RID: 36934 RVA: 0x002FA568 File Offset: 0x002F8768
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 332893, RefRangeEnd = 332895, XrefRangeStart = 332866, XrefRangeEnd = 332893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_ObjectNPublicArEIUnique_ObjectNPublicArEIUnique_ObjectPublicArEIIEObBNVeCDKJObBNUnique_Int32_Object1PublicSiGIVoKBObIBVeFNCAObUnique_Object1PublicSiGIOOObIBVeNMKFObIBUnique_Single_Boolean_0(ParticleAnimation.ObjectNPublicArEIUnique param_1, ParticleAnimation.ObjectNPublicArEIUnique param_2, ObjectPublicArEIIEObBNVeCDKJObBNUnique param_3, int param_4, Object1PublicSiGIVoKBObIBVeFNCAObUnique param_5, Object1PublicSiGIOOObIBVeNMKFObIBUnique param_6, float param_7, bool param_8 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_5);
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_6);
		ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_7;
		ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_8;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_ObjectNPublicArEIUnique_ObjectNPublicArEIUnique_ObjectPublicArEIIEObBNVeCDKJObBNUnique_Int32_Object1PublicSiGIVoKBObIBVeFNCAObUnique_Object1PublicSiGIOOObIBVeNMKFObIBUnique_Single_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06009047 RID: 36935 RVA: 0x002FA65C File Offset: 0x002F885C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 332896, RefRangeEnd = 332897, XrefRangeStart = 332895, XrefRangeEnd = 332896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float GetEmitFire(float param_1, int param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_GetEmitFire_Public_Single_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06009048 RID: 36936 RVA: 0x002FA6D4 File Offset: 0x002F88D4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 332897, XrefRangeEnd = 332909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_9()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06009049 RID: 36937 RVA: 0x002FA718 File Offset: 0x002F8918
	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 332960, RefRangeEnd = 332965, XrefRangeStart = 332909, XrefRangeEnd = 332960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_10()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600904A RID: 36938 RVA: 0x002FA75C File Offset: 0x002F895C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 332983, RefRangeEnd = 332984, XrefRangeStart = 332965, XrefRangeEnd = 332983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetVisualEffectEmitterPositions()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_SetVisualEffectEmitterPositions_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600904B RID: 36939 RVA: 0x002FA7A0 File Offset: 0x002F89A0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 332984, XrefRangeEnd = 333002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_11()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600904C RID: 36940 RVA: 0x002FA7E4 File Offset: 0x002F89E4
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 333034, RefRangeEnd = 333035, XrefRangeStart = 333002, XrefRangeEnd = 333034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_Single_Single_EmitParams_Int32_Single_Single_Single_byref_ValueTypeNPrivateSealedPaIntoIntoUnique_PDM_2(float param_1, float param_2, ParticleSystem.EmitParams param_3, int param_4, float param_5, float param_6, float param_7, ref ParticleAnimation.ValueTypeNPrivateSealedPaIntoIntoUnique A_8)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_7;
		ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(A_8);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_Single_Single_EmitParams_Int32_Single_Single_Single_byref_ValueTypeNPrivateSealedPaIntoIntoUnique_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600904D RID: 36941 RVA: 0x002FA8C4 File Offset: 0x002F8AC4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 333035, XrefRangeEnd = 333036, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_Single_Int32_PDM_8(float param_1, int param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Single_Single_Int32_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600904E RID: 36942 RVA: 0x002FA93C File Offset: 0x002F8B3C
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 333056, RefRangeEnd = 333059, XrefRangeStart = 333036, XrefRangeEnd = 333056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ComputeBuffer Method_Private_ComputeBuffer_ComputeShader_Int32_Array_Array_Array_0(ComputeShader param_1, int param_2, Array param_3, Array param_4, Array param_5)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_4);
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_5);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_ComputeBuffer_ComputeShader_Int32_Array_Array_Array_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ComputeBuffer>(intPtr3) : null;
	}

	// Token: 0x0600904F RID: 36943 RVA: 0x002FAA04 File Offset: 0x002F8C04
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 333059, XrefRangeEnd = 333084, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_14()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_PDM_14, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06009050 RID: 36944 RVA: 0x002FAA48 File Offset: 0x002F8C48
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 333084, XrefRangeEnd = 333088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Method_Private_Static_Void_ParticleAnimation_PDM_2(ParticleAnimation param_0)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_Static_Void_ParticleAnimation_PDM_2, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06009051 RID: 36945 RVA: 0x002FAA94 File Offset: 0x002F8C94
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_4()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06009052 RID: 36946 RVA: 0x002FAAD8 File Offset: 0x002F8CD8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 333088, XrefRangeEnd = 333093, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_12()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_12, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06009053 RID: 36947 RVA: 0x002FAB1C File Offset: 0x002F8D1C
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_5()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06009054 RID: 36948 RVA: 0x002FAB60 File Offset: 0x002F8D60
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 333093, XrefRangeEnd = 333121, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Int32_PDM_7(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06009055 RID: 36949 RVA: 0x002FABB4 File Offset: 0x002F8DB4
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 333202, RefRangeEnd = 333205, XrefRangeStart = 333121, XrefRangeEnd = 333202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_6()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06009056 RID: 36950 RVA: 0x002FABF8 File Offset: 0x002F8DF8
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 333259, RefRangeEnd = 333261, XrefRangeStart = 333205, XrefRangeEnd = 333259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_13()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_13, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06009057 RID: 36951 RVA: 0x002FAC3C File Offset: 0x002F8E3C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 333261, XrefRangeEnd = 333288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_ObjectNPublicArEIUnique_ObjectNPublicArEIUnique_ObjectPublicArEIIEObBNVeCDKJObBNUnique_Int32_Object1PublicSiGIVoKBObIBVeFNCAObUnique_Object1PublicSiGIOOObIBVeNMKFObIBUnique_Single_Boolean_PDM_6(ParticleAnimation.ObjectNPublicArEIUnique param_1, ParticleAnimation.ObjectNPublicArEIUnique param_2, ObjectPublicArEIIEObBNVeCDKJObBNUnique param_3, int param_4, Object1PublicSiGIVoKBObIBVeFNCAObUnique param_5, Object1PublicSiGIOOObIBVeNMKFObIBUnique param_6, float param_7, bool param_8 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_5);
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_6);
		ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_7;
		ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_8;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_ObjectNPublicArEIUnique_ObjectNPublicArEIUnique_ObjectPublicArEIIEObBNVeCDKJObBNUnique_Int32_Object1PublicSiGIVoKBObIBVeFNCAObUnique_Object1PublicSiGIOOObIBVeNMKFObIBUnique_Single_Boolean_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06009058 RID: 36952 RVA: 0x002FAD30 File Offset: 0x002F8F30
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 333288, XrefRangeEnd = 333297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Update_Private_Void_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06009059 RID: 36953 RVA: 0x002FAD74 File Offset: 0x002F8F74
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 331758, RefRangeEnd = 331761, XrefRangeStart = 331758, XrefRangeEnd = 331761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Private_Single_Int32_1(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_Single_Int32_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600905A RID: 36954 RVA: 0x002FADD8 File Offset: 0x002F8FD8
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 333317, RefRangeEnd = 333318, XrefRangeStart = 333297, XrefRangeEnd = 333317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ComputeBuffer Method_Private_ComputeBuffer_ComputeShader_Int32_Array_Array_Array_PDM_3(ComputeShader param_1, int param_2, Array param_3, Array param_4, Array param_5)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_4);
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_5);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_ComputeBuffer_ComputeShader_Int32_Array_Array_Array_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ComputeBuffer>(intPtr3) : null;
	}

	// Token: 0x0600905B RID: 36955 RVA: 0x002FAEA0 File Offset: 0x002F90A0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 333318, XrefRangeEnd = 333327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_15()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_PDM_15, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600905C RID: 36956 RVA: 0x002FAEE4 File Offset: 0x002F90E4
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void FixedUpdate()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_FixedUpdate_Private_Void_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600905D RID: 36957 RVA: 0x002FAF28 File Offset: 0x002F9128
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 333327, XrefRangeEnd = 333382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Int32_Single_Single_Single_Single_Single_Single_Single_Single_Color_PDM_2(int param_1, float param_2, float param_3, float param_4, float param_5, float param_6, float param_7, float param_8, float param_9, Color param_10)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_7;
		ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_8;
		ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_9;
		ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_10;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_Int32_Single_Single_Single_Single_Single_Single_Single_Single_Color_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600905E RID: 36958 RVA: 0x002FB02C File Offset: 0x002F922C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 333382, XrefRangeEnd = 333387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_PDM_7()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x0600905F RID: 36959 RVA: 0x002FB084 File Offset: 0x002F9284
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 333387, XrefRangeEnd = 333391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Method_Private_Static_Void_ParticleAnimation_PDM_3(ParticleAnimation param_0)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_Static_Void_ParticleAnimation_PDM_3, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06009060 RID: 36960 RVA: 0x002FB0D0 File Offset: 0x002F92D0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 333391, XrefRangeEnd = 333502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Single_PDM_2(float param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06009061 RID: 36961 RVA: 0x002FB124 File Offset: 0x002F9324
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 333610, RefRangeEnd = 333612, XrefRangeStart = 333502, XrefRangeEnd = 333610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Single_PDM_3(float param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06009062 RID: 36962 RVA: 0x002FB178 File Offset: 0x002F9378
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_7()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06009063 RID: 36963 RVA: 0x002FB1BC File Offset: 0x002F93BC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 333612, XrefRangeEnd = 333617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_14()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_14, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06009064 RID: 36964 RVA: 0x002FB200 File Offset: 0x002F9400
	[CallerCount(0)]
	public unsafe void Method_Public_Void_PDM_15()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_15, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06009065 RID: 36965 RVA: 0x002FB244 File Offset: 0x002F9444
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 333618, RefRangeEnd = 333619, XrefRangeStart = 333617, XrefRangeEnd = 333618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float GetEmitParticle(float param_1, int param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.NativeMethodInfoPtr_GetEmitParticle_Public_Single_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06009066 RID: 36966 RVA: 0x002FB2BC File Offset: 0x002F94BC
	// Note: this type is marked as 'beforefieldinit'.
	static ParticleAnimation()
	{
		Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "ParticleAnimation");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr);
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Static_ParticleAnimation_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "JOHCOGCAEAK");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Static_ParticleAnimation_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "<HOLNFGBMPDC>k__BackingField");
		ParticleAnimation.NativeFieldInfoPtr_ParticlesSystem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "ParticlesSystem");
		ParticleAnimation.NativeFieldInfoPtr_SmokeSystem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "SmokeSystem");
		ParticleAnimation.NativeFieldInfoPtr_SceneSingleton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "SceneSingleton");
		ParticleAnimation.NativeFieldInfoPtr_MIDIControl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "MIDIControl");
		ParticleAnimation.NativeFieldInfoPtr_UIManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "UIManager");
		ParticleAnimation.NativeFieldInfoPtr_NoteAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "NoteAnimation");
		ParticleAnimation.NativeFieldInfoPtr_KeyboardAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "KeyboardAnimation");
		ParticleAnimation.NativeFieldInfoPtr_keyboard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "keyboard");
		ParticleAnimation.NativeFieldInfoPtr_keys = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "keys");
		ParticleAnimation.NativeFieldInfoPtr_keysBase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "keysBase");
		ParticleAnimation.NativeFieldInfoPtr_pianoKeysList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "pianoKeysList");
		ParticleAnimation.NativeFieldInfoPtr_pianoKeysBaseList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "pianoKeysBaseList");
		ParticleAnimation.NativeFieldInfoPtr_pianoKeyMaterials = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "pianoKeyMaterials");
		ParticleAnimation.NativeFieldInfoPtr_pianoKeyBaseMaterials = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "pianoKeyBaseMaterials");
		ParticleAnimation.NativeFieldInfoPtr_keyboard2D = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "keyboard2D");
		ParticleAnimation.NativeFieldInfoPtr_keys2D = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "keys2D");
		ParticleAnimation.NativeFieldInfoPtr_keysBase2D = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "keysBase2D");
		ParticleAnimation.NativeFieldInfoPtr_keyboardContainer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "keyboardContainer");
		ParticleAnimation.NativeFieldInfoPtr_keyboardEmitters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "keyboardEmitters");
		ParticleAnimation.NativeFieldInfoPtr_keyboardSaber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "keyboardSaber");
		ParticleAnimation.NativeFieldInfoPtr_keyboardSaberRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "keyboardSaberRenderer");
		ParticleAnimation.NativeFieldInfoPtr_keyboardEmittersVFX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "keyboardEmittersVFX");
		ParticleAnimation.NativeFieldInfoPtr_ParticleEffect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "ParticleEffect");
		ParticleAnimation.NativeFieldInfoPtr_ParticleEffectPropertyBinder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "ParticleEffectPropertyBinder");
		ParticleAnimation.NativeFieldInfoPtr_EmitterPositions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "EmitterPositions");
		ParticleAnimation.NativeFieldInfoPtr_keyboardOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "keyboardOn");
		ParticleAnimation.NativeFieldInfoPtr_keyboardLightsOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "keyboardLightsOn");
		ParticleAnimation.NativeFieldInfoPtr_keyboardEmittersOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "keyboardEmittersOn");
		ParticleAnimation.NativeFieldInfoPtr_minimumOnAlpha = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "minimumOnAlpha");
		ParticleAnimation.NativeFieldInfoPtr_keyboardTop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "keyboardTop");
		ParticleAnimation.NativeFieldInfoPtr_EmissionRandom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "EmissionRandom");
		ParticleAnimation.NativeFieldInfoPtr_MainParticleSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "MainParticleSize");
		ParticleAnimation.NativeFieldInfoPtr_SmokeParticleSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "SmokeParticleSize");
		ParticleAnimation.NativeFieldInfoPtr_FireParticleSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "FireParticleSize");
		ParticleAnimation.NativeFieldInfoPtr_RayParticleSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "RayParticleSize");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "OMACOHJAILN");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "NPNDIGNJFIB");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "OJHPPBNHACH");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "IFNMFAPJHIE");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "LCCEGAFKFPC");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "NGHFEKCOANE");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "FOIIEHKHMNB");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "FHHNMOLFHOE");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "AKOEAPJCMLB");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "FAKOAFJJEDL");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "HHHMHAELAIA");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "MKONFEOLFAK");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "KJMPBHGBOBA");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "JFGEKEDJCDE");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "PDAILEPGLHG");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_14 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "HLGEMLKPGGC");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_15 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "PKCPJPNIOFM");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "HAFGKDCEOFL");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_17 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "PEAFMDAFAPL");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "BOOLKCFDJEC");
		ParticleAnimation.NativeFieldInfoPtr_lastStreakletEmit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "lastStreakletEmit");
		ParticleAnimation.NativeFieldInfoPtr_MainParticlesCPUObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "MainParticlesCPUObject");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_List_1_Vector4_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "IANFBLMIAAL");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_List_1_Vector4_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "PGGHOLBDFIA");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_List_1_Vector4_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "GCPHHFFFPLL");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_List_1_Vector4_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "HACKICNKMFE");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "KCLCMHFEJHE");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "PKAICFJOPOC");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_18 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "NBBHGLOKFLH");
		ParticleAnimation.NativeFieldInfoPtr_ParticleNoiseShader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "ParticleNoiseShader");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "PNDDHMBIMON");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "JHPLGIAHOPB");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "BOBODDKMAHL");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "JGMCDDCGMKF");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "KGACHAEHPOM");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "DNOFECGPCPI");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "DFAIMCMCGKA");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "OHIDADIFOOG");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "HHOHCNNFPNF");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "PHOMIPKJCPB");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "HEGEDPEJKPN");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_14 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "OMCHBCCLLEE");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_15 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "POCNDOOODNJ");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "HFLLEDNPCHM");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_17 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "CFANLKEJNNP");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_18 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "HOEPIPFJMGC");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_19 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "IDJCBMDKBFE");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_20 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "DFDFLEHPAEG");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_21 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "OOKECPBKAEI");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_22 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "FDMLNBAFPGJ");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_23 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "KFDLIMDIGMC");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_24 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "FDJKEFEMFAL");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_25 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "KNBAPHFFFJB");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_26 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "NLJIPODLGJB");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_27 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "GEBAIGMEDIP");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_28 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "KMJMELDJPPB");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_29 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "CPHKFKGFDAI");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_30 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "ACKEGKMMCCI");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Dictionary_2_Int32_ComputeBuffer_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "DIPOHONEJBK");
		ParticleAnimation.NativeFieldInfoPtr_multiplePositionBinder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "multiplePositionBinder");
		ParticleAnimation.NativeFieldInfoPtr_multipleColorBinder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "multipleColorBinder");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_19 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "GECCNGFIHHO");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_20 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "KGIPJFJAEIB");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_21 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "FNFALNCNMGA");
		ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_22 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "EPNIBBFEGBN");
		ParticleAnimation.NativeFieldInfoPtr_ParticleAdditiveMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "ParticleAdditiveMaterial");
		ParticleAnimation.NativeFieldInfoPtr_SmokeFireAlphaMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "SmokeFireAlphaMaterial");
		ParticleAnimation.NativeFieldInfoPtr_SmokeFireAdditiveMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "SmokeFireAdditiveMaterial");
		ParticleAnimation.NativeMethodInfoPtr_LayoutKeyboardEmitters_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685866);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685867);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685868);
		ParticleAnimation.NativeMethodInfoPtr_SetParticleCustomData_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685869);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685870);
		ParticleAnimation.NativeMethodInfoPtr_ClearParticles_Public_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685871);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_Static_Void_ParticleAnimation_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685872);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685873);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685874);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685875);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685876);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_ObjectNPublicArEIUnique_ObjectNPublicArEIUnique_ObjectPublicArEIIEObBNVeCDKJObBNUnique_Int32_Object1PublicSiGIVoKBObIBVeFNCAObUnique_Object1PublicSiGIOOObIBVeNMKFObIBUnique_Single_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685877);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_Single_Single_EmitParams_Int32_Single_Single_Single_byref_ValueTypeNPrivateSealedPaIntoIntoUnique_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685878);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Static_ParticleAnimation_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685879);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685880);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Single_Single_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685881);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685882);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685883);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685884);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_ObjectNPublicArEIUnique_ObjectNPublicArEIUnique_ObjectPublicArEIIEObBNVeCDKJObBNUnique_Int32_Object1PublicSiGIVoKBObIBVeFNCAObUnique_Object1PublicSiGIOOObIBVeNMKFObIBUnique_Single_Boolean_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685885);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Single_Single_Int32_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685886);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685887);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685888);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685889);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_ComputeBuffer_ComputeShader_Int32_Array_Array_Array_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685890);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_ComputeBuffer_Int32_Int32_EnumNPrivateSealedvakIkOkI5vkOUnique_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685891);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_GameObject_Color_Single_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685892);
		ParticleAnimation.NativeMethodInfoPtr_SetParticleTurbulenceFactor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685893);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685894);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_ComputeBuffer_ComputeShader_Int32_Array_Array_Array_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685895);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685896);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_ObjectNPublicArEIUnique_ObjectNPublicArEIUnique_ObjectPublicArEIIEObBNVeCDKJObBNUnique_Int32_Object1PublicSiGIVoKBObIBVeFNCAObUnique_Object1PublicSiGIOOObIBVeNMKFObIBUnique_Single_Boolean_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685897);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685898);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Single_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685899);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685900);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_Int32_Single_Single_Single_Single_Single_Single_Single_Single_Color_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685901);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_ComputeBuffer_ComputeShader_Int32_Array_Array_Array_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685902);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Single_Int32_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685903);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685904);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685905);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_ComputeBuffer_Int32_Int32_EnumNPrivateSealedvakIkOkI5vkOUnique_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685906);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Single_Int32_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685907);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685908);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685909);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Single_Single_Int32_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685910);
		ParticleAnimation.NativeMethodInfoPtr_SetParticlePosition_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685911);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685912);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685913);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Single_Single_Int32_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685914);
		ParticleAnimation.NativeMethodInfoPtr_EmitParticles_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685915);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_GameObject_Color_Single_Single_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685916);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Single_Single_Int32_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685917);
		ParticleAnimation.NativeMethodInfoPtr_EmitParticlesVFX_Public_Void_Int32_Single_Single_Single_Single_Single_Single_Single_Single_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685918);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685919);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_ComputeBuffer_Int32_Int32_EnumNPrivateSealedvakIkOkI5vkOUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685920);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685921);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_ObjectNPublicArEIUnique_ObjectNPublicArEIUnique_ObjectPublicArEIIEObBNVeCDKJObBNUnique_Int32_Object1PublicSiGIVoKBObIBVeFNCAObUnique_Object1PublicSiGIOOObIBVeNMKFObIBUnique_Single_Boolean_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685922);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685923);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685924);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Single_Single_Int32_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685925);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_ComputeBuffer_Int32_Int32_EnumNPrivateSealedvakIkOkI5vkOUnique_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685926);
		ParticleAnimation.NativeMethodInfoPtr_Start_Private_Void_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685927);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685928);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_Int32_Single_Single_Single_Single_Single_Single_Single_Single_Color_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685929);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Single_Int32_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685930);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Single_Int32_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685931);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Single_Single_Int32_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685932);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Single_Int32_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685933);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685934);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685935);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685936);
		ParticleAnimation.NativeMethodInfoPtr_SetSmokeCustomData_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685937);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_ObjectNPublicArEIUnique_ObjectNPublicArEIUnique_ObjectPublicArEIIEObBNVeCDKJObBNUnique_Int32_Object1PublicSiGIVoKBObIBVeFNCAObUnique_Object1PublicSiGIOOObIBVeNMKFObIBUnique_Single_Boolean_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685938);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_GameObject_Color_Single_Single_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685939);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Single_Int32_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685940);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_Single_Single_EmitParams_Int32_Single_Single_Single_byref_ValueTypeNPrivateSealedPaIntoIntoUnique_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685941);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Single_Single_Int32_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685942);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685943);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_GameObject_Color_Single_Single_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685944);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685945);
		ParticleAnimation.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685946);
		ParticleAnimation.NativeMethodInfoPtr_SetKeyboardEmitterColor_Public_Void_GameObject_Color_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685947);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Static_ParticleAnimation_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685948);
		ParticleAnimation.NativeMethodInfoPtr_SetParticleCountFactor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685949);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685950);
		ParticleAnimation.NativeMethodInfoPtr_GetParticleRand_Public_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685951);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_Single_Single_EmitParams_Int32_Single_Single_Single_byref_ValueTypeNPrivateSealedPaIntoIntoUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685952);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_Static_Void_ParticleAnimation_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685953);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685954);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685955);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685956);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_PDM_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685957);
		ParticleAnimation.NativeMethodInfoPtr_get_Instance_Public_Static_get_ParticleAnimation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685958);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_ObjectNPublicArEIUnique_ObjectNPublicArEIUnique_ObjectPublicArEIIEObBNVeCDKJObBNUnique_Int32_Object1PublicSiGIVoKBObIBVeFNCAObUnique_Object1PublicSiGIOOObIBVeNMKFObIBUnique_Single_Boolean_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685959);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_GameObject_Color_Single_Single_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685960);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685961);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685962);
		ParticleAnimation.NativeMethodInfoPtr_SetEmitterProperties_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685963);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685964);
		ParticleAnimation.NativeMethodInfoPtr_SetParticleTurbulence_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685965);
		ParticleAnimation.NativeMethodInfoPtr_Awake_Private_Void_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685966);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685967);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_PDM_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685968);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_GameObject_Color_Single_Single_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685969);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_Static_set_Void_ParticleAnimation_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685970);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_ObjectNPublicArEIUnique_ObjectNPublicArEIUnique_ObjectPublicArEIIEObBNVeCDKJObBNUnique_Int32_Object1PublicSiGIVoKBObIBVeFNCAObUnique_Object1PublicSiGIOOObIBVeNMKFObIBUnique_Single_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685971);
		ParticleAnimation.NativeMethodInfoPtr_GetEmitFire_Public_Single_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685972);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685973);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685974);
		ParticleAnimation.NativeMethodInfoPtr_SetVisualEffectEmitterPositions_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685975);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685976);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_Single_Single_EmitParams_Int32_Single_Single_Single_byref_ValueTypeNPrivateSealedPaIntoIntoUnique_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685977);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Single_Single_Int32_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685978);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_ComputeBuffer_ComputeShader_Int32_Array_Array_Array_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685979);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_PDM_14 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685980);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_Static_Void_ParticleAnimation_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685981);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685982);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685983);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685984);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685985);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685986);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685987);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_ObjectNPublicArEIUnique_ObjectNPublicArEIUnique_ObjectPublicArEIIEObBNVeCDKJObBNUnique_Int32_Object1PublicSiGIVoKBObIBVeFNCAObUnique_Object1PublicSiGIOOObIBVeNMKFObIBUnique_Single_Boolean_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685988);
		ParticleAnimation.NativeMethodInfoPtr_Update_Private_Void_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685989);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_Single_Int32_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685990);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_ComputeBuffer_ComputeShader_Int32_Array_Array_Array_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685991);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_PDM_15 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685992);
		ParticleAnimation.NativeMethodInfoPtr_FixedUpdate_Private_Void_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685993);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_Int32_Single_Single_Single_Single_Single_Single_Single_Single_Color_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685994);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685995);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_Static_Void_ParticleAnimation_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685996);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685997);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685998);
		ParticleAnimation.NativeMethodInfoPtr_Method_Private_Void_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100685999);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_14 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100686000);
		ParticleAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_15 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100686001);
		ParticleAnimation.NativeMethodInfoPtr_GetEmitParticle_Public_Single_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, 100686002);
	}

	// Token: 0x06009067 RID: 36967 RVA: 0x000057FC File Offset: 0x000039FC
	public ParticleAnimation(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17001C64 RID: 7268
	// (get) Token: 0x06009068 RID: 36968 RVA: 0x002FC5D4 File Offset: 0x002FA7D4
	// (set) Token: 0x06009069 RID: 36969 RVA: 0x002FC5FF File Offset: 0x002FA7FF
	public unsafe static ParticleAnimation field_Private_Static_ParticleAnimation_0
	{
		get
		{
			IntPtr intPtr;
			IL2CPP.il2cpp_field_static_get_value(ParticleAnimation.NativeFieldInfoPtr_field_Private_Static_ParticleAnimation_0, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParticleAnimation>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(ParticleAnimation.NativeFieldInfoPtr_field_Private_Static_ParticleAnimation_0, IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001C65 RID: 7269
	// (get) Token: 0x0600906A RID: 36970 RVA: 0x002FC614 File Offset: 0x002FA814
	// (set) Token: 0x0600906B RID: 36971 RVA: 0x002FC63F File Offset: 0x002FA83F
	public unsafe static ParticleAnimation field_Private_Static_ParticleAnimation_1
	{
		get
		{
			IntPtr intPtr;
			IL2CPP.il2cpp_field_static_get_value(ParticleAnimation.NativeFieldInfoPtr_field_Private_Static_ParticleAnimation_1, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParticleAnimation>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(ParticleAnimation.NativeFieldInfoPtr_field_Private_Static_ParticleAnimation_1, IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001C66 RID: 7270
	// (get) Token: 0x0600906C RID: 36972 RVA: 0x002FC654 File Offset: 0x002FA854
	// (set) Token: 0x0600906D RID: 36973 RVA: 0x002FC688 File Offset: 0x002FA888
	public unsafe ParticleSystem ParticlesSystem
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_ParticlesSystem);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParticleSystem>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_ParticlesSystem), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001C67 RID: 7271
	// (get) Token: 0x0600906E RID: 36974 RVA: 0x002FC6B0 File Offset: 0x002FA8B0
	// (set) Token: 0x0600906F RID: 36975 RVA: 0x002FC6E4 File Offset: 0x002FA8E4
	public unsafe ParticleSystem SmokeSystem
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_SmokeSystem);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParticleSystem>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_SmokeSystem), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001C68 RID: 7272
	// (get) Token: 0x06009070 RID: 36976 RVA: 0x002FC70C File Offset: 0x002FA90C
	// (set) Token: 0x06009071 RID: 36977 RVA: 0x002FC740 File Offset: 0x002FA940
	public unsafe SceneSingleton SceneSingleton
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_SceneSingleton);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneSingleton>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_SceneSingleton), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001C69 RID: 7273
	// (get) Token: 0x06009072 RID: 36978 RVA: 0x002FC768 File Offset: 0x002FA968
	// (set) Token: 0x06009073 RID: 36979 RVA: 0x002FC79C File Offset: 0x002FA99C
	public unsafe MIDIControl MIDIControl
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_MIDIControl);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MIDIControl>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_MIDIControl), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001C6A RID: 7274
	// (get) Token: 0x06009074 RID: 36980 RVA: 0x002FC7C4 File Offset: 0x002FA9C4
	// (set) Token: 0x06009075 RID: 36981 RVA: 0x002FC7F8 File Offset: 0x002FA9F8
	public unsafe UIManager UIManager
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_UIManager);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<UIManager>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_UIManager), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001C6B RID: 7275
	// (get) Token: 0x06009076 RID: 36982 RVA: 0x002FC820 File Offset: 0x002FAA20
	// (set) Token: 0x06009077 RID: 36983 RVA: 0x002FC854 File Offset: 0x002FAA54
	public unsafe NoteAnimation NoteAnimation
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_NoteAnimation);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<NoteAnimation>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_NoteAnimation), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001C6C RID: 7276
	// (get) Token: 0x06009078 RID: 36984 RVA: 0x002FC87C File Offset: 0x002FAA7C
	// (set) Token: 0x06009079 RID: 36985 RVA: 0x002FC8B0 File Offset: 0x002FAAB0
	public unsafe KeyboardAnimation KeyboardAnimation
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_KeyboardAnimation);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<KeyboardAnimation>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_KeyboardAnimation), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001C6D RID: 7277
	// (get) Token: 0x0600907A RID: 36986 RVA: 0x002FC8D8 File Offset: 0x002FAAD8
	// (set) Token: 0x0600907B RID: 36987 RVA: 0x002FC90C File Offset: 0x002FAB0C
	public unsafe GameObject keyboard
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_keyboard);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_keyboard), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001C6E RID: 7278
	// (get) Token: 0x0600907C RID: 36988 RVA: 0x002FC934 File Offset: 0x002FAB34
	// (set) Token: 0x0600907D RID: 36989 RVA: 0x002FC968 File Offset: 0x002FAB68
	public unsafe GameObject keys
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_keys);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_keys), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001C6F RID: 7279
	// (get) Token: 0x0600907E RID: 36990 RVA: 0x002FC990 File Offset: 0x002FAB90
	// (set) Token: 0x0600907F RID: 36991 RVA: 0x002FC9C4 File Offset: 0x002FABC4
	public unsafe GameObject keysBase
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_keysBase);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_keysBase), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001C70 RID: 7280
	// (get) Token: 0x06009080 RID: 36992 RVA: 0x002FC9EC File Offset: 0x002FABEC
	// (set) Token: 0x06009081 RID: 36993 RVA: 0x002FCA20 File Offset: 0x002FAC20
	public unsafe List<GameObject> pianoKeysList
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_pianoKeysList);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<GameObject>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_pianoKeysList), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001C71 RID: 7281
	// (get) Token: 0x06009082 RID: 36994 RVA: 0x002FCA48 File Offset: 0x002FAC48
	// (set) Token: 0x06009083 RID: 36995 RVA: 0x002FCA7C File Offset: 0x002FAC7C
	public unsafe List<GameObject> pianoKeysBaseList
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_pianoKeysBaseList);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<GameObject>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_pianoKeysBaseList), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001C72 RID: 7282
	// (get) Token: 0x06009084 RID: 36996 RVA: 0x002FCAA4 File Offset: 0x002FACA4
	// (set) Token: 0x06009085 RID: 36997 RVA: 0x002FCAD8 File Offset: 0x002FACD8
	public unsafe List<Material> pianoKeyMaterials
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_pianoKeyMaterials);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Material>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_pianoKeyMaterials), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001C73 RID: 7283
	// (get) Token: 0x06009086 RID: 36998 RVA: 0x002FCB00 File Offset: 0x002FAD00
	// (set) Token: 0x06009087 RID: 36999 RVA: 0x002FCB34 File Offset: 0x002FAD34
	public unsafe List<Material> pianoKeyBaseMaterials
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_pianoKeyBaseMaterials);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Material>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_pianoKeyBaseMaterials), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001C74 RID: 7284
	// (get) Token: 0x06009088 RID: 37000 RVA: 0x002FCB5C File Offset: 0x002FAD5C
	// (set) Token: 0x06009089 RID: 37001 RVA: 0x002FCB90 File Offset: 0x002FAD90
	public unsafe GameObject keyboard2D
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_keyboard2D);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_keyboard2D), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001C75 RID: 7285
	// (get) Token: 0x0600908A RID: 37002 RVA: 0x002FCBB8 File Offset: 0x002FADB8
	// (set) Token: 0x0600908B RID: 37003 RVA: 0x002FCBEC File Offset: 0x002FADEC
	public unsafe GameObject keys2D
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_keys2D);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_keys2D), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001C76 RID: 7286
	// (get) Token: 0x0600908C RID: 37004 RVA: 0x002FCC14 File Offset: 0x002FAE14
	// (set) Token: 0x0600908D RID: 37005 RVA: 0x002FCC48 File Offset: 0x002FAE48
	public unsafe GameObject keysBase2D
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_keysBase2D);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_keysBase2D), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001C77 RID: 7287
	// (get) Token: 0x0600908E RID: 37006 RVA: 0x002FCC70 File Offset: 0x002FAE70
	// (set) Token: 0x0600908F RID: 37007 RVA: 0x002FCCA4 File Offset: 0x002FAEA4
	public unsafe GameObject keyboardContainer
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_keyboardContainer);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_keyboardContainer), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001C78 RID: 7288
	// (get) Token: 0x06009090 RID: 37008 RVA: 0x002FCCCC File Offset: 0x002FAECC
	// (set) Token: 0x06009091 RID: 37009 RVA: 0x002FCD00 File Offset: 0x002FAF00
	public unsafe GameObject keyboardEmitters
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_keyboardEmitters);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_keyboardEmitters), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001C79 RID: 7289
	// (get) Token: 0x06009092 RID: 37010 RVA: 0x002FCD28 File Offset: 0x002FAF28
	// (set) Token: 0x06009093 RID: 37011 RVA: 0x002FCD5C File Offset: 0x002FAF5C
	public unsafe GameObject keyboardSaber
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_keyboardSaber);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_keyboardSaber), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001C7A RID: 7290
	// (get) Token: 0x06009094 RID: 37012 RVA: 0x002FCD84 File Offset: 0x002FAF84
	// (set) Token: 0x06009095 RID: 37013 RVA: 0x002FCDB8 File Offset: 0x002FAFB8
	public unsafe MeshRenderer keyboardSaberRenderer
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_keyboardSaberRenderer);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshRenderer>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_keyboardSaberRenderer), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001C7B RID: 7291
	// (get) Token: 0x06009096 RID: 37014 RVA: 0x002FCDE0 File Offset: 0x002FAFE0
	// (set) Token: 0x06009097 RID: 37015 RVA: 0x002FCE14 File Offset: 0x002FB014
	public unsafe GameObject keyboardEmittersVFX
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_keyboardEmittersVFX);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_keyboardEmittersVFX), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001C7C RID: 7292
	// (get) Token: 0x06009098 RID: 37016 RVA: 0x002FCE3C File Offset: 0x002FB03C
	// (set) Token: 0x06009099 RID: 37017 RVA: 0x002FCE70 File Offset: 0x002FB070
	public unsafe VisualEffect ParticleEffect
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_ParticleEffect);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualEffect>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_ParticleEffect), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001C7D RID: 7293
	// (get) Token: 0x0600909A RID: 37018 RVA: 0x002FCE98 File Offset: 0x002FB098
	// (set) Token: 0x0600909B RID: 37019 RVA: 0x002FCECC File Offset: 0x002FB0CC
	public unsafe VFXPropertyBinder ParticleEffectPropertyBinder
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_ParticleEffectPropertyBinder);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<VFXPropertyBinder>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_ParticleEffectPropertyBinder), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001C7E RID: 7294
	// (get) Token: 0x0600909C RID: 37020 RVA: 0x002FCEF4 File Offset: 0x002FB0F4
	// (set) Token: 0x0600909D RID: 37021 RVA: 0x002FCF28 File Offset: 0x002FB128
	public unsafe GameObject EmitterPositions
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_EmitterPositions);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_EmitterPositions), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001C7F RID: 7295
	// (get) Token: 0x0600909E RID: 37022 RVA: 0x002FCF50 File Offset: 0x002FB150
	// (set) Token: 0x0600909F RID: 37023 RVA: 0x002FCF78 File Offset: 0x002FB178
	public unsafe bool keyboardOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_keyboardOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_keyboardOn)) = value;
		}
	}

	// Token: 0x17001C80 RID: 7296
	// (get) Token: 0x060090A0 RID: 37024 RVA: 0x002FCF9C File Offset: 0x002FB19C
	// (set) Token: 0x060090A1 RID: 37025 RVA: 0x002FCFC4 File Offset: 0x002FB1C4
	public unsafe bool keyboardLightsOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_keyboardLightsOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_keyboardLightsOn)) = value;
		}
	}

	// Token: 0x17001C81 RID: 7297
	// (get) Token: 0x060090A2 RID: 37026 RVA: 0x002FCFE8 File Offset: 0x002FB1E8
	// (set) Token: 0x060090A3 RID: 37027 RVA: 0x002FD010 File Offset: 0x002FB210
	public unsafe bool keyboardEmittersOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_keyboardEmittersOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_keyboardEmittersOn)) = value;
		}
	}

	// Token: 0x17001C82 RID: 7298
	// (get) Token: 0x060090A4 RID: 37028 RVA: 0x002FD034 File Offset: 0x002FB234
	// (set) Token: 0x060090A5 RID: 37029 RVA: 0x002FD05C File Offset: 0x002FB25C
	public unsafe float minimumOnAlpha
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_minimumOnAlpha);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_minimumOnAlpha)) = value;
		}
	}

	// Token: 0x17001C83 RID: 7299
	// (get) Token: 0x060090A6 RID: 37030 RVA: 0x002FD080 File Offset: 0x002FB280
	// (set) Token: 0x060090A7 RID: 37031 RVA: 0x002FD0A8 File Offset: 0x002FB2A8
	public unsafe float keyboardTop
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_keyboardTop);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_keyboardTop)) = value;
		}
	}

	// Token: 0x17001C84 RID: 7300
	// (get) Token: 0x060090A8 RID: 37032 RVA: 0x002FD0CC File Offset: 0x002FB2CC
	// (set) Token: 0x060090A9 RID: 37033 RVA: 0x002FD100 File Offset: 0x002FB300
	public unsafe Il2CppObjectBase EmissionRandom
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_EmissionRandom);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppObjectBase>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_EmissionRandom), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001C85 RID: 7301
	// (get) Token: 0x060090AA RID: 37034 RVA: 0x002FD128 File Offset: 0x002FB328
	// (set) Token: 0x060090AB RID: 37035 RVA: 0x002FD150 File Offset: 0x002FB350
	public unsafe float MainParticleSize
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_MainParticleSize);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_MainParticleSize)) = value;
		}
	}

	// Token: 0x17001C86 RID: 7302
	// (get) Token: 0x060090AC RID: 37036 RVA: 0x002FD174 File Offset: 0x002FB374
	// (set) Token: 0x060090AD RID: 37037 RVA: 0x002FD19C File Offset: 0x002FB39C
	public unsafe float SmokeParticleSize
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_SmokeParticleSize);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_SmokeParticleSize)) = value;
		}
	}

	// Token: 0x17001C87 RID: 7303
	// (get) Token: 0x060090AE RID: 37038 RVA: 0x002FD1C0 File Offset: 0x002FB3C0
	// (set) Token: 0x060090AF RID: 37039 RVA: 0x002FD1E8 File Offset: 0x002FB3E8
	public unsafe float FireParticleSize
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_FireParticleSize);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_FireParticleSize)) = value;
		}
	}

	// Token: 0x17001C88 RID: 7304
	// (get) Token: 0x060090B0 RID: 37040 RVA: 0x002FD20C File Offset: 0x002FB40C
	// (set) Token: 0x060090B1 RID: 37041 RVA: 0x002FD234 File Offset: 0x002FB434
	public unsafe float RayParticleSize
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_RayParticleSize);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_RayParticleSize)) = value;
		}
	}

	// Token: 0x17001C89 RID: 7305
	// (get) Token: 0x060090B2 RID: 37042 RVA: 0x002FD258 File Offset: 0x002FB458
	// (set) Token: 0x060090B3 RID: 37043 RVA: 0x002FD280 File Offset: 0x002FB480
	public unsafe int field_Private_Int32_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
		}
	}

	// Token: 0x17001C8A RID: 7306
	// (get) Token: 0x060090B4 RID: 37044 RVA: 0x002FD2A4 File Offset: 0x002FB4A4
	// (set) Token: 0x060090B5 RID: 37045 RVA: 0x002FD2CC File Offset: 0x002FB4CC
	public unsafe float field_Private_Single_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_0)) = value;
		}
	}

	// Token: 0x17001C8B RID: 7307
	// (get) Token: 0x060090B6 RID: 37046 RVA: 0x002FD2F0 File Offset: 0x002FB4F0
	// (set) Token: 0x060090B7 RID: 37047 RVA: 0x002FD318 File Offset: 0x002FB518
	public unsafe float field_Private_Single_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_1);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_1)) = value;
		}
	}

	// Token: 0x17001C8C RID: 7308
	// (get) Token: 0x060090B8 RID: 37048 RVA: 0x002FD33C File Offset: 0x002FB53C
	// (set) Token: 0x060090B9 RID: 37049 RVA: 0x002FD364 File Offset: 0x002FB564
	public unsafe float field_Private_Single_2
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_2);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_2)) = value;
		}
	}

	// Token: 0x17001C8D RID: 7309
	// (get) Token: 0x060090BA RID: 37050 RVA: 0x002FD388 File Offset: 0x002FB588
	// (set) Token: 0x060090BB RID: 37051 RVA: 0x002FD3B0 File Offset: 0x002FB5B0
	public unsafe float field_Private_Single_3
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_3);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_3)) = value;
		}
	}

	// Token: 0x17001C8E RID: 7310
	// (get) Token: 0x060090BC RID: 37052 RVA: 0x002FD3D4 File Offset: 0x002FB5D4
	// (set) Token: 0x060090BD RID: 37053 RVA: 0x002FD3FC File Offset: 0x002FB5FC
	public unsafe float field_Private_Single_4
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_4);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_4)) = value;
		}
	}

	// Token: 0x17001C8F RID: 7311
	// (get) Token: 0x060090BE RID: 37054 RVA: 0x002FD420 File Offset: 0x002FB620
	// (set) Token: 0x060090BF RID: 37055 RVA: 0x002FD448 File Offset: 0x002FB648
	public unsafe float field_Private_Single_5
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_5);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_5)) = value;
		}
	}

	// Token: 0x17001C90 RID: 7312
	// (get) Token: 0x060090C0 RID: 37056 RVA: 0x002FD46C File Offset: 0x002FB66C
	// (set) Token: 0x060090C1 RID: 37057 RVA: 0x002FD494 File Offset: 0x002FB694
	public unsafe float field_Private_Single_6
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_6);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_6)) = value;
		}
	}

	// Token: 0x17001C91 RID: 7313
	// (get) Token: 0x060090C2 RID: 37058 RVA: 0x002FD4B8 File Offset: 0x002FB6B8
	// (set) Token: 0x060090C3 RID: 37059 RVA: 0x002FD4E0 File Offset: 0x002FB6E0
	public unsafe float field_Private_Single_7
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_7);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_7)) = value;
		}
	}

	// Token: 0x17001C92 RID: 7314
	// (get) Token: 0x060090C4 RID: 37060 RVA: 0x002FD504 File Offset: 0x002FB704
	// (set) Token: 0x060090C5 RID: 37061 RVA: 0x002FD52C File Offset: 0x002FB72C
	public unsafe float field_Private_Single_8
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_8);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_8)) = value;
		}
	}

	// Token: 0x17001C93 RID: 7315
	// (get) Token: 0x060090C6 RID: 37062 RVA: 0x002FD550 File Offset: 0x002FB750
	// (set) Token: 0x060090C7 RID: 37063 RVA: 0x002FD578 File Offset: 0x002FB778
	public unsafe float field_Private_Single_9
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_9);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_9)) = value;
		}
	}

	// Token: 0x17001C94 RID: 7316
	// (get) Token: 0x060090C8 RID: 37064 RVA: 0x002FD59C File Offset: 0x002FB79C
	// (set) Token: 0x060090C9 RID: 37065 RVA: 0x002FD5C4 File Offset: 0x002FB7C4
	public unsafe float field_Private_Single_10
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_10);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_10)) = value;
		}
	}

	// Token: 0x17001C95 RID: 7317
	// (get) Token: 0x060090CA RID: 37066 RVA: 0x002FD5E8 File Offset: 0x002FB7E8
	// (set) Token: 0x060090CB RID: 37067 RVA: 0x002FD610 File Offset: 0x002FB810
	public unsafe float field_Private_Single_11
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_11);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_11)) = value;
		}
	}

	// Token: 0x17001C96 RID: 7318
	// (get) Token: 0x060090CC RID: 37068 RVA: 0x002FD634 File Offset: 0x002FB834
	// (set) Token: 0x060090CD RID: 37069 RVA: 0x002FD65C File Offset: 0x002FB85C
	public unsafe float field_Private_Single_12
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_12);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_12)) = value;
		}
	}

	// Token: 0x17001C97 RID: 7319
	// (get) Token: 0x060090CE RID: 37070 RVA: 0x002FD680 File Offset: 0x002FB880
	// (set) Token: 0x060090CF RID: 37071 RVA: 0x002FD6A8 File Offset: 0x002FB8A8
	public unsafe float field_Private_Single_13
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_13);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_13)) = value;
		}
	}

	// Token: 0x17001C98 RID: 7320
	// (get) Token: 0x060090D0 RID: 37072 RVA: 0x002FD6CC File Offset: 0x002FB8CC
	// (set) Token: 0x060090D1 RID: 37073 RVA: 0x002FD6F4 File Offset: 0x002FB8F4
	public unsafe float field_Private_Single_14
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_14);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_14)) = value;
		}
	}

	// Token: 0x17001C99 RID: 7321
	// (get) Token: 0x060090D2 RID: 37074 RVA: 0x002FD718 File Offset: 0x002FB918
	// (set) Token: 0x060090D3 RID: 37075 RVA: 0x002FD740 File Offset: 0x002FB940
	public unsafe float field_Private_Single_15
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_15);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_15)) = value;
		}
	}

	// Token: 0x17001C9A RID: 7322
	// (get) Token: 0x060090D4 RID: 37076 RVA: 0x002FD764 File Offset: 0x002FB964
	// (set) Token: 0x060090D5 RID: 37077 RVA: 0x002FD78C File Offset: 0x002FB98C
	public unsafe float field_Private_Single_16
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_16);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_16)) = value;
		}
	}

	// Token: 0x17001C9B RID: 7323
	// (get) Token: 0x060090D6 RID: 37078 RVA: 0x002FD7B0 File Offset: 0x002FB9B0
	// (set) Token: 0x060090D7 RID: 37079 RVA: 0x002FD7D8 File Offset: 0x002FB9D8
	public unsafe float field_Private_Single_17
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_17);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_17)) = value;
		}
	}

	// Token: 0x17001C9C RID: 7324
	// (get) Token: 0x060090D8 RID: 37080 RVA: 0x002FD7FC File Offset: 0x002FB9FC
	// (set) Token: 0x060090D9 RID: 37081 RVA: 0x002FD824 File Offset: 0x002FBA24
	public unsafe int field_Private_Int32_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_1);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
		}
	}

	// Token: 0x17001C9D RID: 7325
	// (get) Token: 0x060090DA RID: 37082 RVA: 0x002FD848 File Offset: 0x002FBA48
	// (set) Token: 0x060090DB RID: 37083 RVA: 0x002FD870 File Offset: 0x002FBA70
	public unsafe float lastStreakletEmit
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_lastStreakletEmit);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_lastStreakletEmit)) = value;
		}
	}

	// Token: 0x17001C9E RID: 7326
	// (get) Token: 0x060090DC RID: 37084 RVA: 0x002FD894 File Offset: 0x002FBA94
	// (set) Token: 0x060090DD RID: 37085 RVA: 0x002FD8C8 File Offset: 0x002FBAC8
	public unsafe GameObject MainParticlesCPUObject
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_MainParticlesCPUObject);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_MainParticlesCPUObject), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001C9F RID: 7327
	// (get) Token: 0x060090DE RID: 37086 RVA: 0x002FD8F0 File Offset: 0x002FBAF0
	// (set) Token: 0x060090DF RID: 37087 RVA: 0x002FD924 File Offset: 0x002FBB24
	public unsafe List<Vector4> field_Private_List_1_Vector4_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_List_1_Vector4_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Vector4>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_List_1_Vector4_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001CA0 RID: 7328
	// (get) Token: 0x060090E0 RID: 37088 RVA: 0x002FD94C File Offset: 0x002FBB4C
	// (set) Token: 0x060090E1 RID: 37089 RVA: 0x002FD980 File Offset: 0x002FBB80
	public unsafe List<Vector4> field_Private_List_1_Vector4_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_List_1_Vector4_1);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Vector4>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_List_1_Vector4_1), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001CA1 RID: 7329
	// (get) Token: 0x060090E2 RID: 37090 RVA: 0x002FD9A8 File Offset: 0x002FBBA8
	// (set) Token: 0x060090E3 RID: 37091 RVA: 0x002FD9DC File Offset: 0x002FBBDC
	public unsafe List<Vector4> field_Private_List_1_Vector4_2
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_List_1_Vector4_2);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Vector4>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_List_1_Vector4_2), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001CA2 RID: 7330
	// (get) Token: 0x060090E4 RID: 37092 RVA: 0x002FDA04 File Offset: 0x002FBC04
	// (set) Token: 0x060090E5 RID: 37093 RVA: 0x002FDA38 File Offset: 0x002FBC38
	public unsafe List<Vector4> field_Private_List_1_Vector4_3
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_List_1_Vector4_3);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Vector4>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_List_1_Vector4_3), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001CA3 RID: 7331
	// (get) Token: 0x060090E6 RID: 37094 RVA: 0x002FDA60 File Offset: 0x002FBC60
	// (set) Token: 0x060090E7 RID: 37095 RVA: 0x002FDA88 File Offset: 0x002FBC88
	public unsafe int field_Private_Int32_2
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_2);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_2)) = value;
		}
	}

	// Token: 0x17001CA4 RID: 7332
	// (get) Token: 0x060090E8 RID: 37096 RVA: 0x002FDAAC File Offset: 0x002FBCAC
	// (set) Token: 0x060090E9 RID: 37097 RVA: 0x002FDAD4 File Offset: 0x002FBCD4
	public unsafe int field_Private_Int32_3
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_3);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_3)) = value;
		}
	}

	// Token: 0x17001CA5 RID: 7333
	// (get) Token: 0x060090EA RID: 37098 RVA: 0x002FDAF8 File Offset: 0x002FBCF8
	// (set) Token: 0x060090EB RID: 37099 RVA: 0x002FDB20 File Offset: 0x002FBD20
	public unsafe float field_Private_Single_18
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_18);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_18)) = value;
		}
	}

	// Token: 0x17001CA6 RID: 7334
	// (get) Token: 0x060090EC RID: 37100 RVA: 0x002FDB44 File Offset: 0x002FBD44
	// (set) Token: 0x060090ED RID: 37101 RVA: 0x002FDB78 File Offset: 0x002FBD78
	public unsafe ComputeShader ParticleNoiseShader
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_ParticleNoiseShader);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<ComputeShader>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_ParticleNoiseShader), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001CA7 RID: 7335
	// (get) Token: 0x060090EE RID: 37102 RVA: 0x002FDBA0 File Offset: 0x002FBDA0
	// (set) Token: 0x060090EF RID: 37103 RVA: 0x002FDBC8 File Offset: 0x002FBDC8
	public unsafe bool field_Private_Boolean_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Boolean_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
		}
	}

	// Token: 0x17001CA8 RID: 7336
	// (get) Token: 0x060090F0 RID: 37104 RVA: 0x002FDBEC File Offset: 0x002FBDEC
	// (set) Token: 0x060090F1 RID: 37105 RVA: 0x002FDC14 File Offset: 0x002FBE14
	public unsafe int field_Private_Int32_4
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_4);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_4)) = value;
		}
	}

	// Token: 0x17001CA9 RID: 7337
	// (get) Token: 0x060090F2 RID: 37106 RVA: 0x002FDC38 File Offset: 0x002FBE38
	// (set) Token: 0x060090F3 RID: 37107 RVA: 0x002FDC60 File Offset: 0x002FBE60
	public unsafe int field_Private_Int32_5
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_5);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_5)) = value;
		}
	}

	// Token: 0x17001CAA RID: 7338
	// (get) Token: 0x060090F4 RID: 37108 RVA: 0x002FDC84 File Offset: 0x002FBE84
	// (set) Token: 0x060090F5 RID: 37109 RVA: 0x002FDCAC File Offset: 0x002FBEAC
	public unsafe int field_Private_Int32_6
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_6);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_6)) = value;
		}
	}

	// Token: 0x17001CAB RID: 7339
	// (get) Token: 0x060090F6 RID: 37110 RVA: 0x002FDCD0 File Offset: 0x002FBED0
	// (set) Token: 0x060090F7 RID: 37111 RVA: 0x002FDCF8 File Offset: 0x002FBEF8
	public unsafe int field_Private_Int32_7
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_7);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_7)) = value;
		}
	}

	// Token: 0x17001CAC RID: 7340
	// (get) Token: 0x060090F8 RID: 37112 RVA: 0x002FDD1C File Offset: 0x002FBF1C
	// (set) Token: 0x060090F9 RID: 37113 RVA: 0x002FDD44 File Offset: 0x002FBF44
	public unsafe int field_Private_Int32_8
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_8);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_8)) = value;
		}
	}

	// Token: 0x17001CAD RID: 7341
	// (get) Token: 0x060090FA RID: 37114 RVA: 0x002FDD68 File Offset: 0x002FBF68
	// (set) Token: 0x060090FB RID: 37115 RVA: 0x002FDD90 File Offset: 0x002FBF90
	public unsafe int field_Private_Int32_9
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_9);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_9)) = value;
		}
	}

	// Token: 0x17001CAE RID: 7342
	// (get) Token: 0x060090FC RID: 37116 RVA: 0x002FDDB4 File Offset: 0x002FBFB4
	// (set) Token: 0x060090FD RID: 37117 RVA: 0x002FDDDC File Offset: 0x002FBFDC
	public unsafe int field_Private_Int32_10
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_10);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_10)) = value;
		}
	}

	// Token: 0x17001CAF RID: 7343
	// (get) Token: 0x060090FE RID: 37118 RVA: 0x002FDE00 File Offset: 0x002FC000
	// (set) Token: 0x060090FF RID: 37119 RVA: 0x002FDE28 File Offset: 0x002FC028
	public unsafe int field_Private_Int32_11
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_11);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_11)) = value;
		}
	}

	// Token: 0x17001CB0 RID: 7344
	// (get) Token: 0x06009100 RID: 37120 RVA: 0x002FDE4C File Offset: 0x002FC04C
	// (set) Token: 0x06009101 RID: 37121 RVA: 0x002FDE74 File Offset: 0x002FC074
	public unsafe int field_Private_Int32_12
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_12);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_12)) = value;
		}
	}

	// Token: 0x17001CB1 RID: 7345
	// (get) Token: 0x06009102 RID: 37122 RVA: 0x002FDE98 File Offset: 0x002FC098
	// (set) Token: 0x06009103 RID: 37123 RVA: 0x002FDEC0 File Offset: 0x002FC0C0
	public unsafe int field_Private_Int32_13
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_13);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_13)) = value;
		}
	}

	// Token: 0x17001CB2 RID: 7346
	// (get) Token: 0x06009104 RID: 37124 RVA: 0x002FDEE4 File Offset: 0x002FC0E4
	// (set) Token: 0x06009105 RID: 37125 RVA: 0x002FDF0C File Offset: 0x002FC10C
	public unsafe int field_Private_Int32_14
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_14);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_14)) = value;
		}
	}

	// Token: 0x17001CB3 RID: 7347
	// (get) Token: 0x06009106 RID: 37126 RVA: 0x002FDF30 File Offset: 0x002FC130
	// (set) Token: 0x06009107 RID: 37127 RVA: 0x002FDF58 File Offset: 0x002FC158
	public unsafe int field_Private_Int32_15
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_15);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_15)) = value;
		}
	}

	// Token: 0x17001CB4 RID: 7348
	// (get) Token: 0x06009108 RID: 37128 RVA: 0x002FDF7C File Offset: 0x002FC17C
	// (set) Token: 0x06009109 RID: 37129 RVA: 0x002FDFA4 File Offset: 0x002FC1A4
	public unsafe int field_Private_Int32_16
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_16);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_16)) = value;
		}
	}

	// Token: 0x17001CB5 RID: 7349
	// (get) Token: 0x0600910A RID: 37130 RVA: 0x002FDFC8 File Offset: 0x002FC1C8
	// (set) Token: 0x0600910B RID: 37131 RVA: 0x002FDFF0 File Offset: 0x002FC1F0
	public unsafe int field_Private_Int32_17
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_17);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_17)) = value;
		}
	}

	// Token: 0x17001CB6 RID: 7350
	// (get) Token: 0x0600910C RID: 37132 RVA: 0x002FE014 File Offset: 0x002FC214
	// (set) Token: 0x0600910D RID: 37133 RVA: 0x002FE03C File Offset: 0x002FC23C
	public unsafe int field_Private_Int32_18
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_18);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_18)) = value;
		}
	}

	// Token: 0x17001CB7 RID: 7351
	// (get) Token: 0x0600910E RID: 37134 RVA: 0x002FE060 File Offset: 0x002FC260
	// (set) Token: 0x0600910F RID: 37135 RVA: 0x002FE088 File Offset: 0x002FC288
	public unsafe int field_Private_Int32_19
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_19);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_19)) = value;
		}
	}

	// Token: 0x17001CB8 RID: 7352
	// (get) Token: 0x06009110 RID: 37136 RVA: 0x002FE0AC File Offset: 0x002FC2AC
	// (set) Token: 0x06009111 RID: 37137 RVA: 0x002FE0D4 File Offset: 0x002FC2D4
	public unsafe int field_Private_Int32_20
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_20);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_20)) = value;
		}
	}

	// Token: 0x17001CB9 RID: 7353
	// (get) Token: 0x06009112 RID: 37138 RVA: 0x002FE0F8 File Offset: 0x002FC2F8
	// (set) Token: 0x06009113 RID: 37139 RVA: 0x002FE120 File Offset: 0x002FC320
	public unsafe int field_Private_Int32_21
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_21);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_21)) = value;
		}
	}

	// Token: 0x17001CBA RID: 7354
	// (get) Token: 0x06009114 RID: 37140 RVA: 0x002FE144 File Offset: 0x002FC344
	// (set) Token: 0x06009115 RID: 37141 RVA: 0x002FE16C File Offset: 0x002FC36C
	public unsafe int field_Private_Int32_22
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_22);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_22)) = value;
		}
	}

	// Token: 0x17001CBB RID: 7355
	// (get) Token: 0x06009116 RID: 37142 RVA: 0x002FE190 File Offset: 0x002FC390
	// (set) Token: 0x06009117 RID: 37143 RVA: 0x002FE1B8 File Offset: 0x002FC3B8
	public unsafe int field_Private_Int32_23
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_23);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_23)) = value;
		}
	}

	// Token: 0x17001CBC RID: 7356
	// (get) Token: 0x06009118 RID: 37144 RVA: 0x002FE1DC File Offset: 0x002FC3DC
	// (set) Token: 0x06009119 RID: 37145 RVA: 0x002FE204 File Offset: 0x002FC404
	public unsafe int field_Private_Int32_24
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_24);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_24)) = value;
		}
	}

	// Token: 0x17001CBD RID: 7357
	// (get) Token: 0x0600911A RID: 37146 RVA: 0x002FE228 File Offset: 0x002FC428
	// (set) Token: 0x0600911B RID: 37147 RVA: 0x002FE250 File Offset: 0x002FC450
	public unsafe int field_Private_Int32_25
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_25);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_25)) = value;
		}
	}

	// Token: 0x17001CBE RID: 7358
	// (get) Token: 0x0600911C RID: 37148 RVA: 0x002FE274 File Offset: 0x002FC474
	// (set) Token: 0x0600911D RID: 37149 RVA: 0x002FE29C File Offset: 0x002FC49C
	public unsafe int field_Private_Int32_26
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_26);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_26)) = value;
		}
	}

	// Token: 0x17001CBF RID: 7359
	// (get) Token: 0x0600911E RID: 37150 RVA: 0x002FE2C0 File Offset: 0x002FC4C0
	// (set) Token: 0x0600911F RID: 37151 RVA: 0x002FE2E8 File Offset: 0x002FC4E8
	public unsafe int field_Private_Int32_27
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_27);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_27)) = value;
		}
	}

	// Token: 0x17001CC0 RID: 7360
	// (get) Token: 0x06009120 RID: 37152 RVA: 0x002FE30C File Offset: 0x002FC50C
	// (set) Token: 0x06009121 RID: 37153 RVA: 0x002FE334 File Offset: 0x002FC534
	public unsafe int field_Private_Int32_28
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_28);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_28)) = value;
		}
	}

	// Token: 0x17001CC1 RID: 7361
	// (get) Token: 0x06009122 RID: 37154 RVA: 0x002FE358 File Offset: 0x002FC558
	// (set) Token: 0x06009123 RID: 37155 RVA: 0x002FE380 File Offset: 0x002FC580
	public unsafe int field_Private_Int32_29
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_29);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_29)) = value;
		}
	}

	// Token: 0x17001CC2 RID: 7362
	// (get) Token: 0x06009124 RID: 37156 RVA: 0x002FE3A4 File Offset: 0x002FC5A4
	// (set) Token: 0x06009125 RID: 37157 RVA: 0x002FE3CC File Offset: 0x002FC5CC
	public unsafe int field_Private_Int32_30
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_30);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Int32_30)) = value;
		}
	}

	// Token: 0x17001CC3 RID: 7363
	// (get) Token: 0x06009126 RID: 37158 RVA: 0x002FE3F0 File Offset: 0x002FC5F0
	// (set) Token: 0x06009127 RID: 37159 RVA: 0x002FE424 File Offset: 0x002FC624
	public unsafe Dictionary<int, ComputeBuffer> field_Private_Dictionary_2_Int32_ComputeBuffer_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Dictionary_2_Int32_ComputeBuffer_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, ComputeBuffer>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Dictionary_2_Int32_ComputeBuffer_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001CC4 RID: 7364
	// (get) Token: 0x06009128 RID: 37160 RVA: 0x002FE44C File Offset: 0x002FC64C
	// (set) Token: 0x06009129 RID: 37161 RVA: 0x002FE480 File Offset: 0x002FC680
	public unsafe CustomMultiplePositionBinder multiplePositionBinder
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_multiplePositionBinder);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<CustomMultiplePositionBinder>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_multiplePositionBinder), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001CC5 RID: 7365
	// (get) Token: 0x0600912A RID: 37162 RVA: 0x002FE4A8 File Offset: 0x002FC6A8
	// (set) Token: 0x0600912B RID: 37163 RVA: 0x002FE4DC File Offset: 0x002FC6DC
	public unsafe CustomMultipleColorBinder multipleColorBinder
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_multipleColorBinder);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<CustomMultipleColorBinder>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_multipleColorBinder), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001CC6 RID: 7366
	// (get) Token: 0x0600912C RID: 37164 RVA: 0x002FE504 File Offset: 0x002FC704
	// (set) Token: 0x0600912D RID: 37165 RVA: 0x002FE52C File Offset: 0x002FC72C
	public unsafe float field_Private_Single_19
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_19);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_19)) = value;
		}
	}

	// Token: 0x17001CC7 RID: 7367
	// (get) Token: 0x0600912E RID: 37166 RVA: 0x002FE550 File Offset: 0x002FC750
	// (set) Token: 0x0600912F RID: 37167 RVA: 0x002FE578 File Offset: 0x002FC778
	public unsafe float field_Private_Single_20
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_20);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_20)) = value;
		}
	}

	// Token: 0x17001CC8 RID: 7368
	// (get) Token: 0x06009130 RID: 37168 RVA: 0x002FE59C File Offset: 0x002FC79C
	// (set) Token: 0x06009131 RID: 37169 RVA: 0x002FE5C4 File Offset: 0x002FC7C4
	public unsafe float field_Private_Single_21
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_21);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_21)) = value;
		}
	}

	// Token: 0x17001CC9 RID: 7369
	// (get) Token: 0x06009132 RID: 37170 RVA: 0x002FE5E8 File Offset: 0x002FC7E8
	// (set) Token: 0x06009133 RID: 37171 RVA: 0x002FE610 File Offset: 0x002FC810
	public unsafe float field_Private_Single_22
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_22);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_field_Private_Single_22)) = value;
		}
	}

	// Token: 0x17001CCA RID: 7370
	// (get) Token: 0x06009134 RID: 37172 RVA: 0x002FE634 File Offset: 0x002FC834
	// (set) Token: 0x06009135 RID: 37173 RVA: 0x002FE668 File Offset: 0x002FC868
	public unsafe Material ParticleAdditiveMaterial
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_ParticleAdditiveMaterial);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_ParticleAdditiveMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001CCB RID: 7371
	// (get) Token: 0x06009136 RID: 37174 RVA: 0x002FE690 File Offset: 0x002FC890
	// (set) Token: 0x06009137 RID: 37175 RVA: 0x002FE6C4 File Offset: 0x002FC8C4
	public unsafe Material SmokeFireAlphaMaterial
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_SmokeFireAlphaMaterial);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_SmokeFireAlphaMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001CCC RID: 7372
	// (get) Token: 0x06009138 RID: 37176 RVA: 0x002FE6EC File Offset: 0x002FC8EC
	// (set) Token: 0x06009139 RID: 37177 RVA: 0x002FE720 File Offset: 0x002FC920
	public unsafe Material SmokeFireAdditiveMaterial
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_SmokeFireAdditiveMaterial);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.NativeFieldInfoPtr_SmokeFireAdditiveMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x04007478 RID: 29816
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_ParticleAnimation_0;

	// Token: 0x04007479 RID: 29817
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_ParticleAnimation_1;

	// Token: 0x0400747A RID: 29818
	private static readonly IntPtr NativeFieldInfoPtr_ParticlesSystem;

	// Token: 0x0400747B RID: 29819
	private static readonly IntPtr NativeFieldInfoPtr_SmokeSystem;

	// Token: 0x0400747C RID: 29820
	private static readonly IntPtr NativeFieldInfoPtr_SceneSingleton;

	// Token: 0x0400747D RID: 29821
	private static readonly IntPtr NativeFieldInfoPtr_MIDIControl;

	// Token: 0x0400747E RID: 29822
	private static readonly IntPtr NativeFieldInfoPtr_UIManager;

	// Token: 0x0400747F RID: 29823
	private static readonly IntPtr NativeFieldInfoPtr_NoteAnimation;

	// Token: 0x04007480 RID: 29824
	private static readonly IntPtr NativeFieldInfoPtr_KeyboardAnimation;

	// Token: 0x04007481 RID: 29825
	private static readonly IntPtr NativeFieldInfoPtr_keyboard;

	// Token: 0x04007482 RID: 29826
	private static readonly IntPtr NativeFieldInfoPtr_keys;

	// Token: 0x04007483 RID: 29827
	private static readonly IntPtr NativeFieldInfoPtr_keysBase;

	// Token: 0x04007484 RID: 29828
	private static readonly IntPtr NativeFieldInfoPtr_pianoKeysList;

	// Token: 0x04007485 RID: 29829
	private static readonly IntPtr NativeFieldInfoPtr_pianoKeysBaseList;

	// Token: 0x04007486 RID: 29830
	private static readonly IntPtr NativeFieldInfoPtr_pianoKeyMaterials;

	// Token: 0x04007487 RID: 29831
	private static readonly IntPtr NativeFieldInfoPtr_pianoKeyBaseMaterials;

	// Token: 0x04007488 RID: 29832
	private static readonly IntPtr NativeFieldInfoPtr_keyboard2D;

	// Token: 0x04007489 RID: 29833
	private static readonly IntPtr NativeFieldInfoPtr_keys2D;

	// Token: 0x0400748A RID: 29834
	private static readonly IntPtr NativeFieldInfoPtr_keysBase2D;

	// Token: 0x0400748B RID: 29835
	private static readonly IntPtr NativeFieldInfoPtr_keyboardContainer;

	// Token: 0x0400748C RID: 29836
	private static readonly IntPtr NativeFieldInfoPtr_keyboardEmitters;

	// Token: 0x0400748D RID: 29837
	private static readonly IntPtr NativeFieldInfoPtr_keyboardSaber;

	// Token: 0x0400748E RID: 29838
	private static readonly IntPtr NativeFieldInfoPtr_keyboardSaberRenderer;

	// Token: 0x0400748F RID: 29839
	private static readonly IntPtr NativeFieldInfoPtr_keyboardEmittersVFX;

	// Token: 0x04007490 RID: 29840
	private static readonly IntPtr NativeFieldInfoPtr_ParticleEffect;

	// Token: 0x04007491 RID: 29841
	private static readonly IntPtr NativeFieldInfoPtr_ParticleEffectPropertyBinder;

	// Token: 0x04007492 RID: 29842
	private static readonly IntPtr NativeFieldInfoPtr_EmitterPositions;

	// Token: 0x04007493 RID: 29843
	private static readonly IntPtr NativeFieldInfoPtr_keyboardOn;

	// Token: 0x04007494 RID: 29844
	private static readonly IntPtr NativeFieldInfoPtr_keyboardLightsOn;

	// Token: 0x04007495 RID: 29845
	private static readonly IntPtr NativeFieldInfoPtr_keyboardEmittersOn;

	// Token: 0x04007496 RID: 29846
	private static readonly IntPtr NativeFieldInfoPtr_minimumOnAlpha;

	// Token: 0x04007497 RID: 29847
	private static readonly IntPtr NativeFieldInfoPtr_keyboardTop;

	// Token: 0x04007498 RID: 29848
	private static readonly IntPtr NativeFieldInfoPtr_EmissionRandom;

	// Token: 0x04007499 RID: 29849
	private static readonly IntPtr NativeFieldInfoPtr_MainParticleSize;

	// Token: 0x0400749A RID: 29850
	private static readonly IntPtr NativeFieldInfoPtr_SmokeParticleSize;

	// Token: 0x0400749B RID: 29851
	private static readonly IntPtr NativeFieldInfoPtr_FireParticleSize;

	// Token: 0x0400749C RID: 29852
	private static readonly IntPtr NativeFieldInfoPtr_RayParticleSize;

	// Token: 0x0400749D RID: 29853
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

	// Token: 0x0400749E RID: 29854
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_0;

	// Token: 0x0400749F RID: 29855
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_1;

	// Token: 0x040074A0 RID: 29856
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_2;

	// Token: 0x040074A1 RID: 29857
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_3;

	// Token: 0x040074A2 RID: 29858
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_4;

	// Token: 0x040074A3 RID: 29859
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_5;

	// Token: 0x040074A4 RID: 29860
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_6;

	// Token: 0x040074A5 RID: 29861
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_7;

	// Token: 0x040074A6 RID: 29862
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_8;

	// Token: 0x040074A7 RID: 29863
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_9;

	// Token: 0x040074A8 RID: 29864
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_10;

	// Token: 0x040074A9 RID: 29865
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_11;

	// Token: 0x040074AA RID: 29866
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_12;

	// Token: 0x040074AB RID: 29867
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_13;

	// Token: 0x040074AC RID: 29868
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_14;

	// Token: 0x040074AD RID: 29869
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_15;

	// Token: 0x040074AE RID: 29870
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_16;

	// Token: 0x040074AF RID: 29871
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_17;

	// Token: 0x040074B0 RID: 29872
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

	// Token: 0x040074B1 RID: 29873
	private static readonly IntPtr NativeFieldInfoPtr_lastStreakletEmit;

	// Token: 0x040074B2 RID: 29874
	private static readonly IntPtr NativeFieldInfoPtr_MainParticlesCPUObject;

	// Token: 0x040074B3 RID: 29875
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_List_1_Vector4_0;

	// Token: 0x040074B4 RID: 29876
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_List_1_Vector4_1;

	// Token: 0x040074B5 RID: 29877
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_List_1_Vector4_2;

	// Token: 0x040074B6 RID: 29878
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_List_1_Vector4_3;

	// Token: 0x040074B7 RID: 29879
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_2;

	// Token: 0x040074B8 RID: 29880
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_3;

	// Token: 0x040074B9 RID: 29881
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_18;

	// Token: 0x040074BA RID: 29882
	private static readonly IntPtr NativeFieldInfoPtr_ParticleNoiseShader;

	// Token: 0x040074BB RID: 29883
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

	// Token: 0x040074BC RID: 29884
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_4;

	// Token: 0x040074BD RID: 29885
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_5;

	// Token: 0x040074BE RID: 29886
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_6;

	// Token: 0x040074BF RID: 29887
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_7;

	// Token: 0x040074C0 RID: 29888
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_8;

	// Token: 0x040074C1 RID: 29889
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_9;

	// Token: 0x040074C2 RID: 29890
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_10;

	// Token: 0x040074C3 RID: 29891
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_11;

	// Token: 0x040074C4 RID: 29892
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_12;

	// Token: 0x040074C5 RID: 29893
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_13;

	// Token: 0x040074C6 RID: 29894
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_14;

	// Token: 0x040074C7 RID: 29895
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_15;

	// Token: 0x040074C8 RID: 29896
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_16;

	// Token: 0x040074C9 RID: 29897
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_17;

	// Token: 0x040074CA RID: 29898
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_18;

	// Token: 0x040074CB RID: 29899
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_19;

	// Token: 0x040074CC RID: 29900
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_20;

	// Token: 0x040074CD RID: 29901
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_21;

	// Token: 0x040074CE RID: 29902
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_22;

	// Token: 0x040074CF RID: 29903
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_23;

	// Token: 0x040074D0 RID: 29904
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_24;

	// Token: 0x040074D1 RID: 29905
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_25;

	// Token: 0x040074D2 RID: 29906
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_26;

	// Token: 0x040074D3 RID: 29907
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_27;

	// Token: 0x040074D4 RID: 29908
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_28;

	// Token: 0x040074D5 RID: 29909
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_29;

	// Token: 0x040074D6 RID: 29910
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_30;

	// Token: 0x040074D7 RID: 29911
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Dictionary_2_Int32_ComputeBuffer_0;

	// Token: 0x040074D8 RID: 29912
	private static readonly IntPtr NativeFieldInfoPtr_multiplePositionBinder;

	// Token: 0x040074D9 RID: 29913
	private static readonly IntPtr NativeFieldInfoPtr_multipleColorBinder;

	// Token: 0x040074DA RID: 29914
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_19;

	// Token: 0x040074DB RID: 29915
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_20;

	// Token: 0x040074DC RID: 29916
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_21;

	// Token: 0x040074DD RID: 29917
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_22;

	// Token: 0x040074DE RID: 29918
	private static readonly IntPtr NativeFieldInfoPtr_ParticleAdditiveMaterial;

	// Token: 0x040074DF RID: 29919
	private static readonly IntPtr NativeFieldInfoPtr_SmokeFireAlphaMaterial;

	// Token: 0x040074E0 RID: 29920
	private static readonly IntPtr NativeFieldInfoPtr_SmokeFireAdditiveMaterial;

	// Token: 0x040074E1 RID: 29921
	private static readonly IntPtr NativeMethodInfoPtr_LayoutKeyboardEmitters_Public_Void_0;

	// Token: 0x040074E2 RID: 29922
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_0;

	// Token: 0x040074E3 RID: 29923
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_0;

	// Token: 0x040074E4 RID: 29924
	private static readonly IntPtr NativeMethodInfoPtr_SetParticleCustomData_Public_Void_Int32_0;

	// Token: 0x040074E5 RID: 29925
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_0;

	// Token: 0x040074E6 RID: 29926
	private static readonly IntPtr NativeMethodInfoPtr_ClearParticles_Public_IEnumerator_0;

	// Token: 0x040074E7 RID: 29927
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Void_ParticleAnimation_PDM_0;

	// Token: 0x040074E8 RID: 29928
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_1;

	// Token: 0x040074E9 RID: 29929
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_1;

	// Token: 0x040074EA RID: 29930
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_2;

	// Token: 0x040074EB RID: 29931
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_0;

	// Token: 0x040074EC RID: 29932
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_ObjectNPublicArEIUnique_ObjectNPublicArEIUnique_ObjectPublicArEIIEObBNVeCDKJObBNUnique_Int32_Object1PublicSiGIVoKBObIBVeFNCAObUnique_Object1PublicSiGIOOObIBVeNMKFObIBUnique_Single_Boolean_PDM_0;

	// Token: 0x040074ED RID: 29933
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Single_Single_EmitParams_Int32_Single_Single_Single_byref_ValueTypeNPrivateSealedPaIntoIntoUnique_PDM_0;

	// Token: 0x040074EE RID: 29934
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ParticleAnimation_PDM_0;

	// Token: 0x040074EF RID: 29935
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_0;

	// Token: 0x040074F0 RID: 29936
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_Single_Int32_PDM_0;

	// Token: 0x040074F1 RID: 29937
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_2;

	// Token: 0x040074F2 RID: 29938
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_1;

	// Token: 0x040074F3 RID: 29939
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_2;

	// Token: 0x040074F4 RID: 29940
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_ObjectNPublicArEIUnique_ObjectNPublicArEIUnique_ObjectPublicArEIIEObBNVeCDKJObBNUnique_Int32_Object1PublicSiGIVoKBObIBVeFNCAObUnique_Object1PublicSiGIOOObIBVeNMKFObIBUnique_Single_Boolean_PDM_1;

	// Token: 0x040074F5 RID: 29941
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_Single_Int32_PDM_1;

	// Token: 0x040074F6 RID: 29942
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_3;

	// Token: 0x040074F7 RID: 29943
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_0;

	// Token: 0x040074F8 RID: 29944
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_4;

	// Token: 0x040074F9 RID: 29945
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_ComputeBuffer_ComputeShader_Int32_Array_Array_Array_PDM_0;

	// Token: 0x040074FA RID: 29946
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_ComputeBuffer_Int32_Int32_EnumNPrivateSealedvakIkOkI5vkOUnique_PDM_0;

	// Token: 0x040074FB RID: 29947
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_GameObject_Color_Single_Single_PDM_0;

	// Token: 0x040074FC RID: 29948
	private static readonly IntPtr NativeMethodInfoPtr_SetParticleTurbulenceFactor_Public_Void_0;

	// Token: 0x040074FD RID: 29949
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_3;

	// Token: 0x040074FE RID: 29950
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_ComputeBuffer_ComputeShader_Int32_Array_Array_Array_PDM_1;

	// Token: 0x040074FF RID: 29951
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_1;

	// Token: 0x04007500 RID: 29952
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_ObjectNPublicArEIUnique_ObjectNPublicArEIUnique_ObjectPublicArEIIEObBNVeCDKJObBNUnique_Int32_Object1PublicSiGIVoKBObIBVeFNCAObUnique_Object1PublicSiGIOOObIBVeNMKFObIBUnique_Single_Boolean_PDM_2;

	// Token: 0x04007501 RID: 29953
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_5;

	// Token: 0x04007502 RID: 29954
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_Int32_PDM_0;

	// Token: 0x04007503 RID: 29955
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_6;

	// Token: 0x04007504 RID: 29956
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_Single_Single_Single_Single_Single_Single_Single_Single_Color_PDM_0;

	// Token: 0x04007505 RID: 29957
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_ComputeBuffer_ComputeShader_Int32_Array_Array_Array_PDM_2;

	// Token: 0x04007506 RID: 29958
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_Int32_PDM_1;

	// Token: 0x04007507 RID: 29959
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_1;

	// Token: 0x04007508 RID: 29960
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_1;

	// Token: 0x04007509 RID: 29961
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_ComputeBuffer_Int32_Int32_EnumNPrivateSealedvakIkOkI5vkOUnique_PDM_1;

	// Token: 0x0400750A RID: 29962
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_Int32_PDM_2;

	// Token: 0x0400750B RID: 29963
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_4;

	// Token: 0x0400750C RID: 29964
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_2;

	// Token: 0x0400750D RID: 29965
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_Single_Int32_PDM_2;

	// Token: 0x0400750E RID: 29966
	private static readonly IntPtr NativeMethodInfoPtr_SetParticlePosition_Public_Void_Single_0;

	// Token: 0x0400750F RID: 29967
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Single_Int32_0;

	// Token: 0x04007510 RID: 29968
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_3;

	// Token: 0x04007511 RID: 29969
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_Single_Int32_PDM_3;

	// Token: 0x04007512 RID: 29970
	private static readonly IntPtr NativeMethodInfoPtr_EmitParticles_Public_Void_Single_0;

	// Token: 0x04007513 RID: 29971
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_GameObject_Color_Single_Single_PDM_1;

	// Token: 0x04007514 RID: 29972
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_Single_Int32_PDM_4;

	// Token: 0x04007515 RID: 29973
	private static readonly IntPtr NativeMethodInfoPtr_EmitParticlesVFX_Public_Void_Int32_Single_Single_Single_Single_Single_Single_Single_Single_Color_0;

	// Token: 0x04007516 RID: 29974
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_7;

	// Token: 0x04007517 RID: 29975
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_ComputeBuffer_Int32_Int32_EnumNPrivateSealedvakIkOkI5vkOUnique_0;

	// Token: 0x04007518 RID: 29976
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_4;

	// Token: 0x04007519 RID: 29977
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_ObjectNPublicArEIUnique_ObjectNPublicArEIUnique_ObjectPublicArEIIEObBNVeCDKJObBNUnique_Int32_Object1PublicSiGIVoKBObIBVeFNCAObUnique_Object1PublicSiGIOOObIBVeNMKFObIBUnique_Single_Boolean_PDM_3;

	// Token: 0x0400751A RID: 29978
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_2;

	// Token: 0x0400751B RID: 29979
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_5;

	// Token: 0x0400751C RID: 29980
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_Single_Int32_PDM_5;

	// Token: 0x0400751D RID: 29981
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_ComputeBuffer_Int32_Int32_EnumNPrivateSealedvakIkOkI5vkOUnique_PDM_2;

	// Token: 0x0400751E RID: 29982
	private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_8;

	// Token: 0x0400751F RID: 29983
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_8;

	// Token: 0x04007520 RID: 29984
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_Single_Single_Single_Single_Single_Single_Single_Single_Color_PDM_1;

	// Token: 0x04007521 RID: 29985
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_Int32_PDM_3;

	// Token: 0x04007522 RID: 29986
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_Int32_PDM_4;

	// Token: 0x04007523 RID: 29987
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_Single_Int32_PDM_6;

	// Token: 0x04007524 RID: 29988
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_Int32_PDM_5;

	// Token: 0x04007525 RID: 29989
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_9;

	// Token: 0x04007526 RID: 29990
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_5;

	// Token: 0x04007527 RID: 29991
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_3;

	// Token: 0x04007528 RID: 29992
	private static readonly IntPtr NativeMethodInfoPtr_SetSmokeCustomData_Public_Void_Int32_0;

	// Token: 0x04007529 RID: 29993
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_ObjectNPublicArEIUnique_ObjectNPublicArEIUnique_ObjectPublicArEIIEObBNVeCDKJObBNUnique_Int32_Object1PublicSiGIVoKBObIBVeFNCAObUnique_Object1PublicSiGIOOObIBVeNMKFObIBUnique_Single_Boolean_PDM_4;

	// Token: 0x0400752A RID: 29994
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_GameObject_Color_Single_Single_PDM_2;

	// Token: 0x0400752B RID: 29995
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_Int32_PDM_6;

	// Token: 0x0400752C RID: 29996
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Single_Single_EmitParams_Int32_Single_Single_Single_byref_ValueTypeNPrivateSealedPaIntoIntoUnique_PDM_1;

	// Token: 0x0400752D RID: 29997
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_Single_Int32_PDM_7;

	// Token: 0x0400752E RID: 29998
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_10;

	// Token: 0x0400752F RID: 29999
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_GameObject_Color_Single_Single_PDM_3;

	// Token: 0x04007530 RID: 30000
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_4;

	// Token: 0x04007531 RID: 30001
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x04007532 RID: 30002
	private static readonly IntPtr NativeMethodInfoPtr_SetKeyboardEmitterColor_Public_Void_GameObject_Color_Single_Single_0;

	// Token: 0x04007533 RID: 30003
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ParticleAnimation_PDM_1;

	// Token: 0x04007534 RID: 30004
	private static readonly IntPtr NativeMethodInfoPtr_SetParticleCountFactor_Public_Void_0;

	// Token: 0x04007535 RID: 30005
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_5;

	// Token: 0x04007536 RID: 30006
	private static readonly IntPtr NativeMethodInfoPtr_GetParticleRand_Public_Single_Int32_0;

	// Token: 0x04007537 RID: 30007
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Single_Single_EmitParams_Int32_Single_Single_Single_byref_ValueTypeNPrivateSealedPaIntoIntoUnique_0;

	// Token: 0x04007538 RID: 30008
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Void_ParticleAnimation_PDM_1;

	// Token: 0x04007539 RID: 30009
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_6;

	// Token: 0x0400753A RID: 30010
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_6;

	// Token: 0x0400753B RID: 30011
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_11;

	// Token: 0x0400753C RID: 30012
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_12;

	// Token: 0x0400753D RID: 30013
	private static readonly IntPtr NativeMethodInfoPtr_get_Instance_Public_Static_get_ParticleAnimation_0;

	// Token: 0x0400753E RID: 30014
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_ObjectNPublicArEIUnique_ObjectNPublicArEIUnique_ObjectPublicArEIIEObBNVeCDKJObBNUnique_Int32_Object1PublicSiGIVoKBObIBVeFNCAObUnique_Object1PublicSiGIOOObIBVeNMKFObIBUnique_Single_Boolean_PDM_5;

	// Token: 0x0400753F RID: 30015
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_GameObject_Color_Single_Single_PDM_4;

	// Token: 0x04007540 RID: 30016
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_7;

	// Token: 0x04007541 RID: 30017
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_3;

	// Token: 0x04007542 RID: 30018
	private static readonly IntPtr NativeMethodInfoPtr_SetEmitterProperties_Public_Void_0;

	// Token: 0x04007543 RID: 30019
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_8;

	// Token: 0x04007544 RID: 30020
	private static readonly IntPtr NativeMethodInfoPtr_SetParticleTurbulence_Public_Void_0;

	// Token: 0x04007545 RID: 30021
	private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_8;

	// Token: 0x04007546 RID: 30022
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_6;

	// Token: 0x04007547 RID: 30023
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_13;

	// Token: 0x04007548 RID: 30024
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_GameObject_Color_Single_Single_PDM_5;

	// Token: 0x04007549 RID: 30025
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_set_Void_ParticleAnimation_PDM_0;

	// Token: 0x0400754A RID: 30026
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_ObjectNPublicArEIUnique_ObjectNPublicArEIUnique_ObjectPublicArEIIEObBNVeCDKJObBNUnique_Int32_Object1PublicSiGIVoKBObIBVeFNCAObUnique_Object1PublicSiGIOOObIBVeNMKFObIBUnique_Single_Boolean_0;

	// Token: 0x0400754B RID: 30027
	private static readonly IntPtr NativeMethodInfoPtr_GetEmitFire_Public_Single_Single_Int32_0;

	// Token: 0x0400754C RID: 30028
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_9;

	// Token: 0x0400754D RID: 30029
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_10;

	// Token: 0x0400754E RID: 30030
	private static readonly IntPtr NativeMethodInfoPtr_SetVisualEffectEmitterPositions_Public_Void_0;

	// Token: 0x0400754F RID: 30031
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_11;

	// Token: 0x04007550 RID: 30032
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Single_Single_EmitParams_Int32_Single_Single_Single_byref_ValueTypeNPrivateSealedPaIntoIntoUnique_PDM_2;

	// Token: 0x04007551 RID: 30033
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_Single_Int32_PDM_8;

	// Token: 0x04007552 RID: 30034
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_ComputeBuffer_ComputeShader_Int32_Array_Array_Array_0;

	// Token: 0x04007553 RID: 30035
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_14;

	// Token: 0x04007554 RID: 30036
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Void_ParticleAnimation_PDM_2;

	// Token: 0x04007555 RID: 30037
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_4;

	// Token: 0x04007556 RID: 30038
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_12;

	// Token: 0x04007557 RID: 30039
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_5;

	// Token: 0x04007558 RID: 30040
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_7;

	// Token: 0x04007559 RID: 30041
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_6;

	// Token: 0x0400755A RID: 30042
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_13;

	// Token: 0x0400755B RID: 30043
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_ObjectNPublicArEIUnique_ObjectNPublicArEIUnique_ObjectPublicArEIIEObBNVeCDKJObBNUnique_Int32_Object1PublicSiGIVoKBObIBVeFNCAObUnique_Object1PublicSiGIOOObIBVeNMKFObIBUnique_Single_Boolean_PDM_6;

	// Token: 0x0400755C RID: 30044
	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_8;

	// Token: 0x0400755D RID: 30045
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Single_Int32_1;

	// Token: 0x0400755E RID: 30046
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_ComputeBuffer_ComputeShader_Int32_Array_Array_Array_PDM_3;

	// Token: 0x0400755F RID: 30047
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_15;

	// Token: 0x04007560 RID: 30048
	private static readonly IntPtr NativeMethodInfoPtr_FixedUpdate_Private_Void_8;

	// Token: 0x04007561 RID: 30049
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_Single_Single_Single_Single_Single_Single_Single_Single_Color_PDM_2;

	// Token: 0x04007562 RID: 30050
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_7;

	// Token: 0x04007563 RID: 30051
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Void_ParticleAnimation_PDM_3;

	// Token: 0x04007564 RID: 30052
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_2;

	// Token: 0x04007565 RID: 30053
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_3;

	// Token: 0x04007566 RID: 30054
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_7;

	// Token: 0x04007567 RID: 30055
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_14;

	// Token: 0x04007568 RID: 30056
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_15;

	// Token: 0x04007569 RID: 30057
	private static readonly IntPtr NativeMethodInfoPtr_GetEmitParticle_Public_Single_Single_Int32_0;

	// Token: 0x0200031F RID: 799
	[ObfuscatedName("ParticleAnimation/OONNLHMJENA")]
	public class ObjectNPublicArEIUnique : global::Il2CppSystem.Object
	{
		// Token: 0x0600913A RID: 37178 RVA: 0x002FE748 File Offset: 0x002FC948
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 330518, RefRangeEnd = 330520, XrefRangeStart = 330513, XrefRangeEnd = 330518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParticleAnimation.ObjectNPublicArEIUnique Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_0(Il2CppStructArray<Vector4> param_0)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParticleAnimation.ObjectNPublicArEIUnique>(intPtr3) : null;
			}
		}

		// Token: 0x0600913B RID: 37179 RVA: 0x002FE7A8 File Offset: 0x002FC9A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 330520, XrefRangeEnd = 330525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParticleAnimation.ObjectNPublicArEIUnique Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_1(Il2CppStructArray<Vector4> param_0)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_1, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParticleAnimation.ObjectNPublicArEIUnique>(intPtr3) : null;
			}
		}

		// Token: 0x0600913C RID: 37180 RVA: 0x002FE808 File Offset: 0x002FCA08
		[CallerCount(55)]
		[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Array Method_Public_Virtual_Final_New_Array_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Array_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Array>(intPtr3) : null;
		}

		// Token: 0x0600913D RID: 37181 RVA: 0x002FE860 File Offset: 0x002FCA60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 330525, XrefRangeEnd = 330530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParticleAnimation.ObjectNPublicArEIUnique Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_0(Il2CppObjectBase param_0)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParticleAnimation.ObjectNPublicArEIUnique>(intPtr3) : null;
			}
		}

		// Token: 0x0600913E RID: 37182 RVA: 0x002FE8C0 File Offset: 0x002FCAC0
		[CallerCount(55)]
		[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Array Method_Public_Virtual_Final_New_Array_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Array_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Array>(intPtr3) : null;
		}

		// Token: 0x0600913F RID: 37183 RVA: 0x002FE918 File Offset: 0x002FCB18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 330530, XrefRangeEnd = 330535, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParticleAnimation.ObjectNPublicArEIUnique Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_1(Il2CppObjectBase param_0)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_1, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParticleAnimation.ObjectNPublicArEIUnique>(intPtr3) : null;
			}
		}

		// Token: 0x06009140 RID: 37184 RVA: 0x002FE978 File Offset: 0x002FCB78
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPublicArEIUnique(Il2CppObjectBase param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr__ctor_Public_Void_Il2CppObjectBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06009141 RID: 37185 RVA: 0x002FE9DC File Offset: 0x002FCBDC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 330540, RefRangeEnd = 330542, XrefRangeStart = 330535, XrefRangeEnd = 330540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParticleAnimation.ObjectNPublicArEIUnique Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_2(Il2CppStructArray<Vector4> param_0)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_2, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParticleAnimation.ObjectNPublicArEIUnique>(intPtr3) : null;
			}
		}

		// Token: 0x06009142 RID: 37186 RVA: 0x002FEA3C File Offset: 0x002FCC3C
		[CallerCount(55)]
		[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Array Method_Public_Virtual_Final_New_Array_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Array_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Array>(intPtr3) : null;
		}

		// Token: 0x06009143 RID: 37187 RVA: 0x002FEA94 File Offset: 0x002FCC94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 330542, XrefRangeEnd = 330547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParticleAnimation.ObjectNPublicArEIUnique Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_2(Il2CppObjectBase param_0)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_2, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParticleAnimation.ObjectNPublicArEIUnique>(intPtr3) : null;
			}
		}

		// Token: 0x06009144 RID: 37188 RVA: 0x002FEAF4 File Offset: 0x002FCCF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 330547, XrefRangeEnd = 330552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParticleAnimation.ObjectNPublicArEIUnique Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_3(Il2CppObjectBase param_0)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_3, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParticleAnimation.ObjectNPublicArEIUnique>(intPtr3) : null;
			}
		}

		// Token: 0x06009145 RID: 37189 RVA: 0x002FEB54 File Offset: 0x002FCD54
		[CallerCount(55)]
		[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Array Method_Public_Virtual_Final_New_Array_3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Array_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Array>(intPtr3) : null;
		}

		// Token: 0x06009146 RID: 37190 RVA: 0x002FEBAC File Offset: 0x002FCDAC
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPublicArEIUnique(Il2CppObjectBase param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr__ctor_Public_Void_Il2CppObjectBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06009147 RID: 37191 RVA: 0x002FEC10 File Offset: 0x002FCE10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 330552, XrefRangeEnd = 330557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParticleAnimation.ObjectNPublicArEIUnique Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_3(Il2CppStructArray<Vector4> param_0)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_3, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParticleAnimation.ObjectNPublicArEIUnique>(intPtr3) : null;
			}
		}

		// Token: 0x06009148 RID: 37192 RVA: 0x002FEC70 File Offset: 0x002FCE70
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPublicArEIUnique(Il2CppStructArray<Vector4> param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Vector4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06009149 RID: 37193 RVA: 0x002FECD4 File Offset: 0x002FCED4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 330562, RefRangeEnd = 330563, XrefRangeStart = 330557, XrefRangeEnd = 330562, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParticleAnimation.ObjectNPublicArEIUnique Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_4(Il2CppStructArray<Vector4> param_0)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_4, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParticleAnimation.ObjectNPublicArEIUnique>(intPtr3) : null;
			}
		}

		// Token: 0x0600914A RID: 37194 RVA: 0x002FED34 File Offset: 0x002FCF34
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 330568, RefRangeEnd = 330569, XrefRangeStart = 330563, XrefRangeEnd = 330568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParticleAnimation.ObjectNPublicArEIUnique Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_5(Il2CppStructArray<Vector4> param_0)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_5, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParticleAnimation.ObjectNPublicArEIUnique>(intPtr3) : null;
			}
		}

		// Token: 0x0600914B RID: 37195 RVA: 0x002FED94 File Offset: 0x002FCF94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 330569, XrefRangeEnd = 330574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParticleAnimation.ObjectNPublicArEIUnique Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_6(Il2CppStructArray<Vector4> param_0)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_6, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParticleAnimation.ObjectNPublicArEIUnique>(intPtr3) : null;
			}
		}

		// Token: 0x0600914C RID: 37196 RVA: 0x002FEDF4 File Offset: 0x002FCFF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 330574, XrefRangeEnd = 330579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParticleAnimation.ObjectNPublicArEIUnique Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_4(Il2CppObjectBase param_0)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_4, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParticleAnimation.ObjectNPublicArEIUnique>(intPtr3) : null;
			}
		}

		// Token: 0x0600914D RID: 37197 RVA: 0x002FEE54 File Offset: 0x002FD054
		[CallerCount(55)]
		[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Array Method_Public_Virtual_Final_New_Array_4()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Array_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Array>(intPtr3) : null;
		}

		// Token: 0x0600914E RID: 37198 RVA: 0x002FEEAC File Offset: 0x002FD0AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 330579, XrefRangeEnd = 330584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParticleAnimation.ObjectNPublicArEIUnique Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_0(Il2CppObjectBase param_0)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParticleAnimation.ObjectNPublicArEIUnique>(intPtr3) : null;
			}
		}

		// Token: 0x0600914F RID: 37199 RVA: 0x002FEF0C File Offset: 0x002FD10C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 330584, XrefRangeEnd = 330589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParticleAnimation.ObjectNPublicArEIUnique Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_5(Il2CppObjectBase param_0)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_5, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParticleAnimation.ObjectNPublicArEIUnique>(intPtr3) : null;
			}
		}

		// Token: 0x06009150 RID: 37200 RVA: 0x002FEF6C File Offset: 0x002FD16C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 330589, XrefRangeEnd = 330594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParticleAnimation.ObjectNPublicArEIUnique Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_7(Il2CppStructArray<Vector4> param_0)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_7, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParticleAnimation.ObjectNPublicArEIUnique>(intPtr3) : null;
			}
		}

		// Token: 0x06009151 RID: 37201 RVA: 0x002FEFCC File Offset: 0x002FD1CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 330594, XrefRangeEnd = 330599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParticleAnimation.ObjectNPublicArEIUnique Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_1(Il2CppObjectBase param_0)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_1, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParticleAnimation.ObjectNPublicArEIUnique>(intPtr3) : null;
			}
		}

		// Token: 0x06009152 RID: 37202 RVA: 0x002FF02C File Offset: 0x002FD22C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 330599, XrefRangeEnd = 330604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParticleAnimation.ObjectNPublicArEIUnique Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_2(Il2CppObjectBase param_0)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_2, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParticleAnimation.ObjectNPublicArEIUnique>(intPtr3) : null;
			}
		}

		// Token: 0x06009153 RID: 37203 RVA: 0x002FF08C File Offset: 0x002FD28C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 330604, XrefRangeEnd = 330609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParticleAnimation.ObjectNPublicArEIUnique Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_6(Il2CppObjectBase param_0)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_6, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParticleAnimation.ObjectNPublicArEIUnique>(intPtr3) : null;
			}
		}

		// Token: 0x06009154 RID: 37204 RVA: 0x002FF0EC File Offset: 0x002FD2EC
		[CallerCount(55)]
		[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Array Method_Public_Virtual_Final_New_Array_5()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Array_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Array>(intPtr3) : null;
		}

		// Token: 0x06009155 RID: 37205 RVA: 0x002FF144 File Offset: 0x002FD344
		[CallerCount(55)]
		[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Array Method_Public_Virtual_Final_New_Array_6()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Array_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Array>(intPtr3) : null;
		}

		// Token: 0x06009156 RID: 37206 RVA: 0x002FF19C File Offset: 0x002FD39C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 330609, XrefRangeEnd = 330614, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParticleAnimation.ObjectNPublicArEIUnique Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_3(Il2CppObjectBase param_0)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_3, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParticleAnimation.ObjectNPublicArEIUnique>(intPtr3) : null;
			}
		}

		// Token: 0x06009157 RID: 37207 RVA: 0x002FF1FC File Offset: 0x002FD3FC
		[CallerCount(55)]
		[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Array Method_Public_Virtual_Final_New_Array_7()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Array_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Array>(intPtr3) : null;
		}

		// Token: 0x06009158 RID: 37208 RVA: 0x002FF254 File Offset: 0x002FD454
		[CallerCount(55)]
		[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Array Method_Public_Virtual_Final_New_Array_8()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Array_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Array>(intPtr3) : null;
		}

		// Token: 0x06009159 RID: 37209 RVA: 0x002FF2AC File Offset: 0x002FD4AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 330614, XrefRangeEnd = 330619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParticleAnimation.ObjectNPublicArEIUnique Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_8(Il2CppStructArray<Vector4> param_0)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_8, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParticleAnimation.ObjectNPublicArEIUnique>(intPtr3) : null;
			}
		}

		// Token: 0x0600915A RID: 37210 RVA: 0x002FF30C File Offset: 0x002FD50C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 330624, RefRangeEnd = 330625, XrefRangeStart = 330619, XrefRangeEnd = 330624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParticleAnimation.ObjectNPublicArEIUnique Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_9(Il2CppStructArray<Vector4> param_0)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_9, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParticleAnimation.ObjectNPublicArEIUnique>(intPtr3) : null;
			}
		}

		// Token: 0x0600915B RID: 37211 RVA: 0x002FF36C File Offset: 0x002FD56C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 330625, XrefRangeEnd = 330630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParticleAnimation.ObjectNPublicArEIUnique Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_7(Il2CppObjectBase param_0)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_7, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParticleAnimation.ObjectNPublicArEIUnique>(intPtr3) : null;
			}
		}

		// Token: 0x0600915C RID: 37212 RVA: 0x002FF3CC File Offset: 0x002FD5CC
		[CallerCount(55)]
		[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Array Method_Public_Virtual_Final_New_Array_9()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Array_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Array>(intPtr3) : null;
		}

		// Token: 0x0600915D RID: 37213 RVA: 0x002FF424 File Offset: 0x002FD624
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 330630, XrefRangeEnd = 330635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParticleAnimation.ObjectNPublicArEIUnique Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_8(Il2CppObjectBase param_0)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_8, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParticleAnimation.ObjectNPublicArEIUnique>(intPtr3) : null;
			}
		}

		// Token: 0x0600915E RID: 37214 RVA: 0x002FF484 File Offset: 0x002FD684
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 330640, RefRangeEnd = 330645, XrefRangeStart = 330635, XrefRangeEnd = 330640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParticleAnimation.ObjectNPublicArEIUnique Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_0(Il2CppStructArray<Vector4> param_0)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParticleAnimation.ObjectNPublicArEIUnique>(intPtr3) : null;
			}
		}

		// Token: 0x0600915F RID: 37215 RVA: 0x002FF4E4 File Offset: 0x002FD6E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 330645, XrefRangeEnd = 330650, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParticleAnimation.ObjectNPublicArEIUnique Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_10(Il2CppStructArray<Vector4> param_0)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_10, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParticleAnimation.ObjectNPublicArEIUnique>(intPtr3) : null;
			}
		}

		// Token: 0x06009160 RID: 37216 RVA: 0x002FF544 File Offset: 0x002FD744
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 330650, XrefRangeEnd = 330655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParticleAnimation.ObjectNPublicArEIUnique Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_9(Il2CppObjectBase param_0)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_9, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParticleAnimation.ObjectNPublicArEIUnique>(intPtr3) : null;
			}
		}

		// Token: 0x06009161 RID: 37217 RVA: 0x002FF5A4 File Offset: 0x002FD7A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 330655, XrefRangeEnd = 330660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParticleAnimation.ObjectNPublicArEIUnique Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_10(Il2CppObjectBase param_0)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_10, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParticleAnimation.ObjectNPublicArEIUnique>(intPtr3) : null;
			}
		}

		// Token: 0x06009162 RID: 37218 RVA: 0x002FF604 File Offset: 0x002FD804
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 330660, XrefRangeEnd = 330665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParticleAnimation.ObjectNPublicArEIUnique Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_11(Il2CppObjectBase param_0)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_11, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParticleAnimation.ObjectNPublicArEIUnique>(intPtr3) : null;
			}
		}

		// Token: 0x06009163 RID: 37219 RVA: 0x002FF664 File Offset: 0x002FD864
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 330665, XrefRangeEnd = 330670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParticleAnimation.ObjectNPublicArEIUnique Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_11(Il2CppStructArray<Vector4> param_0)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_11, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParticleAnimation.ObjectNPublicArEIUnique>(intPtr3) : null;
			}
		}

		// Token: 0x06009164 RID: 37220 RVA: 0x002FF6C4 File Offset: 0x002FD8C4
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPublicArEIUnique()
		{
			Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "OONNLHMJENA");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr);
			ParticleAnimation.ObjectNPublicArEIUnique.NativeFieldInfoPtr_field_Private_Array_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr, "EIPGIMPPGIM");
			ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr, 100686003);
			ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr, 100686004);
			ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Array_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr, 100686005);
			ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr, 100686006);
			ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Array_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr, 100686007);
			ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr, 100686008);
			ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr__ctor_Public_Void_Il2CppObjectBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr, 100686009);
			ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr, 100686010);
			ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Array_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr, 100686011);
			ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr, 100686012);
			ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr, 100686013);
			ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Array_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr, 100686014);
			ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr__ctor_Public_Void_Il2CppObjectBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr, 100686015);
			ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr, 100686016);
			ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr, 100686017);
			ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr, 100686018);
			ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr, 100686019);
			ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr, 100686020);
			ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr, 100686021);
			ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Array_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr, 100686022);
			ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr, 100686023);
			ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr, 100686024);
			ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr, 100686025);
			ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr, 100686026);
			ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr, 100686027);
			ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr, 100686028);
			ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Array_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr, 100686029);
			ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Array_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr, 100686030);
			ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr, 100686031);
			ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Array_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr, 100686032);
			ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Array_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr, 100686033);
			ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr, 100686034);
			ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr, 100686035);
			ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr, 100686036);
			ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Array_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr, 100686037);
			ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr, 100686038);
			ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr, 100686039);
			ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr, 100686040);
			ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr, 100686041);
			ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr, 100686042);
			ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr, 100686043);
			ParticleAnimation.ObjectNPublicArEIUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPublicArEIUnique>.NativeClassPtr, 100686044);
		}

		// Token: 0x06009165 RID: 37221 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPublicArEIUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001CCE RID: 7374
		// (get) Token: 0x06009166 RID: 37222 RVA: 0x002FFA4C File Offset: 0x002FDC4C
		// (set) Token: 0x06009167 RID: 37223 RVA: 0x002FFA80 File Offset: 0x002FDC80
		public unsafe Array field_Private_Array_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.ObjectNPublicArEIUnique.NativeFieldInfoPtr_field_Private_Array_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Array>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.ObjectNPublicArEIUnique.NativeFieldInfoPtr_field_Private_Array_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400756A RID: 30058
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Array_0;

		// Token: 0x0400756B RID: 30059
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_0;

		// Token: 0x0400756C RID: 30060
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_1;

		// Token: 0x0400756D RID: 30061
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Array_0;

		// Token: 0x0400756E RID: 30062
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_0;

		// Token: 0x0400756F RID: 30063
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Array_1;

		// Token: 0x04007570 RID: 30064
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_1;

		// Token: 0x04007571 RID: 30065
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppObjectBase_0;

		// Token: 0x04007572 RID: 30066
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_2;

		// Token: 0x04007573 RID: 30067
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Array_2;

		// Token: 0x04007574 RID: 30068
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_2;

		// Token: 0x04007575 RID: 30069
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_3;

		// Token: 0x04007576 RID: 30070
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Array_3;

		// Token: 0x04007577 RID: 30071
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppObjectBase_0;

		// Token: 0x04007578 RID: 30072
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_3;

		// Token: 0x04007579 RID: 30073
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Vector4_0;

		// Token: 0x0400757A RID: 30074
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_4;

		// Token: 0x0400757B RID: 30075
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_5;

		// Token: 0x0400757C RID: 30076
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_6;

		// Token: 0x0400757D RID: 30077
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_4;

		// Token: 0x0400757E RID: 30078
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Array_4;

		// Token: 0x0400757F RID: 30079
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_0;

		// Token: 0x04007580 RID: 30080
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_5;

		// Token: 0x04007581 RID: 30081
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_7;

		// Token: 0x04007582 RID: 30082
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_1;

		// Token: 0x04007583 RID: 30083
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_2;

		// Token: 0x04007584 RID: 30084
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_6;

		// Token: 0x04007585 RID: 30085
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Array_5;

		// Token: 0x04007586 RID: 30086
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Array_6;

		// Token: 0x04007587 RID: 30087
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_3;

		// Token: 0x04007588 RID: 30088
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Array_7;

		// Token: 0x04007589 RID: 30089
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Array_8;

		// Token: 0x0400758A RID: 30090
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_8;

		// Token: 0x0400758B RID: 30091
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_9;

		// Token: 0x0400758C RID: 30092
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_7;

		// Token: 0x0400758D RID: 30093
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Array_9;

		// Token: 0x0400758E RID: 30094
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_8;

		// Token: 0x0400758F RID: 30095
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_0;

		// Token: 0x04007590 RID: 30096
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_10;

		// Token: 0x04007591 RID: 30097
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_9;

		// Token: 0x04007592 RID: 30098
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_10;

		// Token: 0x04007593 RID: 30099
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppObjectBase_PDM_11;

		// Token: 0x04007594 RID: 30100
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectNPublicArEIUnique_Il2CppStructArray_1_Vector4_PDM_11;
	}

	// Token: 0x02000320 RID: 800
	[ObfuscatedName("ParticleAnimation/OAKMIGIJPPA")]
	public enum EnumNPrivateSealedvakIkOkI5vkOUnique
	{
		// Token: 0x04007596 RID: 30102
		kInput,
		// Token: 0x04007597 RID: 30103
		kInput2,
		// Token: 0x04007598 RID: 30104
		kOutput,
		// Token: 0x04007599 RID: 30105
		kOutput2
	}

	// Token: 0x02000321 RID: 801
	[ObfuscatedName("ParticleAnimation/LOPCMAEDODB")]
	public sealed class ValueTypeNPrivateSealedPaIntoIntoUnique : ValueType
	{
		// Token: 0x06009168 RID: 37224 RVA: 0x002FFAA8 File Offset: 0x002FDCA8
		// Note: this type is marked as 'beforefieldinit'.
		static ValueTypeNPrivateSealedPaIntoIntoUnique()
		{
			Il2CppClassPointerStore<ParticleAnimation.ValueTypeNPrivateSealedPaIntoIntoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "LOPCMAEDODB");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParticleAnimation.ValueTypeNPrivateSealedPaIntoIntoUnique>.NativeClassPtr);
			ParticleAnimation.ValueTypeNPrivateSealedPaIntoIntoUnique.NativeFieldInfoPtr_field_Public_ParticleAnimation_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation.ValueTypeNPrivateSealedPaIntoIntoUnique>.NativeClassPtr, "<>4__this");
			ParticleAnimation.ValueTypeNPrivateSealedPaIntoIntoUnique.NativeFieldInfoPtr_totalParticlesEmitted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation.ValueTypeNPrivateSealedPaIntoIntoUnique>.NativeClassPtr, "totalParticlesEmitted");
			ParticleAnimation.ValueTypeNPrivateSealedPaIntoIntoUnique.NativeFieldInfoPtr_totalSmokeEmitted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation.ValueTypeNPrivateSealedPaIntoIntoUnique>.NativeClassPtr, "totalSmokeEmitted");
		}

		// Token: 0x06009169 RID: 37225 RVA: 0x0000BB3E File Offset: 0x00009D3E
		public ValueTypeNPrivateSealedPaIntoIntoUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600916A RID: 37226 RVA: 0x002FFB0F File Offset: 0x002FDD0F
		public ValueTypeNPrivateSealedPaIntoIntoUnique()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParticleAnimation.ValueTypeNPrivateSealedPaIntoIntoUnique>.NativeClassPtr))
		{
		}

		// Token: 0x17001CCF RID: 7375
		// (get) Token: 0x0600916B RID: 37227 RVA: 0x002FFB24 File Offset: 0x002FDD24
		// (set) Token: 0x0600916C RID: 37228 RVA: 0x002FFB58 File Offset: 0x002FDD58
		public unsafe ParticleAnimation field_Public_ParticleAnimation_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.ValueTypeNPrivateSealedPaIntoIntoUnique.NativeFieldInfoPtr_field_Public_ParticleAnimation_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParticleAnimation>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.ValueTypeNPrivateSealedPaIntoIntoUnique.NativeFieldInfoPtr_field_Public_ParticleAnimation_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001CD0 RID: 7376
		// (get) Token: 0x0600916D RID: 37229 RVA: 0x002FFB80 File Offset: 0x002FDD80
		// (set) Token: 0x0600916E RID: 37230 RVA: 0x002FFBA8 File Offset: 0x002FDDA8
		public unsafe int totalParticlesEmitted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.ValueTypeNPrivateSealedPaIntoIntoUnique.NativeFieldInfoPtr_totalParticlesEmitted);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.ValueTypeNPrivateSealedPaIntoIntoUnique.NativeFieldInfoPtr_totalParticlesEmitted)) = value;
			}
		}

		// Token: 0x17001CD1 RID: 7377
		// (get) Token: 0x0600916F RID: 37231 RVA: 0x002FFBCC File Offset: 0x002FDDCC
		// (set) Token: 0x06009170 RID: 37232 RVA: 0x002FFBF4 File Offset: 0x002FDDF4
		public unsafe int totalSmokeEmitted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.ValueTypeNPrivateSealedPaIntoIntoUnique.NativeFieldInfoPtr_totalSmokeEmitted);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.ValueTypeNPrivateSealedPaIntoIntoUnique.NativeFieldInfoPtr_totalSmokeEmitted)) = value;
			}
		}

		// Token: 0x0400759A RID: 30106
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_ParticleAnimation_0;

		// Token: 0x0400759B RID: 30107
		private static readonly IntPtr NativeFieldInfoPtr_totalParticlesEmitted;

		// Token: 0x0400759C RID: 30108
		private static readonly IntPtr NativeFieldInfoPtr_totalSmokeEmitted;
	}

	// Token: 0x02000322 RID: 802
	[ObfuscatedName("ParticleAnimation/GAENOKODMFF")]
	public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPaSiObObUnique : global::Il2CppSystem.Object
	{
		// Token: 0x06009171 RID: 37233 RVA: 0x002FFC18 File Offset: 0x002FDE18
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPaSiObObUnique(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParticleAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPaSiObObUnique>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPaSiObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06009172 RID: 37234 RVA: 0x002FFC78 File Offset: 0x002FDE78
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPaSiObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06009173 RID: 37235 RVA: 0x002FFCBC File Offset: 0x002FDEBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 330670, XrefRangeEnd = 330674, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPaSiObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17001CD6 RID: 7382
		// (get) Token: 0x06009174 RID: 37236 RVA: 0x002FFD0C File Offset: 0x002FDF0C
		public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPaSiObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x06009175 RID: 37237 RVA: 0x002FFD64 File Offset: 0x002FDF64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 330674, XrefRangeEnd = 330680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPaSiObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001CD7 RID: 7383
		// (get) Token: 0x06009176 RID: 37238 RVA: 0x002FFDA8 File Offset: 0x002FDFA8
		public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPaSiObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x06009177 RID: 37239 RVA: 0x002FFE00 File Offset: 0x002FE000
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPaSiObObUnique()
		{
			Il2CppClassPointerStore<ParticleAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPaSiObObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParticleAnimation>.NativeClassPtr, "GAENOKODMFF");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParticleAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPaSiObObUnique>.NativeClassPtr);
			ParticleAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPaSiObObUnique.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPaSiObObUnique>.NativeClassPtr, "<>1__state");
			ParticleAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPaSiObObUnique.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPaSiObObUnique>.NativeClassPtr, "<>2__current");
			ParticleAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPaSiObObUnique.NativeFieldInfoPtr_field_Public_ParticleAnimation_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPaSiObObUnique>.NativeClassPtr, "<>4__this");
			ParticleAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPaSiObObUnique.NativeFieldInfoPtr__previousPlayRate_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPaSiObObUnique>.NativeClassPtr, "<previousPlayRate>5__2");
			ParticleAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPaSiObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPaSiObObUnique>.NativeClassPtr, 100686045);
			ParticleAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPaSiObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPaSiObObUnique>.NativeClassPtr, 100686046);
			ParticleAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPaSiObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPaSiObObUnique>.NativeClassPtr, 100686047);
			ParticleAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPaSiObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPaSiObObUnique>.NativeClassPtr, 100686048);
			ParticleAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPaSiObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPaSiObObUnique>.NativeClassPtr, 100686049);
			ParticleAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPaSiObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPaSiObObUnique>.NativeClassPtr, 100686050);
		}

		// Token: 0x06009178 RID: 37240 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPaSiObObUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001CD2 RID: 7378
		// (get) Token: 0x06009179 RID: 37241 RVA: 0x002FFEF4 File Offset: 0x002FE0F4
		// (set) Token: 0x0600917A RID: 37242 RVA: 0x002FFF1C File Offset: 0x002FE11C
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPaSiObObUnique.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPaSiObObUnique.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17001CD3 RID: 7379
		// (get) Token: 0x0600917B RID: 37243 RVA: 0x002FFF40 File Offset: 0x002FE140
		// (set) Token: 0x0600917C RID: 37244 RVA: 0x002FFF74 File Offset: 0x002FE174
		public unsafe global::Il2CppSystem.Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPaSiObObUnique.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPaSiObObUnique.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001CD4 RID: 7380
		// (get) Token: 0x0600917D RID: 37245 RVA: 0x002FFF9C File Offset: 0x002FE19C
		// (set) Token: 0x0600917E RID: 37246 RVA: 0x002FFFD0 File Offset: 0x002FE1D0
		public unsafe ParticleAnimation field_Public_ParticleAnimation_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPaSiObObUnique.NativeFieldInfoPtr_field_Public_ParticleAnimation_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParticleAnimation>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPaSiObObUnique.NativeFieldInfoPtr_field_Public_ParticleAnimation_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001CD5 RID: 7381
		// (get) Token: 0x0600917F RID: 37247 RVA: 0x002FFFF8 File Offset: 0x002FE1F8
		// (set) Token: 0x06009180 RID: 37248 RVA: 0x00300020 File Offset: 0x002FE220
		public unsafe float _previousPlayRate_5__2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPaSiObObUnique.NativeFieldInfoPtr__previousPlayRate_5__2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPaSiObObUnique.NativeFieldInfoPtr__previousPlayRate_5__2)) = value;
			}
		}

		// Token: 0x0400759D RID: 30109
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x0400759E RID: 30110
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x0400759F RID: 30111
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_ParticleAnimation_0;

		// Token: 0x040075A0 RID: 30112
		private static readonly IntPtr NativeFieldInfoPtr__previousPlayRate_5__2;

		// Token: 0x040075A1 RID: 30113
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x040075A2 RID: 30114
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x040075A3 RID: 30115
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x040075A4 RID: 30116
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x040075A5 RID: 30117
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x040075A6 RID: 30118
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
	}
}
