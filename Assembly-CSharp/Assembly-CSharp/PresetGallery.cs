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
using UnityEngine.Events;

// Token: 0x020003A4 RID: 932
public class PresetGallery : MonoBehaviour
{
	// Token: 0x0600A5B3 RID: 42419 RVA: 0x0036CA50 File Offset: 0x0036AC50
	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 390691, RefRangeEnd = 390698, XrefRangeStart = 390685, XrefRangeEnd = 390691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string GetPresetSamplePath()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_GetPresetSamplePath_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x0600A5B4 RID: 42420 RVA: 0x0036CA9C File Offset: 0x0036AC9C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 390698, XrefRangeEnd = 390761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_PDM_0(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_String_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600A5B5 RID: 42421 RVA: 0x0036CAF8 File Offset: 0x0036ACF8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 390761, XrefRangeEnd = 390785, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A5B6 RID: 42422 RVA: 0x0036CB3C File Offset: 0x0036AD3C
	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 390974, RefRangeEnd = 390981, XrefRangeStart = 390785, XrefRangeEnd = 390974, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void LoadPresets()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_LoadPresets_Public_Void_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A5B7 RID: 42423 RVA: 0x0036CB80 File Offset: 0x0036AD80
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 390981, XrefRangeEnd = 390985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A5B8 RID: 42424 RVA: 0x0036CBC4 File Offset: 0x0036ADC4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 390985, XrefRangeEnd = 390992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SelectRowWithName(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_SelectRowWithName_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600A5B9 RID: 42425 RVA: 0x0036CC20 File Offset: 0x0036AE20
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 390992, XrefRangeEnd = 391052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A5BA RID: 42426 RVA: 0x0036CC64 File Offset: 0x0036AE64
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 391052, XrefRangeEnd = 391061, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A5BB RID: 42427 RVA: 0x0036CCA8 File Offset: 0x0036AEA8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 391061, XrefRangeEnd = 391094, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SaveButtonAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_SaveButtonAction_Public_Void_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A5BC RID: 42428 RVA: 0x0036CCEC File Offset: 0x0036AEEC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 391094, XrefRangeEnd = 391099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_PDM_1(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_String_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600A5BD RID: 42429 RVA: 0x0036CD48 File Offset: 0x0036AF48
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 391099, XrefRangeEnd = 391104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x0600A5BE RID: 42430 RVA: 0x0036CDA0 File Offset: 0x0036AFA0
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 391151, RefRangeEnd = 391154, XrefRangeStart = 391104, XrefRangeEnd = 391151, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void PresetNameEdited(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_PresetNameEdited_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600A5BF RID: 42431 RVA: 0x0036CDF4 File Offset: 0x0036AFF4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 391154, XrefRangeEnd = 391178, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A5C0 RID: 42432 RVA: 0x0036CE38 File Offset: 0x0036B038
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 391178, XrefRangeEnd = 391203, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_4()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A5C1 RID: 42433 RVA: 0x0036CE7C File Offset: 0x0036B07C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 391203, XrefRangeEnd = 391213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_5()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A5C2 RID: 42434 RVA: 0x0036CEC0 File Offset: 0x0036B0C0
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 391223, RefRangeEnd = 391225, XrefRangeStart = 391213, XrefRangeEnd = 391223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_6()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A5C3 RID: 42435 RVA: 0x0036CF04 File Offset: 0x0036B104
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 391225, XrefRangeEnd = 391233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_7()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A5C4 RID: 42436 RVA: 0x0036CF48 File Offset: 0x0036B148
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 391295, RefRangeEnd = 391296, XrefRangeStart = 391233, XrefRangeEnd = 391295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ExportSettingsPresetFileAfterSave(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_ExportSettingsPresetFileAfterSave_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600A5C5 RID: 42437 RVA: 0x0036CFA4 File Offset: 0x0036B1A4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 391296, XrefRangeEnd = 391306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_8()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A5C6 RID: 42438 RVA: 0x0036CFE8 File Offset: 0x0036B1E8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 391306, XrefRangeEnd = 391310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ReloadScrollers()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_ReloadScrollers_Public_Void_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A5C7 RID: 42439 RVA: 0x0036D02C File Offset: 0x0036B22C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 391310, XrefRangeEnd = 391312, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Private_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A5C8 RID: 42440 RVA: 0x0036D070 File Offset: 0x0036B270
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ApplyButtonAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_ApplyButtonAction_Public_Void_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A5C9 RID: 42441 RVA: 0x0036D0B4 File Offset: 0x0036B2B4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 391312, XrefRangeEnd = 391318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string GetPresetSampleDirectory()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_GetPresetSampleDirectory_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x0600A5CA RID: 42442 RVA: 0x0036D100 File Offset: 0x0036B300
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 391318, XrefRangeEnd = 391322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_9()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A5CB RID: 42443 RVA: 0x0036D144 File Offset: 0x0036B344
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 391328, RefRangeEnd = 391331, XrefRangeStart = 391322, XrefRangeEnd = 391328, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetControls()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_SetControls_Public_Void_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A5CC RID: 42444 RVA: 0x0036D188 File Offset: 0x0036B388
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 391331, XrefRangeEnd = 391424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_10()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A5CD RID: 42445 RVA: 0x0036D1CC File Offset: 0x0036B3CC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 391424, XrefRangeEnd = 391429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string Method_Public_String_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_String_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x0600A5CE RID: 42446 RVA: 0x0036D218 File Offset: 0x0036B418
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 391429, XrefRangeEnd = 391434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x0600A5CF RID: 42447 RVA: 0x0036D270 File Offset: 0x0036B470
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 391434, XrefRangeEnd = 391440, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string Method_Public_String_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_String_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x0600A5D0 RID: 42448 RVA: 0x0036D2BC File Offset: 0x0036B4BC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 391440, XrefRangeEnd = 391444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_11()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A5D1 RID: 42449 RVA: 0x0036D300 File Offset: 0x0036B500
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 391450, RefRangeEnd = 391452, XrefRangeStart = 391444, XrefRangeEnd = 391450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string Method_Public_String_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_String_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x0600A5D2 RID: 42450 RVA: 0x0036D34C File Offset: 0x0036B54C
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 391458, RefRangeEnd = 391460, XrefRangeStart = 391452, XrefRangeEnd = 391458, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string Method_Public_String_PDM_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_String_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x0600A5D3 RID: 42451 RVA: 0x0036D398 File Offset: 0x0036B598
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 391460, XrefRangeEnd = 391464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_12()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_12, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A5D4 RID: 42452 RVA: 0x0036D3DC File Offset: 0x0036B5DC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 391464, XrefRangeEnd = 391470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_13()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_13, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A5D5 RID: 42453 RVA: 0x0036D420 File Offset: 0x0036B620
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 391470, XrefRangeEnd = 391476, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_14()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_14, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A5D6 RID: 42454 RVA: 0x0036D464 File Offset: 0x0036B664
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 391476, XrefRangeEnd = 391485, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Int32_PDM_0(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600A5D7 RID: 42455 RVA: 0x0036D4B8 File Offset: 0x0036B6B8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 391485, XrefRangeEnd = 391552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A5D8 RID: 42456 RVA: 0x0036D4FC File Offset: 0x0036B6FC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 391552, XrefRangeEnd = 391557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_PDM_2(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_String_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600A5D9 RID: 42457 RVA: 0x0036D558 File Offset: 0x0036B758
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 391557, XrefRangeEnd = 391563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string Method_Public_String_PDM_4()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_String_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x0600A5DA RID: 42458 RVA: 0x0036D5A4 File Offset: 0x0036B7A4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 391563, XrefRangeEnd = 391572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_15()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_15, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A5DB RID: 42459 RVA: 0x0036D5E8 File Offset: 0x0036B7E8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 391572, XrefRangeEnd = 391577, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator ReloadScrollersAfterOneFrame()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_ReloadScrollersAfterOneFrame_Public_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x0600A5DC RID: 42460 RVA: 0x0036D640 File Offset: 0x0036B840
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 391577, XrefRangeEnd = 391583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string Method_Public_String_PDM_5()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_String_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x0600A5DD RID: 42461 RVA: 0x0036D68C File Offset: 0x0036B88C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 391602, RefRangeEnd = 391603, XrefRangeStart = 391583, XrefRangeEnd = 391602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void PresetCategoryControlAction(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_PresetCategoryControlAction_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600A5DE RID: 42462 RVA: 0x0036D6E0 File Offset: 0x0036B8E0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 391603, XrefRangeEnd = 391646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void LoadPreset()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_LoadPreset_Public_Void_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A5DF RID: 42463 RVA: 0x0036D724 File Offset: 0x0036B924
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 391663, RefRangeEnd = 391664, XrefRangeStart = 391646, XrefRangeEnd = 391663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Int32_PDM_1(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600A5E0 RID: 42464 RVA: 0x0036D778 File Offset: 0x0036B978
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 391664, XrefRangeEnd = 391668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_16()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_16, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A5E1 RID: 42465 RVA: 0x0036D7BC File Offset: 0x0036B9BC
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 391674, RefRangeEnd = 391677, XrefRangeStart = 391668, XrefRangeEnd = 391674, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string Method_Public_String_PDM_6()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_String_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x0600A5E2 RID: 42466 RVA: 0x0036D808 File Offset: 0x0036BA08
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 391677, XrefRangeEnd = 391683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string GetPresetDirectory()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_GetPresetDirectory_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x0600A5E3 RID: 42467 RVA: 0x0036D854 File Offset: 0x0036BA54
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 391707, RefRangeEnd = 391708, XrefRangeStart = 391683, XrefRangeEnd = 391707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_17()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_17, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A5E4 RID: 42468 RVA: 0x0036D898 File Offset: 0x0036BA98
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 391885, RefRangeEnd = 391887, XrefRangeStart = 391708, XrefRangeEnd = 391885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_18()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_18, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A5E5 RID: 42469 RVA: 0x0036D8DC File Offset: 0x0036BADC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 391887, XrefRangeEnd = 391912, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_19()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_19, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A5E6 RID: 42470 RVA: 0x0036D920 File Offset: 0x0036BB20
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 391912, XrefRangeEnd = 391919, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_PDM_3(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_String_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600A5E7 RID: 42471 RVA: 0x0036D97C File Offset: 0x0036BB7C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 391919, XrefRangeEnd = 391928, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Int32_PDM_2(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600A5E8 RID: 42472 RVA: 0x0036D9D0 File Offset: 0x0036BBD0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 391928, XrefRangeEnd = 391961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_20()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_20, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A5E9 RID: 42473 RVA: 0x0036DA14 File Offset: 0x0036BC14
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A5EA RID: 42474 RVA: 0x0036DA58 File Offset: 0x0036BC58
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 391961, XrefRangeEnd = 391986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_21()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_21, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A5EB RID: 42475 RVA: 0x0036DA9C File Offset: 0x0036BC9C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 391986, XrefRangeEnd = 391991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_PDM_4(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_String_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600A5EC RID: 42476 RVA: 0x0036DAF8 File Offset: 0x0036BCF8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 391991, XrefRangeEnd = 391997, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_22()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_22, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A5ED RID: 42477 RVA: 0x0036DB3C File Offset: 0x0036BD3C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 391997, XrefRangeEnd = 392003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string Method_Public_String_PDM_7()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_String_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x0600A5EE RID: 42478 RVA: 0x0036DB88 File Offset: 0x0036BD88
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 392003, XrefRangeEnd = 392076, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_23()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_23, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A5EF RID: 42479 RVA: 0x0036DBCC File Offset: 0x0036BDCC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 392076, XrefRangeEnd = 392082, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string Method_Public_String_PDM_8()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_String_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x0600A5F0 RID: 42480 RVA: 0x0036DC18 File Offset: 0x0036BE18
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A5F1 RID: 42481 RVA: 0x0036DC5C File Offset: 0x0036BE5C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 392082, XrefRangeEnd = 392114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_24()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_24, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A5F2 RID: 42482 RVA: 0x0036DCA0 File Offset: 0x0036BEA0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 392114, XrefRangeEnd = 392177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_PDM_5(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_String_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600A5F3 RID: 42483 RVA: 0x0036DCFC File Offset: 0x0036BEFC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 392177, XrefRangeEnd = 392204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Private_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A5F4 RID: 42484 RVA: 0x0036DD40 File Offset: 0x0036BF40
	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 392221, RefRangeEnd = 392229, XrefRangeStart = 392204, XrefRangeEnd = 392221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool Method_Private_Boolean_String_PDM_0(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Private_Boolean_String_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600A5F5 RID: 42485 RVA: 0x0036DDA8 File Offset: 0x0036BFA8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 392229, XrefRangeEnd = 392292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_PDM_6(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_String_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600A5F6 RID: 42486 RVA: 0x0036DE04 File Offset: 0x0036C004
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 392292, XrefRangeEnd = 392296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_25()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_25, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A5F7 RID: 42487 RVA: 0x0036DE48 File Offset: 0x0036C048
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 392343, RefRangeEnd = 392344, XrefRangeStart = 392296, XrefRangeEnd = 392343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Int32_PDM_3(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600A5F8 RID: 42488 RVA: 0x0036DE9C File Offset: 0x0036C09C
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 392368, RefRangeEnd = 392370, XrefRangeStart = 392344, XrefRangeEnd = 392368, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ExportSettingsSaveFile()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_ExportSettingsSaveFile_Public_Void_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A5F9 RID: 42489 RVA: 0x0036DEE0 File Offset: 0x0036C0E0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 392370, XrefRangeEnd = 392376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string Method_Public_String_PDM_9()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_String_PDM_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x0600A5FA RID: 42490 RVA: 0x0036DF2C File Offset: 0x0036C12C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 392376, XrefRangeEnd = 392383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_PDM_7(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_String_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600A5FB RID: 42491 RVA: 0x0036DF88 File Offset: 0x0036C188
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 392383, XrefRangeEnd = 392388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x0600A5FC RID: 42492 RVA: 0x0036DFE0 File Offset: 0x0036C1E0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 392388, XrefRangeEnd = 392394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string Method_Public_String_PDM_10()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_String_PDM_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x0600A5FD RID: 42493 RVA: 0x0036E02C File Offset: 0x0036C22C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_PDM_8(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_String_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600A5FE RID: 42494 RVA: 0x0036E088 File Offset: 0x0036C288
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 392394, XrefRangeEnd = 392425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_26()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_26, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A5FF RID: 42495 RVA: 0x0036E0CC File Offset: 0x0036C2CC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 392425, XrefRangeEnd = 392488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_PDM_9(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_String_PDM_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600A600 RID: 42496 RVA: 0x0036E128 File Offset: 0x0036C328
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 392488, XrefRangeEnd = 392492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_27()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_27, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A601 RID: 42497 RVA: 0x0036E16C File Offset: 0x0036C36C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 392492, XrefRangeEnd = 392498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string Method_Public_String_PDM_11()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_String_PDM_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x0600A602 RID: 42498 RVA: 0x0036E1B8 File Offset: 0x0036C3B8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 392498, XrefRangeEnd = 392523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void RevertButtonAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_RevertButtonAction_Public_Void_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A603 RID: 42499 RVA: 0x0036E1FC File Offset: 0x0036C3FC
	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 392529, RefRangeEnd = 392534, XrefRangeStart = 392523, XrefRangeEnd = 392529, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string Method_Public_String_PDM_12()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_String_PDM_12, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x0600A604 RID: 42500 RVA: 0x0036E248 File Offset: 0x0036C448
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 392534, XrefRangeEnd = 392540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetSaveIndex(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_GetSaveIndex_Public_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600A605 RID: 42501 RVA: 0x0036E2B0 File Offset: 0x0036C4B0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_28()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_28, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A606 RID: 42502 RVA: 0x0036E2F4 File Offset: 0x0036C4F4
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 392557, RefRangeEnd = 392558, XrefRangeStart = 392540, XrefRangeEnd = 392557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Int32_PDM_4(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600A607 RID: 42503 RVA: 0x0036E348 File Offset: 0x0036C548
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 392558, XrefRangeEnd = 392564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string Method_Public_String_PDM_13()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_String_PDM_13, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x0600A608 RID: 42504 RVA: 0x0036E394 File Offset: 0x0036C594
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 392564, XrefRangeEnd = 392589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Start()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A609 RID: 42505 RVA: 0x0036E3D8 File Offset: 0x0036C5D8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 392589, XrefRangeEnd = 392648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Private_Void_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A60A RID: 42506 RVA: 0x0036E41C File Offset: 0x0036C61C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 392648, XrefRangeEnd = 392654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string Method_Public_String_PDM_14()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_String_PDM_14, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x0600A60B RID: 42507 RVA: 0x0036E468 File Offset: 0x0036C668
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A60C RID: 42508 RVA: 0x0036E4AC File Offset: 0x0036C6AC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 392654, XrefRangeEnd = 392713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Private_Void_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A60D RID: 42509 RVA: 0x0036E4F0 File Offset: 0x0036C6F0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 392713, XrefRangeEnd = 392718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_PDM_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x0600A60E RID: 42510 RVA: 0x0036E548 File Offset: 0x0036C748
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 392718, XrefRangeEnd = 392756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe PresetGallery()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr__ctor_Public_Void_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A60F RID: 42511 RVA: 0x0036E594 File Offset: 0x0036C794
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 392933, RefRangeEnd = 392936, XrefRangeStart = 392756, XrefRangeEnd = 392933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_29()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_29, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A610 RID: 42512 RVA: 0x0036E5D8 File Offset: 0x0036C7D8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 392936, XrefRangeEnd = 392945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_30()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_30, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A611 RID: 42513 RVA: 0x0036E61C File Offset: 0x0036C81C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 393005, RefRangeEnd = 393006, XrefRangeStart = 392945, XrefRangeEnd = 393005, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_31()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_31, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A612 RID: 42514 RVA: 0x0036E660 File Offset: 0x0036C860
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393006, XrefRangeEnd = 393011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string Method_Public_String_PDM_15()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_String_PDM_15, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x0600A613 RID: 42515 RVA: 0x0036E6AC File Offset: 0x0036C8AC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393011, XrefRangeEnd = 393104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DeleteButtonAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_DeleteButtonAction_Public_Void_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A614 RID: 42516 RVA: 0x0036E6F0 File Offset: 0x0036C8F0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393104, XrefRangeEnd = 393109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_PDM_4()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x0600A615 RID: 42517 RVA: 0x0036E748 File Offset: 0x0036C948
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393109, XrefRangeEnd = 393133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_32()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_32, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A616 RID: 42518 RVA: 0x0036E78C File Offset: 0x0036C98C
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 393139, RefRangeEnd = 393141, XrefRangeStart = 393133, XrefRangeEnd = 393139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string Method_Public_String_PDM_16()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_String_PDM_16, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x0600A617 RID: 42519 RVA: 0x0036E7D8 File Offset: 0x0036C9D8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_33()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_33, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A618 RID: 42520 RVA: 0x0036E81C File Offset: 0x0036CA1C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393141, XrefRangeEnd = 393234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_34()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_34, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A619 RID: 42521 RVA: 0x0036E860 File Offset: 0x0036CA60
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393234, XrefRangeEnd = 393251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Int32_PDM_5(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600A61A RID: 42522 RVA: 0x0036E8B4 File Offset: 0x0036CAB4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393251, XrefRangeEnd = 393255, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_35()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_35, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A61B RID: 42523 RVA: 0x0036E8F8 File Offset: 0x0036CAF8
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 393261, RefRangeEnd = 393263, XrefRangeStart = 393255, XrefRangeEnd = 393261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string Method_Public_String_PDM_17()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_String_PDM_17, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x0600A61C RID: 42524 RVA: 0x0036E944 File Offset: 0x0036CB44
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393263, XrefRangeEnd = 393288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_36()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_36, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A61D RID: 42525 RVA: 0x0036E988 File Offset: 0x0036CB88
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393288, XrefRangeEnd = 393294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_37()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_37, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A61E RID: 42526 RVA: 0x0036E9CC File Offset: 0x0036CBCC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CloseButtonAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_CloseButtonAction_Public_Void_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A61F RID: 42527 RVA: 0x0036EA10 File Offset: 0x0036CC10
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_38()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_38, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A620 RID: 42528 RVA: 0x0036EA54 File Offset: 0x0036CC54
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393294, XrefRangeEnd = 393303, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ImportButtonAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_ImportButtonAction_Public_Void_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A621 RID: 42529 RVA: 0x0036EA98 File Offset: 0x0036CC98
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 393320, RefRangeEnd = 393323, XrefRangeStart = 393303, XrefRangeEnd = 393320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void PresetScrollerRowSelected(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_PresetScrollerRowSelected_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600A622 RID: 42530 RVA: 0x0036EAEC File Offset: 0x0036CCEC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393323, XrefRangeEnd = 393332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_39()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_39, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A623 RID: 42531 RVA: 0x0036EB30 File Offset: 0x0036CD30
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393332, XrefRangeEnd = 393338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_40()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_40, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A624 RID: 42532 RVA: 0x0036EB74 File Offset: 0x0036CD74
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 393398, RefRangeEnd = 393400, XrefRangeStart = 393338, XrefRangeEnd = 393398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ApplySave()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_ApplySave_Public_Void_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A625 RID: 42533 RVA: 0x0036EBB8 File Offset: 0x0036CDB8
	[CallerCount(11)]
	[CachedScanResults(RefRangeStart = 393406, RefRangeEnd = 393417, XrefRangeStart = 393400, XrefRangeEnd = 393406, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string GetPresetPath()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_GetPresetPath_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x0600A626 RID: 42534 RVA: 0x0036EC04 File Offset: 0x0036CE04
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393417, XrefRangeEnd = 393434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Int32_PDM_6(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600A627 RID: 42535 RVA: 0x0036EC58 File Offset: 0x0036CE58
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393434, XrefRangeEnd = 393447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_4()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Private_Void_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A628 RID: 42536 RVA: 0x0036EC9C File Offset: 0x0036CE9C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393447, XrefRangeEnd = 393464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Int32_PDM_7(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600A629 RID: 42537 RVA: 0x0036ECF0 File Offset: 0x0036CEF0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393464, XrefRangeEnd = 393472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ExportButtonAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_ExportButtonAction_Public_Void_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A62A RID: 42538 RVA: 0x0036ED34 File Offset: 0x0036CF34
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 393477, RefRangeEnd = 393478, XrefRangeStart = 393472, XrefRangeEnd = 393477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DeletePreset(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_DeletePreset_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600A62B RID: 42539 RVA: 0x0036ED90 File Offset: 0x0036CF90
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393478, XrefRangeEnd = 393488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CreateScrollerControllers()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_CreateScrollerControllers_Public_Void_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A62C RID: 42540 RVA: 0x0036EDD4 File Offset: 0x0036CFD4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_5()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Private_Void_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A62D RID: 42541 RVA: 0x0036EE18 File Offset: 0x0036D018
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 393492, RefRangeEnd = 393495, XrefRangeStart = 393488, XrefRangeEnd = 393492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool Method_Private_Boolean_String_0(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Private_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600A62E RID: 42542 RVA: 0x0036EE80 File Offset: 0x0036D080
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393495, XrefRangeEnd = 393520, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_41()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_41, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A62F RID: 42543 RVA: 0x0036EEC4 File Offset: 0x0036D0C4
	// Note: this type is marked as 'beforefieldinit'.
	static PresetGallery()
	{
		Il2CppClassPointerStore<PresetGallery>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "PresetGallery");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr);
		PresetGallery.NativeFieldInfoPtr_settingsSaveList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, "settingsSaveList");
		PresetGallery.NativeFieldInfoPtr_settingsSaveFiles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, "settingsSaveFiles");
		PresetGallery.NativeFieldInfoPtr_SaveScrollerPanel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, "SaveScrollerPanel");
		PresetGallery.NativeFieldInfoPtr_SettingsSaveScroller = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, "SettingsSaveScroller");
		PresetGallery.NativeFieldInfoPtr_SettingsSaveScrollbar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, "SettingsSaveScrollbar");
		PresetGallery.NativeFieldInfoPtr_SaveButtonPanel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, "SaveButtonPanel");
		PresetGallery.NativeFieldInfoPtr_ExportButtonPanel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, "ExportButtonPanel");
		PresetGallery.NativeFieldInfoPtr_DeleteButtonPanel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, "DeleteButtonPanel");
		PresetGallery.NativeFieldInfoPtr_ImportButtonPanel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, "ImportButtonPanel");
		PresetGallery.NativeFieldInfoPtr_RevertButtonPanel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, "RevertButtonPanel");
		PresetGallery.NativeFieldInfoPtr_SettingsSaveScrollerController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, "SettingsSaveScrollerController");
		PresetGallery.NativeFieldInfoPtr_selectedSettingsSaveIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, "selectedSettingsSaveIndex");
		PresetGallery.NativeFieldInfoPtr_CurrentSave = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, "CurrentSave");
		PresetGallery.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, "CGIEFKDONAK");
		PresetGallery.NativeFieldInfoPtr_field_Private_SeeMusicSettingsSave_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, "IBNDMFIBEIK");
		PresetGallery.NativeFieldInfoPtr_PresetCategoryControl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, "PresetCategoryControl");
		PresetGallery.NativeFieldInfoPtr_SeeMusicCellViewPreFab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, "SeeMusicCellViewPreFab");
		PresetGallery.NativeFieldInfoPtr_SceneSingleton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, "SceneSingleton");
		PresetGallery.NativeFieldInfoPtr_UIManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, "UIManager");
		PresetGallery.NativeFieldInfoPtr_MIDIControl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, "MIDIControl");
		PresetGallery.NativeFieldInfoPtr_Preferences = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, "Preferences");
		PresetGallery.NativeFieldInfoPtr_KeyboardAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, "KeyboardAnimation");
		PresetGallery.NativeFieldInfoPtr_NotePresetVariables = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, "NotePresetVariables");
		PresetGallery.NativeFieldInfoPtr_ParticlePresetVariables = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, "ParticlePresetVariables");
		PresetGallery.NativeFieldInfoPtr_SaberPresetVariables = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, "SaberPresetVariables");
		PresetGallery.NativeFieldInfoPtr_field_Private_String_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, "FGNPOCDBMFA");
		PresetGallery.NativeFieldInfoPtr_field_Private_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, "NGFLILJKNFM");
		PresetGallery.NativeMethodInfoPtr_GetPresetSamplePath_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689288);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_String_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689289);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689290);
		PresetGallery.NativeMethodInfoPtr_LoadPresets_Public_Void_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689291);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689292);
		PresetGallery.NativeMethodInfoPtr_SelectRowWithName_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689293);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689294);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689295);
		PresetGallery.NativeMethodInfoPtr_SaveButtonAction_Public_Void_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689296);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_String_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689297);
		PresetGallery.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689298);
		PresetGallery.NativeMethodInfoPtr_PresetNameEdited_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689299);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689300);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689301);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689302);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689303);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689304);
		PresetGallery.NativeMethodInfoPtr_ExportSettingsPresetFileAfterSave_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689305);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689306);
		PresetGallery.NativeMethodInfoPtr_ReloadScrollers_Public_Void_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689307);
		PresetGallery.NativeMethodInfoPtr_Method_Private_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689308);
		PresetGallery.NativeMethodInfoPtr_ApplyButtonAction_Public_Void_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689309);
		PresetGallery.NativeMethodInfoPtr_GetPresetSampleDirectory_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689310);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689311);
		PresetGallery.NativeMethodInfoPtr_SetControls_Public_Void_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689312);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689313);
		PresetGallery.NativeMethodInfoPtr_Method_Public_String_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689314);
		PresetGallery.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689315);
		PresetGallery.NativeMethodInfoPtr_Method_Public_String_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689316);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689317);
		PresetGallery.NativeMethodInfoPtr_Method_Public_String_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689318);
		PresetGallery.NativeMethodInfoPtr_Method_Public_String_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689319);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689320);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689321);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_14 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689322);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689323);
		PresetGallery.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689324);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_String_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689325);
		PresetGallery.NativeMethodInfoPtr_Method_Public_String_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689326);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_15 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689327);
		PresetGallery.NativeMethodInfoPtr_ReloadScrollersAfterOneFrame_Public_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689328);
		PresetGallery.NativeMethodInfoPtr_Method_Public_String_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689329);
		PresetGallery.NativeMethodInfoPtr_PresetCategoryControlAction_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689330);
		PresetGallery.NativeMethodInfoPtr_LoadPreset_Public_Void_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689331);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689332);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_16 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689333);
		PresetGallery.NativeMethodInfoPtr_Method_Public_String_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689334);
		PresetGallery.NativeMethodInfoPtr_GetPresetDirectory_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689335);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_17 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689336);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_18 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689337);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_19 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689338);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_String_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689339);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689340);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_20 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689341);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689342);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_21 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689343);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_String_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689344);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_22 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689345);
		PresetGallery.NativeMethodInfoPtr_Method_Public_String_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689346);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_23 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689347);
		PresetGallery.NativeMethodInfoPtr_Method_Public_String_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689348);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689349);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_24 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689350);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_String_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689351);
		PresetGallery.NativeMethodInfoPtr_Method_Private_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689352);
		PresetGallery.NativeMethodInfoPtr_Method_Private_Boolean_String_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689353);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_String_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689354);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_25 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689355);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689356);
		PresetGallery.NativeMethodInfoPtr_ExportSettingsSaveFile_Public_Void_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689357);
		PresetGallery.NativeMethodInfoPtr_Method_Public_String_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689358);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_String_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689359);
		PresetGallery.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689360);
		PresetGallery.NativeMethodInfoPtr_Method_Public_String_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689361);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_String_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689362);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_26 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689363);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_String_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689364);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_27 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689365);
		PresetGallery.NativeMethodInfoPtr_Method_Public_String_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689366);
		PresetGallery.NativeMethodInfoPtr_RevertButtonAction_Public_Void_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689367);
		PresetGallery.NativeMethodInfoPtr_Method_Public_String_PDM_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689368);
		PresetGallery.NativeMethodInfoPtr_GetSaveIndex_Public_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689369);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_28 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689370);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689371);
		PresetGallery.NativeMethodInfoPtr_Method_Public_String_PDM_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689372);
		PresetGallery.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689373);
		PresetGallery.NativeMethodInfoPtr_Method_Private_Void_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689374);
		PresetGallery.NativeMethodInfoPtr_Method_Public_String_PDM_14 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689375);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689376);
		PresetGallery.NativeMethodInfoPtr_Method_Private_Void_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689377);
		PresetGallery.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689378);
		PresetGallery.NativeMethodInfoPtr__ctor_Public_Void_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689379);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_29 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689380);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_30 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689381);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_31 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689382);
		PresetGallery.NativeMethodInfoPtr_Method_Public_String_PDM_15 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689383);
		PresetGallery.NativeMethodInfoPtr_DeleteButtonAction_Public_Void_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689384);
		PresetGallery.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689385);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_32 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689386);
		PresetGallery.NativeMethodInfoPtr_Method_Public_String_PDM_16 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689387);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_33 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689388);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_34 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689389);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689390);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_35 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689391);
		PresetGallery.NativeMethodInfoPtr_Method_Public_String_PDM_17 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689392);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_36 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689393);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_37 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689394);
		PresetGallery.NativeMethodInfoPtr_CloseButtonAction_Public_Void_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689395);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_38 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689396);
		PresetGallery.NativeMethodInfoPtr_ImportButtonAction_Public_Void_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689397);
		PresetGallery.NativeMethodInfoPtr_PresetScrollerRowSelected_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689398);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_39 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689399);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_40 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689400);
		PresetGallery.NativeMethodInfoPtr_ApplySave_Public_Void_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689401);
		PresetGallery.NativeMethodInfoPtr_GetPresetPath_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689402);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689403);
		PresetGallery.NativeMethodInfoPtr_Method_Private_Void_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689404);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689405);
		PresetGallery.NativeMethodInfoPtr_ExportButtonAction_Public_Void_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689406);
		PresetGallery.NativeMethodInfoPtr_DeletePreset_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689407);
		PresetGallery.NativeMethodInfoPtr_CreateScrollerControllers_Public_Void_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689408);
		PresetGallery.NativeMethodInfoPtr_Method_Private_Void_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689409);
		PresetGallery.NativeMethodInfoPtr_Method_Private_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689410);
		PresetGallery.NativeMethodInfoPtr_Method_Public_Void_PDM_41 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, 100689411);
	}

	// Token: 0x0600A630 RID: 42544 RVA: 0x000057FC File Offset: 0x000039FC
	public PresetGallery(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17002079 RID: 8313
	// (get) Token: 0x0600A631 RID: 42545 RVA: 0x0036FAC0 File Offset: 0x0036DCC0
	// (set) Token: 0x0600A632 RID: 42546 RVA: 0x0036FAF4 File Offset: 0x0036DCF4
	public unsafe List<ObjectPublicStDJDFStFBCoGGStInIIUnique> settingsSaveList
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_settingsSaveList);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ObjectPublicStDJDFStFBCoGGStInIIUnique>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_settingsSaveList), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700207A RID: 8314
	// (get) Token: 0x0600A633 RID: 42547 RVA: 0x0036FB1C File Offset: 0x0036DD1C
	// (set) Token: 0x0600A634 RID: 42548 RVA: 0x0036FB50 File Offset: 0x0036DD50
	public unsafe List<string> settingsSaveFiles
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_settingsSaveFiles);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_settingsSaveFiles), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700207B RID: 8315
	// (get) Token: 0x0600A635 RID: 42549 RVA: 0x0036FB78 File Offset: 0x0036DD78
	// (set) Token: 0x0600A636 RID: 42550 RVA: 0x0036FBAC File Offset: 0x0036DDAC
	public unsafe GameObject SaveScrollerPanel
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_SaveScrollerPanel);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_SaveScrollerPanel), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700207C RID: 8316
	// (get) Token: 0x0600A637 RID: 42551 RVA: 0x0036FBD4 File Offset: 0x0036DDD4
	// (set) Token: 0x0600A638 RID: 42552 RVA: 0x0036FC08 File Offset: 0x0036DE08
	public unsafe GameObject SettingsSaveScroller
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_SettingsSaveScroller);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_SettingsSaveScroller), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700207D RID: 8317
	// (get) Token: 0x0600A639 RID: 42553 RVA: 0x0036FC30 File Offset: 0x0036DE30
	// (set) Token: 0x0600A63A RID: 42554 RVA: 0x0036FC64 File Offset: 0x0036DE64
	public unsafe GameObject SettingsSaveScrollbar
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_SettingsSaveScrollbar);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_SettingsSaveScrollbar), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700207E RID: 8318
	// (get) Token: 0x0600A63B RID: 42555 RVA: 0x0036FC8C File Offset: 0x0036DE8C
	// (set) Token: 0x0600A63C RID: 42556 RVA: 0x0036FCC0 File Offset: 0x0036DEC0
	public unsafe GameObject SaveButtonPanel
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_SaveButtonPanel);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_SaveButtonPanel), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700207F RID: 8319
	// (get) Token: 0x0600A63D RID: 42557 RVA: 0x0036FCE8 File Offset: 0x0036DEE8
	// (set) Token: 0x0600A63E RID: 42558 RVA: 0x0036FD1C File Offset: 0x0036DF1C
	public unsafe GameObject ExportButtonPanel
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_ExportButtonPanel);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_ExportButtonPanel), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17002080 RID: 8320
	// (get) Token: 0x0600A63F RID: 42559 RVA: 0x0036FD44 File Offset: 0x0036DF44
	// (set) Token: 0x0600A640 RID: 42560 RVA: 0x0036FD78 File Offset: 0x0036DF78
	public unsafe GameObject DeleteButtonPanel
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_DeleteButtonPanel);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_DeleteButtonPanel), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17002081 RID: 8321
	// (get) Token: 0x0600A641 RID: 42561 RVA: 0x0036FDA0 File Offset: 0x0036DFA0
	// (set) Token: 0x0600A642 RID: 42562 RVA: 0x0036FDD4 File Offset: 0x0036DFD4
	public unsafe GameObject ImportButtonPanel
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_ImportButtonPanel);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_ImportButtonPanel), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17002082 RID: 8322
	// (get) Token: 0x0600A643 RID: 42563 RVA: 0x0036FDFC File Offset: 0x0036DFFC
	// (set) Token: 0x0600A644 RID: 42564 RVA: 0x0036FE30 File Offset: 0x0036E030
	public unsafe GameObject RevertButtonPanel
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_RevertButtonPanel);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_RevertButtonPanel), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17002083 RID: 8323
	// (get) Token: 0x0600A645 RID: 42565 RVA: 0x0036FE58 File Offset: 0x0036E058
	// (set) Token: 0x0600A646 RID: 42566 RVA: 0x0036FE8C File Offset: 0x0036E08C
	public unsafe SeeMusicScrollerController SettingsSaveScrollerController
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_SettingsSaveScrollerController);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<SeeMusicScrollerController>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_SettingsSaveScrollerController), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17002084 RID: 8324
	// (get) Token: 0x0600A647 RID: 42567 RVA: 0x0036FEB4 File Offset: 0x0036E0B4
	// (set) Token: 0x0600A648 RID: 42568 RVA: 0x0036FEDC File Offset: 0x0036E0DC
	public unsafe int selectedSettingsSaveIndex
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_selectedSettingsSaveIndex);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_selectedSettingsSaveIndex)) = value;
		}
	}

	// Token: 0x17002085 RID: 8325
	// (get) Token: 0x0600A649 RID: 42569 RVA: 0x0036FF00 File Offset: 0x0036E100
	// (set) Token: 0x0600A64A RID: 42570 RVA: 0x0036FF34 File Offset: 0x0036E134
	public unsafe SeeMusicSettingsSave CurrentSave
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_CurrentSave);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<SeeMusicSettingsSave>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_CurrentSave), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17002086 RID: 8326
	// (get) Token: 0x0600A64B RID: 42571 RVA: 0x0036FF5C File Offset: 0x0036E15C
	// (set) Token: 0x0600A64C RID: 42572 RVA: 0x0036FF85 File Offset: 0x0036E185
	public unsafe string field_Private_String_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_field_Private_String_0);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x17002087 RID: 8327
	// (get) Token: 0x0600A64D RID: 42573 RVA: 0x0036FFAC File Offset: 0x0036E1AC
	// (set) Token: 0x0600A64E RID: 42574 RVA: 0x0036FFE0 File Offset: 0x0036E1E0
	public unsafe SeeMusicSettingsSave field_Private_SeeMusicSettingsSave_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_field_Private_SeeMusicSettingsSave_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<SeeMusicSettingsSave>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_field_Private_SeeMusicSettingsSave_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17002088 RID: 8328
	// (get) Token: 0x0600A64F RID: 42575 RVA: 0x00370008 File Offset: 0x0036E208
	// (set) Token: 0x0600A650 RID: 42576 RVA: 0x0037003C File Offset: 0x0036E23C
	public unsafe SegmentedControl PresetCategoryControl
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_PresetCategoryControl);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<SegmentedControl>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_PresetCategoryControl), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17002089 RID: 8329
	// (get) Token: 0x0600A651 RID: 42577 RVA: 0x00370064 File Offset: 0x0036E264
	// (set) Token: 0x0600A652 RID: 42578 RVA: 0x00370098 File Offset: 0x0036E298
	public unsafe SeeMusicCellView SeeMusicCellViewPreFab
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_SeeMusicCellViewPreFab);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<SeeMusicCellView>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_SeeMusicCellViewPreFab), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700208A RID: 8330
	// (get) Token: 0x0600A653 RID: 42579 RVA: 0x003700C0 File Offset: 0x0036E2C0
	// (set) Token: 0x0600A654 RID: 42580 RVA: 0x003700F4 File Offset: 0x0036E2F4
	public unsafe SceneSingleton SceneSingleton
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_SceneSingleton);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneSingleton>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_SceneSingleton), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700208B RID: 8331
	// (get) Token: 0x0600A655 RID: 42581 RVA: 0x0037011C File Offset: 0x0036E31C
	// (set) Token: 0x0600A656 RID: 42582 RVA: 0x00370150 File Offset: 0x0036E350
	public unsafe UIManager UIManager
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_UIManager);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<UIManager>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_UIManager), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700208C RID: 8332
	// (get) Token: 0x0600A657 RID: 42583 RVA: 0x00370178 File Offset: 0x0036E378
	// (set) Token: 0x0600A658 RID: 42584 RVA: 0x003701AC File Offset: 0x0036E3AC
	public unsafe MIDIControl MIDIControl
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_MIDIControl);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MIDIControl>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_MIDIControl), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700208D RID: 8333
	// (get) Token: 0x0600A659 RID: 42585 RVA: 0x003701D4 File Offset: 0x0036E3D4
	// (set) Token: 0x0600A65A RID: 42586 RVA: 0x00370208 File Offset: 0x0036E408
	public unsafe Preferences Preferences
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_Preferences);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Preferences>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_Preferences), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700208E RID: 8334
	// (get) Token: 0x0600A65B RID: 42587 RVA: 0x00370230 File Offset: 0x0036E430
	// (set) Token: 0x0600A65C RID: 42588 RVA: 0x00370264 File Offset: 0x0036E464
	public unsafe KeyboardAnimation KeyboardAnimation
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_KeyboardAnimation);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<KeyboardAnimation>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_KeyboardAnimation), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700208F RID: 8335
	// (get) Token: 0x0600A65D RID: 42589 RVA: 0x0037028C File Offset: 0x0036E48C
	// (set) Token: 0x0600A65E RID: 42590 RVA: 0x003702C0 File Offset: 0x0036E4C0
	public unsafe Il2CppStringArray NotePresetVariables
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_NotePresetVariables);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_NotePresetVariables), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17002090 RID: 8336
	// (get) Token: 0x0600A65F RID: 42591 RVA: 0x003702E8 File Offset: 0x0036E4E8
	// (set) Token: 0x0600A660 RID: 42592 RVA: 0x0037031C File Offset: 0x0036E51C
	public unsafe Il2CppStringArray ParticlePresetVariables
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_ParticlePresetVariables);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_ParticlePresetVariables), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17002091 RID: 8337
	// (get) Token: 0x0600A661 RID: 42593 RVA: 0x00370344 File Offset: 0x0036E544
	// (set) Token: 0x0600A662 RID: 42594 RVA: 0x00370378 File Offset: 0x0036E578
	public unsafe Il2CppStringArray SaberPresetVariables
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_SaberPresetVariables);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_SaberPresetVariables), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17002092 RID: 8338
	// (get) Token: 0x0600A663 RID: 42595 RVA: 0x003703A0 File Offset: 0x0036E5A0
	// (set) Token: 0x0600A664 RID: 42596 RVA: 0x003703C9 File Offset: 0x0036E5C9
	public unsafe string field_Private_String_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_field_Private_String_1);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_field_Private_String_1), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x17002093 RID: 8339
	// (get) Token: 0x0600A665 RID: 42597 RVA: 0x003703F0 File Offset: 0x0036E5F0
	// (set) Token: 0x0600A666 RID: 42598 RVA: 0x00370418 File Offset: 0x0036E618
	public unsafe float field_Private_Single_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_field_Private_Single_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.NativeFieldInfoPtr_field_Private_Single_0)) = value;
		}
	}

	// Token: 0x040085DD RID: 34269
	private static readonly IntPtr NativeFieldInfoPtr_settingsSaveList;

	// Token: 0x040085DE RID: 34270
	private static readonly IntPtr NativeFieldInfoPtr_settingsSaveFiles;

	// Token: 0x040085DF RID: 34271
	private static readonly IntPtr NativeFieldInfoPtr_SaveScrollerPanel;

	// Token: 0x040085E0 RID: 34272
	private static readonly IntPtr NativeFieldInfoPtr_SettingsSaveScroller;

	// Token: 0x040085E1 RID: 34273
	private static readonly IntPtr NativeFieldInfoPtr_SettingsSaveScrollbar;

	// Token: 0x040085E2 RID: 34274
	private static readonly IntPtr NativeFieldInfoPtr_SaveButtonPanel;

	// Token: 0x040085E3 RID: 34275
	private static readonly IntPtr NativeFieldInfoPtr_ExportButtonPanel;

	// Token: 0x040085E4 RID: 34276
	private static readonly IntPtr NativeFieldInfoPtr_DeleteButtonPanel;

	// Token: 0x040085E5 RID: 34277
	private static readonly IntPtr NativeFieldInfoPtr_ImportButtonPanel;

	// Token: 0x040085E6 RID: 34278
	private static readonly IntPtr NativeFieldInfoPtr_RevertButtonPanel;

	// Token: 0x040085E7 RID: 34279
	private static readonly IntPtr NativeFieldInfoPtr_SettingsSaveScrollerController;

	// Token: 0x040085E8 RID: 34280
	private static readonly IntPtr NativeFieldInfoPtr_selectedSettingsSaveIndex;

	// Token: 0x040085E9 RID: 34281
	private static readonly IntPtr NativeFieldInfoPtr_CurrentSave;

	// Token: 0x040085EA RID: 34282
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

	// Token: 0x040085EB RID: 34283
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_SeeMusicSettingsSave_0;

	// Token: 0x040085EC RID: 34284
	private static readonly IntPtr NativeFieldInfoPtr_PresetCategoryControl;

	// Token: 0x040085ED RID: 34285
	private static readonly IntPtr NativeFieldInfoPtr_SeeMusicCellViewPreFab;

	// Token: 0x040085EE RID: 34286
	private static readonly IntPtr NativeFieldInfoPtr_SceneSingleton;

	// Token: 0x040085EF RID: 34287
	private static readonly IntPtr NativeFieldInfoPtr_UIManager;

	// Token: 0x040085F0 RID: 34288
	private static readonly IntPtr NativeFieldInfoPtr_MIDIControl;

	// Token: 0x040085F1 RID: 34289
	private static readonly IntPtr NativeFieldInfoPtr_Preferences;

	// Token: 0x040085F2 RID: 34290
	private static readonly IntPtr NativeFieldInfoPtr_KeyboardAnimation;

	// Token: 0x040085F3 RID: 34291
	private static readonly IntPtr NativeFieldInfoPtr_NotePresetVariables;

	// Token: 0x040085F4 RID: 34292
	private static readonly IntPtr NativeFieldInfoPtr_ParticlePresetVariables;

	// Token: 0x040085F5 RID: 34293
	private static readonly IntPtr NativeFieldInfoPtr_SaberPresetVariables;

	// Token: 0x040085F6 RID: 34294
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_1;

	// Token: 0x040085F7 RID: 34295
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_0;

	// Token: 0x040085F8 RID: 34296
	private static readonly IntPtr NativeMethodInfoPtr_GetPresetSamplePath_Public_String_0;

	// Token: 0x040085F9 RID: 34297
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_PDM_0;

	// Token: 0x040085FA RID: 34298
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_0;

	// Token: 0x040085FB RID: 34299
	private static readonly IntPtr NativeMethodInfoPtr_LoadPresets_Public_Void_4;

	// Token: 0x040085FC RID: 34300
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_0;

	// Token: 0x040085FD RID: 34301
	private static readonly IntPtr NativeMethodInfoPtr_SelectRowWithName_Public_Void_String_0;

	// Token: 0x040085FE RID: 34302
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_1;

	// Token: 0x040085FF RID: 34303
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_2;

	// Token: 0x04008600 RID: 34304
	private static readonly IntPtr NativeMethodInfoPtr_SaveButtonAction_Public_Void_4;

	// Token: 0x04008601 RID: 34305
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_PDM_1;

	// Token: 0x04008602 RID: 34306
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_0;

	// Token: 0x04008603 RID: 34307
	private static readonly IntPtr NativeMethodInfoPtr_PresetNameEdited_Public_Void_Int32_0;

	// Token: 0x04008604 RID: 34308
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_3;

	// Token: 0x04008605 RID: 34309
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_4;

	// Token: 0x04008606 RID: 34310
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_5;

	// Token: 0x04008607 RID: 34311
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_6;

	// Token: 0x04008608 RID: 34312
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_7;

	// Token: 0x04008609 RID: 34313
	private static readonly IntPtr NativeMethodInfoPtr_ExportSettingsPresetFileAfterSave_Public_Void_String_0;

	// Token: 0x0400860A RID: 34314
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_8;

	// Token: 0x0400860B RID: 34315
	private static readonly IntPtr NativeMethodInfoPtr_ReloadScrollers_Public_Void_4;

	// Token: 0x0400860C RID: 34316
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_0;

	// Token: 0x0400860D RID: 34317
	private static readonly IntPtr NativeMethodInfoPtr_ApplyButtonAction_Public_Void_4;

	// Token: 0x0400860E RID: 34318
	private static readonly IntPtr NativeMethodInfoPtr_GetPresetSampleDirectory_Public_String_0;

	// Token: 0x0400860F RID: 34319
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_9;

	// Token: 0x04008610 RID: 34320
	private static readonly IntPtr NativeMethodInfoPtr_SetControls_Public_Void_4;

	// Token: 0x04008611 RID: 34321
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_10;

	// Token: 0x04008612 RID: 34322
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_String_PDM_0;

	// Token: 0x04008613 RID: 34323
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_1;

	// Token: 0x04008614 RID: 34324
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_String_PDM_1;

	// Token: 0x04008615 RID: 34325
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_11;

	// Token: 0x04008616 RID: 34326
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_String_PDM_2;

	// Token: 0x04008617 RID: 34327
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_String_PDM_3;

	// Token: 0x04008618 RID: 34328
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_12;

	// Token: 0x04008619 RID: 34329
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_13;

	// Token: 0x0400861A RID: 34330
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_14;

	// Token: 0x0400861B RID: 34331
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_0;

	// Token: 0x0400861C RID: 34332
	private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

	// Token: 0x0400861D RID: 34333
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_PDM_2;

	// Token: 0x0400861E RID: 34334
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_String_PDM_4;

	// Token: 0x0400861F RID: 34335
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_15;

	// Token: 0x04008620 RID: 34336
	private static readonly IntPtr NativeMethodInfoPtr_ReloadScrollersAfterOneFrame_Public_IEnumerator_0;

	// Token: 0x04008621 RID: 34337
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_String_PDM_5;

	// Token: 0x04008622 RID: 34338
	private static readonly IntPtr NativeMethodInfoPtr_PresetCategoryControlAction_Public_Void_Int32_0;

	// Token: 0x04008623 RID: 34339
	private static readonly IntPtr NativeMethodInfoPtr_LoadPreset_Public_Void_4;

	// Token: 0x04008624 RID: 34340
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_1;

	// Token: 0x04008625 RID: 34341
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_16;

	// Token: 0x04008626 RID: 34342
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_String_PDM_6;

	// Token: 0x04008627 RID: 34343
	private static readonly IntPtr NativeMethodInfoPtr_GetPresetDirectory_Public_String_0;

	// Token: 0x04008628 RID: 34344
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_17;

	// Token: 0x04008629 RID: 34345
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_18;

	// Token: 0x0400862A RID: 34346
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_19;

	// Token: 0x0400862B RID: 34347
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_PDM_3;

	// Token: 0x0400862C RID: 34348
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_2;

	// Token: 0x0400862D RID: 34349
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_20;

	// Token: 0x0400862E RID: 34350
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_1;

	// Token: 0x0400862F RID: 34351
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_21;

	// Token: 0x04008630 RID: 34352
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_PDM_4;

	// Token: 0x04008631 RID: 34353
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_22;

	// Token: 0x04008632 RID: 34354
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_String_PDM_7;

	// Token: 0x04008633 RID: 34355
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_23;

	// Token: 0x04008634 RID: 34356
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_String_PDM_8;

	// Token: 0x04008635 RID: 34357
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_2;

	// Token: 0x04008636 RID: 34358
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_24;

	// Token: 0x04008637 RID: 34359
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_PDM_5;

	// Token: 0x04008638 RID: 34360
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_1;

	// Token: 0x04008639 RID: 34361
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_String_PDM_0;

	// Token: 0x0400863A RID: 34362
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_PDM_6;

	// Token: 0x0400863B RID: 34363
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_25;

	// Token: 0x0400863C RID: 34364
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_3;

	// Token: 0x0400863D RID: 34365
	private static readonly IntPtr NativeMethodInfoPtr_ExportSettingsSaveFile_Public_Void_4;

	// Token: 0x0400863E RID: 34366
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_String_PDM_9;

	// Token: 0x0400863F RID: 34367
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_PDM_7;

	// Token: 0x04008640 RID: 34368
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_2;

	// Token: 0x04008641 RID: 34369
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_String_PDM_10;

	// Token: 0x04008642 RID: 34370
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_PDM_8;

	// Token: 0x04008643 RID: 34371
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_26;

	// Token: 0x04008644 RID: 34372
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_PDM_9;

	// Token: 0x04008645 RID: 34373
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_27;

	// Token: 0x04008646 RID: 34374
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_String_PDM_11;

	// Token: 0x04008647 RID: 34375
	private static readonly IntPtr NativeMethodInfoPtr_RevertButtonAction_Public_Void_4;

	// Token: 0x04008648 RID: 34376
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_String_PDM_12;

	// Token: 0x04008649 RID: 34377
	private static readonly IntPtr NativeMethodInfoPtr_GetSaveIndex_Public_Int32_String_0;

	// Token: 0x0400864A RID: 34378
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_28;

	// Token: 0x0400864B RID: 34379
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_4;

	// Token: 0x0400864C RID: 34380
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_String_PDM_13;

	// Token: 0x0400864D RID: 34381
	private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

	// Token: 0x0400864E RID: 34382
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_2;

	// Token: 0x0400864F RID: 34383
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_String_PDM_14;

	// Token: 0x04008650 RID: 34384
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_3;

	// Token: 0x04008651 RID: 34385
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_3;

	// Token: 0x04008652 RID: 34386
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_3;

	// Token: 0x04008653 RID: 34387
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_4;

	// Token: 0x04008654 RID: 34388
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_29;

	// Token: 0x04008655 RID: 34389
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_30;

	// Token: 0x04008656 RID: 34390
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_31;

	// Token: 0x04008657 RID: 34391
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_String_PDM_15;

	// Token: 0x04008658 RID: 34392
	private static readonly IntPtr NativeMethodInfoPtr_DeleteButtonAction_Public_Void_4;

	// Token: 0x04008659 RID: 34393
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_4;

	// Token: 0x0400865A RID: 34394
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_32;

	// Token: 0x0400865B RID: 34395
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_String_PDM_16;

	// Token: 0x0400865C RID: 34396
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_33;

	// Token: 0x0400865D RID: 34397
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_34;

	// Token: 0x0400865E RID: 34398
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_5;

	// Token: 0x0400865F RID: 34399
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_35;

	// Token: 0x04008660 RID: 34400
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_String_PDM_17;

	// Token: 0x04008661 RID: 34401
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_36;

	// Token: 0x04008662 RID: 34402
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_37;

	// Token: 0x04008663 RID: 34403
	private static readonly IntPtr NativeMethodInfoPtr_CloseButtonAction_Public_Void_4;

	// Token: 0x04008664 RID: 34404
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_38;

	// Token: 0x04008665 RID: 34405
	private static readonly IntPtr NativeMethodInfoPtr_ImportButtonAction_Public_Void_4;

	// Token: 0x04008666 RID: 34406
	private static readonly IntPtr NativeMethodInfoPtr_PresetScrollerRowSelected_Public_Void_Int32_0;

	// Token: 0x04008667 RID: 34407
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_39;

	// Token: 0x04008668 RID: 34408
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_40;

	// Token: 0x04008669 RID: 34409
	private static readonly IntPtr NativeMethodInfoPtr_ApplySave_Public_Void_4;

	// Token: 0x0400866A RID: 34410
	private static readonly IntPtr NativeMethodInfoPtr_GetPresetPath_Public_String_0;

	// Token: 0x0400866B RID: 34411
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_6;

	// Token: 0x0400866C RID: 34412
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_4;

	// Token: 0x0400866D RID: 34413
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_7;

	// Token: 0x0400866E RID: 34414
	private static readonly IntPtr NativeMethodInfoPtr_ExportButtonAction_Public_Void_4;

	// Token: 0x0400866F RID: 34415
	private static readonly IntPtr NativeMethodInfoPtr_DeletePreset_Public_Void_String_0;

	// Token: 0x04008670 RID: 34416
	private static readonly IntPtr NativeMethodInfoPtr_CreateScrollerControllers_Public_Void_4;

	// Token: 0x04008671 RID: 34417
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_5;

	// Token: 0x04008672 RID: 34418
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_String_0;

	// Token: 0x04008673 RID: 34419
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_41;

	// Token: 0x020003A5 RID: 933
	[ObfuscatedName("PresetGallery/CAPDDBKJEJN")]
	public sealed class ObjectNPrivateSealedPrStsaUnique : global::Il2CppSystem.Object
	{
		// Token: 0x0600A667 RID: 42599 RVA: 0x0037043C File Offset: 0x0036E63C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedPrStsaUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PresetGallery.ObjectNPrivateSealedPrStsaUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.ObjectNPrivateSealedPrStsaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600A668 RID: 42600 RVA: 0x00370488 File Offset: 0x0036E688
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 390670, XrefRangeEnd = 390674, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Internal_Void_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.ObjectNPrivateSealedPrStsaUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600A669 RID: 42601 RVA: 0x003704CC File Offset: 0x0036E6CC
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedPrStsaUnique()
		{
			Il2CppClassPointerStore<PresetGallery.ObjectNPrivateSealedPrStsaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, "CAPDDBKJEJN");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PresetGallery.ObjectNPrivateSealedPrStsaUnique>.NativeClassPtr);
			PresetGallery.ObjectNPrivateSealedPrStsaUnique.NativeFieldInfoPtr_field_Public_PresetGallery_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetGallery.ObjectNPrivateSealedPrStsaUnique>.NativeClassPtr, "<>4__this");
			PresetGallery.ObjectNPrivateSealedPrStsaUnique.NativeFieldInfoPtr_savename = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetGallery.ObjectNPrivateSealedPrStsaUnique>.NativeClassPtr, "savename");
			PresetGallery.ObjectNPrivateSealedPrStsaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery.ObjectNPrivateSealedPrStsaUnique>.NativeClassPtr, 100689412);
			PresetGallery.ObjectNPrivateSealedPrStsaUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery.ObjectNPrivateSealedPrStsaUnique>.NativeClassPtr, 100689413);
		}

		// Token: 0x0600A66A RID: 42602 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedPrStsaUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17002094 RID: 8340
		// (get) Token: 0x0600A66B RID: 42603 RVA: 0x00370548 File Offset: 0x0036E748
		// (set) Token: 0x0600A66C RID: 42604 RVA: 0x0037057C File Offset: 0x0036E77C
		public unsafe PresetGallery field_Public_PresetGallery_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.ObjectNPrivateSealedPrStsaUnique.NativeFieldInfoPtr_field_Public_PresetGallery_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PresetGallery>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.ObjectNPrivateSealedPrStsaUnique.NativeFieldInfoPtr_field_Public_PresetGallery_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002095 RID: 8341
		// (get) Token: 0x0600A66D RID: 42605 RVA: 0x003705A4 File Offset: 0x0036E7A4
		// (set) Token: 0x0600A66E RID: 42606 RVA: 0x003705CD File Offset: 0x0036E7CD
		public unsafe string savename
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.ObjectNPrivateSealedPrStsaUnique.NativeFieldInfoPtr_savename);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.ObjectNPrivateSealedPrStsaUnique.NativeFieldInfoPtr_savename), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04008674 RID: 34420
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_PresetGallery_0;

		// Token: 0x04008675 RID: 34421
		private static readonly IntPtr NativeFieldInfoPtr_savename;

		// Token: 0x04008676 RID: 34422
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04008677 RID: 34423
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Void_PDM_0;
	}

	// Token: 0x020003A6 RID: 934
	[ObfuscatedName("PresetGallery/<>c")]
	[Serializable]
	public sealed class ObjectCompilerGeneratedNPrivateSealedObUnFu2FiStFu2FiStUnique : global::Il2CppSystem.Object
	{
		// Token: 0x0600A66F RID: 42607 RVA: 0x003705F4 File Offset: 0x0036E7F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string Method_Internal_String_FileInfo_PDM_0(FileInfo f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(f);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.ObjectCompilerGeneratedNPrivateSealedObUnFu2FiStFu2FiStUnique.NativeMethodInfoPtr_Method_Internal_String_FileInfo_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600A670 RID: 42608 RVA: 0x00370658 File Offset: 0x0036E858
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Internal_Void_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.ObjectCompilerGeneratedNPrivateSealedObUnFu2FiStFu2FiStUnique.NativeMethodInfoPtr_Method_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600A671 RID: 42609 RVA: 0x0037069C File Offset: 0x0036E89C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectCompilerGeneratedNPrivateSealedObUnFu2FiStFu2FiStUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PresetGallery.ObjectCompilerGeneratedNPrivateSealedObUnFu2FiStFu2FiStUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.ObjectCompilerGeneratedNPrivateSealedObUnFu2FiStFu2FiStUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600A672 RID: 42610 RVA: 0x003706E8 File Offset: 0x0036E8E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string Method_Internal_String_FileInfo_PDM_1(FileInfo f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(f);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.ObjectCompilerGeneratedNPrivateSealedObUnFu2FiStFu2FiStUnique.NativeMethodInfoPtr_Method_Internal_String_FileInfo_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600A673 RID: 42611 RVA: 0x0037074C File Offset: 0x0036E94C
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectCompilerGeneratedNPrivateSealedObUnFu2FiStFu2FiStUnique()
		{
			Il2CppClassPointerStore<PresetGallery.ObjectCompilerGeneratedNPrivateSealedObUnFu2FiStFu2FiStUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, "<>c");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PresetGallery.ObjectCompilerGeneratedNPrivateSealedObUnFu2FiStFu2FiStUnique>.NativeClassPtr);
			PresetGallery.ObjectCompilerGeneratedNPrivateSealedObUnFu2FiStFu2FiStUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetGallery.ObjectCompilerGeneratedNPrivateSealedObUnFu2FiStFu2FiStUnique>.NativeClassPtr, "<>9");
			PresetGallery.ObjectCompilerGeneratedNPrivateSealedObUnFu2FiStFu2FiStUnique.NativeFieldInfoPtr___9__30_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetGallery.ObjectCompilerGeneratedNPrivateSealedObUnFu2FiStFu2FiStUnique>.NativeClassPtr, "<>9__30_0");
			PresetGallery.ObjectCompilerGeneratedNPrivateSealedObUnFu2FiStFu2FiStUnique.NativeFieldInfoPtr___9__45_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetGallery.ObjectCompilerGeneratedNPrivateSealedObUnFu2FiStFu2FiStUnique>.NativeClassPtr, "<>9__45_0");
			PresetGallery.ObjectCompilerGeneratedNPrivateSealedObUnFu2FiStFu2FiStUnique.NativeFieldInfoPtr___9__45_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetGallery.ObjectCompilerGeneratedNPrivateSealedObUnFu2FiStFu2FiStUnique>.NativeClassPtr, "<>9__45_1");
			PresetGallery.ObjectCompilerGeneratedNPrivateSealedObUnFu2FiStFu2FiStUnique.NativeMethodInfoPtr_Method_Internal_String_FileInfo_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery.ObjectCompilerGeneratedNPrivateSealedObUnFu2FiStFu2FiStUnique>.NativeClassPtr, 100689414);
			PresetGallery.ObjectCompilerGeneratedNPrivateSealedObUnFu2FiStFu2FiStUnique.NativeMethodInfoPtr_Method_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery.ObjectCompilerGeneratedNPrivateSealedObUnFu2FiStFu2FiStUnique>.NativeClassPtr, 100689415);
			PresetGallery.ObjectCompilerGeneratedNPrivateSealedObUnFu2FiStFu2FiStUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery.ObjectCompilerGeneratedNPrivateSealedObUnFu2FiStFu2FiStUnique>.NativeClassPtr, 100689417);
			PresetGallery.ObjectCompilerGeneratedNPrivateSealedObUnFu2FiStFu2FiStUnique.NativeMethodInfoPtr_Method_Internal_String_FileInfo_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery.ObjectCompilerGeneratedNPrivateSealedObUnFu2FiStFu2FiStUnique>.NativeClassPtr, 100689418);
		}

		// Token: 0x0600A674 RID: 42612 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectCompilerGeneratedNPrivateSealedObUnFu2FiStFu2FiStUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17002096 RID: 8342
		// (get) Token: 0x0600A675 RID: 42613 RVA: 0x00370818 File Offset: 0x0036EA18
		// (set) Token: 0x0600A676 RID: 42614 RVA: 0x00370843 File Offset: 0x0036EA43
		public unsafe static PresetGallery.ObjectCompilerGeneratedNPrivateSealedObUnFu2FiStFu2FiStUnique __9
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PresetGallery.ObjectCompilerGeneratedNPrivateSealedObUnFu2FiStFu2FiStUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PresetGallery.ObjectCompilerGeneratedNPrivateSealedObUnFu2FiStFu2FiStUnique>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PresetGallery.ObjectCompilerGeneratedNPrivateSealedObUnFu2FiStFu2FiStUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002097 RID: 8343
		// (get) Token: 0x0600A677 RID: 42615 RVA: 0x00370858 File Offset: 0x0036EA58
		// (set) Token: 0x0600A678 RID: 42616 RVA: 0x00370883 File Offset: 0x0036EA83
		public unsafe static UnityAction __9__30_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PresetGallery.ObjectCompilerGeneratedNPrivateSealedObUnFu2FiStFu2FiStUnique.NativeFieldInfoPtr___9__30_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityAction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PresetGallery.ObjectCompilerGeneratedNPrivateSealedObUnFu2FiStFu2FiStUnique.NativeFieldInfoPtr___9__30_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002098 RID: 8344
		// (get) Token: 0x0600A679 RID: 42617 RVA: 0x00370898 File Offset: 0x0036EA98
		// (set) Token: 0x0600A67A RID: 42618 RVA: 0x003708C3 File Offset: 0x0036EAC3
		public unsafe static Func<FileInfo, string> __9__45_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PresetGallery.ObjectCompilerGeneratedNPrivateSealedObUnFu2FiStFu2FiStUnique.NativeFieldInfoPtr___9__45_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<FileInfo, string>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PresetGallery.ObjectCompilerGeneratedNPrivateSealedObUnFu2FiStFu2FiStUnique.NativeFieldInfoPtr___9__45_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002099 RID: 8345
		// (get) Token: 0x0600A67B RID: 42619 RVA: 0x003708D8 File Offset: 0x0036EAD8
		// (set) Token: 0x0600A67C RID: 42620 RVA: 0x00370903 File Offset: 0x0036EB03
		public unsafe static Func<FileInfo, string> __9__45_1
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PresetGallery.ObjectCompilerGeneratedNPrivateSealedObUnFu2FiStFu2FiStUnique.NativeFieldInfoPtr___9__45_1, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<FileInfo, string>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PresetGallery.ObjectCompilerGeneratedNPrivateSealedObUnFu2FiStFu2FiStUnique.NativeFieldInfoPtr___9__45_1, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04008678 RID: 34424
		private static readonly IntPtr NativeFieldInfoPtr___9;

		// Token: 0x04008679 RID: 34425
		private static readonly IntPtr NativeFieldInfoPtr___9__30_0;

		// Token: 0x0400867A RID: 34426
		private static readonly IntPtr NativeFieldInfoPtr___9__45_0;

		// Token: 0x0400867B RID: 34427
		private static readonly IntPtr NativeFieldInfoPtr___9__45_1;

		// Token: 0x0400867C RID: 34428
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_String_FileInfo_PDM_0;

		// Token: 0x0400867D RID: 34429
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Void_0;

		// Token: 0x0400867E RID: 34430
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400867F RID: 34431
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_String_FileInfo_PDM_1;
	}

	// Token: 0x020003A7 RID: 935
	[ObfuscatedName("PresetGallery/CCHKLKFMGOM")]
	public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPrObObUnique : global::Il2CppSystem.Object
	{
		// Token: 0x0600A67D RID: 42621 RVA: 0x00370918 File Offset: 0x0036EB18
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPrObObUnique(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PresetGallery.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPrObObUnique>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPrObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600A67E RID: 42622 RVA: 0x00370978 File Offset: 0x0036EB78
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPrObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600A67F RID: 42623 RVA: 0x003709BC File Offset: 0x0036EBBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 390674, XrefRangeEnd = 390679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPrObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x1700209D RID: 8349
		// (get) Token: 0x0600A680 RID: 42624 RVA: 0x00370A0C File Offset: 0x0036EC0C
		public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPrObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600A681 RID: 42625 RVA: 0x00370A64 File Offset: 0x0036EC64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 390679, XrefRangeEnd = 390685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPrObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700209E RID: 8350
		// (get) Token: 0x0600A682 RID: 42626 RVA: 0x00370AA8 File Offset: 0x0036ECA8
		public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetGallery.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPrObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600A683 RID: 42627 RVA: 0x00370B00 File Offset: 0x0036ED00
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPrObObUnique()
		{
			Il2CppClassPointerStore<PresetGallery.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPrObObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PresetGallery>.NativeClassPtr, "CCHKLKFMGOM");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PresetGallery.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPrObObUnique>.NativeClassPtr);
			PresetGallery.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPrObObUnique.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetGallery.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPrObObUnique>.NativeClassPtr, "<>1__state");
			PresetGallery.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPrObObUnique.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetGallery.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPrObObUnique>.NativeClassPtr, "<>2__current");
			PresetGallery.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPrObObUnique.NativeFieldInfoPtr_field_Public_PresetGallery_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetGallery.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPrObObUnique>.NativeClassPtr, "<>4__this");
			PresetGallery.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPrObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPrObObUnique>.NativeClassPtr, 100689419);
			PresetGallery.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPrObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPrObObUnique>.NativeClassPtr, 100689420);
			PresetGallery.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPrObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPrObObUnique>.NativeClassPtr, 100689421);
			PresetGallery.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPrObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPrObObUnique>.NativeClassPtr, 100689422);
			PresetGallery.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPrObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPrObObUnique>.NativeClassPtr, 100689423);
			PresetGallery.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPrObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetGallery.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPrObObUnique>.NativeClassPtr, 100689424);
		}

		// Token: 0x0600A684 RID: 42628 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPrObObUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700209A RID: 8346
		// (get) Token: 0x0600A685 RID: 42629 RVA: 0x00370BE0 File Offset: 0x0036EDE0
		// (set) Token: 0x0600A686 RID: 42630 RVA: 0x00370C08 File Offset: 0x0036EE08
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPrObObUnique.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPrObObUnique.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x1700209B RID: 8347
		// (get) Token: 0x0600A687 RID: 42631 RVA: 0x00370C2C File Offset: 0x0036EE2C
		// (set) Token: 0x0600A688 RID: 42632 RVA: 0x00370C60 File Offset: 0x0036EE60
		public unsafe global::Il2CppSystem.Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPrObObUnique.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPrObObUnique.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700209C RID: 8348
		// (get) Token: 0x0600A689 RID: 42633 RVA: 0x00370C88 File Offset: 0x0036EE88
		// (set) Token: 0x0600A68A RID: 42634 RVA: 0x00370CBC File Offset: 0x0036EEBC
		public unsafe PresetGallery field_Public_PresetGallery_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPrObObUnique.NativeFieldInfoPtr_field_Public_PresetGallery_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PresetGallery>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetGallery.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObPrObObUnique.NativeFieldInfoPtr_field_Public_PresetGallery_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04008680 RID: 34432
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04008681 RID: 34433
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x04008682 RID: 34434
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_PresetGallery_0;

		// Token: 0x04008683 RID: 34435
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04008684 RID: 34436
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x04008685 RID: 34437
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x04008686 RID: 34438
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x04008687 RID: 34439
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x04008688 RID: 34440
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
	}
}
