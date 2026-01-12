using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.XR;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000185 RID: 389
	public class XRSystem : Object
	{
		// Token: 0x060017C6 RID: 6086 RVA: 0x00067598 File Offset: 0x00065798
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 739762, XrefRangeEnd = 739813, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XRSystem()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XRSystem>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRSystem.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017C7 RID: 6087 RVA: 0x000675E4 File Offset: 0x000657E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 739836, RefRangeEnd = 739837, XrefRangeStart = 739813, XrefRangeEnd = 739836, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitializeXRSystemData(XRSystemData data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRSystem.NativeMethodInfoPtr_InitializeXRSystemData_Internal_Void_XRSystemData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060017C8 RID: 6088 RVA: 0x00067640 File Offset: 0x00065840
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 739847, RefRangeEnd = 739851, XrefRangeStart = 739837, XrefRangeEnd = 739847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetDisplaySubsystem()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRSystem.NativeMethodInfoPtr_GetDisplaySubsystem_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017C9 RID: 6089 RVA: 0x00067674 File Offset: 0x00065874
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 739851, XrefRangeEnd = 739880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void XRSystemInit()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRSystem.NativeMethodInfoPtr_XRSystemInit_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017CA RID: 6090 RVA: 0x000676A8 File Offset: 0x000658A8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 739902, RefRangeEnd = 739904, XrefRangeStart = 739880, XrefRangeEnd = 739902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UpdateMSAALevel(int level)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref level;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRSystem.NativeMethodInfoPtr_UpdateMSAALevel_Internal_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060017CB RID: 6091 RVA: 0x000676F0 File Offset: 0x000658F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 739904, XrefRangeEnd = 739908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetMSAALevel()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRSystem.NativeMethodInfoPtr_GetMSAALevel_Internal_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060017CC RID: 6092 RVA: 0x00067734 File Offset: 0x00065934
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 739923, RefRangeEnd = 739925, XrefRangeStart = 739908, XrefRangeEnd = 739923, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UpdateRenderScale(float renderScale)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref renderScale;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRSystem.NativeMethodInfoPtr_UpdateRenderScale_Internal_Static_Void_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060017CD RID: 6093 RVA: 0x0006777C File Offset: 0x0006597C
		[CallerCount(0)]
		public unsafe int GetMaxViews()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRSystem.NativeMethodInfoPtr_GetMaxViews_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060017CE RID: 6094 RVA: 0x000677CC File Offset: 0x000659CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 739928, RefRangeEnd = 739929, XrefRangeStart = 739925, XrefRangeEnd = 739928, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BeginLateLatching(Camera camera, XRPass xrPass)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(xrPass);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRSystem.NativeMethodInfoPtr_BeginLateLatching_Internal_Void_Camera_XRPass_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017CF RID: 6095 RVA: 0x00067840 File Offset: 0x00065A40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 739929, XrefRangeEnd = 739930, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EndLateLatching(Camera camera, XRPass xrPass)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(xrPass);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRSystem.NativeMethodInfoPtr_EndLateLatching_Internal_Void_Camera_XRPass_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017D0 RID: 6096 RVA: 0x000678B4 File Offset: 0x00065AB4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 739960, RefRangeEnd = 739961, XrefRangeStart = 739930, XrefRangeEnd = 739960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<XRPass> SetupFrame(Camera camera, bool enableXRRendering)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref enableXRRendering;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRSystem.NativeMethodInfoPtr_SetupFrame_Internal_List_1_XRPass_Camera_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<XRPass>>(intPtr3) : null;
		}

		// Token: 0x060017D1 RID: 6097 RVA: 0x00067934 File Offset: 0x00065B34
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 739977, RefRangeEnd = 739979, XrefRangeStart = 739961, XrefRangeEnd = 739977, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReleaseFrame()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRSystem.NativeMethodInfoPtr_ReleaseFrame_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017D2 RID: 6098 RVA: 0x00067978 File Offset: 0x00065B78
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 739989, RefRangeEnd = 739993, XrefRangeStart = 739979, XrefRangeEnd = 739989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool RefreshXrSdk()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRSystem.NativeMethodInfoPtr_RefreshXrSdk_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060017D3 RID: 6099 RVA: 0x000679C8 File Offset: 0x00065BC8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 740033, RefRangeEnd = 740034, XrefRangeStart = 739993, XrefRangeEnd = 740033, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateCameraData(ref CameraData baseCameraData, [In] ref XRPass xr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(baseCameraData);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(xr);
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(XRSystem.NativeMethodInfoPtr_UpdateCameraData_Internal_Void_byref_CameraData_byref_XRPass_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			xr = ((intPtr4 == 0) ? null : new XRPass(intPtr4));
		}

		// Token: 0x060017D4 RID: 6100 RVA: 0x00067A5C File Offset: 0x00065C5C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 740052, RefRangeEnd = 740054, XrefRangeStart = 740034, XrefRangeEnd = 740052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateFromCamera(ref XRPass xrPass, CameraData cameraData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(xrPass);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cameraData));
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(XRSystem.NativeMethodInfoPtr_UpdateFromCamera_Internal_Void_byref_XRPass_CameraData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			xrPass = ((intPtr4 == 0) ? null : new XRPass(intPtr4));
		}

		// Token: 0x060017D5 RID: 6101 RVA: 0x00067AF4 File Offset: 0x00065CF4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 740096, RefRangeEnd = 740097, XrefRangeStart = 740054, XrefRangeEnd = 740096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateLayoutFromXrSdk(Camera camera, bool singlePassAllowed)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref singlePassAllowed;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRSystem.NativeMethodInfoPtr_CreateLayoutFromXrSdk_Private_Void_Camera_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017D6 RID: 6102 RVA: 0x00067B60 File Offset: 0x00065D60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 740097, XrefRangeEnd = 740102, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRSystem.NativeMethodInfoPtr_Dispose_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017D7 RID: 6103 RVA: 0x00067BA4 File Offset: 0x00065DA4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 740108, RefRangeEnd = 740112, XrefRangeStart = 740102, XrefRangeEnd = 740108, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddPassToFrame(XRPass xrPass)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(xrPass);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRSystem.NativeMethodInfoPtr_AddPassToFrame_Internal_Void_XRPass_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060017D8 RID: 6104 RVA: 0x00067C00 File Offset: 0x00065E00
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 740198, RefRangeEnd = 740199, XrefRangeStart = 740112, XrefRangeEnd = 740198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RenderMirrorView(CommandBuffer cmd, Camera camera)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(camera);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRSystem.NativeMethodInfoPtr_RenderMirrorView_Internal_Void_CommandBuffer_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017D9 RID: 6105 RVA: 0x00067C74 File Offset: 0x00065E74
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OverrideForAutomatedTests(Camera camera)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRSystem.NativeMethodInfoPtr_OverrideForAutomatedTests_Private_Void_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060017DA RID: 6106 RVA: 0x00067CD0 File Offset: 0x00065ED0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 740205, RefRangeEnd = 740206, XrefRangeStart = 740199, XrefRangeEnd = 740205, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool _CreateLayoutFromXrSdk_g__CanUseSinglePass_26_0(XRDisplaySubsystem.XRRenderPass renderPass, ref XRSystem.ValueTypeCompilerGeneratedNPrivateSealedCacaUnique A_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref renderPass;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(A_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRSystem.NativeMethodInfoPtr__CreateLayoutFromXrSdk_g__CanUseSinglePass_26_0_Internal_Static_Boolean_XRRenderPass_byref_ValueTypeCompilerGeneratedNPrivateSealedCacaUnique_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060017DB RID: 6107 RVA: 0x00067D3C File Offset: 0x00065F3C
		// Note: this type is marked as 'beforefieldinit'.
		static XRSystem()
		{
			Il2CppClassPointerStore<XRSystem>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "XRSystem");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XRSystem>.NativeClassPtr);
			XRSystem.NativeFieldInfoPtr_emptyPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRSystem>.NativeClassPtr, "emptyPass");
			XRSystem.NativeFieldInfoPtr_framePasses = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRSystem>.NativeClassPtr, "framePasses");
			XRSystem.NativeFieldInfoPtr_displayList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRSystem>.NativeClassPtr, "displayList");
			XRSystem.NativeFieldInfoPtr_display = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRSystem>.NativeClassPtr, "display");
			XRSystem.NativeFieldInfoPtr_msaaLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRSystem>.NativeClassPtr, "msaaLevel");
			XRSystem.NativeFieldInfoPtr_occlusionMeshMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRSystem>.NativeClassPtr, "occlusionMeshMaterial");
			XRSystem.NativeFieldInfoPtr_mirrorViewMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRSystem>.NativeClassPtr, "mirrorViewMaterial");
			XRSystem.NativeFieldInfoPtr_mirrorViewMaterialProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRSystem>.NativeClassPtr, "mirrorViewMaterialProperty");
			XRSystem.NativeFieldInfoPtr_testRenderTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRSystem>.NativeClassPtr, "testRenderTexture");
			XRSystem.NativeFieldInfoPtr_k_XRMirrorTag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRSystem>.NativeClassPtr, "k_XRMirrorTag");
			XRSystem.NativeFieldInfoPtr__XRMirrorProfilingSampler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRSystem>.NativeClassPtr, "_XRMirrorProfilingSampler");
			XRSystem.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRSystem>.NativeClassPtr, 100665371);
			XRSystem.NativeMethodInfoPtr_InitializeXRSystemData_Internal_Void_XRSystemData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRSystem>.NativeClassPtr, 100665372);
			XRSystem.NativeMethodInfoPtr_GetDisplaySubsystem_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRSystem>.NativeClassPtr, 100665373);
			XRSystem.NativeMethodInfoPtr_XRSystemInit_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRSystem>.NativeClassPtr, 100665374);
			XRSystem.NativeMethodInfoPtr_UpdateMSAALevel_Internal_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRSystem>.NativeClassPtr, 100665375);
			XRSystem.NativeMethodInfoPtr_GetMSAALevel_Internal_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRSystem>.NativeClassPtr, 100665376);
			XRSystem.NativeMethodInfoPtr_UpdateRenderScale_Internal_Static_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRSystem>.NativeClassPtr, 100665377);
			XRSystem.NativeMethodInfoPtr_GetMaxViews_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRSystem>.NativeClassPtr, 100665378);
			XRSystem.NativeMethodInfoPtr_BeginLateLatching_Internal_Void_Camera_XRPass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRSystem>.NativeClassPtr, 100665379);
			XRSystem.NativeMethodInfoPtr_EndLateLatching_Internal_Void_Camera_XRPass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRSystem>.NativeClassPtr, 100665380);
			XRSystem.NativeMethodInfoPtr_SetupFrame_Internal_List_1_XRPass_Camera_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRSystem>.NativeClassPtr, 100665381);
			XRSystem.NativeMethodInfoPtr_ReleaseFrame_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRSystem>.NativeClassPtr, 100665382);
			XRSystem.NativeMethodInfoPtr_RefreshXrSdk_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRSystem>.NativeClassPtr, 100665383);
			XRSystem.NativeMethodInfoPtr_UpdateCameraData_Internal_Void_byref_CameraData_byref_XRPass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRSystem>.NativeClassPtr, 100665384);
			XRSystem.NativeMethodInfoPtr_UpdateFromCamera_Internal_Void_byref_XRPass_CameraData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRSystem>.NativeClassPtr, 100665385);
			XRSystem.NativeMethodInfoPtr_CreateLayoutFromXrSdk_Private_Void_Camera_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRSystem>.NativeClassPtr, 100665386);
			XRSystem.NativeMethodInfoPtr_Dispose_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRSystem>.NativeClassPtr, 100665387);
			XRSystem.NativeMethodInfoPtr_AddPassToFrame_Internal_Void_XRPass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRSystem>.NativeClassPtr, 100665388);
			XRSystem.NativeMethodInfoPtr_RenderMirrorView_Internal_Void_CommandBuffer_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRSystem>.NativeClassPtr, 100665389);
			XRSystem.NativeMethodInfoPtr_OverrideForAutomatedTests_Private_Void_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRSystem>.NativeClassPtr, 100665390);
			XRSystem.NativeMethodInfoPtr__CreateLayoutFromXrSdk_g__CanUseSinglePass_26_0_Internal_Static_Boolean_XRRenderPass_byref_ValueTypeCompilerGeneratedNPrivateSealedCacaUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRSystem>.NativeClassPtr, 100665392);
		}

		// Token: 0x060017DC RID: 6108 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public XRSystem(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000894 RID: 2196
		// (get) Token: 0x060017DD RID: 6109 RVA: 0x00067FEC File Offset: 0x000661EC
		// (set) Token: 0x060017DE RID: 6110 RVA: 0x00068020 File Offset: 0x00066220
		public unsafe XRPass emptyPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRSystem.NativeFieldInfoPtr_emptyPass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XRPass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRSystem.NativeFieldInfoPtr_emptyPass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000895 RID: 2197
		// (get) Token: 0x060017DF RID: 6111 RVA: 0x00068048 File Offset: 0x00066248
		// (set) Token: 0x060017E0 RID: 6112 RVA: 0x0006807C File Offset: 0x0006627C
		public unsafe List<XRPass> framePasses
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRSystem.NativeFieldInfoPtr_framePasses);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<XRPass>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRSystem.NativeFieldInfoPtr_framePasses), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000896 RID: 2198
		// (get) Token: 0x060017E1 RID: 6113 RVA: 0x000680A4 File Offset: 0x000662A4
		// (set) Token: 0x060017E2 RID: 6114 RVA: 0x000680CF File Offset: 0x000662CF
		public unsafe static List<XRDisplaySubsystem> displayList
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XRSystem.NativeFieldInfoPtr_displayList, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<XRDisplaySubsystem>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XRSystem.NativeFieldInfoPtr_displayList, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000897 RID: 2199
		// (get) Token: 0x060017E3 RID: 6115 RVA: 0x000680E4 File Offset: 0x000662E4
		// (set) Token: 0x060017E4 RID: 6116 RVA: 0x00068118 File Offset: 0x00066318
		public unsafe XRDisplaySubsystem display
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRSystem.NativeFieldInfoPtr_display);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XRDisplaySubsystem>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRSystem.NativeFieldInfoPtr_display), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000898 RID: 2200
		// (get) Token: 0x060017E5 RID: 6117 RVA: 0x00068140 File Offset: 0x00066340
		// (set) Token: 0x060017E6 RID: 6118 RVA: 0x0006815E File Offset: 0x0006635E
		public unsafe static int msaaLevel
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(XRSystem.NativeFieldInfoPtr_msaaLevel, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XRSystem.NativeFieldInfoPtr_msaaLevel, (void*)(&value));
			}
		}

		// Token: 0x17000899 RID: 2201
		// (get) Token: 0x060017E7 RID: 6119 RVA: 0x00068170 File Offset: 0x00066370
		// (set) Token: 0x060017E8 RID: 6120 RVA: 0x000681A4 File Offset: 0x000663A4
		public unsafe Material occlusionMeshMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRSystem.NativeFieldInfoPtr_occlusionMeshMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRSystem.NativeFieldInfoPtr_occlusionMeshMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700089A RID: 2202
		// (get) Token: 0x060017E9 RID: 6121 RVA: 0x000681CC File Offset: 0x000663CC
		// (set) Token: 0x060017EA RID: 6122 RVA: 0x00068200 File Offset: 0x00066400
		public unsafe Material mirrorViewMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRSystem.NativeFieldInfoPtr_mirrorViewMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRSystem.NativeFieldInfoPtr_mirrorViewMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700089B RID: 2203
		// (get) Token: 0x060017EB RID: 6123 RVA: 0x00068228 File Offset: 0x00066428
		// (set) Token: 0x060017EC RID: 6124 RVA: 0x0006825C File Offset: 0x0006645C
		public unsafe MaterialPropertyBlock mirrorViewMaterialProperty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRSystem.NativeFieldInfoPtr_mirrorViewMaterialProperty);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MaterialPropertyBlock>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRSystem.NativeFieldInfoPtr_mirrorViewMaterialProperty), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700089C RID: 2204
		// (get) Token: 0x060017ED RID: 6125 RVA: 0x00068284 File Offset: 0x00066484
		// (set) Token: 0x060017EE RID: 6126 RVA: 0x000682B8 File Offset: 0x000664B8
		public unsafe RenderTexture testRenderTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRSystem.NativeFieldInfoPtr_testRenderTexture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRSystem.NativeFieldInfoPtr_testRenderTexture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700089D RID: 2205
		// (get) Token: 0x060017EF RID: 6127 RVA: 0x000682E0 File Offset: 0x000664E0
		// (set) Token: 0x060017F0 RID: 6128 RVA: 0x00068300 File Offset: 0x00066500
		public unsafe static string k_XRMirrorTag
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XRSystem.NativeFieldInfoPtr_k_XRMirrorTag, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XRSystem.NativeFieldInfoPtr_k_XRMirrorTag, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700089E RID: 2206
		// (get) Token: 0x060017F1 RID: 6129 RVA: 0x00068318 File Offset: 0x00066518
		// (set) Token: 0x060017F2 RID: 6130 RVA: 0x00068343 File Offset: 0x00066543
		public unsafe static ProfilingSampler _XRMirrorProfilingSampler
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XRSystem.NativeFieldInfoPtr__XRMirrorProfilingSampler, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XRSystem.NativeFieldInfoPtr__XRMirrorProfilingSampler, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040010F6 RID: 4342
		private static readonly IntPtr NativeFieldInfoPtr_emptyPass;

		// Token: 0x040010F7 RID: 4343
		private static readonly IntPtr NativeFieldInfoPtr_framePasses;

		// Token: 0x040010F8 RID: 4344
		private static readonly IntPtr NativeFieldInfoPtr_displayList;

		// Token: 0x040010F9 RID: 4345
		private static readonly IntPtr NativeFieldInfoPtr_display;

		// Token: 0x040010FA RID: 4346
		private static readonly IntPtr NativeFieldInfoPtr_msaaLevel;

		// Token: 0x040010FB RID: 4347
		private static readonly IntPtr NativeFieldInfoPtr_occlusionMeshMaterial;

		// Token: 0x040010FC RID: 4348
		private static readonly IntPtr NativeFieldInfoPtr_mirrorViewMaterial;

		// Token: 0x040010FD RID: 4349
		private static readonly IntPtr NativeFieldInfoPtr_mirrorViewMaterialProperty;

		// Token: 0x040010FE RID: 4350
		private static readonly IntPtr NativeFieldInfoPtr_testRenderTexture;

		// Token: 0x040010FF RID: 4351
		private static readonly IntPtr NativeFieldInfoPtr_k_XRMirrorTag;

		// Token: 0x04001100 RID: 4352
		private static readonly IntPtr NativeFieldInfoPtr__XRMirrorProfilingSampler;

		// Token: 0x04001101 RID: 4353
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x04001102 RID: 4354
		private static readonly IntPtr NativeMethodInfoPtr_InitializeXRSystemData_Internal_Void_XRSystemData_0;

		// Token: 0x04001103 RID: 4355
		private static readonly IntPtr NativeMethodInfoPtr_GetDisplaySubsystem_Private_Static_Void_0;

		// Token: 0x04001104 RID: 4356
		private static readonly IntPtr NativeMethodInfoPtr_XRSystemInit_Internal_Static_Void_0;

		// Token: 0x04001105 RID: 4357
		private static readonly IntPtr NativeMethodInfoPtr_UpdateMSAALevel_Internal_Static_Void_Int32_0;

		// Token: 0x04001106 RID: 4358
		private static readonly IntPtr NativeMethodInfoPtr_GetMSAALevel_Internal_Static_Int32_0;

		// Token: 0x04001107 RID: 4359
		private static readonly IntPtr NativeMethodInfoPtr_UpdateRenderScale_Internal_Static_Void_Single_0;

		// Token: 0x04001108 RID: 4360
		private static readonly IntPtr NativeMethodInfoPtr_GetMaxViews_Internal_Int32_0;

		// Token: 0x04001109 RID: 4361
		private static readonly IntPtr NativeMethodInfoPtr_BeginLateLatching_Internal_Void_Camera_XRPass_0;

		// Token: 0x0400110A RID: 4362
		private static readonly IntPtr NativeMethodInfoPtr_EndLateLatching_Internal_Void_Camera_XRPass_0;

		// Token: 0x0400110B RID: 4363
		private static readonly IntPtr NativeMethodInfoPtr_SetupFrame_Internal_List_1_XRPass_Camera_Boolean_0;

		// Token: 0x0400110C RID: 4364
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseFrame_Internal_Void_0;

		// Token: 0x0400110D RID: 4365
		private static readonly IntPtr NativeMethodInfoPtr_RefreshXrSdk_Internal_Boolean_0;

		// Token: 0x0400110E RID: 4366
		private static readonly IntPtr NativeMethodInfoPtr_UpdateCameraData_Internal_Void_byref_CameraData_byref_XRPass_0;

		// Token: 0x0400110F RID: 4367
		private static readonly IntPtr NativeMethodInfoPtr_UpdateFromCamera_Internal_Void_byref_XRPass_CameraData_0;

		// Token: 0x04001110 RID: 4368
		private static readonly IntPtr NativeMethodInfoPtr_CreateLayoutFromXrSdk_Private_Void_Camera_Boolean_0;

		// Token: 0x04001111 RID: 4369
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Internal_Void_0;

		// Token: 0x04001112 RID: 4370
		private static readonly IntPtr NativeMethodInfoPtr_AddPassToFrame_Internal_Void_XRPass_0;

		// Token: 0x04001113 RID: 4371
		private static readonly IntPtr NativeMethodInfoPtr_RenderMirrorView_Internal_Void_CommandBuffer_Camera_0;

		// Token: 0x04001114 RID: 4372
		private static readonly IntPtr NativeMethodInfoPtr_OverrideForAutomatedTests_Private_Void_Camera_0;

		// Token: 0x04001115 RID: 4373
		private static readonly IntPtr NativeMethodInfoPtr__CreateLayoutFromXrSdk_g__CanUseSinglePass_26_0_Internal_Static_Boolean_XRRenderPass_byref_ValueTypeCompilerGeneratedNPrivateSealedCacaUnique_0;

		// Token: 0x02000186 RID: 390
		public static class XRShaderIDs : Object
		{
			// Token: 0x060017F3 RID: 6131 RVA: 0x00068358 File Offset: 0x00066558
			// Note: this type is marked as 'beforefieldinit'.
			static XRShaderIDs()
			{
				Il2CppClassPointerStore<XRSystem.XRShaderIDs>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XRSystem>.NativeClassPtr, "XRShaderIDs");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XRSystem.XRShaderIDs>.NativeClassPtr);
				XRSystem.XRShaderIDs.NativeFieldInfoPtr__SourceTexArraySlice = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRSystem.XRShaderIDs>.NativeClassPtr, "_SourceTexArraySlice");
				XRSystem.XRShaderIDs.NativeFieldInfoPtr__SRGBRead = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRSystem.XRShaderIDs>.NativeClassPtr, "_SRGBRead");
				XRSystem.XRShaderIDs.NativeFieldInfoPtr__SRGBWrite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRSystem.XRShaderIDs>.NativeClassPtr, "_SRGBWrite");
			}

			// Token: 0x060017F4 RID: 6132 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public XRShaderIDs(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700089F RID: 2207
			// (get) Token: 0x060017F5 RID: 6133 RVA: 0x000683C0 File Offset: 0x000665C0
			// (set) Token: 0x060017F6 RID: 6134 RVA: 0x000683DE File Offset: 0x000665DE
			public unsafe static int _SourceTexArraySlice
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(XRSystem.XRShaderIDs.NativeFieldInfoPtr__SourceTexArraySlice, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XRSystem.XRShaderIDs.NativeFieldInfoPtr__SourceTexArraySlice, (void*)(&value));
				}
			}

			// Token: 0x170008A0 RID: 2208
			// (get) Token: 0x060017F7 RID: 6135 RVA: 0x000683F0 File Offset: 0x000665F0
			// (set) Token: 0x060017F8 RID: 6136 RVA: 0x0006840E File Offset: 0x0006660E
			public unsafe static int _SRGBRead
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(XRSystem.XRShaderIDs.NativeFieldInfoPtr__SRGBRead, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XRSystem.XRShaderIDs.NativeFieldInfoPtr__SRGBRead, (void*)(&value));
				}
			}

			// Token: 0x170008A1 RID: 2209
			// (get) Token: 0x060017F9 RID: 6137 RVA: 0x00068420 File Offset: 0x00066620
			// (set) Token: 0x060017FA RID: 6138 RVA: 0x0006843E File Offset: 0x0006663E
			public unsafe static int _SRGBWrite
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(XRSystem.XRShaderIDs.NativeFieldInfoPtr__SRGBWrite, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XRSystem.XRShaderIDs.NativeFieldInfoPtr__SRGBWrite, (void*)(&value));
				}
			}

			// Token: 0x04001116 RID: 4374
			private static readonly IntPtr NativeFieldInfoPtr__SourceTexArraySlice;

			// Token: 0x04001117 RID: 4375
			private static readonly IntPtr NativeFieldInfoPtr__SRGBRead;

			// Token: 0x04001118 RID: 4376
			private static readonly IntPtr NativeFieldInfoPtr__SRGBWrite;
		}

		// Token: 0x02000187 RID: 391
		[ObfuscatedName("UnityEngine.Rendering.Universal.XRSystem/<>c__DisplayClass26_0")]
		public sealed class ValueTypeCompilerGeneratedNPrivateSealedCacaUnique : ValueType
		{
			// Token: 0x060017FB RID: 6139 RVA: 0x0006844E File Offset: 0x0006664E
			// Note: this type is marked as 'beforefieldinit'.
			static ValueTypeCompilerGeneratedNPrivateSealedCacaUnique()
			{
				Il2CppClassPointerStore<XRSystem.ValueTypeCompilerGeneratedNPrivateSealedCacaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XRSystem>.NativeClassPtr, "<>c__DisplayClass26_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XRSystem.ValueTypeCompilerGeneratedNPrivateSealedCacaUnique>.NativeClassPtr);
				XRSystem.ValueTypeCompilerGeneratedNPrivateSealedCacaUnique.NativeFieldInfoPtr_camera = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRSystem.ValueTypeCompilerGeneratedNPrivateSealedCacaUnique>.NativeClassPtr, "camera");
			}

			// Token: 0x060017FC RID: 6140 RVA: 0x0001105C File Offset: 0x0000F25C
			public ValueTypeCompilerGeneratedNPrivateSealedCacaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060017FD RID: 6141 RVA: 0x00068482 File Offset: 0x00066682
			public ValueTypeCompilerGeneratedNPrivateSealedCacaUnique()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XRSystem.ValueTypeCompilerGeneratedNPrivateSealedCacaUnique>.NativeClassPtr))
			{
			}

			// Token: 0x170008A2 RID: 2210
			// (get) Token: 0x060017FE RID: 6142 RVA: 0x00068494 File Offset: 0x00066694
			// (set) Token: 0x060017FF RID: 6143 RVA: 0x000684C8 File Offset: 0x000666C8
			public unsafe Camera camera
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRSystem.ValueTypeCompilerGeneratedNPrivateSealedCacaUnique.NativeFieldInfoPtr_camera);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRSystem.ValueTypeCompilerGeneratedNPrivateSealedCacaUnique.NativeFieldInfoPtr_camera), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001119 RID: 4377
			private static readonly IntPtr NativeFieldInfoPtr_camera;
		}
	}
}
