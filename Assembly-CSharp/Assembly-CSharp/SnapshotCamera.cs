using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;
using UnityEngine;

// Token: 0x02000328 RID: 808
public class SnapshotCamera : MonoBehaviour
{
	// Token: 0x060091EC RID: 37356 RVA: 0x00302190 File Offset: 0x00300390
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 335464, RefRangeEnd = 335466, XrefRangeStart = 335449, XrefRangeEnd = 335464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string Method_Private_Static_String_String_0(string param_0)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Private_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
	}

	// Token: 0x060091ED RID: 37357 RVA: 0x003021E4 File Offset: 0x003003E4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 335466, XrefRangeEnd = 335476, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique Method_Private_ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique_GameObject_Vector3_Quaternion_Vector3_PDM_0(GameObject param_1, Vector3 param_2, Quaternion param_3, Vector3 param_4)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Private_ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique_GameObject_Vector3_Quaternion_Vector3_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return new SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique(intPtr);
	}

	// Token: 0x060091EE RID: 37358 RVA: 0x00302280 File Offset: 0x00300480
	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 335510, RefRangeEnd = 335516, XrefRangeStart = 335476, XrefRangeEnd = 335510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static FileInfo SavePNG(Il2CppStructArray<byte> param_0, string param_1 = "", string param_2 = "")
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_1);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_SavePNG_Public_Static_FileInfo_Il2CppStructArray_1_Byte_String_String_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<FileInfo>(intPtr3) : null;
	}

	// Token: 0x060091EF RID: 37359 RVA: 0x00302310 File Offset: 0x00300510
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 335534, RefRangeEnd = 335535, XrefRangeStart = 335516, XrefRangeEnd = 335534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_0(GameObject param_1, Color param_2, Vector3 param_3, Quaternion param_4, Vector3 param_5, int param_6 = 128, int param_7 = 128)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_7;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x060091F0 RID: 37360 RVA: 0x003023F0 File Offset: 0x003005F0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 335535, XrefRangeEnd = 335546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe GameObject Method_Private_GameObject_GameObject_Vector3_Quaternion_Vector3_PDM_0(GameObject param_1, Vector3 param_2, Quaternion param_3, Vector3 param_4)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Private_GameObject_GameObject_Vector3_Quaternion_Vector3_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
	}

	// Token: 0x060091F1 RID: 37361 RVA: 0x00302498 File Offset: 0x00300698
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 335564, RefRangeEnd = 335565, XrefRangeStart = 335546, XrefRangeEnd = 335564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static SnapshotCamera Method_Public_Static_SnapshotCamera_Int32_Single_String_PDM_0(int param_0 = 5, float param_1 = 1f, string param_2 = "Snapshot Camera")
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Static_SnapshotCamera_Int32_Single_String_PDM_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<SnapshotCamera>(intPtr3) : null;
	}

	// Token: 0x060091F2 RID: 37362 RVA: 0x0030251C File Offset: 0x0030071C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 335583, RefRangeEnd = 335584, XrefRangeStart = 335565, XrefRangeEnd = 335583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_1(GameObject param_1, Color param_2, Vector3 param_3, Quaternion param_4, Vector3 param_5, int param_6 = 128, int param_7 = 128)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_7;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x060091F3 RID: 37363 RVA: 0x003025FC File Offset: 0x003007FC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 335584, XrefRangeEnd = 335594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique Method_Private_ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique_GameObject_Vector3_Quaternion_Vector3_PDM_1(GameObject param_1, Vector3 param_2, Quaternion param_3, Vector3 param_4)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Private_ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique_GameObject_Vector3_Quaternion_Vector3_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return new SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique(intPtr);
	}

	// Token: 0x060091F4 RID: 37364 RVA: 0x00302698 File Offset: 0x00300898
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 335594, XrefRangeEnd = 335596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static FileInfo Method_Public_Static_FileInfo_Texture2D_String_String_0(Texture2D param_0, string param_1 = "", string param_2 = "")
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_1);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Static_FileInfo_Texture2D_String_String_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<FileInfo>(intPtr3) : null;
	}

	// Token: 0x060091F5 RID: 37365 RVA: 0x00302728 File Offset: 0x00300928
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 335596, XrefRangeEnd = 335598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static SnapshotCamera Method_Public_Static_SnapshotCamera_String_Single_String_PDM_0(string param_0, float param_1, string param_2 = "Snapshot Camera")
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_0);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Static_SnapshotCamera_String_Single_String_PDM_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<SnapshotCamera>(intPtr3) : null;
	}

	// Token: 0x060091F6 RID: 37366 RVA: 0x003027B4 File Offset: 0x003009B4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 335598, XrefRangeEnd = 335609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_2(GameObject param_1, Color param_2, Vector3 param_3, Quaternion param_4, Vector3 param_5, int param_6 = 128, int param_7 = 128)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_7;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x060091F7 RID: 37367 RVA: 0x00302894 File Offset: 0x00300A94
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 335609, XrefRangeEnd = 335620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe GameObject Method_Private_GameObject_GameObject_Vector3_Quaternion_Vector3_PDM_1(GameObject param_1, Vector3 param_2, Quaternion param_3, Vector3 param_4)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Private_GameObject_GameObject_Vector3_Quaternion_Vector3_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
	}

	// Token: 0x060091F8 RID: 37368 RVA: 0x0030293C File Offset: 0x00300B3C
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 335631, RefRangeEnd = 335635, XrefRangeStart = 335620, XrefRangeEnd = 335631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D TakePrefabSnapshot(GameObject param_1, Color param_2, Vector3 param_3, Quaternion param_4, Vector3 param_5, int param_6 = 128, int param_7 = 128)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_7;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_TakePrefabSnapshot_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x060091F9 RID: 37369 RVA: 0x00302A1C File Offset: 0x00300C1C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 335635, XrefRangeEnd = 335646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe GameObject Method_Private_GameObject_GameObject_Vector3_Quaternion_Vector3_PDM_2(GameObject param_1, Vector3 param_2, Quaternion param_3, Vector3 param_4)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Private_GameObject_GameObject_Vector3_Quaternion_Vector3_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
	}

	// Token: 0x060091FA RID: 37370 RVA: 0x00302AC4 File Offset: 0x00300CC4
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 335683, RefRangeEnd = 335686, XrefRangeStart = 335646, XrefRangeEnd = 335683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static FileInfo Method_Public_Static_FileInfo_Il2CppStructArray_1_Byte_String_String_PDM_0(Il2CppStructArray<byte> param_0, string param_1 = "", string param_2 = "")
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_1);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Static_FileInfo_Il2CppStructArray_1_Byte_String_String_PDM_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<FileInfo>(intPtr3) : null;
	}

	// Token: 0x060091FB RID: 37371 RVA: 0x00302B54 File Offset: 0x00300D54
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 335686, XrefRangeEnd = 335697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe GameObject Method_Private_GameObject_GameObject_Vector3_Quaternion_Vector3_PDM_3(GameObject param_1, Vector3 param_2, Quaternion param_3, Vector3 param_4)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Private_GameObject_GameObject_Vector3_Quaternion_Vector3_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
	}

	// Token: 0x060091FC RID: 37372 RVA: 0x00302BFC File Offset: 0x00300DFC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 335697, XrefRangeEnd = 335699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Public_Texture2D_GameObject_Int32_Int32_0(GameObject param_1, int param_2 = 128, int param_3 = 128)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x060091FD RID: 37373 RVA: 0x00302C90 File Offset: 0x00300E90
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static FileInfo Method_Public_Static_FileInfo_Texture2D_String_String_1(Texture2D param_0, string param_1 = "", string param_2 = "")
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_1);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Static_FileInfo_Texture2D_String_String_1, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<FileInfo>(intPtr3) : null;
	}

	// Token: 0x060091FE RID: 37374 RVA: 0x00302D20 File Offset: 0x00300F20
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique Method_Private_ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique_GameObject_Vector3_Quaternion_Vector3_PDM_2(GameObject param_1, Vector3 param_2, Quaternion param_3, Vector3 param_4)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Private_ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique_GameObject_Vector3_Quaternion_Vector3_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return new SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique(intPtr);
	}

	// Token: 0x060091FF RID: 37375 RVA: 0x00302DBC File Offset: 0x00300FBC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 335699, XrefRangeEnd = 335701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Public_Texture2D_GameObject_Int32_Int32_PDM_0(GameObject param_1, int param_2 = 128, int param_3 = 128)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Int32_Int32_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x06009200 RID: 37376 RVA: 0x00302E50 File Offset: 0x00301050
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 335707, RefRangeEnd = 335709, XrefRangeStart = 335701, XrefRangeEnd = 335707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_GameObject_PDM_0(GameObject param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Private_Void_GameObject_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06009201 RID: 37377 RVA: 0x00302EAC File Offset: 0x003010AC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 335709, XrefRangeEnd = 335721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Public_Texture2D_GameObject_Color_Int32_Int32_PDM_0(GameObject param_1, Color param_2, int param_3 = 128, int param_4 = 128)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Int32_Int32_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x06009202 RID: 37378 RVA: 0x00302F54 File Offset: 0x00301154
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 335721, XrefRangeEnd = 335722, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Public_Texture2D_GameObject_Vector3_Quaternion_Vector3_Int32_Int32_PDM_0(GameObject param_1, Vector3 param_2, Quaternion param_3, Vector3 param_4, int param_5 = 128, int param_6 = 128)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Vector3_Quaternion_Vector3_Int32_Int32_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x06009203 RID: 37379 RVA: 0x00303020 File Offset: 0x00301220
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 335728, RefRangeEnd = 335732, XrefRangeStart = 335722, XrefRangeEnd = 335728, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_GameObject_PDM_1(GameObject param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Private_Void_GameObject_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06009204 RID: 37380 RVA: 0x0030307C File Offset: 0x0030127C
	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 335743, RefRangeEnd = 335749, XrefRangeStart = 335732, XrefRangeEnd = 335743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_3(GameObject param_1, Color param_2, Vector3 param_3, Quaternion param_4, Vector3 param_5, int param_6 = 128, int param_7 = 128)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_7;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x06009205 RID: 37381 RVA: 0x0030315C File Offset: 0x0030135C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 335749, XrefRangeEnd = 335760, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Public_Texture2D_GameObject_Vector3_Quaternion_Vector3_Int32_Int32_PDM_1(GameObject param_1, Vector3 param_2, Quaternion param_3, Vector3 param_4, int param_5 = 128, int param_6 = 128)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Vector3_Quaternion_Vector3_Int32_Int32_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x06009206 RID: 37382 RVA: 0x00303228 File Offset: 0x00301428
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 335760, XrefRangeEnd = 335762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Public_Texture2D_GameObject_Color_Int32_Int32_PDM_1(GameObject param_1, Color param_2, int param_3 = 128, int param_4 = 128)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Int32_Int32_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x06009207 RID: 37383 RVA: 0x003032D0 File Offset: 0x003014D0
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 335780, RefRangeEnd = 335781, XrefRangeStart = 335762, XrefRangeEnd = 335780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static SnapshotCamera Method_Public_Static_SnapshotCamera_Int32_Single_String_PDM_1(int param_0 = 5, float param_1 = 1f, string param_2 = "Snapshot Camera")
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Static_SnapshotCamera_Int32_Single_String_PDM_1, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<SnapshotCamera>(intPtr3) : null;
	}

	// Token: 0x06009208 RID: 37384 RVA: 0x00303354 File Offset: 0x00301554
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 335787, RefRangeEnd = 335791, XrefRangeStart = 335781, XrefRangeEnd = 335787, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_GameObject_PDM_2(GameObject param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Private_Void_GameObject_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06009209 RID: 37385 RVA: 0x003033B0 File Offset: 0x003015B0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 335791, XrefRangeEnd = 335793, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static FileInfo Method_Public_Static_FileInfo_Texture2D_String_String_PDM_0(Texture2D param_0, string param_1 = "", string param_2 = "")
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_1);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Static_FileInfo_Texture2D_String_String_PDM_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<FileInfo>(intPtr3) : null;
	}

	// Token: 0x0600920A RID: 37386 RVA: 0x00303440 File Offset: 0x00301640
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Public_Texture2D_GameObject_Color_Int32_Int32_PDM_2(GameObject param_1, Color param_2, int param_3 = 128, int param_4 = 128)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Int32_Int32_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x0600920B RID: 37387 RVA: 0x003034E8 File Offset: 0x003016E8
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 335845, RefRangeEnd = 335846, XrefRangeStart = 335793, XrefRangeEnd = 335845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static FileInfo Method_Public_Static_FileInfo_Il2CppStructArray_1_Byte_String_String_PDM_1(Il2CppStructArray<byte> param_0, string param_1 = "", string param_2 = "")
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_1);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Static_FileInfo_Il2CppStructArray_1_Byte_String_String_PDM_1, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<FileInfo>(intPtr3) : null;
	}

	// Token: 0x0600920C RID: 37388 RVA: 0x00303578 File Offset: 0x00301778
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 335852, RefRangeEnd = 335855, XrefRangeStart = 335846, XrefRangeEnd = 335852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_GameObject_PDM_3(GameObject param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Private_Void_GameObject_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600920D RID: 37389 RVA: 0x003035D4 File Offset: 0x003017D4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 335855, XrefRangeEnd = 335870, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string Method_Private_Static_String_String_PDM_0(string param_0)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Private_Static_String_String_PDM_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
	}

	// Token: 0x0600920E RID: 37390 RVA: 0x00303628 File Offset: 0x00301828
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 335870, XrefRangeEnd = 335881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_4(GameObject param_1, Color param_2, Vector3 param_3, Quaternion param_4, Vector3 param_5, int param_6 = 128, int param_7 = 128)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_7;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x0600920F RID: 37391 RVA: 0x00303708 File Offset: 0x00301908
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 335887, RefRangeEnd = 335889, XrefRangeStart = 335881, XrefRangeEnd = 335887, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_GameObject_PDM_4(GameObject param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Private_Void_GameObject_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06009210 RID: 37392 RVA: 0x00303764 File Offset: 0x00301964
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 335907, RefRangeEnd = 335908, XrefRangeStart = 335889, XrefRangeEnd = 335907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_5(GameObject param_1, Color param_2, Vector3 param_3, Quaternion param_4, Vector3 param_5, int param_6 = 128, int param_7 = 128)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_7;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x06009211 RID: 37393 RVA: 0x00303844 File Offset: 0x00301A44
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 335908, XrefRangeEnd = 335910, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Public_Texture2D_GameObject_Color_Int32_Int32_PDM_3(GameObject param_1, Color param_2, int param_3 = 128, int param_4 = 128)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Int32_Int32_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x06009212 RID: 37394 RVA: 0x003038EC File Offset: 0x00301AEC
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 335932, RefRangeEnd = 335935, XrefRangeStart = 335910, XrefRangeEnd = 335932, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Private_Texture2D_Color_Int32_Int32_0(Color param_1, int param_2, int param_3)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Private_Texture2D_Color_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x06009213 RID: 37395 RVA: 0x0030397C File Offset: 0x00301B7C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 335935, XrefRangeEnd = 335946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static SnapshotCamera Method_Public_Static_SnapshotCamera_Int32_Single_String_PDM_2(int param_0 = 5, float param_1 = 1f, string param_2 = "Snapshot Camera")
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Static_SnapshotCamera_Int32_Single_String_PDM_2, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<SnapshotCamera>(intPtr3) : null;
	}

	// Token: 0x06009214 RID: 37396 RVA: 0x00303A00 File Offset: 0x00301C00
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 335946, XrefRangeEnd = 335957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_6(GameObject param_1, Color param_2, Vector3 param_3, Quaternion param_4, Vector3 param_5, int param_6 = 128, int param_7 = 128)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_7;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x06009215 RID: 37397 RVA: 0x00303AE0 File Offset: 0x00301CE0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Public_Texture2D_GameObject_Color_Int32_Int32_PDM_4(GameObject param_1, Color param_2, int param_3 = 128, int param_4 = 128)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Int32_Int32_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x06009216 RID: 37398 RVA: 0x00303B88 File Offset: 0x00301D88
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 335957, XrefRangeEnd = 335967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique Method_Private_ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique_GameObject_Vector3_Quaternion_Vector3_PDM_3(GameObject param_1, Vector3 param_2, Quaternion param_3, Vector3 param_4)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Private_ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique_GameObject_Vector3_Quaternion_Vector3_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return new SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique(intPtr);
	}

	// Token: 0x06009217 RID: 37399 RVA: 0x00303C24 File Offset: 0x00301E24
	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 335973, RefRangeEnd = 335980, XrefRangeStart = 335967, XrefRangeEnd = 335973, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_GameObject_0(GameObject param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Private_Void_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06009218 RID: 37400 RVA: 0x00303C80 File Offset: 0x00301E80
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 335980, XrefRangeEnd = 335982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static FileInfo Method_Public_Static_FileInfo_Texture2D_String_String_PDM_1(Texture2D param_0, string param_1 = "", string param_2 = "")
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_1);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Static_FileInfo_Texture2D_String_String_PDM_1, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<FileInfo>(intPtr3) : null;
	}

	// Token: 0x06009219 RID: 37401 RVA: 0x00303D10 File Offset: 0x00301F10
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 336004, RefRangeEnd = 336006, XrefRangeStart = 335982, XrefRangeEnd = 336004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Private_Texture2D_Color_Int32_Int32_PDM_0(Color param_1, int param_2, int param_3)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Private_Texture2D_Color_Int32_Int32_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x0600921A RID: 37402 RVA: 0x00303DA0 File Offset: 0x00301FA0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 336006, XrefRangeEnd = 336057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static FileInfo Method_Public_Static_FileInfo_Il2CppStructArray_1_Byte_String_String_PDM_2(Il2CppStructArray<byte> param_0, string param_1 = "", string param_2 = "")
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_1);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Static_FileInfo_Il2CppStructArray_1_Byte_String_String_PDM_2, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<FileInfo>(intPtr3) : null;
	}

	// Token: 0x0600921B RID: 37403 RVA: 0x00303E30 File Offset: 0x00302030
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 336057, XrefRangeEnd = 336068, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Public_Texture2D_GameObject_Vector3_Quaternion_Vector3_Int32_Int32_PDM_2(GameObject param_1, Vector3 param_2, Quaternion param_3, Vector3 param_4, int param_5 = 128, int param_6 = 128)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Vector3_Quaternion_Vector3_Int32_Int32_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x0600921C RID: 37404 RVA: 0x00303EFC File Offset: 0x003020FC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static FileInfo Method_Public_Static_FileInfo_Texture2D_String_String_2(Texture2D param_0, string param_1 = "", string param_2 = "")
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_1);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Static_FileInfo_Texture2D_String_String_2, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<FileInfo>(intPtr3) : null;
	}

	// Token: 0x0600921D RID: 37405 RVA: 0x00303F8C File Offset: 0x0030218C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static FileInfo Method_Public_Static_FileInfo_Texture2D_String_String_3(Texture2D param_0, string param_1 = "", string param_2 = "")
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_1);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Static_FileInfo_Texture2D_String_String_3, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<FileInfo>(intPtr3) : null;
	}

	// Token: 0x0600921E RID: 37406 RVA: 0x0030401C File Offset: 0x0030221C
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 336079, RefRangeEnd = 336081, XrefRangeStart = 336068, XrefRangeEnd = 336079, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_7(GameObject param_1, Color param_2, Vector3 param_3, Quaternion param_4, Vector3 param_5, int param_6 = 128, int param_7 = 128)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_7;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x0600921F RID: 37407 RVA: 0x003040FC File Offset: 0x003022FC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 336081, XrefRangeEnd = 336082, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D TakeObjectSnapshot(GameObject param_1, Vector3 param_2, Quaternion param_3, Vector3 param_4, int param_5 = 128, int param_6 = 128)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_TakeObjectSnapshot_Public_Texture2D_GameObject_Vector3_Quaternion_Vector3_Int32_Int32_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x06009220 RID: 37408 RVA: 0x003041C8 File Offset: 0x003023C8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 336082, XrefRangeEnd = 336084, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static SnapshotCamera Method_Public_Static_SnapshotCamera_String_Single_String_PDM_1(string param_0, float param_1, string param_2 = "Snapshot Camera")
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_0);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Static_SnapshotCamera_String_Single_String_PDM_1, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<SnapshotCamera>(intPtr3) : null;
	}

	// Token: 0x06009221 RID: 37409 RVA: 0x00304254 File Offset: 0x00302454
	[CallerCount(19)]
	[CachedScanResults(RefRangeStart = 336102, RefRangeEnd = 336121, XrefRangeStart = 336084, XrefRangeEnd = 336102, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D TakeObjectSnapshot(GameObject param_1, Color param_2, Vector3 param_3, Quaternion param_4, Vector3 param_5, int param_6 = 128, int param_7 = 128)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_7;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_TakeObjectSnapshot_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x06009222 RID: 37410 RVA: 0x00304334 File Offset: 0x00302534
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 336121, XrefRangeEnd = 336131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique Method_Private_ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique_GameObject_Vector3_Quaternion_Vector3_PDM_4(GameObject param_1, Vector3 param_2, Quaternion param_3, Vector3 param_4)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Private_ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique_GameObject_Vector3_Quaternion_Vector3_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return new SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique(intPtr);
	}

	// Token: 0x06009223 RID: 37411 RVA: 0x003043D0 File Offset: 0x003025D0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 336131, XrefRangeEnd = 336146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string Method_Private_Static_String_String_PDM_1(string param_0)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Private_Static_String_String_PDM_1, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
	}

	// Token: 0x06009224 RID: 37412 RVA: 0x00304424 File Offset: 0x00302624
	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 336168, RefRangeEnd = 336175, XrefRangeStart = 336146, XrefRangeEnd = 336168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Private_Texture2D_Color_Int32_Int32_PDM_1(Color param_1, int param_2, int param_3)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Private_Texture2D_Color_Int32_Int32_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x06009225 RID: 37413 RVA: 0x003044B4 File Offset: 0x003026B4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static SnapshotCamera Method_Public_Static_SnapshotCamera_String_Single_String_PDM_2(string param_0, float param_1, string param_2 = "Snapshot Camera")
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_0);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Static_SnapshotCamera_String_Single_String_PDM_2, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<SnapshotCamera>(intPtr3) : null;
	}

	// Token: 0x06009226 RID: 37414 RVA: 0x00304540 File Offset: 0x00302740
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 336175, XrefRangeEnd = 336177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Public_Texture2D_GameObject_Color_Int32_Int32_0(GameObject param_1, Color param_2, int param_3 = 128, int param_4 = 128)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x06009227 RID: 37415 RVA: 0x003045E8 File Offset: 0x003027E8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 336177, XrefRangeEnd = 336179, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D TakePrefabSnapshot(GameObject param_1, int param_2 = 128, int param_3 = 128)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_TakePrefabSnapshot_Public_Texture2D_GameObject_Int32_Int32_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x06009228 RID: 37416 RVA: 0x0030467C File Offset: 0x0030287C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 336179, XrefRangeEnd = 336181, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static SnapshotCamera MakeSnapshotCamera(string param_0, float param_1, string param_2 = "Snapshot Camera")
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_0);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_MakeSnapshotCamera_Public_Static_SnapshotCamera_String_Single_String_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<SnapshotCamera>(intPtr3) : null;
	}

	// Token: 0x06009229 RID: 37417 RVA: 0x00304708 File Offset: 0x00302908
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 336199, RefRangeEnd = 336200, XrefRangeStart = 336181, XrefRangeEnd = 336199, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_8(GameObject param_1, Color param_2, Vector3 param_3, Quaternion param_4, Vector3 param_5, int param_6 = 128, int param_7 = 128)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_7;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x0600922A RID: 37418 RVA: 0x003047E8 File Offset: 0x003029E8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 336200, XrefRangeEnd = 336211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_9(GameObject param_1, Color param_2, Vector3 param_3, Quaternion param_4, Vector3 param_5, int param_6 = 128, int param_7 = 128)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_7;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x0600922B RID: 37419 RVA: 0x003048C8 File Offset: 0x00302AC8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 336211, XrefRangeEnd = 336222, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Public_Texture2D_GameObject_Vector3_Quaternion_Vector3_Int32_Int32_PDM_3(GameObject param_1, Vector3 param_2, Quaternion param_3, Vector3 param_4, int param_5 = 128, int param_6 = 128)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Vector3_Quaternion_Vector3_Int32_Int32_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x0600922C RID: 37420 RVA: 0x00304994 File Offset: 0x00302B94
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 336222, XrefRangeEnd = 336233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe GameObject Method_Private_GameObject_GameObject_Vector3_Quaternion_Vector3_PDM_4(GameObject param_1, Vector3 param_2, Quaternion param_3, Vector3 param_4)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Private_GameObject_GameObject_Vector3_Quaternion_Vector3_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
	}

	// Token: 0x0600922D RID: 37421 RVA: 0x00304A3C File Offset: 0x00302C3C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 336233, XrefRangeEnd = 336235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static SnapshotCamera Method_Public_Static_SnapshotCamera_String_Single_String_PDM_3(string param_0, float param_1, string param_2 = "Snapshot Camera")
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_0);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Static_SnapshotCamera_String_Single_String_PDM_3, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<SnapshotCamera>(intPtr3) : null;
	}

	// Token: 0x0600922E RID: 37422 RVA: 0x00304AC8 File Offset: 0x00302CC8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 336235, XrefRangeEnd = 336250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string Method_Private_Static_String_String_PDM_2(string param_0)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Private_Static_String_String_PDM_2, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
	}

	// Token: 0x0600922F RID: 37423 RVA: 0x00304B1C File Offset: 0x00302D1C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 336250, XrefRangeEnd = 336251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Public_Texture2D_GameObject_Vector3_Quaternion_Vector3_Int32_Int32_0(GameObject param_1, Vector3 param_2, Quaternion param_3, Vector3 param_4, int param_5 = 128, int param_6 = 128)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Vector3_Quaternion_Vector3_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x06009230 RID: 37424 RVA: 0x00304BE8 File Offset: 0x00302DE8
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 336269, RefRangeEnd = 336271, XrefRangeStart = 336251, XrefRangeEnd = 336269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static SnapshotCamera Method_Public_Static_SnapshotCamera_Int32_Single_String_PDM_3(int param_0 = 5, float param_1 = 1f, string param_2 = "Snapshot Camera")
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Static_SnapshotCamera_Int32_Single_String_PDM_3, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<SnapshotCamera>(intPtr3) : null;
	}

	// Token: 0x06009231 RID: 37425 RVA: 0x00304C6C File Offset: 0x00302E6C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 336271, XrefRangeEnd = 336286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string Method_Private_Static_String_String_PDM_3(string param_0)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Private_Static_String_String_PDM_3, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
	}

	// Token: 0x06009232 RID: 37426 RVA: 0x00304CC0 File Offset: 0x00302EC0
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 336297, RefRangeEnd = 336299, XrefRangeStart = 336286, XrefRangeEnd = 336297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static SnapshotCamera Method_Public_Static_SnapshotCamera_Int32_Single_String_PDM_4(int param_0 = 5, float param_1 = 1f, string param_2 = "Snapshot Camera")
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Static_SnapshotCamera_Int32_Single_String_PDM_4, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<SnapshotCamera>(intPtr3) : null;
	}

	// Token: 0x06009233 RID: 37427 RVA: 0x00304D44 File Offset: 0x00302F44
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 336299, XrefRangeEnd = 336310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_10(GameObject param_1, Color param_2, Vector3 param_3, Quaternion param_4, Vector3 param_5, int param_6 = 128, int param_7 = 128)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_7;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x06009234 RID: 37428 RVA: 0x00304E24 File Offset: 0x00303024
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 336310, XrefRangeEnd = 336321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_11(GameObject param_1, Color param_2, Vector3 param_3, Quaternion param_4, Vector3 param_5, int param_6 = 128, int param_7 = 128)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_7;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x06009235 RID: 37429 RVA: 0x00304F04 File Offset: 0x00303104
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 336342, RefRangeEnd = 336343, XrefRangeStart = 336321, XrefRangeEnd = 336342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_12(GameObject param_1, Color param_2, Vector3 param_3, Quaternion param_4, Vector3 param_5, int param_6 = 128, int param_7 = 128)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_7;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_12, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x06009236 RID: 37430 RVA: 0x00304FE4 File Offset: 0x003031E4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 336343, XrefRangeEnd = 336344, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Public_Texture2D_GameObject_Vector3_Quaternion_Vector3_Int32_Int32_PDM_4(GameObject param_1, Vector3 param_2, Quaternion param_3, Vector3 param_4, int param_5 = 128, int param_6 = 128)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Vector3_Quaternion_Vector3_Int32_Int32_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x06009237 RID: 37431 RVA: 0x003050B0 File Offset: 0x003032B0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 336344, XrefRangeEnd = 336346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Public_Texture2D_GameObject_Color_Int32_Int32_PDM_5(GameObject param_1, Color param_2, int param_3 = 128, int param_4 = 128)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Int32_Int32_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x06009238 RID: 37432 RVA: 0x00305158 File Offset: 0x00303358
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static FileInfo Method_Public_Static_FileInfo_Texture2D_String_String_PDM_2(Texture2D param_0, string param_1 = "", string param_2 = "")
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_1);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Static_FileInfo_Texture2D_String_String_PDM_2, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<FileInfo>(intPtr3) : null;
	}

	// Token: 0x06009239 RID: 37433 RVA: 0x003051E8 File Offset: 0x003033E8
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 336364, RefRangeEnd = 336366, XrefRangeStart = 336346, XrefRangeEnd = 336364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_13(GameObject param_1, Color param_2, Vector3 param_3, Quaternion param_4, Vector3 param_5, int param_6 = 128, int param_7 = 128)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_7;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_13, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x0600923A RID: 37434 RVA: 0x003052C8 File Offset: 0x003034C8
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 336388, RefRangeEnd = 336390, XrefRangeStart = 336366, XrefRangeEnd = 336388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Private_Texture2D_Color_Int32_Int32_PDM_2(Color param_1, int param_2, int param_3)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Private_Texture2D_Color_Int32_Int32_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x0600923B RID: 37435 RVA: 0x00305358 File Offset: 0x00303558
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 336401, RefRangeEnd = 336403, XrefRangeStart = 336390, XrefRangeEnd = 336401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe GameObject Method_Private_GameObject_GameObject_Vector3_Quaternion_Vector3_0(GameObject param_1, Vector3 param_2, Quaternion param_3, Vector3 param_4)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Private_GameObject_GameObject_Vector3_Quaternion_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
	}

	// Token: 0x0600923C RID: 37436 RVA: 0x00305400 File Offset: 0x00303600
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static FileInfo Method_Public_Static_FileInfo_Texture2D_String_String_4(Texture2D param_0, string param_1 = "", string param_2 = "")
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_1);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Static_FileInfo_Texture2D_String_String_4, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<FileInfo>(intPtr3) : null;
	}

	// Token: 0x0600923D RID: 37437 RVA: 0x00305490 File Offset: 0x00303690
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D TakeObjectSnapshot(GameObject param_1, int param_2 = 128, int param_3 = 128)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_TakeObjectSnapshot_Public_Texture2D_GameObject_Int32_Int32_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x0600923E RID: 37438 RVA: 0x00305524 File Offset: 0x00303724
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 336403, XrefRangeEnd = 336405, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D TakePrefabSnapshot(GameObject param_1, Color param_2, int param_3 = 128, int param_4 = 128)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_TakePrefabSnapshot_Public_Texture2D_GameObject_Color_Int32_Int32_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x0600923F RID: 37439 RVA: 0x003055CC File Offset: 0x003037CC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 336405, XrefRangeEnd = 336407, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Public_Texture2D_GameObject_Int32_Int32_PDM_1(GameObject param_1, int param_2 = 128, int param_3 = 128)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Int32_Int32_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x06009240 RID: 37440 RVA: 0x00305660 File Offset: 0x00303860
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 336429, RefRangeEnd = 336430, XrefRangeStart = 336407, XrefRangeEnd = 336429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Private_Texture2D_Color_Int32_Int32_PDM_3(Color param_1, int param_2, int param_3)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Private_Texture2D_Color_Int32_Int32_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x06009241 RID: 37441 RVA: 0x003056F0 File Offset: 0x003038F0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique Method_Private_ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique_GameObject_Vector3_Quaternion_Vector3_PDM_5(GameObject param_1, Vector3 param_2, Quaternion param_3, Vector3 param_4)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Private_ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique_GameObject_Vector3_Quaternion_Vector3_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return new SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique(intPtr);
	}

	// Token: 0x06009242 RID: 37442 RVA: 0x0030578C File Offset: 0x0030398C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 336430, XrefRangeEnd = 336432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Public_Texture2D_GameObject_Int32_Int32_PDM_2(GameObject param_1, int param_2 = 128, int param_3 = 128)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Int32_Int32_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x06009243 RID: 37443 RVA: 0x00305820 File Offset: 0x00303A20
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Public_Texture2D_GameObject_Vector3_Quaternion_Vector3_Int32_Int32_PDM_5(GameObject param_1, Vector3 param_2, Quaternion param_3, Vector3 param_4, int param_5 = 128, int param_6 = 128)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Vector3_Quaternion_Vector3_Int32_Int32_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x06009244 RID: 37444 RVA: 0x003058EC File Offset: 0x00303AEC
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 336443, RefRangeEnd = 336447, XrefRangeStart = 336432, XrefRangeEnd = 336443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe GameObject Method_Private_GameObject_GameObject_Vector3_Quaternion_Vector3_PDM_5(GameObject param_1, Vector3 param_2, Quaternion param_3, Vector3 param_4)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Private_GameObject_GameObject_Vector3_Quaternion_Vector3_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
	}

	// Token: 0x06009245 RID: 37445 RVA: 0x00305994 File Offset: 0x00303B94
	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 336469, RefRangeEnd = 336474, XrefRangeStart = 336447, XrefRangeEnd = 336469, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Private_Texture2D_Color_Int32_Int32_PDM_4(Color param_1, int param_2, int param_3)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Private_Texture2D_Color_Int32_Int32_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x06009246 RID: 37446 RVA: 0x00305A24 File Offset: 0x00303C24
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 336474, XrefRangeEnd = 336489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string Method_Private_Static_String_String_PDM_4(string param_0)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Private_Static_String_String_PDM_4, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
	}

	// Token: 0x06009247 RID: 37447 RVA: 0x00305A78 File Offset: 0x00303C78
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 336500, RefRangeEnd = 336504, XrefRangeStart = 336489, XrefRangeEnd = 336500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe GameObject Method_Private_GameObject_GameObject_Vector3_Quaternion_Vector3_PDM_6(GameObject param_1, Vector3 param_2, Quaternion param_3, Vector3 param_4)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Private_GameObject_GameObject_Vector3_Quaternion_Vector3_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
	}

	// Token: 0x06009248 RID: 37448 RVA: 0x00305B20 File Offset: 0x00303D20
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 336515, RefRangeEnd = 336518, XrefRangeStart = 336504, XrefRangeEnd = 336515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe GameObject Method_Private_GameObject_GameObject_Vector3_Quaternion_Vector3_PDM_7(GameObject param_1, Vector3 param_2, Quaternion param_3, Vector3 param_4)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Private_GameObject_GameObject_Vector3_Quaternion_Vector3_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
	}

	// Token: 0x06009249 RID: 37449 RVA: 0x00305BC8 File Offset: 0x00303DC8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Public_Texture2D_GameObject_Vector3_Quaternion_Vector3_Int32_Int32_PDM_6(GameObject param_1, Vector3 param_2, Quaternion param_3, Vector3 param_4, int param_5 = 128, int param_6 = 128)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Vector3_Quaternion_Vector3_Int32_Int32_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x0600924A RID: 37450 RVA: 0x00305C94 File Offset: 0x00303E94
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 336536, RefRangeEnd = 336540, XrefRangeStart = 336518, XrefRangeEnd = 336536, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static SnapshotCamera MakeSnapshotCamera(int param_0 = 5, float param_1 = 1f, string param_2 = "Snapshot Camera")
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_MakeSnapshotCamera_Public_Static_SnapshotCamera_Int32_Single_String_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<SnapshotCamera>(intPtr3) : null;
	}

	// Token: 0x0600924B RID: 37451 RVA: 0x00305D18 File Offset: 0x00303F18
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D TakeObjectSnapshot(GameObject param_1, Color param_2, int param_3 = 128, int param_4 = 128)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_TakeObjectSnapshot_Public_Texture2D_GameObject_Color_Int32_Int32_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x0600924C RID: 37452 RVA: 0x00305DC0 File Offset: 0x00303FC0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 336540, XrefRangeEnd = 336542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Public_Texture2D_GameObject_Color_Int32_Int32_PDM_6(GameObject param_1, Color param_2, int param_3 = 128, int param_4 = 128)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Int32_Int32_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x0600924D RID: 37453 RVA: 0x00305E68 File Offset: 0x00304068
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 336542, XrefRangeEnd = 336544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static SnapshotCamera Method_Public_Static_SnapshotCamera_String_Single_String_PDM_4(string param_0, float param_1, string param_2 = "Snapshot Camera")
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_0);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Static_SnapshotCamera_String_Single_String_PDM_4, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<SnapshotCamera>(intPtr3) : null;
	}

	// Token: 0x0600924E RID: 37454 RVA: 0x00305EF4 File Offset: 0x003040F4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 336544, XrefRangeEnd = 336545, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe SnapshotCamera()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600924F RID: 37455 RVA: 0x00305F40 File Offset: 0x00304140
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D TakePrefabSnapshot(GameObject param_1, Vector3 param_2, Quaternion param_3, Vector3 param_4, int param_5 = 128, int param_6 = 128)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_TakePrefabSnapshot_Public_Texture2D_GameObject_Vector3_Quaternion_Vector3_Int32_Int32_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x06009250 RID: 37456 RVA: 0x0030600C File Offset: 0x0030420C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static FileInfo SavePNG(Texture2D param_0, string param_1 = "", string param_2 = "")
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_1);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_SavePNG_Public_Static_FileInfo_Texture2D_String_String_5, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<FileInfo>(intPtr3) : null;
	}

	// Token: 0x06009251 RID: 37457 RVA: 0x0030609C File Offset: 0x0030429C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static FileInfo Method_Public_Static_FileInfo_Texture2D_String_String_PDM_3(Texture2D param_0, string param_1 = "", string param_2 = "")
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_1);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Static_FileInfo_Texture2D_String_String_PDM_3, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<FileInfo>(intPtr3) : null;
	}

	// Token: 0x06009252 RID: 37458 RVA: 0x0030612C File Offset: 0x0030432C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 336545, XrefRangeEnd = 336546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Texture2D Method_Public_Texture2D_GameObject_Vector3_Quaternion_Vector3_Int32_Int32_PDM_7(GameObject param_1, Vector3 param_2, Quaternion param_3, Vector3 param_4, int param_5 = 128, int param_6 = 128)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Vector3_Quaternion_Vector3_Int32_Int32_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x06009253 RID: 37459 RVA: 0x003061F8 File Offset: 0x003043F8
	// Note: this type is marked as 'beforefieldinit'.
	static SnapshotCamera()
	{
		Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "SnapshotCamera");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr);
		SnapshotCamera.NativeFieldInfoPtr_field_Private_Camera_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, "EGDMDNAPHPI");
		SnapshotCamera.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, "GCNKNNOFNPH");
		SnapshotCamera.NativeFieldInfoPtr_defaultPositionOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, "defaultPositionOffset");
		SnapshotCamera.NativeFieldInfoPtr_defaultRotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, "defaultRotation");
		SnapshotCamera.NativeFieldInfoPtr_defaultScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, "defaultScale");
		SnapshotCamera.NativeMethodInfoPtr_Method_Private_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686116);
		SnapshotCamera.NativeMethodInfoPtr_Method_Private_ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique_GameObject_Vector3_Quaternion_Vector3_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686117);
		SnapshotCamera.NativeMethodInfoPtr_SavePNG_Public_Static_FileInfo_Il2CppStructArray_1_Byte_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686118);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686119);
		SnapshotCamera.NativeMethodInfoPtr_Method_Private_GameObject_GameObject_Vector3_Quaternion_Vector3_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686120);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Static_SnapshotCamera_Int32_Single_String_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686121);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686122);
		SnapshotCamera.NativeMethodInfoPtr_Method_Private_ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique_GameObject_Vector3_Quaternion_Vector3_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686123);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Static_FileInfo_Texture2D_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686124);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Static_SnapshotCamera_String_Single_String_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686125);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686126);
		SnapshotCamera.NativeMethodInfoPtr_Method_Private_GameObject_GameObject_Vector3_Quaternion_Vector3_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686127);
		SnapshotCamera.NativeMethodInfoPtr_TakePrefabSnapshot_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686128);
		SnapshotCamera.NativeMethodInfoPtr_Method_Private_GameObject_GameObject_Vector3_Quaternion_Vector3_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686129);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Static_FileInfo_Il2CppStructArray_1_Byte_String_String_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686130);
		SnapshotCamera.NativeMethodInfoPtr_Method_Private_GameObject_GameObject_Vector3_Quaternion_Vector3_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686131);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686132);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Static_FileInfo_Texture2D_String_String_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686133);
		SnapshotCamera.NativeMethodInfoPtr_Method_Private_ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique_GameObject_Vector3_Quaternion_Vector3_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686134);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Int32_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686135);
		SnapshotCamera.NativeMethodInfoPtr_Method_Private_Void_GameObject_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686136);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Int32_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686137);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Vector3_Quaternion_Vector3_Int32_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686138);
		SnapshotCamera.NativeMethodInfoPtr_Method_Private_Void_GameObject_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686139);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686140);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Vector3_Quaternion_Vector3_Int32_Int32_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686141);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Int32_Int32_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686142);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Static_SnapshotCamera_Int32_Single_String_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686143);
		SnapshotCamera.NativeMethodInfoPtr_Method_Private_Void_GameObject_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686144);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Static_FileInfo_Texture2D_String_String_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686145);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Int32_Int32_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686146);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Static_FileInfo_Il2CppStructArray_1_Byte_String_String_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686147);
		SnapshotCamera.NativeMethodInfoPtr_Method_Private_Void_GameObject_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686148);
		SnapshotCamera.NativeMethodInfoPtr_Method_Private_Static_String_String_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686149);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686150);
		SnapshotCamera.NativeMethodInfoPtr_Method_Private_Void_GameObject_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686151);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686152);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Int32_Int32_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686153);
		SnapshotCamera.NativeMethodInfoPtr_Method_Private_Texture2D_Color_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686154);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Static_SnapshotCamera_Int32_Single_String_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686155);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686156);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Int32_Int32_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686157);
		SnapshotCamera.NativeMethodInfoPtr_Method_Private_ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique_GameObject_Vector3_Quaternion_Vector3_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686158);
		SnapshotCamera.NativeMethodInfoPtr_Method_Private_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686159);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Static_FileInfo_Texture2D_String_String_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686160);
		SnapshotCamera.NativeMethodInfoPtr_Method_Private_Texture2D_Color_Int32_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686161);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Static_FileInfo_Il2CppStructArray_1_Byte_String_String_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686162);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Vector3_Quaternion_Vector3_Int32_Int32_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686163);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Static_FileInfo_Texture2D_String_String_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686164);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Static_FileInfo_Texture2D_String_String_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686165);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686166);
		SnapshotCamera.NativeMethodInfoPtr_TakeObjectSnapshot_Public_Texture2D_GameObject_Vector3_Quaternion_Vector3_Int32_Int32_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686167);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Static_SnapshotCamera_String_Single_String_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686168);
		SnapshotCamera.NativeMethodInfoPtr_TakeObjectSnapshot_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686169);
		SnapshotCamera.NativeMethodInfoPtr_Method_Private_ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique_GameObject_Vector3_Quaternion_Vector3_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686170);
		SnapshotCamera.NativeMethodInfoPtr_Method_Private_Static_String_String_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686171);
		SnapshotCamera.NativeMethodInfoPtr_Method_Private_Texture2D_Color_Int32_Int32_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686172);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Static_SnapshotCamera_String_Single_String_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686173);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686174);
		SnapshotCamera.NativeMethodInfoPtr_TakePrefabSnapshot_Public_Texture2D_GameObject_Int32_Int32_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686175);
		SnapshotCamera.NativeMethodInfoPtr_MakeSnapshotCamera_Public_Static_SnapshotCamera_String_Single_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686176);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686177);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686178);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Vector3_Quaternion_Vector3_Int32_Int32_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686179);
		SnapshotCamera.NativeMethodInfoPtr_Method_Private_GameObject_GameObject_Vector3_Quaternion_Vector3_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686180);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Static_SnapshotCamera_String_Single_String_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686181);
		SnapshotCamera.NativeMethodInfoPtr_Method_Private_Static_String_String_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686182);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Vector3_Quaternion_Vector3_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686183);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Static_SnapshotCamera_Int32_Single_String_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686184);
		SnapshotCamera.NativeMethodInfoPtr_Method_Private_Static_String_String_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686185);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Static_SnapshotCamera_Int32_Single_String_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686186);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686187);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686188);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686189);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Vector3_Quaternion_Vector3_Int32_Int32_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686190);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Int32_Int32_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686191);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Static_FileInfo_Texture2D_String_String_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686192);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686193);
		SnapshotCamera.NativeMethodInfoPtr_Method_Private_Texture2D_Color_Int32_Int32_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686194);
		SnapshotCamera.NativeMethodInfoPtr_Method_Private_GameObject_GameObject_Vector3_Quaternion_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686195);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Static_FileInfo_Texture2D_String_String_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686196);
		SnapshotCamera.NativeMethodInfoPtr_TakeObjectSnapshot_Public_Texture2D_GameObject_Int32_Int32_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686197);
		SnapshotCamera.NativeMethodInfoPtr_TakePrefabSnapshot_Public_Texture2D_GameObject_Color_Int32_Int32_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686198);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Int32_Int32_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686199);
		SnapshotCamera.NativeMethodInfoPtr_Method_Private_Texture2D_Color_Int32_Int32_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686200);
		SnapshotCamera.NativeMethodInfoPtr_Method_Private_ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique_GameObject_Vector3_Quaternion_Vector3_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686201);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Int32_Int32_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686202);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Vector3_Quaternion_Vector3_Int32_Int32_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686203);
		SnapshotCamera.NativeMethodInfoPtr_Method_Private_GameObject_GameObject_Vector3_Quaternion_Vector3_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686204);
		SnapshotCamera.NativeMethodInfoPtr_Method_Private_Texture2D_Color_Int32_Int32_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686205);
		SnapshotCamera.NativeMethodInfoPtr_Method_Private_Static_String_String_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686206);
		SnapshotCamera.NativeMethodInfoPtr_Method_Private_GameObject_GameObject_Vector3_Quaternion_Vector3_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686207);
		SnapshotCamera.NativeMethodInfoPtr_Method_Private_GameObject_GameObject_Vector3_Quaternion_Vector3_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686208);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Vector3_Quaternion_Vector3_Int32_Int32_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686209);
		SnapshotCamera.NativeMethodInfoPtr_MakeSnapshotCamera_Public_Static_SnapshotCamera_Int32_Single_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686210);
		SnapshotCamera.NativeMethodInfoPtr_TakeObjectSnapshot_Public_Texture2D_GameObject_Color_Int32_Int32_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686211);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Int32_Int32_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686212);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Static_SnapshotCamera_String_Single_String_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686213);
		SnapshotCamera.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686214);
		SnapshotCamera.NativeMethodInfoPtr_TakePrefabSnapshot_Public_Texture2D_GameObject_Vector3_Quaternion_Vector3_Int32_Int32_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686215);
		SnapshotCamera.NativeMethodInfoPtr_SavePNG_Public_Static_FileInfo_Texture2D_String_String_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686216);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Static_FileInfo_Texture2D_String_String_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686217);
		SnapshotCamera.NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Vector3_Quaternion_Vector3_Int32_Int32_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, 100686218);
	}

	// Token: 0x06009254 RID: 37460 RVA: 0x000057FC File Offset: 0x000039FC
	public SnapshotCamera(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17001CE7 RID: 7399
	// (get) Token: 0x06009255 RID: 37461 RVA: 0x00306A98 File Offset: 0x00304C98
	// (set) Token: 0x06009256 RID: 37462 RVA: 0x00306ACC File Offset: 0x00304CCC
	public unsafe Camera field_Private_Camera_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SnapshotCamera.NativeFieldInfoPtr_field_Private_Camera_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SnapshotCamera.NativeFieldInfoPtr_field_Private_Camera_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001CE8 RID: 7400
	// (get) Token: 0x06009257 RID: 37463 RVA: 0x00306AF4 File Offset: 0x00304CF4
	// (set) Token: 0x06009258 RID: 37464 RVA: 0x00306B1C File Offset: 0x00304D1C
	public unsafe int field_Private_Int32_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SnapshotCamera.NativeFieldInfoPtr_field_Private_Int32_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SnapshotCamera.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
		}
	}

	// Token: 0x17001CE9 RID: 7401
	// (get) Token: 0x06009259 RID: 37465 RVA: 0x00306B40 File Offset: 0x00304D40
	// (set) Token: 0x0600925A RID: 37466 RVA: 0x00306B68 File Offset: 0x00304D68
	public unsafe Vector3 defaultPositionOffset
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SnapshotCamera.NativeFieldInfoPtr_defaultPositionOffset);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SnapshotCamera.NativeFieldInfoPtr_defaultPositionOffset)) = value;
		}
	}

	// Token: 0x17001CEA RID: 7402
	// (get) Token: 0x0600925B RID: 37467 RVA: 0x00306B8C File Offset: 0x00304D8C
	// (set) Token: 0x0600925C RID: 37468 RVA: 0x00306BB4 File Offset: 0x00304DB4
	public unsafe Vector3 defaultRotation
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SnapshotCamera.NativeFieldInfoPtr_defaultRotation);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SnapshotCamera.NativeFieldInfoPtr_defaultRotation)) = value;
		}
	}

	// Token: 0x17001CEB RID: 7403
	// (get) Token: 0x0600925D RID: 37469 RVA: 0x00306BD8 File Offset: 0x00304DD8
	// (set) Token: 0x0600925E RID: 37470 RVA: 0x00306C00 File Offset: 0x00304E00
	public unsafe Vector3 defaultScale
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SnapshotCamera.NativeFieldInfoPtr_defaultScale);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SnapshotCamera.NativeFieldInfoPtr_defaultScale)) = value;
		}
	}

	// Token: 0x040075F6 RID: 30198
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Camera_0;

	// Token: 0x040075F7 RID: 30199
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

	// Token: 0x040075F8 RID: 30200
	private static readonly IntPtr NativeFieldInfoPtr_defaultPositionOffset;

	// Token: 0x040075F9 RID: 30201
	private static readonly IntPtr NativeFieldInfoPtr_defaultRotation;

	// Token: 0x040075FA RID: 30202
	private static readonly IntPtr NativeFieldInfoPtr_defaultScale;

	// Token: 0x040075FB RID: 30203
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_String_String_0;

	// Token: 0x040075FC RID: 30204
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique_GameObject_Vector3_Quaternion_Vector3_PDM_0;

	// Token: 0x040075FD RID: 30205
	private static readonly IntPtr NativeMethodInfoPtr_SavePNG_Public_Static_FileInfo_Il2CppStructArray_1_Byte_String_String_0;

	// Token: 0x040075FE RID: 30206
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_0;

	// Token: 0x040075FF RID: 30207
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_GameObject_GameObject_Vector3_Quaternion_Vector3_PDM_0;

	// Token: 0x04007600 RID: 30208
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_SnapshotCamera_Int32_Single_String_PDM_0;

	// Token: 0x04007601 RID: 30209
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_1;

	// Token: 0x04007602 RID: 30210
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique_GameObject_Vector3_Quaternion_Vector3_PDM_1;

	// Token: 0x04007603 RID: 30211
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_FileInfo_Texture2D_String_String_0;

	// Token: 0x04007604 RID: 30212
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_SnapshotCamera_String_Single_String_PDM_0;

	// Token: 0x04007605 RID: 30213
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_2;

	// Token: 0x04007606 RID: 30214
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_GameObject_GameObject_Vector3_Quaternion_Vector3_PDM_1;

	// Token: 0x04007607 RID: 30215
	private static readonly IntPtr NativeMethodInfoPtr_TakePrefabSnapshot_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_0;

	// Token: 0x04007608 RID: 30216
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_GameObject_GameObject_Vector3_Quaternion_Vector3_PDM_2;

	// Token: 0x04007609 RID: 30217
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_FileInfo_Il2CppStructArray_1_Byte_String_String_PDM_0;

	// Token: 0x0400760A RID: 30218
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_GameObject_GameObject_Vector3_Quaternion_Vector3_PDM_3;

	// Token: 0x0400760B RID: 30219
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Int32_Int32_0;

	// Token: 0x0400760C RID: 30220
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_FileInfo_Texture2D_String_String_1;

	// Token: 0x0400760D RID: 30221
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique_GameObject_Vector3_Quaternion_Vector3_PDM_2;

	// Token: 0x0400760E RID: 30222
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Int32_Int32_PDM_0;

	// Token: 0x0400760F RID: 30223
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_GameObject_PDM_0;

	// Token: 0x04007610 RID: 30224
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Int32_Int32_PDM_0;

	// Token: 0x04007611 RID: 30225
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Vector3_Quaternion_Vector3_Int32_Int32_PDM_0;

	// Token: 0x04007612 RID: 30226
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_GameObject_PDM_1;

	// Token: 0x04007613 RID: 30227
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_3;

	// Token: 0x04007614 RID: 30228
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Vector3_Quaternion_Vector3_Int32_Int32_PDM_1;

	// Token: 0x04007615 RID: 30229
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Int32_Int32_PDM_1;

	// Token: 0x04007616 RID: 30230
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_SnapshotCamera_Int32_Single_String_PDM_1;

	// Token: 0x04007617 RID: 30231
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_GameObject_PDM_2;

	// Token: 0x04007618 RID: 30232
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_FileInfo_Texture2D_String_String_PDM_0;

	// Token: 0x04007619 RID: 30233
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Int32_Int32_PDM_2;

	// Token: 0x0400761A RID: 30234
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_FileInfo_Il2CppStructArray_1_Byte_String_String_PDM_1;

	// Token: 0x0400761B RID: 30235
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_GameObject_PDM_3;

	// Token: 0x0400761C RID: 30236
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_String_String_PDM_0;

	// Token: 0x0400761D RID: 30237
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_4;

	// Token: 0x0400761E RID: 30238
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_GameObject_PDM_4;

	// Token: 0x0400761F RID: 30239
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_5;

	// Token: 0x04007620 RID: 30240
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Int32_Int32_PDM_3;

	// Token: 0x04007621 RID: 30241
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Texture2D_Color_Int32_Int32_0;

	// Token: 0x04007622 RID: 30242
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_SnapshotCamera_Int32_Single_String_PDM_2;

	// Token: 0x04007623 RID: 30243
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_6;

	// Token: 0x04007624 RID: 30244
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Int32_Int32_PDM_4;

	// Token: 0x04007625 RID: 30245
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique_GameObject_Vector3_Quaternion_Vector3_PDM_3;

	// Token: 0x04007626 RID: 30246
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_GameObject_0;

	// Token: 0x04007627 RID: 30247
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_FileInfo_Texture2D_String_String_PDM_1;

	// Token: 0x04007628 RID: 30248
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Texture2D_Color_Int32_Int32_PDM_0;

	// Token: 0x04007629 RID: 30249
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_FileInfo_Il2CppStructArray_1_Byte_String_String_PDM_2;

	// Token: 0x0400762A RID: 30250
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Vector3_Quaternion_Vector3_Int32_Int32_PDM_2;

	// Token: 0x0400762B RID: 30251
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_FileInfo_Texture2D_String_String_2;

	// Token: 0x0400762C RID: 30252
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_FileInfo_Texture2D_String_String_3;

	// Token: 0x0400762D RID: 30253
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_7;

	// Token: 0x0400762E RID: 30254
	private static readonly IntPtr NativeMethodInfoPtr_TakeObjectSnapshot_Public_Texture2D_GameObject_Vector3_Quaternion_Vector3_Int32_Int32_1;

	// Token: 0x0400762F RID: 30255
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_SnapshotCamera_String_Single_String_PDM_1;

	// Token: 0x04007630 RID: 30256
	private static readonly IntPtr NativeMethodInfoPtr_TakeObjectSnapshot_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_0;

	// Token: 0x04007631 RID: 30257
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique_GameObject_Vector3_Quaternion_Vector3_PDM_4;

	// Token: 0x04007632 RID: 30258
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_String_String_PDM_1;

	// Token: 0x04007633 RID: 30259
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Texture2D_Color_Int32_Int32_PDM_1;

	// Token: 0x04007634 RID: 30260
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_SnapshotCamera_String_Single_String_PDM_2;

	// Token: 0x04007635 RID: 30261
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Int32_Int32_0;

	// Token: 0x04007636 RID: 30262
	private static readonly IntPtr NativeMethodInfoPtr_TakePrefabSnapshot_Public_Texture2D_GameObject_Int32_Int32_1;

	// Token: 0x04007637 RID: 30263
	private static readonly IntPtr NativeMethodInfoPtr_MakeSnapshotCamera_Public_Static_SnapshotCamera_String_Single_String_0;

	// Token: 0x04007638 RID: 30264
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_8;

	// Token: 0x04007639 RID: 30265
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_9;

	// Token: 0x0400763A RID: 30266
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Vector3_Quaternion_Vector3_Int32_Int32_PDM_3;

	// Token: 0x0400763B RID: 30267
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_GameObject_GameObject_Vector3_Quaternion_Vector3_PDM_4;

	// Token: 0x0400763C RID: 30268
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_SnapshotCamera_String_Single_String_PDM_3;

	// Token: 0x0400763D RID: 30269
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_String_String_PDM_2;

	// Token: 0x0400763E RID: 30270
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Vector3_Quaternion_Vector3_Int32_Int32_0;

	// Token: 0x0400763F RID: 30271
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_SnapshotCamera_Int32_Single_String_PDM_3;

	// Token: 0x04007640 RID: 30272
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_String_String_PDM_3;

	// Token: 0x04007641 RID: 30273
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_SnapshotCamera_Int32_Single_String_PDM_4;

	// Token: 0x04007642 RID: 30274
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_10;

	// Token: 0x04007643 RID: 30275
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_11;

	// Token: 0x04007644 RID: 30276
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_12;

	// Token: 0x04007645 RID: 30277
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Vector3_Quaternion_Vector3_Int32_Int32_PDM_4;

	// Token: 0x04007646 RID: 30278
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Int32_Int32_PDM_5;

	// Token: 0x04007647 RID: 30279
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_FileInfo_Texture2D_String_String_PDM_2;

	// Token: 0x04007648 RID: 30280
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Vector3_Quaternion_Vector3_Int32_Int32_PDM_13;

	// Token: 0x04007649 RID: 30281
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Texture2D_Color_Int32_Int32_PDM_2;

	// Token: 0x0400764A RID: 30282
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_GameObject_GameObject_Vector3_Quaternion_Vector3_0;

	// Token: 0x0400764B RID: 30283
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_FileInfo_Texture2D_String_String_4;

	// Token: 0x0400764C RID: 30284
	private static readonly IntPtr NativeMethodInfoPtr_TakeObjectSnapshot_Public_Texture2D_GameObject_Int32_Int32_1;

	// Token: 0x0400764D RID: 30285
	private static readonly IntPtr NativeMethodInfoPtr_TakePrefabSnapshot_Public_Texture2D_GameObject_Color_Int32_Int32_1;

	// Token: 0x0400764E RID: 30286
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Int32_Int32_PDM_1;

	// Token: 0x0400764F RID: 30287
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Texture2D_Color_Int32_Int32_PDM_3;

	// Token: 0x04007650 RID: 30288
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique_GameObject_Vector3_Quaternion_Vector3_PDM_5;

	// Token: 0x04007651 RID: 30289
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Int32_Int32_PDM_2;

	// Token: 0x04007652 RID: 30290
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Vector3_Quaternion_Vector3_Int32_Int32_PDM_5;

	// Token: 0x04007653 RID: 30291
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_GameObject_GameObject_Vector3_Quaternion_Vector3_PDM_5;

	// Token: 0x04007654 RID: 30292
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Texture2D_Color_Int32_Int32_PDM_4;

	// Token: 0x04007655 RID: 30293
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_String_String_PDM_4;

	// Token: 0x04007656 RID: 30294
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_GameObject_GameObject_Vector3_Quaternion_Vector3_PDM_6;

	// Token: 0x04007657 RID: 30295
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_GameObject_GameObject_Vector3_Quaternion_Vector3_PDM_7;

	// Token: 0x04007658 RID: 30296
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Vector3_Quaternion_Vector3_Int32_Int32_PDM_6;

	// Token: 0x04007659 RID: 30297
	private static readonly IntPtr NativeMethodInfoPtr_MakeSnapshotCamera_Public_Static_SnapshotCamera_Int32_Single_String_0;

	// Token: 0x0400765A RID: 30298
	private static readonly IntPtr NativeMethodInfoPtr_TakeObjectSnapshot_Public_Texture2D_GameObject_Color_Int32_Int32_1;

	// Token: 0x0400765B RID: 30299
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Color_Int32_Int32_PDM_6;

	// Token: 0x0400765C RID: 30300
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_SnapshotCamera_String_Single_String_PDM_4;

	// Token: 0x0400765D RID: 30301
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

	// Token: 0x0400765E RID: 30302
	private static readonly IntPtr NativeMethodInfoPtr_TakePrefabSnapshot_Public_Texture2D_GameObject_Vector3_Quaternion_Vector3_Int32_Int32_1;

	// Token: 0x0400765F RID: 30303
	private static readonly IntPtr NativeMethodInfoPtr_SavePNG_Public_Static_FileInfo_Texture2D_String_String_5;

	// Token: 0x04007660 RID: 30304
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_FileInfo_Texture2D_String_String_PDM_3;

	// Token: 0x04007661 RID: 30305
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Texture2D_GameObject_Vector3_Quaternion_Vector3_Int32_Int32_PDM_7;

	// Token: 0x02000329 RID: 809
	[ObfuscatedName("SnapshotCamera/DCAENDMBABK")]
	public sealed class ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique : ValueType
	{
		// Token: 0x0600925F RID: 37471 RVA: 0x00306C24 File Offset: 0x00304E24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 334441, XrefRangeEnd = 334464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06009260 RID: 37472 RVA: 0x00306C6C File Offset: 0x00304E6C
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 334488, RefRangeEnd = 334500, XrefRangeStart = 334464, XrefRangeEnd = 334488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique(GameObject param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr__ctor_Public_Void_GameObject_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06009261 RID: 37473 RVA: 0x00306CD4 File Offset: 0x00304ED4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 334500, XrefRangeEnd = 334523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_1, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06009262 RID: 37474 RVA: 0x00306D1C File Offset: 0x00304F1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 334523, XrefRangeEnd = 334546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_2, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06009263 RID: 37475 RVA: 0x00306D64 File Offset: 0x00304F64
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 334569, RefRangeEnd = 334570, XrefRangeStart = 334546, XrefRangeEnd = 334569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06009264 RID: 37476 RVA: 0x00306DAC File Offset: 0x00304FAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 334570, XrefRangeEnd = 334593, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_3, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06009265 RID: 37477 RVA: 0x00306DF4 File Offset: 0x00304FF4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 334616, RefRangeEnd = 334617, XrefRangeStart = 334593, XrefRangeEnd = 334616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_4()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_4, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06009266 RID: 37478 RVA: 0x00306E3C File Offset: 0x0030503C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 334617, XrefRangeEnd = 334640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_5()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_5, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06009267 RID: 37479 RVA: 0x00306E84 File Offset: 0x00305084
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 334640, XrefRangeEnd = 334663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_6()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_6, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06009268 RID: 37480 RVA: 0x00306ECC File Offset: 0x003050CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 334663, XrefRangeEnd = 334686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_7()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_7, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06009269 RID: 37481 RVA: 0x00306F14 File Offset: 0x00305114
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 334686, XrefRangeEnd = 334709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_8()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_8, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600926A RID: 37482 RVA: 0x00306F5C File Offset: 0x0030515C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 334709, XrefRangeEnd = 334732, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_9()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_9, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600926B RID: 37483 RVA: 0x00306FA4 File Offset: 0x003051A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 334732, XrefRangeEnd = 334755, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_10()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_10, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600926C RID: 37484 RVA: 0x00306FEC File Offset: 0x003051EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 334755, XrefRangeEnd = 334778, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_11()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_11, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600926D RID: 37485 RVA: 0x00307034 File Offset: 0x00305234
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 334778, XrefRangeEnd = 334801, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_12()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_12, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600926E RID: 37486 RVA: 0x0030707C File Offset: 0x0030527C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 334801, XrefRangeEnd = 334824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_13()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_13, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600926F RID: 37487 RVA: 0x003070C4 File Offset: 0x003052C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 334824, XrefRangeEnd = 334847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_14()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_14, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06009270 RID: 37488 RVA: 0x0030710C File Offset: 0x0030530C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 334847, XrefRangeEnd = 334870, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_15()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_15, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06009271 RID: 37489 RVA: 0x00307154 File Offset: 0x00305354
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 334870, XrefRangeEnd = 334893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_16()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_16, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06009272 RID: 37490 RVA: 0x0030719C File Offset: 0x0030539C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 334916, RefRangeEnd = 334917, XrefRangeStart = 334893, XrefRangeEnd = 334916, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_17()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_17, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06009273 RID: 37491 RVA: 0x003071E4 File Offset: 0x003053E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 334917, XrefRangeEnd = 334940, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_18()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_18, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06009274 RID: 37492 RVA: 0x0030722C File Offset: 0x0030542C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 334940, XrefRangeEnd = 334963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_19()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_19, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06009275 RID: 37493 RVA: 0x00307274 File Offset: 0x00305474
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 334963, XrefRangeEnd = 334986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_20()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_20, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06009276 RID: 37494 RVA: 0x003072BC File Offset: 0x003054BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 334986, XrefRangeEnd = 335009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_21()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_21, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06009277 RID: 37495 RVA: 0x00307304 File Offset: 0x00305504
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 335009, XrefRangeEnd = 335032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_22()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_22, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06009278 RID: 37496 RVA: 0x0030734C File Offset: 0x0030554C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 335032, XrefRangeEnd = 335055, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_23()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_23, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06009279 RID: 37497 RVA: 0x00307394 File Offset: 0x00305594
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 335078, RefRangeEnd = 335079, XrefRangeStart = 335055, XrefRangeEnd = 335078, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_24()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_24, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600927A RID: 37498 RVA: 0x003073DC File Offset: 0x003055DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 335079, XrefRangeEnd = 335102, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_25()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_25, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600927B RID: 37499 RVA: 0x00307424 File Offset: 0x00305624
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 335102, XrefRangeEnd = 335125, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_26()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_26, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600927C RID: 37500 RVA: 0x0030746C File Offset: 0x0030566C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 335125, XrefRangeEnd = 335148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_27()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_27, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600927D RID: 37501 RVA: 0x003074B4 File Offset: 0x003056B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 335148, XrefRangeEnd = 335171, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_28()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_28, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600927E RID: 37502 RVA: 0x003074FC File Offset: 0x003056FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 335171, XrefRangeEnd = 335194, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_29()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_29, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600927F RID: 37503 RVA: 0x00307544 File Offset: 0x00305744
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 335194, XrefRangeEnd = 335217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_30()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_30, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06009280 RID: 37504 RVA: 0x0030758C File Offset: 0x0030578C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 335217, XrefRangeEnd = 335240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_31()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_31, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06009281 RID: 37505 RVA: 0x003075D4 File Offset: 0x003057D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 335263, RefRangeEnd = 335264, XrefRangeStart = 335240, XrefRangeEnd = 335263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_32()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_32, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06009282 RID: 37506 RVA: 0x0030761C File Offset: 0x0030581C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 335264, XrefRangeEnd = 335287, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_33()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_33, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06009283 RID: 37507 RVA: 0x00307664 File Offset: 0x00305864
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 335287, XrefRangeEnd = 335310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_34()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_34, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06009284 RID: 37508 RVA: 0x003076AC File Offset: 0x003058AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 335310, XrefRangeEnd = 335333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_35()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_35, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06009285 RID: 37509 RVA: 0x003076F4 File Offset: 0x003058F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 335333, XrefRangeEnd = 335356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_36()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_36, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06009286 RID: 37510 RVA: 0x0030773C File Offset: 0x0030593C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 335379, RefRangeEnd = 335380, XrefRangeStart = 335356, XrefRangeEnd = 335379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_37()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_37, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06009287 RID: 37511 RVA: 0x00307784 File Offset: 0x00305984
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 335380, XrefRangeEnd = 335403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_38()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_38, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06009288 RID: 37512 RVA: 0x003077CC File Offset: 0x003059CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 335403, XrefRangeEnd = 335426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_39()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_39, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06009289 RID: 37513 RVA: 0x00307814 File Offset: 0x00305A14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 335426, XrefRangeEnd = 335449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_40()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_40, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600928A RID: 37514 RVA: 0x0030785C File Offset: 0x00305A5C
		// Note: this type is marked as 'beforefieldinit'.
		static ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique()
		{
			Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SnapshotCamera>.NativeClassPtr, "DCAENDMBABK");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr);
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeFieldInfoPtr_field_Private_GameObject_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, "AEIHBDLOHDJ");
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeFieldInfoPtr_field_Private_Vector3_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, "PFCFCJFDLEP");
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeFieldInfoPtr_field_Private_Quaternion_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, "FEJGFDOCPFG");
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeFieldInfoPtr_field_Private_Vector3_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, "DNOEFOHEKNK");
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeFieldInfoPtr_field_Private_Dictionary_2_GameObject_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, "JIIEEGFBBEG");
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, 100686219);
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr__ctor_Public_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, 100686220);
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, 100686221);
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, 100686222);
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, 100686223);
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, 100686224);
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, 100686225);
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, 100686226);
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, 100686227);
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, 100686228);
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, 100686229);
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, 100686230);
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, 100686231);
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, 100686232);
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, 100686233);
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, 100686234);
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_14 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, 100686235);
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_15 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, 100686236);
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_16 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, 100686237);
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_17 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, 100686238);
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_18 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, 100686239);
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_19 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, 100686240);
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_20 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, 100686241);
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_21 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, 100686242);
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_22 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, 100686243);
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_23 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, 100686244);
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_24 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, 100686245);
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_25 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, 100686246);
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_26 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, 100686247);
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_27 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, 100686248);
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_28 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, 100686249);
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_29 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, 100686250);
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_30 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, 100686251);
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_31 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, 100686252);
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_32 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, 100686253);
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_33 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, 100686254);
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_34 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, 100686255);
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_35 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, 100686256);
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_36 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, 100686257);
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_37 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, 100686258);
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_38 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, 100686259);
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_39 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, 100686260);
			SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeMethodInfoPtr_Method_Public_Void_PDM_40 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr, 100686261);
		}

		// Token: 0x0600928B RID: 37515 RVA: 0x0000BB3E File Offset: 0x00009D3E
		public ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600928C RID: 37516 RVA: 0x00307C47 File Offset: 0x00305E47
		public ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique>.NativeClassPtr))
		{
		}

		// Token: 0x17001CEC RID: 7404
		// (get) Token: 0x0600928D RID: 37517 RVA: 0x00307C5C File Offset: 0x00305E5C
		// (set) Token: 0x0600928E RID: 37518 RVA: 0x00307C90 File Offset: 0x00305E90
		public unsafe GameObject field_Private_GameObject_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeFieldInfoPtr_field_Private_GameObject_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeFieldInfoPtr_field_Private_GameObject_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001CED RID: 7405
		// (get) Token: 0x0600928F RID: 37519 RVA: 0x00307CB8 File Offset: 0x00305EB8
		// (set) Token: 0x06009290 RID: 37520 RVA: 0x00307CE0 File Offset: 0x00305EE0
		public unsafe Vector3 field_Private_Vector3_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeFieldInfoPtr_field_Private_Vector3_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeFieldInfoPtr_field_Private_Vector3_0)) = value;
			}
		}

		// Token: 0x17001CEE RID: 7406
		// (get) Token: 0x06009291 RID: 37521 RVA: 0x00307D04 File Offset: 0x00305F04
		// (set) Token: 0x06009292 RID: 37522 RVA: 0x00307D2C File Offset: 0x00305F2C
		public unsafe Quaternion field_Private_Quaternion_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeFieldInfoPtr_field_Private_Quaternion_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeFieldInfoPtr_field_Private_Quaternion_0)) = value;
			}
		}

		// Token: 0x17001CEF RID: 7407
		// (get) Token: 0x06009293 RID: 37523 RVA: 0x00307D50 File Offset: 0x00305F50
		// (set) Token: 0x06009294 RID: 37524 RVA: 0x00307D78 File Offset: 0x00305F78
		public unsafe Vector3 field_Private_Vector3_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeFieldInfoPtr_field_Private_Vector3_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeFieldInfoPtr_field_Private_Vector3_1)) = value;
			}
		}

		// Token: 0x17001CF0 RID: 7408
		// (get) Token: 0x06009295 RID: 37525 RVA: 0x00307D9C File Offset: 0x00305F9C
		// (set) Token: 0x06009296 RID: 37526 RVA: 0x00307DD0 File Offset: 0x00305FD0
		public unsafe Dictionary<GameObject, int> field_Private_Dictionary_2_GameObject_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeFieldInfoPtr_field_Private_Dictionary_2_GameObject_Int32_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<GameObject, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SnapshotCamera.ValueTypeNPrivateSealedGaAEVePFQuFEDNVeDi2Unique.NativeFieldInfoPtr_field_Private_Dictionary_2_GameObject_Int32_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04007662 RID: 30306
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_GameObject_0;

		// Token: 0x04007663 RID: 30307
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector3_0;

		// Token: 0x04007664 RID: 30308
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Quaternion_0;

		// Token: 0x04007665 RID: 30309
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector3_1;

		// Token: 0x04007666 RID: 30310
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Dictionary_2_GameObject_Int32_0;

		// Token: 0x04007667 RID: 30311
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_0;

		// Token: 0x04007668 RID: 30312
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_GameObject_0;

		// Token: 0x04007669 RID: 30313
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_1;

		// Token: 0x0400766A RID: 30314
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_2;

		// Token: 0x0400766B RID: 30315
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_0;

		// Token: 0x0400766C RID: 30316
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_3;

		// Token: 0x0400766D RID: 30317
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_4;

		// Token: 0x0400766E RID: 30318
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_5;

		// Token: 0x0400766F RID: 30319
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_6;

		// Token: 0x04007670 RID: 30320
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_7;

		// Token: 0x04007671 RID: 30321
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_8;

		// Token: 0x04007672 RID: 30322
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_9;

		// Token: 0x04007673 RID: 30323
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_10;

		// Token: 0x04007674 RID: 30324
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_11;

		// Token: 0x04007675 RID: 30325
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_12;

		// Token: 0x04007676 RID: 30326
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_13;

		// Token: 0x04007677 RID: 30327
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_14;

		// Token: 0x04007678 RID: 30328
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_15;

		// Token: 0x04007679 RID: 30329
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_16;

		// Token: 0x0400767A RID: 30330
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_17;

		// Token: 0x0400767B RID: 30331
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_18;

		// Token: 0x0400767C RID: 30332
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_19;

		// Token: 0x0400767D RID: 30333
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_20;

		// Token: 0x0400767E RID: 30334
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_21;

		// Token: 0x0400767F RID: 30335
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_22;

		// Token: 0x04007680 RID: 30336
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_23;

		// Token: 0x04007681 RID: 30337
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_24;

		// Token: 0x04007682 RID: 30338
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_25;

		// Token: 0x04007683 RID: 30339
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_26;

		// Token: 0x04007684 RID: 30340
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_27;

		// Token: 0x04007685 RID: 30341
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_28;

		// Token: 0x04007686 RID: 30342
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_29;

		// Token: 0x04007687 RID: 30343
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_30;

		// Token: 0x04007688 RID: 30344
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_31;

		// Token: 0x04007689 RID: 30345
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_32;

		// Token: 0x0400768A RID: 30346
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_33;

		// Token: 0x0400768B RID: 30347
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_34;

		// Token: 0x0400768C RID: 30348
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_35;

		// Token: 0x0400768D RID: 30349
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_36;

		// Token: 0x0400768E RID: 30350
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_37;

		// Token: 0x0400768F RID: 30351
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_38;

		// Token: 0x04007690 RID: 30352
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_39;

		// Token: 0x04007691 RID: 30353
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_40;
	}
}
