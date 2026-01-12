using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

// Token: 0x020000DD RID: 221
public class SaveUI : MonoBehaviour
{
	// Token: 0x060025B9 RID: 9657 RVA: 0x000D4238 File Offset: 0x000D2438
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 103796, RefRangeEnd = 103798, XrefRangeStart = 103773, XrefRangeEnd = 103796, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ExportSettingsSaveFile()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_ExportSettingsSaveFile_Public_Void_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025BA RID: 9658 RVA: 0x000D427C File Offset: 0x000D247C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 103798, XrefRangeEnd = 103799, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_Method_Private_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025BB RID: 9659 RVA: 0x000D42C0 File Offset: 0x000D24C0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 103799, XrefRangeEnd = 103802, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ApplyButtonAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_ApplyButtonAction_Public_Void_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025BC RID: 9660 RVA: 0x000D4304 File Offset: 0x000D2504
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 103802, XrefRangeEnd = 103806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_Method_Private_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025BD RID: 9661 RVA: 0x000D4348 File Offset: 0x000D2548
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 103806, XrefRangeEnd = 103830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStringArray Method_Public_Il2CppStringArray_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_Method_Public_Il2CppStringArray_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
	}

	// Token: 0x060025BE RID: 9662 RVA: 0x000D43A0 File Offset: 0x000D25A0
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 103845, RefRangeEnd = 103846, XrefRangeStart = 103830, XrefRangeEnd = 103845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Boolean_Boolean_String_PDM_0(bool param_1 = false, bool param_2 = false, string param_3 = "")
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_3);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_Method_Public_Void_Boolean_Boolean_String_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025BF RID: 9663 RVA: 0x000D4420 File Offset: 0x000D2620
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 103846, XrefRangeEnd = 103850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_Method_Private_Void_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025C0 RID: 9664 RVA: 0x000D4464 File Offset: 0x000D2664
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 103850, XrefRangeEnd = 103857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_Method_Public_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025C1 RID: 9665 RVA: 0x000D44A8 File Offset: 0x000D26A8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 103857, XrefRangeEnd = 103937, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void HandleImportedSave(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_HandleImportedSave_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060025C2 RID: 9666 RVA: 0x000D4504 File Offset: 0x000D2704
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_Update_Private_Void_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025C3 RID: 9667 RVA: 0x000D4548 File Offset: 0x000D2748
	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 103949, RefRangeEnd = 103954, XrefRangeStart = 103937, XrefRangeEnd = 103949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateSelectedSettingsToApply()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_UpdateSelectedSettingsToApply_Public_Void_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025C4 RID: 9668 RVA: 0x000D458C File Offset: 0x000D278C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 103954, XrefRangeEnd = 103956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ImportButtonAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_ImportButtonAction_Public_Void_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025C5 RID: 9669 RVA: 0x000D45D0 File Offset: 0x000D27D0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 103956, XrefRangeEnd = 103961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator ReloadScrollersAfterOneFrame()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_ReloadScrollersAfterOneFrame_Public_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x060025C6 RID: 9670 RVA: 0x000D4628 File Offset: 0x000D2828
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 103961, XrefRangeEnd = 103966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x060025C7 RID: 9671 RVA: 0x000D4680 File Offset: 0x000D2880
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 103986, RefRangeEnd = 103988, XrefRangeStart = 103966, XrefRangeEnd = 103986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Boolean_PDM_0(bool param_1 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060025C8 RID: 9672 RVA: 0x000D46D4 File Offset: 0x000D28D4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 103988, XrefRangeEnd = 103993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CloseSaveUIPanel()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_CloseSaveUIPanel_Public_Void_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025C9 RID: 9673 RVA: 0x000D4718 File Offset: 0x000D2918
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 104099, RefRangeEnd = 104102, XrefRangeStart = 103993, XrefRangeEnd = 104099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ApplySaveSettings(SeeMusicSettingsSave param_1, List<string> param_2, bool param_3 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_ApplySaveSettings_Public_Void_SeeMusicSettingsSave_List_1_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025CA RID: 9674 RVA: 0x000D479C File Offset: 0x000D299C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 104102, XrefRangeEnd = 104127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_List_1_String_Boolean_PDM_0(List<string> param_1, bool param_2)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_Method_Public_Void_List_1_String_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025CB RID: 9675 RVA: 0x000D4808 File Offset: 0x000D2A08
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 104127, XrefRangeEnd = 104130, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_Method_Public_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025CC RID: 9676 RVA: 0x000D484C File Offset: 0x000D2A4C
	[CallerCount(16)]
	[CachedScanResults(RefRangeStart = 104145, RefRangeEnd = 104161, XrefRangeStart = 104130, XrefRangeEnd = 104145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SettingsCheckboxTapped(string param_1, bool param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_SettingsCheckboxTapped_Public_Void_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025CD RID: 9677 RVA: 0x000D48B8 File Offset: 0x000D2AB8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 104161, XrefRangeEnd = 104163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_Method_Private_Void_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025CE RID: 9678 RVA: 0x000D48FC File Offset: 0x000D2AFC
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 104187, RefRangeEnd = 104188, XrefRangeStart = 104163, XrefRangeEnd = 104187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStringArray GetSavedVariables()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_GetSavedVariables_Public_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
	}

	// Token: 0x060025CF RID: 9679 RVA: 0x000D4954 File Offset: 0x000D2B54
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 104188, XrefRangeEnd = 104192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OverwriteButtonAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_OverwriteButtonAction_Public_Void_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025D0 RID: 9680 RVA: 0x000D4998 File Offset: 0x000D2B98
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 104192, XrefRangeEnd = 104195, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_Method_Public_Void_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025D1 RID: 9681 RVA: 0x000D49DC File Offset: 0x000D2BDC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 104195, XrefRangeEnd = 104200, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_Method_Public_Void_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025D2 RID: 9682 RVA: 0x000D4A20 File Offset: 0x000D2C20
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 104200, XrefRangeEnd = 104215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Boolean_Boolean_String_PDM_1(bool param_1 = false, bool param_2 = false, string param_3 = "")
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_3);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_Method_Public_Void_Boolean_Boolean_String_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025D3 RID: 9683 RVA: 0x000D4AA0 File Offset: 0x000D2CA0
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 104245, RefRangeEnd = 104247, XrefRangeStart = 104215, XrefRangeEnd = 104245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_4()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_Method_Public_Void_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025D4 RID: 9684 RVA: 0x000D4AE4 File Offset: 0x000D2CE4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_4()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_Method_Private_Void_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025D5 RID: 9685 RVA: 0x000D4B28 File Offset: 0x000D2D28
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 104310, RefRangeEnd = 104313, XrefRangeStart = 104247, XrefRangeEnd = 104310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void LoadSettingsSaveFiles()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_LoadSettingsSaveFiles_Public_Void_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025D6 RID: 9686 RVA: 0x000D4B6C File Offset: 0x000D2D6C
	[CallerCount(21)]
	[CachedScanResults(RefRangeStart = 104328, RefRangeEnd = 104349, XrefRangeStart = 104313, XrefRangeEnd = 104328, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_Boolean_PDM_0(string param_1, bool param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_Method_Public_Void_String_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025D7 RID: 9687 RVA: 0x000D4BD8 File Offset: 0x000D2DD8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 104349, XrefRangeEnd = 104386, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe SaveUI()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SaveUI>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr__ctor_Public_Void_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025D8 RID: 9688 RVA: 0x000D4C24 File Offset: 0x000D2E24
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 104386, XrefRangeEnd = 104388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_5()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_Method_Private_Void_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025D9 RID: 9689 RVA: 0x000D4C68 File Offset: 0x000D2E68
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 104388, XrefRangeEnd = 104393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x060025DA RID: 9690 RVA: 0x000D4CC0 File Offset: 0x000D2EC0
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_Method_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025DB RID: 9691 RVA: 0x000D4D04 File Offset: 0x000D2F04
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 104393, XrefRangeEnd = 104409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_Method_Private_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025DC RID: 9692 RVA: 0x000D4D48 File Offset: 0x000D2F48
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 104409, XrefRangeEnd = 104424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_6()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_Method_Private_Void_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025DD RID: 9693 RVA: 0x000D4D8C File Offset: 0x000D2F8C
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 104454, RefRangeEnd = 104458, XrefRangeStart = 104424, XrefRangeEnd = 104454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void LoadSettingsSave()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_LoadSettingsSave_Public_Void_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025DE RID: 9694 RVA: 0x000D4DD0 File Offset: 0x000D2FD0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 104458, XrefRangeEnd = 104533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DeleteButtonAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_DeleteButtonAction_Public_Void_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025DF RID: 9695 RVA: 0x000D4E14 File Offset: 0x000D3014
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 104548, RefRangeEnd = 104552, XrefRangeStart = 104533, XrefRangeEnd = 104548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SaveSettings(bool param_1 = false, bool param_2 = false, string param_3 = "")
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_3);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_SaveSettings_Public_Void_Boolean_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025E0 RID: 9696 RVA: 0x000D4E94 File Offset: 0x000D3094
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 104552, XrefRangeEnd = 104554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SettingsSaveScrollerRowSelected(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_SettingsSaveScrollerRowSelected_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060025E1 RID: 9697 RVA: 0x000D4EE8 File Offset: 0x000D30E8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 104554, XrefRangeEnd = 104615, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ExportSettingsSaveFileAfterSave(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_ExportSettingsSaveFileAfterSave_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060025E2 RID: 9698 RVA: 0x000D4F44 File Offset: 0x000D3144
	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 104627, RefRangeEnd = 104633, XrefRangeStart = 104615, XrefRangeEnd = 104627, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetSaveInterface()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_SetSaveInterface_Public_Void_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025E3 RID: 9699 RVA: 0x000D4F88 File Offset: 0x000D3188
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 104633, XrefRangeEnd = 104635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_7()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_Method_Private_Void_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025E4 RID: 9700 RVA: 0x000D4FCC File Offset: 0x000D31CC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 104635, XrefRangeEnd = 104636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void NewSaveButtonAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_NewSaveButtonAction_Public_Void_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025E5 RID: 9701 RVA: 0x000D5010 File Offset: 0x000D3210
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 104636, XrefRangeEnd = 104638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_8()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_Method_Private_Void_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025E6 RID: 9702 RVA: 0x000D5054 File Offset: 0x000D3254
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 104663, RefRangeEnd = 104665, XrefRangeStart = 104638, XrefRangeEnd = 104663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CategoryCheckboxTapped(List<string> param_1, bool param_2)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_CategoryCheckboxTapped_Public_Void_List_1_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025E7 RID: 9703 RVA: 0x000D50C0 File Offset: 0x000D32C0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_9()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_Method_Private_Void_PDM_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025E8 RID: 9704 RVA: 0x000D5104 File Offset: 0x000D3304
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 104675, RefRangeEnd = 104678, XrefRangeStart = 104665, XrefRangeEnd = 104675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CreateScrollerControllers()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_CreateScrollerControllers_Public_Void_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025E9 RID: 9705 RVA: 0x000D5148 File Offset: 0x000D3348
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 104678, XrefRangeEnd = 104715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void EditSaveFileAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_EditSaveFileAction_Public_Void_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025EA RID: 9706 RVA: 0x000D518C File Offset: 0x000D338C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 104715, XrefRangeEnd = 104716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_Method_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025EB RID: 9707 RVA: 0x000D51D0 File Offset: 0x000D33D0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 104716, XrefRangeEnd = 104720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ReloadScrollers()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_ReloadScrollers_Public_Void_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025EC RID: 9708 RVA: 0x000D5214 File Offset: 0x000D3414
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 104720, XrefRangeEnd = 104783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_5()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_Method_Public_Void_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025ED RID: 9709 RVA: 0x000D5258 File Offset: 0x000D3458
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 104803, RefRangeEnd = 104807, XrefRangeStart = 104783, XrefRangeEnd = 104803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateSettingsOnList(bool param_1 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_UpdateSettingsOnList_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060025EE RID: 9710 RVA: 0x000D52AC File Offset: 0x000D34AC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 104807, XrefRangeEnd = 104808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_Method_Public_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025EF RID: 9711 RVA: 0x000D52F0 File Offset: 0x000D34F0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 104808, XrefRangeEnd = 104821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SelectNoneSettingsAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_SelectNoneSettingsAction_Public_Void_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025F0 RID: 9712 RVA: 0x000D5334 File Offset: 0x000D3534
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 104927, RefRangeEnd = 104929, XrefRangeStart = 104821, XrefRangeEnd = 104927, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_Boolean_Boolean_PDM_0(string param_1, bool param_2, bool param_3)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_Method_Public_Void_String_Boolean_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025F1 RID: 9713 RVA: 0x000D53B4 File Offset: 0x000D35B4
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 104956, RefRangeEnd = 104958, XrefRangeStart = 104929, XrefRangeEnd = 104956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DeleteSettingsSaveFile()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_DeleteSettingsSaveFile_Public_Void_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025F2 RID: 9714 RVA: 0x000D53F8 File Offset: 0x000D35F8
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 105025, RefRangeEnd = 105027, XrefRangeStart = 104958, XrefRangeEnd = 105025, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateSettingsInSave()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_UpdateSettingsInSave_Public_Void_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025F3 RID: 9715 RVA: 0x000D543C File Offset: 0x000D363C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 105027, XrefRangeEnd = 105033, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetSaveIndex(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_GetSaveIndex_Public_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060025F4 RID: 9716 RVA: 0x000D54A4 File Offset: 0x000D36A4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_Method_Private_Void_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025F5 RID: 9717 RVA: 0x000D54E8 File Offset: 0x000D36E8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CancelNewSaveAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_CancelNewSaveAction_Public_Void_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025F6 RID: 9718 RVA: 0x000D552C File Offset: 0x000D372C
	[CallerCount(9)]
	[CachedScanResults(RefRangeStart = 105048, RefRangeEnd = 105057, XrefRangeStart = 105033, XrefRangeEnd = 105048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_Boolean_PDM_1(string param_1, bool param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_Method_Public_Void_String_Boolean_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025F7 RID: 9719 RVA: 0x000D5598 File Offset: 0x000D3798
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_Method_Public_Void_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025F8 RID: 9720 RVA: 0x000D55DC File Offset: 0x000D37DC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ExportButtonAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_ExportButtonAction_Public_Void_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025F9 RID: 9721 RVA: 0x000D5620 File Offset: 0x000D3820
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_10()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_Method_Private_Void_PDM_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025FA RID: 9722 RVA: 0x000D5664 File Offset: 0x000D3864
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 105057, XrefRangeEnd = 105072, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Start()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_Start_Private_Void_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025FB RID: 9723 RVA: 0x000D56A8 File Offset: 0x000D38A8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_11()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_Method_Private_Void_PDM_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025FC RID: 9724 RVA: 0x000D56EC File Offset: 0x000D38EC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_Awake_Private_Void_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025FD RID: 9725 RVA: 0x000D5730 File Offset: 0x000D3930
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 105072, XrefRangeEnd = 105079, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SelectAllSettingsAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_SelectAllSettingsAction_Public_Void_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025FE RID: 9726 RVA: 0x000D5774 File Offset: 0x000D3974
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 105079, XrefRangeEnd = 105082, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SaveButtonAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_SaveButtonAction_Public_Void_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060025FF RID: 9727 RVA: 0x000D57B8 File Offset: 0x000D39B8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_12()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_Method_Private_Void_PDM_12, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06002600 RID: 9728 RVA: 0x000D57FC File Offset: 0x000D39FC
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 105145, RefRangeEnd = 105146, XrefRangeStart = 105082, XrefRangeEnd = 105145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_6()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_Method_Public_Void_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06002601 RID: 9729 RVA: 0x000D5840 File Offset: 0x000D3A40
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 105146, XrefRangeEnd = 105151, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x06002602 RID: 9730 RVA: 0x000D5898 File Offset: 0x000D3A98
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 105151, XrefRangeEnd = 105157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int Method_Public_Int32_String_PDM_0(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_Method_Public_Int32_String_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x06002603 RID: 9731 RVA: 0x000D5900 File Offset: 0x000D3B00
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 105261, RefRangeEnd = 105262, XrefRangeStart = 105157, XrefRangeEnd = 105261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void NewSaveDialog(string param_1, bool param_2, bool param_3)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_NewSaveDialog_Public_Void_String_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06002604 RID: 9732 RVA: 0x000D5980 File Offset: 0x000D3B80
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 105370, RefRangeEnd = 105372, XrefRangeStart = 105262, XrefRangeEnd = 105370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_SeeMusicSettingsSave_List_1_String_Boolean_PDM_0(SeeMusicSettingsSave param_1, List<string> param_2, bool param_3 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_Method_Public_Void_SeeMusicSettingsSave_List_1_String_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06002605 RID: 9733 RVA: 0x000D5A04 File Offset: 0x000D3C04
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 105372, XrefRangeEnd = 105377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_PDM_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x06002606 RID: 9734 RVA: 0x000D5A5C File Offset: 0x000D3C5C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 105377, XrefRangeEnd = 105392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_13()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_Method_Private_Void_PDM_13, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06002607 RID: 9735 RVA: 0x000D5AA0 File Offset: 0x000D3CA0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 105392, XrefRangeEnd = 105394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Int32_PDM_0(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06002608 RID: 9736 RVA: 0x000D5AF4 File Offset: 0x000D3CF4
	// Note: this type is marked as 'beforefieldinit'.
	static SaveUI()
	{
		Il2CppClassPointerStore<SaveUI>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "SaveUI");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SaveUI>.NativeClassPtr);
		SaveUI.NativeFieldInfoPtr_Preferences = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, "Preferences");
		SaveUI.NativeFieldInfoPtr_settingsSaveList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, "settingsSaveList");
		SaveUI.NativeFieldInfoPtr_settingsSaveFiles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, "settingsSaveFiles");
		SaveUI.NativeFieldInfoPtr_SaveScrollerPanel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, "SaveScrollerPanel");
		SaveUI.NativeFieldInfoPtr_settingsOnList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, "settingsOnList");
		SaveUI.NativeFieldInfoPtr_settingsInSave = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, "settingsInSave");
		SaveUI.NativeFieldInfoPtr_SettingsSaveScroller = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, "SettingsSaveScroller");
		SaveUI.NativeFieldInfoPtr_SettingsSaveScrollbar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, "SettingsSaveScrollbar");
		SaveUI.NativeFieldInfoPtr_SettingsSaveScrollerController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, "SettingsSaveScrollerController");
		SaveUI.NativeFieldInfoPtr_selectedSettingsSaveIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, "selectedSettingsSaveIndex");
		SaveUI.NativeFieldInfoPtr_CurrentSave = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, "CurrentSave");
		SaveUI.NativeFieldInfoPtr_SeeMusicCellViewPreFab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, "SeeMusicCellViewPreFab");
		SaveUI.NativeFieldInfoPtr_SeeMusicCellViewSaveSettingsPreFab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, "SeeMusicCellViewSaveSettingsPreFab");
		SaveUI.NativeFieldInfoPtr_SceneSingleton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, "SceneSingleton");
		SaveUI.NativeFieldInfoPtr_UIManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, "UIManager");
		SaveUI.NativeFieldInfoPtr_MIDIControl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, "MIDIControl");
		SaveUI.NativeFieldInfoPtr_SaveSettingsCheckboxPanel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, "SaveSettingsCheckboxPanel");
		SaveUI.NativeFieldInfoPtr_MainButtons = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, "MainButtons");
		SaveUI.NativeFieldInfoPtr_NewSaveButtons = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, "NewSaveButtons");
		SaveUI.NativeFieldInfoPtr_SelectedSettingsToApply = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, "SelectedSettingsToApply");
		SaveUI.NativeFieldInfoPtr_TitleComponent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, "TitleComponent");
		SaveUI.NativeFieldInfoPtr_InSaveText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, "InSaveText");
		SaveUI.NativeFieldInfoPtr_CurrentText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, "CurrentText");
		SaveUI.NativeFieldInfoPtr_CreatingNewSave = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, "CreatingNewSave");
		SaveUI.NativeFieldInfoPtr_ToggleCallbacksOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, "ToggleCallbacksOn");
		SaveUI.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, "FGNPOCDBMFA");
		SaveUI.NativeMethodInfoPtr_ExportSettingsSaveFile_Public_Void_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669728);
		SaveUI.NativeMethodInfoPtr_Method_Private_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669729);
		SaveUI.NativeMethodInfoPtr_ApplyButtonAction_Public_Void_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669730);
		SaveUI.NativeMethodInfoPtr_Method_Private_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669731);
		SaveUI.NativeMethodInfoPtr_Method_Public_Il2CppStringArray_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669732);
		SaveUI.NativeMethodInfoPtr_Method_Public_Void_Boolean_Boolean_String_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669733);
		SaveUI.NativeMethodInfoPtr_Method_Private_Void_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669734);
		SaveUI.NativeMethodInfoPtr_Method_Public_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669735);
		SaveUI.NativeMethodInfoPtr_HandleImportedSave_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669736);
		SaveUI.NativeMethodInfoPtr_Update_Private_Void_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669737);
		SaveUI.NativeMethodInfoPtr_UpdateSelectedSettingsToApply_Public_Void_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669738);
		SaveUI.NativeMethodInfoPtr_ImportButtonAction_Public_Void_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669739);
		SaveUI.NativeMethodInfoPtr_ReloadScrollersAfterOneFrame_Public_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669740);
		SaveUI.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669741);
		SaveUI.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669742);
		SaveUI.NativeMethodInfoPtr_CloseSaveUIPanel_Public_Void_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669743);
		SaveUI.NativeMethodInfoPtr_ApplySaveSettings_Public_Void_SeeMusicSettingsSave_List_1_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669744);
		SaveUI.NativeMethodInfoPtr_Method_Public_Void_List_1_String_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669745);
		SaveUI.NativeMethodInfoPtr_Method_Public_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669746);
		SaveUI.NativeMethodInfoPtr_SettingsCheckboxTapped_Public_Void_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669747);
		SaveUI.NativeMethodInfoPtr_Method_Private_Void_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669748);
		SaveUI.NativeMethodInfoPtr_GetSavedVariables_Public_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669749);
		SaveUI.NativeMethodInfoPtr_OverwriteButtonAction_Public_Void_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669750);
		SaveUI.NativeMethodInfoPtr_Method_Public_Void_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669751);
		SaveUI.NativeMethodInfoPtr_Method_Public_Void_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669752);
		SaveUI.NativeMethodInfoPtr_Method_Public_Void_Boolean_Boolean_String_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669753);
		SaveUI.NativeMethodInfoPtr_Method_Public_Void_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669754);
		SaveUI.NativeMethodInfoPtr_Method_Private_Void_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669755);
		SaveUI.NativeMethodInfoPtr_LoadSettingsSaveFiles_Public_Void_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669756);
		SaveUI.NativeMethodInfoPtr_Method_Public_Void_String_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669757);
		SaveUI.NativeMethodInfoPtr__ctor_Public_Void_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669758);
		SaveUI.NativeMethodInfoPtr_Method_Private_Void_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669759);
		SaveUI.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669760);
		SaveUI.NativeMethodInfoPtr_Method_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669761);
		SaveUI.NativeMethodInfoPtr_Method_Private_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669762);
		SaveUI.NativeMethodInfoPtr_Method_Private_Void_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669763);
		SaveUI.NativeMethodInfoPtr_LoadSettingsSave_Public_Void_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669764);
		SaveUI.NativeMethodInfoPtr_DeleteButtonAction_Public_Void_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669765);
		SaveUI.NativeMethodInfoPtr_SaveSettings_Public_Void_Boolean_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669766);
		SaveUI.NativeMethodInfoPtr_SettingsSaveScrollerRowSelected_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669767);
		SaveUI.NativeMethodInfoPtr_ExportSettingsSaveFileAfterSave_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669768);
		SaveUI.NativeMethodInfoPtr_SetSaveInterface_Public_Void_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669769);
		SaveUI.NativeMethodInfoPtr_Method_Private_Void_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669770);
		SaveUI.NativeMethodInfoPtr_NewSaveButtonAction_Public_Void_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669771);
		SaveUI.NativeMethodInfoPtr_Method_Private_Void_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669772);
		SaveUI.NativeMethodInfoPtr_CategoryCheckboxTapped_Public_Void_List_1_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669773);
		SaveUI.NativeMethodInfoPtr_Method_Private_Void_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669774);
		SaveUI.NativeMethodInfoPtr_CreateScrollerControllers_Public_Void_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669775);
		SaveUI.NativeMethodInfoPtr_EditSaveFileAction_Public_Void_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669776);
		SaveUI.NativeMethodInfoPtr_Method_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669777);
		SaveUI.NativeMethodInfoPtr_ReloadScrollers_Public_Void_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669778);
		SaveUI.NativeMethodInfoPtr_Method_Public_Void_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669779);
		SaveUI.NativeMethodInfoPtr_UpdateSettingsOnList_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669780);
		SaveUI.NativeMethodInfoPtr_Method_Public_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669781);
		SaveUI.NativeMethodInfoPtr_SelectNoneSettingsAction_Public_Void_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669782);
		SaveUI.NativeMethodInfoPtr_Method_Public_Void_String_Boolean_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669783);
		SaveUI.NativeMethodInfoPtr_DeleteSettingsSaveFile_Public_Void_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669784);
		SaveUI.NativeMethodInfoPtr_UpdateSettingsInSave_Public_Void_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669785);
		SaveUI.NativeMethodInfoPtr_GetSaveIndex_Public_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669786);
		SaveUI.NativeMethodInfoPtr_Method_Private_Void_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669787);
		SaveUI.NativeMethodInfoPtr_CancelNewSaveAction_Public_Void_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669788);
		SaveUI.NativeMethodInfoPtr_Method_Public_Void_String_Boolean_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669789);
		SaveUI.NativeMethodInfoPtr_Method_Public_Void_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669790);
		SaveUI.NativeMethodInfoPtr_ExportButtonAction_Public_Void_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669791);
		SaveUI.NativeMethodInfoPtr_Method_Private_Void_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669792);
		SaveUI.NativeMethodInfoPtr_Start_Private_Void_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669793);
		SaveUI.NativeMethodInfoPtr_Method_Private_Void_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669794);
		SaveUI.NativeMethodInfoPtr_Awake_Private_Void_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669795);
		SaveUI.NativeMethodInfoPtr_SelectAllSettingsAction_Public_Void_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669796);
		SaveUI.NativeMethodInfoPtr_SaveButtonAction_Public_Void_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669797);
		SaveUI.NativeMethodInfoPtr_Method_Private_Void_PDM_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669798);
		SaveUI.NativeMethodInfoPtr_Method_Public_Void_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669799);
		SaveUI.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669800);
		SaveUI.NativeMethodInfoPtr_Method_Public_Int32_String_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669801);
		SaveUI.NativeMethodInfoPtr_NewSaveDialog_Public_Void_String_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669802);
		SaveUI.NativeMethodInfoPtr_Method_Public_Void_SeeMusicSettingsSave_List_1_String_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669803);
		SaveUI.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669804);
		SaveUI.NativeMethodInfoPtr_Method_Private_Void_PDM_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669805);
		SaveUI.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, 100669806);
	}

	// Token: 0x06002609 RID: 9737 RVA: 0x000057FC File Offset: 0x000039FC
	public SaveUI(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x1700068F RID: 1679
	// (get) Token: 0x0600260A RID: 9738 RVA: 0x000D6358 File Offset: 0x000D4558
	// (set) Token: 0x0600260B RID: 9739 RVA: 0x000D638C File Offset: 0x000D458C
	public unsafe Preferences Preferences
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_Preferences);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Preferences>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_Preferences), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000690 RID: 1680
	// (get) Token: 0x0600260C RID: 9740 RVA: 0x000D63B4 File Offset: 0x000D45B4
	// (set) Token: 0x0600260D RID: 9741 RVA: 0x000D63E8 File Offset: 0x000D45E8
	public unsafe List<ObjectPublicStDJDFStFBCoGGStInIIUnique> settingsSaveList
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_settingsSaveList);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ObjectPublicStDJDFStFBCoGGStInIIUnique>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_settingsSaveList), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000691 RID: 1681
	// (get) Token: 0x0600260E RID: 9742 RVA: 0x000D6410 File Offset: 0x000D4610
	// (set) Token: 0x0600260F RID: 9743 RVA: 0x000D6444 File Offset: 0x000D4644
	public unsafe List<string> settingsSaveFiles
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_settingsSaveFiles);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_settingsSaveFiles), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000692 RID: 1682
	// (get) Token: 0x06002610 RID: 9744 RVA: 0x000D646C File Offset: 0x000D466C
	// (set) Token: 0x06002611 RID: 9745 RVA: 0x000D64A0 File Offset: 0x000D46A0
	public unsafe GameObject SaveScrollerPanel
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_SaveScrollerPanel);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_SaveScrollerPanel), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000693 RID: 1683
	// (get) Token: 0x06002612 RID: 9746 RVA: 0x000D64C8 File Offset: 0x000D46C8
	// (set) Token: 0x06002613 RID: 9747 RVA: 0x000D64FC File Offset: 0x000D46FC
	public unsafe List<ObjectPublicStHIBoMDUnique> settingsOnList
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_settingsOnList);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ObjectPublicStHIBoMDUnique>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_settingsOnList), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000694 RID: 1684
	// (get) Token: 0x06002614 RID: 9748 RVA: 0x000D6524 File Offset: 0x000D4724
	// (set) Token: 0x06002615 RID: 9749 RVA: 0x000D6558 File Offset: 0x000D4758
	public unsafe List<string> settingsInSave
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_settingsInSave);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_settingsInSave), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000695 RID: 1685
	// (get) Token: 0x06002616 RID: 9750 RVA: 0x000D6580 File Offset: 0x000D4780
	// (set) Token: 0x06002617 RID: 9751 RVA: 0x000D65B4 File Offset: 0x000D47B4
	public unsafe GameObject SettingsSaveScroller
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_SettingsSaveScroller);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_SettingsSaveScroller), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000696 RID: 1686
	// (get) Token: 0x06002618 RID: 9752 RVA: 0x000D65DC File Offset: 0x000D47DC
	// (set) Token: 0x06002619 RID: 9753 RVA: 0x000D6610 File Offset: 0x000D4810
	public unsafe GameObject SettingsSaveScrollbar
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_SettingsSaveScrollbar);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_SettingsSaveScrollbar), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000697 RID: 1687
	// (get) Token: 0x0600261A RID: 9754 RVA: 0x000D6638 File Offset: 0x000D4838
	// (set) Token: 0x0600261B RID: 9755 RVA: 0x000D666C File Offset: 0x000D486C
	public unsafe SeeMusicScrollerController SettingsSaveScrollerController
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_SettingsSaveScrollerController);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<SeeMusicScrollerController>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_SettingsSaveScrollerController), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000698 RID: 1688
	// (get) Token: 0x0600261C RID: 9756 RVA: 0x000D6694 File Offset: 0x000D4894
	// (set) Token: 0x0600261D RID: 9757 RVA: 0x000D66BC File Offset: 0x000D48BC
	public unsafe int selectedSettingsSaveIndex
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_selectedSettingsSaveIndex);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_selectedSettingsSaveIndex)) = value;
		}
	}

	// Token: 0x17000699 RID: 1689
	// (get) Token: 0x0600261E RID: 9758 RVA: 0x000D66E0 File Offset: 0x000D48E0
	// (set) Token: 0x0600261F RID: 9759 RVA: 0x000D6714 File Offset: 0x000D4914
	public unsafe SeeMusicSettingsSave CurrentSave
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_CurrentSave);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<SeeMusicSettingsSave>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_CurrentSave), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700069A RID: 1690
	// (get) Token: 0x06002620 RID: 9760 RVA: 0x000D673C File Offset: 0x000D493C
	// (set) Token: 0x06002621 RID: 9761 RVA: 0x000D6770 File Offset: 0x000D4970
	public unsafe SeeMusicCellView SeeMusicCellViewPreFab
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_SeeMusicCellViewPreFab);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<SeeMusicCellView>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_SeeMusicCellViewPreFab), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700069B RID: 1691
	// (get) Token: 0x06002622 RID: 9762 RVA: 0x000D6798 File Offset: 0x000D4998
	// (set) Token: 0x06002623 RID: 9763 RVA: 0x000D67CC File Offset: 0x000D49CC
	public unsafe SeeMusicCellView SeeMusicCellViewSaveSettingsPreFab
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_SeeMusicCellViewSaveSettingsPreFab);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<SeeMusicCellView>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_SeeMusicCellViewSaveSettingsPreFab), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700069C RID: 1692
	// (get) Token: 0x06002624 RID: 9764 RVA: 0x000D67F4 File Offset: 0x000D49F4
	// (set) Token: 0x06002625 RID: 9765 RVA: 0x000D6828 File Offset: 0x000D4A28
	public unsafe SceneSingleton SceneSingleton
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_SceneSingleton);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneSingleton>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_SceneSingleton), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700069D RID: 1693
	// (get) Token: 0x06002626 RID: 9766 RVA: 0x000D6850 File Offset: 0x000D4A50
	// (set) Token: 0x06002627 RID: 9767 RVA: 0x000D6884 File Offset: 0x000D4A84
	public unsafe UIManager UIManager
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_UIManager);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<UIManager>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_UIManager), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700069E RID: 1694
	// (get) Token: 0x06002628 RID: 9768 RVA: 0x000D68AC File Offset: 0x000D4AAC
	// (set) Token: 0x06002629 RID: 9769 RVA: 0x000D68E0 File Offset: 0x000D4AE0
	public unsafe MIDIControl MIDIControl
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_MIDIControl);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MIDIControl>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_MIDIControl), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700069F RID: 1695
	// (get) Token: 0x0600262A RID: 9770 RVA: 0x000D6908 File Offset: 0x000D4B08
	// (set) Token: 0x0600262B RID: 9771 RVA: 0x000D693C File Offset: 0x000D4B3C
	public unsafe SaveSettingsCheckboxPanel SaveSettingsCheckboxPanel
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_SaveSettingsCheckboxPanel);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<SaveSettingsCheckboxPanel>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_SaveSettingsCheckboxPanel), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170006A0 RID: 1696
	// (get) Token: 0x0600262C RID: 9772 RVA: 0x000D6964 File Offset: 0x000D4B64
	// (set) Token: 0x0600262D RID: 9773 RVA: 0x000D6998 File Offset: 0x000D4B98
	public unsafe GameObject MainButtons
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_MainButtons);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_MainButtons), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170006A1 RID: 1697
	// (get) Token: 0x0600262E RID: 9774 RVA: 0x000D69C0 File Offset: 0x000D4BC0
	// (set) Token: 0x0600262F RID: 9775 RVA: 0x000D69F4 File Offset: 0x000D4BF4
	public unsafe GameObject NewSaveButtons
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_NewSaveButtons);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_NewSaveButtons), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170006A2 RID: 1698
	// (get) Token: 0x06002630 RID: 9776 RVA: 0x000D6A1C File Offset: 0x000D4C1C
	// (set) Token: 0x06002631 RID: 9777 RVA: 0x000D6A50 File Offset: 0x000D4C50
	public unsafe List<string> SelectedSettingsToApply
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_SelectedSettingsToApply);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_SelectedSettingsToApply), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170006A3 RID: 1699
	// (get) Token: 0x06002632 RID: 9778 RVA: 0x000D6A78 File Offset: 0x000D4C78
	// (set) Token: 0x06002633 RID: 9779 RVA: 0x000D6AAC File Offset: 0x000D4CAC
	public unsafe TextMeshProUGUI TitleComponent
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_TitleComponent);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_TitleComponent), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170006A4 RID: 1700
	// (get) Token: 0x06002634 RID: 9780 RVA: 0x000D6AD4 File Offset: 0x000D4CD4
	// (set) Token: 0x06002635 RID: 9781 RVA: 0x000D6B08 File Offset: 0x000D4D08
	public unsafe GameObject InSaveText
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_InSaveText);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_InSaveText), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170006A5 RID: 1701
	// (get) Token: 0x06002636 RID: 9782 RVA: 0x000D6B30 File Offset: 0x000D4D30
	// (set) Token: 0x06002637 RID: 9783 RVA: 0x000D6B64 File Offset: 0x000D4D64
	public unsafe GameObject CurrentText
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_CurrentText);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_CurrentText), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170006A6 RID: 1702
	// (get) Token: 0x06002638 RID: 9784 RVA: 0x000D6B8C File Offset: 0x000D4D8C
	// (set) Token: 0x06002639 RID: 9785 RVA: 0x000D6BB4 File Offset: 0x000D4DB4
	public unsafe bool CreatingNewSave
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_CreatingNewSave);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_CreatingNewSave)) = value;
		}
	}

	// Token: 0x170006A7 RID: 1703
	// (get) Token: 0x0600263A RID: 9786 RVA: 0x000D6BD8 File Offset: 0x000D4DD8
	// (set) Token: 0x0600263B RID: 9787 RVA: 0x000D6C00 File Offset: 0x000D4E00
	public unsafe bool ToggleCallbacksOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_ToggleCallbacksOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_ToggleCallbacksOn)) = value;
		}
	}

	// Token: 0x170006A8 RID: 1704
	// (get) Token: 0x0600263C RID: 9788 RVA: 0x000D6C24 File Offset: 0x000D4E24
	// (set) Token: 0x0600263D RID: 9789 RVA: 0x000D6C4D File Offset: 0x000D4E4D
	public unsafe string field_Private_String_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_field_Private_String_0);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x04001F59 RID: 8025
	private static readonly IntPtr NativeFieldInfoPtr_Preferences;

	// Token: 0x04001F5A RID: 8026
	private static readonly IntPtr NativeFieldInfoPtr_settingsSaveList;

	// Token: 0x04001F5B RID: 8027
	private static readonly IntPtr NativeFieldInfoPtr_settingsSaveFiles;

	// Token: 0x04001F5C RID: 8028
	private static readonly IntPtr NativeFieldInfoPtr_SaveScrollerPanel;

	// Token: 0x04001F5D RID: 8029
	private static readonly IntPtr NativeFieldInfoPtr_settingsOnList;

	// Token: 0x04001F5E RID: 8030
	private static readonly IntPtr NativeFieldInfoPtr_settingsInSave;

	// Token: 0x04001F5F RID: 8031
	private static readonly IntPtr NativeFieldInfoPtr_SettingsSaveScroller;

	// Token: 0x04001F60 RID: 8032
	private static readonly IntPtr NativeFieldInfoPtr_SettingsSaveScrollbar;

	// Token: 0x04001F61 RID: 8033
	private static readonly IntPtr NativeFieldInfoPtr_SettingsSaveScrollerController;

	// Token: 0x04001F62 RID: 8034
	private static readonly IntPtr NativeFieldInfoPtr_selectedSettingsSaveIndex;

	// Token: 0x04001F63 RID: 8035
	private static readonly IntPtr NativeFieldInfoPtr_CurrentSave;

	// Token: 0x04001F64 RID: 8036
	private static readonly IntPtr NativeFieldInfoPtr_SeeMusicCellViewPreFab;

	// Token: 0x04001F65 RID: 8037
	private static readonly IntPtr NativeFieldInfoPtr_SeeMusicCellViewSaveSettingsPreFab;

	// Token: 0x04001F66 RID: 8038
	private static readonly IntPtr NativeFieldInfoPtr_SceneSingleton;

	// Token: 0x04001F67 RID: 8039
	private static readonly IntPtr NativeFieldInfoPtr_UIManager;

	// Token: 0x04001F68 RID: 8040
	private static readonly IntPtr NativeFieldInfoPtr_MIDIControl;

	// Token: 0x04001F69 RID: 8041
	private static readonly IntPtr NativeFieldInfoPtr_SaveSettingsCheckboxPanel;

	// Token: 0x04001F6A RID: 8042
	private static readonly IntPtr NativeFieldInfoPtr_MainButtons;

	// Token: 0x04001F6B RID: 8043
	private static readonly IntPtr NativeFieldInfoPtr_NewSaveButtons;

	// Token: 0x04001F6C RID: 8044
	private static readonly IntPtr NativeFieldInfoPtr_SelectedSettingsToApply;

	// Token: 0x04001F6D RID: 8045
	private static readonly IntPtr NativeFieldInfoPtr_TitleComponent;

	// Token: 0x04001F6E RID: 8046
	private static readonly IntPtr NativeFieldInfoPtr_InSaveText;

	// Token: 0x04001F6F RID: 8047
	private static readonly IntPtr NativeFieldInfoPtr_CurrentText;

	// Token: 0x04001F70 RID: 8048
	private static readonly IntPtr NativeFieldInfoPtr_CreatingNewSave;

	// Token: 0x04001F71 RID: 8049
	private static readonly IntPtr NativeFieldInfoPtr_ToggleCallbacksOn;

	// Token: 0x04001F72 RID: 8050
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

	// Token: 0x04001F73 RID: 8051
	private static readonly IntPtr NativeMethodInfoPtr_ExportSettingsSaveFile_Public_Void_3;

	// Token: 0x04001F74 RID: 8052
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_0;

	// Token: 0x04001F75 RID: 8053
	private static readonly IntPtr NativeMethodInfoPtr_ApplyButtonAction_Public_Void_3;

	// Token: 0x04001F76 RID: 8054
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_1;

	// Token: 0x04001F77 RID: 8055
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Il2CppStringArray_PDM_0;

	// Token: 0x04001F78 RID: 8056
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_Boolean_String_PDM_0;

	// Token: 0x04001F79 RID: 8057
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_2;

	// Token: 0x04001F7A RID: 8058
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_0;

	// Token: 0x04001F7B RID: 8059
	private static readonly IntPtr NativeMethodInfoPtr_HandleImportedSave_Public_Void_String_0;

	// Token: 0x04001F7C RID: 8060
	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_3;

	// Token: 0x04001F7D RID: 8061
	private static readonly IntPtr NativeMethodInfoPtr_UpdateSelectedSettingsToApply_Public_Void_3;

	// Token: 0x04001F7E RID: 8062
	private static readonly IntPtr NativeMethodInfoPtr_ImportButtonAction_Public_Void_3;

	// Token: 0x04001F7F RID: 8063
	private static readonly IntPtr NativeMethodInfoPtr_ReloadScrollersAfterOneFrame_Public_IEnumerator_0;

	// Token: 0x04001F80 RID: 8064
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_0;

	// Token: 0x04001F81 RID: 8065
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_0;

	// Token: 0x04001F82 RID: 8066
	private static readonly IntPtr NativeMethodInfoPtr_CloseSaveUIPanel_Public_Void_3;

	// Token: 0x04001F83 RID: 8067
	private static readonly IntPtr NativeMethodInfoPtr_ApplySaveSettings_Public_Void_SeeMusicSettingsSave_List_1_String_Boolean_0;

	// Token: 0x04001F84 RID: 8068
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_List_1_String_Boolean_PDM_0;

	// Token: 0x04001F85 RID: 8069
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_1;

	// Token: 0x04001F86 RID: 8070
	private static readonly IntPtr NativeMethodInfoPtr_SettingsCheckboxTapped_Public_Void_String_Boolean_0;

	// Token: 0x04001F87 RID: 8071
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_3;

	// Token: 0x04001F88 RID: 8072
	private static readonly IntPtr NativeMethodInfoPtr_GetSavedVariables_Public_Il2CppStringArray_0;

	// Token: 0x04001F89 RID: 8073
	private static readonly IntPtr NativeMethodInfoPtr_OverwriteButtonAction_Public_Void_3;

	// Token: 0x04001F8A RID: 8074
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_2;

	// Token: 0x04001F8B RID: 8075
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_3;

	// Token: 0x04001F8C RID: 8076
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_Boolean_String_PDM_1;

	// Token: 0x04001F8D RID: 8077
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_4;

	// Token: 0x04001F8E RID: 8078
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_4;

	// Token: 0x04001F8F RID: 8079
	private static readonly IntPtr NativeMethodInfoPtr_LoadSettingsSaveFiles_Public_Void_3;

	// Token: 0x04001F90 RID: 8080
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_Boolean_PDM_0;

	// Token: 0x04001F91 RID: 8081
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_3;

	// Token: 0x04001F92 RID: 8082
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_5;

	// Token: 0x04001F93 RID: 8083
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_1;

	// Token: 0x04001F94 RID: 8084
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_0;

	// Token: 0x04001F95 RID: 8085
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_1;

	// Token: 0x04001F96 RID: 8086
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_6;

	// Token: 0x04001F97 RID: 8087
	private static readonly IntPtr NativeMethodInfoPtr_LoadSettingsSave_Public_Void_3;

	// Token: 0x04001F98 RID: 8088
	private static readonly IntPtr NativeMethodInfoPtr_DeleteButtonAction_Public_Void_3;

	// Token: 0x04001F99 RID: 8089
	private static readonly IntPtr NativeMethodInfoPtr_SaveSettings_Public_Void_Boolean_Boolean_String_0;

	// Token: 0x04001F9A RID: 8090
	private static readonly IntPtr NativeMethodInfoPtr_SettingsSaveScrollerRowSelected_Public_Void_Int32_0;

	// Token: 0x04001F9B RID: 8091
	private static readonly IntPtr NativeMethodInfoPtr_ExportSettingsSaveFileAfterSave_Public_Void_String_0;

	// Token: 0x04001F9C RID: 8092
	private static readonly IntPtr NativeMethodInfoPtr_SetSaveInterface_Public_Void_3;

	// Token: 0x04001F9D RID: 8093
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_7;

	// Token: 0x04001F9E RID: 8094
	private static readonly IntPtr NativeMethodInfoPtr_NewSaveButtonAction_Public_Void_3;

	// Token: 0x04001F9F RID: 8095
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_8;

	// Token: 0x04001FA0 RID: 8096
	private static readonly IntPtr NativeMethodInfoPtr_CategoryCheckboxTapped_Public_Void_List_1_String_Boolean_0;

	// Token: 0x04001FA1 RID: 8097
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_9;

	// Token: 0x04001FA2 RID: 8098
	private static readonly IntPtr NativeMethodInfoPtr_CreateScrollerControllers_Public_Void_3;

	// Token: 0x04001FA3 RID: 8099
	private static readonly IntPtr NativeMethodInfoPtr_EditSaveFileAction_Public_Void_3;

	// Token: 0x04001FA4 RID: 8100
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_0;

	// Token: 0x04001FA5 RID: 8101
	private static readonly IntPtr NativeMethodInfoPtr_ReloadScrollers_Public_Void_3;

	// Token: 0x04001FA6 RID: 8102
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_5;

	// Token: 0x04001FA7 RID: 8103
	private static readonly IntPtr NativeMethodInfoPtr_UpdateSettingsOnList_Public_Void_Boolean_0;

	// Token: 0x04001FA8 RID: 8104
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_1;

	// Token: 0x04001FA9 RID: 8105
	private static readonly IntPtr NativeMethodInfoPtr_SelectNoneSettingsAction_Public_Void_3;

	// Token: 0x04001FAA RID: 8106
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_Boolean_Boolean_PDM_0;

	// Token: 0x04001FAB RID: 8107
	private static readonly IntPtr NativeMethodInfoPtr_DeleteSettingsSaveFile_Public_Void_3;

	// Token: 0x04001FAC RID: 8108
	private static readonly IntPtr NativeMethodInfoPtr_UpdateSettingsInSave_Public_Void_3;

	// Token: 0x04001FAD RID: 8109
	private static readonly IntPtr NativeMethodInfoPtr_GetSaveIndex_Public_Int32_String_0;

	// Token: 0x04001FAE RID: 8110
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_2;

	// Token: 0x04001FAF RID: 8111
	private static readonly IntPtr NativeMethodInfoPtr_CancelNewSaveAction_Public_Void_3;

	// Token: 0x04001FB0 RID: 8112
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_Boolean_PDM_1;

	// Token: 0x04001FB1 RID: 8113
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_2;

	// Token: 0x04001FB2 RID: 8114
	private static readonly IntPtr NativeMethodInfoPtr_ExportButtonAction_Public_Void_3;

	// Token: 0x04001FB3 RID: 8115
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_10;

	// Token: 0x04001FB4 RID: 8116
	private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_3;

	// Token: 0x04001FB5 RID: 8117
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_11;

	// Token: 0x04001FB6 RID: 8118
	private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_3;

	// Token: 0x04001FB7 RID: 8119
	private static readonly IntPtr NativeMethodInfoPtr_SelectAllSettingsAction_Public_Void_3;

	// Token: 0x04001FB8 RID: 8120
	private static readonly IntPtr NativeMethodInfoPtr_SaveButtonAction_Public_Void_3;

	// Token: 0x04001FB9 RID: 8121
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_12;

	// Token: 0x04001FBA RID: 8122
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_6;

	// Token: 0x04001FBB RID: 8123
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_2;

	// Token: 0x04001FBC RID: 8124
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_String_PDM_0;

	// Token: 0x04001FBD RID: 8125
	private static readonly IntPtr NativeMethodInfoPtr_NewSaveDialog_Public_Void_String_Boolean_Boolean_0;

	// Token: 0x04001FBE RID: 8126
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_SeeMusicSettingsSave_List_1_String_Boolean_PDM_0;

	// Token: 0x04001FBF RID: 8127
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_3;

	// Token: 0x04001FC0 RID: 8128
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_13;

	// Token: 0x04001FC1 RID: 8129
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_0;

	// Token: 0x020000DE RID: 222
	[ObfuscatedName("SaveUI/BGANKLALCNA")]
	public sealed class ObjectNPrivateSealedBoovSaUnique : global::Il2CppSystem.Object
	{
		// Token: 0x0600263E RID: 9790 RVA: 0x000D6C74 File Offset: 0x000D4E74
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedBoovSaUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SaveUI.ObjectNPrivateSealedBoovSaUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.ObjectNPrivateSealedBoovSaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600263F RID: 9791 RVA: 0x000D6CC0 File Offset: 0x000D4EC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 103698, XrefRangeEnd = 103707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Internal_Void_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.ObjectNPrivateSealedBoovSaUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002640 RID: 9792 RVA: 0x000D6D04 File Offset: 0x000D4F04
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedBoovSaUnique()
		{
			Il2CppClassPointerStore<SaveUI.ObjectNPrivateSealedBoovSaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, "BGANKLALCNA");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SaveUI.ObjectNPrivateSealedBoovSaUnique>.NativeClassPtr);
			SaveUI.ObjectNPrivateSealedBoovSaUnique.NativeFieldInfoPtr_overwrite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SaveUI.ObjectNPrivateSealedBoovSaUnique>.NativeClassPtr, "overwrite");
			SaveUI.ObjectNPrivateSealedBoovSaUnique.NativeFieldInfoPtr_field_Public_SaveUI_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SaveUI.ObjectNPrivateSealedBoovSaUnique>.NativeClassPtr, "<>4__this");
			SaveUI.ObjectNPrivateSealedBoovSaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI.ObjectNPrivateSealedBoovSaUnique>.NativeClassPtr, 100669807);
			SaveUI.ObjectNPrivateSealedBoovSaUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI.ObjectNPrivateSealedBoovSaUnique>.NativeClassPtr, 100669808);
		}

		// Token: 0x06002641 RID: 9793 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedBoovSaUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170006A9 RID: 1705
		// (get) Token: 0x06002642 RID: 9794 RVA: 0x000D6D80 File Offset: 0x000D4F80
		// (set) Token: 0x06002643 RID: 9795 RVA: 0x000D6DA8 File Offset: 0x000D4FA8
		public unsafe bool overwrite
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.ObjectNPrivateSealedBoovSaUnique.NativeFieldInfoPtr_overwrite);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.ObjectNPrivateSealedBoovSaUnique.NativeFieldInfoPtr_overwrite)) = value;
			}
		}

		// Token: 0x170006AA RID: 1706
		// (get) Token: 0x06002644 RID: 9796 RVA: 0x000D6DCC File Offset: 0x000D4FCC
		// (set) Token: 0x06002645 RID: 9797 RVA: 0x000D6E00 File Offset: 0x000D5000
		public unsafe SaveUI field_Public_SaveUI_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.ObjectNPrivateSealedBoovSaUnique.NativeFieldInfoPtr_field_Public_SaveUI_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SaveUI>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.ObjectNPrivateSealedBoovSaUnique.NativeFieldInfoPtr_field_Public_SaveUI_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001FC2 RID: 8130
		private static readonly IntPtr NativeFieldInfoPtr_overwrite;

		// Token: 0x04001FC3 RID: 8131
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_SaveUI_0;

		// Token: 0x04001FC4 RID: 8132
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001FC5 RID: 8133
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Void_PDM_0;
	}

	// Token: 0x020000DF RID: 223
	[ObfuscatedName("SaveUI/<>c")]
	[Serializable]
	public sealed class ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique : global::Il2CppSystem.Object
	{
		// Token: 0x06002646 RID: 9798 RVA: 0x000D6E28 File Offset: 0x000D5028
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SaveUI.ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002647 RID: 9799 RVA: 0x000D6E74 File Offset: 0x000D5074
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 103707, XrefRangeEnd = 103727, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Internal_Void_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002648 RID: 9800 RVA: 0x000D6EB8 File Offset: 0x000D50B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 103727, XrefRangeEnd = 103736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Internal_Void_PDM_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002649 RID: 9801 RVA: 0x000D6EFC File Offset: 0x000D50FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Internal_Void_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique.NativeMethodInfoPtr_Method_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600264A RID: 9802 RVA: 0x000D6F40 File Offset: 0x000D5140
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 103736, XrefRangeEnd = 103737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string Method_Internal_String_FileInfo_PDM_0(FileInfo f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(f);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique.NativeMethodInfoPtr_Method_Internal_String_FileInfo_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600264B RID: 9803 RVA: 0x000D6FA4 File Offset: 0x000D51A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Internal_Void_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique.NativeMethodInfoPtr_Method_Internal_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600264C RID: 9804 RVA: 0x000D6FE8 File Offset: 0x000D51E8
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique()
		{
			Il2CppClassPointerStore<SaveUI.ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, "<>c");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SaveUI.ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique>.NativeClassPtr);
			SaveUI.ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SaveUI.ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique>.NativeClassPtr, "<>9");
			SaveUI.ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique.NativeFieldInfoPtr___9__37_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SaveUI.ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique>.NativeClassPtr, "<>9__37_0");
			SaveUI.ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique.NativeFieldInfoPtr___9__48_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SaveUI.ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique>.NativeClassPtr, "<>9__48_0");
			SaveUI.ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique.NativeFieldInfoPtr___9__55_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SaveUI.ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique>.NativeClassPtr, "<>9__55_0");
			SaveUI.ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique.NativeFieldInfoPtr___9__56_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SaveUI.ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique>.NativeClassPtr, "<>9__56_0");
			SaveUI.ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique.NativeFieldInfoPtr___9__56_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SaveUI.ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique>.NativeClassPtr, "<>9__56_1");
			SaveUI.ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI.ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique>.NativeClassPtr, 100669809);
			SaveUI.ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI.ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique>.NativeClassPtr, 100669810);
			SaveUI.ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI.ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique>.NativeClassPtr, 100669811);
			SaveUI.ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique.NativeMethodInfoPtr_Method_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI.ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique>.NativeClassPtr, 100669813);
			SaveUI.ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique.NativeMethodInfoPtr_Method_Internal_String_FileInfo_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI.ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique>.NativeClassPtr, 100669814);
			SaveUI.ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique.NativeMethodInfoPtr_Method_Internal_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI.ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique>.NativeClassPtr, 100669815);
		}

		// Token: 0x0600264D RID: 9805 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170006AB RID: 1707
		// (get) Token: 0x0600264E RID: 9806 RVA: 0x000D7104 File Offset: 0x000D5304
		// (set) Token: 0x0600264F RID: 9807 RVA: 0x000D712F File Offset: 0x000D532F
		public unsafe static SaveUI.ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique __9
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SaveUI.ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SaveUI.ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SaveUI.ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006AC RID: 1708
		// (get) Token: 0x06002650 RID: 9808 RVA: 0x000D7144 File Offset: 0x000D5344
		// (set) Token: 0x06002651 RID: 9809 RVA: 0x000D716F File Offset: 0x000D536F
		public unsafe static UnityAction __9__37_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SaveUI.ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique.NativeFieldInfoPtr___9__37_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityAction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SaveUI.ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique.NativeFieldInfoPtr___9__37_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006AD RID: 1709
		// (get) Token: 0x06002652 RID: 9810 RVA: 0x000D7184 File Offset: 0x000D5384
		// (set) Token: 0x06002653 RID: 9811 RVA: 0x000D71AF File Offset: 0x000D53AF
		public unsafe static UnityAction __9__48_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SaveUI.ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique.NativeFieldInfoPtr___9__48_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityAction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SaveUI.ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique.NativeFieldInfoPtr___9__48_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006AE RID: 1710
		// (get) Token: 0x06002654 RID: 9812 RVA: 0x000D71C4 File Offset: 0x000D53C4
		// (set) Token: 0x06002655 RID: 9813 RVA: 0x000D71EF File Offset: 0x000D53EF
		public unsafe static Func<FileInfo, string> __9__55_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SaveUI.ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique.NativeFieldInfoPtr___9__55_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<FileInfo, string>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SaveUI.ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique.NativeFieldInfoPtr___9__55_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006AF RID: 1711
		// (get) Token: 0x06002656 RID: 9814 RVA: 0x000D7204 File Offset: 0x000D5404
		// (set) Token: 0x06002657 RID: 9815 RVA: 0x000D722F File Offset: 0x000D542F
		public unsafe static UnityAction __9__56_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SaveUI.ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique.NativeFieldInfoPtr___9__56_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityAction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SaveUI.ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique.NativeFieldInfoPtr___9__56_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006B0 RID: 1712
		// (get) Token: 0x06002658 RID: 9816 RVA: 0x000D7244 File Offset: 0x000D5444
		// (set) Token: 0x06002659 RID: 9817 RVA: 0x000D726F File Offset: 0x000D546F
		public unsafe static UnityAction __9__56_1
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SaveUI.ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique.NativeFieldInfoPtr___9__56_1, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityAction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SaveUI.ObjectCompilerGeneratedNPrivateSealedObUnFuUn2FiStUnUnUnique.NativeFieldInfoPtr___9__56_1, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001FC6 RID: 8134
		private static readonly IntPtr NativeFieldInfoPtr___9;

		// Token: 0x04001FC7 RID: 8135
		private static readonly IntPtr NativeFieldInfoPtr___9__37_0;

		// Token: 0x04001FC8 RID: 8136
		private static readonly IntPtr NativeFieldInfoPtr___9__48_0;

		// Token: 0x04001FC9 RID: 8137
		private static readonly IntPtr NativeFieldInfoPtr___9__55_0;

		// Token: 0x04001FCA RID: 8138
		private static readonly IntPtr NativeFieldInfoPtr___9__56_0;

		// Token: 0x04001FCB RID: 8139
		private static readonly IntPtr NativeFieldInfoPtr___9__56_1;

		// Token: 0x04001FCC RID: 8140
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001FCD RID: 8141
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Void_PDM_0;

		// Token: 0x04001FCE RID: 8142
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Void_PDM_1;

		// Token: 0x04001FCF RID: 8143
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Void_0;

		// Token: 0x04001FD0 RID: 8144
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_String_FileInfo_PDM_0;

		// Token: 0x04001FD1 RID: 8145
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Void_1;
	}

	// Token: 0x020000E0 RID: 224
	[ObfuscatedName("SaveUI/LJBGGMJDLJM")]
	public sealed class ObjectNPrivateSealedSaSeseLi1StSeUnique : global::Il2CppSystem.Object
	{
		// Token: 0x0600265A RID: 9818 RVA: 0x000D7284 File Offset: 0x000D5484
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedSaSeseLi1StSeUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SaveUI.ObjectNPrivateSealedSaSeseLi1StSeUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.ObjectNPrivateSealedSaSeseLi1StSeUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600265B RID: 9819 RVA: 0x000D72D0 File Offset: 0x000D54D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 103737, XrefRangeEnd = 103741, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Internal_Void_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.ObjectNPrivateSealedSaSeseLi1StSeUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600265C RID: 9820 RVA: 0x000D7314 File Offset: 0x000D5514
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedSaSeseLi1StSeUnique()
		{
			Il2CppClassPointerStore<SaveUI.ObjectNPrivateSealedSaSeseLi1StSeUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, "LJBGGMJDLJM");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SaveUI.ObjectNPrivateSealedSaSeseLi1StSeUnique>.NativeClassPtr);
			SaveUI.ObjectNPrivateSealedSaSeseLi1StSeUnique.NativeFieldInfoPtr_field_Public_SaveUI_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SaveUI.ObjectNPrivateSealedSaSeseLi1StSeUnique>.NativeClassPtr, "<>4__this");
			SaveUI.ObjectNPrivateSealedSaSeseLi1StSeUnique.NativeFieldInfoPtr_settingsSave = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SaveUI.ObjectNPrivateSealedSaSeseLi1StSeUnique>.NativeClassPtr, "settingsSave");
			SaveUI.ObjectNPrivateSealedSaSeseLi1StSeUnique.NativeFieldInfoPtr_SettingsToApply = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SaveUI.ObjectNPrivateSealedSaSeseLi1StSeUnique>.NativeClassPtr, "SettingsToApply");
			SaveUI.ObjectNPrivateSealedSaSeseLi1StSeUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI.ObjectNPrivateSealedSaSeseLi1StSeUnique>.NativeClassPtr, 100669816);
			SaveUI.ObjectNPrivateSealedSaSeseLi1StSeUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI.ObjectNPrivateSealedSaSeseLi1StSeUnique>.NativeClassPtr, 100669817);
		}

		// Token: 0x0600265D RID: 9821 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedSaSeseLi1StSeUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170006B1 RID: 1713
		// (get) Token: 0x0600265E RID: 9822 RVA: 0x000D73A4 File Offset: 0x000D55A4
		// (set) Token: 0x0600265F RID: 9823 RVA: 0x000D73D8 File Offset: 0x000D55D8
		public unsafe SaveUI field_Public_SaveUI_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.ObjectNPrivateSealedSaSeseLi1StSeUnique.NativeFieldInfoPtr_field_Public_SaveUI_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SaveUI>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.ObjectNPrivateSealedSaSeseLi1StSeUnique.NativeFieldInfoPtr_field_Public_SaveUI_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006B2 RID: 1714
		// (get) Token: 0x06002660 RID: 9824 RVA: 0x000D7400 File Offset: 0x000D5600
		// (set) Token: 0x06002661 RID: 9825 RVA: 0x000D7434 File Offset: 0x000D5634
		public unsafe SeeMusicSettingsSave settingsSave
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.ObjectNPrivateSealedSaSeseLi1StSeUnique.NativeFieldInfoPtr_settingsSave);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SeeMusicSettingsSave>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.ObjectNPrivateSealedSaSeseLi1StSeUnique.NativeFieldInfoPtr_settingsSave), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006B3 RID: 1715
		// (get) Token: 0x06002662 RID: 9826 RVA: 0x000D745C File Offset: 0x000D565C
		// (set) Token: 0x06002663 RID: 9827 RVA: 0x000D7490 File Offset: 0x000D5690
		public unsafe List<string> SettingsToApply
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.ObjectNPrivateSealedSaSeseLi1StSeUnique.NativeFieldInfoPtr_SettingsToApply);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.ObjectNPrivateSealedSaSeseLi1StSeUnique.NativeFieldInfoPtr_SettingsToApply), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001FD2 RID: 8146
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_SaveUI_0;

		// Token: 0x04001FD3 RID: 8147
		private static readonly IntPtr NativeFieldInfoPtr_settingsSave;

		// Token: 0x04001FD4 RID: 8148
		private static readonly IntPtr NativeFieldInfoPtr_SettingsToApply;

		// Token: 0x04001FD5 RID: 8149
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001FD6 RID: 8150
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Void_PDM_0;
	}

	// Token: 0x020000E1 RID: 225
	[ObfuscatedName("SaveUI/KGHMNCMDLIH")]
	public sealed class ObjectNPrivateSealedStsUnique : global::Il2CppSystem.Object
	{
		// Token: 0x06002664 RID: 9828 RVA: 0x000D74B8 File Offset: 0x000D56B8
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedStsUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SaveUI.ObjectNPrivateSealedStsUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.ObjectNPrivateSealedStsUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002665 RID: 9829 RVA: 0x000D7504 File Offset: 0x000D5704
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 103741, XrefRangeEnd = 103762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string Method_Internal_String_Char_Int32_PDM_0(char x, int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.ObjectNPrivateSealedStsUnique.NativeMethodInfoPtr_Method_Internal_String_Char_Int32_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06002666 RID: 9830 RVA: 0x000D7574 File Offset: 0x000D5774
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedStsUnique()
		{
			Il2CppClassPointerStore<SaveUI.ObjectNPrivateSealedStsUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, "KGHMNCMDLIH");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SaveUI.ObjectNPrivateSealedStsUnique>.NativeClassPtr);
			SaveUI.ObjectNPrivateSealedStsUnique.NativeFieldInfoPtr_s = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SaveUI.ObjectNPrivateSealedStsUnique>.NativeClassPtr, "s");
			SaveUI.ObjectNPrivateSealedStsUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI.ObjectNPrivateSealedStsUnique>.NativeClassPtr, 100669818);
			SaveUI.ObjectNPrivateSealedStsUnique.NativeMethodInfoPtr_Method_Internal_String_Char_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI.ObjectNPrivateSealedStsUnique>.NativeClassPtr, 100669819);
		}

		// Token: 0x06002667 RID: 9831 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedStsUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170006B4 RID: 1716
		// (get) Token: 0x06002668 RID: 9832 RVA: 0x000D75DC File Offset: 0x000D57DC
		// (set) Token: 0x06002669 RID: 9833 RVA: 0x000D7605 File Offset: 0x000D5805
		public unsafe string s
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.ObjectNPrivateSealedStsUnique.NativeFieldInfoPtr_s);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.ObjectNPrivateSealedStsUnique.NativeFieldInfoPtr_s), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04001FD7 RID: 8151
		private static readonly IntPtr NativeFieldInfoPtr_s;

		// Token: 0x04001FD8 RID: 8152
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001FD9 RID: 8153
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_String_Char_Int32_PDM_0;
	}

	// Token: 0x020000E2 RID: 226
	[ObfuscatedName("SaveUI/EOOPJMHFANM")]
	public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSaObObUnique : global::Il2CppSystem.Object
	{
		// Token: 0x0600266A RID: 9834 RVA: 0x000D762C File Offset: 0x000D582C
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSaObObUnique(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SaveUI.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSaObObUnique>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSaObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600266B RID: 9835 RVA: 0x000D768C File Offset: 0x000D588C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSaObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600266C RID: 9836 RVA: 0x000D76D0 File Offset: 0x000D58D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 103762, XrefRangeEnd = 103767, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSaObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170006B8 RID: 1720
		// (get) Token: 0x0600266D RID: 9837 RVA: 0x000D7720 File Offset: 0x000D5920
		public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSaObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600266E RID: 9838 RVA: 0x000D7778 File Offset: 0x000D5978
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 103767, XrefRangeEnd = 103773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSaObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170006B9 RID: 1721
		// (get) Token: 0x0600266F RID: 9839 RVA: 0x000D77BC File Offset: 0x000D59BC
		public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveUI.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSaObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x06002670 RID: 9840 RVA: 0x000D7814 File Offset: 0x000D5A14
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSaObObUnique()
		{
			Il2CppClassPointerStore<SaveUI.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSaObObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SaveUI>.NativeClassPtr, "EOOPJMHFANM");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SaveUI.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSaObObUnique>.NativeClassPtr);
			SaveUI.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSaObObUnique.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SaveUI.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSaObObUnique>.NativeClassPtr, "<>1__state");
			SaveUI.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSaObObUnique.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SaveUI.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSaObObUnique>.NativeClassPtr, "<>2__current");
			SaveUI.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSaObObUnique.NativeFieldInfoPtr_field_Public_SaveUI_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SaveUI.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSaObObUnique>.NativeClassPtr, "<>4__this");
			SaveUI.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSaObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSaObObUnique>.NativeClassPtr, 100669820);
			SaveUI.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSaObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSaObObUnique>.NativeClassPtr, 100669821);
			SaveUI.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSaObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSaObObUnique>.NativeClassPtr, 100669822);
			SaveUI.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSaObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSaObObUnique>.NativeClassPtr, 100669823);
			SaveUI.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSaObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSaObObUnique>.NativeClassPtr, 100669824);
			SaveUI.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSaObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveUI.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSaObObUnique>.NativeClassPtr, 100669825);
		}

		// Token: 0x06002671 RID: 9841 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSaObObUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170006B5 RID: 1717
		// (get) Token: 0x06002672 RID: 9842 RVA: 0x000D78F4 File Offset: 0x000D5AF4
		// (set) Token: 0x06002673 RID: 9843 RVA: 0x000D791C File Offset: 0x000D5B1C
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSaObObUnique.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSaObObUnique.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x170006B6 RID: 1718
		// (get) Token: 0x06002674 RID: 9844 RVA: 0x000D7940 File Offset: 0x000D5B40
		// (set) Token: 0x06002675 RID: 9845 RVA: 0x000D7974 File Offset: 0x000D5B74
		public unsafe global::Il2CppSystem.Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSaObObUnique.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSaObObUnique.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006B7 RID: 1719
		// (get) Token: 0x06002676 RID: 9846 RVA: 0x000D799C File Offset: 0x000D5B9C
		// (set) Token: 0x06002677 RID: 9847 RVA: 0x000D79D0 File Offset: 0x000D5BD0
		public unsafe SaveUI field_Public_SaveUI_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSaObObUnique.NativeFieldInfoPtr_field_Public_SaveUI_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SaveUI>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SaveUI.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObSaObObUnique.NativeFieldInfoPtr_field_Public_SaveUI_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001FDA RID: 8154
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04001FDB RID: 8155
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x04001FDC RID: 8156
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_SaveUI_0;

		// Token: 0x04001FDD RID: 8157
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04001FDE RID: 8158
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x04001FDF RID: 8159
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x04001FE0 RID: 8160
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x04001FE1 RID: 8161
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x04001FE2 RID: 8162
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
	}
}
