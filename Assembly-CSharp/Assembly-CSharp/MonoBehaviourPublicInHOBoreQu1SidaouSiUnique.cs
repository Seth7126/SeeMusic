using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x02000033 RID: 51
[ObfuscatedName("RARE")]
public class MonoBehaviourPublicInHOBoreQu1SidaouSiUnique : MonoBehaviour
{
	// Token: 0x060008A9 RID: 2217 RVA: 0x00036990 File Offset: 0x00034B90
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 34813, XrefRangeEnd = 34818, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe KeyValuePair<AudioClip, AudioClip> Method_Public_KeyValuePair_2_AudioClip_AudioClip_AudioClip_Int32_PDM_0(AudioClip param_1, int param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_KeyValuePair_2_AudioClip_AudioClip_AudioClip_Int32_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return new KeyValuePair<AudioClip, AudioClip>(intPtr);
	}

	// Token: 0x060008AA RID: 2218 RVA: 0x00036A08 File Offset: 0x00034C08
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 34825, RefRangeEnd = 34826, XrefRangeStart = 34818, XrefRangeEnd = 34825, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AudioClip Method_Public_AudioClip_AudioClip_PDM_0(AudioClip param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
		}
	}

	// Token: 0x060008AB RID: 2219 RVA: 0x00036A78 File Offset: 0x00034C78
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 34834, RefRangeEnd = 34835, XrefRangeStart = 34826, XrefRangeEnd = 34834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AudioClip RemoveSilenceFromEndOfAudioClip(AudioClip param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_RemoveSilenceFromEndOfAudioClip_Public_AudioClip_AudioClip_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
		}
	}

	// Token: 0x060008AC RID: 2220 RVA: 0x00036AE8 File Offset: 0x00034CE8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 34835, XrefRangeEnd = 34846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_Action_2_AudioClip_String_String_PDM_0(string param_1, Action<AudioClip, string> param_2, string param_3 = "wav")
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_3);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_String_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060008AD RID: 2221 RVA: 0x00036B74 File Offset: 0x00034D74
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 34846, XrefRangeEnd = 34868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_Action_2_AudioClip_String_GameObject_PDM_0(string param_1, Action<AudioClip, string> param_2 = null, GameObject param_3 = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_GameObject_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060008AE RID: 2222 RVA: 0x00036C00 File Offset: 0x00034E00
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 34868, XrefRangeEnd = 34874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060008AF RID: 2223 RVA: 0x00036C44 File Offset: 0x00034E44
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 34874, XrefRangeEnd = 34884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Int32_PDM_0(int param_1 = 300)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060008B0 RID: 2224 RVA: 0x00036C98 File Offset: 0x00034E98
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 34904, RefRangeEnd = 34905, XrefRangeStart = 34884, XrefRangeEnd = 34904, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_Action_2_AudioClip_String_GameObject_PDM_1(string param_1, Action<AudioClip, string> param_2 = null, GameObject param_3 = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_GameObject_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060008B1 RID: 2225 RVA: 0x00036D24 File Offset: 0x00034F24
	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 34912, RefRangeEnd = 34917, XrefRangeStart = 34905, XrefRangeEnd = 34912, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Private_IEnumerator_String_Action_2_AudioClip_String_String_0(string param_1, Action<AudioClip, string> param_2, string param_3 = "wav")
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_3);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Private_IEnumerator_String_Action_2_AudioClip_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x060008B2 RID: 2226 RVA: 0x00036DC4 File Offset: 0x00034FC4
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 34949, RefRangeEnd = 34952, XrefRangeStart = 34917, XrefRangeEnd = 34949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_FileStream_Int32_Int32_0(FileStream param_1, int param_2, int param_3)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Private_Void_FileStream_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060008B3 RID: 2227 RVA: 0x00036E44 File Offset: 0x00035044
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 34952, XrefRangeEnd = 34957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe KeyValuePair<AudioClip, AudioClip> SplitAudioClip(AudioClip param_1, int param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_SplitAudioClip_Public_KeyValuePair_2_AudioClip_AudioClip_AudioClip_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return new KeyValuePair<AudioClip, AudioClip>(intPtr);
	}

	// Token: 0x060008B4 RID: 2228 RVA: 0x00036EBC File Offset: 0x000350BC
	[CallerCount(0)]
	public unsafe void Method_Public_Void_Single_PDM_0(float param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060008B5 RID: 2229 RVA: 0x00036F10 File Offset: 0x00035110
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 34960, RefRangeEnd = 34962, XrefRangeStart = 34957, XrefRangeEnd = 34960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_Int32_Int32_AudioClip_Action_2_AudioClip_String_GameObject_PDM_0(string param_1, int param_2, int param_3, AudioClip param_4, Action<AudioClip, string> param_5 = null, GameObject param_6 = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_4);
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_5);
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_6);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_Int32_Int32_AudioClip_Action_2_AudioClip_String_GameObject_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060008B6 RID: 2230 RVA: 0x00036FD8 File Offset: 0x000351D8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 34962, XrefRangeEnd = 34967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Il2CppStructArray_1_Single_Int32_PDM_0(Il2CppStructArray<float> param_1, int param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_Il2CppStructArray_1_Single_Int32_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060008B7 RID: 2231 RVA: 0x00037044 File Offset: 0x00035244
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 34967, XrefRangeEnd = 34978, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_Action_2_AudioClip_String_String_PDM_1(string param_1, Action<AudioClip, string> param_2, string param_3 = "wav")
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_3);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_String_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060008B8 RID: 2232 RVA: 0x000370D0 File Offset: 0x000352D0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 34978, XrefRangeEnd = 34983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe KeyValuePair<AudioClip, AudioClip> Method_Public_KeyValuePair_2_AudioClip_AudioClip_AudioClip_Int32_PDM_1(AudioClip param_1, int param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_KeyValuePair_2_AudioClip_AudioClip_AudioClip_Int32_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return new KeyValuePair<AudioClip, AudioClip>(intPtr);
	}

	// Token: 0x060008B9 RID: 2233 RVA: 0x00037148 File Offset: 0x00035348
	[CallerCount(12)]
	[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<float> GetAudioLevels()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_GetAudioLevels_Public_Il2CppStructArray_1_Single_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
	}

	// Token: 0x060008BA RID: 2234 RVA: 0x000371A0 File Offset: 0x000353A0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 34995, XrefRangeEnd = 35003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AudioClip Method_Public_AudioClip_AudioClip_PDM_1(AudioClip param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
		}
	}

	// Token: 0x060008BB RID: 2235 RVA: 0x00037210 File Offset: 0x00035410
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35003, XrefRangeEnd = 35037, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AudioClip Method_Public_AudioClip_AudioClip_PDM_2(AudioClip param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
		}
	}

	// Token: 0x060008BC RID: 2236 RVA: 0x00037280 File Offset: 0x00035480
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 35044, RefRangeEnd = 35045, XrefRangeStart = 35037, XrefRangeEnd = 35044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AudioClip Method_Public_AudioClip_AudioClip_PDM_3(AudioClip param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
		}
	}

	// Token: 0x060008BD RID: 2237 RVA: 0x000372F0 File Offset: 0x000354F0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35045, XrefRangeEnd = 35079, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AudioClip MakeAudioClipMono(AudioClip param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_MakeAudioClipMono_Public_AudioClip_AudioClip_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
		}
	}

	// Token: 0x060008BE RID: 2238 RVA: 0x00037360 File Offset: 0x00035560
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35079, XrefRangeEnd = 35084, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnAudioFilterRead(Il2CppStructArray<float> param_1, int param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_OnAudioFilterRead_Public_Void_Il2CppStructArray_1_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060008BF RID: 2239 RVA: 0x000373CC File Offset: 0x000355CC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35084, XrefRangeEnd = 35094, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Int32_PDM_1(int param_1 = 300)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060008C0 RID: 2240 RVA: 0x00037420 File Offset: 0x00035620
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35094, XrefRangeEnd = 35115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_Action_2_AudioClip_String_GameObject_PDM_2(string param_1, Action<AudioClip, string> param_2 = null, GameObject param_3 = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_GameObject_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060008C1 RID: 2241 RVA: 0x000374AC File Offset: 0x000356AC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35115, XrefRangeEnd = 35126, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void GetAudioClipFromFile(string param_1, Action<AudioClip, string> param_2, string param_3 = "wav")
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_3);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_GetAudioClipFromFile_Public_Void_String_Action_2_AudioClip_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060008C2 RID: 2242 RVA: 0x00037538 File Offset: 0x00035738
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 35129, RefRangeEnd = 35131, XrefRangeStart = 35126, XrefRangeEnd = 35129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_Int32_Int32_AudioClip_Action_2_AudioClip_String_GameObject_PDM_1(string param_1, int param_2, int param_3, AudioClip param_4, Action<AudioClip, string> param_5 = null, GameObject param_6 = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_4);
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_5);
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_6);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_Int32_Int32_AudioClip_Action_2_AudioClip_String_GameObject_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060008C3 RID: 2243 RVA: 0x00037600 File Offset: 0x00035800
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 35146, RefRangeEnd = 35150, XrefRangeStart = 35131, XrefRangeEnd = 35146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AudioClip Method_Public_AudioClip_AudioClip_Int32_PDM_0(AudioClip param_1, int param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_Int32_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
	}

	// Token: 0x060008C4 RID: 2244 RVA: 0x00037680 File Offset: 0x00035880
	[CallerCount(12)]
	[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<float> Method_Public_Il2CppStructArray_1_Single_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
	}

	// Token: 0x060008C5 RID: 2245 RVA: 0x000376D8 File Offset: 0x000358D8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35150, XrefRangeEnd = 35184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AudioClip Method_Public_AudioClip_AudioClip_PDM_4(AudioClip param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
		}
	}

	// Token: 0x060008C6 RID: 2246 RVA: 0x00037748 File Offset: 0x00035948
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35184, XrefRangeEnd = 35191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AudioClip Method_Public_AudioClip_AudioClip_PDM_5(AudioClip param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
		}
	}

	// Token: 0x060008C7 RID: 2247 RVA: 0x000377B8 File Offset: 0x000359B8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35191, XrefRangeEnd = 35197, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Private_IEnumerator_String_Action_2_AudioClip_String_PDM_0(string param_1, Action<AudioClip, string> param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Private_IEnumerator_String_Action_2_AudioClip_String_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x060008C8 RID: 2248 RVA: 0x00037840 File Offset: 0x00035A40
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35197, XrefRangeEnd = 35220, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_Action_2_AudioClip_String_GameObject_PDM_3(string param_1, Action<AudioClip, string> param_2 = null, GameObject param_3 = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_GameObject_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060008C9 RID: 2249 RVA: 0x000378CC File Offset: 0x00035ACC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35220, XrefRangeEnd = 35231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_Action_2_AudioClip_String_String_PDM_2(string param_1, Action<AudioClip, string> param_2, string param_3 = "wav")
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_3);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_String_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060008CA RID: 2250 RVA: 0x00037958 File Offset: 0x00035B58
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35231, XrefRangeEnd = 35244, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MonoBehaviourPublicInHOBoreQu1SidaouSiUnique()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060008CB RID: 2251 RVA: 0x000379A4 File Offset: 0x00035BA4
	[CallerCount(12)]
	[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<float> Method_Public_Il2CppStructArray_1_Single_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
	}

	// Token: 0x060008CC RID: 2252 RVA: 0x000379FC File Offset: 0x00035BFC
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 35261, RefRangeEnd = 35264, XrefRangeStart = 35244, XrefRangeEnd = 35261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AudioClip Method_Public_AudioClip_AudioClip_Int32_PDM_1(AudioClip param_1, int param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_Int32_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
	}

	// Token: 0x060008CD RID: 2253 RVA: 0x00037A7C File Offset: 0x00035C7C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35264, XrefRangeEnd = 35270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060008CE RID: 2254 RVA: 0x00037AC0 File Offset: 0x00035CC0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35270, XrefRangeEnd = 35276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Private_IEnumerator_String_Action_2_AudioClip_String_PDM_1(string param_1, Action<AudioClip, string> param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Private_IEnumerator_String_Action_2_AudioClip_String_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x060008CF RID: 2255 RVA: 0x00037B48 File Offset: 0x00035D48
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35276, XrefRangeEnd = 35299, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_Action_2_AudioClip_String_GameObject_PDM_4(string param_1, Action<AudioClip, string> param_2 = null, GameObject param_3 = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_GameObject_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060008D0 RID: 2256 RVA: 0x00037BD4 File Offset: 0x00035DD4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35299, XrefRangeEnd = 35309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AudioClip Method_Public_AudioClip_AudioClip_PDM_6(AudioClip param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
		}
	}

	// Token: 0x060008D1 RID: 2257 RVA: 0x00037C44 File Offset: 0x00035E44
	[CallerCount(0)]
	public unsafe void SetMicPlayBack(bool param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_SetMicPlayBack_Public_Void_Boolean_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060008D2 RID: 2258 RVA: 0x00037C98 File Offset: 0x00035E98
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35309, XrefRangeEnd = 35311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static MonoBehaviourPublicInHOBoreQu1SidaouSiUnique Method_Public_Static_MonoBehaviourPublicInHOBoreQu1SidaouSiUnique_PDM_0()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Static_MonoBehaviourPublicInHOBoreQu1SidaouSiUnique_PDM_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>(intPtr3) : null;
	}

	// Token: 0x060008D3 RID: 2259 RVA: 0x00037CE0 File Offset: 0x00035EE0
	[CallerCount(0)]
	public unsafe void Method_Public_Void_Single_PDM_1(float param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060008D4 RID: 2260 RVA: 0x00037D34 File Offset: 0x00035F34
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35311, XrefRangeEnd = 35318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Private_IEnumerator_String_Action_2_AudioClip_String_String_PDM_0(string param_1, Action<AudioClip, string> param_2, string param_3 = "wav")
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_3);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Private_IEnumerator_String_Action_2_AudioClip_String_String_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x060008D5 RID: 2261 RVA: 0x00037DD4 File Offset: 0x00035FD4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35318, XrefRangeEnd = 35324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060008D6 RID: 2262 RVA: 0x00037E18 File Offset: 0x00036018
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 35332, RefRangeEnd = 35335, XrefRangeStart = 35324, XrefRangeEnd = 35332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void StartMicRecording(int param_1 = 300)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_StartMicRecording_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060008D7 RID: 2263 RVA: 0x00037E6C File Offset: 0x0003606C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35335, XrefRangeEnd = 35346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_Action_2_AudioClip_String_String_PDM_3(string param_1, Action<AudioClip, string> param_2, string param_3 = "wav")
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_3);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_String_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060008D8 RID: 2264 RVA: 0x00037EF8 File Offset: 0x000360F8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35346, XrefRangeEnd = 35348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void GetAudioClipFromURL(string param_1, Action<AudioClip, string> param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_GetAudioClipFromURL_Public_Void_String_Action_2_AudioClip_String_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060008D9 RID: 2265 RVA: 0x00037F6C File Offset: 0x0003616C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35348, XrefRangeEnd = 35369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_Action_2_AudioClip_String_GameObject_PDM_5(string param_1, Action<AudioClip, string> param_2 = null, GameObject param_3 = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_GameObject_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060008DA RID: 2266 RVA: 0x00037FF8 File Offset: 0x000361F8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35369, XrefRangeEnd = 35391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_Action_2_AudioClip_String_GameObject_PDM_6(string param_1, Action<AudioClip, string> param_2 = null, GameObject param_3 = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_GameObject_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060008DB RID: 2267 RVA: 0x00038084 File Offset: 0x00036284
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 35391, RefRangeEnd = 35393, XrefRangeStart = 35391, XrefRangeEnd = 35391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OutputVolume(float param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_OutputVolume_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060008DC RID: 2268 RVA: 0x000380D8 File Offset: 0x000362D8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35393, XrefRangeEnd = 35416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060008DD RID: 2269 RVA: 0x0003811C File Offset: 0x0003631C
	[CallerCount(0)]
	public unsafe void Method_Public_Void_Boolean_0(bool param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060008DE RID: 2270 RVA: 0x00038170 File Offset: 0x00036370
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35416, XrefRangeEnd = 35424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_Action_2_AudioClip_String_PDM_0(string param_1, Action<AudioClip, string> param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060008DF RID: 2271 RVA: 0x000381E4 File Offset: 0x000363E4
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 35430, RefRangeEnd = 35432, XrefRangeStart = 35424, XrefRangeEnd = 35430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Private_IEnumerator_String_Action_2_AudioClip_String_0(string param_1, Action<AudioClip, string> param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Private_IEnumerator_String_Action_2_AudioClip_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x060008E0 RID: 2272 RVA: 0x0003826C File Offset: 0x0003646C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35432, XrefRangeEnd = 35449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AudioClip Method_Public_AudioClip_AudioClip_Int32_PDM_2(AudioClip param_1, int param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_Int32_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
	}

	// Token: 0x060008E1 RID: 2273 RVA: 0x000382EC File Offset: 0x000364EC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35449, XrefRangeEnd = 35455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Private_IEnumerator_String_Action_2_AudioClip_String_PDM_2(string param_1, Action<AudioClip, string> param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Private_IEnumerator_String_Action_2_AudioClip_String_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x060008E2 RID: 2274 RVA: 0x00038374 File Offset: 0x00036574
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 35503, RefRangeEnd = 35504, XrefRangeStart = 35455, XrefRangeEnd = 35503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_AudioClip_Action_2_AudioClip_String_GameObject_PDM_0(string param_1, AudioClip param_2, Action<AudioClip, string> param_3 = null, GameObject param_4 = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_4);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_AudioClip_Action_2_AudioClip_String_GameObject_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060008E3 RID: 2275 RVA: 0x00038418 File Offset: 0x00036618
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35504, XrefRangeEnd = 35538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AudioClip Method_Public_AudioClip_AudioClip_PDM_7(AudioClip param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
		}
	}

	// Token: 0x060008E4 RID: 2276 RVA: 0x00038488 File Offset: 0x00036688
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35538, XrefRangeEnd = 35546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AudioClip Method_Public_AudioClip_AudioClip_PDM_8(AudioClip param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
		}
	}

	// Token: 0x17000148 RID: 328
	// (get) Token: 0x060008E5 RID: 2277 RVA: 0x000384F8 File Offset: 0x000366F8
	public unsafe static MonoBehaviourPublicInHOBoreQu1SidaouSiUnique prop_MonoBehaviourPublicInHOBoreQu1SidaouSiUnique_0
	{
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35546, XrefRangeEnd = 35548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_get_Instance_Public_Static_get_MonoBehaviourPublicInHOBoreQu1SidaouSiUnique_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>(intPtr3) : null;
		}
	}

	// Token: 0x060008E6 RID: 2278 RVA: 0x00038540 File Offset: 0x00036740
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35548, XrefRangeEnd = 35582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AudioClip Method_Public_AudioClip_AudioClip_PDM_9(AudioClip param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_PDM_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
		}
	}

	// Token: 0x060008E7 RID: 2279 RVA: 0x000385B0 File Offset: 0x000367B0
	[CallerCount(10)]
	[CachedScanResults(RefRangeStart = 35597, RefRangeEnd = 35607, XrefRangeStart = 35582, XrefRangeEnd = 35597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AudioClip TrimEndOfAudioClip(AudioClip param_1, int param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_TrimEndOfAudioClip_Public_AudioClip_AudioClip_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
	}

	// Token: 0x060008E8 RID: 2280 RVA: 0x00038630 File Offset: 0x00036830
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 35629, RefRangeEnd = 35631, XrefRangeStart = 35607, XrefRangeEnd = 35629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_Action_2_AudioClip_String_GameObject_PDM_7(string param_1, Action<AudioClip, string> param_2 = null, GameObject param_3 = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_GameObject_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060008E9 RID: 2281 RVA: 0x000386BC File Offset: 0x000368BC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35631, XrefRangeEnd = 35636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Il2CppStructArray_1_Single_Int32_PDM_1(Il2CppStructArray<float> param_1, int param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_Il2CppStructArray_1_Single_Int32_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060008EA RID: 2282 RVA: 0x00038728 File Offset: 0x00036928
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35636, XrefRangeEnd = 35641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe KeyValuePair<AudioClip, AudioClip> Method_Public_KeyValuePair_2_AudioClip_AudioClip_AudioClip_Int32_PDM_2(AudioClip param_1, int param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_KeyValuePair_2_AudioClip_AudioClip_AudioClip_Int32_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return new KeyValuePair<AudioClip, AudioClip>(intPtr);
	}

	// Token: 0x060008EB RID: 2283 RVA: 0x000387A0 File Offset: 0x000369A0
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 35647, RefRangeEnd = 35649, XrefRangeStart = 35641, XrefRangeEnd = 35647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void StartAudioListenerRecording()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_StartAudioListenerRecording_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060008EC RID: 2284 RVA: 0x000387E4 File Offset: 0x000369E4
	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 35697, RefRangeEnd = 35702, XrefRangeStart = 35649, XrefRangeEnd = 35697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_AudioClip_Action_2_AudioClip_String_GameObject_PDM_1(string param_1, AudioClip param_2, Action<AudioClip, string> param_3 = null, GameObject param_4 = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_4);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_AudioClip_Action_2_AudioClip_String_GameObject_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060008ED RID: 2285 RVA: 0x00038888 File Offset: 0x00036A88
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35702, XrefRangeEnd = 35725, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Private_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060008EE RID: 2286 RVA: 0x000388CC File Offset: 0x00036ACC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35725, XrefRangeEnd = 35735, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Int32_PDM_2(int param_1 = 300)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060008EF RID: 2287 RVA: 0x00038920 File Offset: 0x00036B20
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35735, XrefRangeEnd = 35758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_Action_2_AudioClip_String_GameObject_PDM_8(string param_1, Action<AudioClip, string> param_2 = null, GameObject param_3 = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_GameObject_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060008F0 RID: 2288 RVA: 0x000389AC File Offset: 0x00036BAC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35758, XrefRangeEnd = 35766, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_Action_2_AudioClip_String_PDM_1(string param_1, Action<AudioClip, string> param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060008F1 RID: 2289 RVA: 0x00038A20 File Offset: 0x00036C20
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35766, XrefRangeEnd = 35783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AudioClip Method_Public_AudioClip_AudioClip_Int32_PDM_3(AudioClip param_1, int param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_Int32_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
	}

	// Token: 0x060008F2 RID: 2290 RVA: 0x00038AA0 File Offset: 0x00036CA0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35783, XrefRangeEnd = 35784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Single_PDM_2(float param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060008F3 RID: 2291 RVA: 0x00038AF4 File Offset: 0x00036CF4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35784, XrefRangeEnd = 35790, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060008F4 RID: 2292 RVA: 0x00038B38 File Offset: 0x00036D38
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35790, XrefRangeEnd = 35798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_Action_2_AudioClip_String_PDM_2(string param_1, Action<AudioClip, string> param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060008F5 RID: 2293 RVA: 0x00038BAC File Offset: 0x00036DAC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35798, XrefRangeEnd = 35799, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Single_PDM_3(float param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060008F6 RID: 2294 RVA: 0x00038C00 File Offset: 0x00036E00
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35799, XrefRangeEnd = 35833, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AudioClip Method_Public_AudioClip_AudioClip_PDM_10(AudioClip param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_PDM_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
		}
	}

	// Token: 0x060008F7 RID: 2295 RVA: 0x00038C70 File Offset: 0x00036E70
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35833, XrefRangeEnd = 35867, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AudioClip Method_Public_AudioClip_AudioClip_PDM_11(AudioClip param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_PDM_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
		}
	}

	// Token: 0x060008F8 RID: 2296 RVA: 0x00038CE0 File Offset: 0x00036EE0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35867, XrefRangeEnd = 35874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AudioClip Method_Public_AudioClip_AudioClip_PDM_12(AudioClip param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_PDM_12, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
		}
	}

	// Token: 0x060008F9 RID: 2297 RVA: 0x00038D50 File Offset: 0x00036F50
	[CallerCount(12)]
	[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<float> Method_Public_Il2CppStructArray_1_Single_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
	}

	// Token: 0x060008FA RID: 2298 RVA: 0x00038DA8 File Offset: 0x00036FA8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35874, XrefRangeEnd = 35897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Private_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060008FB RID: 2299 RVA: 0x00038DEC File Offset: 0x00036FEC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35897, XrefRangeEnd = 35899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static MonoBehaviourPublicInHOBoreQu1SidaouSiUnique Method_Public_Static_MonoBehaviourPublicInHOBoreQu1SidaouSiUnique_PDM_1()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Static_MonoBehaviourPublicInHOBoreQu1SidaouSiUnique_PDM_1, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>(intPtr3) : null;
	}

	// Token: 0x060008FC RID: 2300 RVA: 0x00038E34 File Offset: 0x00037034
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35899, XrefRangeEnd = 35900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Single_PDM_4(float param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060008FD RID: 2301 RVA: 0x00038E88 File Offset: 0x00037088
	[CallerCount(12)]
	[CachedScanResults(RefRangeStart = 35948, RefRangeEnd = 35960, XrefRangeStart = 35900, XrefRangeEnd = 35948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ExportClip(string param_1, AudioClip param_2, Action<AudioClip, string> param_3 = null, GameObject param_4 = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_4);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_ExportClip_Public_Void_String_AudioClip_Action_2_AudioClip_String_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060008FE RID: 2302 RVA: 0x00038F2C File Offset: 0x0003712C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 35969, RefRangeEnd = 35970, XrefRangeStart = 35960, XrefRangeEnd = 35969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AudioClip Method_Public_AudioClip_AudioClip_PDM_13(AudioClip param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_PDM_13, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
		}
	}

	// Token: 0x060008FF RID: 2303 RVA: 0x00038F9C File Offset: 0x0003719C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35970, XrefRangeEnd = 35971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetMicPlayBackVolume(float param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_SetMicPlayBackVolume_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000900 RID: 2304 RVA: 0x00038FF0 File Offset: 0x000371F0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35971, XrefRangeEnd = 35976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe KeyValuePair<AudioClip, AudioClip> Method_Public_KeyValuePair_2_AudioClip_AudioClip_AudioClip_Int32_PDM_3(AudioClip param_1, int param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_KeyValuePair_2_AudioClip_AudioClip_AudioClip_Int32_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return new KeyValuePair<AudioClip, AudioClip>(intPtr);
	}

	// Token: 0x06000901 RID: 2305 RVA: 0x00039068 File Offset: 0x00037268
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35976, XrefRangeEnd = 35978, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static MonoBehaviourPublicInHOBoreQu1SidaouSiUnique Method_Public_Static_MonoBehaviourPublicInHOBoreQu1SidaouSiUnique_PDM_2()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Static_MonoBehaviourPublicInHOBoreQu1SidaouSiUnique_PDM_2, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>(intPtr3) : null;
	}

	// Token: 0x06000902 RID: 2306 RVA: 0x000390B0 File Offset: 0x000372B0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35978, XrefRangeEnd = 35983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Il2CppStructArray_1_Single_Int32_PDM_2(Il2CppStructArray<float> param_1, int param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_Il2CppStructArray_1_Single_Int32_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000903 RID: 2307 RVA: 0x0003911C File Offset: 0x0003731C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 35990, RefRangeEnd = 35991, XrefRangeStart = 35983, XrefRangeEnd = 35990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Private_IEnumerator_String_Action_2_AudioClip_String_String_PDM_1(string param_1, Action<AudioClip, string> param_2, string param_3 = "wav")
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_3);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Private_IEnumerator_String_Action_2_AudioClip_String_String_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x06000904 RID: 2308 RVA: 0x000391BC File Offset: 0x000373BC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 35991, XrefRangeEnd = 35993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static MonoBehaviourPublicInHOBoreQu1SidaouSiUnique Method_Public_Static_MonoBehaviourPublicInHOBoreQu1SidaouSiUnique_PDM_3()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Static_MonoBehaviourPublicInHOBoreQu1SidaouSiUnique_PDM_3, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>(intPtr3) : null;
	}

	// Token: 0x06000905 RID: 2309 RVA: 0x00039204 File Offset: 0x00037404
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 36015, RefRangeEnd = 36016, XrefRangeStart = 35993, XrefRangeEnd = 36015, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void StopMicRecording(string param_1, Action<AudioClip, string> param_2 = null, GameObject param_3 = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_StopMicRecording_Public_Void_String_Action_2_AudioClip_String_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000906 RID: 2310 RVA: 0x00039290 File Offset: 0x00037490
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 36016, XrefRangeEnd = 36039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Private_Void_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000907 RID: 2311 RVA: 0x000392D4 File Offset: 0x000374D4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 36039, XrefRangeEnd = 36062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_Action_2_AudioClip_String_GameObject_PDM_9(string param_1, Action<AudioClip, string> param_2 = null, GameObject param_3 = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_GameObject_PDM_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000908 RID: 2312 RVA: 0x00039360 File Offset: 0x00037560
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 36062, XrefRangeEnd = 36085, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_Action_2_AudioClip_String_GameObject_PDM_10(string param_1, Action<AudioClip, string> param_2 = null, GameObject param_3 = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_GameObject_PDM_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000909 RID: 2313 RVA: 0x000393EC File Offset: 0x000375EC
	[CallerCount(0)]
	public unsafe void Method_Public_Void_Single_PDM_5(float param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600090A RID: 2314 RVA: 0x00039440 File Offset: 0x00037640
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 36088, RefRangeEnd = 36091, XrefRangeStart = 36085, XrefRangeEnd = 36088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CropAudioClip(string param_1, int param_2, int param_3, AudioClip param_4, Action<AudioClip, string> param_5 = null, GameObject param_6 = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_4);
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_5);
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_6);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_CropAudioClip_Public_Void_String_Int32_Int32_AudioClip_Action_2_AudioClip_String_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600090B RID: 2315 RVA: 0x00039508 File Offset: 0x00037708
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 36098, RefRangeEnd = 36099, XrefRangeStart = 36091, XrefRangeEnd = 36098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AudioClip RemoveSilenceFromFrontOfAudioClip(AudioClip param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_RemoveSilenceFromFrontOfAudioClip_Public_AudioClip_AudioClip_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
		}
	}

	// Token: 0x0600090C RID: 2316 RVA: 0x00039578 File Offset: 0x00037778
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 36099, XrefRangeEnd = 36101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static MonoBehaviourPublicInHOBoreQu1SidaouSiUnique Method_Public_Static_MonoBehaviourPublicInHOBoreQu1SidaouSiUnique_PDM_4()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Static_MonoBehaviourPublicInHOBoreQu1SidaouSiUnique_PDM_4, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>(intPtr3) : null;
	}

	// Token: 0x0600090D RID: 2317 RVA: 0x000395C0 File Offset: 0x000377C0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 36101, XrefRangeEnd = 36102, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Single_PDM_6(float param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600090E RID: 2318 RVA: 0x00039614 File Offset: 0x00037814
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 36119, RefRangeEnd = 36123, XrefRangeStart = 36102, XrefRangeEnd = 36119, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AudioClip TrimFrontOfAudioClip(AudioClip param_1, int param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_TrimFrontOfAudioClip_Public_AudioClip_AudioClip_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
	}

	// Token: 0x0600090F RID: 2319 RVA: 0x00039694 File Offset: 0x00037894
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 36123, XrefRangeEnd = 36146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Private_Void_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000910 RID: 2320 RVA: 0x000396D8 File Offset: 0x000378D8
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 36156, RefRangeEnd = 36157, XrefRangeStart = 36146, XrefRangeEnd = 36156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Int32_PDM_3(int param_1 = 300)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000911 RID: 2321 RVA: 0x0003972C File Offset: 0x0003792C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 36157, XrefRangeEnd = 36163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Private_IEnumerator_String_Action_2_AudioClip_String_PDM_3(string param_1, Action<AudioClip, string> param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Private_IEnumerator_String_Action_2_AudioClip_String_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x06000912 RID: 2322 RVA: 0x000397B4 File Offset: 0x000379B4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 36163, XrefRangeEnd = 36165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static MonoBehaviourPublicInHOBoreQu1SidaouSiUnique Method_Public_Static_MonoBehaviourPublicInHOBoreQu1SidaouSiUnique_PDM_5()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Static_MonoBehaviourPublicInHOBoreQu1SidaouSiUnique_PDM_5, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>(intPtr3) : null;
	}

	// Token: 0x06000913 RID: 2323 RVA: 0x000397FC File Offset: 0x000379FC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_Action_2_AudioClip_String_0(string param_1, Action<AudioClip, string> param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000914 RID: 2324 RVA: 0x00039870 File Offset: 0x00037A70
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 36182, RefRangeEnd = 36184, XrefRangeStart = 36165, XrefRangeEnd = 36182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AudioClip Method_Public_AudioClip_AudioClip_Int32_PDM_4(AudioClip param_1, int param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_Int32_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
	}

	// Token: 0x06000915 RID: 2325 RVA: 0x000398F0 File Offset: 0x00037AF0
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 36192, RefRangeEnd = 36193, XrefRangeStart = 36184, XrefRangeEnd = 36192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AudioClip Method_Public_AudioClip_AudioClip_PDM_14(AudioClip param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_PDM_14, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
		}
	}

	// Token: 0x06000916 RID: 2326 RVA: 0x00039960 File Offset: 0x00037B60
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 36193, XrefRangeEnd = 36203, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_Action_2_AudioClip_String_String_PDM_4(string param_1, Action<AudioClip, string> param_2, string param_3 = "wav")
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_3);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_String_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000917 RID: 2327 RVA: 0x000399EC File Offset: 0x00037BEC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 36203, XrefRangeEnd = 36224, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe KeyValuePair<AudioClip, AudioClip> Method_Public_KeyValuePair_2_AudioClip_AudioClip_AudioClip_Int32_PDM_4(AudioClip param_1, int param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_KeyValuePair_2_AudioClip_AudioClip_AudioClip_Int32_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return new KeyValuePair<AudioClip, AudioClip>(intPtr);
	}

	// Token: 0x06000918 RID: 2328 RVA: 0x00039A64 File Offset: 0x00037C64
	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 36245, RefRangeEnd = 36250, XrefRangeStart = 36224, XrefRangeEnd = 36245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void StopAudioListenerRecording(string param_1, Action<AudioClip, string> param_2 = null, GameObject param_3 = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_StopAudioListenerRecording_Public_Void_String_Action_2_AudioClip_String_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000919 RID: 2329 RVA: 0x00039AF0 File Offset: 0x00037CF0
	// Note: this type is marked as 'beforefieldinit'.
	static MonoBehaviourPublicInHOBoreQu1SidaouSiUnique()
	{
		Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "RARE");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, "HOGKFBLFBGN");
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeFieldInfoPtr_recOutput = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, "recOutput");
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeFieldInfoPtr_dataQ = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, "dataQ");
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeFieldInfoPtr_outputVol = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, "outputVol");
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, "GAGMEPHKPHM");
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, "LLEKFCGAOHH");
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeFieldInfoPtr_field_Private_GameObject_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, "MNHEBIKJNBN");
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, "AAMKPDFHFAF");
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeFieldInfoPtr_field_Private_AudioSource_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, "OBFDBKDOFHM");
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeFieldInfoPtr_field_Private_Boolean_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, "ANNMFACCNHH");
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeFieldInfoPtr__Instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, "_Instance");
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_KeyValuePair_2_AudioClip_AudioClip_AudioClip_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664855);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664856);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_RemoveSilenceFromEndOfAudioClip_Public_AudioClip_AudioClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664857);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_String_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664858);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_GameObject_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664859);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664860);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664861);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_GameObject_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664862);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Private_IEnumerator_String_Action_2_AudioClip_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664863);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Private_Void_FileStream_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664864);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_SplitAudioClip_Public_KeyValuePair_2_AudioClip_AudioClip_AudioClip_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664865);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664866);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_Int32_Int32_AudioClip_Action_2_AudioClip_String_GameObject_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664867);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_Il2CppStructArray_1_Single_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664868);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_String_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664869);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_KeyValuePair_2_AudioClip_AudioClip_AudioClip_Int32_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664870);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_GetAudioLevels_Public_Il2CppStructArray_1_Single_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664871);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664872);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664873);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664874);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_MakeAudioClipMono_Public_AudioClip_AudioClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664875);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_OnAudioFilterRead_Public_Void_Il2CppStructArray_1_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664876);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664877);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_GameObject_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664878);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_GetAudioClipFromFile_Public_Void_String_Action_2_AudioClip_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664879);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_Int32_Int32_AudioClip_Action_2_AudioClip_String_GameObject_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664880);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664881);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664882);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664883);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664884);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Private_IEnumerator_String_Action_2_AudioClip_String_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664885);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_GameObject_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664886);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_String_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664887);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664888);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664889);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_Int32_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664890);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664891);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Private_IEnumerator_String_Action_2_AudioClip_String_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664892);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_GameObject_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664893);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664894);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_SetMicPlayBack_Public_Void_Boolean_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664895);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Static_MonoBehaviourPublicInHOBoreQu1SidaouSiUnique_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664896);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664897);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Private_IEnumerator_String_Action_2_AudioClip_String_String_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664898);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664899);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_StartMicRecording_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664900);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_String_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664901);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_GetAudioClipFromURL_Public_Void_String_Action_2_AudioClip_String_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664902);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_GameObject_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664903);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_GameObject_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664904);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_OutputVolume_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664905);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664906);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664907);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664908);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Private_IEnumerator_String_Action_2_AudioClip_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664909);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_Int32_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664910);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Private_IEnumerator_String_Action_2_AudioClip_String_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664911);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_AudioClip_Action_2_AudioClip_String_GameObject_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664912);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664913);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664914);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_get_Instance_Public_Static_get_MonoBehaviourPublicInHOBoreQu1SidaouSiUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664915);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664916);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_TrimEndOfAudioClip_Public_AudioClip_AudioClip_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664917);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_GameObject_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664918);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_Il2CppStructArray_1_Single_Int32_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664919);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_KeyValuePair_2_AudioClip_AudioClip_AudioClip_Int32_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664920);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_StartAudioListenerRecording_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664921);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_AudioClip_Action_2_AudioClip_String_GameObject_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664922);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Private_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664923);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664924);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_GameObject_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664925);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664926);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_Int32_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664927);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664928);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664929);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664930);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664931);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664932);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664933);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_PDM_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664934);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664935);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Private_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664936);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Static_MonoBehaviourPublicInHOBoreQu1SidaouSiUnique_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664937);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664938);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_ExportClip_Public_Void_String_AudioClip_Action_2_AudioClip_String_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664939);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_PDM_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664940);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_SetMicPlayBackVolume_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664941);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_KeyValuePair_2_AudioClip_AudioClip_AudioClip_Int32_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664942);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Static_MonoBehaviourPublicInHOBoreQu1SidaouSiUnique_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664943);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_Il2CppStructArray_1_Single_Int32_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664944);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Private_IEnumerator_String_Action_2_AudioClip_String_String_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664945);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Static_MonoBehaviourPublicInHOBoreQu1SidaouSiUnique_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664946);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_StopMicRecording_Public_Void_String_Action_2_AudioClip_String_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664947);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Private_Void_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664948);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_GameObject_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664949);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_GameObject_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664950);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664951);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_CropAudioClip_Public_Void_String_Int32_Int32_AudioClip_Action_2_AudioClip_String_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664952);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_RemoveSilenceFromFrontOfAudioClip_Public_AudioClip_AudioClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664953);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Static_MonoBehaviourPublicInHOBoreQu1SidaouSiUnique_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664954);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664955);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_TrimFrontOfAudioClip_Public_AudioClip_AudioClip_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664956);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Private_Void_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664957);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664958);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Private_IEnumerator_String_Action_2_AudioClip_String_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664959);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Static_MonoBehaviourPublicInHOBoreQu1SidaouSiUnique_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664960);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664961);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_Int32_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664962);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_PDM_14 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664963);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_String_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664964);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_Method_Public_KeyValuePair_2_AudioClip_AudioClip_AudioClip_Int32_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664965);
		MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeMethodInfoPtr_StopAudioListenerRecording_Public_Void_String_Action_2_AudioClip_String_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, 100664966);
	}

	// Token: 0x0600091A RID: 2330 RVA: 0x000057FC File Offset: 0x000039FC
	public MonoBehaviourPublicInHOBoreQu1SidaouSiUnique(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x1700013D RID: 317
	// (get) Token: 0x0600091B RID: 2331 RVA: 0x0003A4BC File Offset: 0x000386BC
	// (set) Token: 0x0600091C RID: 2332 RVA: 0x0003A4E4 File Offset: 0x000386E4
	public unsafe int field_Private_Int32_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeFieldInfoPtr_field_Private_Int32_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
		}
	}

	// Token: 0x1700013E RID: 318
	// (get) Token: 0x0600091D RID: 2333 RVA: 0x0003A508 File Offset: 0x00038708
	// (set) Token: 0x0600091E RID: 2334 RVA: 0x0003A530 File Offset: 0x00038730
	public unsafe bool recOutput
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeFieldInfoPtr_recOutput);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeFieldInfoPtr_recOutput)) = value;
		}
	}

	// Token: 0x1700013F RID: 319
	// (get) Token: 0x0600091F RID: 2335 RVA: 0x0003A554 File Offset: 0x00038754
	// (set) Token: 0x06000920 RID: 2336 RVA: 0x0003A588 File Offset: 0x00038788
	public unsafe Queue<float> dataQ
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeFieldInfoPtr_dataQ);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Queue<float>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeFieldInfoPtr_dataQ), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000140 RID: 320
	// (get) Token: 0x06000921 RID: 2337 RVA: 0x0003A5B0 File Offset: 0x000387B0
	// (set) Token: 0x06000922 RID: 2338 RVA: 0x0003A5D8 File Offset: 0x000387D8
	public unsafe float outputVol
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeFieldInfoPtr_outputVol);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeFieldInfoPtr_outputVol)) = value;
		}
	}

	// Token: 0x17000141 RID: 321
	// (get) Token: 0x06000923 RID: 2339 RVA: 0x0003A5FC File Offset: 0x000387FC
	// (set) Token: 0x06000924 RID: 2340 RVA: 0x0003A624 File Offset: 0x00038824
	public unsafe bool field_Private_Boolean_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeFieldInfoPtr_field_Private_Boolean_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
		}
	}

	// Token: 0x17000142 RID: 322
	// (get) Token: 0x06000925 RID: 2341 RVA: 0x0003A648 File Offset: 0x00038848
	// (set) Token: 0x06000926 RID: 2342 RVA: 0x0003A670 File Offset: 0x00038870
	public unsafe bool field_Private_Boolean_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeFieldInfoPtr_field_Private_Boolean_1);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
		}
	}

	// Token: 0x17000143 RID: 323
	// (get) Token: 0x06000927 RID: 2343 RVA: 0x0003A694 File Offset: 0x00038894
	// (set) Token: 0x06000928 RID: 2344 RVA: 0x0003A6C8 File Offset: 0x000388C8
	public unsafe GameObject field_Private_GameObject_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeFieldInfoPtr_field_Private_GameObject_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeFieldInfoPtr_field_Private_GameObject_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000144 RID: 324
	// (get) Token: 0x06000929 RID: 2345 RVA: 0x0003A6F0 File Offset: 0x000388F0
	// (set) Token: 0x0600092A RID: 2346 RVA: 0x0003A724 File Offset: 0x00038924
	public unsafe Il2CppStructArray<float> field_Private_Il2CppStructArray_1_Single_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Single_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Single_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000145 RID: 325
	// (get) Token: 0x0600092B RID: 2347 RVA: 0x0003A74C File Offset: 0x0003894C
	// (set) Token: 0x0600092C RID: 2348 RVA: 0x0003A780 File Offset: 0x00038980
	public unsafe AudioSource field_Private_AudioSource_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeFieldInfoPtr_field_Private_AudioSource_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioSource>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeFieldInfoPtr_field_Private_AudioSource_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000146 RID: 326
	// (get) Token: 0x0600092D RID: 2349 RVA: 0x0003A7A8 File Offset: 0x000389A8
	// (set) Token: 0x0600092E RID: 2350 RVA: 0x0003A7D0 File Offset: 0x000389D0
	public unsafe bool field_Private_Boolean_2
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeFieldInfoPtr_field_Private_Boolean_2);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeFieldInfoPtr_field_Private_Boolean_2)) = value;
		}
	}

	// Token: 0x17000147 RID: 327
	// (get) Token: 0x0600092F RID: 2351 RVA: 0x0003A7F4 File Offset: 0x000389F4
	// (set) Token: 0x06000930 RID: 2352 RVA: 0x0003A81F File Offset: 0x00038A1F
	public unsafe static MonoBehaviourPublicInHOBoreQu1SidaouSiUnique _Instance
	{
		get
		{
			IntPtr intPtr;
			IL2CPP.il2cpp_field_static_get_value(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeFieldInfoPtr__Instance, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.NativeFieldInfoPtr__Instance, IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x0400074E RID: 1870
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

	// Token: 0x0400074F RID: 1871
	private static readonly IntPtr NativeFieldInfoPtr_recOutput;

	// Token: 0x04000750 RID: 1872
	private static readonly IntPtr NativeFieldInfoPtr_dataQ;

	// Token: 0x04000751 RID: 1873
	private static readonly IntPtr NativeFieldInfoPtr_outputVol;

	// Token: 0x04000752 RID: 1874
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

	// Token: 0x04000753 RID: 1875
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

	// Token: 0x04000754 RID: 1876
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_GameObject_0;

	// Token: 0x04000755 RID: 1877
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Single_0;

	// Token: 0x04000756 RID: 1878
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_AudioSource_0;

	// Token: 0x04000757 RID: 1879
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_2;

	// Token: 0x04000758 RID: 1880
	private static readonly IntPtr NativeFieldInfoPtr__Instance;

	// Token: 0x04000759 RID: 1881
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_KeyValuePair_2_AudioClip_AudioClip_AudioClip_Int32_PDM_0;

	// Token: 0x0400075A RID: 1882
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_PDM_0;

	// Token: 0x0400075B RID: 1883
	private static readonly IntPtr NativeMethodInfoPtr_RemoveSilenceFromEndOfAudioClip_Public_AudioClip_AudioClip_0;

	// Token: 0x0400075C RID: 1884
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_String_PDM_0;

	// Token: 0x0400075D RID: 1885
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_GameObject_PDM_0;

	// Token: 0x0400075E RID: 1886
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_0;

	// Token: 0x0400075F RID: 1887
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_0;

	// Token: 0x04000760 RID: 1888
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_GameObject_PDM_1;

	// Token: 0x04000761 RID: 1889
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_String_Action_2_AudioClip_String_String_0;

	// Token: 0x04000762 RID: 1890
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_FileStream_Int32_Int32_0;

	// Token: 0x04000763 RID: 1891
	private static readonly IntPtr NativeMethodInfoPtr_SplitAudioClip_Public_KeyValuePair_2_AudioClip_AudioClip_AudioClip_Int32_0;

	// Token: 0x04000764 RID: 1892
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_0;

	// Token: 0x04000765 RID: 1893
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_Int32_Int32_AudioClip_Action_2_AudioClip_String_GameObject_PDM_0;

	// Token: 0x04000766 RID: 1894
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Il2CppStructArray_1_Single_Int32_PDM_0;

	// Token: 0x04000767 RID: 1895
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_String_PDM_1;

	// Token: 0x04000768 RID: 1896
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_KeyValuePair_2_AudioClip_AudioClip_AudioClip_Int32_PDM_1;

	// Token: 0x04000769 RID: 1897
	private static readonly IntPtr NativeMethodInfoPtr_GetAudioLevels_Public_Il2CppStructArray_1_Single_3;

	// Token: 0x0400076A RID: 1898
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_PDM_1;

	// Token: 0x0400076B RID: 1899
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_PDM_2;

	// Token: 0x0400076C RID: 1900
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_PDM_3;

	// Token: 0x0400076D RID: 1901
	private static readonly IntPtr NativeMethodInfoPtr_MakeAudioClipMono_Public_AudioClip_AudioClip_0;

	// Token: 0x0400076E RID: 1902
	private static readonly IntPtr NativeMethodInfoPtr_OnAudioFilterRead_Public_Void_Il2CppStructArray_1_Single_Int32_0;

	// Token: 0x0400076F RID: 1903
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_1;

	// Token: 0x04000770 RID: 1904
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_GameObject_PDM_2;

	// Token: 0x04000771 RID: 1905
	private static readonly IntPtr NativeMethodInfoPtr_GetAudioClipFromFile_Public_Void_String_Action_2_AudioClip_String_String_0;

	// Token: 0x04000772 RID: 1906
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_Int32_Int32_AudioClip_Action_2_AudioClip_String_GameObject_PDM_1;

	// Token: 0x04000773 RID: 1907
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_Int32_PDM_0;

	// Token: 0x04000774 RID: 1908
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_0;

	// Token: 0x04000775 RID: 1909
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_PDM_4;

	// Token: 0x04000776 RID: 1910
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_PDM_5;

	// Token: 0x04000777 RID: 1911
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_String_Action_2_AudioClip_String_PDM_0;

	// Token: 0x04000778 RID: 1912
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_GameObject_PDM_3;

	// Token: 0x04000779 RID: 1913
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_String_PDM_2;

	// Token: 0x0400077A RID: 1914
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x0400077B RID: 1915
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_1;

	// Token: 0x0400077C RID: 1916
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_Int32_PDM_1;

	// Token: 0x0400077D RID: 1917
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_1;

	// Token: 0x0400077E RID: 1918
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_String_Action_2_AudioClip_String_PDM_1;

	// Token: 0x0400077F RID: 1919
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_GameObject_PDM_4;

	// Token: 0x04000780 RID: 1920
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_PDM_6;

	// Token: 0x04000781 RID: 1921
	private static readonly IntPtr NativeMethodInfoPtr_SetMicPlayBack_Public_Void_Boolean_1;

	// Token: 0x04000782 RID: 1922
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_MonoBehaviourPublicInHOBoreQu1SidaouSiUnique_PDM_0;

	// Token: 0x04000783 RID: 1923
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_1;

	// Token: 0x04000784 RID: 1924
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_String_Action_2_AudioClip_String_String_PDM_0;

	// Token: 0x04000785 RID: 1925
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_2;

	// Token: 0x04000786 RID: 1926
	private static readonly IntPtr NativeMethodInfoPtr_StartMicRecording_Public_Void_Int32_0;

	// Token: 0x04000787 RID: 1927
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_String_PDM_3;

	// Token: 0x04000788 RID: 1928
	private static readonly IntPtr NativeMethodInfoPtr_GetAudioClipFromURL_Public_Void_String_Action_2_AudioClip_String_1;

	// Token: 0x04000789 RID: 1929
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_GameObject_PDM_5;

	// Token: 0x0400078A RID: 1930
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_GameObject_PDM_6;

	// Token: 0x0400078B RID: 1931
	private static readonly IntPtr NativeMethodInfoPtr_OutputVolume_Public_Void_Single_0;

	// Token: 0x0400078C RID: 1932
	private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

	// Token: 0x0400078D RID: 1933
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_0;

	// Token: 0x0400078E RID: 1934
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_PDM_0;

	// Token: 0x0400078F RID: 1935
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_String_Action_2_AudioClip_String_0;

	// Token: 0x04000790 RID: 1936
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_Int32_PDM_2;

	// Token: 0x04000791 RID: 1937
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_String_Action_2_AudioClip_String_PDM_2;

	// Token: 0x04000792 RID: 1938
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_AudioClip_Action_2_AudioClip_String_GameObject_PDM_0;

	// Token: 0x04000793 RID: 1939
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_PDM_7;

	// Token: 0x04000794 RID: 1940
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_PDM_8;

	// Token: 0x04000795 RID: 1941
	private static readonly IntPtr NativeMethodInfoPtr_get_Instance_Public_Static_get_MonoBehaviourPublicInHOBoreQu1SidaouSiUnique_0;

	// Token: 0x04000796 RID: 1942
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_PDM_9;

	// Token: 0x04000797 RID: 1943
	private static readonly IntPtr NativeMethodInfoPtr_TrimEndOfAudioClip_Public_AudioClip_AudioClip_Int32_0;

	// Token: 0x04000798 RID: 1944
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_GameObject_PDM_7;

	// Token: 0x04000799 RID: 1945
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Il2CppStructArray_1_Single_Int32_PDM_1;

	// Token: 0x0400079A RID: 1946
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_KeyValuePair_2_AudioClip_AudioClip_AudioClip_Int32_PDM_2;

	// Token: 0x0400079B RID: 1947
	private static readonly IntPtr NativeMethodInfoPtr_StartAudioListenerRecording_Public_Void_0;

	// Token: 0x0400079C RID: 1948
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_AudioClip_Action_2_AudioClip_String_GameObject_PDM_1;

	// Token: 0x0400079D RID: 1949
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_0;

	// Token: 0x0400079E RID: 1950
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_2;

	// Token: 0x0400079F RID: 1951
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_GameObject_PDM_8;

	// Token: 0x040007A0 RID: 1952
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_PDM_1;

	// Token: 0x040007A1 RID: 1953
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_Int32_PDM_3;

	// Token: 0x040007A2 RID: 1954
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_2;

	// Token: 0x040007A3 RID: 1955
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_3;

	// Token: 0x040007A4 RID: 1956
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_PDM_2;

	// Token: 0x040007A5 RID: 1957
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_3;

	// Token: 0x040007A6 RID: 1958
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_PDM_10;

	// Token: 0x040007A7 RID: 1959
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_PDM_11;

	// Token: 0x040007A8 RID: 1960
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_PDM_12;

	// Token: 0x040007A9 RID: 1961
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_2;

	// Token: 0x040007AA RID: 1962
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_1;

	// Token: 0x040007AB RID: 1963
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_MonoBehaviourPublicInHOBoreQu1SidaouSiUnique_PDM_1;

	// Token: 0x040007AC RID: 1964
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_4;

	// Token: 0x040007AD RID: 1965
	private static readonly IntPtr NativeMethodInfoPtr_ExportClip_Public_Void_String_AudioClip_Action_2_AudioClip_String_GameObject_0;

	// Token: 0x040007AE RID: 1966
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_PDM_13;

	// Token: 0x040007AF RID: 1967
	private static readonly IntPtr NativeMethodInfoPtr_SetMicPlayBackVolume_Public_Void_Single_0;

	// Token: 0x040007B0 RID: 1968
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_KeyValuePair_2_AudioClip_AudioClip_AudioClip_Int32_PDM_3;

	// Token: 0x040007B1 RID: 1969
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_MonoBehaviourPublicInHOBoreQu1SidaouSiUnique_PDM_2;

	// Token: 0x040007B2 RID: 1970
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Il2CppStructArray_1_Single_Int32_PDM_2;

	// Token: 0x040007B3 RID: 1971
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_String_Action_2_AudioClip_String_String_PDM_1;

	// Token: 0x040007B4 RID: 1972
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_MonoBehaviourPublicInHOBoreQu1SidaouSiUnique_PDM_3;

	// Token: 0x040007B5 RID: 1973
	private static readonly IntPtr NativeMethodInfoPtr_StopMicRecording_Public_Void_String_Action_2_AudioClip_String_GameObject_0;

	// Token: 0x040007B6 RID: 1974
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_2;

	// Token: 0x040007B7 RID: 1975
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_GameObject_PDM_9;

	// Token: 0x040007B8 RID: 1976
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_GameObject_PDM_10;

	// Token: 0x040007B9 RID: 1977
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_5;

	// Token: 0x040007BA RID: 1978
	private static readonly IntPtr NativeMethodInfoPtr_CropAudioClip_Public_Void_String_Int32_Int32_AudioClip_Action_2_AudioClip_String_GameObject_0;

	// Token: 0x040007BB RID: 1979
	private static readonly IntPtr NativeMethodInfoPtr_RemoveSilenceFromFrontOfAudioClip_Public_AudioClip_AudioClip_0;

	// Token: 0x040007BC RID: 1980
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_MonoBehaviourPublicInHOBoreQu1SidaouSiUnique_PDM_4;

	// Token: 0x040007BD RID: 1981
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_6;

	// Token: 0x040007BE RID: 1982
	private static readonly IntPtr NativeMethodInfoPtr_TrimFrontOfAudioClip_Public_AudioClip_AudioClip_Int32_0;

	// Token: 0x040007BF RID: 1983
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_3;

	// Token: 0x040007C0 RID: 1984
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_3;

	// Token: 0x040007C1 RID: 1985
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_String_Action_2_AudioClip_String_PDM_3;

	// Token: 0x040007C2 RID: 1986
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_MonoBehaviourPublicInHOBoreQu1SidaouSiUnique_PDM_5;

	// Token: 0x040007C3 RID: 1987
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_0;

	// Token: 0x040007C4 RID: 1988
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_Int32_PDM_4;

	// Token: 0x040007C5 RID: 1989
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_AudioClip_AudioClip_PDM_14;

	// Token: 0x040007C6 RID: 1990
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_Action_2_AudioClip_String_String_PDM_4;

	// Token: 0x040007C7 RID: 1991
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_KeyValuePair_2_AudioClip_AudioClip_AudioClip_Int32_PDM_4;

	// Token: 0x040007C8 RID: 1992
	private static readonly IntPtr NativeMethodInfoPtr_StopAudioListenerRecording_Public_Void_String_Action_2_AudioClip_String_GameObject_0;

	// Token: 0x02000034 RID: 52
	[ObfuscatedName("RARE/OGIPCCOPCEI")]
	public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique : global::Il2CppSystem.Object
	{
		// Token: 0x06000931 RID: 2353 RVA: 0x0003A834 File Offset: 0x00038A34
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000932 RID: 2354 RVA: 0x0003A894 File Offset: 0x00038A94
		[CallerCount(232)]
		[CachedScanResults(RefRangeStart = 34514, RefRangeEnd = 34746, XrefRangeStart = 34511, XrefRangeEnd = 34514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000933 RID: 2355 RVA: 0x0003A8D8 File Offset: 0x00038AD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 34746, XrefRangeEnd = 34752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000934 RID: 2356 RVA: 0x0003A91C File Offset: 0x00038B1C
		public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x06000935 RID: 2357 RVA: 0x0003A974 File Offset: 0x00038B74
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 34755, RefRangeEnd = 34758, XrefRangeStart = 34752, XrefRangeEnd = 34755, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique.NativeMethodInfoPtr_Method_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x06000936 RID: 2358 RVA: 0x0003A9B8 File Offset: 0x00038BB8
		public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x0003AA10 File Offset: 0x00038C10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 34758, XrefRangeEnd = 34801, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000938 RID: 2360 RVA: 0x0003AA60 File Offset: 0x00038C60
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique()
		{
			Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, "OGIPCCOPCEI");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique>.NativeClassPtr);
			MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique>.NativeClassPtr, "<>1__state");
			MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique>.NativeClassPtr, "<>2__current");
			MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique.NativeFieldInfoPtr_fileName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique>.NativeClassPtr, "fileName");
			MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique.NativeFieldInfoPtr_fileType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique>.NativeClassPtr, "fileType");
			MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique.NativeFieldInfoPtr_callBackFunction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique>.NativeClassPtr, "callBackFunction");
			MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique.NativeFieldInfoPtr__www_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique>.NativeClassPtr, "<www>5__2");
			MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique>.NativeClassPtr, 100664967);
			MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique>.NativeClassPtr, 100664968);
			MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique>.NativeClassPtr, 100664969);
			MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique>.NativeClassPtr, 100664970);
			MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique.NativeMethodInfoPtr_Method_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique>.NativeClassPtr, 100664971);
			MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique>.NativeClassPtr, 100664972);
			MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique>.NativeClassPtr, 100664973);
		}

		// Token: 0x06000939 RID: 2361 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x0600093A RID: 2362 RVA: 0x0003AB90 File Offset: 0x00038D90
		// (set) Token: 0x0600093B RID: 2363 RVA: 0x0003ABB8 File Offset: 0x00038DB8
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x0600093C RID: 2364 RVA: 0x0003ABDC File Offset: 0x00038DDC
		// (set) Token: 0x0600093D RID: 2365 RVA: 0x0003AC10 File Offset: 0x00038E10
		public unsafe global::Il2CppSystem.Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x0600093E RID: 2366 RVA: 0x0003AC38 File Offset: 0x00038E38
		// (set) Token: 0x0600093F RID: 2367 RVA: 0x0003AC61 File Offset: 0x00038E61
		public unsafe string fileName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique.NativeFieldInfoPtr_fileName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique.NativeFieldInfoPtr_fileName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x06000940 RID: 2368 RVA: 0x0003AC88 File Offset: 0x00038E88
		// (set) Token: 0x06000941 RID: 2369 RVA: 0x0003ACB1 File Offset: 0x00038EB1
		public unsafe string fileType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique.NativeFieldInfoPtr_fileType);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique.NativeFieldInfoPtr_fileType), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000942 RID: 2370 RVA: 0x0003ACD8 File Offset: 0x00038ED8
		// (set) Token: 0x06000943 RID: 2371 RVA: 0x0003AD0C File Offset: 0x00038F0C
		public unsafe Action<AudioClip, string> callBackFunction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique.NativeFieldInfoPtr_callBackFunction);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<AudioClip, string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique.NativeFieldInfoPtr_callBackFunction), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000944 RID: 2372 RVA: 0x0003AD34 File Offset: 0x00038F34
		// (set) Token: 0x06000945 RID: 2373 RVA: 0x0003AD68 File Offset: 0x00038F68
		public unsafe UnityWebRequest _www_5__2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique.NativeFieldInfoPtr__www_5__2);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityWebRequest>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStfiAcStfi2AucaUnique.NativeFieldInfoPtr__www_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040007C9 RID: 1993
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x040007CA RID: 1994
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x040007CB RID: 1995
		private static readonly IntPtr NativeFieldInfoPtr_fileName;

		// Token: 0x040007CC RID: 1996
		private static readonly IntPtr NativeFieldInfoPtr_fileType;

		// Token: 0x040007CD RID: 1997
		private static readonly IntPtr NativeFieldInfoPtr_callBackFunction;

		// Token: 0x040007CE RID: 1998
		private static readonly IntPtr NativeFieldInfoPtr__www_5__2;

		// Token: 0x040007CF RID: 1999
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x040007D0 RID: 2000
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x040007D1 RID: 2001
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x040007D2 RID: 2002
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x040007D3 RID: 2003
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_0;

		// Token: 0x040007D4 RID: 2004
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x040007D5 RID: 2005
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;
	}

	// Token: 0x02000035 RID: 53
	[ObfuscatedName("RARE/ALHAGNFCDOH")]
	public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSturAc2AucaStObUnique : global::Il2CppSystem.Object
	{
		// Token: 0x06000946 RID: 2374 RVA: 0x0003AD90 File Offset: 0x00038F90
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSturAc2AucaStObUnique(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSturAc2AucaStObUnique>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSturAc2AucaStObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000947 RID: 2375 RVA: 0x0003ADF0 File Offset: 0x00038FF0
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSturAc2AucaStObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000948 RID: 2376 RVA: 0x0003AE34 File Offset: 0x00039034
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 34801, XrefRangeEnd = 34807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSturAc2AucaStObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000949 RID: 2377 RVA: 0x0003AE84 File Offset: 0x00039084
		public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSturAc2AucaStObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600094A RID: 2378 RVA: 0x0003AEDC File Offset: 0x000390DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 34807, XrefRangeEnd = 34813, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSturAc2AucaStObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x0600094B RID: 2379 RVA: 0x0003AF20 File Offset: 0x00039120
		public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSturAc2AucaStObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x0003AF78 File Offset: 0x00039178
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSturAc2AucaStObUnique()
		{
			Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSturAc2AucaStObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique>.NativeClassPtr, "ALHAGNFCDOH");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSturAc2AucaStObUnique>.NativeClassPtr);
			MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSturAc2AucaStObUnique.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSturAc2AucaStObUnique>.NativeClassPtr, "<>1__state");
			MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSturAc2AucaStObUnique.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSturAc2AucaStObUnique>.NativeClassPtr, "<>2__current");
			MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSturAc2AucaStObUnique.NativeFieldInfoPtr_urlPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSturAc2AucaStObUnique>.NativeClassPtr, "urlPath");
			MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSturAc2AucaStObUnique.NativeFieldInfoPtr_callBackFunction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSturAc2AucaStObUnique>.NativeClassPtr, "callBackFunction");
			MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSturAc2AucaStObUnique.NativeFieldInfoPtr__www_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSturAc2AucaStObUnique>.NativeClassPtr, "<www>5__2");
			MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSturAc2AucaStObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSturAc2AucaStObUnique>.NativeClassPtr, 100664974);
			MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSturAc2AucaStObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSturAc2AucaStObUnique>.NativeClassPtr, 100664975);
			MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSturAc2AucaStObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSturAc2AucaStObUnique>.NativeClassPtr, 100664976);
			MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSturAc2AucaStObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSturAc2AucaStObUnique>.NativeClassPtr, 100664977);
			MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSturAc2AucaStObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSturAc2AucaStObUnique>.NativeClassPtr, 100664978);
			MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSturAc2AucaStObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSturAc2AucaStObUnique>.NativeClassPtr, 100664979);
		}

		// Token: 0x0600094D RID: 2381 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSturAc2AucaStObUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x0600094E RID: 2382 RVA: 0x0003B080 File Offset: 0x00039280
		// (set) Token: 0x0600094F RID: 2383 RVA: 0x0003B0A8 File Offset: 0x000392A8
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSturAc2AucaStObUnique.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSturAc2AucaStObUnique.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x06000950 RID: 2384 RVA: 0x0003B0CC File Offset: 0x000392CC
		// (set) Token: 0x06000951 RID: 2385 RVA: 0x0003B100 File Offset: 0x00039300
		public unsafe global::Il2CppSystem.Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSturAc2AucaStObUnique.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSturAc2AucaStObUnique.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x06000952 RID: 2386 RVA: 0x0003B128 File Offset: 0x00039328
		// (set) Token: 0x06000953 RID: 2387 RVA: 0x0003B151 File Offset: 0x00039351
		public unsafe string urlPath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSturAc2AucaStObUnique.NativeFieldInfoPtr_urlPath);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSturAc2AucaStObUnique.NativeFieldInfoPtr_urlPath), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000954 RID: 2388 RVA: 0x0003B178 File Offset: 0x00039378
		// (set) Token: 0x06000955 RID: 2389 RVA: 0x0003B1AC File Offset: 0x000393AC
		public unsafe Action<AudioClip, string> callBackFunction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSturAc2AucaStObUnique.NativeFieldInfoPtr_callBackFunction);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<AudioClip, string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSturAc2AucaStObUnique.NativeFieldInfoPtr_callBackFunction), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000956 RID: 2390 RVA: 0x0003B1D4 File Offset: 0x000393D4
		// (set) Token: 0x06000957 RID: 2391 RVA: 0x0003B208 File Offset: 0x00039408
		public unsafe CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique _www_5__2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSturAc2AucaStObUnique.NativeFieldInfoPtr__www_5__2);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBehaviourPublicInHOBoreQu1SidaouSiUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSturAc2AucaStObUnique.NativeFieldInfoPtr__www_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040007D6 RID: 2006
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x040007D7 RID: 2007
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x040007D8 RID: 2008
		private static readonly IntPtr NativeFieldInfoPtr_urlPath;

		// Token: 0x040007D9 RID: 2009
		private static readonly IntPtr NativeFieldInfoPtr_callBackFunction;

		// Token: 0x040007DA RID: 2010
		private static readonly IntPtr NativeFieldInfoPtr__www_5__2;

		// Token: 0x040007DB RID: 2011
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x040007DC RID: 2012
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x040007DD RID: 2013
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x040007DE RID: 2014
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x040007DF RID: 2015
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x040007E0 RID: 2016
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
	}
}
