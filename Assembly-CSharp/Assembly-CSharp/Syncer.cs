using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Token: 0x0200016B RID: 363
public class Syncer : MonoBehaviour
{
	// Token: 0x06004399 RID: 17305 RVA: 0x0016BA84 File Offset: 0x00169C84
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 161563, XrefRangeEnd = 161617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<float> Method_Public_Il2CppStructArray_1_Single_AudioClip_Single_Single_Single_PDM_0(AudioClip param_1, float param_2, float param_3, float param_4 = 0f)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_AudioClip_Single_Single_Single_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
	}

	// Token: 0x0600439A RID: 17306 RVA: 0x0016BB2C File Offset: 0x00169D2C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 161617, XrefRangeEnd = 161629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<float> Method_Public_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Single_Single_PDM_0(Il2CppStructArray<float> param_1, float param_2, float param_3)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Single_Single_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
	}

	// Token: 0x0600439B RID: 17307 RVA: 0x0016BBC0 File Offset: 0x00169DC0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 161629, XrefRangeEnd = 161634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x0600439C RID: 17308 RVA: 0x0016BC18 File Offset: 0x00169E18
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 161665, RefRangeEnd = 161667, XrefRangeStart = 161634, XrefRangeEnd = 161665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CreateTimelineLabels()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_CreateTimelineLabels_Public_Void_19, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600439D RID: 17309 RVA: 0x0016BC5C File Offset: 0x00169E5C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 161685, RefRangeEnd = 161686, XrefRangeStart = 161667, XrefRangeEnd = 161685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Int32_PDM_0(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600439E RID: 17310 RVA: 0x0016BCB0 File Offset: 0x00169EB0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 161686, XrefRangeEnd = 161695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void WizardBackButtonAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_WizardBackButtonAction_Public_Void_19, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600439F RID: 17311 RVA: 0x0016BCF4 File Offset: 0x00169EF4
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 161726, RefRangeEnd = 161727, XrefRangeStart = 161695, XrefRangeEnd = 161726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043A0 RID: 17312 RVA: 0x0016BD38 File Offset: 0x00169F38
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 161734, RefRangeEnd = 161736, XrefRangeStart = 161727, XrefRangeEnd = 161734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void GenerateAudioWaveform(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_GenerateAudioWaveform_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060043A1 RID: 17313 RVA: 0x0016BD8C File Offset: 0x00169F8C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 161736, XrefRangeEnd = 161750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043A2 RID: 17314 RVA: 0x0016BDD0 File Offset: 0x00169FD0
	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 161770, RefRangeEnd = 161776, XrefRangeStart = 161750, XrefRangeEnd = 161770, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateTimelineUI()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_UpdateTimelineUI_Public_Void_19, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043A3 RID: 17315 RVA: 0x0016BE14 File Offset: 0x0016A014
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 161776, XrefRangeEnd = 161808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043A4 RID: 17316 RVA: 0x0016BE58 File Offset: 0x0016A058
	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 161811, RefRangeEnd = 161819, XrefRangeStart = 161808, XrefRangeEnd = 161811, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043A5 RID: 17317 RVA: 0x0016BE9C File Offset: 0x0016A09C
	[CallerCount(0)]
	public unsafe bool Method_Private_Boolean_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060043A6 RID: 17318 RVA: 0x0016BEEC File Offset: 0x0016A0EC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 161819, XrefRangeEnd = 161828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void WizardNextButtonAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_WizardNextButtonAction_Public_Void_19, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043A7 RID: 17319 RVA: 0x0016BF30 File Offset: 0x0016A130
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 161828, XrefRangeEnd = 161851, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SyncWindowLengthControlAction(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_SyncWindowLengthControlAction_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060043A8 RID: 17320 RVA: 0x0016BF84 File Offset: 0x0016A184
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 161905, RefRangeEnd = 161907, XrefRangeStart = 161851, XrefRangeEnd = 161905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<float> Method_Public_Il2CppStructArray_1_Single_AudioClip_Single_Single_Single_PDM_1(AudioClip param_1, float param_2, float param_3, float param_4 = 0f)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_AudioClip_Single_Single_Single_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
	}

	// Token: 0x060043A9 RID: 17321 RVA: 0x0016C02C File Offset: 0x0016A22C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 161916, RefRangeEnd = 161917, XrefRangeStart = 161907, XrefRangeEnd = 161916, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnResize()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_OnResize_Public_Void_19, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043AA RID: 17322 RVA: 0x0016C070 File Offset: 0x0016A270
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 161917, XrefRangeEnd = 161931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Private_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043AB RID: 17323 RVA: 0x0016C0B4 File Offset: 0x0016A2B4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 161931, XrefRangeEnd = 161945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043AC RID: 17324 RVA: 0x0016C0F8 File Offset: 0x0016A2F8
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 161973, RefRangeEnd = 161977, XrefRangeStart = 161945, XrefRangeEnd = 161973, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D GenerateTimelineTicks(int param_1, int param_2)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_GenerateTimelineTicks_Public_Texture2D_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x060043AD RID: 17325 RVA: 0x0016C174 File Offset: 0x0016A374
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 161977, XrefRangeEnd = 162009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_4()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043AE RID: 17326 RVA: 0x0016C1B8 File Offset: 0x0016A3B8
	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 162011, RefRangeEnd = 162017, XrefRangeStart = 162009, XrefRangeEnd = 162011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float GetFirstNoteTimeFromSamples(Il2CppStructArray<float> param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_GetFirstNoteTimeFromSamples_Public_Single_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060043AF RID: 17327 RVA: 0x0016C220 File Offset: 0x0016A420
	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 162030, RefRangeEnd = 162036, XrefRangeStart = 162017, XrefRangeEnd = 162030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float GetFirstNoteTimeFromAudio(AudioClip param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_GetFirstNoteTimeFromAudio_Public_Single_AudioClip_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060043B0 RID: 17328 RVA: 0x0016C288 File Offset: 0x0016A488
	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 161811, RefRangeEnd = 161819, XrefRangeStart = 161811, XrefRangeEnd = 161819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043B1 RID: 17329 RVA: 0x0016C2CC File Offset: 0x0016A4CC
	[CallerCount(11)]
	[CachedScanResults(RefRangeStart = 162052, RefRangeEnd = 162063, XrefRangeStart = 162036, XrefRangeEnd = 162052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetWaveformSize()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_SetWaveformSize_Public_Void_19, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043B2 RID: 17330 RVA: 0x0016C310 File Offset: 0x0016A510
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 162063, XrefRangeEnd = 162073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Boolean_Boolean_PDM_0(bool param_1 = true, bool param_2 = false)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_Boolean_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043B3 RID: 17331 RVA: 0x0016C378 File Offset: 0x0016A578
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 162073, XrefRangeEnd = 162086, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_AudioClip_PDM_0(AudioClip param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Single_AudioClip_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060043B4 RID: 17332 RVA: 0x0016C3E0 File Offset: 0x0016A5E0
	[CallerCount(9)]
	[CachedScanResults(RefRangeStart = 162095, RefRangeEnd = 162104, XrefRangeStart = 162086, XrefRangeEnd = 162095, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043B5 RID: 17333 RVA: 0x0016C424 File Offset: 0x0016A624
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 162104, XrefRangeEnd = 162118, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_5()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043B6 RID: 17334 RVA: 0x0016C468 File Offset: 0x0016A668
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 162118, XrefRangeEnd = 162123, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x060043B7 RID: 17335 RVA: 0x0016C4C0 File Offset: 0x0016A6C0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 162123, XrefRangeEnd = 162128, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator AfterOneFrame()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_AfterOneFrame_Public_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x060043B8 RID: 17336 RVA: 0x0016C518 File Offset: 0x0016A718
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 162128, XrefRangeEnd = 162129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CreateMIDITrack()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_CreateMIDITrack_Public_Void_19, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043B9 RID: 17337 RVA: 0x0016C55C File Offset: 0x0016A75C
	[CallerCount(0)]
	public unsafe float Method_Public_Single_Single_PDM_0(float param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Single_Single_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060043BA RID: 17338 RVA: 0x0016C5C0 File Offset: 0x0016A7C0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 162129, XrefRangeEnd = 162152, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Int32_PDM_1(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060043BB RID: 17339 RVA: 0x0016C614 File Offset: 0x0016A814
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 162206, RefRangeEnd = 162208, XrefRangeStart = 162152, XrefRangeEnd = 162206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<float> GetWaveformSamplesForClip(AudioClip param_1, float param_2, float param_3, float param_4 = 0f)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_GetWaveformSamplesForClip_Public_Il2CppStructArray_1_Single_AudioClip_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
	}

	// Token: 0x060043BC RID: 17340 RVA: 0x0016C6BC File Offset: 0x0016A8BC
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 162213, RefRangeEnd = 162217, XrefRangeStart = 162208, XrefRangeEnd = 162213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator SetTrackZoom(float param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_SetTrackZoom_Public_IEnumerator_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}
	}

	// Token: 0x060043BD RID: 17341 RVA: 0x0016C724 File Offset: 0x0016A924
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 162222, RefRangeEnd = 162224, XrefRangeStart = 162217, XrefRangeEnd = 162222, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x060043BE RID: 17342 RVA: 0x0016C77C File Offset: 0x0016A97C
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 162229, RefRangeEnd = 162231, XrefRangeStart = 162224, XrefRangeEnd = 162229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator GetVideoSamples()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_GetVideoSamples_Public_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x060043BF RID: 17343 RVA: 0x0016C7D4 File Offset: 0x0016A9D4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 162231, XrefRangeEnd = 162262, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_6()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043C0 RID: 17344 RVA: 0x0016C818 File Offset: 0x0016AA18
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 162262, XrefRangeEnd = 162290, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_7()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043C1 RID: 17345 RVA: 0x0016C85C File Offset: 0x0016AA5C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 162290, XrefRangeEnd = 162299, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_8()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043C2 RID: 17346 RVA: 0x0016C8A0 File Offset: 0x0016AAA0
	[CallerCount(0)]
	public unsafe bool Method_Private_Boolean_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060043C3 RID: 17347 RVA: 0x0016C8F0 File Offset: 0x0016AAF0
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 162303, RefRangeEnd = 162306, XrefRangeStart = 162299, XrefRangeEnd = 162303, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_Vector2_0(Vector2 param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Single_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060043C4 RID: 17348 RVA: 0x0016C954 File Offset: 0x0016AB54
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 162334, RefRangeEnd = 162335, XrefRangeStart = 162306, XrefRangeEnd = 162334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_9()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043C5 RID: 17349 RVA: 0x0016C998 File Offset: 0x0016AB98
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void PlayButtonAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_PlayButtonAction_Public_Void_19, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043C6 RID: 17350 RVA: 0x0016C9DC File Offset: 0x0016ABDC
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 162347, RefRangeEnd = 162350, XrefRangeStart = 162335, XrefRangeEnd = 162347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Int32_PDM_2(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060043C7 RID: 17351 RVA: 0x0016CA30 File Offset: 0x0016AC30
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 162350, XrefRangeEnd = 162359, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_10()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043C8 RID: 17352 RVA: 0x0016CA74 File Offset: 0x0016AC74
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 162359, XrefRangeEnd = 162373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Private_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043C9 RID: 17353 RVA: 0x0016CAB8 File Offset: 0x0016ACB8
	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 162382, RefRangeEnd = 162390, XrefRangeStart = 162373, XrefRangeEnd = 162382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043CA RID: 17354 RVA: 0x0016CAFC File Offset: 0x0016ACFC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 162390, XrefRangeEnd = 162394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void RedoAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_RedoAction_Public_Void_19, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043CB RID: 17355 RVA: 0x0016CB40 File Offset: 0x0016AD40
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 162403, RefRangeEnd = 162404, XrefRangeStart = 162394, XrefRangeEnd = 162403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Boolean_Boolean_PDM_1(bool param_1 = true, bool param_2 = false)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_Boolean_Boolean_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043CC RID: 17356 RVA: 0x0016CBA8 File Offset: 0x0016ADA8
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 162408, RefRangeEnd = 162411, XrefRangeStart = 162404, XrefRangeEnd = 162408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PointerEventData_0(PointerEventData param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_PointerEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060043CD RID: 17357 RVA: 0x0016CC04 File Offset: 0x0016AE04
	[CallerCount(0)]
	public unsafe float GetPositionFromTimeOffset(float param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_GetPositionFromTimeOffset_Public_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060043CE RID: 17358 RVA: 0x0016CC68 File Offset: 0x0016AE68
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 162415, RefRangeEnd = 162418, XrefRangeStart = 162411, XrefRangeEnd = 162415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PointerEventData_1(PointerEventData param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_PointerEventData_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060043CF RID: 17359 RVA: 0x0016CCC4 File Offset: 0x0016AEC4
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_4()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043D0 RID: 17360 RVA: 0x0016CD08 File Offset: 0x0016AF08
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 162418, XrefRangeEnd = 162432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ZoomInputFieldAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_ZoomInputFieldAction_Public_Void_19, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043D1 RID: 17361 RVA: 0x0016CD4C File Offset: 0x0016AF4C
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 162303, RefRangeEnd = 162306, XrefRangeStart = 162303, XrefRangeEnd = 162306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float GetTrackTimeFromScreenPosition(Vector2 param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_GetTrackTimeFromScreenPosition_Public_Single_Vector2_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060043D2 RID: 17362 RVA: 0x0016CDB0 File Offset: 0x0016AFB0
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 162502, RefRangeEnd = 162503, XrefRangeStart = 162432, XrefRangeEnd = 162502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_11()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043D3 RID: 17363 RVA: 0x0016CDF4 File Offset: 0x0016AFF4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 162503, XrefRangeEnd = 162523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_12()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_12, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043D4 RID: 17364 RVA: 0x0016CE38 File Offset: 0x0016B038
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 162527, RefRangeEnd = 162529, XrefRangeStart = 162523, XrefRangeEnd = 162527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void MIDITrackClicked(PointerEventData param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_MIDITrackClicked_Public_Void_PointerEventData_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060043D5 RID: 17365 RVA: 0x0016CE94 File Offset: 0x0016B094
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 162532, RefRangeEnd = 162536, XrefRangeStart = 162529, XrefRangeEnd = 162532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void GetAudioSamples()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_GetAudioSamples_Public_Void_19, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043D6 RID: 17366 RVA: 0x0016CED8 File Offset: 0x0016B0D8
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 162549, RefRangeEnd = 162552, XrefRangeStart = 162536, XrefRangeEnd = 162549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DestroyTextures()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_DestroyTextures_Public_Void_19, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043D7 RID: 17367 RVA: 0x0016CF1C File Offset: 0x0016B11C
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void TrackScrollbarAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_TrackScrollbarAction_Public_Void_19, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043D8 RID: 17368 RVA: 0x0016CF60 File Offset: 0x0016B160
	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 162567, RefRangeEnd = 162573, XrefRangeStart = 162552, XrefRangeEnd = 162567, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_5()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043D9 RID: 17369 RVA: 0x0016CFA4 File Offset: 0x0016B1A4
	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 162582, RefRangeEnd = 162588, XrefRangeStart = 162573, XrefRangeEnd = 162582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_6()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043DA RID: 17370 RVA: 0x0016CFE8 File Offset: 0x0016B1E8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 162588, XrefRangeEnd = 162620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_13()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_13, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043DB RID: 17371 RVA: 0x0016D02C File Offset: 0x0016B22C
	[CallerCount(0)]
	public unsafe float Method_Public_Single_Single_PDM_1(float param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Single_Single_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060043DC RID: 17372 RVA: 0x0016D090 File Offset: 0x0016B290
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 162620, XrefRangeEnd = 162651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_14()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_14, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043DD RID: 17373 RVA: 0x0016D0D4 File Offset: 0x0016B2D4
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 162303, RefRangeEnd = 162306, XrefRangeStart = 162303, XrefRangeEnd = 162306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_Vector2_1(Vector2 param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Single_Vector2_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060043DE RID: 17374 RVA: 0x0016D138 File Offset: 0x0016B338
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 162665, RefRangeEnd = 162668, XrefRangeStart = 162651, XrefRangeEnd = 162665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Single_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060043DF RID: 17375 RVA: 0x0016D188 File Offset: 0x0016B388
	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 161811, RefRangeEnd = 161819, XrefRangeStart = 161811, XrefRangeEnd = 161819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPlayheadPosition()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_SetPlayheadPosition_Public_Void_19, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043E0 RID: 17376 RVA: 0x0016D1CC File Offset: 0x0016B3CC
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 162696, RefRangeEnd = 162697, XrefRangeStart = 162668, XrefRangeEnd = 162696, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateWaveformProgressBar()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_UpdateWaveformProgressBar_Public_Void_19, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043E1 RID: 17377 RVA: 0x0016D210 File Offset: 0x0016B410
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 162697, XrefRangeEnd = 162700, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_15()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_15, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043E2 RID: 17378 RVA: 0x0016D254 File Offset: 0x0016B454
	[CallerCount(0)]
	public unsafe bool Method_Private_Boolean_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060043E3 RID: 17379 RVA: 0x0016D2A4 File Offset: 0x0016B4A4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 162700, XrefRangeEnd = 162704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_16()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_16, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043E4 RID: 17380 RVA: 0x0016D2E8 File Offset: 0x0016B4E8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 162704, XrefRangeEnd = 162737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OffsetInputFieldAction(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_OffsetInputFieldAction_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060043E5 RID: 17381 RVA: 0x0016D344 File Offset: 0x0016B544
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 162737, XrefRangeEnd = 162751, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_17()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_17, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043E6 RID: 17382 RVA: 0x0016D388 File Offset: 0x0016B588
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 162751, XrefRangeEnd = 162763, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<float> Method_Public_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Single_Single_PDM_1(Il2CppStructArray<float> param_1, float param_2, float param_3)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Single_Single_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
	}

	// Token: 0x060043E7 RID: 17383 RVA: 0x0016D41C File Offset: 0x0016B61C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 162763, XrefRangeEnd = 162817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<float> Method_Public_Il2CppStructArray_1_Single_AudioClip_Single_Single_Single_PDM_2(AudioClip param_1, float param_2, float param_3, float param_4 = 0f)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_AudioClip_Single_Single_Single_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
	}

	// Token: 0x060043E8 RID: 17384 RVA: 0x0016D4C4 File Offset: 0x0016B6C4
	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 162832, RefRangeEnd = 162838, XrefRangeStart = 162817, XrefRangeEnd = 162832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetOffsetInputFields()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_SetOffsetInputFields_Public_Void_19, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043E9 RID: 17385 RVA: 0x0016D508 File Offset: 0x0016B708
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_7()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043EA RID: 17386 RVA: 0x0016D54C File Offset: 0x0016B74C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 162838, XrefRangeEnd = 162850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<float> Method_Public_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Single_Single_PDM_2(Il2CppStructArray<float> param_1, float param_2, float param_3)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Single_Single_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
	}

	// Token: 0x060043EB RID: 17387 RVA: 0x0016D5E0 File Offset: 0x0016B7E0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_8()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043EC RID: 17388 RVA: 0x0016D624 File Offset: 0x0016B824
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 162850, XrefRangeEnd = 162904, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<float> Method_Public_Il2CppStructArray_1_Single_AudioClip_Single_Single_Single_PDM_3(AudioClip param_1, float param_2, float param_3, float param_4 = 0f)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_AudioClip_Single_Single_Single_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
	}

	// Token: 0x060043ED RID: 17389 RVA: 0x0016D6CC File Offset: 0x0016B8CC
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 162911, RefRangeEnd = 162913, XrefRangeStart = 162904, XrefRangeEnd = 162911, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Int32_PDM_3(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060043EE RID: 17390 RVA: 0x0016D720 File Offset: 0x0016B920
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 162913, XrefRangeEnd = 162956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_18()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_18, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043EF RID: 17391 RVA: 0x0016D764 File Offset: 0x0016B964
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 162976, RefRangeEnd = 162977, XrefRangeStart = 162956, XrefRangeEnd = 162976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_19()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_19, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043F0 RID: 17392 RVA: 0x0016D7A8 File Offset: 0x0016B9A8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 162977, XrefRangeEnd = 162981, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_9()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043F1 RID: 17393 RVA: 0x0016D7EC File Offset: 0x0016B9EC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 162981, XrefRangeEnd = 162995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_20()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_20, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043F2 RID: 17394 RVA: 0x0016D830 File Offset: 0x0016BA30
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 163015, RefRangeEnd = 163016, XrefRangeStart = 162995, XrefRangeEnd = 163015, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_21()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_21, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043F3 RID: 17395 RVA: 0x0016D874 File Offset: 0x0016BA74
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 163026, RefRangeEnd = 163027, XrefRangeStart = 163016, XrefRangeEnd = 163026, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Boolean_Boolean_PDM_2(bool param_1 = true, bool param_2 = false)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_Boolean_Boolean_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043F4 RID: 17396 RVA: 0x0016D8DC File Offset: 0x0016BADC
	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 161811, RefRangeEnd = 161819, XrefRangeStart = 161811, XrefRangeEnd = 161819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_10()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043F5 RID: 17397 RVA: 0x0016D920 File Offset: 0x0016BB20
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 163041, RefRangeEnd = 163043, XrefRangeStart = 163027, XrefRangeEnd = 163041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Single_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060043F6 RID: 17398 RVA: 0x0016D970 File Offset: 0x0016BB70
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 163043, XrefRangeEnd = 163071, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Int32_PDM_4(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060043F7 RID: 17399 RVA: 0x0016D9C4 File Offset: 0x0016BBC4
	[CallerCount(17)]
	[CachedScanResults(RefRangeStart = 163080, RefRangeEnd = 163097, XrefRangeStart = 163071, XrefRangeEnd = 163080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetTrackPositions()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_SetTrackPositions_Public_Void_19, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043F8 RID: 17400 RVA: 0x0016DA08 File Offset: 0x0016BC08
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 163125, RefRangeEnd = 163126, XrefRangeStart = 163097, XrefRangeEnd = 163125, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_22()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_22, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043F9 RID: 17401 RVA: 0x0016DA4C File Offset: 0x0016BC4C
	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 163133, RefRangeEnd = 163139, XrefRangeStart = 163126, XrefRangeEnd = 163133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PointerEventData_2(PointerEventData param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_PointerEventData_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060043FA RID: 17402 RVA: 0x0016DAA8 File Offset: 0x0016BCA8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_11()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043FB RID: 17403 RVA: 0x0016DAEC File Offset: 0x0016BCEC
	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 161811, RefRangeEnd = 161819, XrefRangeStart = 161811, XrefRangeEnd = 161819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_12()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_12, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043FC RID: 17404 RVA: 0x0016DB30 File Offset: 0x0016BD30
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void NextFrameButtonAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_NextFrameButtonAction_Public_Void_19, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043FD RID: 17405 RVA: 0x0016DB74 File Offset: 0x0016BD74
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 163142, RefRangeEnd = 163143, XrefRangeStart = 163139, XrefRangeEnd = 163142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CloseAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_CloseAction_Public_Void_19, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060043FE RID: 17406 RVA: 0x0016DBB8 File Offset: 0x0016BDB8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 163143, XrefRangeEnd = 163155, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Int32_PDM_5(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060043FF RID: 17407 RVA: 0x0016DC0C File Offset: 0x0016BE0C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 163155, XrefRangeEnd = 163164, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_23()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_23, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004400 RID: 17408 RVA: 0x0016DC50 File Offset: 0x0016BE50
	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 161811, RefRangeEnd = 161819, XrefRangeStart = 161811, XrefRangeEnd = 161819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_13()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_13, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004401 RID: 17409 RVA: 0x0016DC94 File Offset: 0x0016BE94
	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 161811, RefRangeEnd = 161819, XrefRangeStart = 161811, XrefRangeEnd = 161819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_14()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_14, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004402 RID: 17410 RVA: 0x0016DCD8 File Offset: 0x0016BED8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 163164, XrefRangeEnd = 163171, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Int32_PDM_6(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06004403 RID: 17411 RVA: 0x0016DD2C File Offset: 0x0016BF2C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 163171, XrefRangeEnd = 163189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Int32_PDM_7(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06004404 RID: 17412 RVA: 0x0016DD80 File Offset: 0x0016BF80
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 163189, XrefRangeEnd = 163243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<float> Method_Public_Il2CppStructArray_1_Single_AudioClip_Single_Single_Single_PDM_4(AudioClip param_1, float param_2, float param_3, float param_4 = 0f)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_AudioClip_Single_Single_Single_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
	}

	// Token: 0x06004405 RID: 17413 RVA: 0x0016DE28 File Offset: 0x0016C028
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 163250, RefRangeEnd = 163254, XrefRangeStart = 163243, XrefRangeEnd = 163250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void GenerateVideoWaveformFromSamples(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_GenerateVideoWaveformFromSamples_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06004406 RID: 17414 RVA: 0x0016DE7C File Offset: 0x0016C07C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 163254, XrefRangeEnd = 163266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<float> Method_Public_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Single_Single_PDM_3(Il2CppStructArray<float> param_1, float param_2, float param_3)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Single_Single_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
	}

	// Token: 0x06004407 RID: 17415 RVA: 0x0016DF10 File Offset: 0x0016C110
	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 163291, RefRangeEnd = 163298, XrefRangeStart = 163266, XrefRangeEnd = 163291, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D GenerateWaveformFromSamples(Il2CppStructArray<float> param_1, int param_2, int param_3, Color param_4, int param_5)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_GenerateWaveformFromSamples_Public_Texture2D_Il2CppStructArray_1_Single_Int32_Int32_Color_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x06004408 RID: 17416 RVA: 0x0016DFCC File Offset: 0x0016C1CC
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 163300, RefRangeEnd = 163304, XrefRangeStart = 163298, XrefRangeEnd = 163300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_Il2CppStructArray_1_Single_PDM_0(Il2CppStructArray<float> param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Single_Il2CppStructArray_1_Single_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x06004409 RID: 17417 RVA: 0x0016E034 File Offset: 0x0016C234
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UndoAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_UndoAction_Public_Void_19, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600440A RID: 17418 RVA: 0x0016E078 File Offset: 0x0016C278
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 163332, RefRangeEnd = 163333, XrefRangeStart = 163304, XrefRangeEnd = 163332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_24()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_24, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600440B RID: 17419 RVA: 0x0016E0BC File Offset: 0x0016C2BC
	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 163342, RefRangeEnd = 163349, XrefRangeStart = 163333, XrefRangeEnd = 163342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void RedrawTracks(bool param_1 = true, bool param_2 = false)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_RedrawTracks_Public_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600440C RID: 17420 RVA: 0x0016E124 File Offset: 0x0016C324
	[CallerCount(0)]
	public unsafe bool Method_Private_Boolean_PDM_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600440D RID: 17421 RVA: 0x0016E174 File Offset: 0x0016C374
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 163380, RefRangeEnd = 163381, XrefRangeStart = 163349, XrefRangeEnd = 163380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_25()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_25, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600440E RID: 17422 RVA: 0x0016E1B8 File Offset: 0x0016C3B8
	[CallerCount(0)]
	public unsafe float Method_Public_Single_Single_PDM_2(float param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Single_Single_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600440F RID: 17423 RVA: 0x0016E21C File Offset: 0x0016C41C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 163381, XrefRangeEnd = 163393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_26()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_26, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004410 RID: 17424 RVA: 0x0016E260 File Offset: 0x0016C460
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 163393, XrefRangeEnd = 163411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Int32_PDM_8(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06004411 RID: 17425 RVA: 0x0016E2B4 File Offset: 0x0016C4B4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 163411, XrefRangeEnd = 163425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ZoomSliderAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_ZoomSliderAction_Public_Void_19, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004412 RID: 17426 RVA: 0x0016E2F8 File Offset: 0x0016C4F8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 163425, XrefRangeEnd = 163448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Int32_PDM_9(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06004413 RID: 17427 RVA: 0x0016E34C File Offset: 0x0016C54C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 163448, XrefRangeEnd = 163482, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_PDM_0(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_String_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06004414 RID: 17428 RVA: 0x0016E3A8 File Offset: 0x0016C5A8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 163482, XrefRangeEnd = 163494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<float> Method_Public_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Single_Single_PDM_4(Il2CppStructArray<float> param_1, float param_2, float param_3)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Single_Single_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
	}

	// Token: 0x06004415 RID: 17429 RVA: 0x0016E43C File Offset: 0x0016C63C
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 163506, RefRangeEnd = 163510, XrefRangeStart = 163494, XrefRangeEnd = 163506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<float> GetSamplesSubset(Il2CppStructArray<float> param_1, float param_2, float param_3)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_GetSamplesSubset_Public_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
	}

	// Token: 0x06004416 RID: 17430 RVA: 0x0016E4D0 File Offset: 0x0016C6D0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 163510, XrefRangeEnd = 163515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_PDM_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x06004417 RID: 17431 RVA: 0x0016E528 File Offset: 0x0016C728
	[CallerCount(0)]
	public unsafe bool Method_Private_Boolean_PDM_4()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06004418 RID: 17432 RVA: 0x0016E578 File Offset: 0x0016C778
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_15()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_15, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004419 RID: 17433 RVA: 0x0016E5BC File Offset: 0x0016C7BC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 163515, XrefRangeEnd = 163547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void AutoSyncAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_AutoSyncAction_Public_Void_19, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600441A RID: 17434 RVA: 0x0016E600 File Offset: 0x0016C800
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 163547, XrefRangeEnd = 163563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Int32_PDM_10(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600441B RID: 17435 RVA: 0x0016E654 File Offset: 0x0016C854
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 163563, XrefRangeEnd = 163595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_27()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_27, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600441C RID: 17436 RVA: 0x0016E698 File Offset: 0x0016C898
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 163595, XrefRangeEnd = 163646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Start()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600441D RID: 17437 RVA: 0x0016E6DC File Offset: 0x0016C8DC
	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 163661, RefRangeEnd = 163667, XrefRangeStart = 163646, XrefRangeEnd = 163661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_16()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_16, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600441E RID: 17438 RVA: 0x0016E720 File Offset: 0x0016C920
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 163667, XrefRangeEnd = 163674, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Int32_PDM_11(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600441F RID: 17439 RVA: 0x0016E774 File Offset: 0x0016C974
	[CallerCount(0)]
	public unsafe float Method_Public_Single_Single_PDM_3(float param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Single_Single_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x06004420 RID: 17440 RVA: 0x0016E7D8 File Offset: 0x0016C9D8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 163674, XrefRangeEnd = 163675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Syncer()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Syncer>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr__ctor_Public_Void_19, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004421 RID: 17441 RVA: 0x0016E824 File Offset: 0x0016CA24
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 163680, RefRangeEnd = 163684, XrefRangeStart = 163675, XrefRangeEnd = 163680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_Single_PDM_0(float param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_IEnumerator_Single_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}
	}

	// Token: 0x06004422 RID: 17442 RVA: 0x0016E88C File Offset: 0x0016CA8C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 163684, XrefRangeEnd = 163712, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_28()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_28, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004423 RID: 17443 RVA: 0x0016E8D0 File Offset: 0x0016CAD0
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 162303, RefRangeEnd = 162306, XrefRangeStart = 162303, XrefRangeEnd = 162306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_Vector2_2(Vector2 param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Single_Vector2_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x06004424 RID: 17444 RVA: 0x0016E934 File Offset: 0x0016CB34
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 163726, RefRangeEnd = 163730, XrefRangeStart = 163712, XrefRangeEnd = 163726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float GetMIDIFirstNote()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_GetMIDIFirstNote_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06004425 RID: 17445 RVA: 0x0016E984 File Offset: 0x0016CB84
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 163742, RefRangeEnd = 163744, XrefRangeStart = 163730, XrefRangeEnd = 163742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<float> Method_Public_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Single_Single_PDM_5(Il2CppStructArray<float> param_1, float param_2, float param_3)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Single_Single_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
	}

	// Token: 0x06004426 RID: 17446 RVA: 0x0016EA18 File Offset: 0x0016CC18
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 163762, RefRangeEnd = 163763, XrefRangeStart = 163744, XrefRangeEnd = 163762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Int32_PDM_12(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_12, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06004427 RID: 17447 RVA: 0x0016EA6C File Offset: 0x0016CC6C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 163763, XrefRangeEnd = 163777, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Private_Void_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004428 RID: 17448 RVA: 0x0016EAB0 File Offset: 0x0016CCB0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 163777, XrefRangeEnd = 163782, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_PDM_4()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x06004429 RID: 17449 RVA: 0x0016EB08 File Offset: 0x0016CD08
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 163782, XrefRangeEnd = 163787, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_PDM_5()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x0600442A RID: 17450 RVA: 0x0016EB60 File Offset: 0x0016CD60
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 163142, RefRangeEnd = 163143, XrefRangeStart = 163142, XrefRangeEnd = 163143, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_17()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_17, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600442B RID: 17451 RVA: 0x0016EBA4 File Offset: 0x0016CDA4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 163787, XrefRangeEnd = 163788, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_29()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_29, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600442C RID: 17452 RVA: 0x0016EBE8 File Offset: 0x0016CDE8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 163788, XrefRangeEnd = 163820, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_30()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_30, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600442D RID: 17453 RVA: 0x0016EC2C File Offset: 0x0016CE2C
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 163833, RefRangeEnd = 163835, XrefRangeStart = 163820, XrefRangeEnd = 163833, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_31()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_31, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600442E RID: 17454 RVA: 0x0016EC70 File Offset: 0x0016CE70
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_18()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_18, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600442F RID: 17455 RVA: 0x0016ECB4 File Offset: 0x0016CEB4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 163835, XrefRangeEnd = 163836, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_32()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_32, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004430 RID: 17456 RVA: 0x0016ECF8 File Offset: 0x0016CEF8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 163836, XrefRangeEnd = 163867, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_33()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_33, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004431 RID: 17457 RVA: 0x0016ED3C File Offset: 0x0016CF3C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 163891, RefRangeEnd = 163892, XrefRangeStart = 163867, XrefRangeEnd = 163891, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Public_Texture2D_Il2CppStructArray_1_Single_Int32_Int32_Color_Int32_PDM_0(Il2CppStructArray<float> param_1, int param_2, int param_3, Color param_4, int param_5)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Texture2D_Il2CppStructArray_1_Single_Int32_Int32_Color_Int32_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x06004432 RID: 17458 RVA: 0x0016EDF8 File Offset: 0x0016CFF8
	[CallerCount(0)]
	public unsafe bool Method_Private_Boolean_PDM_5()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06004433 RID: 17459 RVA: 0x0016EE48 File Offset: 0x0016D048
	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 163903, RefRangeEnd = 163908, XrefRangeStart = 163892, XrefRangeEnd = 163903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void GenerateWaveforms(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_GenerateWaveforms_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06004434 RID: 17460 RVA: 0x0016EE9C File Offset: 0x0016D09C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 163908, XrefRangeEnd = 163922, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_34()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_34, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004435 RID: 17461 RVA: 0x0016EEE0 File Offset: 0x0016D0E0
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 163931, RefRangeEnd = 163934, XrefRangeStart = 163922, XrefRangeEnd = 163931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Boolean_Boolean_PDM_3(bool param_1 = true, bool param_2 = false)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_Boolean_Boolean_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004436 RID: 17462 RVA: 0x0016EF48 File Offset: 0x0016D148
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 164000, RefRangeEnd = 164004, XrefRangeStart = 163934, XrefRangeEnd = 164000, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetControls()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_SetControls_Public_Void_19, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004437 RID: 17463 RVA: 0x0016EF8C File Offset: 0x0016D18C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 164004, XrefRangeEnd = 164032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_35()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_35, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004438 RID: 17464 RVA: 0x0016EFD0 File Offset: 0x0016D1D0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 164032, XrefRangeEnd = 164066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_PDM_1(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_String_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06004439 RID: 17465 RVA: 0x0016F02C File Offset: 0x0016D22C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 164066, XrefRangeEnd = 164080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600443A RID: 17466 RVA: 0x0016F070 File Offset: 0x0016D270
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 164080, XrefRangeEnd = 164099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Int32_PDM_13(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_13, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600443B RID: 17467 RVA: 0x0016F0C4 File Offset: 0x0016D2C4
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 164170, RefRangeEnd = 164172, XrefRangeStart = 164099, XrefRangeEnd = 164170, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_36()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_36, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600443C RID: 17468 RVA: 0x0016F108 File Offset: 0x0016D308
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 164172, XrefRangeEnd = 164205, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_PDM_2(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Void_String_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600443D RID: 17469 RVA: 0x0016F164 File Offset: 0x0016D364
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 164227, RefRangeEnd = 164229, XrefRangeStart = 164205, XrefRangeEnd = 164227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Public_Texture2D_Il2CppStructArray_1_Single_Int32_Int32_Color_Int32_PDM_1(Il2CppStructArray<float> param_1, int param_2, int param_3, Color param_4, int param_5)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.NativeMethodInfoPtr_Method_Public_Texture2D_Il2CppStructArray_1_Single_Int32_Int32_Color_Int32_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x0600443E RID: 17470 RVA: 0x0016F220 File Offset: 0x0016D420
	// Note: this type is marked as 'beforefieldinit'.
	static Syncer()
	{
		Il2CppClassPointerStore<Syncer>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "Syncer");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Syncer>.NativeClassPtr);
		Syncer.NativeFieldInfoPtr_VideoAudioBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "VideoAudioBuffer");
		Syncer.NativeFieldInfoPtr_SceneSingleton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "SceneSingleton");
		Syncer.NativeFieldInfoPtr_MIDIControl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "MIDIControl");
		Syncer.NativeFieldInfoPtr_NoteAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "NoteAnimation");
		Syncer.NativeFieldInfoPtr_KeyboardAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "KeyboardAnimation");
		Syncer.NativeFieldInfoPtr_ParticleAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "ParticleAnimation");
		Syncer.NativeFieldInfoPtr_UIManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "UIManager");
		Syncer.NativeFieldInfoPtr_Background = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "Background");
		Syncer.NativeFieldInfoPtr_TracksPanel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "TracksPanel");
		Syncer.NativeFieldInfoPtr_TracksScrollPanel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "TracksScrollPanel");
		Syncer.NativeFieldInfoPtr_TracksScrollPanelRT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "TracksScrollPanelRT");
		Syncer.NativeFieldInfoPtr_MIDIPanel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "MIDIPanel");
		Syncer.NativeFieldInfoPtr_AudioPanel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "AudioPanel");
		Syncer.NativeFieldInfoPtr_VideoPanel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "VideoPanel");
		Syncer.NativeFieldInfoPtr_MIDITrack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "MIDITrack");
		Syncer.NativeFieldInfoPtr_AudioTrack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "AudioTrack");
		Syncer.NativeFieldInfoPtr_VideoTrack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "VideoTrack");
		Syncer.NativeFieldInfoPtr_AudioTrackRT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "AudioTrackRT");
		Syncer.NativeFieldInfoPtr_VideoTrackRT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "VideoTrackRT");
		Syncer.NativeFieldInfoPtr_AudioTrackOutline = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "AudioTrackOutline");
		Syncer.NativeFieldInfoPtr_VideoTrackOutline = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "VideoTrackOutline");
		Syncer.NativeFieldInfoPtr_AudioTrackOutlineRT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "AudioTrackOutlineRT");
		Syncer.NativeFieldInfoPtr_VideoTrackOutlineRT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "VideoTrackOutlineRT");
		Syncer.NativeFieldInfoPtr_MIDITrackParent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "MIDITrackParent");
		Syncer.NativeFieldInfoPtr_AudioTrackParent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "AudioTrackParent");
		Syncer.NativeFieldInfoPtr_VideoTrackParent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "VideoTrackParent");
		Syncer.NativeFieldInfoPtr_MIDILabelParent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "MIDILabelParent");
		Syncer.NativeFieldInfoPtr_AudioLabelParent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "AudioLabelParent");
		Syncer.NativeFieldInfoPtr_VideoLabelParent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "VideoLabelParent");
		Syncer.NativeFieldInfoPtr_AudioImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "AudioImage");
		Syncer.NativeFieldInfoPtr_VideoImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "VideoImage");
		Syncer.NativeFieldInfoPtr_field_Private_Texture2D_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "HJPNJABGEKL");
		Syncer.NativeFieldInfoPtr_field_Private_Texture2D_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "CKMPJPNNJBK");
		Syncer.NativeFieldInfoPtr_WizardButtons = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "WizardButtons");
		Syncer.NativeFieldInfoPtr_SettingsBackButton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "SettingsBackButton");
		Syncer.NativeFieldInfoPtr_TimelineTicksImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "TimelineTicksImage");
		Syncer.NativeFieldInfoPtr_TimelineLabels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "TimelineLabels");
		Syncer.NativeFieldInfoPtr_TimelineLabelPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "TimelineLabelPrefab");
		Syncer.NativeFieldInfoPtr_LengthSegmentedControl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "LengthSegmentedControl");
		Syncer.NativeFieldInfoPtr_AutoThresholdSlider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "AutoThresholdSlider");
		Syncer.NativeFieldInfoPtr_ZoomSlider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "ZoomSlider");
		Syncer.NativeFieldInfoPtr_ZoomInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "ZoomInputField");
		Syncer.NativeFieldInfoPtr_AudioOffsetInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "AudioOffsetInputField");
		Syncer.NativeFieldInfoPtr_VideoOffsetInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "VideoOffsetInputField");
		Syncer.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "PDJJPKLOBCH");
		Syncer.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "DFJIBLBMIFO");
		Syncer.NativeFieldInfoPtr_field_Private_Int32_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "HDIEOOPICCB");
		Syncer.NativeFieldInfoPtr_field_Private_Int32_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "POFOOLPBKLE");
		Syncer.NativeFieldInfoPtr_field_Private_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "MDIGIIJHOCH");
		Syncer.NativeFieldInfoPtr_field_Private_Single_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "LMBKJIDOGPJ");
		Syncer.NativeFieldInfoPtr_field_Private_Single_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "PAMCCNDBEPN");
		Syncer.NativeFieldInfoPtr_field_Private_Single_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "FFGFNKHBCCH");
		Syncer.NativeFieldInfoPtr_field_Private_Single_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "IJCPPKFNAOI");
		Syncer.NativeFieldInfoPtr_field_Private_Single_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "KOBDHLEGJDM");
		Syncer.NativeFieldInfoPtr_field_Private_Single_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "KDOHFPPBOPB");
		Syncer.NativeFieldInfoPtr_GenerateVideoWaveformButtonPanel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "GenerateVideoWaveformButtonPanel");
		Syncer.NativeFieldInfoPtr_TrackScrollbar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "TrackScrollbar");
		Syncer.NativeFieldInfoPtr_TrackScrollRect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "TrackScrollRect");
		Syncer.NativeFieldInfoPtr_PlayheadObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "PlayheadObject");
		Syncer.NativeFieldInfoPtr_PlayheadRT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "PlayheadRT");
		Syncer.NativeFieldInfoPtr_TracksHorizontalLayoutPanelRT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "TracksHorizontalLayoutPanelRT");
		Syncer.NativeFieldInfoPtr_TimeLeftLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "TimeLeftLabel");
		Syncer.NativeFieldInfoPtr_TimePlayedLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "TimePlayedLabel");
		Syncer.NativeFieldInfoPtr_PlayButton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "PlayButton");
		Syncer.NativeFieldInfoPtr_UndoButton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "UndoButton");
		Syncer.NativeFieldInfoPtr_RedoButton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "RedoButton");
		Syncer.NativeFieldInfoPtr_WaveformProgressPanel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "WaveformProgressPanel");
		Syncer.NativeFieldInfoPtr_WaveformProgressBar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "WaveformProgressBar");
		Syncer.NativeFieldInfoPtr_WaveformProgressTimeLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "WaveformProgressTimeLeft");
		Syncer.NativeFieldInfoPtr_SyncerPanelRT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "SyncerPanelRT");
		Syncer.NativeFieldInfoPtr_field_Private_Int32_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "LLDIHNKJLIE");
		Syncer.NativeFieldInfoPtr_field_Private_Int32_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "BHFGLNJOOIJ");
		Syncer.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "KFAKFGMBHBK");
		Syncer.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "ODALNIFMDNK");
		Syncer.NativeFieldInfoPtr_field_Private_Single_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "PKKBNLMPECA");
		Syncer.NativeFieldInfoPtr_field_Private_Single_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "LADOAAJPIHC");
		Syncer.NativeFieldInfoPtr_field_Private_Boolean_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "FPIGFBMMOOO");
		Syncer.NativeFieldInfoPtr_field_Private_Int32_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "LHGINKCGGMI");
		Syncer.NativeFieldInfoPtr_field_Private_Texture2D_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "CIEOALFMFLA");
		Syncer.NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_AudioClip_Single_Single_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674297);
		Syncer.NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Single_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674298);
		Syncer.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674299);
		Syncer.NativeMethodInfoPtr_CreateTimelineLabels_Public_Void_19 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674300);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674301);
		Syncer.NativeMethodInfoPtr_WizardBackButtonAction_Public_Void_19 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674302);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674303);
		Syncer.NativeMethodInfoPtr_GenerateAudioWaveform_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674304);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674305);
		Syncer.NativeMethodInfoPtr_UpdateTimelineUI_Public_Void_19 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674306);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674307);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674308);
		Syncer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674309);
		Syncer.NativeMethodInfoPtr_WizardNextButtonAction_Public_Void_19 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674310);
		Syncer.NativeMethodInfoPtr_SyncWindowLengthControlAction_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674311);
		Syncer.NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_AudioClip_Single_Single_Single_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674312);
		Syncer.NativeMethodInfoPtr_OnResize_Public_Void_19 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674313);
		Syncer.NativeMethodInfoPtr_Method_Private_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674314);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674315);
		Syncer.NativeMethodInfoPtr_GenerateTimelineTicks_Public_Texture2D_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674316);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674317);
		Syncer.NativeMethodInfoPtr_GetFirstNoteTimeFromSamples_Public_Single_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674318);
		Syncer.NativeMethodInfoPtr_GetFirstNoteTimeFromAudio_Public_Single_AudioClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674319);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674320);
		Syncer.NativeMethodInfoPtr_SetWaveformSize_Public_Void_19 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674321);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_Boolean_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674322);
		Syncer.NativeMethodInfoPtr_Method_Public_Single_AudioClip_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674323);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674324);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674325);
		Syncer.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674326);
		Syncer.NativeMethodInfoPtr_AfterOneFrame_Public_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674327);
		Syncer.NativeMethodInfoPtr_CreateMIDITrack_Public_Void_19 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674328);
		Syncer.NativeMethodInfoPtr_Method_Public_Single_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674329);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674330);
		Syncer.NativeMethodInfoPtr_GetWaveformSamplesForClip_Public_Il2CppStructArray_1_Single_AudioClip_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674331);
		Syncer.NativeMethodInfoPtr_SetTrackZoom_Public_IEnumerator_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674332);
		Syncer.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674333);
		Syncer.NativeMethodInfoPtr_GetVideoSamples_Public_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674334);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674335);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674336);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674337);
		Syncer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674338);
		Syncer.NativeMethodInfoPtr_Method_Public_Single_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674339);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674340);
		Syncer.NativeMethodInfoPtr_PlayButtonAction_Public_Void_19 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674341);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674342);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674343);
		Syncer.NativeMethodInfoPtr_Method_Private_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674344);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674345);
		Syncer.NativeMethodInfoPtr_RedoAction_Public_Void_19 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674346);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_Boolean_Boolean_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674347);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_PointerEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674348);
		Syncer.NativeMethodInfoPtr_GetPositionFromTimeOffset_Public_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674349);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_PointerEventData_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674350);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674351);
		Syncer.NativeMethodInfoPtr_ZoomInputFieldAction_Public_Void_19 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674352);
		Syncer.NativeMethodInfoPtr_GetTrackTimeFromScreenPosition_Public_Single_Vector2_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674353);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674354);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674355);
		Syncer.NativeMethodInfoPtr_MIDITrackClicked_Public_Void_PointerEventData_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674356);
		Syncer.NativeMethodInfoPtr_GetAudioSamples_Public_Void_19 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674357);
		Syncer.NativeMethodInfoPtr_DestroyTextures_Public_Void_19 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674358);
		Syncer.NativeMethodInfoPtr_TrackScrollbarAction_Public_Void_19 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674359);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674360);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674361);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674362);
		Syncer.NativeMethodInfoPtr_Method_Public_Single_Single_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674363);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_14 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674364);
		Syncer.NativeMethodInfoPtr_Method_Public_Single_Vector2_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674365);
		Syncer.NativeMethodInfoPtr_Method_Public_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674366);
		Syncer.NativeMethodInfoPtr_SetPlayheadPosition_Public_Void_19 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674367);
		Syncer.NativeMethodInfoPtr_UpdateWaveformProgressBar_Public_Void_19 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674368);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_15 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674369);
		Syncer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674370);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_16 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674371);
		Syncer.NativeMethodInfoPtr_OffsetInputFieldAction_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674372);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_17 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674373);
		Syncer.NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Single_Single_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674374);
		Syncer.NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_AudioClip_Single_Single_Single_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674375);
		Syncer.NativeMethodInfoPtr_SetOffsetInputFields_Public_Void_19 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674376);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674377);
		Syncer.NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Single_Single_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674378);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674379);
		Syncer.NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_AudioClip_Single_Single_Single_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674380);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674381);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_18 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674382);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_19 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674383);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674384);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_20 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674385);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_21 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674386);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_Boolean_Boolean_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674387);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674388);
		Syncer.NativeMethodInfoPtr_Method_Public_Single_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674389);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674390);
		Syncer.NativeMethodInfoPtr_SetTrackPositions_Public_Void_19 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674391);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_22 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674392);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_PointerEventData_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674393);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674394);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674395);
		Syncer.NativeMethodInfoPtr_NextFrameButtonAction_Public_Void_19 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674396);
		Syncer.NativeMethodInfoPtr_CloseAction_Public_Void_19 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674397);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674398);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_23 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674399);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674400);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_14 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674401);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674402);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674403);
		Syncer.NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_AudioClip_Single_Single_Single_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674404);
		Syncer.NativeMethodInfoPtr_GenerateVideoWaveformFromSamples_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674405);
		Syncer.NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Single_Single_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674406);
		Syncer.NativeMethodInfoPtr_GenerateWaveformFromSamples_Public_Texture2D_Il2CppStructArray_1_Single_Int32_Int32_Color_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674407);
		Syncer.NativeMethodInfoPtr_Method_Public_Single_Il2CppStructArray_1_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674408);
		Syncer.NativeMethodInfoPtr_UndoAction_Public_Void_19 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674409);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_24 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674410);
		Syncer.NativeMethodInfoPtr_RedrawTracks_Public_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674411);
		Syncer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674412);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_25 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674413);
		Syncer.NativeMethodInfoPtr_Method_Public_Single_Single_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674414);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_26 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674415);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674416);
		Syncer.NativeMethodInfoPtr_ZoomSliderAction_Public_Void_19 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674417);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674418);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_String_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674419);
		Syncer.NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Single_Single_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674420);
		Syncer.NativeMethodInfoPtr_GetSamplesSubset_Public_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674421);
		Syncer.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674422);
		Syncer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674423);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_15 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674424);
		Syncer.NativeMethodInfoPtr_AutoSyncAction_Public_Void_19 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674425);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674426);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_27 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674427);
		Syncer.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674428);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_16 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674429);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674430);
		Syncer.NativeMethodInfoPtr_Method_Public_Single_Single_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674431);
		Syncer.NativeMethodInfoPtr__ctor_Public_Void_19 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674432);
		Syncer.NativeMethodInfoPtr_Method_Public_IEnumerator_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674433);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_28 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674434);
		Syncer.NativeMethodInfoPtr_Method_Public_Single_Vector2_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674435);
		Syncer.NativeMethodInfoPtr_GetMIDIFirstNote_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674436);
		Syncer.NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Single_Single_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674437);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674438);
		Syncer.NativeMethodInfoPtr_Method_Private_Void_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674439);
		Syncer.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674440);
		Syncer.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674441);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_17 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674442);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_29 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674443);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_30 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674444);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_31 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674445);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_18 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674446);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_32 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674447);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_33 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674448);
		Syncer.NativeMethodInfoPtr_Method_Public_Texture2D_Il2CppStructArray_1_Single_Int32_Int32_Color_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674449);
		Syncer.NativeMethodInfoPtr_Method_Private_Boolean_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674450);
		Syncer.NativeMethodInfoPtr_GenerateWaveforms_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674451);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_34 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674452);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_Boolean_Boolean_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674453);
		Syncer.NativeMethodInfoPtr_SetControls_Public_Void_19 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674454);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_35 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674455);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_String_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674456);
		Syncer.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674457);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674458);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_PDM_36 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674459);
		Syncer.NativeMethodInfoPtr_Method_Public_Void_String_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674460);
		Syncer.NativeMethodInfoPtr_Method_Public_Texture2D_Il2CppStructArray_1_Single_Int32_Int32_Color_Int32_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer>.NativeClassPtr, 100674461);
	}

	// Token: 0x0600443F RID: 17471 RVA: 0x000057FC File Offset: 0x000039FC
	public Syncer(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000CC1 RID: 3265
	// (get) Token: 0x06004440 RID: 17472 RVA: 0x00170560 File Offset: 0x0016E760
	// (set) Token: 0x06004441 RID: 17473 RVA: 0x00170594 File Offset: 0x0016E794
	public unsafe Il2CppStructArray<float> VideoAudioBuffer
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_VideoAudioBuffer);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_VideoAudioBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CC2 RID: 3266
	// (get) Token: 0x06004442 RID: 17474 RVA: 0x001705BC File Offset: 0x0016E7BC
	// (set) Token: 0x06004443 RID: 17475 RVA: 0x001705F0 File Offset: 0x0016E7F0
	public unsafe SceneSingleton SceneSingleton
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_SceneSingleton);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneSingleton>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_SceneSingleton), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CC3 RID: 3267
	// (get) Token: 0x06004444 RID: 17476 RVA: 0x00170618 File Offset: 0x0016E818
	// (set) Token: 0x06004445 RID: 17477 RVA: 0x0017064C File Offset: 0x0016E84C
	public unsafe MIDIControl MIDIControl
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_MIDIControl);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MIDIControl>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_MIDIControl), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CC4 RID: 3268
	// (get) Token: 0x06004446 RID: 17478 RVA: 0x00170674 File Offset: 0x0016E874
	// (set) Token: 0x06004447 RID: 17479 RVA: 0x001706A8 File Offset: 0x0016E8A8
	public unsafe NoteAnimation NoteAnimation
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_NoteAnimation);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<NoteAnimation>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_NoteAnimation), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CC5 RID: 3269
	// (get) Token: 0x06004448 RID: 17480 RVA: 0x001706D0 File Offset: 0x0016E8D0
	// (set) Token: 0x06004449 RID: 17481 RVA: 0x00170704 File Offset: 0x0016E904
	public unsafe KeyboardAnimation KeyboardAnimation
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_KeyboardAnimation);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<KeyboardAnimation>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_KeyboardAnimation), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CC6 RID: 3270
	// (get) Token: 0x0600444A RID: 17482 RVA: 0x0017072C File Offset: 0x0016E92C
	// (set) Token: 0x0600444B RID: 17483 RVA: 0x00170760 File Offset: 0x0016E960
	public unsafe ParticleAnimation ParticleAnimation
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_ParticleAnimation);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParticleAnimation>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_ParticleAnimation), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CC7 RID: 3271
	// (get) Token: 0x0600444C RID: 17484 RVA: 0x00170788 File Offset: 0x0016E988
	// (set) Token: 0x0600444D RID: 17485 RVA: 0x001707BC File Offset: 0x0016E9BC
	public unsafe UIManager UIManager
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_UIManager);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<UIManager>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_UIManager), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CC8 RID: 3272
	// (get) Token: 0x0600444E RID: 17486 RVA: 0x001707E4 File Offset: 0x0016E9E4
	// (set) Token: 0x0600444F RID: 17487 RVA: 0x00170818 File Offset: 0x0016EA18
	public unsafe Background Background
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_Background);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Background>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_Background), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CC9 RID: 3273
	// (get) Token: 0x06004450 RID: 17488 RVA: 0x00170840 File Offset: 0x0016EA40
	// (set) Token: 0x06004451 RID: 17489 RVA: 0x00170874 File Offset: 0x0016EA74
	public unsafe GameObject TracksPanel
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_TracksPanel);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_TracksPanel), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CCA RID: 3274
	// (get) Token: 0x06004452 RID: 17490 RVA: 0x0017089C File Offset: 0x0016EA9C
	// (set) Token: 0x06004453 RID: 17491 RVA: 0x001708D0 File Offset: 0x0016EAD0
	public unsafe GameObject TracksScrollPanel
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_TracksScrollPanel);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_TracksScrollPanel), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CCB RID: 3275
	// (get) Token: 0x06004454 RID: 17492 RVA: 0x001708F8 File Offset: 0x0016EAF8
	// (set) Token: 0x06004455 RID: 17493 RVA: 0x0017092C File Offset: 0x0016EB2C
	public unsafe RectTransform TracksScrollPanelRT
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_TracksScrollPanelRT);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_TracksScrollPanelRT), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CCC RID: 3276
	// (get) Token: 0x06004456 RID: 17494 RVA: 0x00170954 File Offset: 0x0016EB54
	// (set) Token: 0x06004457 RID: 17495 RVA: 0x00170988 File Offset: 0x0016EB88
	public unsafe GameObject MIDIPanel
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_MIDIPanel);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_MIDIPanel), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CCD RID: 3277
	// (get) Token: 0x06004458 RID: 17496 RVA: 0x001709B0 File Offset: 0x0016EBB0
	// (set) Token: 0x06004459 RID: 17497 RVA: 0x001709E4 File Offset: 0x0016EBE4
	public unsafe GameObject AudioPanel
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_AudioPanel);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_AudioPanel), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CCE RID: 3278
	// (get) Token: 0x0600445A RID: 17498 RVA: 0x00170A0C File Offset: 0x0016EC0C
	// (set) Token: 0x0600445B RID: 17499 RVA: 0x00170A40 File Offset: 0x0016EC40
	public unsafe GameObject VideoPanel
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_VideoPanel);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_VideoPanel), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CCF RID: 3279
	// (get) Token: 0x0600445C RID: 17500 RVA: 0x00170A68 File Offset: 0x0016EC68
	// (set) Token: 0x0600445D RID: 17501 RVA: 0x00170A9C File Offset: 0x0016EC9C
	public unsafe GameObject MIDITrack
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_MIDITrack);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_MIDITrack), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CD0 RID: 3280
	// (get) Token: 0x0600445E RID: 17502 RVA: 0x00170AC4 File Offset: 0x0016ECC4
	// (set) Token: 0x0600445F RID: 17503 RVA: 0x00170AF8 File Offset: 0x0016ECF8
	public unsafe GameObject AudioTrack
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_AudioTrack);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_AudioTrack), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CD1 RID: 3281
	// (get) Token: 0x06004460 RID: 17504 RVA: 0x00170B20 File Offset: 0x0016ED20
	// (set) Token: 0x06004461 RID: 17505 RVA: 0x00170B54 File Offset: 0x0016ED54
	public unsafe GameObject VideoTrack
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_VideoTrack);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_VideoTrack), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CD2 RID: 3282
	// (get) Token: 0x06004462 RID: 17506 RVA: 0x00170B7C File Offset: 0x0016ED7C
	// (set) Token: 0x06004463 RID: 17507 RVA: 0x00170BB0 File Offset: 0x0016EDB0
	public unsafe RectTransform AudioTrackRT
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_AudioTrackRT);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_AudioTrackRT), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CD3 RID: 3283
	// (get) Token: 0x06004464 RID: 17508 RVA: 0x00170BD8 File Offset: 0x0016EDD8
	// (set) Token: 0x06004465 RID: 17509 RVA: 0x00170C0C File Offset: 0x0016EE0C
	public unsafe RectTransform VideoTrackRT
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_VideoTrackRT);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_VideoTrackRT), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CD4 RID: 3284
	// (get) Token: 0x06004466 RID: 17510 RVA: 0x00170C34 File Offset: 0x0016EE34
	// (set) Token: 0x06004467 RID: 17511 RVA: 0x00170C68 File Offset: 0x0016EE68
	public unsafe GameObject AudioTrackOutline
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_AudioTrackOutline);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_AudioTrackOutline), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CD5 RID: 3285
	// (get) Token: 0x06004468 RID: 17512 RVA: 0x00170C90 File Offset: 0x0016EE90
	// (set) Token: 0x06004469 RID: 17513 RVA: 0x00170CC4 File Offset: 0x0016EEC4
	public unsafe GameObject VideoTrackOutline
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_VideoTrackOutline);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_VideoTrackOutline), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CD6 RID: 3286
	// (get) Token: 0x0600446A RID: 17514 RVA: 0x00170CEC File Offset: 0x0016EEEC
	// (set) Token: 0x0600446B RID: 17515 RVA: 0x00170D20 File Offset: 0x0016EF20
	public unsafe RectTransform AudioTrackOutlineRT
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_AudioTrackOutlineRT);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_AudioTrackOutlineRT), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CD7 RID: 3287
	// (get) Token: 0x0600446C RID: 17516 RVA: 0x00170D48 File Offset: 0x0016EF48
	// (set) Token: 0x0600446D RID: 17517 RVA: 0x00170D7C File Offset: 0x0016EF7C
	public unsafe RectTransform VideoTrackOutlineRT
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_VideoTrackOutlineRT);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_VideoTrackOutlineRT), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CD8 RID: 3288
	// (get) Token: 0x0600446E RID: 17518 RVA: 0x00170DA4 File Offset: 0x0016EFA4
	// (set) Token: 0x0600446F RID: 17519 RVA: 0x00170DD8 File Offset: 0x0016EFD8
	public unsafe GameObject MIDITrackParent
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_MIDITrackParent);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_MIDITrackParent), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CD9 RID: 3289
	// (get) Token: 0x06004470 RID: 17520 RVA: 0x00170E00 File Offset: 0x0016F000
	// (set) Token: 0x06004471 RID: 17521 RVA: 0x00170E34 File Offset: 0x0016F034
	public unsafe GameObject AudioTrackParent
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_AudioTrackParent);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_AudioTrackParent), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CDA RID: 3290
	// (get) Token: 0x06004472 RID: 17522 RVA: 0x00170E5C File Offset: 0x0016F05C
	// (set) Token: 0x06004473 RID: 17523 RVA: 0x00170E90 File Offset: 0x0016F090
	public unsafe GameObject VideoTrackParent
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_VideoTrackParent);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_VideoTrackParent), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CDB RID: 3291
	// (get) Token: 0x06004474 RID: 17524 RVA: 0x00170EB8 File Offset: 0x0016F0B8
	// (set) Token: 0x06004475 RID: 17525 RVA: 0x00170EEC File Offset: 0x0016F0EC
	public unsafe GameObject MIDILabelParent
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_MIDILabelParent);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_MIDILabelParent), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CDC RID: 3292
	// (get) Token: 0x06004476 RID: 17526 RVA: 0x00170F14 File Offset: 0x0016F114
	// (set) Token: 0x06004477 RID: 17527 RVA: 0x00170F48 File Offset: 0x0016F148
	public unsafe GameObject AudioLabelParent
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_AudioLabelParent);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_AudioLabelParent), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CDD RID: 3293
	// (get) Token: 0x06004478 RID: 17528 RVA: 0x00170F70 File Offset: 0x0016F170
	// (set) Token: 0x06004479 RID: 17529 RVA: 0x00170FA4 File Offset: 0x0016F1A4
	public unsafe GameObject VideoLabelParent
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_VideoLabelParent);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_VideoLabelParent), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CDE RID: 3294
	// (get) Token: 0x0600447A RID: 17530 RVA: 0x00170FCC File Offset: 0x0016F1CC
	// (set) Token: 0x0600447B RID: 17531 RVA: 0x00171000 File Offset: 0x0016F200
	public unsafe Image AudioImage
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_AudioImage);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Image>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_AudioImage), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CDF RID: 3295
	// (get) Token: 0x0600447C RID: 17532 RVA: 0x00171028 File Offset: 0x0016F228
	// (set) Token: 0x0600447D RID: 17533 RVA: 0x0017105C File Offset: 0x0016F25C
	public unsafe Image VideoImage
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_VideoImage);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Image>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_VideoImage), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CE0 RID: 3296
	// (get) Token: 0x0600447E RID: 17534 RVA: 0x00171084 File Offset: 0x0016F284
	// (set) Token: 0x0600447F RID: 17535 RVA: 0x001710B8 File Offset: 0x0016F2B8
	public unsafe Texture2D field_Private_Texture2D_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_field_Private_Texture2D_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_field_Private_Texture2D_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CE1 RID: 3297
	// (get) Token: 0x06004480 RID: 17536 RVA: 0x001710E0 File Offset: 0x0016F2E0
	// (set) Token: 0x06004481 RID: 17537 RVA: 0x00171114 File Offset: 0x0016F314
	public unsafe Texture2D field_Private_Texture2D_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_field_Private_Texture2D_1);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_field_Private_Texture2D_1), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CE2 RID: 3298
	// (get) Token: 0x06004482 RID: 17538 RVA: 0x0017113C File Offset: 0x0016F33C
	// (set) Token: 0x06004483 RID: 17539 RVA: 0x00171170 File Offset: 0x0016F370
	public unsafe GameObject WizardButtons
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_WizardButtons);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_WizardButtons), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CE3 RID: 3299
	// (get) Token: 0x06004484 RID: 17540 RVA: 0x00171198 File Offset: 0x0016F398
	// (set) Token: 0x06004485 RID: 17541 RVA: 0x001711CC File Offset: 0x0016F3CC
	public unsafe GameObject SettingsBackButton
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_SettingsBackButton);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_SettingsBackButton), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CE4 RID: 3300
	// (get) Token: 0x06004486 RID: 17542 RVA: 0x001711F4 File Offset: 0x0016F3F4
	// (set) Token: 0x06004487 RID: 17543 RVA: 0x00171228 File Offset: 0x0016F428
	public unsafe Image TimelineTicksImage
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_TimelineTicksImage);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Image>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_TimelineTicksImage), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CE5 RID: 3301
	// (get) Token: 0x06004488 RID: 17544 RVA: 0x00171250 File Offset: 0x0016F450
	// (set) Token: 0x06004489 RID: 17545 RVA: 0x00171284 File Offset: 0x0016F484
	public unsafe GameObject TimelineLabels
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_TimelineLabels);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_TimelineLabels), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CE6 RID: 3302
	// (get) Token: 0x0600448A RID: 17546 RVA: 0x001712AC File Offset: 0x0016F4AC
	// (set) Token: 0x0600448B RID: 17547 RVA: 0x001712E0 File Offset: 0x0016F4E0
	public unsafe GameObject TimelineLabelPrefab
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_TimelineLabelPrefab);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_TimelineLabelPrefab), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CE7 RID: 3303
	// (get) Token: 0x0600448C RID: 17548 RVA: 0x00171308 File Offset: 0x0016F508
	// (set) Token: 0x0600448D RID: 17549 RVA: 0x0017133C File Offset: 0x0016F53C
	public unsafe DynamicSegmentedControl LengthSegmentedControl
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_LengthSegmentedControl);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<DynamicSegmentedControl>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_LengthSegmentedControl), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CE8 RID: 3304
	// (get) Token: 0x0600448E RID: 17550 RVA: 0x00171364 File Offset: 0x0016F564
	// (set) Token: 0x0600448F RID: 17551 RVA: 0x00171398 File Offset: 0x0016F598
	public unsafe SliderControl AutoThresholdSlider
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_AutoThresholdSlider);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<SliderControl>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_AutoThresholdSlider), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CE9 RID: 3305
	// (get) Token: 0x06004490 RID: 17552 RVA: 0x001713C0 File Offset: 0x0016F5C0
	// (set) Token: 0x06004491 RID: 17553 RVA: 0x001713F4 File Offset: 0x0016F5F4
	public unsafe SliderControl ZoomSlider
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_ZoomSlider);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<SliderControl>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_ZoomSlider), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CEA RID: 3306
	// (get) Token: 0x06004492 RID: 17554 RVA: 0x0017141C File Offset: 0x0016F61C
	// (set) Token: 0x06004493 RID: 17555 RVA: 0x00171450 File Offset: 0x0016F650
	public unsafe TMP_InputField ZoomInputField
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_ZoomInputField);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_InputField>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_ZoomInputField), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CEB RID: 3307
	// (get) Token: 0x06004494 RID: 17556 RVA: 0x00171478 File Offset: 0x0016F678
	// (set) Token: 0x06004495 RID: 17557 RVA: 0x001714AC File Offset: 0x0016F6AC
	public unsafe TMP_InputField AudioOffsetInputField
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_AudioOffsetInputField);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_InputField>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_AudioOffsetInputField), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CEC RID: 3308
	// (get) Token: 0x06004496 RID: 17558 RVA: 0x001714D4 File Offset: 0x0016F6D4
	// (set) Token: 0x06004497 RID: 17559 RVA: 0x00171508 File Offset: 0x0016F708
	public unsafe TMP_InputField VideoOffsetInputField
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_VideoOffsetInputField);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_InputField>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_VideoOffsetInputField), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CED RID: 3309
	// (get) Token: 0x06004498 RID: 17560 RVA: 0x00171530 File Offset: 0x0016F730
	// (set) Token: 0x06004499 RID: 17561 RVA: 0x00171558 File Offset: 0x0016F758
	public unsafe int field_Private_Int32_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_field_Private_Int32_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
		}
	}

	// Token: 0x17000CEE RID: 3310
	// (get) Token: 0x0600449A RID: 17562 RVA: 0x0017157C File Offset: 0x0016F77C
	// (set) Token: 0x0600449B RID: 17563 RVA: 0x001715A4 File Offset: 0x0016F7A4
	public unsafe int field_Private_Int32_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_field_Private_Int32_1);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
		}
	}

	// Token: 0x17000CEF RID: 3311
	// (get) Token: 0x0600449C RID: 17564 RVA: 0x001715C8 File Offset: 0x0016F7C8
	// (set) Token: 0x0600449D RID: 17565 RVA: 0x001715F0 File Offset: 0x0016F7F0
	public unsafe int field_Private_Int32_2
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_field_Private_Int32_2);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_field_Private_Int32_2)) = value;
		}
	}

	// Token: 0x17000CF0 RID: 3312
	// (get) Token: 0x0600449E RID: 17566 RVA: 0x00171614 File Offset: 0x0016F814
	// (set) Token: 0x0600449F RID: 17567 RVA: 0x0017163C File Offset: 0x0016F83C
	public unsafe int field_Private_Int32_3
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_field_Private_Int32_3);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_field_Private_Int32_3)) = value;
		}
	}

	// Token: 0x17000CF1 RID: 3313
	// (get) Token: 0x060044A0 RID: 17568 RVA: 0x00171660 File Offset: 0x0016F860
	// (set) Token: 0x060044A1 RID: 17569 RVA: 0x00171688 File Offset: 0x0016F888
	public unsafe float field_Private_Single_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_field_Private_Single_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_field_Private_Single_0)) = value;
		}
	}

	// Token: 0x17000CF2 RID: 3314
	// (get) Token: 0x060044A2 RID: 17570 RVA: 0x001716AC File Offset: 0x0016F8AC
	// (set) Token: 0x060044A3 RID: 17571 RVA: 0x001716D4 File Offset: 0x0016F8D4
	public unsafe float field_Private_Single_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_field_Private_Single_1);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_field_Private_Single_1)) = value;
		}
	}

	// Token: 0x17000CF3 RID: 3315
	// (get) Token: 0x060044A4 RID: 17572 RVA: 0x001716F8 File Offset: 0x0016F8F8
	// (set) Token: 0x060044A5 RID: 17573 RVA: 0x00171720 File Offset: 0x0016F920
	public unsafe float field_Private_Single_2
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_field_Private_Single_2);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_field_Private_Single_2)) = value;
		}
	}

	// Token: 0x17000CF4 RID: 3316
	// (get) Token: 0x060044A6 RID: 17574 RVA: 0x00171744 File Offset: 0x0016F944
	// (set) Token: 0x060044A7 RID: 17575 RVA: 0x0017176C File Offset: 0x0016F96C
	public unsafe float field_Private_Single_3
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_field_Private_Single_3);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_field_Private_Single_3)) = value;
		}
	}

	// Token: 0x17000CF5 RID: 3317
	// (get) Token: 0x060044A8 RID: 17576 RVA: 0x00171790 File Offset: 0x0016F990
	// (set) Token: 0x060044A9 RID: 17577 RVA: 0x001717B8 File Offset: 0x0016F9B8
	public unsafe float field_Private_Single_4
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_field_Private_Single_4);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_field_Private_Single_4)) = value;
		}
	}

	// Token: 0x17000CF6 RID: 3318
	// (get) Token: 0x060044AA RID: 17578 RVA: 0x001717DC File Offset: 0x0016F9DC
	// (set) Token: 0x060044AB RID: 17579 RVA: 0x00171804 File Offset: 0x0016FA04
	public unsafe float field_Private_Single_5
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_field_Private_Single_5);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_field_Private_Single_5)) = value;
		}
	}

	// Token: 0x17000CF7 RID: 3319
	// (get) Token: 0x060044AC RID: 17580 RVA: 0x00171828 File Offset: 0x0016FA28
	// (set) Token: 0x060044AD RID: 17581 RVA: 0x00171850 File Offset: 0x0016FA50
	public unsafe float field_Private_Single_6
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_field_Private_Single_6);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_field_Private_Single_6)) = value;
		}
	}

	// Token: 0x17000CF8 RID: 3320
	// (get) Token: 0x060044AE RID: 17582 RVA: 0x00171874 File Offset: 0x0016FA74
	// (set) Token: 0x060044AF RID: 17583 RVA: 0x001718A8 File Offset: 0x0016FAA8
	public unsafe GameObject GenerateVideoWaveformButtonPanel
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_GenerateVideoWaveformButtonPanel);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_GenerateVideoWaveformButtonPanel), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CF9 RID: 3321
	// (get) Token: 0x060044B0 RID: 17584 RVA: 0x001718D0 File Offset: 0x0016FAD0
	// (set) Token: 0x060044B1 RID: 17585 RVA: 0x00171904 File Offset: 0x0016FB04
	public unsafe Scrollbar TrackScrollbar
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_TrackScrollbar);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Scrollbar>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_TrackScrollbar), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CFA RID: 3322
	// (get) Token: 0x060044B2 RID: 17586 RVA: 0x0017192C File Offset: 0x0016FB2C
	// (set) Token: 0x060044B3 RID: 17587 RVA: 0x00171960 File Offset: 0x0016FB60
	public unsafe ScrollRectNoDrag TrackScrollRect
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_TrackScrollRect);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScrollRectNoDrag>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_TrackScrollRect), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CFB RID: 3323
	// (get) Token: 0x060044B4 RID: 17588 RVA: 0x00171988 File Offset: 0x0016FB88
	// (set) Token: 0x060044B5 RID: 17589 RVA: 0x001719BC File Offset: 0x0016FBBC
	public unsafe GameObject PlayheadObject
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_PlayheadObject);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_PlayheadObject), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CFC RID: 3324
	// (get) Token: 0x060044B6 RID: 17590 RVA: 0x001719E4 File Offset: 0x0016FBE4
	// (set) Token: 0x060044B7 RID: 17591 RVA: 0x00171A18 File Offset: 0x0016FC18
	public unsafe RectTransform PlayheadRT
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_PlayheadRT);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_PlayheadRT), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CFD RID: 3325
	// (get) Token: 0x060044B8 RID: 17592 RVA: 0x00171A40 File Offset: 0x0016FC40
	// (set) Token: 0x060044B9 RID: 17593 RVA: 0x00171A74 File Offset: 0x0016FC74
	public unsafe RectTransform TracksHorizontalLayoutPanelRT
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_TracksHorizontalLayoutPanelRT);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_TracksHorizontalLayoutPanelRT), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CFE RID: 3326
	// (get) Token: 0x060044BA RID: 17594 RVA: 0x00171A9C File Offset: 0x0016FC9C
	// (set) Token: 0x060044BB RID: 17595 RVA: 0x00171AD0 File Offset: 0x0016FCD0
	public unsafe GameObject TimeLeftLabel
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_TimeLeftLabel);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_TimeLeftLabel), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000CFF RID: 3327
	// (get) Token: 0x060044BC RID: 17596 RVA: 0x00171AF8 File Offset: 0x0016FCF8
	// (set) Token: 0x060044BD RID: 17597 RVA: 0x00171B2C File Offset: 0x0016FD2C
	public unsafe GameObject TimePlayedLabel
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_TimePlayedLabel);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_TimePlayedLabel), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000D00 RID: 3328
	// (get) Token: 0x060044BE RID: 17598 RVA: 0x00171B54 File Offset: 0x0016FD54
	// (set) Token: 0x060044BF RID: 17599 RVA: 0x00171B88 File Offset: 0x0016FD88
	public unsafe GameObject PlayButton
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_PlayButton);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_PlayButton), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000D01 RID: 3329
	// (get) Token: 0x060044C0 RID: 17600 RVA: 0x00171BB0 File Offset: 0x0016FDB0
	// (set) Token: 0x060044C1 RID: 17601 RVA: 0x00171BE4 File Offset: 0x0016FDE4
	public unsafe GameObject UndoButton
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_UndoButton);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_UndoButton), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000D02 RID: 3330
	// (get) Token: 0x060044C2 RID: 17602 RVA: 0x00171C0C File Offset: 0x0016FE0C
	// (set) Token: 0x060044C3 RID: 17603 RVA: 0x00171C40 File Offset: 0x0016FE40
	public unsafe GameObject RedoButton
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_RedoButton);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_RedoButton), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000D03 RID: 3331
	// (get) Token: 0x060044C4 RID: 17604 RVA: 0x00171C68 File Offset: 0x0016FE68
	// (set) Token: 0x060044C5 RID: 17605 RVA: 0x00171C9C File Offset: 0x0016FE9C
	public unsafe GameObject WaveformProgressPanel
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_WaveformProgressPanel);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_WaveformProgressPanel), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000D04 RID: 3332
	// (get) Token: 0x060044C6 RID: 17606 RVA: 0x00171CC4 File Offset: 0x0016FEC4
	// (set) Token: 0x060044C7 RID: 17607 RVA: 0x00171CF8 File Offset: 0x0016FEF8
	public unsafe GameObject WaveformProgressBar
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_WaveformProgressBar);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_WaveformProgressBar), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000D05 RID: 3333
	// (get) Token: 0x060044C8 RID: 17608 RVA: 0x00171D20 File Offset: 0x0016FF20
	// (set) Token: 0x060044C9 RID: 17609 RVA: 0x00171D54 File Offset: 0x0016FF54
	public unsafe GameObject WaveformProgressTimeLeft
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_WaveformProgressTimeLeft);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_WaveformProgressTimeLeft), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000D06 RID: 3334
	// (get) Token: 0x060044CA RID: 17610 RVA: 0x00171D7C File Offset: 0x0016FF7C
	// (set) Token: 0x060044CB RID: 17611 RVA: 0x00171DB0 File Offset: 0x0016FFB0
	public unsafe RectTransform SyncerPanelRT
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_SyncerPanelRT);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_SyncerPanelRT), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000D07 RID: 3335
	// (get) Token: 0x060044CC RID: 17612 RVA: 0x00171DD8 File Offset: 0x0016FFD8
	// (set) Token: 0x060044CD RID: 17613 RVA: 0x00171E00 File Offset: 0x00170000
	public unsafe int field_Private_Int32_4
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_field_Private_Int32_4);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_field_Private_Int32_4)) = value;
		}
	}

	// Token: 0x17000D08 RID: 3336
	// (get) Token: 0x060044CE RID: 17614 RVA: 0x00171E24 File Offset: 0x00170024
	// (set) Token: 0x060044CF RID: 17615 RVA: 0x00171E4C File Offset: 0x0017004C
	public unsafe int field_Private_Int32_5
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_field_Private_Int32_5);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_field_Private_Int32_5)) = value;
		}
	}

	// Token: 0x17000D09 RID: 3337
	// (get) Token: 0x060044D0 RID: 17616 RVA: 0x00171E70 File Offset: 0x00170070
	// (set) Token: 0x060044D1 RID: 17617 RVA: 0x00171E98 File Offset: 0x00170098
	public unsafe bool field_Private_Boolean_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_field_Private_Boolean_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
		}
	}

	// Token: 0x17000D0A RID: 3338
	// (get) Token: 0x060044D2 RID: 17618 RVA: 0x00171EBC File Offset: 0x001700BC
	// (set) Token: 0x060044D3 RID: 17619 RVA: 0x00171EE4 File Offset: 0x001700E4
	public unsafe bool field_Private_Boolean_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_field_Private_Boolean_1);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
		}
	}

	// Token: 0x17000D0B RID: 3339
	// (get) Token: 0x060044D4 RID: 17620 RVA: 0x00171F08 File Offset: 0x00170108
	// (set) Token: 0x060044D5 RID: 17621 RVA: 0x00171F30 File Offset: 0x00170130
	public unsafe float field_Private_Single_7
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_field_Private_Single_7);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_field_Private_Single_7)) = value;
		}
	}

	// Token: 0x17000D0C RID: 3340
	// (get) Token: 0x060044D6 RID: 17622 RVA: 0x00171F54 File Offset: 0x00170154
	// (set) Token: 0x060044D7 RID: 17623 RVA: 0x00171F7C File Offset: 0x0017017C
	public unsafe float field_Private_Single_8
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_field_Private_Single_8);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_field_Private_Single_8)) = value;
		}
	}

	// Token: 0x17000D0D RID: 3341
	// (get) Token: 0x060044D8 RID: 17624 RVA: 0x00171FA0 File Offset: 0x001701A0
	// (set) Token: 0x060044D9 RID: 17625 RVA: 0x00171FC8 File Offset: 0x001701C8
	public unsafe bool field_Private_Boolean_2
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_field_Private_Boolean_2);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_field_Private_Boolean_2)) = value;
		}
	}

	// Token: 0x17000D0E RID: 3342
	// (get) Token: 0x060044DA RID: 17626 RVA: 0x00171FEC File Offset: 0x001701EC
	// (set) Token: 0x060044DB RID: 17627 RVA: 0x00172014 File Offset: 0x00170214
	public unsafe int field_Private_Int32_6
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_field_Private_Int32_6);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_field_Private_Int32_6)) = value;
		}
	}

	// Token: 0x17000D0F RID: 3343
	// (get) Token: 0x060044DC RID: 17628 RVA: 0x00172038 File Offset: 0x00170238
	// (set) Token: 0x060044DD RID: 17629 RVA: 0x0017206C File Offset: 0x0017026C
	public unsafe Texture2D field_Private_Texture2D_2
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_field_Private_Texture2D_2);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.NativeFieldInfoPtr_field_Private_Texture2D_2), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x04003776 RID: 14198
	private static readonly IntPtr NativeFieldInfoPtr_VideoAudioBuffer;

	// Token: 0x04003777 RID: 14199
	private static readonly IntPtr NativeFieldInfoPtr_SceneSingleton;

	// Token: 0x04003778 RID: 14200
	private static readonly IntPtr NativeFieldInfoPtr_MIDIControl;

	// Token: 0x04003779 RID: 14201
	private static readonly IntPtr NativeFieldInfoPtr_NoteAnimation;

	// Token: 0x0400377A RID: 14202
	private static readonly IntPtr NativeFieldInfoPtr_KeyboardAnimation;

	// Token: 0x0400377B RID: 14203
	private static readonly IntPtr NativeFieldInfoPtr_ParticleAnimation;

	// Token: 0x0400377C RID: 14204
	private static readonly IntPtr NativeFieldInfoPtr_UIManager;

	// Token: 0x0400377D RID: 14205
	private static readonly IntPtr NativeFieldInfoPtr_Background;

	// Token: 0x0400377E RID: 14206
	private static readonly IntPtr NativeFieldInfoPtr_TracksPanel;

	// Token: 0x0400377F RID: 14207
	private static readonly IntPtr NativeFieldInfoPtr_TracksScrollPanel;

	// Token: 0x04003780 RID: 14208
	private static readonly IntPtr NativeFieldInfoPtr_TracksScrollPanelRT;

	// Token: 0x04003781 RID: 14209
	private static readonly IntPtr NativeFieldInfoPtr_MIDIPanel;

	// Token: 0x04003782 RID: 14210
	private static readonly IntPtr NativeFieldInfoPtr_AudioPanel;

	// Token: 0x04003783 RID: 14211
	private static readonly IntPtr NativeFieldInfoPtr_VideoPanel;

	// Token: 0x04003784 RID: 14212
	private static readonly IntPtr NativeFieldInfoPtr_MIDITrack;

	// Token: 0x04003785 RID: 14213
	private static readonly IntPtr NativeFieldInfoPtr_AudioTrack;

	// Token: 0x04003786 RID: 14214
	private static readonly IntPtr NativeFieldInfoPtr_VideoTrack;

	// Token: 0x04003787 RID: 14215
	private static readonly IntPtr NativeFieldInfoPtr_AudioTrackRT;

	// Token: 0x04003788 RID: 14216
	private static readonly IntPtr NativeFieldInfoPtr_VideoTrackRT;

	// Token: 0x04003789 RID: 14217
	private static readonly IntPtr NativeFieldInfoPtr_AudioTrackOutline;

	// Token: 0x0400378A RID: 14218
	private static readonly IntPtr NativeFieldInfoPtr_VideoTrackOutline;

	// Token: 0x0400378B RID: 14219
	private static readonly IntPtr NativeFieldInfoPtr_AudioTrackOutlineRT;

	// Token: 0x0400378C RID: 14220
	private static readonly IntPtr NativeFieldInfoPtr_VideoTrackOutlineRT;

	// Token: 0x0400378D RID: 14221
	private static readonly IntPtr NativeFieldInfoPtr_MIDITrackParent;

	// Token: 0x0400378E RID: 14222
	private static readonly IntPtr NativeFieldInfoPtr_AudioTrackParent;

	// Token: 0x0400378F RID: 14223
	private static readonly IntPtr NativeFieldInfoPtr_VideoTrackParent;

	// Token: 0x04003790 RID: 14224
	private static readonly IntPtr NativeFieldInfoPtr_MIDILabelParent;

	// Token: 0x04003791 RID: 14225
	private static readonly IntPtr NativeFieldInfoPtr_AudioLabelParent;

	// Token: 0x04003792 RID: 14226
	private static readonly IntPtr NativeFieldInfoPtr_VideoLabelParent;

	// Token: 0x04003793 RID: 14227
	private static readonly IntPtr NativeFieldInfoPtr_AudioImage;

	// Token: 0x04003794 RID: 14228
	private static readonly IntPtr NativeFieldInfoPtr_VideoImage;

	// Token: 0x04003795 RID: 14229
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Texture2D_0;

	// Token: 0x04003796 RID: 14230
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Texture2D_1;

	// Token: 0x04003797 RID: 14231
	private static readonly IntPtr NativeFieldInfoPtr_WizardButtons;

	// Token: 0x04003798 RID: 14232
	private static readonly IntPtr NativeFieldInfoPtr_SettingsBackButton;

	// Token: 0x04003799 RID: 14233
	private static readonly IntPtr NativeFieldInfoPtr_TimelineTicksImage;

	// Token: 0x0400379A RID: 14234
	private static readonly IntPtr NativeFieldInfoPtr_TimelineLabels;

	// Token: 0x0400379B RID: 14235
	private static readonly IntPtr NativeFieldInfoPtr_TimelineLabelPrefab;

	// Token: 0x0400379C RID: 14236
	private static readonly IntPtr NativeFieldInfoPtr_LengthSegmentedControl;

	// Token: 0x0400379D RID: 14237
	private static readonly IntPtr NativeFieldInfoPtr_AutoThresholdSlider;

	// Token: 0x0400379E RID: 14238
	private static readonly IntPtr NativeFieldInfoPtr_ZoomSlider;

	// Token: 0x0400379F RID: 14239
	private static readonly IntPtr NativeFieldInfoPtr_ZoomInputField;

	// Token: 0x040037A0 RID: 14240
	private static readonly IntPtr NativeFieldInfoPtr_AudioOffsetInputField;

	// Token: 0x040037A1 RID: 14241
	private static readonly IntPtr NativeFieldInfoPtr_VideoOffsetInputField;

	// Token: 0x040037A2 RID: 14242
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

	// Token: 0x040037A3 RID: 14243
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

	// Token: 0x040037A4 RID: 14244
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_2;

	// Token: 0x040037A5 RID: 14245
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_3;

	// Token: 0x040037A6 RID: 14246
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_0;

	// Token: 0x040037A7 RID: 14247
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_1;

	// Token: 0x040037A8 RID: 14248
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_2;

	// Token: 0x040037A9 RID: 14249
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_3;

	// Token: 0x040037AA RID: 14250
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_4;

	// Token: 0x040037AB RID: 14251
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_5;

	// Token: 0x040037AC RID: 14252
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_6;

	// Token: 0x040037AD RID: 14253
	private static readonly IntPtr NativeFieldInfoPtr_GenerateVideoWaveformButtonPanel;

	// Token: 0x040037AE RID: 14254
	private static readonly IntPtr NativeFieldInfoPtr_TrackScrollbar;

	// Token: 0x040037AF RID: 14255
	private static readonly IntPtr NativeFieldInfoPtr_TrackScrollRect;

	// Token: 0x040037B0 RID: 14256
	private static readonly IntPtr NativeFieldInfoPtr_PlayheadObject;

	// Token: 0x040037B1 RID: 14257
	private static readonly IntPtr NativeFieldInfoPtr_PlayheadRT;

	// Token: 0x040037B2 RID: 14258
	private static readonly IntPtr NativeFieldInfoPtr_TracksHorizontalLayoutPanelRT;

	// Token: 0x040037B3 RID: 14259
	private static readonly IntPtr NativeFieldInfoPtr_TimeLeftLabel;

	// Token: 0x040037B4 RID: 14260
	private static readonly IntPtr NativeFieldInfoPtr_TimePlayedLabel;

	// Token: 0x040037B5 RID: 14261
	private static readonly IntPtr NativeFieldInfoPtr_PlayButton;

	// Token: 0x040037B6 RID: 14262
	private static readonly IntPtr NativeFieldInfoPtr_UndoButton;

	// Token: 0x040037B7 RID: 14263
	private static readonly IntPtr NativeFieldInfoPtr_RedoButton;

	// Token: 0x040037B8 RID: 14264
	private static readonly IntPtr NativeFieldInfoPtr_WaveformProgressPanel;

	// Token: 0x040037B9 RID: 14265
	private static readonly IntPtr NativeFieldInfoPtr_WaveformProgressBar;

	// Token: 0x040037BA RID: 14266
	private static readonly IntPtr NativeFieldInfoPtr_WaveformProgressTimeLeft;

	// Token: 0x040037BB RID: 14267
	private static readonly IntPtr NativeFieldInfoPtr_SyncerPanelRT;

	// Token: 0x040037BC RID: 14268
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_4;

	// Token: 0x040037BD RID: 14269
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_5;

	// Token: 0x040037BE RID: 14270
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

	// Token: 0x040037BF RID: 14271
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

	// Token: 0x040037C0 RID: 14272
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_7;

	// Token: 0x040037C1 RID: 14273
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_8;

	// Token: 0x040037C2 RID: 14274
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_2;

	// Token: 0x040037C3 RID: 14275
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_6;

	// Token: 0x040037C4 RID: 14276
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Texture2D_2;

	// Token: 0x040037C5 RID: 14277
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_AudioClip_Single_Single_Single_PDM_0;

	// Token: 0x040037C6 RID: 14278
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Single_Single_PDM_0;

	// Token: 0x040037C7 RID: 14279
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_0;

	// Token: 0x040037C8 RID: 14280
	private static readonly IntPtr NativeMethodInfoPtr_CreateTimelineLabels_Public_Void_19;

	// Token: 0x040037C9 RID: 14281
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_0;

	// Token: 0x040037CA RID: 14282
	private static readonly IntPtr NativeMethodInfoPtr_WizardBackButtonAction_Public_Void_19;

	// Token: 0x040037CB RID: 14283
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_0;

	// Token: 0x040037CC RID: 14284
	private static readonly IntPtr NativeMethodInfoPtr_GenerateAudioWaveform_Public_Void_Int32_0;

	// Token: 0x040037CD RID: 14285
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_1;

	// Token: 0x040037CE RID: 14286
	private static readonly IntPtr NativeMethodInfoPtr_UpdateTimelineUI_Public_Void_19;

	// Token: 0x040037CF RID: 14287
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_2;

	// Token: 0x040037D0 RID: 14288
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_0;

	// Token: 0x040037D1 RID: 14289
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PDM_0;

	// Token: 0x040037D2 RID: 14290
	private static readonly IntPtr NativeMethodInfoPtr_WizardNextButtonAction_Public_Void_19;

	// Token: 0x040037D3 RID: 14291
	private static readonly IntPtr NativeMethodInfoPtr_SyncWindowLengthControlAction_Public_Void_Int32_0;

	// Token: 0x040037D4 RID: 14292
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_AudioClip_Single_Single_Single_PDM_1;

	// Token: 0x040037D5 RID: 14293
	private static readonly IntPtr NativeMethodInfoPtr_OnResize_Public_Void_19;

	// Token: 0x040037D6 RID: 14294
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_0;

	// Token: 0x040037D7 RID: 14295
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_3;

	// Token: 0x040037D8 RID: 14296
	private static readonly IntPtr NativeMethodInfoPtr_GenerateTimelineTicks_Public_Texture2D_Int32_Int32_0;

	// Token: 0x040037D9 RID: 14297
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_4;

	// Token: 0x040037DA RID: 14298
	private static readonly IntPtr NativeMethodInfoPtr_GetFirstNoteTimeFromSamples_Public_Single_Il2CppStructArray_1_Single_0;

	// Token: 0x040037DB RID: 14299
	private static readonly IntPtr NativeMethodInfoPtr_GetFirstNoteTimeFromAudio_Public_Single_AudioClip_0;

	// Token: 0x040037DC RID: 14300
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_1;

	// Token: 0x040037DD RID: 14301
	private static readonly IntPtr NativeMethodInfoPtr_SetWaveformSize_Public_Void_19;

	// Token: 0x040037DE RID: 14302
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_Boolean_PDM_0;

	// Token: 0x040037DF RID: 14303
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_AudioClip_PDM_0;

	// Token: 0x040037E0 RID: 14304
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_2;

	// Token: 0x040037E1 RID: 14305
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_5;

	// Token: 0x040037E2 RID: 14306
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_1;

	// Token: 0x040037E3 RID: 14307
	private static readonly IntPtr NativeMethodInfoPtr_AfterOneFrame_Public_IEnumerator_0;

	// Token: 0x040037E4 RID: 14308
	private static readonly IntPtr NativeMethodInfoPtr_CreateMIDITrack_Public_Void_19;

	// Token: 0x040037E5 RID: 14309
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_Single_PDM_0;

	// Token: 0x040037E6 RID: 14310
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_1;

	// Token: 0x040037E7 RID: 14311
	private static readonly IntPtr NativeMethodInfoPtr_GetWaveformSamplesForClip_Public_Il2CppStructArray_1_Single_AudioClip_Single_Single_Single_0;

	// Token: 0x040037E8 RID: 14312
	private static readonly IntPtr NativeMethodInfoPtr_SetTrackZoom_Public_IEnumerator_Single_0;

	// Token: 0x040037E9 RID: 14313
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_2;

	// Token: 0x040037EA RID: 14314
	private static readonly IntPtr NativeMethodInfoPtr_GetVideoSamples_Public_IEnumerator_0;

	// Token: 0x040037EB RID: 14315
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_6;

	// Token: 0x040037EC RID: 14316
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_7;

	// Token: 0x040037ED RID: 14317
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_8;

	// Token: 0x040037EE RID: 14318
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PDM_1;

	// Token: 0x040037EF RID: 14319
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_Vector2_0;

	// Token: 0x040037F0 RID: 14320
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_9;

	// Token: 0x040037F1 RID: 14321
	private static readonly IntPtr NativeMethodInfoPtr_PlayButtonAction_Public_Void_19;

	// Token: 0x040037F2 RID: 14322
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_2;

	// Token: 0x040037F3 RID: 14323
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_10;

	// Token: 0x040037F4 RID: 14324
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_1;

	// Token: 0x040037F5 RID: 14325
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_3;

	// Token: 0x040037F6 RID: 14326
	private static readonly IntPtr NativeMethodInfoPtr_RedoAction_Public_Void_19;

	// Token: 0x040037F7 RID: 14327
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_Boolean_PDM_1;

	// Token: 0x040037F8 RID: 14328
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PointerEventData_0;

	// Token: 0x040037F9 RID: 14329
	private static readonly IntPtr NativeMethodInfoPtr_GetPositionFromTimeOffset_Public_Single_Single_0;

	// Token: 0x040037FA RID: 14330
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PointerEventData_1;

	// Token: 0x040037FB RID: 14331
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_4;

	// Token: 0x040037FC RID: 14332
	private static readonly IntPtr NativeMethodInfoPtr_ZoomInputFieldAction_Public_Void_19;

	// Token: 0x040037FD RID: 14333
	private static readonly IntPtr NativeMethodInfoPtr_GetTrackTimeFromScreenPosition_Public_Single_Vector2_3;

	// Token: 0x040037FE RID: 14334
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_11;

	// Token: 0x040037FF RID: 14335
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_12;

	// Token: 0x04003800 RID: 14336
	private static readonly IntPtr NativeMethodInfoPtr_MIDITrackClicked_Public_Void_PointerEventData_3;

	// Token: 0x04003801 RID: 14337
	private static readonly IntPtr NativeMethodInfoPtr_GetAudioSamples_Public_Void_19;

	// Token: 0x04003802 RID: 14338
	private static readonly IntPtr NativeMethodInfoPtr_DestroyTextures_Public_Void_19;

	// Token: 0x04003803 RID: 14339
	private static readonly IntPtr NativeMethodInfoPtr_TrackScrollbarAction_Public_Void_19;

	// Token: 0x04003804 RID: 14340
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_5;

	// Token: 0x04003805 RID: 14341
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_6;

	// Token: 0x04003806 RID: 14342
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_13;

	// Token: 0x04003807 RID: 14343
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_Single_PDM_1;

	// Token: 0x04003808 RID: 14344
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_14;

	// Token: 0x04003809 RID: 14345
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_Vector2_1;

	// Token: 0x0400380A RID: 14346
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_0;

	// Token: 0x0400380B RID: 14347
	private static readonly IntPtr NativeMethodInfoPtr_SetPlayheadPosition_Public_Void_19;

	// Token: 0x0400380C RID: 14348
	private static readonly IntPtr NativeMethodInfoPtr_UpdateWaveformProgressBar_Public_Void_19;

	// Token: 0x0400380D RID: 14349
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_15;

	// Token: 0x0400380E RID: 14350
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PDM_2;

	// Token: 0x0400380F RID: 14351
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_16;

	// Token: 0x04003810 RID: 14352
	private static readonly IntPtr NativeMethodInfoPtr_OffsetInputFieldAction_Public_Void_String_0;

	// Token: 0x04003811 RID: 14353
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_17;

	// Token: 0x04003812 RID: 14354
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Single_Single_PDM_1;

	// Token: 0x04003813 RID: 14355
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_AudioClip_Single_Single_Single_PDM_2;

	// Token: 0x04003814 RID: 14356
	private static readonly IntPtr NativeMethodInfoPtr_SetOffsetInputFields_Public_Void_19;

	// Token: 0x04003815 RID: 14357
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_7;

	// Token: 0x04003816 RID: 14358
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Single_Single_PDM_2;

	// Token: 0x04003817 RID: 14359
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_8;

	// Token: 0x04003818 RID: 14360
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_AudioClip_Single_Single_Single_PDM_3;

	// Token: 0x04003819 RID: 14361
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_3;

	// Token: 0x0400381A RID: 14362
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_18;

	// Token: 0x0400381B RID: 14363
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_19;

	// Token: 0x0400381C RID: 14364
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_9;

	// Token: 0x0400381D RID: 14365
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_20;

	// Token: 0x0400381E RID: 14366
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_21;

	// Token: 0x0400381F RID: 14367
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_Boolean_PDM_2;

	// Token: 0x04003820 RID: 14368
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_10;

	// Token: 0x04003821 RID: 14369
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_1;

	// Token: 0x04003822 RID: 14370
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_4;

	// Token: 0x04003823 RID: 14371
	private static readonly IntPtr NativeMethodInfoPtr_SetTrackPositions_Public_Void_19;

	// Token: 0x04003824 RID: 14372
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_22;

	// Token: 0x04003825 RID: 14373
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PointerEventData_2;

	// Token: 0x04003826 RID: 14374
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_11;

	// Token: 0x04003827 RID: 14375
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_12;

	// Token: 0x04003828 RID: 14376
	private static readonly IntPtr NativeMethodInfoPtr_NextFrameButtonAction_Public_Void_19;

	// Token: 0x04003829 RID: 14377
	private static readonly IntPtr NativeMethodInfoPtr_CloseAction_Public_Void_19;

	// Token: 0x0400382A RID: 14378
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_5;

	// Token: 0x0400382B RID: 14379
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_23;

	// Token: 0x0400382C RID: 14380
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_13;

	// Token: 0x0400382D RID: 14381
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_14;

	// Token: 0x0400382E RID: 14382
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_6;

	// Token: 0x0400382F RID: 14383
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_7;

	// Token: 0x04003830 RID: 14384
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_AudioClip_Single_Single_Single_PDM_4;

	// Token: 0x04003831 RID: 14385
	private static readonly IntPtr NativeMethodInfoPtr_GenerateVideoWaveformFromSamples_Public_Void_Int32_0;

	// Token: 0x04003832 RID: 14386
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Single_Single_PDM_3;

	// Token: 0x04003833 RID: 14387
	private static readonly IntPtr NativeMethodInfoPtr_GenerateWaveformFromSamples_Public_Texture2D_Il2CppStructArray_1_Single_Int32_Int32_Color_Int32_0;

	// Token: 0x04003834 RID: 14388
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_Il2CppStructArray_1_Single_PDM_0;

	// Token: 0x04003835 RID: 14389
	private static readonly IntPtr NativeMethodInfoPtr_UndoAction_Public_Void_19;

	// Token: 0x04003836 RID: 14390
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_24;

	// Token: 0x04003837 RID: 14391
	private static readonly IntPtr NativeMethodInfoPtr_RedrawTracks_Public_Void_Boolean_Boolean_0;

	// Token: 0x04003838 RID: 14392
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PDM_3;

	// Token: 0x04003839 RID: 14393
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_25;

	// Token: 0x0400383A RID: 14394
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_Single_PDM_2;

	// Token: 0x0400383B RID: 14395
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_26;

	// Token: 0x0400383C RID: 14396
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_8;

	// Token: 0x0400383D RID: 14397
	private static readonly IntPtr NativeMethodInfoPtr_ZoomSliderAction_Public_Void_19;

	// Token: 0x0400383E RID: 14398
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_9;

	// Token: 0x0400383F RID: 14399
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_PDM_0;

	// Token: 0x04003840 RID: 14400
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Single_Single_PDM_4;

	// Token: 0x04003841 RID: 14401
	private static readonly IntPtr NativeMethodInfoPtr_GetSamplesSubset_Public_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Single_Single_0;

	// Token: 0x04003842 RID: 14402
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_3;

	// Token: 0x04003843 RID: 14403
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PDM_4;

	// Token: 0x04003844 RID: 14404
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_15;

	// Token: 0x04003845 RID: 14405
	private static readonly IntPtr NativeMethodInfoPtr_AutoSyncAction_Public_Void_19;

	// Token: 0x04003846 RID: 14406
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_10;

	// Token: 0x04003847 RID: 14407
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_27;

	// Token: 0x04003848 RID: 14408
	private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

	// Token: 0x04003849 RID: 14409
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_16;

	// Token: 0x0400384A RID: 14410
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_11;

	// Token: 0x0400384B RID: 14411
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_Single_PDM_3;

	// Token: 0x0400384C RID: 14412
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_19;

	// Token: 0x0400384D RID: 14413
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_Single_PDM_0;

	// Token: 0x0400384E RID: 14414
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_28;

	// Token: 0x0400384F RID: 14415
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_Vector2_2;

	// Token: 0x04003850 RID: 14416
	private static readonly IntPtr NativeMethodInfoPtr_GetMIDIFirstNote_Public_Single_0;

	// Token: 0x04003851 RID: 14417
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Single_Single_PDM_5;

	// Token: 0x04003852 RID: 14418
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_12;

	// Token: 0x04003853 RID: 14419
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_2;

	// Token: 0x04003854 RID: 14420
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_4;

	// Token: 0x04003855 RID: 14421
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_5;

	// Token: 0x04003856 RID: 14422
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_17;

	// Token: 0x04003857 RID: 14423
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_29;

	// Token: 0x04003858 RID: 14424
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_30;

	// Token: 0x04003859 RID: 14425
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_31;

	// Token: 0x0400385A RID: 14426
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_18;

	// Token: 0x0400385B RID: 14427
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_32;

	// Token: 0x0400385C RID: 14428
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_33;

	// Token: 0x0400385D RID: 14429
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture2D_Il2CppStructArray_1_Single_Int32_Int32_Color_Int32_PDM_0;

	// Token: 0x0400385E RID: 14430
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PDM_5;

	// Token: 0x0400385F RID: 14431
	private static readonly IntPtr NativeMethodInfoPtr_GenerateWaveforms_Public_Void_Int32_0;

	// Token: 0x04003860 RID: 14432
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_34;

	// Token: 0x04003861 RID: 14433
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_Boolean_PDM_3;

	// Token: 0x04003862 RID: 14434
	private static readonly IntPtr NativeMethodInfoPtr_SetControls_Public_Void_19;

	// Token: 0x04003863 RID: 14435
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_35;

	// Token: 0x04003864 RID: 14436
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_PDM_1;

	// Token: 0x04003865 RID: 14437
	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	// Token: 0x04003866 RID: 14438
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_13;

	// Token: 0x04003867 RID: 14439
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_36;

	// Token: 0x04003868 RID: 14440
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_PDM_2;

	// Token: 0x04003869 RID: 14441
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture2D_Il2CppStructArray_1_Single_Int32_Int32_Color_Int32_PDM_1;

	// Token: 0x0200016C RID: 364
	[ObfuscatedName("Syncer/MKCDILEHBIE")]
	public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObUnique : global::Il2CppSystem.Object
	{
		// Token: 0x060044DE RID: 17630 RVA: 0x00172094 File Offset: 0x00170294
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObUnique(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObUnique>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060044DF RID: 17631 RVA: 0x001720F4 File Offset: 0x001702F4
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060044E0 RID: 17632 RVA: 0x00172138 File Offset: 0x00170338
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 161474, XrefRangeEnd = 161484, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000D13 RID: 3347
		// (get) Token: 0x060044E1 RID: 17633 RVA: 0x00172188 File Offset: 0x00170388
		public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x060044E2 RID: 17634 RVA: 0x001721E0 File Offset: 0x001703E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 161484, XrefRangeEnd = 161490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000D14 RID: 3348
		// (get) Token: 0x060044E3 RID: 17635 RVA: 0x00172224 File Offset: 0x00170424
		public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x060044E4 RID: 17636 RVA: 0x0017227C File Offset: 0x0017047C
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObUnique()
		{
			Il2CppClassPointerStore<Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "MKCDILEHBIE");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObUnique>.NativeClassPtr);
			Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObUnique.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObUnique>.NativeClassPtr, "<>1__state");
			Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObUnique.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObUnique>.NativeClassPtr, "<>2__current");
			Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObUnique.NativeFieldInfoPtr_field_Public_Syncer_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObUnique>.NativeClassPtr, "<>4__this");
			Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObUnique>.NativeClassPtr, 100674462);
			Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObUnique>.NativeClassPtr, 100674463);
			Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObUnique>.NativeClassPtr, 100674464);
			Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObUnique>.NativeClassPtr, 100674465);
			Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObUnique>.NativeClassPtr, 100674466);
			Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObUnique>.NativeClassPtr, 100674467);
		}

		// Token: 0x060044E5 RID: 17637 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000D10 RID: 3344
		// (get) Token: 0x060044E6 RID: 17638 RVA: 0x0017235C File Offset: 0x0017055C
		// (set) Token: 0x060044E7 RID: 17639 RVA: 0x00172384 File Offset: 0x00170584
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObUnique.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObUnique.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17000D11 RID: 3345
		// (get) Token: 0x060044E8 RID: 17640 RVA: 0x001723A8 File Offset: 0x001705A8
		// (set) Token: 0x060044E9 RID: 17641 RVA: 0x001723DC File Offset: 0x001705DC
		public unsafe global::Il2CppSystem.Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObUnique.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObUnique.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D12 RID: 3346
		// (get) Token: 0x060044EA RID: 17642 RVA: 0x00172404 File Offset: 0x00170604
		// (set) Token: 0x060044EB RID: 17643 RVA: 0x00172438 File Offset: 0x00170638
		public unsafe Syncer field_Public_Syncer_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObUnique.NativeFieldInfoPtr_field_Public_Syncer_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Syncer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObUnique.NativeFieldInfoPtr_field_Public_Syncer_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400386A RID: 14442
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x0400386B RID: 14443
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x0400386C RID: 14444
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Syncer_0;

		// Token: 0x0400386D RID: 14445
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x0400386E RID: 14446
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x0400386F RID: 14447
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x04003870 RID: 14448
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x04003871 RID: 14449
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x04003872 RID: 14450
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
	}

	// Token: 0x0200016D RID: 365
	[ObfuscatedName("Syncer/EBMDFNFGNGC")]
	public sealed class ObjectNPrivateSealedSySitiUnique : global::Il2CppSystem.Object
	{
		// Token: 0x060044EC RID: 17644 RVA: 0x00172460 File Offset: 0x00170660
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedSySitiUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Syncer.ObjectNPrivateSealedSySitiUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.ObjectNPrivateSealedSySitiUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060044ED RID: 17645 RVA: 0x001724AC File Offset: 0x001706AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 161490, XrefRangeEnd = 161494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Method_Internal_Boolean_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.ObjectNPrivateSealedSySitiUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060044EE RID: 17646 RVA: 0x001724FC File Offset: 0x001706FC
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedSySitiUnique()
		{
			Il2CppClassPointerStore<Syncer.ObjectNPrivateSealedSySitiUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "EBMDFNFGNGC");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Syncer.ObjectNPrivateSealedSySitiUnique>.NativeClassPtr);
			Syncer.ObjectNPrivateSealedSySitiUnique.NativeFieldInfoPtr_field_Public_Syncer_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer.ObjectNPrivateSealedSySitiUnique>.NativeClassPtr, "<>4__this");
			Syncer.ObjectNPrivateSealedSySitiUnique.NativeFieldInfoPtr_timeWaitStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer.ObjectNPrivateSealedSySitiUnique>.NativeClassPtr, "timeWaitStarted");
			Syncer.ObjectNPrivateSealedSySitiUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer.ObjectNPrivateSealedSySitiUnique>.NativeClassPtr, 100674468);
			Syncer.ObjectNPrivateSealedSySitiUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer.ObjectNPrivateSealedSySitiUnique>.NativeClassPtr, 100674469);
		}

		// Token: 0x060044EF RID: 17647 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedSySitiUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000D15 RID: 3349
		// (get) Token: 0x060044F0 RID: 17648 RVA: 0x00172578 File Offset: 0x00170778
		// (set) Token: 0x060044F1 RID: 17649 RVA: 0x001725AC File Offset: 0x001707AC
		public unsafe Syncer field_Public_Syncer_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.ObjectNPrivateSealedSySitiUnique.NativeFieldInfoPtr_field_Public_Syncer_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Syncer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.ObjectNPrivateSealedSySitiUnique.NativeFieldInfoPtr_field_Public_Syncer_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D16 RID: 3350
		// (get) Token: 0x060044F2 RID: 17650 RVA: 0x001725D4 File Offset: 0x001707D4
		// (set) Token: 0x060044F3 RID: 17651 RVA: 0x001725FC File Offset: 0x001707FC
		public unsafe float timeWaitStarted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.ObjectNPrivateSealedSySitiUnique.NativeFieldInfoPtr_timeWaitStarted);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.ObjectNPrivateSealedSySitiUnique.NativeFieldInfoPtr_timeWaitStarted)) = value;
			}
		}

		// Token: 0x04003873 RID: 14451
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Syncer_0;

		// Token: 0x04003874 RID: 14452
		private static readonly IntPtr NativeFieldInfoPtr_timeWaitStarted;

		// Token: 0x04003875 RID: 14453
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04003876 RID: 14454
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0;
	}

	// Token: 0x0200016E RID: 366
	[ObfuscatedName("Syncer/CHMKCBFOPBI")]
	public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObObUnique : global::Il2CppSystem.Object
	{
		// Token: 0x060044F4 RID: 17652 RVA: 0x00172620 File Offset: 0x00170820
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObObUnique(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObObUnique>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060044F5 RID: 17653 RVA: 0x00172680 File Offset: 0x00170880
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060044F6 RID: 17654 RVA: 0x001726C4 File Offset: 0x001708C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 161494, XrefRangeEnd = 161522, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000D1B RID: 3355
		// (get) Token: 0x060044F7 RID: 17655 RVA: 0x00172714 File Offset: 0x00170914
		public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x060044F8 RID: 17656 RVA: 0x0017276C File Offset: 0x0017096C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 161522, XrefRangeEnd = 161528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000D1C RID: 3356
		// (get) Token: 0x060044F9 RID: 17657 RVA: 0x001727B0 File Offset: 0x001709B0
		public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x060044FA RID: 17658 RVA: 0x00172808 File Offset: 0x00170A08
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObObUnique()
		{
			Il2CppClassPointerStore<Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "CHMKCBFOPBI");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObObUnique>.NativeClassPtr);
			Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObObUnique.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObObUnique>.NativeClassPtr, "<>1__state");
			Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObObUnique.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObObUnique>.NativeClassPtr, "<>2__current");
			Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObObUnique.NativeFieldInfoPtr_field_Public_Syncer_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObObUnique>.NativeClassPtr, "<>4__this");
			Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObObUnique.NativeFieldInfoPtr___8__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObObUnique>.NativeClassPtr, "<>8__1");
			Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObObUnique>.NativeClassPtr, 100674470);
			Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObObUnique>.NativeClassPtr, 100674471);
			Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObObUnique>.NativeClassPtr, 100674472);
			Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObObUnique>.NativeClassPtr, 100674473);
			Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObObUnique>.NativeClassPtr, 100674474);
			Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObObUnique>.NativeClassPtr, 100674475);
		}

		// Token: 0x060044FB RID: 17659 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObObUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000D17 RID: 3351
		// (get) Token: 0x060044FC RID: 17660 RVA: 0x001728FC File Offset: 0x00170AFC
		// (set) Token: 0x060044FD RID: 17661 RVA: 0x00172924 File Offset: 0x00170B24
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObObUnique.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObObUnique.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17000D18 RID: 3352
		// (get) Token: 0x060044FE RID: 17662 RVA: 0x00172948 File Offset: 0x00170B48
		// (set) Token: 0x060044FF RID: 17663 RVA: 0x0017297C File Offset: 0x00170B7C
		public unsafe global::Il2CppSystem.Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObObUnique.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObObUnique.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D19 RID: 3353
		// (get) Token: 0x06004500 RID: 17664 RVA: 0x001729A4 File Offset: 0x00170BA4
		// (set) Token: 0x06004501 RID: 17665 RVA: 0x001729D8 File Offset: 0x00170BD8
		public unsafe Syncer field_Public_Syncer_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObObUnique.NativeFieldInfoPtr_field_Public_Syncer_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Syncer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObObUnique.NativeFieldInfoPtr_field_Public_Syncer_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D1A RID: 3354
		// (get) Token: 0x06004502 RID: 17666 RVA: 0x00172A00 File Offset: 0x00170C00
		// (set) Token: 0x06004503 RID: 17667 RVA: 0x00172A34 File Offset: 0x00170C34
		public unsafe Syncer.ObjectNPrivateSealedSySitiUnique __8__1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObObUnique.NativeFieldInfoPtr___8__1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Syncer.ObjectNPrivateSealedSySitiUnique>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSyObObObUnique.NativeFieldInfoPtr___8__1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003877 RID: 14455
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04003878 RID: 14456
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x04003879 RID: 14457
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Syncer_0;

		// Token: 0x0400387A RID: 14458
		private static readonly IntPtr NativeFieldInfoPtr___8__1;

		// Token: 0x0400387B RID: 14459
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x0400387C RID: 14460
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x0400387D RID: 14461
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x0400387E RID: 14462
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x0400387F RID: 14463
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x04003880 RID: 14464
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
	}

	// Token: 0x0200016F RID: 367
	[ObfuscatedName("Syncer/EBCJMNGEBBG")]
	public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSySidiObObUnique : global::Il2CppSystem.Object
	{
		// Token: 0x06004504 RID: 17668 RVA: 0x00172A5C File Offset: 0x00170C5C
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSySidiObObUnique(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSySidiObObUnique>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSySidiObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004505 RID: 17669 RVA: 0x00172ABC File Offset: 0x00170CBC
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSySidiObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004506 RID: 17670 RVA: 0x00172B00 File Offset: 0x00170D00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 161528, XrefRangeEnd = 161557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSySidiObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000D21 RID: 3361
		// (get) Token: 0x06004507 RID: 17671 RVA: 0x00172B50 File Offset: 0x00170D50
		public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSySidiObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x06004508 RID: 17672 RVA: 0x00172BA8 File Offset: 0x00170DA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 161557, XrefRangeEnd = 161563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSySidiObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000D22 RID: 3362
		// (get) Token: 0x06004509 RID: 17673 RVA: 0x00172BEC File Offset: 0x00170DEC
		public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSySidiObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600450A RID: 17674 RVA: 0x00172C44 File Offset: 0x00170E44
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSySidiObObUnique()
		{
			Il2CppClassPointerStore<Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSySidiObObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Syncer>.NativeClassPtr, "EBCJMNGEBBG");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSySidiObObUnique>.NativeClassPtr);
			Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSySidiObObUnique.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSySidiObObUnique>.NativeClassPtr, "<>1__state");
			Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSySidiObObUnique.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSySidiObObUnique>.NativeClassPtr, "<>2__current");
			Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSySidiObObUnique.NativeFieldInfoPtr_field_Public_Syncer_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSySidiObObUnique>.NativeClassPtr, "<>4__this");
			Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSySidiObObUnique.NativeFieldInfoPtr_diff = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSySidiObObUnique>.NativeClassPtr, "diff");
			Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSySidiObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSySidiObObUnique>.NativeClassPtr, 100674476);
			Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSySidiObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSySidiObObUnique>.NativeClassPtr, 100674477);
			Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSySidiObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSySidiObObUnique>.NativeClassPtr, 100674478);
			Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSySidiObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSySidiObObUnique>.NativeClassPtr, 100674479);
			Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSySidiObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSySidiObObUnique>.NativeClassPtr, 100674480);
			Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSySidiObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSySidiObObUnique>.NativeClassPtr, 100674481);
		}

		// Token: 0x0600450B RID: 17675 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSySidiObObUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000D1D RID: 3357
		// (get) Token: 0x0600450C RID: 17676 RVA: 0x00172D38 File Offset: 0x00170F38
		// (set) Token: 0x0600450D RID: 17677 RVA: 0x00172D60 File Offset: 0x00170F60
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSySidiObObUnique.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSySidiObObUnique.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17000D1E RID: 3358
		// (get) Token: 0x0600450E RID: 17678 RVA: 0x00172D84 File Offset: 0x00170F84
		// (set) Token: 0x0600450F RID: 17679 RVA: 0x00172DB8 File Offset: 0x00170FB8
		public unsafe global::Il2CppSystem.Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSySidiObObUnique.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSySidiObObUnique.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D1F RID: 3359
		// (get) Token: 0x06004510 RID: 17680 RVA: 0x00172DE0 File Offset: 0x00170FE0
		// (set) Token: 0x06004511 RID: 17681 RVA: 0x00172E14 File Offset: 0x00171014
		public unsafe Syncer field_Public_Syncer_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSySidiObObUnique.NativeFieldInfoPtr_field_Public_Syncer_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Syncer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSySidiObObUnique.NativeFieldInfoPtr_field_Public_Syncer_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D20 RID: 3360
		// (get) Token: 0x06004512 RID: 17682 RVA: 0x00172E3C File Offset: 0x0017103C
		// (set) Token: 0x06004513 RID: 17683 RVA: 0x00172E64 File Offset: 0x00171064
		public unsafe float diff
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSySidiObObUnique.NativeFieldInfoPtr_diff);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Syncer.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSySidiObObUnique.NativeFieldInfoPtr_diff)) = value;
			}
		}

		// Token: 0x04003881 RID: 14465
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04003882 RID: 14466
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x04003883 RID: 14467
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Syncer_0;

		// Token: 0x04003884 RID: 14468
		private static readonly IntPtr NativeFieldInfoPtr_diff;

		// Token: 0x04003885 RID: 14469
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04003886 RID: 14470
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x04003887 RID: 14471
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x04003888 RID: 14472
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x04003889 RID: 14473
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x0400388A RID: 14474
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
	}
}
