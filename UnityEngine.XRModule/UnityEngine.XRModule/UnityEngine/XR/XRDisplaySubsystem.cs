using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Rendering;

namespace UnityEngine.XR
{
	// Token: 0x0200003B RID: 59
	public class XRDisplaySubsystem : IntegratedSubsystem<XRDisplaySubsystemDescriptor>
	{
		// Token: 0x06000123 RID: 291 RVA: 0x00004670 File Offset: 0x00002870
		[CallerCount(0)]
		public unsafe void InvokeDisplayFocusChanged(bool focus)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref focus;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRDisplaySubsystem.NativeMethodInfoPtr_InvokeDisplayFocusChanged_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000145 RID: 325 RVA: 0x00005332 File Offset: 0x00003532
		// (set) Token: 0x06000124 RID: 292 RVA: 0x000046C4 File Offset: 0x000028C4
		public unsafe float scaleOfAllRenderTargets
		{
			get
			{
				return XRDisplaySubsystem.get_scaleOfAllRenderTargetsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1172166, RefRangeEnd = 1172167, XrefRangeStart = 1172164, XrefRangeEnd = 1172166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRDisplaySubsystem.NativeMethodInfoPtr_set_scaleOfAllRenderTargets_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000146 RID: 326 RVA: 0x00005344 File Offset: 0x00003544
		// (set) Token: 0x06000125 RID: 293 RVA: 0x00004718 File Offset: 0x00002918
		public unsafe float zNear
		{
			get
			{
				return XRDisplaySubsystem.get_zNearDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1172169, RefRangeEnd = 1172170, XrefRangeStart = 1172167, XrefRangeEnd = 1172169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRDisplaySubsystem.NativeMethodInfoPtr_set_zNear_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000147 RID: 327 RVA: 0x00005356 File Offset: 0x00003556
		// (set) Token: 0x06000126 RID: 294 RVA: 0x0000476C File Offset: 0x0000296C
		public unsafe float zFar
		{
			get
			{
				return XRDisplaySubsystem.get_zFarDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1172172, RefRangeEnd = 1172173, XrefRangeStart = 1172170, XrefRangeEnd = 1172172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRDisplaySubsystem.NativeMethodInfoPtr_set_zFar_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000148 RID: 328 RVA: 0x00005368 File Offset: 0x00003568
		// (set) Token: 0x06000127 RID: 295 RVA: 0x000047C0 File Offset: 0x000029C0
		public unsafe bool sRGB
		{
			get
			{
				return XRDisplaySubsystem.get_sRGBDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1172175, RefRangeEnd = 1172177, XrefRangeStart = 1172173, XrefRangeEnd = 1172175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRDisplaySubsystem.NativeMethodInfoPtr_set_sRGB_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600014C RID: 332 RVA: 0x000053C1 File Offset: 0x000035C1
		// (set) Token: 0x06000128 RID: 296 RVA: 0x00004814 File Offset: 0x00002A14
		public unsafe XRDisplaySubsystem.TextureLayout textureLayout
		{
			get
			{
				return XRDisplaySubsystem.get_textureLayoutDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1172179, RefRangeEnd = 1172181, XrefRangeStart = 1172177, XrefRangeEnd = 1172179, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRDisplaySubsystem.NativeMethodInfoPtr_set_textureLayout_Public_set_Void_TextureLayout_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00004868 File Offset: 0x00002A68
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1172183, RefRangeEnd = 1172184, XrefRangeStart = 1172181, XrefRangeEnd = 1172183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetMSAALevel(int level)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref level;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRDisplaySubsystem.NativeMethodInfoPtr_SetMSAALevel_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000151 RID: 337 RVA: 0x0000541B File Offset: 0x0000361B
		// (set) Token: 0x0600012A RID: 298 RVA: 0x000048BC File Offset: 0x00002ABC
		public unsafe bool disableLegacyRenderer
		{
			get
			{
				return XRDisplaySubsystem.get_disableLegacyRendererDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1172186, RefRangeEnd = 1172187, XrefRangeStart = 1172184, XrefRangeEnd = 1172186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRDisplaySubsystem.NativeMethodInfoPtr_set_disableLegacyRenderer_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00004910 File Offset: 0x00002B10
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1172189, RefRangeEnd = 1172190, XrefRangeStart = 1172187, XrefRangeEnd = 1172189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetRenderPassCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRDisplaySubsystem.NativeMethodInfoPtr_GetRenderPassCount_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00004960 File Offset: 0x00002B60
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1172192, RefRangeEnd = 1172194, XrefRangeStart = 1172190, XrefRangeEnd = 1172192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetRenderPass(int renderPassIndex, out XRDisplaySubsystem.XRRenderPass renderPass)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref renderPassIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &renderPass;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRDisplaySubsystem.NativeMethodInfoPtr_GetRenderPass_Public_Void_Int32_byref_XRRenderPass_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600012D RID: 301 RVA: 0x000049C8 File Offset: 0x00002BC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172194, XrefRangeEnd = 1172196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Internal_TryGetRenderPass(int renderPassIndex, out XRDisplaySubsystem.XRRenderPass renderPass)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref renderPassIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &renderPass;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRDisplaySubsystem.NativeMethodInfoPtr_Internal_TryGetRenderPass_Private_Boolean_Int32_byref_XRRenderPass_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00004A40 File Offset: 0x00002C40
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1172202, RefRangeEnd = 1172204, XrefRangeStart = 1172196, XrefRangeEnd = 1172202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EndRecordingIfLateLatched(Camera camera)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRDisplaySubsystem.NativeMethodInfoPtr_EndRecordingIfLateLatched_Public_Void_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00004A9C File Offset: 0x00002C9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172204, XrefRangeEnd = 1172206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Internal_TryEndRecordingIfLateLatched(Camera camera)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRDisplaySubsystem.NativeMethodInfoPtr_Internal_TryEndRecordingIfLateLatched_Private_Boolean_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00004B04 File Offset: 0x00002D04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1172212, RefRangeEnd = 1172213, XrefRangeStart = 1172206, XrefRangeEnd = 1172212, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BeginRecordingIfLateLatched(Camera camera)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRDisplaySubsystem.NativeMethodInfoPtr_BeginRecordingIfLateLatched_Public_Void_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00004B60 File Offset: 0x00002D60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172213, XrefRangeEnd = 1172215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Internal_TryBeginRecordingIfLateLatched(Camera camera)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRDisplaySubsystem.NativeMethodInfoPtr_Internal_TryBeginRecordingIfLateLatched_Private_Boolean_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00004BC8 File Offset: 0x00002DC8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1172221, RefRangeEnd = 1172223, XrefRangeStart = 1172215, XrefRangeEnd = 1172221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetCullingParameters(Camera camera, int cullingPassIndex, out ScriptableCullingParameters scriptableCullingParameters)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cullingPassIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &scriptableCullingParameters;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRDisplaySubsystem.NativeMethodInfoPtr_GetCullingParameters_Public_Void_Camera_Int32_byref_ScriptableCullingParameters_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00004C48 File Offset: 0x00002E48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172223, XrefRangeEnd = 1172225, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Internal_TryGetCullingParams(Camera camera, int cullingPassIndex, out ScriptableCullingParameters scriptableCullingParameters)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cullingPassIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &scriptableCullingParameters;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRDisplaySubsystem.NativeMethodInfoPtr_Internal_TryGetCullingParams_Private_Boolean_Camera_Int32_byref_ScriptableCullingParameters_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00004CD8 File Offset: 0x00002ED8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1172227, RefRangeEnd = 1172228, XrefRangeStart = 1172225, XrefRangeEnd = 1172227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetPreferredMirrorBlitMode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRDisplaySubsystem.NativeMethodInfoPtr_GetPreferredMirrorBlitMode_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00004D28 File Offset: 0x00002F28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1172230, RefRangeEnd = 1172231, XrefRangeStart = 1172228, XrefRangeEnd = 1172230, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetMirrorViewBlitDesc(RenderTexture mirrorRt, out XRDisplaySubsystem.XRMirrorViewBlitDesc outDesc, int mode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mirrorRt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &outDesc;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRDisplaySubsystem.NativeMethodInfoPtr_GetMirrorViewBlitDesc_Public_Boolean_RenderTexture_byref_XRMirrorViewBlitDesc_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00004DB8 File Offset: 0x00002FB8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1172233, RefRangeEnd = 1172234, XrefRangeStart = 1172231, XrefRangeEnd = 1172233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AddGraphicsThreadMirrorViewBlit(CommandBuffer cmd, bool allowGraphicsStateInvalidate, int mode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowGraphicsStateInvalidate;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRDisplaySubsystem.NativeMethodInfoPtr_AddGraphicsThreadMirrorViewBlit_Public_Boolean_CommandBuffer_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00004E48 File Offset: 0x00003048
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172234, XrefRangeEnd = 1172237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XRDisplaySubsystem()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XRDisplaySubsystem>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRDisplaySubsystem.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00004E94 File Offset: 0x00003094
		// Note: this type is marked as 'beforefieldinit'.
		static XRDisplaySubsystem()
		{
			Il2CppClassPointerStore<XRDisplaySubsystem>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.XRModule.dll", "UnityEngine.XR", "XRDisplaySubsystem");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XRDisplaySubsystem>.NativeClassPtr);
			XRDisplaySubsystem.NativeFieldInfoPtr_displayFocusChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRDisplaySubsystem>.NativeClassPtr, "displayFocusChanged");
			XRDisplaySubsystem.NativeMethodInfoPtr_InvokeDisplayFocusChanged_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRDisplaySubsystem>.NativeClassPtr, 100663338);
			XRDisplaySubsystem.NativeMethodInfoPtr_set_scaleOfAllRenderTargets_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRDisplaySubsystem>.NativeClassPtr, 100663339);
			XRDisplaySubsystem.NativeMethodInfoPtr_set_zNear_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRDisplaySubsystem>.NativeClassPtr, 100663340);
			XRDisplaySubsystem.NativeMethodInfoPtr_set_zFar_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRDisplaySubsystem>.NativeClassPtr, 100663341);
			XRDisplaySubsystem.NativeMethodInfoPtr_set_sRGB_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRDisplaySubsystem>.NativeClassPtr, 100663342);
			XRDisplaySubsystem.NativeMethodInfoPtr_set_textureLayout_Public_set_Void_TextureLayout_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRDisplaySubsystem>.NativeClassPtr, 100663343);
			XRDisplaySubsystem.NativeMethodInfoPtr_SetMSAALevel_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRDisplaySubsystem>.NativeClassPtr, 100663344);
			XRDisplaySubsystem.NativeMethodInfoPtr_set_disableLegacyRenderer_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRDisplaySubsystem>.NativeClassPtr, 100663345);
			XRDisplaySubsystem.NativeMethodInfoPtr_GetRenderPassCount_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRDisplaySubsystem>.NativeClassPtr, 100663346);
			XRDisplaySubsystem.NativeMethodInfoPtr_GetRenderPass_Public_Void_Int32_byref_XRRenderPass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRDisplaySubsystem>.NativeClassPtr, 100663347);
			XRDisplaySubsystem.NativeMethodInfoPtr_Internal_TryGetRenderPass_Private_Boolean_Int32_byref_XRRenderPass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRDisplaySubsystem>.NativeClassPtr, 100663348);
			XRDisplaySubsystem.NativeMethodInfoPtr_EndRecordingIfLateLatched_Public_Void_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRDisplaySubsystem>.NativeClassPtr, 100663349);
			XRDisplaySubsystem.NativeMethodInfoPtr_Internal_TryEndRecordingIfLateLatched_Private_Boolean_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRDisplaySubsystem>.NativeClassPtr, 100663350);
			XRDisplaySubsystem.NativeMethodInfoPtr_BeginRecordingIfLateLatched_Public_Void_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRDisplaySubsystem>.NativeClassPtr, 100663351);
			XRDisplaySubsystem.NativeMethodInfoPtr_Internal_TryBeginRecordingIfLateLatched_Private_Boolean_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRDisplaySubsystem>.NativeClassPtr, 100663352);
			XRDisplaySubsystem.NativeMethodInfoPtr_GetCullingParameters_Public_Void_Camera_Int32_byref_ScriptableCullingParameters_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRDisplaySubsystem>.NativeClassPtr, 100663353);
			XRDisplaySubsystem.NativeMethodInfoPtr_Internal_TryGetCullingParams_Private_Boolean_Camera_Int32_byref_ScriptableCullingParameters_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRDisplaySubsystem>.NativeClassPtr, 100663354);
			XRDisplaySubsystem.NativeMethodInfoPtr_GetPreferredMirrorBlitMode_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRDisplaySubsystem>.NativeClassPtr, 100663355);
			XRDisplaySubsystem.NativeMethodInfoPtr_GetMirrorViewBlitDesc_Public_Boolean_RenderTexture_byref_XRMirrorViewBlitDesc_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRDisplaySubsystem>.NativeClassPtr, 100663356);
			XRDisplaySubsystem.NativeMethodInfoPtr_AddGraphicsThreadMirrorViewBlit_Public_Boolean_CommandBuffer_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRDisplaySubsystem>.NativeClassPtr, 100663357);
			XRDisplaySubsystem.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRDisplaySubsystem>.NativeClassPtr, 100663358);
			XRDisplaySubsystem.get_displayOpaqueDelegateField = IL2CPP.ResolveICall<XRDisplaySubsystem.get_displayOpaqueDelegate>("UnityEngine.XR.XRDisplaySubsystem::get_displayOpaque");
			XRDisplaySubsystem.get_contentProtectionEnabledDelegateField = IL2CPP.ResolveICall<XRDisplaySubsystem.get_contentProtectionEnabledDelegate>("UnityEngine.XR.XRDisplaySubsystem::get_contentProtectionEnabled");
			XRDisplaySubsystem.set_contentProtectionEnabledDelegateField = IL2CPP.ResolveICall<XRDisplaySubsystem.set_contentProtectionEnabledDelegate>("UnityEngine.XR.XRDisplaySubsystem::set_contentProtectionEnabled");
			XRDisplaySubsystem.get_scaleOfAllViewportsDelegateField = IL2CPP.ResolveICall<XRDisplaySubsystem.get_scaleOfAllViewportsDelegate>("UnityEngine.XR.XRDisplaySubsystem::get_scaleOfAllViewports");
			XRDisplaySubsystem.set_scaleOfAllViewportsDelegateField = IL2CPP.ResolveICall<XRDisplaySubsystem.set_scaleOfAllViewportsDelegate>("UnityEngine.XR.XRDisplaySubsystem::set_scaleOfAllViewports");
			XRDisplaySubsystem.get_scaleOfAllRenderTargetsDelegateField = IL2CPP.ResolveICall<XRDisplaySubsystem.get_scaleOfAllRenderTargetsDelegate>("UnityEngine.XR.XRDisplaySubsystem::get_scaleOfAllRenderTargets");
			XRDisplaySubsystem.get_zNearDelegateField = IL2CPP.ResolveICall<XRDisplaySubsystem.get_zNearDelegate>("UnityEngine.XR.XRDisplaySubsystem::get_zNear");
			XRDisplaySubsystem.get_zFarDelegateField = IL2CPP.ResolveICall<XRDisplaySubsystem.get_zFarDelegate>("UnityEngine.XR.XRDisplaySubsystem::get_zFar");
			XRDisplaySubsystem.get_sRGBDelegateField = IL2CPP.ResolveICall<XRDisplaySubsystem.get_sRGBDelegate>("UnityEngine.XR.XRDisplaySubsystem::get_sRGB");
			XRDisplaySubsystem.get_occlusionMaskScaleDelegateField = IL2CPP.ResolveICall<XRDisplaySubsystem.get_occlusionMaskScaleDelegate>("UnityEngine.XR.XRDisplaySubsystem::get_occlusionMaskScale");
			XRDisplaySubsystem.set_occlusionMaskScaleDelegateField = IL2CPP.ResolveICall<XRDisplaySubsystem.set_occlusionMaskScaleDelegate>("UnityEngine.XR.XRDisplaySubsystem::set_occlusionMaskScale");
			XRDisplaySubsystem.MarkTransformLateLatchedDelegateField = IL2CPP.ResolveICall<XRDisplaySubsystem.MarkTransformLateLatchedDelegate>("UnityEngine.XR.XRDisplaySubsystem::MarkTransformLateLatched");
			XRDisplaySubsystem.get_textureLayoutDelegateField = IL2CPP.ResolveICall<XRDisplaySubsystem.get_textureLayoutDelegate>("UnityEngine.XR.XRDisplaySubsystem::get_textureLayout");
			XRDisplaySubsystem.get_supportedTextureLayoutsDelegateField = IL2CPP.ResolveICall<XRDisplaySubsystem.get_supportedTextureLayoutsDelegate>("UnityEngine.XR.XRDisplaySubsystem::get_supportedTextureLayouts");
			XRDisplaySubsystem.get_reprojectionModeDelegateField = IL2CPP.ResolveICall<XRDisplaySubsystem.get_reprojectionModeDelegate>("UnityEngine.XR.XRDisplaySubsystem::get_reprojectionMode");
			XRDisplaySubsystem.set_reprojectionModeDelegateField = IL2CPP.ResolveICall<XRDisplaySubsystem.set_reprojectionModeDelegate>("UnityEngine.XR.XRDisplaySubsystem::set_reprojectionMode");
			XRDisplaySubsystem.get_disableLegacyRendererDelegateField = IL2CPP.ResolveICall<XRDisplaySubsystem.get_disableLegacyRendererDelegate>("UnityEngine.XR.XRDisplaySubsystem::get_disableLegacyRenderer");
			XRDisplaySubsystem.TryGetAppGPUTimeLastFrameDelegateField = IL2CPP.ResolveICall<XRDisplaySubsystem.TryGetAppGPUTimeLastFrameDelegate>("UnityEngine.XR.XRDisplaySubsystem::TryGetAppGPUTimeLastFrame");
			XRDisplaySubsystem.TryGetCompositorGPUTimeLastFrameDelegateField = IL2CPP.ResolveICall<XRDisplaySubsystem.TryGetCompositorGPUTimeLastFrameDelegate>("UnityEngine.XR.XRDisplaySubsystem::TryGetCompositorGPUTimeLastFrame");
			XRDisplaySubsystem.TryGetDroppedFrameCountDelegateField = IL2CPP.ResolveICall<XRDisplaySubsystem.TryGetDroppedFrameCountDelegate>("UnityEngine.XR.XRDisplaySubsystem::TryGetDroppedFrameCount");
			XRDisplaySubsystem.TryGetFramePresentCountDelegateField = IL2CPP.ResolveICall<XRDisplaySubsystem.TryGetFramePresentCountDelegate>("UnityEngine.XR.XRDisplaySubsystem::TryGetFramePresentCount");
			XRDisplaySubsystem.TryGetDisplayRefreshRateDelegateField = IL2CPP.ResolveICall<XRDisplaySubsystem.TryGetDisplayRefreshRateDelegate>("UnityEngine.XR.XRDisplaySubsystem::TryGetDisplayRefreshRate");
			XRDisplaySubsystem.TryGetMotionToPhotonDelegateField = IL2CPP.ResolveICall<XRDisplaySubsystem.TryGetMotionToPhotonDelegate>("UnityEngine.XR.XRDisplaySubsystem::TryGetMotionToPhoton");
			XRDisplaySubsystem.GetRenderTextureForRenderPassDelegateField = IL2CPP.ResolveICall<XRDisplaySubsystem.GetRenderTextureForRenderPassDelegate>("UnityEngine.XR.XRDisplaySubsystem::GetRenderTextureForRenderPass");
			XRDisplaySubsystem.GetSharedDepthTextureForRenderPassDelegateField = IL2CPP.ResolveICall<XRDisplaySubsystem.GetSharedDepthTextureForRenderPassDelegate>("UnityEngine.XR.XRDisplaySubsystem::GetSharedDepthTextureForRenderPass");
			XRDisplaySubsystem.SetPreferredMirrorBlitModeDelegateField = IL2CPP.ResolveICall<XRDisplaySubsystem.SetPreferredMirrorBlitModeDelegate>("UnityEngine.XR.XRDisplaySubsystem::SetPreferredMirrorBlitMode");
			XRDisplaySubsystem.SetFocusPlane_InjectedDelegateField = IL2CPP.ResolveICall<XRDisplaySubsystem.SetFocusPlane_InjectedDelegate>("UnityEngine.XR.XRDisplaySubsystem::SetFocusPlane_Injected");
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00005211 File Offset: 0x00003411
		public XRDisplaySubsystem(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600013A RID: 314 RVA: 0x0000521C File Offset: 0x0000341C
		// (set) Token: 0x0600013B RID: 315 RVA: 0x00005250 File Offset: 0x00003450
		public unsafe Action<bool> displayFocusChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRDisplaySubsystem.NativeFieldInfoPtr_displayFocusChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRDisplaySubsystem.NativeFieldInfoPtr_displayFocusChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00002541 File Offset: 0x00000741
		public void add_displayFocusChanged(Action<bool> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600013D RID: 317 RVA: 0x00002541 File Offset: 0x00000741
		public void remove_displayFocusChanged(Action<bool> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600013E RID: 318 RVA: 0x00005278 File Offset: 0x00003478
		// (set) Token: 0x0600013F RID: 319 RVA: 0x00005298 File Offset: 0x00003498
		public bool singlePassRenderingDisabled
		{
			get
			{
				return (this.textureLayout & XRDisplaySubsystem.TextureLayout.Texture2DArray) == (XRDisplaySubsystem.TextureLayout)0;
			}
			set
			{
				if (value)
				{
					this.textureLayout = XRDisplaySubsystem.TextureLayout.SeparateTexture2Ds;
				}
				else
				{
					bool flag = (this.supportedTextureLayouts & XRDisplaySubsystem.TextureLayout.Texture2DArray) > (XRDisplaySubsystem.TextureLayout)0;
					if (flag)
					{
						this.textureLayout = XRDisplaySubsystem.TextureLayout.Texture2DArray;
					}
				}
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000140 RID: 320 RVA: 0x000052D0 File Offset: 0x000034D0
		public bool displayOpaque
		{
			get
			{
				return XRDisplaySubsystem.get_displayOpaqueDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000141 RID: 321 RVA: 0x000052E2 File Offset: 0x000034E2
		// (set) Token: 0x06000142 RID: 322 RVA: 0x000052F4 File Offset: 0x000034F4
		public bool contentProtectionEnabled
		{
			get
			{
				return XRDisplaySubsystem.get_contentProtectionEnabledDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				XRDisplaySubsystem.set_contentProtectionEnabledDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000143 RID: 323 RVA: 0x0000530A File Offset: 0x0000350A
		// (set) Token: 0x06000144 RID: 324 RVA: 0x0000531C File Offset: 0x0000351C
		public float scaleOfAllViewports
		{
			get
			{
				return XRDisplaySubsystem.get_scaleOfAllViewportsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				XRDisplaySubsystem.set_scaleOfAllViewportsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000149 RID: 329 RVA: 0x0000537A File Offset: 0x0000357A
		// (set) Token: 0x0600014A RID: 330 RVA: 0x0000538C File Offset: 0x0000358C
		public float occlusionMaskScale
		{
			get
			{
				return XRDisplaySubsystem.get_occlusionMaskScaleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				XRDisplaySubsystem.set_occlusionMaskScaleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x0600014B RID: 331 RVA: 0x000053A2 File Offset: 0x000035A2
		public void MarkTransformLateLatched(Transform transform, XRDisplaySubsystem.LateLatchNode nodeType)
		{
			XRDisplaySubsystem.MarkTransformLateLatchedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(transform), nodeType);
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600014D RID: 333 RVA: 0x000053D3 File Offset: 0x000035D3
		public XRDisplaySubsystem.TextureLayout supportedTextureLayouts
		{
			get
			{
				return XRDisplaySubsystem.get_supportedTextureLayoutsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600014E RID: 334 RVA: 0x000053E5 File Offset: 0x000035E5
		// (set) Token: 0x0600014F RID: 335 RVA: 0x000053F7 File Offset: 0x000035F7
		public XRDisplaySubsystem.ReprojectionMode reprojectionMode
		{
			get
			{
				return XRDisplaySubsystem.get_reprojectionModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				XRDisplaySubsystem.set_reprojectionModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x06000150 RID: 336 RVA: 0x0000540D File Offset: 0x0000360D
		public void SetFocusPlane(Vector3 point, Vector3 normal, Vector3 velocity)
		{
			this.SetFocusPlane_Injected(ref point, ref normal, ref velocity);
		}

		// Token: 0x06000152 RID: 338 RVA: 0x0000542D File Offset: 0x0000362D
		public bool TryGetAppGPUTimeLastFrame(out float gpuTimeLastFrame)
		{
			return XRDisplaySubsystem.TryGetAppGPUTimeLastFrameDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out gpuTimeLastFrame);
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00005443 File Offset: 0x00003643
		public bool TryGetCompositorGPUTimeLastFrame(out float gpuTimeLastFrameCompositor)
		{
			return XRDisplaySubsystem.TryGetCompositorGPUTimeLastFrameDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out gpuTimeLastFrameCompositor);
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00005459 File Offset: 0x00003659
		public bool TryGetDroppedFrameCount(out int droppedFrameCount)
		{
			return XRDisplaySubsystem.TryGetDroppedFrameCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out droppedFrameCount);
		}

		// Token: 0x06000155 RID: 341 RVA: 0x0000546F File Offset: 0x0000366F
		public bool TryGetFramePresentCount(out int framePresentCount)
		{
			return XRDisplaySubsystem.TryGetFramePresentCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out framePresentCount);
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00005485 File Offset: 0x00003685
		public bool TryGetDisplayRefreshRate(out float displayRefreshRate)
		{
			return XRDisplaySubsystem.TryGetDisplayRefreshRateDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out displayRefreshRate);
		}

		// Token: 0x06000157 RID: 343 RVA: 0x0000549B File Offset: 0x0000369B
		public bool TryGetMotionToPhoton(out float motionToPhoton)
		{
			return XRDisplaySubsystem.TryGetMotionToPhotonDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out motionToPhoton);
		}

		// Token: 0x06000158 RID: 344 RVA: 0x000054B4 File Offset: 0x000036B4
		public RenderTexture GetRenderTextureForRenderPass(int renderPass)
		{
			IntPtr intPtr = XRDisplaySubsystem.GetRenderTextureForRenderPassDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), renderPass);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
		}

		// Token: 0x06000159 RID: 345 RVA: 0x000054F0 File Offset: 0x000036F0
		public RenderTexture GetSharedDepthTextureForRenderPass(int renderPass)
		{
			IntPtr intPtr = XRDisplaySubsystem.GetSharedDepthTextureForRenderPassDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), renderPass);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00005529 File Offset: 0x00003729
		public void SetPreferredMirrorBlitMode(int blitMode)
		{
			XRDisplaySubsystem.SetPreferredMirrorBlitModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), blitMode);
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00005540 File Offset: 0x00003740
		public bool GetMirrorViewBlitDesc(RenderTexture mirrorRt, out XRDisplaySubsystem.XRMirrorViewBlitDesc outDesc)
		{
			return this.GetMirrorViewBlitDesc(mirrorRt, out outDesc, -1);
		}

		// Token: 0x0600015C RID: 348 RVA: 0x0000555C File Offset: 0x0000375C
		public bool AddGraphicsThreadMirrorViewBlit(CommandBuffer cmd, bool allowGraphicsStateInvalidate)
		{
			return this.AddGraphicsThreadMirrorViewBlit(cmd, allowGraphicsStateInvalidate, -1);
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00005577 File Offset: 0x00003777
		public void SetFocusPlane_Injected(ref Vector3 point, ref Vector3 normal, ref Vector3 velocity)
		{
			XRDisplaySubsystem.SetFocusPlane_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref point, ref normal, ref velocity);
		}

		// Token: 0x040000A8 RID: 168
		private static readonly IntPtr NativeFieldInfoPtr_displayFocusChanged;

		// Token: 0x040000A9 RID: 169
		private static readonly IntPtr NativeMethodInfoPtr_InvokeDisplayFocusChanged_Private_Void_Boolean_0;

		// Token: 0x040000AA RID: 170
		private static readonly IntPtr NativeMethodInfoPtr_set_scaleOfAllRenderTargets_Public_set_Void_Single_0;

		// Token: 0x040000AB RID: 171
		private static readonly IntPtr NativeMethodInfoPtr_set_zNear_Public_set_Void_Single_0;

		// Token: 0x040000AC RID: 172
		private static readonly IntPtr NativeMethodInfoPtr_set_zFar_Public_set_Void_Single_0;

		// Token: 0x040000AD RID: 173
		private static readonly IntPtr NativeMethodInfoPtr_set_sRGB_Public_set_Void_Boolean_0;

		// Token: 0x040000AE RID: 174
		private static readonly IntPtr NativeMethodInfoPtr_set_textureLayout_Public_set_Void_TextureLayout_0;

		// Token: 0x040000AF RID: 175
		private static readonly IntPtr NativeMethodInfoPtr_SetMSAALevel_Public_Void_Int32_0;

		// Token: 0x040000B0 RID: 176
		private static readonly IntPtr NativeMethodInfoPtr_set_disableLegacyRenderer_Public_set_Void_Boolean_0;

		// Token: 0x040000B1 RID: 177
		private static readonly IntPtr NativeMethodInfoPtr_GetRenderPassCount_Public_Int32_0;

		// Token: 0x040000B2 RID: 178
		private static readonly IntPtr NativeMethodInfoPtr_GetRenderPass_Public_Void_Int32_byref_XRRenderPass_0;

		// Token: 0x040000B3 RID: 179
		private static readonly IntPtr NativeMethodInfoPtr_Internal_TryGetRenderPass_Private_Boolean_Int32_byref_XRRenderPass_0;

		// Token: 0x040000B4 RID: 180
		private static readonly IntPtr NativeMethodInfoPtr_EndRecordingIfLateLatched_Public_Void_Camera_0;

		// Token: 0x040000B5 RID: 181
		private static readonly IntPtr NativeMethodInfoPtr_Internal_TryEndRecordingIfLateLatched_Private_Boolean_Camera_0;

		// Token: 0x040000B6 RID: 182
		private static readonly IntPtr NativeMethodInfoPtr_BeginRecordingIfLateLatched_Public_Void_Camera_0;

		// Token: 0x040000B7 RID: 183
		private static readonly IntPtr NativeMethodInfoPtr_Internal_TryBeginRecordingIfLateLatched_Private_Boolean_Camera_0;

		// Token: 0x040000B8 RID: 184
		private static readonly IntPtr NativeMethodInfoPtr_GetCullingParameters_Public_Void_Camera_Int32_byref_ScriptableCullingParameters_0;

		// Token: 0x040000B9 RID: 185
		private static readonly IntPtr NativeMethodInfoPtr_Internal_TryGetCullingParams_Private_Boolean_Camera_Int32_byref_ScriptableCullingParameters_0;

		// Token: 0x040000BA RID: 186
		private static readonly IntPtr NativeMethodInfoPtr_GetPreferredMirrorBlitMode_Public_Int32_0;

		// Token: 0x040000BB RID: 187
		private static readonly IntPtr NativeMethodInfoPtr_GetMirrorViewBlitDesc_Public_Boolean_RenderTexture_byref_XRMirrorViewBlitDesc_Int32_0;

		// Token: 0x040000BC RID: 188
		private static readonly IntPtr NativeMethodInfoPtr_AddGraphicsThreadMirrorViewBlit_Public_Boolean_CommandBuffer_Boolean_Int32_0;

		// Token: 0x040000BD RID: 189
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040000BE RID: 190
		private static readonly XRDisplaySubsystem.get_displayOpaqueDelegate get_displayOpaqueDelegateField;

		// Token: 0x040000BF RID: 191
		private static readonly XRDisplaySubsystem.get_contentProtectionEnabledDelegate get_contentProtectionEnabledDelegateField;

		// Token: 0x040000C0 RID: 192
		private static readonly XRDisplaySubsystem.set_contentProtectionEnabledDelegate set_contentProtectionEnabledDelegateField;

		// Token: 0x040000C1 RID: 193
		private static readonly XRDisplaySubsystem.get_scaleOfAllViewportsDelegate get_scaleOfAllViewportsDelegateField;

		// Token: 0x040000C2 RID: 194
		private static readonly XRDisplaySubsystem.set_scaleOfAllViewportsDelegate set_scaleOfAllViewportsDelegateField;

		// Token: 0x040000C3 RID: 195
		private static readonly XRDisplaySubsystem.get_scaleOfAllRenderTargetsDelegate get_scaleOfAllRenderTargetsDelegateField;

		// Token: 0x040000C4 RID: 196
		private static readonly XRDisplaySubsystem.get_zNearDelegate get_zNearDelegateField;

		// Token: 0x040000C5 RID: 197
		private static readonly XRDisplaySubsystem.get_zFarDelegate get_zFarDelegateField;

		// Token: 0x040000C6 RID: 198
		private static readonly XRDisplaySubsystem.get_sRGBDelegate get_sRGBDelegateField;

		// Token: 0x040000C7 RID: 199
		private static readonly XRDisplaySubsystem.get_occlusionMaskScaleDelegate get_occlusionMaskScaleDelegateField;

		// Token: 0x040000C8 RID: 200
		private static readonly XRDisplaySubsystem.set_occlusionMaskScaleDelegate set_occlusionMaskScaleDelegateField;

		// Token: 0x040000C9 RID: 201
		private static readonly XRDisplaySubsystem.MarkTransformLateLatchedDelegate MarkTransformLateLatchedDelegateField;

		// Token: 0x040000CA RID: 202
		private static readonly XRDisplaySubsystem.get_textureLayoutDelegate get_textureLayoutDelegateField;

		// Token: 0x040000CB RID: 203
		private static readonly XRDisplaySubsystem.get_supportedTextureLayoutsDelegate get_supportedTextureLayoutsDelegateField;

		// Token: 0x040000CC RID: 204
		private static readonly XRDisplaySubsystem.get_reprojectionModeDelegate get_reprojectionModeDelegateField;

		// Token: 0x040000CD RID: 205
		private static readonly XRDisplaySubsystem.set_reprojectionModeDelegate set_reprojectionModeDelegateField;

		// Token: 0x040000CE RID: 206
		private static readonly XRDisplaySubsystem.get_disableLegacyRendererDelegate get_disableLegacyRendererDelegateField;

		// Token: 0x040000CF RID: 207
		private static readonly XRDisplaySubsystem.TryGetAppGPUTimeLastFrameDelegate TryGetAppGPUTimeLastFrameDelegateField;

		// Token: 0x040000D0 RID: 208
		private static readonly XRDisplaySubsystem.TryGetCompositorGPUTimeLastFrameDelegate TryGetCompositorGPUTimeLastFrameDelegateField;

		// Token: 0x040000D1 RID: 209
		private static readonly XRDisplaySubsystem.TryGetDroppedFrameCountDelegate TryGetDroppedFrameCountDelegateField;

		// Token: 0x040000D2 RID: 210
		private static readonly XRDisplaySubsystem.TryGetFramePresentCountDelegate TryGetFramePresentCountDelegateField;

		// Token: 0x040000D3 RID: 211
		private static readonly XRDisplaySubsystem.TryGetDisplayRefreshRateDelegate TryGetDisplayRefreshRateDelegateField;

		// Token: 0x040000D4 RID: 212
		private static readonly XRDisplaySubsystem.TryGetMotionToPhotonDelegate TryGetMotionToPhotonDelegateField;

		// Token: 0x040000D5 RID: 213
		private static readonly XRDisplaySubsystem.GetRenderTextureForRenderPassDelegate GetRenderTextureForRenderPassDelegateField;

		// Token: 0x040000D6 RID: 214
		private static readonly XRDisplaySubsystem.GetSharedDepthTextureForRenderPassDelegate GetSharedDepthTextureForRenderPassDelegateField;

		// Token: 0x040000D7 RID: 215
		private static readonly XRDisplaySubsystem.SetPreferredMirrorBlitModeDelegate SetPreferredMirrorBlitModeDelegateField;

		// Token: 0x040000D8 RID: 216
		private static readonly XRDisplaySubsystem.SetFocusPlane_InjectedDelegate SetFocusPlane_InjectedDelegateField;

		// Token: 0x0200003C RID: 60
		[Flags]
		public enum TextureLayout
		{
			// Token: 0x040000DA RID: 218
			Texture2DArray = 1,
			// Token: 0x040000DB RID: 219
			SingleTexture2D = 2,
			// Token: 0x040000DC RID: 220
			SeparateTexture2Ds = 4
		}

		// Token: 0x0200003D RID: 61
		public sealed class XRRenderParameter : ValueType
		{
			// Token: 0x0600015E RID: 350 RVA: 0x00005598 File Offset: 0x00003798
			// Note: this type is marked as 'beforefieldinit'.
			static XRRenderParameter()
			{
				Il2CppClassPointerStore<XRDisplaySubsystem.XRRenderParameter>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XRDisplaySubsystem>.NativeClassPtr, "XRRenderParameter");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XRDisplaySubsystem.XRRenderParameter>.NativeClassPtr);
				XRDisplaySubsystem.XRRenderParameter.NativeFieldInfoPtr_view = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRDisplaySubsystem.XRRenderParameter>.NativeClassPtr, "view");
				XRDisplaySubsystem.XRRenderParameter.NativeFieldInfoPtr_projection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRDisplaySubsystem.XRRenderParameter>.NativeClassPtr, "projection");
				XRDisplaySubsystem.XRRenderParameter.NativeFieldInfoPtr_viewport = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRDisplaySubsystem.XRRenderParameter>.NativeClassPtr, "viewport");
				XRDisplaySubsystem.XRRenderParameter.NativeFieldInfoPtr_occlusionMesh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRDisplaySubsystem.XRRenderParameter>.NativeClassPtr, "occlusionMesh");
				XRDisplaySubsystem.XRRenderParameter.NativeFieldInfoPtr_textureArraySlice = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRDisplaySubsystem.XRRenderParameter>.NativeClassPtr, "textureArraySlice");
				XRDisplaySubsystem.XRRenderParameter.NativeFieldInfoPtr_previousView = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRDisplaySubsystem.XRRenderParameter>.NativeClassPtr, "previousView");
				XRDisplaySubsystem.XRRenderParameter.NativeFieldInfoPtr_isPreviousViewValid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRDisplaySubsystem.XRRenderParameter>.NativeClassPtr, "isPreviousViewValid");
			}

			// Token: 0x0600015F RID: 351 RVA: 0x00002C54 File Offset: 0x00000E54
			public XRRenderParameter(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000160 RID: 352 RVA: 0x0000564F File Offset: 0x0000384F
			public XRRenderParameter()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XRDisplaySubsystem.XRRenderParameter>.NativeClassPtr))
			{
			}

			// Token: 0x17000033 RID: 51
			// (get) Token: 0x06000161 RID: 353 RVA: 0x00005664 File Offset: 0x00003864
			// (set) Token: 0x06000162 RID: 354 RVA: 0x0000568C File Offset: 0x0000388C
			public unsafe Matrix4x4 view
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRDisplaySubsystem.XRRenderParameter.NativeFieldInfoPtr_view);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRDisplaySubsystem.XRRenderParameter.NativeFieldInfoPtr_view)) = value;
				}
			}

			// Token: 0x17000034 RID: 52
			// (get) Token: 0x06000163 RID: 355 RVA: 0x000056B0 File Offset: 0x000038B0
			// (set) Token: 0x06000164 RID: 356 RVA: 0x000056D8 File Offset: 0x000038D8
			public unsafe Matrix4x4 projection
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRDisplaySubsystem.XRRenderParameter.NativeFieldInfoPtr_projection);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRDisplaySubsystem.XRRenderParameter.NativeFieldInfoPtr_projection)) = value;
				}
			}

			// Token: 0x17000035 RID: 53
			// (get) Token: 0x06000165 RID: 357 RVA: 0x000056FC File Offset: 0x000038FC
			// (set) Token: 0x06000166 RID: 358 RVA: 0x00005724 File Offset: 0x00003924
			public unsafe Rect viewport
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRDisplaySubsystem.XRRenderParameter.NativeFieldInfoPtr_viewport);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRDisplaySubsystem.XRRenderParameter.NativeFieldInfoPtr_viewport)) = value;
				}
			}

			// Token: 0x17000036 RID: 54
			// (get) Token: 0x06000167 RID: 359 RVA: 0x00005748 File Offset: 0x00003948
			// (set) Token: 0x06000168 RID: 360 RVA: 0x0000577C File Offset: 0x0000397C
			public unsafe Mesh occlusionMesh
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRDisplaySubsystem.XRRenderParameter.NativeFieldInfoPtr_occlusionMesh);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRDisplaySubsystem.XRRenderParameter.NativeFieldInfoPtr_occlusionMesh), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000037 RID: 55
			// (get) Token: 0x06000169 RID: 361 RVA: 0x000057A4 File Offset: 0x000039A4
			// (set) Token: 0x0600016A RID: 362 RVA: 0x000057CC File Offset: 0x000039CC
			public unsafe int textureArraySlice
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRDisplaySubsystem.XRRenderParameter.NativeFieldInfoPtr_textureArraySlice);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRDisplaySubsystem.XRRenderParameter.NativeFieldInfoPtr_textureArraySlice)) = value;
				}
			}

			// Token: 0x17000038 RID: 56
			// (get) Token: 0x0600016B RID: 363 RVA: 0x000057F0 File Offset: 0x000039F0
			// (set) Token: 0x0600016C RID: 364 RVA: 0x00005818 File Offset: 0x00003A18
			public unsafe Matrix4x4 previousView
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRDisplaySubsystem.XRRenderParameter.NativeFieldInfoPtr_previousView);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRDisplaySubsystem.XRRenderParameter.NativeFieldInfoPtr_previousView)) = value;
				}
			}

			// Token: 0x17000039 RID: 57
			// (get) Token: 0x0600016D RID: 365 RVA: 0x0000583C File Offset: 0x00003A3C
			// (set) Token: 0x0600016E RID: 366 RVA: 0x00005864 File Offset: 0x00003A64
			public unsafe bool isPreviousViewValid
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRDisplaySubsystem.XRRenderParameter.NativeFieldInfoPtr_isPreviousViewValid);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRDisplaySubsystem.XRRenderParameter.NativeFieldInfoPtr_isPreviousViewValid)) = value;
				}
			}

			// Token: 0x040000DD RID: 221
			private static readonly IntPtr NativeFieldInfoPtr_view;

			// Token: 0x040000DE RID: 222
			private static readonly IntPtr NativeFieldInfoPtr_projection;

			// Token: 0x040000DF RID: 223
			private static readonly IntPtr NativeFieldInfoPtr_viewport;

			// Token: 0x040000E0 RID: 224
			private static readonly IntPtr NativeFieldInfoPtr_occlusionMesh;

			// Token: 0x040000E1 RID: 225
			private static readonly IntPtr NativeFieldInfoPtr_textureArraySlice;

			// Token: 0x040000E2 RID: 226
			private static readonly IntPtr NativeFieldInfoPtr_previousView;

			// Token: 0x040000E3 RID: 227
			private static readonly IntPtr NativeFieldInfoPtr_isPreviousViewValid;
		}

		// Token: 0x0200003E RID: 62
		[StructLayout(2)]
		public struct XRRenderPass
		{
			// Token: 0x0600016F RID: 367 RVA: 0x00005888 File Offset: 0x00003A88
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1172149, RefRangeEnd = 1172154, XrefRangeStart = 1172140, XrefRangeEnd = 1172149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void GetRenderParameter(Camera camera, int renderParameterIndex, out XRDisplaySubsystem.XRRenderParameter renderParameter)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref renderParameterIndex;
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(XRDisplaySubsystem.XRRenderPass.NativeMethodInfoPtr_GetRenderParameter_Public_Void_Camera_Int32_byref_XRRenderParameter_0, ref this, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				renderParameter = ((intPtr4 == 0) ? null : new XRDisplaySubsystem.XRRenderParameter(intPtr4));
			}

			// Token: 0x06000170 RID: 368 RVA: 0x00005914 File Offset: 0x00003B14
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1172156, RefRangeEnd = 1172161, XrefRangeStart = 1172154, XrefRangeEnd = 1172156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int GetRenderParameterCount()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRDisplaySubsystem.XRRenderPass.NativeMethodInfoPtr_GetRenderParameterCount_Public_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000171 RID: 369 RVA: 0x00005958 File Offset: 0x00003B58
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1172149, RefRangeEnd = 1172154, XrefRangeStart = 1172149, XrefRangeEnd = 1172154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void GetRenderParameter_Injected(ref XRDisplaySubsystem.XRRenderPass _unity_self, Camera camera, int renderParameterIndex, out XRDisplaySubsystem.XRRenderParameter renderParameter)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &_unity_self;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(camera);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref renderParameterIndex;
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(XRDisplaySubsystem.XRRenderPass.NativeMethodInfoPtr_GetRenderParameter_Injected_Private_Static_Void_byref_XRRenderPass_Camera_Int32_byref_XRRenderParameter_0, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				renderParameter = ((intPtr4 == 0) ? null : new XRDisplaySubsystem.XRRenderParameter(intPtr4));
			}

			// Token: 0x06000172 RID: 370 RVA: 0x000059F8 File Offset: 0x00003BF8
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1172156, RefRangeEnd = 1172161, XrefRangeStart = 1172156, XrefRangeEnd = 1172161, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static int GetRenderParameterCount_Injected(ref XRDisplaySubsystem.XRRenderPass _unity_self)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &_unity_self;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRDisplaySubsystem.XRRenderPass.NativeMethodInfoPtr_GetRenderParameterCount_Injected_Private_Static_Int32_byref_XRRenderPass_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000173 RID: 371 RVA: 0x00005A4C File Offset: 0x00003C4C
			// Note: this type is marked as 'beforefieldinit'.
			static XRRenderPass()
			{
				Il2CppClassPointerStore<XRDisplaySubsystem.XRRenderPass>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XRDisplaySubsystem>.NativeClassPtr, "XRRenderPass");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XRDisplaySubsystem.XRRenderPass>.NativeClassPtr);
				XRDisplaySubsystem.XRRenderPass.NativeFieldInfoPtr_displaySubsystemInstance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRDisplaySubsystem.XRRenderPass>.NativeClassPtr, "displaySubsystemInstance");
				XRDisplaySubsystem.XRRenderPass.NativeFieldInfoPtr_renderPassIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRDisplaySubsystem.XRRenderPass>.NativeClassPtr, "renderPassIndex");
				XRDisplaySubsystem.XRRenderPass.NativeFieldInfoPtr_renderTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRDisplaySubsystem.XRRenderPass>.NativeClassPtr, "renderTarget");
				XRDisplaySubsystem.XRRenderPass.NativeFieldInfoPtr_renderTargetDesc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRDisplaySubsystem.XRRenderPass>.NativeClassPtr, "renderTargetDesc");
				XRDisplaySubsystem.XRRenderPass.NativeFieldInfoPtr_hasMotionVectorPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRDisplaySubsystem.XRRenderPass>.NativeClassPtr, "hasMotionVectorPass");
				XRDisplaySubsystem.XRRenderPass.NativeFieldInfoPtr_motionVectorRenderTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRDisplaySubsystem.XRRenderPass>.NativeClassPtr, "motionVectorRenderTarget");
				XRDisplaySubsystem.XRRenderPass.NativeFieldInfoPtr_motionVectorRenderTargetDesc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRDisplaySubsystem.XRRenderPass>.NativeClassPtr, "motionVectorRenderTargetDesc");
				XRDisplaySubsystem.XRRenderPass.NativeFieldInfoPtr_shouldFillOutDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRDisplaySubsystem.XRRenderPass>.NativeClassPtr, "shouldFillOutDepth");
				XRDisplaySubsystem.XRRenderPass.NativeFieldInfoPtr_cullingPassIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRDisplaySubsystem.XRRenderPass>.NativeClassPtr, "cullingPassIndex");
				XRDisplaySubsystem.XRRenderPass.NativeMethodInfoPtr_GetRenderParameter_Public_Void_Camera_Int32_byref_XRRenderParameter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRDisplaySubsystem.XRRenderPass>.NativeClassPtr, 100663359);
				XRDisplaySubsystem.XRRenderPass.NativeMethodInfoPtr_GetRenderParameterCount_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRDisplaySubsystem.XRRenderPass>.NativeClassPtr, 100663360);
				XRDisplaySubsystem.XRRenderPass.NativeMethodInfoPtr_GetRenderParameter_Injected_Private_Static_Void_byref_XRRenderPass_Camera_Int32_byref_XRRenderParameter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRDisplaySubsystem.XRRenderPass>.NativeClassPtr, 100663361);
				XRDisplaySubsystem.XRRenderPass.NativeMethodInfoPtr_GetRenderParameterCount_Injected_Private_Static_Int32_byref_XRRenderPass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRDisplaySubsystem.XRRenderPass>.NativeClassPtr, 100663362);
			}

			// Token: 0x06000174 RID: 372 RVA: 0x00005B7B File Offset: 0x00003D7B
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<XRDisplaySubsystem.XRRenderPass>.NativeClassPtr, ref this));
			}

			// Token: 0x040000E4 RID: 228
			private static readonly IntPtr NativeFieldInfoPtr_displaySubsystemInstance;

			// Token: 0x040000E5 RID: 229
			private static readonly IntPtr NativeFieldInfoPtr_renderPassIndex;

			// Token: 0x040000E6 RID: 230
			private static readonly IntPtr NativeFieldInfoPtr_renderTarget;

			// Token: 0x040000E7 RID: 231
			private static readonly IntPtr NativeFieldInfoPtr_renderTargetDesc;

			// Token: 0x040000E8 RID: 232
			private static readonly IntPtr NativeFieldInfoPtr_hasMotionVectorPass;

			// Token: 0x040000E9 RID: 233
			private static readonly IntPtr NativeFieldInfoPtr_motionVectorRenderTarget;

			// Token: 0x040000EA RID: 234
			private static readonly IntPtr NativeFieldInfoPtr_motionVectorRenderTargetDesc;

			// Token: 0x040000EB RID: 235
			private static readonly IntPtr NativeFieldInfoPtr_shouldFillOutDepth;

			// Token: 0x040000EC RID: 236
			private static readonly IntPtr NativeFieldInfoPtr_cullingPassIndex;

			// Token: 0x040000ED RID: 237
			private static readonly IntPtr NativeMethodInfoPtr_GetRenderParameter_Public_Void_Camera_Int32_byref_XRRenderParameter_0;

			// Token: 0x040000EE RID: 238
			private static readonly IntPtr NativeMethodInfoPtr_GetRenderParameterCount_Public_Int32_0;

			// Token: 0x040000EF RID: 239
			private static readonly IntPtr NativeMethodInfoPtr_GetRenderParameter_Injected_Private_Static_Void_byref_XRRenderPass_Camera_Int32_byref_XRRenderParameter_0;

			// Token: 0x040000F0 RID: 240
			private static readonly IntPtr NativeMethodInfoPtr_GetRenderParameterCount_Injected_Private_Static_Int32_byref_XRRenderPass_0;

			// Token: 0x040000F1 RID: 241
			[FieldOffset(0)]
			public IntPtr displaySubsystemInstance;

			// Token: 0x040000F2 RID: 242
			[FieldOffset(8)]
			public int renderPassIndex;

			// Token: 0x040000F3 RID: 243
			[FieldOffset(16)]
			public RenderTargetIdentifier renderTarget;

			// Token: 0x040000F4 RID: 244
			[FieldOffset(56)]
			public RenderTextureDescriptor renderTargetDesc;

			// Token: 0x040000F5 RID: 245
			[FieldOffset(108)]
			[MarshalAs(4)]
			public bool hasMotionVectorPass;

			// Token: 0x040000F6 RID: 246
			[FieldOffset(112)]
			public RenderTargetIdentifier motionVectorRenderTarget;

			// Token: 0x040000F7 RID: 247
			[FieldOffset(152)]
			public RenderTextureDescriptor motionVectorRenderTargetDesc;

			// Token: 0x040000F8 RID: 248
			[FieldOffset(204)]
			[MarshalAs(4)]
			public bool shouldFillOutDepth;

			// Token: 0x040000F9 RID: 249
			[FieldOffset(208)]
			public int cullingPassIndex;
		}

		// Token: 0x0200003F RID: 63
		public sealed class XRBlitParams : ValueType
		{
			// Token: 0x06000175 RID: 373 RVA: 0x00005B90 File Offset: 0x00003D90
			// Note: this type is marked as 'beforefieldinit'.
			static XRBlitParams()
			{
				Il2CppClassPointerStore<XRDisplaySubsystem.XRBlitParams>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XRDisplaySubsystem>.NativeClassPtr, "XRBlitParams");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XRDisplaySubsystem.XRBlitParams>.NativeClassPtr);
				XRDisplaySubsystem.XRBlitParams.NativeFieldInfoPtr_srcTex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRDisplaySubsystem.XRBlitParams>.NativeClassPtr, "srcTex");
				XRDisplaySubsystem.XRBlitParams.NativeFieldInfoPtr_srcTexArraySlice = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRDisplaySubsystem.XRBlitParams>.NativeClassPtr, "srcTexArraySlice");
				XRDisplaySubsystem.XRBlitParams.NativeFieldInfoPtr_srcRect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRDisplaySubsystem.XRBlitParams>.NativeClassPtr, "srcRect");
				XRDisplaySubsystem.XRBlitParams.NativeFieldInfoPtr_destRect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRDisplaySubsystem.XRBlitParams>.NativeClassPtr, "destRect");
			}

			// Token: 0x06000176 RID: 374 RVA: 0x00002C54 File Offset: 0x00000E54
			public XRBlitParams(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000177 RID: 375 RVA: 0x00005C0B File Offset: 0x00003E0B
			public XRBlitParams()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XRDisplaySubsystem.XRBlitParams>.NativeClassPtr))
			{
			}

			// Token: 0x1700003A RID: 58
			// (get) Token: 0x06000178 RID: 376 RVA: 0x00005C20 File Offset: 0x00003E20
			// (set) Token: 0x06000179 RID: 377 RVA: 0x00005C54 File Offset: 0x00003E54
			public unsafe RenderTexture srcTex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRDisplaySubsystem.XRBlitParams.NativeFieldInfoPtr_srcTex);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRDisplaySubsystem.XRBlitParams.NativeFieldInfoPtr_srcTex), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700003B RID: 59
			// (get) Token: 0x0600017A RID: 378 RVA: 0x00005C7C File Offset: 0x00003E7C
			// (set) Token: 0x0600017B RID: 379 RVA: 0x00005CA4 File Offset: 0x00003EA4
			public unsafe int srcTexArraySlice
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRDisplaySubsystem.XRBlitParams.NativeFieldInfoPtr_srcTexArraySlice);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRDisplaySubsystem.XRBlitParams.NativeFieldInfoPtr_srcTexArraySlice)) = value;
				}
			}

			// Token: 0x1700003C RID: 60
			// (get) Token: 0x0600017C RID: 380 RVA: 0x00005CC8 File Offset: 0x00003EC8
			// (set) Token: 0x0600017D RID: 381 RVA: 0x00005CF0 File Offset: 0x00003EF0
			public unsafe Rect srcRect
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRDisplaySubsystem.XRBlitParams.NativeFieldInfoPtr_srcRect);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRDisplaySubsystem.XRBlitParams.NativeFieldInfoPtr_srcRect)) = value;
				}
			}

			// Token: 0x1700003D RID: 61
			// (get) Token: 0x0600017E RID: 382 RVA: 0x00005D14 File Offset: 0x00003F14
			// (set) Token: 0x0600017F RID: 383 RVA: 0x00005D3C File Offset: 0x00003F3C
			public unsafe Rect destRect
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRDisplaySubsystem.XRBlitParams.NativeFieldInfoPtr_destRect);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRDisplaySubsystem.XRBlitParams.NativeFieldInfoPtr_destRect)) = value;
				}
			}

			// Token: 0x040000FA RID: 250
			private static readonly IntPtr NativeFieldInfoPtr_srcTex;

			// Token: 0x040000FB RID: 251
			private static readonly IntPtr NativeFieldInfoPtr_srcTexArraySlice;

			// Token: 0x040000FC RID: 252
			private static readonly IntPtr NativeFieldInfoPtr_srcRect;

			// Token: 0x040000FD RID: 253
			private static readonly IntPtr NativeFieldInfoPtr_destRect;
		}

		// Token: 0x02000040 RID: 64
		[StructLayout(2)]
		public struct XRMirrorViewBlitDesc
		{
			// Token: 0x06000180 RID: 384 RVA: 0x00005D60 File Offset: 0x00003F60
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1172163, RefRangeEnd = 1172164, XrefRangeStart = 1172161, XrefRangeEnd = 1172163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void GetBlitParameter(int blitParameterIndex, out XRDisplaySubsystem.XRBlitParams blitParameter)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref blitParameterIndex;
				}
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(XRDisplaySubsystem.XRMirrorViewBlitDesc.NativeMethodInfoPtr_GetBlitParameter_Public_Void_Int32_byref_XRBlitParams_0, ref this, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				blitParameter = ((intPtr4 == 0) ? null : new XRDisplaySubsystem.XRBlitParams(intPtr4));
			}

			// Token: 0x06000181 RID: 385 RVA: 0x00005DD4 File Offset: 0x00003FD4
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1172163, RefRangeEnd = 1172164, XrefRangeStart = 1172163, XrefRangeEnd = 1172164, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void GetBlitParameter_Injected(ref XRDisplaySubsystem.XRMirrorViewBlitDesc _unity_self, int blitParameterIndex, out XRDisplaySubsystem.XRBlitParams blitParameter)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &_unity_self;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref blitParameterIndex;
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(XRDisplaySubsystem.XRMirrorViewBlitDesc.NativeMethodInfoPtr_GetBlitParameter_Injected_Private_Static_Void_byref_XRMirrorViewBlitDesc_Int32_byref_XRBlitParams_0, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				blitParameter = ((intPtr4 == 0) ? null : new XRDisplaySubsystem.XRBlitParams(intPtr4));
			}

			// Token: 0x06000182 RID: 386 RVA: 0x00005E5C File Offset: 0x0000405C
			// Note: this type is marked as 'beforefieldinit'.
			static XRMirrorViewBlitDesc()
			{
				Il2CppClassPointerStore<XRDisplaySubsystem.XRMirrorViewBlitDesc>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XRDisplaySubsystem>.NativeClassPtr, "XRMirrorViewBlitDesc");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XRDisplaySubsystem.XRMirrorViewBlitDesc>.NativeClassPtr);
				XRDisplaySubsystem.XRMirrorViewBlitDesc.NativeFieldInfoPtr_displaySubsystemInstance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRDisplaySubsystem.XRMirrorViewBlitDesc>.NativeClassPtr, "displaySubsystemInstance");
				XRDisplaySubsystem.XRMirrorViewBlitDesc.NativeFieldInfoPtr_nativeBlitAvailable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRDisplaySubsystem.XRMirrorViewBlitDesc>.NativeClassPtr, "nativeBlitAvailable");
				XRDisplaySubsystem.XRMirrorViewBlitDesc.NativeFieldInfoPtr_nativeBlitInvalidStates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRDisplaySubsystem.XRMirrorViewBlitDesc>.NativeClassPtr, "nativeBlitInvalidStates");
				XRDisplaySubsystem.XRMirrorViewBlitDesc.NativeFieldInfoPtr_blitParamsCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRDisplaySubsystem.XRMirrorViewBlitDesc>.NativeClassPtr, "blitParamsCount");
				XRDisplaySubsystem.XRMirrorViewBlitDesc.NativeMethodInfoPtr_GetBlitParameter_Public_Void_Int32_byref_XRBlitParams_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRDisplaySubsystem.XRMirrorViewBlitDesc>.NativeClassPtr, 100663363);
				XRDisplaySubsystem.XRMirrorViewBlitDesc.NativeMethodInfoPtr_GetBlitParameter_Injected_Private_Static_Void_byref_XRMirrorViewBlitDesc_Int32_byref_XRBlitParams_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRDisplaySubsystem.XRMirrorViewBlitDesc>.NativeClassPtr, 100663364);
			}

			// Token: 0x06000183 RID: 387 RVA: 0x00005EFF File Offset: 0x000040FF
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<XRDisplaySubsystem.XRMirrorViewBlitDesc>.NativeClassPtr, ref this));
			}

			// Token: 0x040000FE RID: 254
			private static readonly IntPtr NativeFieldInfoPtr_displaySubsystemInstance;

			// Token: 0x040000FF RID: 255
			private static readonly IntPtr NativeFieldInfoPtr_nativeBlitAvailable;

			// Token: 0x04000100 RID: 256
			private static readonly IntPtr NativeFieldInfoPtr_nativeBlitInvalidStates;

			// Token: 0x04000101 RID: 257
			private static readonly IntPtr NativeFieldInfoPtr_blitParamsCount;

			// Token: 0x04000102 RID: 258
			private static readonly IntPtr NativeMethodInfoPtr_GetBlitParameter_Public_Void_Int32_byref_XRBlitParams_0;

			// Token: 0x04000103 RID: 259
			private static readonly IntPtr NativeMethodInfoPtr_GetBlitParameter_Injected_Private_Static_Void_byref_XRMirrorViewBlitDesc_Int32_byref_XRBlitParams_0;

			// Token: 0x04000104 RID: 260
			[FieldOffset(0)]
			public IntPtr displaySubsystemInstance;

			// Token: 0x04000105 RID: 261
			[FieldOffset(8)]
			[MarshalAs(4)]
			public bool nativeBlitAvailable;

			// Token: 0x04000106 RID: 262
			[FieldOffset(9)]
			[MarshalAs(4)]
			public bool nativeBlitInvalidStates;

			// Token: 0x04000107 RID: 263
			[FieldOffset(12)]
			public int blitParamsCount;
		}

		// Token: 0x02000041 RID: 65
		public enum LateLatchNode
		{
			// Token: 0x04000109 RID: 265
			Head,
			// Token: 0x0400010A RID: 266
			LeftHand,
			// Token: 0x0400010B RID: 267
			RightHand
		}

		// Token: 0x02000042 RID: 66
		public enum ReprojectionMode
		{
			// Token: 0x0400010D RID: 269
			Unspecified,
			// Token: 0x0400010E RID: 270
			PositionAndOrientation,
			// Token: 0x0400010F RID: 271
			OrientationOnly,
			// Token: 0x04000110 RID: 272
			None
		}

		// Token: 0x02000043 RID: 67
		// (Invoke) Token: 0x06000185 RID: 389
		private delegate bool get_displayOpaqueDelegate(IntPtr @this);

		// Token: 0x02000044 RID: 68
		// (Invoke) Token: 0x06000187 RID: 391
		private delegate bool get_contentProtectionEnabledDelegate(IntPtr @this);

		// Token: 0x02000045 RID: 69
		// (Invoke) Token: 0x06000189 RID: 393
		private delegate void set_contentProtectionEnabledDelegate(IntPtr @this, bool value);

		// Token: 0x02000046 RID: 70
		// (Invoke) Token: 0x0600018B RID: 395
		private delegate float get_scaleOfAllViewportsDelegate(IntPtr @this);

		// Token: 0x02000047 RID: 71
		// (Invoke) Token: 0x0600018D RID: 397
		private delegate void set_scaleOfAllViewportsDelegate(IntPtr @this, float value);

		// Token: 0x02000048 RID: 72
		// (Invoke) Token: 0x0600018F RID: 399
		private delegate float get_scaleOfAllRenderTargetsDelegate(IntPtr @this);

		// Token: 0x02000049 RID: 73
		// (Invoke) Token: 0x06000191 RID: 401
		private delegate float get_zNearDelegate(IntPtr @this);

		// Token: 0x0200004A RID: 74
		// (Invoke) Token: 0x06000193 RID: 403
		private delegate float get_zFarDelegate(IntPtr @this);

		// Token: 0x0200004B RID: 75
		// (Invoke) Token: 0x06000195 RID: 405
		private delegate bool get_sRGBDelegate(IntPtr @this);

		// Token: 0x0200004C RID: 76
		// (Invoke) Token: 0x06000197 RID: 407
		private delegate float get_occlusionMaskScaleDelegate(IntPtr @this);

		// Token: 0x0200004D RID: 77
		// (Invoke) Token: 0x06000199 RID: 409
		private delegate void set_occlusionMaskScaleDelegate(IntPtr @this, float value);

		// Token: 0x0200004E RID: 78
		// (Invoke) Token: 0x0600019B RID: 411
		private delegate void MarkTransformLateLatchedDelegate(IntPtr @this, IntPtr transform, XRDisplaySubsystem.LateLatchNode nodeType);

		// Token: 0x0200004F RID: 79
		// (Invoke) Token: 0x0600019D RID: 413
		private delegate XRDisplaySubsystem.TextureLayout get_textureLayoutDelegate(IntPtr @this);

		// Token: 0x02000050 RID: 80
		// (Invoke) Token: 0x0600019F RID: 415
		private delegate XRDisplaySubsystem.TextureLayout get_supportedTextureLayoutsDelegate(IntPtr @this);

		// Token: 0x02000051 RID: 81
		// (Invoke) Token: 0x060001A1 RID: 417
		private delegate XRDisplaySubsystem.ReprojectionMode get_reprojectionModeDelegate(IntPtr @this);

		// Token: 0x02000052 RID: 82
		// (Invoke) Token: 0x060001A3 RID: 419
		private delegate void set_reprojectionModeDelegate(IntPtr @this, XRDisplaySubsystem.ReprojectionMode value);

		// Token: 0x02000053 RID: 83
		// (Invoke) Token: 0x060001A5 RID: 421
		private delegate bool get_disableLegacyRendererDelegate(IntPtr @this);

		// Token: 0x02000054 RID: 84
		// (Invoke) Token: 0x060001A7 RID: 423
		private delegate bool TryGetAppGPUTimeLastFrameDelegate(IntPtr @this, [Out] IntPtr gpuTimeLastFrame);

		// Token: 0x02000055 RID: 85
		// (Invoke) Token: 0x060001A9 RID: 425
		private delegate bool TryGetCompositorGPUTimeLastFrameDelegate(IntPtr @this, [Out] IntPtr gpuTimeLastFrameCompositor);

		// Token: 0x02000056 RID: 86
		// (Invoke) Token: 0x060001AB RID: 427
		private delegate bool TryGetDroppedFrameCountDelegate(IntPtr @this, [Out] IntPtr droppedFrameCount);

		// Token: 0x02000057 RID: 87
		// (Invoke) Token: 0x060001AD RID: 429
		private delegate bool TryGetFramePresentCountDelegate(IntPtr @this, [Out] IntPtr framePresentCount);

		// Token: 0x02000058 RID: 88
		// (Invoke) Token: 0x060001AF RID: 431
		private delegate bool TryGetDisplayRefreshRateDelegate(IntPtr @this, [Out] IntPtr displayRefreshRate);

		// Token: 0x02000059 RID: 89
		// (Invoke) Token: 0x060001B1 RID: 433
		private delegate bool TryGetMotionToPhotonDelegate(IntPtr @this, [Out] IntPtr motionToPhoton);

		// Token: 0x0200005A RID: 90
		// (Invoke) Token: 0x060001B3 RID: 435
		private delegate IntPtr GetRenderTextureForRenderPassDelegate(IntPtr @this, int renderPass);

		// Token: 0x0200005B RID: 91
		// (Invoke) Token: 0x060001B5 RID: 437
		private delegate IntPtr GetSharedDepthTextureForRenderPassDelegate(IntPtr @this, int renderPass);

		// Token: 0x0200005C RID: 92
		// (Invoke) Token: 0x060001B7 RID: 439
		private delegate void SetPreferredMirrorBlitModeDelegate(IntPtr @this, int blitMode);

		// Token: 0x0200005D RID: 93
		// (Invoke) Token: 0x060001B9 RID: 441
		private delegate void SetFocusPlane_InjectedDelegate(IntPtr @this, IntPtr point, IntPtr normal, IntPtr velocity);
	}
}
