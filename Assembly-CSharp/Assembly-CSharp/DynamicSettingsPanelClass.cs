using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200001E RID: 30
public class DynamicSettingsPanelClass : MonoBehaviour
{
	// Token: 0x060004AF RID: 1199 RVA: 0x0001B610 File Offset: 0x00019810
	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 23869, RefRangeEnd = 23875, XrefRangeStart = 23854, XrefRangeEnd = 23869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_String_PDM_0(string param_1, string param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_String_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004B0 RID: 1200 RVA: 0x0001B684 File Offset: 0x00019884
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 23916, RefRangeEnd = 23917, XrefRangeStart = 23875, XrefRangeEnd = 23916, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_GameObject_String_PDM_0(string param_1, GameObject param_2, string param_3 = "")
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004B1 RID: 1201 RVA: 0x0001B710 File Offset: 0x00019910
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 23958, RefRangeEnd = 23959, XrefRangeStart = 23917, XrefRangeEnd = 23958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_GameObject_String_PDM_1(string param_1, GameObject param_2, string param_3 = "")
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004B2 RID: 1202 RVA: 0x0001B79C File Offset: 0x0001999C
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 24444, RefRangeEnd = 24447, XrefRangeStart = 23959, XrefRangeEnd = 24444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CreateControls()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_CreateControls_Public_Void_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004B3 RID: 1203 RVA: 0x0001B7E0 File Offset: 0x000199E0
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 24488, RefRangeEnd = 24489, XrefRangeStart = 24447, XrefRangeEnd = 24488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_GameObject_String_PDM_2(string param_1, GameObject param_2, string param_3 = "")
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004B4 RID: 1204 RVA: 0x0001B86C File Offset: 0x00019A6C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 24535, RefRangeEnd = 24536, XrefRangeStart = 24489, XrefRangeEnd = 24535, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_GameObject_String_PDM_3(string param_1, GameObject param_2, string param_3 = "")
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004B5 RID: 1205 RVA: 0x0001B8F8 File Offset: 0x00019AF8
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 24625, RefRangeEnd = 24626, XrefRangeStart = 24536, XrefRangeEnd = 24625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_GameObject_List_1_String_String_PDM_0(string param_1, GameObject param_2, List<string> param_3, string param_4 = "")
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
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_4);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_List_1_String_String_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004B6 RID: 1206 RVA: 0x0001B99C File Offset: 0x00019B9C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 24626, XrefRangeEnd = 24631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Private_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004B7 RID: 1207 RVA: 0x0001B9E0 File Offset: 0x00019BE0
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 24671, RefRangeEnd = 24673, XrefRangeStart = 24631, XrefRangeEnd = 24671, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CreateColorPickerControl(string param_1, GameObject param_2, string param_3 = "")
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_CreateColorPickerControl_Public_Void_String_GameObject_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004B8 RID: 1208 RVA: 0x0001BA6C File Offset: 0x00019C6C
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 24677, RefRangeEnd = 24679, XrefRangeStart = 24673, XrefRangeEnd = 24677, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004B9 RID: 1209 RVA: 0x0001BAB0 File Offset: 0x00019CB0
	[CallerCount(19)]
	[CachedScanResults(RefRangeStart = 24754, RefRangeEnd = 24773, XrefRangeStart = 24679, XrefRangeEnd = 24754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetControls()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_SetControls_Public_Void_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004BA RID: 1210 RVA: 0x0001BAF4 File Offset: 0x00019CF4
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 25265, RefRangeEnd = 25268, XrefRangeStart = 24773, XrefRangeEnd = 25265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004BB RID: 1211 RVA: 0x0001BB38 File Offset: 0x00019D38
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004BC RID: 1212 RVA: 0x0001BB7C File Offset: 0x00019D7C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 25761, RefRangeEnd = 25762, XrefRangeStart = 25268, XrefRangeEnd = 25761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004BD RID: 1213 RVA: 0x0001BBC0 File Offset: 0x00019DC0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 25762, XrefRangeEnd = 25792, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_GameObject_PDM_0(string param_1, GameObject param_2)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004BE RID: 1214 RVA: 0x0001BC34 File Offset: 0x00019E34
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 25792, XrefRangeEnd = 25797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Private_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004BF RID: 1215 RVA: 0x0001BC78 File Offset: 0x00019E78
	[CallerCount(9)]
	[CachedScanResults(RefRangeStart = 25872, RefRangeEnd = 25881, XrefRangeStart = 25797, XrefRangeEnd = 25872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004C0 RID: 1216 RVA: 0x0001BCBC File Offset: 0x00019EBC
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004C1 RID: 1217 RVA: 0x0001BD00 File Offset: 0x00019F00
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 25881, XrefRangeEnd = 25911, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_GameObject_PDM_1(string param_1, GameObject param_2)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004C2 RID: 1218 RVA: 0x0001BD74 File Offset: 0x00019F74
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 25957, RefRangeEnd = 25958, XrefRangeStart = 25911, XrefRangeEnd = 25957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_GameObject_String_PDM_4(string param_1, GameObject param_2, string param_3 = "")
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004C3 RID: 1219 RVA: 0x0001BE00 File Offset: 0x0001A000
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 25958, XrefRangeEnd = 26049, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_List_1_String_List_1_Object_GameObject_String_PDM_0(string param_1, List<string> param_2, List<global::Il2CppSystem.Object> param_3, GameObject param_4, string param_5 = "")
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_4);
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_5);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_List_1_String_List_1_Object_GameObject_String_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004C4 RID: 1220 RVA: 0x0001BEBC File Offset: 0x0001A0BC
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 24677, RefRangeEnd = 24679, XrefRangeStart = 24677, XrefRangeEnd = 24679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CloseDynamicSettingsAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_CloseDynamicSettingsAction_Public_Void_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004C5 RID: 1221 RVA: 0x0001BF00 File Offset: 0x0001A100
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 26142, RefRangeEnd = 26143, XrefRangeStart = 26049, XrefRangeEnd = 26142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_List_1_String_List_1_Object_GameObject_String_PDM_1(string param_1, List<string> param_2, List<global::Il2CppSystem.Object> param_3, GameObject param_4, string param_5 = "")
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_4);
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_5);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_List_1_String_List_1_Object_GameObject_String_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004C6 RID: 1222 RVA: 0x0001BFBC File Offset: 0x0001A1BC
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 26184, RefRangeEnd = 26188, XrefRangeStart = 26143, XrefRangeEnd = 26184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_GameObject_String_PDM_5(string param_1, GameObject param_2, string param_3 = "")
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004C7 RID: 1223 RVA: 0x0001C048 File Offset: 0x0001A248
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004C8 RID: 1224 RVA: 0x0001C08C File Offset: 0x0001A28C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 26218, RefRangeEnd = 26219, XrefRangeStart = 26188, XrefRangeEnd = 26218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_GameObject_PDM_2(string param_1, GameObject param_2)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004C9 RID: 1225 RVA: 0x0001C100 File Offset: 0x0001A300
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 26311, RefRangeEnd = 26312, XrefRangeStart = 26219, XrefRangeEnd = 26311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_List_1_String_List_1_Object_GameObject_String_PDM_2(string param_1, List<string> param_2, List<global::Il2CppSystem.Object> param_3, GameObject param_4, string param_5 = "")
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_4);
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_5);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_List_1_String_List_1_Object_GameObject_String_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004CA RID: 1226 RVA: 0x0001C1BC File Offset: 0x0001A3BC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 26312, XrefRangeEnd = 26317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Private_Void_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004CB RID: 1227 RVA: 0x0001C200 File Offset: 0x0001A400
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 26347, RefRangeEnd = 26348, XrefRangeStart = 26317, XrefRangeEnd = 26347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_GameObject_PDM_3(string param_1, GameObject param_2)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004CC RID: 1228 RVA: 0x0001C274 File Offset: 0x0001A474
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 26348, XrefRangeEnd = 26353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Start()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004CD RID: 1229 RVA: 0x0001C2B8 File Offset: 0x0001A4B8
	[CallerCount(9)]
	[CachedScanResults(RefRangeStart = 26368, RefRangeEnd = 26377, XrefRangeStart = 26353, XrefRangeEnd = 26368, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void PresetButtonAction(string param_1, string param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_PresetButtonAction_Public_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004CE RID: 1230 RVA: 0x0001C32C File Offset: 0x0001A52C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 26423, RefRangeEnd = 26424, XrefRangeStart = 26377, XrefRangeEnd = 26423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_GameObject_String_PDM_6(string param_1, GameObject param_2, string param_3 = "")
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004CF RID: 1231 RVA: 0x0001C3B8 File Offset: 0x0001A5B8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 26424, XrefRangeEnd = 26465, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_GameObject_String_PDM_7(string param_1, GameObject param_2, string param_3 = "")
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004D0 RID: 1232 RVA: 0x0001C444 File Offset: 0x0001A644
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 26465, XrefRangeEnd = 26495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_GameObject_PDM_4(string param_1, GameObject param_2)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004D1 RID: 1233 RVA: 0x0001C4B8 File Offset: 0x0001A6B8
	[CallerCount(21)]
	[CachedScanResults(RefRangeStart = 26528, RefRangeEnd = 26549, XrefRangeStart = 26495, XrefRangeEnd = 26528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdatePanelLayout()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_UpdatePanelLayout_Public_Void_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004D2 RID: 1234 RVA: 0x0001C4FC File Offset: 0x0001A6FC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 26549, XrefRangeEnd = 26630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPanelScale()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_SetPanelScale_Public_Void_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004D3 RID: 1235 RVA: 0x0001C540 File Offset: 0x0001A740
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 24677, RefRangeEnd = 24679, XrefRangeStart = 24677, XrefRangeEnd = 24679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_4()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004D4 RID: 1236 RVA: 0x0001C584 File Offset: 0x0001A784
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 26671, RefRangeEnd = 26672, XrefRangeStart = 26630, XrefRangeEnd = 26671, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_GameObject_String_PDM_8(string param_1, GameObject param_2, string param_3 = "")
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004D5 RID: 1237 RVA: 0x0001C610 File Offset: 0x0001A810
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 26760, RefRangeEnd = 26762, XrefRangeStart = 26672, XrefRangeEnd = 26760, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CreatePresetButtonControl(string param_1, GameObject param_2, List<string> param_3, string param_4 = "")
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
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_4);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_CreatePresetButtonControl_Public_Void_String_GameObject_List_1_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004D6 RID: 1238 RVA: 0x0001C6B4 File Offset: 0x0001A8B4
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 26808, RefRangeEnd = 26809, XrefRangeStart = 26762, XrefRangeEnd = 26808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_GameObject_String_PDM_9(string param_1, GameObject param_2, string param_3 = "")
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004D7 RID: 1239 RVA: 0x0001C740 File Offset: 0x0001A940
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 26824, RefRangeEnd = 26826, XrefRangeStart = 26809, XrefRangeEnd = 26824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_String_PDM_1(string param_1, string param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_String_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004D8 RID: 1240 RVA: 0x0001C7B4 File Offset: 0x0001A9B4
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 26871, RefRangeEnd = 26872, XrefRangeStart = 26826, XrefRangeEnd = 26871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CreateLightingButton(string param_1, GameObject param_2, string param_3 = "")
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_CreateLightingButton_Public_Void_String_GameObject_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004D9 RID: 1241 RVA: 0x0001C840 File Offset: 0x0001AA40
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 26872, XrefRangeEnd = 26913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_GameObject_String_PDM_10(string param_1, GameObject param_2, string param_3 = "")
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004DA RID: 1242 RVA: 0x0001C8CC File Offset: 0x0001AACC
	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 26958, RefRangeEnd = 26965, XrefRangeStart = 26913, XrefRangeEnd = 26958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_GameObject_Single_Single_String_Boolean_Boolean_PDM_0(string param_1, GameObject param_2, float param_3 = 0f, float param_4 = 2f, string param_5 = "", bool param_6 = false, bool param_7 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_5);
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_7;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_Single_Single_String_Boolean_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004DB RID: 1243 RVA: 0x0001C9A4 File Offset: 0x0001ABA4
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 26980, RefRangeEnd = 26983, XrefRangeStart = 26965, XrefRangeEnd = 26980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_String_PDM_2(string param_1, string param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_String_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004DC RID: 1244 RVA: 0x0001CA18 File Offset: 0x0001AC18
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 27072, RefRangeEnd = 27073, XrefRangeStart = 26983, XrefRangeEnd = 27072, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_GameObject_List_1_String_String_PDM_1(string param_1, GameObject param_2, List<string> param_3, string param_4 = "")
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
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_4);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_List_1_String_String_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004DD RID: 1245 RVA: 0x0001CABC File Offset: 0x0001ACBC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 27073, XrefRangeEnd = 27078, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Private_Void_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004DE RID: 1246 RVA: 0x0001CB00 File Offset: 0x0001AD00
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 27078, XrefRangeEnd = 27083, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_4()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Private_Void_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004DF RID: 1247 RVA: 0x0001CB44 File Offset: 0x0001AD44
	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 27158, RefRangeEnd = 27166, XrefRangeStart = 27083, XrefRangeEnd = 27158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004E0 RID: 1248 RVA: 0x0001CB88 File Offset: 0x0001AD88
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 27166, XrefRangeEnd = 27170, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_4()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004E1 RID: 1249 RVA: 0x0001CBCC File Offset: 0x0001ADCC
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 27211, RefRangeEnd = 27213, XrefRangeStart = 27170, XrefRangeEnd = 27211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_GameObject_String_PDM_11(string param_1, GameObject param_2, string param_3 = "")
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004E2 RID: 1250 RVA: 0x0001CC58 File Offset: 0x0001AE58
	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 27288, RefRangeEnd = 27296, XrefRangeStart = 27213, XrefRangeEnd = 27288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_5()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004E3 RID: 1251 RVA: 0x0001CC9C File Offset: 0x0001AE9C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 27296, XrefRangeEnd = 27326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_GameObject_PDM_5(string param_1, GameObject param_2)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004E4 RID: 1252 RVA: 0x0001CD10 File Offset: 0x0001AF10
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 27371, RefRangeEnd = 27374, XrefRangeStart = 27326, XrefRangeEnd = 27371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_GameObject_Single_Single_String_Boolean_Boolean_PDM_1(string param_1, GameObject param_2, float param_3 = 0f, float param_4 = 2f, string param_5 = "", bool param_6 = false, bool param_7 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_5);
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_7;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_Single_Single_String_Boolean_Boolean_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004E5 RID: 1253 RVA: 0x0001CDE8 File Offset: 0x0001AFE8
	[CallerCount(9)]
	[CachedScanResults(RefRangeStart = 27407, RefRangeEnd = 27416, XrefRangeStart = 27374, XrefRangeEnd = 27407, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_6()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004E6 RID: 1254 RVA: 0x0001CE2C File Offset: 0x0001B02C
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_5()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004E7 RID: 1255 RVA: 0x0001CE70 File Offset: 0x0001B070
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 27457, RefRangeEnd = 27459, XrefRangeStart = 27416, XrefRangeEnd = 27457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_GameObject_String_PDM_12(string param_1, GameObject param_2, string param_3 = "")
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_12, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004E8 RID: 1256 RVA: 0x0001CEFC File Offset: 0x0001B0FC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 27459, XrefRangeEnd = 27464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_5()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Private_Void_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004E9 RID: 1257 RVA: 0x0001CF40 File Offset: 0x0001B140
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 27464, XrefRangeEnd = 27505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_GameObject_String_PDM_13(string param_1, GameObject param_2, string param_3 = "")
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_13, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004EA RID: 1258 RVA: 0x0001CFCC File Offset: 0x0001B1CC
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_6()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004EB RID: 1259 RVA: 0x0001D010 File Offset: 0x0001B210
	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 27520, RefRangeEnd = 27526, XrefRangeStart = 27505, XrefRangeEnd = 27520, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_String_PDM_3(string param_1, string param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_String_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004EC RID: 1260 RVA: 0x0001D084 File Offset: 0x0001B284
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 24677, RefRangeEnd = 24679, XrefRangeStart = 24677, XrefRangeEnd = 24679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_7()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004ED RID: 1261 RVA: 0x0001D0C8 File Offset: 0x0001B2C8
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ResetSettingsAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_ResetSettingsAction_Public_Void_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004EE RID: 1262 RVA: 0x0001D10C File Offset: 0x0001B30C
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 27566, RefRangeEnd = 27568, XrefRangeStart = 27526, XrefRangeEnd = 27566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CreateNameButton(string param_1, GameObject param_2, string param_3 = "")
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_CreateNameButton_Public_Void_String_GameObject_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004EF RID: 1263 RVA: 0x0001D198 File Offset: 0x0001B398
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 27598, RefRangeEnd = 27599, XrefRangeStart = 27568, XrefRangeEnd = 27598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CreateTextControl(string param_1, GameObject param_2)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_CreateTextControl_Public_Void_String_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004F0 RID: 1264 RVA: 0x0001D20C File Offset: 0x0001B40C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 27599, XrefRangeEnd = 27640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_GameObject_String_PDM_14(string param_1, GameObject param_2, string param_3 = "")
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_14, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004F1 RID: 1265 RVA: 0x0001D298 File Offset: 0x0001B498
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 27655, RefRangeEnd = 27658, XrefRangeStart = 27640, XrefRangeEnd = 27655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_String_PDM_4(string param_1, string param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_String_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004F2 RID: 1266 RVA: 0x0001D30C File Offset: 0x0001B50C
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 27699, RefRangeEnd = 27701, XrefRangeStart = 27658, XrefRangeEnd = 27699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_GameObject_String_PDM_15(string param_1, GameObject param_2, string param_3 = "")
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_15, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004F3 RID: 1267 RVA: 0x0001D398 File Offset: 0x0001B598
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 27742, RefRangeEnd = 27743, XrefRangeStart = 27701, XrefRangeEnd = 27742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_GameObject_String_PDM_16(string param_1, GameObject param_2, string param_3 = "")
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_16, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004F4 RID: 1268 RVA: 0x0001D424 File Offset: 0x0001B624
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 27743, XrefRangeEnd = 27748, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_6()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Private_Void_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004F5 RID: 1269 RVA: 0x0001D468 File Offset: 0x0001B668
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 27778, RefRangeEnd = 27779, XrefRangeStart = 27748, XrefRangeEnd = 27778, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_GameObject_PDM_6(string param_1, GameObject param_2)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004F6 RID: 1270 RVA: 0x0001D4DC File Offset: 0x0001B6DC
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_8()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004F7 RID: 1271 RVA: 0x0001D520 File Offset: 0x0001B720
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 27819, RefRangeEnd = 27821, XrefRangeStart = 27779, XrefRangeEnd = 27819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CreateSwitch(string param_1, GameObject param_2, string param_3 = "")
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_CreateSwitch_Public_Void_String_GameObject_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004F8 RID: 1272 RVA: 0x0001D5AC File Offset: 0x0001B7AC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 27821, XrefRangeEnd = 27826, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_7()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Private_Void_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004F9 RID: 1273 RVA: 0x0001D5F0 File Offset: 0x0001B7F0
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 27867, RefRangeEnd = 27869, XrefRangeStart = 27826, XrefRangeEnd = 27867, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_GameObject_String_PDM_17(string param_1, GameObject param_2, string param_3 = "")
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_17, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004FA RID: 1274 RVA: 0x0001D67C File Offset: 0x0001B87C
	[CallerCount(9)]
	[CachedScanResults(RefRangeStart = 27913, RefRangeEnd = 27922, XrefRangeStart = 27869, XrefRangeEnd = 27913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CreateSlider(string param_1, GameObject param_2, float param_3 = 0f, float param_4 = 2f, string param_5 = "", bool param_6 = false, bool param_7 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_5);
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_7;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_CreateSlider_Public_Void_String_GameObject_Single_Single_String_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004FB RID: 1275 RVA: 0x0001D754 File Offset: 0x0001B954
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 24677, RefRangeEnd = 24679, XrefRangeStart = 24677, XrefRangeEnd = 24679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_9()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004FC RID: 1276 RVA: 0x0001D798 File Offset: 0x0001B998
	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 27937, RefRangeEnd = 27942, XrefRangeStart = 27922, XrefRangeEnd = 27937, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_String_PDM_5(string param_1, string param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_String_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004FD RID: 1277 RVA: 0x0001D80C File Offset: 0x0001BA0C
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 27988, RefRangeEnd = 27990, XrefRangeStart = 27942, XrefRangeEnd = 27988, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_GameObject_String_PDM_18(string param_1, GameObject param_2, string param_3 = "")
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_18, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004FE RID: 1278 RVA: 0x0001D898 File Offset: 0x0001BA98
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_10()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004FF RID: 1279 RVA: 0x0001D8DC File Offset: 0x0001BADC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_7()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000500 RID: 1280 RVA: 0x0001D920 File Offset: 0x0001BB20
	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 28065, RefRangeEnd = 28071, XrefRangeStart = 27990, XrefRangeEnd = 28065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_8()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000501 RID: 1281 RVA: 0x0001D964 File Offset: 0x0001BB64
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 28071, XrefRangeEnd = 28076, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_8()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Private_Void_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000502 RID: 1282 RVA: 0x0001D9A8 File Offset: 0x0001BBA8
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 28569, RefRangeEnd = 28572, XrefRangeStart = 28076, XrefRangeEnd = 28569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_9()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_PDM_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000503 RID: 1283 RVA: 0x0001D9EC File Offset: 0x0001BBEC
	[CallerCount(14)]
	[CachedScanResults(RefRangeStart = 28605, RefRangeEnd = 28619, XrefRangeStart = 28572, XrefRangeEnd = 28605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_10()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_PDM_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000504 RID: 1284 RVA: 0x0001DA30 File Offset: 0x0001BC30
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 28619, XrefRangeEnd = 28700, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_11()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_PDM_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000505 RID: 1285 RVA: 0x0001DA74 File Offset: 0x0001BC74
	[CallerCount(11)]
	[CachedScanResults(RefRangeStart = 28733, RefRangeEnd = 28744, XrefRangeStart = 28700, XrefRangeEnd = 28733, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_12()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_PDM_12, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000506 RID: 1286 RVA: 0x0001DAB8 File Offset: 0x0001BCB8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 28744, XrefRangeEnd = 28785, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_GameObject_String_PDM_19(string param_1, GameObject param_2, string param_3 = "")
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_19, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000507 RID: 1287 RVA: 0x0001DB44 File Offset: 0x0001BD44
	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 28818, RefRangeEnd = 28826, XrefRangeStart = 28785, XrefRangeEnd = 28818, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_13()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_PDM_13, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000508 RID: 1288 RVA: 0x0001DB88 File Offset: 0x0001BD88
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 28826, XrefRangeEnd = 28867, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_GameObject_String_PDM_20(string param_1, GameObject param_2, string param_3 = "")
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_20, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000509 RID: 1289 RVA: 0x0001DC14 File Offset: 0x0001BE14
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 28867, XrefRangeEnd = 28890, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe DynamicSettingsPanelClass()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr__ctor_Public_Void_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600050A RID: 1290 RVA: 0x0001DC60 File Offset: 0x0001BE60
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 28890, XrefRangeEnd = 28931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_GameObject_String_PDM_21(string param_1, GameObject param_2, string param_3 = "")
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_21, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600050B RID: 1291 RVA: 0x0001DCEC File Offset: 0x0001BEEC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 28931, XrefRangeEnd = 28977, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_GameObject_String_PDM_22(string param_1, GameObject param_2, string param_3 = "")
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_22, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600050C RID: 1292 RVA: 0x0001DD78 File Offset: 0x0001BF78
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 29066, RefRangeEnd = 29068, XrefRangeStart = 28977, XrefRangeEnd = 29066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CreateSegmentedControl(string param_1, List<string> param_2, List<global::Il2CppSystem.Object> param_3, GameObject param_4, string param_5 = "")
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_4);
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_5);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_CreateSegmentedControl_Public_Void_String_List_1_String_List_1_Object_GameObject_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600050D RID: 1293 RVA: 0x0001DE34 File Offset: 0x0001C034
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 29109, RefRangeEnd = 29110, XrefRangeStart = 29068, XrefRangeEnd = 29109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_GameObject_String_PDM_23(string param_1, GameObject param_2, string param_3 = "")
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_23, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600050E RID: 1294 RVA: 0x0001DEC0 File Offset: 0x0001C0C0
	// Note: this type is marked as 'beforefieldinit'.
	static DynamicSettingsPanelClass()
	{
		Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "DynamicSettingsPanelClass");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr);
		DynamicSettingsPanelClass.NativeFieldInfoPtr_Variables = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, "Variables");
		DynamicSettingsPanelClass.NativeFieldInfoPtr_MinimizeList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, "MinimizeList");
		DynamicSettingsPanelClass.NativeFieldInfoPtr_VerticalLayoutPanel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, "VerticalLayoutPanel");
		DynamicSettingsPanelClass.NativeFieldInfoPtr_VerticalLayoutPanelRT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, "VerticalLayoutPanelRT");
		DynamicSettingsPanelClass.NativeFieldInfoPtr_ControlObjects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, "ControlObjects");
		DynamicSettingsPanelClass.NativeFieldInfoPtr_GroupPanels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, "GroupPanels");
		DynamicSettingsPanelClass.NativeFieldInfoPtr_PanelHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, "PanelHeight");
		DynamicSettingsPanelClass.NativeFieldInfoPtr_scrollRect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, "scrollRect");
		DynamicSettingsPanelClass.NativeFieldInfoPtr_scrollbar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, "scrollbar");
		DynamicSettingsPanelClass.NativeFieldInfoPtr_SettingsTitlePanel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, "SettingsTitlePanel");
		DynamicSettingsPanelClass.NativeFieldInfoPtr_SettingsTitleText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, "SettingsTitleText");
		DynamicSettingsPanelClass.NativeFieldInfoPtr_BackButtonPanel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, "BackButtonPanel");
		DynamicSettingsPanelClass.NativeFieldInfoPtr_MainPanel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, "MainPanel");
		DynamicSettingsPanelClass.NativeFieldInfoPtr_ScaleContainer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, "ScaleContainer");
		DynamicSettingsPanelClass.NativeFieldInfoPtr_PanelScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, "PanelScale");
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_String_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664020);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664021);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664022);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_CreateControls_Public_Void_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664023);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664024);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664025);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_List_1_String_String_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664026);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Private_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664027);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_CreateColorPickerControl_Public_Void_String_GameObject_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664028);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664029);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_SetControls_Public_Void_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664030);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664031);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664032);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664033);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664034);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Private_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664035);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664036);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664037);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664038);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664039);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_List_1_String_List_1_Object_GameObject_String_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664040);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_CloseDynamicSettingsAction_Public_Void_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664041);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_List_1_String_List_1_Object_GameObject_String_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664042);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664043);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664044);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664045);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_List_1_String_List_1_Object_GameObject_String_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664046);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Private_Void_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664047);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664048);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664049);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_PresetButtonAction_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664050);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664051);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664052);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664053);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_UpdatePanelLayout_Public_Void_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664054);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_SetPanelScale_Public_Void_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664055);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664056);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664057);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_CreatePresetButtonControl_Public_Void_String_GameObject_List_1_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664058);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664059);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_String_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664060);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_CreateLightingButton_Public_Void_String_GameObject_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664061);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664062);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_Single_Single_String_Boolean_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664063);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_String_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664064);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_List_1_String_String_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664065);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Private_Void_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664066);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Private_Void_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664067);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664068);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664069);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664070);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664071);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664072);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_Single_Single_String_Boolean_Boolean_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664073);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664074);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664075);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664076);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Private_Void_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664077);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664078);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664079);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_String_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664080);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664081);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_ResetSettingsAction_Public_Void_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664082);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_CreateNameButton_Public_Void_String_GameObject_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664083);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_CreateTextControl_Public_Void_String_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664084);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_14 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664085);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_String_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664086);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_15 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664087);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_16 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664088);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Private_Void_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664089);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664090);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664091);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_CreateSwitch_Public_Void_String_GameObject_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664092);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Private_Void_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664093);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_17 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664094);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_CreateSlider_Public_Void_String_GameObject_Single_Single_String_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664095);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664096);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_String_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664097);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_18 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664098);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664099);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664100);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664101);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Private_Void_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664102);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664103);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664104);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664105);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_PDM_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664106);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_19 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664107);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_PDM_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664108);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_20 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664109);
		DynamicSettingsPanelClass.NativeMethodInfoPtr__ctor_Public_Void_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664110);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_21 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664111);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_22 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664112);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_CreateSegmentedControl_Public_Void_String_List_1_String_List_1_Object_GameObject_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664113);
		DynamicSettingsPanelClass.NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_23 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, 100664114);
	}

	// Token: 0x0600050F RID: 1295 RVA: 0x000057FC File Offset: 0x000039FC
	public DynamicSettingsPanelClass(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x170000DE RID: 222
	// (get) Token: 0x06000510 RID: 1296 RVA: 0x0001E788 File Offset: 0x0001C988
	// (set) Token: 0x06000511 RID: 1297 RVA: 0x0001E7BC File Offset: 0x0001C9BC
	public unsafe List<List<List<global::Il2CppSystem.Object>>> Variables
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicSettingsPanelClass.NativeFieldInfoPtr_Variables);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<List<List<global::Il2CppSystem.Object>>>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicSettingsPanelClass.NativeFieldInfoPtr_Variables), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170000DF RID: 223
	// (get) Token: 0x06000512 RID: 1298 RVA: 0x0001E7E4 File Offset: 0x0001C9E4
	// (set) Token: 0x06000513 RID: 1299 RVA: 0x0001E818 File Offset: 0x0001CA18
	public unsafe List<bool> MinimizeList
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicSettingsPanelClass.NativeFieldInfoPtr_MinimizeList);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<bool>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicSettingsPanelClass.NativeFieldInfoPtr_MinimizeList), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170000E0 RID: 224
	// (get) Token: 0x06000514 RID: 1300 RVA: 0x0001E840 File Offset: 0x0001CA40
	// (set) Token: 0x06000515 RID: 1301 RVA: 0x0001E874 File Offset: 0x0001CA74
	public unsafe GameObject VerticalLayoutPanel
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicSettingsPanelClass.NativeFieldInfoPtr_VerticalLayoutPanel);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicSettingsPanelClass.NativeFieldInfoPtr_VerticalLayoutPanel), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170000E1 RID: 225
	// (get) Token: 0x06000516 RID: 1302 RVA: 0x0001E89C File Offset: 0x0001CA9C
	// (set) Token: 0x06000517 RID: 1303 RVA: 0x0001E8D0 File Offset: 0x0001CAD0
	public unsafe RectTransform VerticalLayoutPanelRT
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicSettingsPanelClass.NativeFieldInfoPtr_VerticalLayoutPanelRT);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicSettingsPanelClass.NativeFieldInfoPtr_VerticalLayoutPanelRT), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170000E2 RID: 226
	// (get) Token: 0x06000518 RID: 1304 RVA: 0x0001E8F8 File Offset: 0x0001CAF8
	// (set) Token: 0x06000519 RID: 1305 RVA: 0x0001E92C File Offset: 0x0001CB2C
	public unsafe List<GameObject> ControlObjects
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicSettingsPanelClass.NativeFieldInfoPtr_ControlObjects);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<GameObject>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicSettingsPanelClass.NativeFieldInfoPtr_ControlObjects), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170000E3 RID: 227
	// (get) Token: 0x0600051A RID: 1306 RVA: 0x0001E954 File Offset: 0x0001CB54
	// (set) Token: 0x0600051B RID: 1307 RVA: 0x0001E988 File Offset: 0x0001CB88
	public unsafe List<DynamicUIGroupPanel> GroupPanels
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicSettingsPanelClass.NativeFieldInfoPtr_GroupPanels);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<DynamicUIGroupPanel>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicSettingsPanelClass.NativeFieldInfoPtr_GroupPanels), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170000E4 RID: 228
	// (get) Token: 0x0600051C RID: 1308 RVA: 0x0001E9B0 File Offset: 0x0001CBB0
	// (set) Token: 0x0600051D RID: 1309 RVA: 0x0001E9D8 File Offset: 0x0001CBD8
	public unsafe float PanelHeight
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicSettingsPanelClass.NativeFieldInfoPtr_PanelHeight);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicSettingsPanelClass.NativeFieldInfoPtr_PanelHeight)) = value;
		}
	}

	// Token: 0x170000E5 RID: 229
	// (get) Token: 0x0600051E RID: 1310 RVA: 0x0001E9FC File Offset: 0x0001CBFC
	// (set) Token: 0x0600051F RID: 1311 RVA: 0x0001EA30 File Offset: 0x0001CC30
	public unsafe ScrollRect scrollRect
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicSettingsPanelClass.NativeFieldInfoPtr_scrollRect);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScrollRect>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicSettingsPanelClass.NativeFieldInfoPtr_scrollRect), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170000E6 RID: 230
	// (get) Token: 0x06000520 RID: 1312 RVA: 0x0001EA58 File Offset: 0x0001CC58
	// (set) Token: 0x06000521 RID: 1313 RVA: 0x0001EA8C File Offset: 0x0001CC8C
	public unsafe Scrollbar scrollbar
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicSettingsPanelClass.NativeFieldInfoPtr_scrollbar);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Scrollbar>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicSettingsPanelClass.NativeFieldInfoPtr_scrollbar), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170000E7 RID: 231
	// (get) Token: 0x06000522 RID: 1314 RVA: 0x0001EAB4 File Offset: 0x0001CCB4
	// (set) Token: 0x06000523 RID: 1315 RVA: 0x0001EAE8 File Offset: 0x0001CCE8
	public unsafe GameObject SettingsTitlePanel
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicSettingsPanelClass.NativeFieldInfoPtr_SettingsTitlePanel);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicSettingsPanelClass.NativeFieldInfoPtr_SettingsTitlePanel), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170000E8 RID: 232
	// (get) Token: 0x06000524 RID: 1316 RVA: 0x0001EB10 File Offset: 0x0001CD10
	// (set) Token: 0x06000525 RID: 1317 RVA: 0x0001EB44 File Offset: 0x0001CD44
	public unsafe Text SettingsTitleText
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicSettingsPanelClass.NativeFieldInfoPtr_SettingsTitleText);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Text>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicSettingsPanelClass.NativeFieldInfoPtr_SettingsTitleText), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170000E9 RID: 233
	// (get) Token: 0x06000526 RID: 1318 RVA: 0x0001EB6C File Offset: 0x0001CD6C
	// (set) Token: 0x06000527 RID: 1319 RVA: 0x0001EBA0 File Offset: 0x0001CDA0
	public unsafe GameObject BackButtonPanel
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicSettingsPanelClass.NativeFieldInfoPtr_BackButtonPanel);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicSettingsPanelClass.NativeFieldInfoPtr_BackButtonPanel), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170000EA RID: 234
	// (get) Token: 0x06000528 RID: 1320 RVA: 0x0001EBC8 File Offset: 0x0001CDC8
	// (set) Token: 0x06000529 RID: 1321 RVA: 0x0001EBFC File Offset: 0x0001CDFC
	public unsafe GameObject MainPanel
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicSettingsPanelClass.NativeFieldInfoPtr_MainPanel);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicSettingsPanelClass.NativeFieldInfoPtr_MainPanel), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170000EB RID: 235
	// (get) Token: 0x0600052A RID: 1322 RVA: 0x0001EC24 File Offset: 0x0001CE24
	// (set) Token: 0x0600052B RID: 1323 RVA: 0x0001EC58 File Offset: 0x0001CE58
	public unsafe GameObject ScaleContainer
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicSettingsPanelClass.NativeFieldInfoPtr_ScaleContainer);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicSettingsPanelClass.NativeFieldInfoPtr_ScaleContainer), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170000EC RID: 236
	// (get) Token: 0x0600052C RID: 1324 RVA: 0x0001EC80 File Offset: 0x0001CE80
	// (set) Token: 0x0600052D RID: 1325 RVA: 0x0001ECA8 File Offset: 0x0001CEA8
	public unsafe float PanelScale
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicSettingsPanelClass.NativeFieldInfoPtr_PanelScale);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicSettingsPanelClass.NativeFieldInfoPtr_PanelScale)) = value;
		}
	}

	// Token: 0x040003AB RID: 939
	private static readonly IntPtr NativeFieldInfoPtr_Variables;

	// Token: 0x040003AC RID: 940
	private static readonly IntPtr NativeFieldInfoPtr_MinimizeList;

	// Token: 0x040003AD RID: 941
	private static readonly IntPtr NativeFieldInfoPtr_VerticalLayoutPanel;

	// Token: 0x040003AE RID: 942
	private static readonly IntPtr NativeFieldInfoPtr_VerticalLayoutPanelRT;

	// Token: 0x040003AF RID: 943
	private static readonly IntPtr NativeFieldInfoPtr_ControlObjects;

	// Token: 0x040003B0 RID: 944
	private static readonly IntPtr NativeFieldInfoPtr_GroupPanels;

	// Token: 0x040003B1 RID: 945
	private static readonly IntPtr NativeFieldInfoPtr_PanelHeight;

	// Token: 0x040003B2 RID: 946
	private static readonly IntPtr NativeFieldInfoPtr_scrollRect;

	// Token: 0x040003B3 RID: 947
	private static readonly IntPtr NativeFieldInfoPtr_scrollbar;

	// Token: 0x040003B4 RID: 948
	private static readonly IntPtr NativeFieldInfoPtr_SettingsTitlePanel;

	// Token: 0x040003B5 RID: 949
	private static readonly IntPtr NativeFieldInfoPtr_SettingsTitleText;

	// Token: 0x040003B6 RID: 950
	private static readonly IntPtr NativeFieldInfoPtr_BackButtonPanel;

	// Token: 0x040003B7 RID: 951
	private static readonly IntPtr NativeFieldInfoPtr_MainPanel;

	// Token: 0x040003B8 RID: 952
	private static readonly IntPtr NativeFieldInfoPtr_ScaleContainer;

	// Token: 0x040003B9 RID: 953
	private static readonly IntPtr NativeFieldInfoPtr_PanelScale;

	// Token: 0x040003BA RID: 954
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_String_PDM_0;

	// Token: 0x040003BB RID: 955
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_0;

	// Token: 0x040003BC RID: 956
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_1;

	// Token: 0x040003BD RID: 957
	private static readonly IntPtr NativeMethodInfoPtr_CreateControls_Public_Void_11;

	// Token: 0x040003BE RID: 958
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_2;

	// Token: 0x040003BF RID: 959
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_3;

	// Token: 0x040003C0 RID: 960
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_GameObject_List_1_String_String_PDM_0;

	// Token: 0x040003C1 RID: 961
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_0;

	// Token: 0x040003C2 RID: 962
	private static readonly IntPtr NativeMethodInfoPtr_CreateColorPickerControl_Public_Void_String_GameObject_String_0;

	// Token: 0x040003C3 RID: 963
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_0;

	// Token: 0x040003C4 RID: 964
	private static readonly IntPtr NativeMethodInfoPtr_SetControls_Public_Void_11;

	// Token: 0x040003C5 RID: 965
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_0;

	// Token: 0x040003C6 RID: 966
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_1;

	// Token: 0x040003C7 RID: 967
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_1;

	// Token: 0x040003C8 RID: 968
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_GameObject_PDM_0;

	// Token: 0x040003C9 RID: 969
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_1;

	// Token: 0x040003CA RID: 970
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_2;

	// Token: 0x040003CB RID: 971
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_2;

	// Token: 0x040003CC RID: 972
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_GameObject_PDM_1;

	// Token: 0x040003CD RID: 973
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_4;

	// Token: 0x040003CE RID: 974
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_List_1_String_List_1_Object_GameObject_String_PDM_0;

	// Token: 0x040003CF RID: 975
	private static readonly IntPtr NativeMethodInfoPtr_CloseDynamicSettingsAction_Public_Void_11;

	// Token: 0x040003D0 RID: 976
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_List_1_String_List_1_Object_GameObject_String_PDM_1;

	// Token: 0x040003D1 RID: 977
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_5;

	// Token: 0x040003D2 RID: 978
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_3;

	// Token: 0x040003D3 RID: 979
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_GameObject_PDM_2;

	// Token: 0x040003D4 RID: 980
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_List_1_String_List_1_Object_GameObject_String_PDM_2;

	// Token: 0x040003D5 RID: 981
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_2;

	// Token: 0x040003D6 RID: 982
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_GameObject_PDM_3;

	// Token: 0x040003D7 RID: 983
	private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

	// Token: 0x040003D8 RID: 984
	private static readonly IntPtr NativeMethodInfoPtr_PresetButtonAction_Public_Void_String_String_0;

	// Token: 0x040003D9 RID: 985
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_6;

	// Token: 0x040003DA RID: 986
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_7;

	// Token: 0x040003DB RID: 987
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_GameObject_PDM_4;

	// Token: 0x040003DC RID: 988
	private static readonly IntPtr NativeMethodInfoPtr_UpdatePanelLayout_Public_Void_11;

	// Token: 0x040003DD RID: 989
	private static readonly IntPtr NativeMethodInfoPtr_SetPanelScale_Public_Void_11;

	// Token: 0x040003DE RID: 990
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_4;

	// Token: 0x040003DF RID: 991
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_8;

	// Token: 0x040003E0 RID: 992
	private static readonly IntPtr NativeMethodInfoPtr_CreatePresetButtonControl_Public_Void_String_GameObject_List_1_String_String_0;

	// Token: 0x040003E1 RID: 993
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_9;

	// Token: 0x040003E2 RID: 994
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_String_PDM_1;

	// Token: 0x040003E3 RID: 995
	private static readonly IntPtr NativeMethodInfoPtr_CreateLightingButton_Public_Void_String_GameObject_String_0;

	// Token: 0x040003E4 RID: 996
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_10;

	// Token: 0x040003E5 RID: 997
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_GameObject_Single_Single_String_Boolean_Boolean_PDM_0;

	// Token: 0x040003E6 RID: 998
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_String_PDM_2;

	// Token: 0x040003E7 RID: 999
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_GameObject_List_1_String_String_PDM_1;

	// Token: 0x040003E8 RID: 1000
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_3;

	// Token: 0x040003E9 RID: 1001
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_4;

	// Token: 0x040003EA RID: 1002
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_3;

	// Token: 0x040003EB RID: 1003
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_4;

	// Token: 0x040003EC RID: 1004
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_11;

	// Token: 0x040003ED RID: 1005
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_5;

	// Token: 0x040003EE RID: 1006
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_GameObject_PDM_5;

	// Token: 0x040003EF RID: 1007
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_GameObject_Single_Single_String_Boolean_Boolean_PDM_1;

	// Token: 0x040003F0 RID: 1008
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_6;

	// Token: 0x040003F1 RID: 1009
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_5;

	// Token: 0x040003F2 RID: 1010
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_12;

	// Token: 0x040003F3 RID: 1011
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_5;

	// Token: 0x040003F4 RID: 1012
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_13;

	// Token: 0x040003F5 RID: 1013
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_6;

	// Token: 0x040003F6 RID: 1014
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_String_PDM_3;

	// Token: 0x040003F7 RID: 1015
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_7;

	// Token: 0x040003F8 RID: 1016
	private static readonly IntPtr NativeMethodInfoPtr_ResetSettingsAction_Public_Void_11;

	// Token: 0x040003F9 RID: 1017
	private static readonly IntPtr NativeMethodInfoPtr_CreateNameButton_Public_Void_String_GameObject_String_0;

	// Token: 0x040003FA RID: 1018
	private static readonly IntPtr NativeMethodInfoPtr_CreateTextControl_Public_Void_String_GameObject_0;

	// Token: 0x040003FB RID: 1019
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_14;

	// Token: 0x040003FC RID: 1020
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_String_PDM_4;

	// Token: 0x040003FD RID: 1021
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_15;

	// Token: 0x040003FE RID: 1022
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_16;

	// Token: 0x040003FF RID: 1023
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_6;

	// Token: 0x04000400 RID: 1024
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_GameObject_PDM_6;

	// Token: 0x04000401 RID: 1025
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_8;

	// Token: 0x04000402 RID: 1026
	private static readonly IntPtr NativeMethodInfoPtr_CreateSwitch_Public_Void_String_GameObject_String_0;

	// Token: 0x04000403 RID: 1027
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_7;

	// Token: 0x04000404 RID: 1028
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_17;

	// Token: 0x04000405 RID: 1029
	private static readonly IntPtr NativeMethodInfoPtr_CreateSlider_Public_Void_String_GameObject_Single_Single_String_Boolean_Boolean_0;

	// Token: 0x04000406 RID: 1030
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_9;

	// Token: 0x04000407 RID: 1031
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_String_PDM_5;

	// Token: 0x04000408 RID: 1032
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_18;

	// Token: 0x04000409 RID: 1033
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_10;

	// Token: 0x0400040A RID: 1034
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_7;

	// Token: 0x0400040B RID: 1035
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_8;

	// Token: 0x0400040C RID: 1036
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_8;

	// Token: 0x0400040D RID: 1037
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_9;

	// Token: 0x0400040E RID: 1038
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_10;

	// Token: 0x0400040F RID: 1039
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_11;

	// Token: 0x04000410 RID: 1040
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_12;

	// Token: 0x04000411 RID: 1041
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_19;

	// Token: 0x04000412 RID: 1042
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_13;

	// Token: 0x04000413 RID: 1043
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_20;

	// Token: 0x04000414 RID: 1044
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_11;

	// Token: 0x04000415 RID: 1045
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_21;

	// Token: 0x04000416 RID: 1046
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_22;

	// Token: 0x04000417 RID: 1047
	private static readonly IntPtr NativeMethodInfoPtr_CreateSegmentedControl_Public_Void_String_List_1_String_List_1_Object_GameObject_String_0;

	// Token: 0x04000418 RID: 1048
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_GameObject_String_PDM_23;

	// Token: 0x0200001F RID: 31
	[ObfuscatedName("DynamicSettingsPanelClass/FEHLCDJGCDB")]
	public enum EnumNPublicSealedvaSlSwSeNaCoPrTeLi9vUnique
	{
		// Token: 0x0400041A RID: 1050
		Slider,
		// Token: 0x0400041B RID: 1051
		Switch,
		// Token: 0x0400041C RID: 1052
		SegmentedControl,
		// Token: 0x0400041D RID: 1053
		NameButton,
		// Token: 0x0400041E RID: 1054
		ColorPicker,
		// Token: 0x0400041F RID: 1055
		PresetButton,
		// Token: 0x04000420 RID: 1056
		Text,
		// Token: 0x04000421 RID: 1057
		Lighting
	}

	// Token: 0x02000020 RID: 32
	[ObfuscatedName("DynamicSettingsPanelClass/JNIDBCNBLDE")]
	public sealed class ObjectNPrivateSealedDyPrPrUnique : global::Il2CppSystem.Object
	{
		// Token: 0x0600052E RID: 1326 RVA: 0x0001ECCC File Offset: 0x0001CECC
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedDyPrPrUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DynamicSettingsPanelClass.ObjectNPrivateSealedDyPrPrUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.ObjectNPrivateSealedDyPrPrUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x0001ED18 File Offset: 0x0001CF18
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedDyPrPrUnique()
		{
			Il2CppClassPointerStore<DynamicSettingsPanelClass.ObjectNPrivateSealedDyPrPrUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, "JNIDBCNBLDE");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DynamicSettingsPanelClass.ObjectNPrivateSealedDyPrPrUnique>.NativeClassPtr);
			DynamicSettingsPanelClass.ObjectNPrivateSealedDyPrPrUnique.NativeFieldInfoPtr_field_Public_DynamicSettingsPanelClass_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicSettingsPanelClass.ObjectNPrivateSealedDyPrPrUnique>.NativeClassPtr, "<>4__this");
			DynamicSettingsPanelClass.ObjectNPrivateSealedDyPrPrUnique.NativeFieldInfoPtr_PresetButtonControl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicSettingsPanelClass.ObjectNPrivateSealedDyPrPrUnique>.NativeClassPtr, "PresetButtonControl");
			DynamicSettingsPanelClass.ObjectNPrivateSealedDyPrPrUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass.ObjectNPrivateSealedDyPrPrUnique>.NativeClassPtr, 100664115);
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedDyPrPrUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000531 RID: 1329 RVA: 0x0001ED80 File Offset: 0x0001CF80
		// (set) Token: 0x06000532 RID: 1330 RVA: 0x0001EDB4 File Offset: 0x0001CFB4
		public unsafe DynamicSettingsPanelClass field_Public_DynamicSettingsPanelClass_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicSettingsPanelClass.ObjectNPrivateSealedDyPrPrUnique.NativeFieldInfoPtr_field_Public_DynamicSettingsPanelClass_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DynamicSettingsPanelClass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicSettingsPanelClass.ObjectNPrivateSealedDyPrPrUnique.NativeFieldInfoPtr_field_Public_DynamicSettingsPanelClass_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000533 RID: 1331 RVA: 0x0001EDDC File Offset: 0x0001CFDC
		// (set) Token: 0x06000534 RID: 1332 RVA: 0x0001EE10 File Offset: 0x0001D010
		public unsafe PresetButtonControl PresetButtonControl
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicSettingsPanelClass.ObjectNPrivateSealedDyPrPrUnique.NativeFieldInfoPtr_PresetButtonControl);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PresetButtonControl>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicSettingsPanelClass.ObjectNPrivateSealedDyPrPrUnique.NativeFieldInfoPtr_PresetButtonControl), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000422 RID: 1058
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_DynamicSettingsPanelClass_0;

		// Token: 0x04000423 RID: 1059
		private static readonly IntPtr NativeFieldInfoPtr_PresetButtonControl;

		// Token: 0x04000424 RID: 1060
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}

	// Token: 0x02000021 RID: 33
	[ObfuscatedName("DynamicSettingsPanelClass/OFDBEOMFJDA")]
	public sealed class ObjectNPrivateSealedGaPrObUnique : global::Il2CppSystem.Object
	{
		// Token: 0x06000535 RID: 1333 RVA: 0x0001EE38 File Offset: 0x0001D038
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedGaPrObUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DynamicSettingsPanelClass.ObjectNPrivateSealedGaPrObUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.ObjectNPrivateSealedGaPrObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x0001EE84 File Offset: 0x0001D084
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 23851, XrefRangeEnd = 23854, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Internal_Void_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicSettingsPanelClass.ObjectNPrivateSealedGaPrObUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x0001EEC8 File Offset: 0x0001D0C8
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedGaPrObUnique()
		{
			Il2CppClassPointerStore<DynamicSettingsPanelClass.ObjectNPrivateSealedGaPrObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DynamicSettingsPanelClass>.NativeClassPtr, "OFDBEOMFJDA");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DynamicSettingsPanelClass.ObjectNPrivateSealedGaPrObUnique>.NativeClassPtr);
			DynamicSettingsPanelClass.ObjectNPrivateSealedGaPrObUnique.NativeFieldInfoPtr_PresetButton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicSettingsPanelClass.ObjectNPrivateSealedGaPrObUnique>.NativeClassPtr, "PresetButton");
			DynamicSettingsPanelClass.ObjectNPrivateSealedGaPrObUnique.NativeFieldInfoPtr_field_Public_ObjectNPrivateSealedDyPrPrUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicSettingsPanelClass.ObjectNPrivateSealedGaPrObUnique>.NativeClassPtr, "CS$<>8__locals1");
			DynamicSettingsPanelClass.ObjectNPrivateSealedGaPrObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass.ObjectNPrivateSealedGaPrObUnique>.NativeClassPtr, 100664116);
			DynamicSettingsPanelClass.ObjectNPrivateSealedGaPrObUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicSettingsPanelClass.ObjectNPrivateSealedGaPrObUnique>.NativeClassPtr, 100664117);
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedGaPrObUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000539 RID: 1337 RVA: 0x0001EF44 File Offset: 0x0001D144
		// (set) Token: 0x0600053A RID: 1338 RVA: 0x0001EF78 File Offset: 0x0001D178
		public unsafe GameObject PresetButton
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicSettingsPanelClass.ObjectNPrivateSealedGaPrObUnique.NativeFieldInfoPtr_PresetButton);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicSettingsPanelClass.ObjectNPrivateSealedGaPrObUnique.NativeFieldInfoPtr_PresetButton), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x0600053B RID: 1339 RVA: 0x0001EFA0 File Offset: 0x0001D1A0
		// (set) Token: 0x0600053C RID: 1340 RVA: 0x0001EFD4 File Offset: 0x0001D1D4
		public unsafe DynamicSettingsPanelClass.ObjectNPrivateSealedDyPrPrUnique field_Public_ObjectNPrivateSealedDyPrPrUnique_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicSettingsPanelClass.ObjectNPrivateSealedGaPrObUnique.NativeFieldInfoPtr_field_Public_ObjectNPrivateSealedDyPrPrUnique_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DynamicSettingsPanelClass.ObjectNPrivateSealedDyPrPrUnique>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicSettingsPanelClass.ObjectNPrivateSealedGaPrObUnique.NativeFieldInfoPtr_field_Public_ObjectNPrivateSealedDyPrPrUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000425 RID: 1061
		private static readonly IntPtr NativeFieldInfoPtr_PresetButton;

		// Token: 0x04000426 RID: 1062
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_ObjectNPrivateSealedDyPrPrUnique_0;

		// Token: 0x04000427 RID: 1063
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000428 RID: 1064
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Void_PDM_0;
	}
}
