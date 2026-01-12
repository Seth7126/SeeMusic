using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x020000A6 RID: 166
	public class DebugHandler : Object
	{
		// Token: 0x17000372 RID: 882
		// (get) Token: 0x06000984 RID: 2436 RVA: 0x0002CEE0 File Offset: 0x0002B0E0
		public unsafe DebugDisplaySettingsLighting LightingSettings
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugHandler.NativeMethodInfoPtr_get_LightingSettings_Private_get_DebugDisplaySettingsLighting_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettingsLighting>(intPtr3) : null;
			}
		}

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x06000985 RID: 2437 RVA: 0x0002CF38 File Offset: 0x0002B138
		public unsafe DebugDisplaySettingsMaterial MaterialSettings
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugHandler.NativeMethodInfoPtr_get_MaterialSettings_Private_get_DebugDisplaySettingsMaterial_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettingsMaterial>(intPtr3) : null;
			}
		}

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x06000986 RID: 2438 RVA: 0x0002CF90 File Offset: 0x0002B190
		public unsafe DebugDisplaySettingsRendering RenderingSettings
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugHandler.NativeMethodInfoPtr_get_RenderingSettings_Private_get_DebugDisplaySettingsRendering_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettingsRendering>(intPtr3) : null;
			}
		}

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x06000987 RID: 2439 RVA: 0x0002CFE8 File Offset: 0x0002B1E8
		public unsafe virtual bool AreAnySettingsActive
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 728828, RefRangeEnd = 728829, XrefRangeStart = 728826, XrefRangeEnd = 728828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugHandler.NativeMethodInfoPtr_get_AreAnySettingsActive_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x06000988 RID: 2440 RVA: 0x0002D038 File Offset: 0x0002B238
		public unsafe virtual bool IsPostProcessingAllowed
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 728831, RefRangeEnd = 728832, XrefRangeStart = 728829, XrefRangeEnd = 728831, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugHandler.NativeMethodInfoPtr_get_IsPostProcessingAllowed_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x06000989 RID: 2441 RVA: 0x0002D088 File Offset: 0x0002B288
		public unsafe virtual bool IsLightingActive
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 728832, RefRangeEnd = 728833, XrefRangeStart = 728832, XrefRangeEnd = 728832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugHandler.NativeMethodInfoPtr_get_IsLightingActive_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x0600098A RID: 2442 RVA: 0x0002D0D8 File Offset: 0x0002B2D8
		public unsafe bool IsActiveModeUnsupportedForDeferred
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 728833, RefRangeEnd = 728838, XrefRangeStart = 728833, XrefRangeEnd = 728833, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugHandler.NativeMethodInfoPtr_get_IsActiveModeUnsupportedForDeferred_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600098B RID: 2443 RVA: 0x0002D128 File Offset: 0x0002B328
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 728840, RefRangeEnd = 728841, XrefRangeStart = 728838, XrefRangeEnd = 728840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool TryGetScreenClearColor(ref Color color)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &color;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugHandler.NativeMethodInfoPtr_TryGetScreenClearColor_Public_Virtual_Final_New_Boolean_byref_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x0600098C RID: 2444 RVA: 0x0002D18C File Offset: 0x0002B38C
		public unsafe Material ReplacementMaterial
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugHandler.NativeMethodInfoPtr_get_ReplacementMaterial_Internal_get_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
			}
		}

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x0600098D RID: 2445 RVA: 0x0002D1E4 File Offset: 0x0002B3E4
		public unsafe DebugDisplaySettings DebugDisplaySettings
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugHandler.NativeMethodInfoPtr_get_DebugDisplaySettings_Internal_get_DebugDisplaySettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettings>(intPtr3) : null;
			}
		}

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x0600098E RID: 2446 RVA: 0x0002D23C File Offset: 0x0002B43C
		public unsafe bool IsScreenClearNeeded
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 728842, RefRangeEnd = 728845, XrefRangeStart = 728841, XrefRangeEnd = 728842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugHandler.NativeMethodInfoPtr_get_IsScreenClearNeeded_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x0600098F RID: 2447 RVA: 0x0002D28C File Offset: 0x0002B48C
		public unsafe bool IsRenderPassSupported
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugHandler.NativeMethodInfoPtr_get_IsRenderPassSupported_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000990 RID: 2448 RVA: 0x0002D2DC File Offset: 0x0002B4DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 728845, XrefRangeEnd = 728862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DebugHandler(ScriptableRendererData scriptableRendererData)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(scriptableRendererData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugHandler.NativeMethodInfoPtr__ctor_Internal_Void_ScriptableRendererData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000991 RID: 2449 RVA: 0x0002D340 File Offset: 0x0002B540
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 728866, RefRangeEnd = 728867, XrefRangeStart = 728862, XrefRangeEnd = 728866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugHandler.NativeMethodInfoPtr_Dispose_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000992 RID: 2450 RVA: 0x0002D384 File Offset: 0x0002B584
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 728868, RefRangeEnd = 728873, XrefRangeStart = 728867, XrefRangeEnd = 728868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsActiveForCamera(ref CameraData cameraData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(cameraData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugHandler.NativeMethodInfoPtr_IsActiveForCamera_Internal_Boolean_byref_CameraData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000993 RID: 2451 RVA: 0x0002D3EC File Offset: 0x0002B5EC
		[CallerCount(0)]
		public unsafe bool TryGetFullscreenDebugMode(out DebugFullScreenMode debugFullScreenMode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &debugFullScreenMode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugHandler.NativeMethodInfoPtr_TryGetFullscreenDebugMode_Internal_Boolean_byref_DebugFullScreenMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000994 RID: 2452 RVA: 0x0002D450 File Offset: 0x0002B650
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 728873, RefRangeEnd = 728874, XrefRangeStart = 728873, XrefRangeEnd = 728873, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetFullscreenDebugMode(out DebugFullScreenMode debugFullScreenMode, out int textureHeightPercent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &debugFullScreenMode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &textureHeightPercent;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugHandler.NativeMethodInfoPtr_TryGetFullscreenDebugMode_Internal_Boolean_byref_DebugFullScreenMode_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000995 RID: 2453 RVA: 0x0002D4C8 File Offset: 0x0002B6C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 728874, XrefRangeEnd = 728920, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetupShaderProperties(CommandBuffer cmd, int passIndex = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref passIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugHandler.NativeMethodInfoPtr_SetupShaderProperties_Internal_Void_CommandBuffer_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000996 RID: 2454 RVA: 0x0002D534 File Offset: 0x0002B734
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 728920, XrefRangeEnd = 728924, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetDebugRenderTarget(RenderTargetIdentifier renderTargetIdentifier, Rect displayRect, bool supportsStereo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref renderTargetIdentifier;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref displayRect;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref supportsStereo;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugHandler.NativeMethodInfoPtr_SetDebugRenderTarget_Internal_Void_RenderTargetIdentifier_Rect_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000997 RID: 2455 RVA: 0x0002D5B0 File Offset: 0x0002B7B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 728924, RefRangeEnd = 728925, XrefRangeStart = 728924, XrefRangeEnd = 728924, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetDebugRenderTarget()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugHandler.NativeMethodInfoPtr_ResetDebugRenderTarget_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000998 RID: 2456 RVA: 0x0002D5F4 File Offset: 0x0002B7F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 728925, XrefRangeEnd = 728955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateShaderGlobalPropertiesForFinalValidationPass(CommandBuffer cmd, ref CameraData cameraData, bool isFinalPass)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(cameraData);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isFinalPass;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugHandler.NativeMethodInfoPtr_UpdateShaderGlobalPropertiesForFinalValidationPass_Internal_Void_CommandBuffer_byref_CameraData_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000999 RID: 2457 RVA: 0x0002D67C File Offset: 0x0002B87C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 728955, XrefRangeEnd = 729003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Setup(ScriptableRenderContext context, ref CameraData cameraData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(cameraData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugHandler.NativeMethodInfoPtr_Setup_Internal_Void_ScriptableRenderContext_byref_CameraData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600099A RID: 2458 RVA: 0x0002D6EC File Offset: 0x0002B8EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 729003, XrefRangeEnd = 729009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<DebugRenderSetup> CreateDebugRenderSetupEnumerable(ScriptableRenderContext context, CommandBuffer commandBuffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(commandBuffer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugHandler.NativeMethodInfoPtr_CreateDebugRenderSetupEnumerable_Internal_IEnumerable_1_DebugRenderSetup_ScriptableRenderContext_CommandBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<DebugRenderSetup>>(intPtr3) : null;
		}

		// Token: 0x0600099B RID: 2459 RVA: 0x0002D76C File Offset: 0x0002B96C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 729048, RefRangeEnd = 729051, XrefRangeStart = 729009, XrefRangeEnd = 729048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawWithDebugRenderState(ScriptableRenderContext context, CommandBuffer cmd, ref RenderingData renderingData, ref DrawingSettings drawingSettings, ref FilteringSettings filteringSettings, ref RenderStateBlock renderStateBlock, DebugHandler.DrawFunction func)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &drawingSettings;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &filteringSettings;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &renderStateBlock;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(func);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugHandler.NativeMethodInfoPtr_DrawWithDebugRenderState_Internal_Void_ScriptableRenderContext_CommandBuffer_byref_RenderingData_byref_DrawingSettings_byref_FilteringSettings_byref_RenderStateBlock_DrawFunction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600099C RID: 2460 RVA: 0x0002D848 File Offset: 0x0002BA48
		// Note: this type is marked as 'beforefieldinit'.
		static DebugHandler()
		{
			Il2CppClassPointerStore<DebugHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "DebugHandler");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr);
			DebugHandler.NativeFieldInfoPtr_k_DebugColorInvalidModePropertyId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, "k_DebugColorInvalidModePropertyId");
			DebugHandler.NativeFieldInfoPtr_k_DebugColorPropertyId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, "k_DebugColorPropertyId");
			DebugHandler.NativeFieldInfoPtr_k_DebugTexturePropertyId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, "k_DebugTexturePropertyId");
			DebugHandler.NativeFieldInfoPtr_k_DebugTextureNoStereoPropertyId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, "k_DebugTextureNoStereoPropertyId");
			DebugHandler.NativeFieldInfoPtr_k_DebugTextureDisplayRect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, "k_DebugTextureDisplayRect");
			DebugHandler.NativeFieldInfoPtr_k_DebugRenderTargetSupportsStereo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, "k_DebugRenderTargetSupportsStereo");
			DebugHandler.NativeFieldInfoPtr_k_DebugMaterialModeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, "k_DebugMaterialModeId");
			DebugHandler.NativeFieldInfoPtr_k_DebugVertexAttributeModeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, "k_DebugVertexAttributeModeId");
			DebugHandler.NativeFieldInfoPtr_k_DebugMaterialValidationModeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, "k_DebugMaterialValidationModeId");
			DebugHandler.NativeFieldInfoPtr_k_DebugMipInfoModeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, "k_DebugMipInfoModeId");
			DebugHandler.NativeFieldInfoPtr_k_DebugSceneOverrideModeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, "k_DebugSceneOverrideModeId");
			DebugHandler.NativeFieldInfoPtr_k_DebugFullScreenModeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, "k_DebugFullScreenModeId");
			DebugHandler.NativeFieldInfoPtr_k_DebugValidationModeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, "k_DebugValidationModeId");
			DebugHandler.NativeFieldInfoPtr_k_DebugValidateBelowMinThresholdColorPropertyId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, "k_DebugValidateBelowMinThresholdColorPropertyId");
			DebugHandler.NativeFieldInfoPtr_k_DebugValidateAboveMaxThresholdColorPropertyId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, "k_DebugValidateAboveMaxThresholdColorPropertyId");
			DebugHandler.NativeFieldInfoPtr_k_DebugLightingModeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, "k_DebugLightingModeId");
			DebugHandler.NativeFieldInfoPtr_k_DebugLightingFeatureFlagsId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, "k_DebugLightingFeatureFlagsId");
			DebugHandler.NativeFieldInfoPtr_k_DebugValidateAlbedoMinLuminanceId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, "k_DebugValidateAlbedoMinLuminanceId");
			DebugHandler.NativeFieldInfoPtr_k_DebugValidateAlbedoMaxLuminanceId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, "k_DebugValidateAlbedoMaxLuminanceId");
			DebugHandler.NativeFieldInfoPtr_k_DebugValidateAlbedoSaturationToleranceId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, "k_DebugValidateAlbedoSaturationToleranceId");
			DebugHandler.NativeFieldInfoPtr_k_DebugValidateAlbedoHueToleranceId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, "k_DebugValidateAlbedoHueToleranceId");
			DebugHandler.NativeFieldInfoPtr_k_DebugValidateAlbedoCompareColorId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, "k_DebugValidateAlbedoCompareColorId");
			DebugHandler.NativeFieldInfoPtr_k_DebugValidateMetallicMinValueId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, "k_DebugValidateMetallicMinValueId");
			DebugHandler.NativeFieldInfoPtr_k_DebugValidateMetallicMaxValueId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, "k_DebugValidateMetallicMaxValueId");
			DebugHandler.NativeFieldInfoPtr_k_ValidationChannelsId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, "k_ValidationChannelsId");
			DebugHandler.NativeFieldInfoPtr_k_RangeMinimumId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, "k_RangeMinimumId");
			DebugHandler.NativeFieldInfoPtr_k_RangeMaximumId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, "k_RangeMaximumId");
			DebugHandler.NativeFieldInfoPtr_m_ReplacementMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, "m_ReplacementMaterial");
			DebugHandler.NativeFieldInfoPtr_m_HasDebugRenderTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, "m_HasDebugRenderTarget");
			DebugHandler.NativeFieldInfoPtr_m_DebugRenderTargetSupportsStereo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, "m_DebugRenderTargetSupportsStereo");
			DebugHandler.NativeFieldInfoPtr_m_DebugRenderTargetPixelRect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, "m_DebugRenderTargetPixelRect");
			DebugHandler.NativeFieldInfoPtr_m_DebugRenderTargetIdentifier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, "m_DebugRenderTargetIdentifier");
			DebugHandler.NativeFieldInfoPtr_m_DebugDisplaySettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, "m_DebugDisplaySettings");
			DebugHandler.NativeMethodInfoPtr_get_LightingSettings_Private_get_DebugDisplaySettingsLighting_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, 100664298);
			DebugHandler.NativeMethodInfoPtr_get_MaterialSettings_Private_get_DebugDisplaySettingsMaterial_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, 100664299);
			DebugHandler.NativeMethodInfoPtr_get_RenderingSettings_Private_get_DebugDisplaySettingsRendering_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, 100664300);
			DebugHandler.NativeMethodInfoPtr_get_AreAnySettingsActive_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, 100664301);
			DebugHandler.NativeMethodInfoPtr_get_IsPostProcessingAllowed_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, 100664302);
			DebugHandler.NativeMethodInfoPtr_get_IsLightingActive_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, 100664303);
			DebugHandler.NativeMethodInfoPtr_get_IsActiveModeUnsupportedForDeferred_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, 100664304);
			DebugHandler.NativeMethodInfoPtr_TryGetScreenClearColor_Public_Virtual_Final_New_Boolean_byref_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, 100664305);
			DebugHandler.NativeMethodInfoPtr_get_ReplacementMaterial_Internal_get_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, 100664306);
			DebugHandler.NativeMethodInfoPtr_get_DebugDisplaySettings_Internal_get_DebugDisplaySettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, 100664307);
			DebugHandler.NativeMethodInfoPtr_get_IsScreenClearNeeded_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, 100664308);
			DebugHandler.NativeMethodInfoPtr_get_IsRenderPassSupported_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, 100664309);
			DebugHandler.NativeMethodInfoPtr__ctor_Internal_Void_ScriptableRendererData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, 100664310);
			DebugHandler.NativeMethodInfoPtr_Dispose_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, 100664311);
			DebugHandler.NativeMethodInfoPtr_IsActiveForCamera_Internal_Boolean_byref_CameraData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, 100664312);
			DebugHandler.NativeMethodInfoPtr_TryGetFullscreenDebugMode_Internal_Boolean_byref_DebugFullScreenMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, 100664313);
			DebugHandler.NativeMethodInfoPtr_TryGetFullscreenDebugMode_Internal_Boolean_byref_DebugFullScreenMode_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, 100664314);
			DebugHandler.NativeMethodInfoPtr_SetupShaderProperties_Internal_Void_CommandBuffer_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, 100664315);
			DebugHandler.NativeMethodInfoPtr_SetDebugRenderTarget_Internal_Void_RenderTargetIdentifier_Rect_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, 100664316);
			DebugHandler.NativeMethodInfoPtr_ResetDebugRenderTarget_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, 100664317);
			DebugHandler.NativeMethodInfoPtr_UpdateShaderGlobalPropertiesForFinalValidationPass_Internal_Void_CommandBuffer_byref_CameraData_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, 100664318);
			DebugHandler.NativeMethodInfoPtr_Setup_Internal_Void_ScriptableRenderContext_byref_CameraData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, 100664319);
			DebugHandler.NativeMethodInfoPtr_CreateDebugRenderSetupEnumerable_Internal_IEnumerable_1_DebugRenderSetup_ScriptableRenderContext_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, 100664320);
			DebugHandler.NativeMethodInfoPtr_DrawWithDebugRenderState_Internal_Void_ScriptableRenderContext_CommandBuffer_byref_RenderingData_byref_DrawingSettings_byref_FilteringSettings_byref_RenderStateBlock_DrawFunction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, 100664321);
		}

		// Token: 0x0600099D RID: 2461 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public DebugHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x0600099E RID: 2462 RVA: 0x0002DCEC File Offset: 0x0002BEEC
		// (set) Token: 0x0600099F RID: 2463 RVA: 0x0002DD0A File Offset: 0x0002BF0A
		public unsafe static int k_DebugColorInvalidModePropertyId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DebugHandler.NativeFieldInfoPtr_k_DebugColorInvalidModePropertyId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugHandler.NativeFieldInfoPtr_k_DebugColorInvalidModePropertyId, (void*)(&value));
			}
		}

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x060009A0 RID: 2464 RVA: 0x0002DD1C File Offset: 0x0002BF1C
		// (set) Token: 0x060009A1 RID: 2465 RVA: 0x0002DD3A File Offset: 0x0002BF3A
		public unsafe static int k_DebugColorPropertyId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DebugHandler.NativeFieldInfoPtr_k_DebugColorPropertyId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugHandler.NativeFieldInfoPtr_k_DebugColorPropertyId, (void*)(&value));
			}
		}

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x060009A2 RID: 2466 RVA: 0x0002DD4C File Offset: 0x0002BF4C
		// (set) Token: 0x060009A3 RID: 2467 RVA: 0x0002DD6A File Offset: 0x0002BF6A
		public unsafe static int k_DebugTexturePropertyId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DebugHandler.NativeFieldInfoPtr_k_DebugTexturePropertyId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugHandler.NativeFieldInfoPtr_k_DebugTexturePropertyId, (void*)(&value));
			}
		}

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x060009A4 RID: 2468 RVA: 0x0002DD7C File Offset: 0x0002BF7C
		// (set) Token: 0x060009A5 RID: 2469 RVA: 0x0002DD9A File Offset: 0x0002BF9A
		public unsafe static int k_DebugTextureNoStereoPropertyId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DebugHandler.NativeFieldInfoPtr_k_DebugTextureNoStereoPropertyId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugHandler.NativeFieldInfoPtr_k_DebugTextureNoStereoPropertyId, (void*)(&value));
			}
		}

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x060009A6 RID: 2470 RVA: 0x0002DDAC File Offset: 0x0002BFAC
		// (set) Token: 0x060009A7 RID: 2471 RVA: 0x0002DDCA File Offset: 0x0002BFCA
		public unsafe static int k_DebugTextureDisplayRect
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DebugHandler.NativeFieldInfoPtr_k_DebugTextureDisplayRect, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugHandler.NativeFieldInfoPtr_k_DebugTextureDisplayRect, (void*)(&value));
			}
		}

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x060009A8 RID: 2472 RVA: 0x0002DDDC File Offset: 0x0002BFDC
		// (set) Token: 0x060009A9 RID: 2473 RVA: 0x0002DDFA File Offset: 0x0002BFFA
		public unsafe static int k_DebugRenderTargetSupportsStereo
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DebugHandler.NativeFieldInfoPtr_k_DebugRenderTargetSupportsStereo, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugHandler.NativeFieldInfoPtr_k_DebugRenderTargetSupportsStereo, (void*)(&value));
			}
		}

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x060009AA RID: 2474 RVA: 0x0002DE0C File Offset: 0x0002C00C
		// (set) Token: 0x060009AB RID: 2475 RVA: 0x0002DE2A File Offset: 0x0002C02A
		public unsafe static int k_DebugMaterialModeId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DebugHandler.NativeFieldInfoPtr_k_DebugMaterialModeId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugHandler.NativeFieldInfoPtr_k_DebugMaterialModeId, (void*)(&value));
			}
		}

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x060009AC RID: 2476 RVA: 0x0002DE3C File Offset: 0x0002C03C
		// (set) Token: 0x060009AD RID: 2477 RVA: 0x0002DE5A File Offset: 0x0002C05A
		public unsafe static int k_DebugVertexAttributeModeId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DebugHandler.NativeFieldInfoPtr_k_DebugVertexAttributeModeId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugHandler.NativeFieldInfoPtr_k_DebugVertexAttributeModeId, (void*)(&value));
			}
		}

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x060009AE RID: 2478 RVA: 0x0002DE6C File Offset: 0x0002C06C
		// (set) Token: 0x060009AF RID: 2479 RVA: 0x0002DE8A File Offset: 0x0002C08A
		public unsafe static int k_DebugMaterialValidationModeId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DebugHandler.NativeFieldInfoPtr_k_DebugMaterialValidationModeId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugHandler.NativeFieldInfoPtr_k_DebugMaterialValidationModeId, (void*)(&value));
			}
		}

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x060009B0 RID: 2480 RVA: 0x0002DE9C File Offset: 0x0002C09C
		// (set) Token: 0x060009B1 RID: 2481 RVA: 0x0002DEBA File Offset: 0x0002C0BA
		public unsafe static int k_DebugMipInfoModeId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DebugHandler.NativeFieldInfoPtr_k_DebugMipInfoModeId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugHandler.NativeFieldInfoPtr_k_DebugMipInfoModeId, (void*)(&value));
			}
		}

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x060009B2 RID: 2482 RVA: 0x0002DECC File Offset: 0x0002C0CC
		// (set) Token: 0x060009B3 RID: 2483 RVA: 0x0002DEEA File Offset: 0x0002C0EA
		public unsafe static int k_DebugSceneOverrideModeId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DebugHandler.NativeFieldInfoPtr_k_DebugSceneOverrideModeId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugHandler.NativeFieldInfoPtr_k_DebugSceneOverrideModeId, (void*)(&value));
			}
		}

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x060009B4 RID: 2484 RVA: 0x0002DEFC File Offset: 0x0002C0FC
		// (set) Token: 0x060009B5 RID: 2485 RVA: 0x0002DF1A File Offset: 0x0002C11A
		public unsafe static int k_DebugFullScreenModeId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DebugHandler.NativeFieldInfoPtr_k_DebugFullScreenModeId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugHandler.NativeFieldInfoPtr_k_DebugFullScreenModeId, (void*)(&value));
			}
		}

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x060009B6 RID: 2486 RVA: 0x0002DF2C File Offset: 0x0002C12C
		// (set) Token: 0x060009B7 RID: 2487 RVA: 0x0002DF4A File Offset: 0x0002C14A
		public unsafe static int k_DebugValidationModeId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DebugHandler.NativeFieldInfoPtr_k_DebugValidationModeId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugHandler.NativeFieldInfoPtr_k_DebugValidationModeId, (void*)(&value));
			}
		}

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x060009B8 RID: 2488 RVA: 0x0002DF5C File Offset: 0x0002C15C
		// (set) Token: 0x060009B9 RID: 2489 RVA: 0x0002DF7A File Offset: 0x0002C17A
		public unsafe static int k_DebugValidateBelowMinThresholdColorPropertyId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DebugHandler.NativeFieldInfoPtr_k_DebugValidateBelowMinThresholdColorPropertyId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugHandler.NativeFieldInfoPtr_k_DebugValidateBelowMinThresholdColorPropertyId, (void*)(&value));
			}
		}

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x060009BA RID: 2490 RVA: 0x0002DF8C File Offset: 0x0002C18C
		// (set) Token: 0x060009BB RID: 2491 RVA: 0x0002DFAA File Offset: 0x0002C1AA
		public unsafe static int k_DebugValidateAboveMaxThresholdColorPropertyId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DebugHandler.NativeFieldInfoPtr_k_DebugValidateAboveMaxThresholdColorPropertyId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugHandler.NativeFieldInfoPtr_k_DebugValidateAboveMaxThresholdColorPropertyId, (void*)(&value));
			}
		}

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x060009BC RID: 2492 RVA: 0x0002DFBC File Offset: 0x0002C1BC
		// (set) Token: 0x060009BD RID: 2493 RVA: 0x0002DFDA File Offset: 0x0002C1DA
		public unsafe static int k_DebugLightingModeId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DebugHandler.NativeFieldInfoPtr_k_DebugLightingModeId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugHandler.NativeFieldInfoPtr_k_DebugLightingModeId, (void*)(&value));
			}
		}

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x060009BE RID: 2494 RVA: 0x0002DFEC File Offset: 0x0002C1EC
		// (set) Token: 0x060009BF RID: 2495 RVA: 0x0002E00A File Offset: 0x0002C20A
		public unsafe static int k_DebugLightingFeatureFlagsId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DebugHandler.NativeFieldInfoPtr_k_DebugLightingFeatureFlagsId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugHandler.NativeFieldInfoPtr_k_DebugLightingFeatureFlagsId, (void*)(&value));
			}
		}

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x060009C0 RID: 2496 RVA: 0x0002E01C File Offset: 0x0002C21C
		// (set) Token: 0x060009C1 RID: 2497 RVA: 0x0002E03A File Offset: 0x0002C23A
		public unsafe static int k_DebugValidateAlbedoMinLuminanceId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DebugHandler.NativeFieldInfoPtr_k_DebugValidateAlbedoMinLuminanceId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugHandler.NativeFieldInfoPtr_k_DebugValidateAlbedoMinLuminanceId, (void*)(&value));
			}
		}

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x060009C2 RID: 2498 RVA: 0x0002E04C File Offset: 0x0002C24C
		// (set) Token: 0x060009C3 RID: 2499 RVA: 0x0002E06A File Offset: 0x0002C26A
		public unsafe static int k_DebugValidateAlbedoMaxLuminanceId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DebugHandler.NativeFieldInfoPtr_k_DebugValidateAlbedoMaxLuminanceId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugHandler.NativeFieldInfoPtr_k_DebugValidateAlbedoMaxLuminanceId, (void*)(&value));
			}
		}

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x060009C4 RID: 2500 RVA: 0x0002E07C File Offset: 0x0002C27C
		// (set) Token: 0x060009C5 RID: 2501 RVA: 0x0002E09A File Offset: 0x0002C29A
		public unsafe static int k_DebugValidateAlbedoSaturationToleranceId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DebugHandler.NativeFieldInfoPtr_k_DebugValidateAlbedoSaturationToleranceId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugHandler.NativeFieldInfoPtr_k_DebugValidateAlbedoSaturationToleranceId, (void*)(&value));
			}
		}

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x060009C6 RID: 2502 RVA: 0x0002E0AC File Offset: 0x0002C2AC
		// (set) Token: 0x060009C7 RID: 2503 RVA: 0x0002E0CA File Offset: 0x0002C2CA
		public unsafe static int k_DebugValidateAlbedoHueToleranceId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DebugHandler.NativeFieldInfoPtr_k_DebugValidateAlbedoHueToleranceId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugHandler.NativeFieldInfoPtr_k_DebugValidateAlbedoHueToleranceId, (void*)(&value));
			}
		}

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x060009C8 RID: 2504 RVA: 0x0002E0DC File Offset: 0x0002C2DC
		// (set) Token: 0x060009C9 RID: 2505 RVA: 0x0002E0FA File Offset: 0x0002C2FA
		public unsafe static int k_DebugValidateAlbedoCompareColorId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DebugHandler.NativeFieldInfoPtr_k_DebugValidateAlbedoCompareColorId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugHandler.NativeFieldInfoPtr_k_DebugValidateAlbedoCompareColorId, (void*)(&value));
			}
		}

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x060009CA RID: 2506 RVA: 0x0002E10C File Offset: 0x0002C30C
		// (set) Token: 0x060009CB RID: 2507 RVA: 0x0002E12A File Offset: 0x0002C32A
		public unsafe static int k_DebugValidateMetallicMinValueId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DebugHandler.NativeFieldInfoPtr_k_DebugValidateMetallicMinValueId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugHandler.NativeFieldInfoPtr_k_DebugValidateMetallicMinValueId, (void*)(&value));
			}
		}

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x060009CC RID: 2508 RVA: 0x0002E13C File Offset: 0x0002C33C
		// (set) Token: 0x060009CD RID: 2509 RVA: 0x0002E15A File Offset: 0x0002C35A
		public unsafe static int k_DebugValidateMetallicMaxValueId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DebugHandler.NativeFieldInfoPtr_k_DebugValidateMetallicMaxValueId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugHandler.NativeFieldInfoPtr_k_DebugValidateMetallicMaxValueId, (void*)(&value));
			}
		}

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x060009CE RID: 2510 RVA: 0x0002E16C File Offset: 0x0002C36C
		// (set) Token: 0x060009CF RID: 2511 RVA: 0x0002E18A File Offset: 0x0002C38A
		public unsafe static int k_ValidationChannelsId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DebugHandler.NativeFieldInfoPtr_k_ValidationChannelsId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugHandler.NativeFieldInfoPtr_k_ValidationChannelsId, (void*)(&value));
			}
		}

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x060009D0 RID: 2512 RVA: 0x0002E19C File Offset: 0x0002C39C
		// (set) Token: 0x060009D1 RID: 2513 RVA: 0x0002E1BA File Offset: 0x0002C3BA
		public unsafe static int k_RangeMinimumId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DebugHandler.NativeFieldInfoPtr_k_RangeMinimumId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugHandler.NativeFieldInfoPtr_k_RangeMinimumId, (void*)(&value));
			}
		}

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x060009D2 RID: 2514 RVA: 0x0002E1CC File Offset: 0x0002C3CC
		// (set) Token: 0x060009D3 RID: 2515 RVA: 0x0002E1EA File Offset: 0x0002C3EA
		public unsafe static int k_RangeMaximumId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DebugHandler.NativeFieldInfoPtr_k_RangeMaximumId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugHandler.NativeFieldInfoPtr_k_RangeMaximumId, (void*)(&value));
			}
		}

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x060009D4 RID: 2516 RVA: 0x0002E1FC File Offset: 0x0002C3FC
		// (set) Token: 0x060009D5 RID: 2517 RVA: 0x0002E230 File Offset: 0x0002C430
		public unsafe Material m_ReplacementMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugHandler.NativeFieldInfoPtr_m_ReplacementMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugHandler.NativeFieldInfoPtr_m_ReplacementMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x060009D6 RID: 2518 RVA: 0x0002E258 File Offset: 0x0002C458
		// (set) Token: 0x060009D7 RID: 2519 RVA: 0x0002E280 File Offset: 0x0002C480
		public unsafe bool m_HasDebugRenderTarget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugHandler.NativeFieldInfoPtr_m_HasDebugRenderTarget);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugHandler.NativeFieldInfoPtr_m_HasDebugRenderTarget)) = value;
			}
		}

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x060009D8 RID: 2520 RVA: 0x0002E2A4 File Offset: 0x0002C4A4
		// (set) Token: 0x060009D9 RID: 2521 RVA: 0x0002E2CC File Offset: 0x0002C4CC
		public unsafe bool m_DebugRenderTargetSupportsStereo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugHandler.NativeFieldInfoPtr_m_DebugRenderTargetSupportsStereo);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugHandler.NativeFieldInfoPtr_m_DebugRenderTargetSupportsStereo)) = value;
			}
		}

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x060009DA RID: 2522 RVA: 0x0002E2F0 File Offset: 0x0002C4F0
		// (set) Token: 0x060009DB RID: 2523 RVA: 0x0002E318 File Offset: 0x0002C518
		public unsafe Vector4 m_DebugRenderTargetPixelRect
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugHandler.NativeFieldInfoPtr_m_DebugRenderTargetPixelRect);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugHandler.NativeFieldInfoPtr_m_DebugRenderTargetPixelRect)) = value;
			}
		}

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x060009DC RID: 2524 RVA: 0x0002E33C File Offset: 0x0002C53C
		// (set) Token: 0x060009DD RID: 2525 RVA: 0x0002E364 File Offset: 0x0002C564
		public unsafe RenderTargetIdentifier m_DebugRenderTargetIdentifier
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugHandler.NativeFieldInfoPtr_m_DebugRenderTargetIdentifier);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugHandler.NativeFieldInfoPtr_m_DebugRenderTargetIdentifier)) = value;
			}
		}

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x060009DE RID: 2526 RVA: 0x0002E388 File Offset: 0x0002C588
		// (set) Token: 0x060009DF RID: 2527 RVA: 0x0002E3BC File Offset: 0x0002C5BC
		public unsafe DebugDisplaySettings m_DebugDisplaySettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugHandler.NativeFieldInfoPtr_m_DebugDisplaySettings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettings>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugHandler.NativeFieldInfoPtr_m_DebugDisplaySettings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000730 RID: 1840
		private static readonly IntPtr NativeFieldInfoPtr_k_DebugColorInvalidModePropertyId;

		// Token: 0x04000731 RID: 1841
		private static readonly IntPtr NativeFieldInfoPtr_k_DebugColorPropertyId;

		// Token: 0x04000732 RID: 1842
		private static readonly IntPtr NativeFieldInfoPtr_k_DebugTexturePropertyId;

		// Token: 0x04000733 RID: 1843
		private static readonly IntPtr NativeFieldInfoPtr_k_DebugTextureNoStereoPropertyId;

		// Token: 0x04000734 RID: 1844
		private static readonly IntPtr NativeFieldInfoPtr_k_DebugTextureDisplayRect;

		// Token: 0x04000735 RID: 1845
		private static readonly IntPtr NativeFieldInfoPtr_k_DebugRenderTargetSupportsStereo;

		// Token: 0x04000736 RID: 1846
		private static readonly IntPtr NativeFieldInfoPtr_k_DebugMaterialModeId;

		// Token: 0x04000737 RID: 1847
		private static readonly IntPtr NativeFieldInfoPtr_k_DebugVertexAttributeModeId;

		// Token: 0x04000738 RID: 1848
		private static readonly IntPtr NativeFieldInfoPtr_k_DebugMaterialValidationModeId;

		// Token: 0x04000739 RID: 1849
		private static readonly IntPtr NativeFieldInfoPtr_k_DebugMipInfoModeId;

		// Token: 0x0400073A RID: 1850
		private static readonly IntPtr NativeFieldInfoPtr_k_DebugSceneOverrideModeId;

		// Token: 0x0400073B RID: 1851
		private static readonly IntPtr NativeFieldInfoPtr_k_DebugFullScreenModeId;

		// Token: 0x0400073C RID: 1852
		private static readonly IntPtr NativeFieldInfoPtr_k_DebugValidationModeId;

		// Token: 0x0400073D RID: 1853
		private static readonly IntPtr NativeFieldInfoPtr_k_DebugValidateBelowMinThresholdColorPropertyId;

		// Token: 0x0400073E RID: 1854
		private static readonly IntPtr NativeFieldInfoPtr_k_DebugValidateAboveMaxThresholdColorPropertyId;

		// Token: 0x0400073F RID: 1855
		private static readonly IntPtr NativeFieldInfoPtr_k_DebugLightingModeId;

		// Token: 0x04000740 RID: 1856
		private static readonly IntPtr NativeFieldInfoPtr_k_DebugLightingFeatureFlagsId;

		// Token: 0x04000741 RID: 1857
		private static readonly IntPtr NativeFieldInfoPtr_k_DebugValidateAlbedoMinLuminanceId;

		// Token: 0x04000742 RID: 1858
		private static readonly IntPtr NativeFieldInfoPtr_k_DebugValidateAlbedoMaxLuminanceId;

		// Token: 0x04000743 RID: 1859
		private static readonly IntPtr NativeFieldInfoPtr_k_DebugValidateAlbedoSaturationToleranceId;

		// Token: 0x04000744 RID: 1860
		private static readonly IntPtr NativeFieldInfoPtr_k_DebugValidateAlbedoHueToleranceId;

		// Token: 0x04000745 RID: 1861
		private static readonly IntPtr NativeFieldInfoPtr_k_DebugValidateAlbedoCompareColorId;

		// Token: 0x04000746 RID: 1862
		private static readonly IntPtr NativeFieldInfoPtr_k_DebugValidateMetallicMinValueId;

		// Token: 0x04000747 RID: 1863
		private static readonly IntPtr NativeFieldInfoPtr_k_DebugValidateMetallicMaxValueId;

		// Token: 0x04000748 RID: 1864
		private static readonly IntPtr NativeFieldInfoPtr_k_ValidationChannelsId;

		// Token: 0x04000749 RID: 1865
		private static readonly IntPtr NativeFieldInfoPtr_k_RangeMinimumId;

		// Token: 0x0400074A RID: 1866
		private static readonly IntPtr NativeFieldInfoPtr_k_RangeMaximumId;

		// Token: 0x0400074B RID: 1867
		private static readonly IntPtr NativeFieldInfoPtr_m_ReplacementMaterial;

		// Token: 0x0400074C RID: 1868
		private static readonly IntPtr NativeFieldInfoPtr_m_HasDebugRenderTarget;

		// Token: 0x0400074D RID: 1869
		private static readonly IntPtr NativeFieldInfoPtr_m_DebugRenderTargetSupportsStereo;

		// Token: 0x0400074E RID: 1870
		private static readonly IntPtr NativeFieldInfoPtr_m_DebugRenderTargetPixelRect;

		// Token: 0x0400074F RID: 1871
		private static readonly IntPtr NativeFieldInfoPtr_m_DebugRenderTargetIdentifier;

		// Token: 0x04000750 RID: 1872
		private static readonly IntPtr NativeFieldInfoPtr_m_DebugDisplaySettings;

		// Token: 0x04000751 RID: 1873
		private static readonly IntPtr NativeMethodInfoPtr_get_LightingSettings_Private_get_DebugDisplaySettingsLighting_0;

		// Token: 0x04000752 RID: 1874
		private static readonly IntPtr NativeMethodInfoPtr_get_MaterialSettings_Private_get_DebugDisplaySettingsMaterial_0;

		// Token: 0x04000753 RID: 1875
		private static readonly IntPtr NativeMethodInfoPtr_get_RenderingSettings_Private_get_DebugDisplaySettingsRendering_0;

		// Token: 0x04000754 RID: 1876
		private static readonly IntPtr NativeMethodInfoPtr_get_AreAnySettingsActive_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04000755 RID: 1877
		private static readonly IntPtr NativeMethodInfoPtr_get_IsPostProcessingAllowed_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04000756 RID: 1878
		private static readonly IntPtr NativeMethodInfoPtr_get_IsLightingActive_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04000757 RID: 1879
		private static readonly IntPtr NativeMethodInfoPtr_get_IsActiveModeUnsupportedForDeferred_Internal_get_Boolean_0;

		// Token: 0x04000758 RID: 1880
		private static readonly IntPtr NativeMethodInfoPtr_TryGetScreenClearColor_Public_Virtual_Final_New_Boolean_byref_Color_0;

		// Token: 0x04000759 RID: 1881
		private static readonly IntPtr NativeMethodInfoPtr_get_ReplacementMaterial_Internal_get_Material_0;

		// Token: 0x0400075A RID: 1882
		private static readonly IntPtr NativeMethodInfoPtr_get_DebugDisplaySettings_Internal_get_DebugDisplaySettings_0;

		// Token: 0x0400075B RID: 1883
		private static readonly IntPtr NativeMethodInfoPtr_get_IsScreenClearNeeded_Internal_get_Boolean_0;

		// Token: 0x0400075C RID: 1884
		private static readonly IntPtr NativeMethodInfoPtr_get_IsRenderPassSupported_Internal_get_Boolean_0;

		// Token: 0x0400075D RID: 1885
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ScriptableRendererData_0;

		// Token: 0x0400075E RID: 1886
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Void_0;

		// Token: 0x0400075F RID: 1887
		private static readonly IntPtr NativeMethodInfoPtr_IsActiveForCamera_Internal_Boolean_byref_CameraData_0;

		// Token: 0x04000760 RID: 1888
		private static readonly IntPtr NativeMethodInfoPtr_TryGetFullscreenDebugMode_Internal_Boolean_byref_DebugFullScreenMode_0;

		// Token: 0x04000761 RID: 1889
		private static readonly IntPtr NativeMethodInfoPtr_TryGetFullscreenDebugMode_Internal_Boolean_byref_DebugFullScreenMode_byref_Int32_0;

		// Token: 0x04000762 RID: 1890
		private static readonly IntPtr NativeMethodInfoPtr_SetupShaderProperties_Internal_Void_CommandBuffer_Int32_0;

		// Token: 0x04000763 RID: 1891
		private static readonly IntPtr NativeMethodInfoPtr_SetDebugRenderTarget_Internal_Void_RenderTargetIdentifier_Rect_Boolean_0;

		// Token: 0x04000764 RID: 1892
		private static readonly IntPtr NativeMethodInfoPtr_ResetDebugRenderTarget_Internal_Void_0;

		// Token: 0x04000765 RID: 1893
		private static readonly IntPtr NativeMethodInfoPtr_UpdateShaderGlobalPropertiesForFinalValidationPass_Internal_Void_CommandBuffer_byref_CameraData_Boolean_0;

		// Token: 0x04000766 RID: 1894
		private static readonly IntPtr NativeMethodInfoPtr_Setup_Internal_Void_ScriptableRenderContext_byref_CameraData_0;

		// Token: 0x04000767 RID: 1895
		private static readonly IntPtr NativeMethodInfoPtr_CreateDebugRenderSetupEnumerable_Internal_IEnumerable_1_DebugRenderSetup_ScriptableRenderContext_CommandBuffer_0;

		// Token: 0x04000768 RID: 1896
		private static readonly IntPtr NativeMethodInfoPtr_DrawWithDebugRenderState_Internal_Void_ScriptableRenderContext_CommandBuffer_byref_RenderingData_byref_DrawingSettings_byref_FilteringSettings_byref_RenderStateBlock_DrawFunction_0;

		// Token: 0x020000A7 RID: 167
		public class DebugRenderPassEnumerable : Object
		{
			// Token: 0x060009E0 RID: 2528 RVA: 0x0002E3E4 File Offset: 0x0002C5E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 728791, XrefRangeEnd = 728794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DebugRenderPassEnumerable(DebugHandler debugHandler, ScriptableRenderContext context, CommandBuffer commandBuffer)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugHandler.DebugRenderPassEnumerable>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(debugHandler);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref context;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(commandBuffer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugHandler.DebugRenderPassEnumerable.NativeMethodInfoPtr__ctor_Public_Void_DebugHandler_ScriptableRenderContext_CommandBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060009E1 RID: 2529 RVA: 0x0002E474 File Offset: 0x0002C674
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 728794, XrefRangeEnd = 728800, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual IEnumerator<DebugRenderSetup> GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugHandler.DebugRenderPassEnumerable.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_DebugRenderSetup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<DebugRenderSetup>>(intPtr3) : null;
			}

			// Token: 0x060009E2 RID: 2530 RVA: 0x0002E4CC File Offset: 0x0002C6CC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugHandler.DebugRenderPassEnumerable.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x060009E3 RID: 2531 RVA: 0x0002E524 File Offset: 0x0002C724
			// Note: this type is marked as 'beforefieldinit'.
			static DebugRenderPassEnumerable()
			{
				Il2CppClassPointerStore<DebugHandler.DebugRenderPassEnumerable>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, "DebugRenderPassEnumerable");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugHandler.DebugRenderPassEnumerable>.NativeClassPtr);
				DebugHandler.DebugRenderPassEnumerable.NativeFieldInfoPtr_m_DebugHandler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugHandler.DebugRenderPassEnumerable>.NativeClassPtr, "m_DebugHandler");
				DebugHandler.DebugRenderPassEnumerable.NativeFieldInfoPtr_m_Context = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugHandler.DebugRenderPassEnumerable>.NativeClassPtr, "m_Context");
				DebugHandler.DebugRenderPassEnumerable.NativeFieldInfoPtr_m_CommandBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugHandler.DebugRenderPassEnumerable>.NativeClassPtr, "m_CommandBuffer");
				DebugHandler.DebugRenderPassEnumerable.NativeMethodInfoPtr__ctor_Public_Void_DebugHandler_ScriptableRenderContext_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugHandler.DebugRenderPassEnumerable>.NativeClassPtr, 100664323);
				DebugHandler.DebugRenderPassEnumerable.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_DebugRenderSetup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugHandler.DebugRenderPassEnumerable>.NativeClassPtr, 100664324);
				DebugHandler.DebugRenderPassEnumerable.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugHandler.DebugRenderPassEnumerable>.NativeClassPtr, 100664325);
			}

			// Token: 0x060009E4 RID: 2532 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public DebugRenderPassEnumerable(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700037D RID: 893
			// (get) Token: 0x060009E5 RID: 2533 RVA: 0x0002E5C8 File Offset: 0x0002C7C8
			// (set) Token: 0x060009E6 RID: 2534 RVA: 0x0002E5FC File Offset: 0x0002C7FC
			public unsafe DebugHandler m_DebugHandler
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugHandler.DebugRenderPassEnumerable.NativeFieldInfoPtr_m_DebugHandler);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugHandler>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugHandler.DebugRenderPassEnumerable.NativeFieldInfoPtr_m_DebugHandler), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700037E RID: 894
			// (get) Token: 0x060009E7 RID: 2535 RVA: 0x0002E624 File Offset: 0x0002C824
			// (set) Token: 0x060009E8 RID: 2536 RVA: 0x0002E64C File Offset: 0x0002C84C
			public unsafe ScriptableRenderContext m_Context
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugHandler.DebugRenderPassEnumerable.NativeFieldInfoPtr_m_Context);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugHandler.DebugRenderPassEnumerable.NativeFieldInfoPtr_m_Context)) = value;
				}
			}

			// Token: 0x1700037F RID: 895
			// (get) Token: 0x060009E9 RID: 2537 RVA: 0x0002E670 File Offset: 0x0002C870
			// (set) Token: 0x060009EA RID: 2538 RVA: 0x0002E6A4 File Offset: 0x0002C8A4
			public unsafe CommandBuffer m_CommandBuffer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugHandler.DebugRenderPassEnumerable.NativeFieldInfoPtr_m_CommandBuffer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CommandBuffer>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugHandler.DebugRenderPassEnumerable.NativeFieldInfoPtr_m_CommandBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000769 RID: 1897
			private static readonly IntPtr NativeFieldInfoPtr_m_DebugHandler;

			// Token: 0x0400076A RID: 1898
			private static readonly IntPtr NativeFieldInfoPtr_m_Context;

			// Token: 0x0400076B RID: 1899
			private static readonly IntPtr NativeFieldInfoPtr_m_CommandBuffer;

			// Token: 0x0400076C RID: 1900
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DebugHandler_ScriptableRenderContext_CommandBuffer_0;

			// Token: 0x0400076D RID: 1901
			private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_DebugRenderSetup_0;

			// Token: 0x0400076E RID: 1902
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;

			// Token: 0x020000A8 RID: 168
			public class Enumerator : Object
			{
				// Token: 0x17000386 RID: 902
				// (get) Token: 0x060009EB RID: 2539 RVA: 0x0002E6CC File Offset: 0x0002C8CC
				// (set) Token: 0x060009EC RID: 2540 RVA: 0x0002E724 File Offset: 0x0002C924
				public unsafe virtual DebugRenderSetup Current
				{
					[CallerCount(18)]
					[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugHandler.DebugRenderPassEnumerable.Enumerator.NativeMethodInfoPtr_get_Current_Public_Virtual_Final_New_get_DebugRenderSetup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugRenderSetup>(intPtr3) : null;
					}
					[CallerCount(0)]
					[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					set
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						checked
						{
							IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
							*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
							IntPtr intPtr2;
							IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugHandler.DebugRenderPassEnumerable.Enumerator.NativeMethodInfoPtr_set_Current_Private_set_Void_DebugRenderSetup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
							Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						}
					}
				}

				// Token: 0x17000387 RID: 903
				// (get) Token: 0x060009ED RID: 2541 RVA: 0x0002E780 File Offset: 0x0002C980
				public unsafe virtual Object System.Collections.IEnumerator.Current
				{
					[CallerCount(18)]
					[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugHandler.DebugRenderPassEnumerable.Enumerator.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
					}
				}

				// Token: 0x060009EE RID: 2542 RVA: 0x0002E7D8 File Offset: 0x0002C9D8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 728768, XrefRangeEnd = 728771, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe Enumerator(DebugHandler debugHandler, ScriptableRenderContext context, CommandBuffer commandBuffer)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugHandler.DebugRenderPassEnumerable.Enumerator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(debugHandler);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref context;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(commandBuffer);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugHandler.DebugRenderPassEnumerable.Enumerator.NativeMethodInfoPtr__ctor_Public_Void_DebugHandler_ScriptableRenderContext_CommandBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060009EF RID: 2543 RVA: 0x0002E868 File Offset: 0x0002CA68
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 728771, XrefRangeEnd = 728788, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual bool MoveNext()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugHandler.DebugRenderPassEnumerable.Enumerator.NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060009F0 RID: 2544 RVA: 0x0002E8B8 File Offset: 0x0002CAB8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 728788, XrefRangeEnd = 728790, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual void Reset()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugHandler.DebugRenderPassEnumerable.Enumerator.NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060009F1 RID: 2545 RVA: 0x0002E8FC File Offset: 0x0002CAFC
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 728790, XrefRangeEnd = 728791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual void Dispose()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugHandler.DebugRenderPassEnumerable.Enumerator.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060009F2 RID: 2546 RVA: 0x0002E940 File Offset: 0x0002CB40
				// Note: this type is marked as 'beforefieldinit'.
				static Enumerator()
				{
					Il2CppClassPointerStore<DebugHandler.DebugRenderPassEnumerable.Enumerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugHandler.DebugRenderPassEnumerable>.NativeClassPtr, "Enumerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugHandler.DebugRenderPassEnumerable.Enumerator>.NativeClassPtr);
					DebugHandler.DebugRenderPassEnumerable.Enumerator.NativeFieldInfoPtr_m_DebugHandler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugHandler.DebugRenderPassEnumerable.Enumerator>.NativeClassPtr, "m_DebugHandler");
					DebugHandler.DebugRenderPassEnumerable.Enumerator.NativeFieldInfoPtr_m_Context = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugHandler.DebugRenderPassEnumerable.Enumerator>.NativeClassPtr, "m_Context");
					DebugHandler.DebugRenderPassEnumerable.Enumerator.NativeFieldInfoPtr_m_CommandBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugHandler.DebugRenderPassEnumerable.Enumerator>.NativeClassPtr, "m_CommandBuffer");
					DebugHandler.DebugRenderPassEnumerable.Enumerator.NativeFieldInfoPtr_m_NumIterations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugHandler.DebugRenderPassEnumerable.Enumerator>.NativeClassPtr, "m_NumIterations");
					DebugHandler.DebugRenderPassEnumerable.Enumerator.NativeFieldInfoPtr_m_Index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugHandler.DebugRenderPassEnumerable.Enumerator>.NativeClassPtr, "m_Index");
					DebugHandler.DebugRenderPassEnumerable.Enumerator.NativeFieldInfoPtr_field_Private_DebugRenderSetup_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugHandler.DebugRenderPassEnumerable.Enumerator>.NativeClassPtr, "<Current>k__BackingField");
					DebugHandler.DebugRenderPassEnumerable.Enumerator.NativeMethodInfoPtr_get_Current_Public_Virtual_Final_New_get_DebugRenderSetup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugHandler.DebugRenderPassEnumerable.Enumerator>.NativeClassPtr, 100664326);
					DebugHandler.DebugRenderPassEnumerable.Enumerator.NativeMethodInfoPtr_set_Current_Private_set_Void_DebugRenderSetup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugHandler.DebugRenderPassEnumerable.Enumerator>.NativeClassPtr, 100664327);
					DebugHandler.DebugRenderPassEnumerable.Enumerator.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugHandler.DebugRenderPassEnumerable.Enumerator>.NativeClassPtr, 100664328);
					DebugHandler.DebugRenderPassEnumerable.Enumerator.NativeMethodInfoPtr__ctor_Public_Void_DebugHandler_ScriptableRenderContext_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugHandler.DebugRenderPassEnumerable.Enumerator>.NativeClassPtr, 100664329);
					DebugHandler.DebugRenderPassEnumerable.Enumerator.NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugHandler.DebugRenderPassEnumerable.Enumerator>.NativeClassPtr, 100664330);
					DebugHandler.DebugRenderPassEnumerable.Enumerator.NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugHandler.DebugRenderPassEnumerable.Enumerator>.NativeClassPtr, 100664331);
					DebugHandler.DebugRenderPassEnumerable.Enumerator.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugHandler.DebugRenderPassEnumerable.Enumerator>.NativeClassPtr, 100664332);
				}

				// Token: 0x060009F3 RID: 2547 RVA: 0x00003CC3 File Offset: 0x00001EC3
				public Enumerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000380 RID: 896
				// (get) Token: 0x060009F4 RID: 2548 RVA: 0x0002EA70 File Offset: 0x0002CC70
				// (set) Token: 0x060009F5 RID: 2549 RVA: 0x0002EAA4 File Offset: 0x0002CCA4
				public unsafe DebugHandler m_DebugHandler
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugHandler.DebugRenderPassEnumerable.Enumerator.NativeFieldInfoPtr_m_DebugHandler);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugHandler>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugHandler.DebugRenderPassEnumerable.Enumerator.NativeFieldInfoPtr_m_DebugHandler), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000381 RID: 897
				// (get) Token: 0x060009F6 RID: 2550 RVA: 0x0002EACC File Offset: 0x0002CCCC
				// (set) Token: 0x060009F7 RID: 2551 RVA: 0x0002EAF4 File Offset: 0x0002CCF4
				public unsafe ScriptableRenderContext m_Context
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugHandler.DebugRenderPassEnumerable.Enumerator.NativeFieldInfoPtr_m_Context);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugHandler.DebugRenderPassEnumerable.Enumerator.NativeFieldInfoPtr_m_Context)) = value;
					}
				}

				// Token: 0x17000382 RID: 898
				// (get) Token: 0x060009F8 RID: 2552 RVA: 0x0002EB18 File Offset: 0x0002CD18
				// (set) Token: 0x060009F9 RID: 2553 RVA: 0x0002EB4C File Offset: 0x0002CD4C
				public unsafe CommandBuffer m_CommandBuffer
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugHandler.DebugRenderPassEnumerable.Enumerator.NativeFieldInfoPtr_m_CommandBuffer);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<CommandBuffer>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugHandler.DebugRenderPassEnumerable.Enumerator.NativeFieldInfoPtr_m_CommandBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000383 RID: 899
				// (get) Token: 0x060009FA RID: 2554 RVA: 0x0002EB74 File Offset: 0x0002CD74
				// (set) Token: 0x060009FB RID: 2555 RVA: 0x0002EB9C File Offset: 0x0002CD9C
				public unsafe int m_NumIterations
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugHandler.DebugRenderPassEnumerable.Enumerator.NativeFieldInfoPtr_m_NumIterations);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugHandler.DebugRenderPassEnumerable.Enumerator.NativeFieldInfoPtr_m_NumIterations)) = value;
					}
				}

				// Token: 0x17000384 RID: 900
				// (get) Token: 0x060009FC RID: 2556 RVA: 0x0002EBC0 File Offset: 0x0002CDC0
				// (set) Token: 0x060009FD RID: 2557 RVA: 0x0002EBE8 File Offset: 0x0002CDE8
				public unsafe int m_Index
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugHandler.DebugRenderPassEnumerable.Enumerator.NativeFieldInfoPtr_m_Index);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugHandler.DebugRenderPassEnumerable.Enumerator.NativeFieldInfoPtr_m_Index)) = value;
					}
				}

				// Token: 0x17000385 RID: 901
				// (get) Token: 0x060009FE RID: 2558 RVA: 0x0002EC0C File Offset: 0x0002CE0C
				// (set) Token: 0x060009FF RID: 2559 RVA: 0x0002EC40 File Offset: 0x0002CE40
				public unsafe DebugRenderSetup field_Private_DebugRenderSetup_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugHandler.DebugRenderPassEnumerable.Enumerator.NativeFieldInfoPtr_field_Private_DebugRenderSetup_0);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugRenderSetup>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugHandler.DebugRenderPassEnumerable.Enumerator.NativeFieldInfoPtr_field_Private_DebugRenderSetup_0), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x0400076F RID: 1903
				private static readonly IntPtr NativeFieldInfoPtr_m_DebugHandler;

				// Token: 0x04000770 RID: 1904
				private static readonly IntPtr NativeFieldInfoPtr_m_Context;

				// Token: 0x04000771 RID: 1905
				private static readonly IntPtr NativeFieldInfoPtr_m_CommandBuffer;

				// Token: 0x04000772 RID: 1906
				private static readonly IntPtr NativeFieldInfoPtr_m_NumIterations;

				// Token: 0x04000773 RID: 1907
				private static readonly IntPtr NativeFieldInfoPtr_m_Index;

				// Token: 0x04000774 RID: 1908
				private static readonly IntPtr NativeFieldInfoPtr_field_Private_DebugRenderSetup_0;

				// Token: 0x04000775 RID: 1909
				private static readonly IntPtr NativeMethodInfoPtr_get_Current_Public_Virtual_Final_New_get_DebugRenderSetup_0;

				// Token: 0x04000776 RID: 1910
				private static readonly IntPtr NativeMethodInfoPtr_set_Current_Private_set_Void_DebugRenderSetup_0;

				// Token: 0x04000777 RID: 1911
				private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

				// Token: 0x04000778 RID: 1912
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DebugHandler_ScriptableRenderContext_CommandBuffer_0;

				// Token: 0x04000779 RID: 1913
				private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0;

				// Token: 0x0400077A RID: 1914
				private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0;

				// Token: 0x0400077B RID: 1915
				private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;
			}
		}

		// Token: 0x020000A9 RID: 169
		public sealed class DrawFunction : MulticastDelegate
		{
			// Token: 0x06000A00 RID: 2560 RVA: 0x0002EC68 File Offset: 0x0002CE68
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 728806, RefRangeEnd = 728809, XrefRangeStart = 728800, XrefRangeEnd = 728806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DrawFunction(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugHandler.DrawFunction>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugHandler.DrawFunction.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A01 RID: 2561 RVA: 0x0002ECE0 File Offset: 0x0002CEE0
			[CallerCount(0)]
			public unsafe void Invoke(ScriptableRenderContext context, ref RenderingData renderingData, ref DrawingSettings drawingSettings, ref FilteringSettings filteringSettings, ref RenderStateBlock renderStateBlock)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref context;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &drawingSettings;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &filteringSettings;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &renderStateBlock;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugHandler.DrawFunction.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ScriptableRenderContext_byref_RenderingData_byref_DrawingSettings_byref_FilteringSettings_byref_RenderStateBlock_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A02 RID: 2562 RVA: 0x0002ED8C File Offset: 0x0002CF8C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 728809, XrefRangeEnd = 728825, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(ScriptableRenderContext context, ref RenderingData renderingData, ref DrawingSettings drawingSettings, ref FilteringSettings filteringSettings, ref RenderStateBlock renderStateBlock, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref context;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &drawingSettings;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &filteringSettings;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &renderStateBlock;
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugHandler.DrawFunction.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_ScriptableRenderContext_byref_RenderingData_byref_DrawingSettings_byref_FilteringSettings_byref_RenderStateBlock_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x06000A03 RID: 2563 RVA: 0x0002EE7C File Offset: 0x0002D07C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 728825, XrefRangeEnd = 728826, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(ref RenderingData renderingData, ref DrawingSettings drawingSettings, ref FilteringSettings filteringSettings, ref RenderStateBlock renderStateBlock, IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &drawingSettings;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &filteringSettings;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &renderStateBlock;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugHandler.DrawFunction.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_byref_RenderingData_byref_DrawingSettings_byref_FilteringSettings_byref_RenderStateBlock_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A04 RID: 2564 RVA: 0x0002EF2C File Offset: 0x0002D12C
			// Note: this type is marked as 'beforefieldinit'.
			static DrawFunction()
			{
				Il2CppClassPointerStore<DebugHandler.DrawFunction>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugHandler>.NativeClassPtr, "DrawFunction");
				DebugHandler.DrawFunction.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugHandler.DrawFunction>.NativeClassPtr, 100664333);
				DebugHandler.DrawFunction.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ScriptableRenderContext_byref_RenderingData_byref_DrawingSettings_byref_FilteringSettings_byref_RenderStateBlock_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugHandler.DrawFunction>.NativeClassPtr, 100664334);
				DebugHandler.DrawFunction.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_ScriptableRenderContext_byref_RenderingData_byref_DrawingSettings_byref_FilteringSettings_byref_RenderStateBlock_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugHandler.DrawFunction>.NativeClassPtr, 100664335);
				DebugHandler.DrawFunction.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_byref_RenderingData_byref_DrawingSettings_byref_FilteringSettings_byref_RenderStateBlock_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugHandler.DrawFunction>.NativeClassPtr, 100664336);
			}

			// Token: 0x06000A05 RID: 2565 RVA: 0x0002EF9D File Offset: 0x0002D19D
			public DrawFunction(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400077C RID: 1916
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0400077D RID: 1917
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ScriptableRenderContext_byref_RenderingData_byref_DrawingSettings_byref_FilteringSettings_byref_RenderStateBlock_0;

			// Token: 0x0400077E RID: 1918
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_ScriptableRenderContext_byref_RenderingData_byref_DrawingSettings_byref_FilteringSettings_byref_RenderStateBlock_AsyncCallback_Object_0;

			// Token: 0x0400077F RID: 1919
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_byref_RenderingData_byref_DrawingSettings_byref_FilteringSettings_byref_RenderStateBlock_IAsyncResult_0;
		}
	}
}
