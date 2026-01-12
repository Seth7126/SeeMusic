using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000091 RID: 145
	public class DebugDisplaySettingsRendering : Object
	{
		// Token: 0x17000319 RID: 793
		// (get) Token: 0x0600088A RID: 2186 RVA: 0x00028BA4 File Offset: 0x00026DA4
		// (set) Token: 0x0600088B RID: 2187 RVA: 0x00028BF4 File Offset: 0x00026DF4
		public unsafe DebugDisplaySettingsRendering.WireframeMode wireframeMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.NativeMethodInfoPtr_get_wireframeMode_Private_get_WireframeMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.NativeMethodInfoPtr_set_wireframeMode_Private_set_Void_WireframeMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x0600088C RID: 2188 RVA: 0x00028C48 File Offset: 0x00026E48
		// (set) Token: 0x0600088D RID: 2189 RVA: 0x00028C98 File Offset: 0x00026E98
		public unsafe bool overdraw
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.NativeMethodInfoPtr_get_overdraw_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.NativeMethodInfoPtr_set_overdraw_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600088E RID: 2190 RVA: 0x00028CEC File Offset: 0x00026EEC
		[CallerCount(0)]
		public unsafe void UpdateDebugSceneOverrideMode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.NativeMethodInfoPtr_UpdateDebugSceneOverrideMode_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x0600088F RID: 2191 RVA: 0x00028D30 File Offset: 0x00026F30
		// (set) Token: 0x06000890 RID: 2192 RVA: 0x00028D80 File Offset: 0x00026F80
		public unsafe DebugFullScreenMode debugFullScreenMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.NativeMethodInfoPtr_get_debugFullScreenMode_Internal_get_DebugFullScreenMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 29394, RefRangeEnd = 29396, XrefRangeStart = 29394, XrefRangeEnd = 29396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.NativeMethodInfoPtr_set_debugFullScreenMode_Private_set_Void_DebugFullScreenMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x06000891 RID: 2193 RVA: 0x00028DD4 File Offset: 0x00026FD4
		// (set) Token: 0x06000892 RID: 2194 RVA: 0x00028E24 File Offset: 0x00027024
		public unsafe int debugFullScreenModeOutputSizeScreenPercent
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.NativeMethodInfoPtr_get_debugFullScreenModeOutputSizeScreenPercent_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.NativeMethodInfoPtr_set_debugFullScreenModeOutputSizeScreenPercent_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06000893 RID: 2195 RVA: 0x00028E78 File Offset: 0x00027078
		// (set) Token: 0x06000894 RID: 2196 RVA: 0x00028EC8 File Offset: 0x000270C8
		public unsafe DebugSceneOverrideMode debugSceneOverrideMode
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.NativeMethodInfoPtr_get_debugSceneOverrideMode_Internal_get_DebugSceneOverrideMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.NativeMethodInfoPtr_set_debugSceneOverrideMode_Private_set_Void_DebugSceneOverrideMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x06000895 RID: 2197 RVA: 0x00028F1C File Offset: 0x0002711C
		// (set) Token: 0x06000896 RID: 2198 RVA: 0x00028F6C File Offset: 0x0002716C
		public unsafe DebugMipInfoMode debugMipInfoMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.NativeMethodInfoPtr_get_debugMipInfoMode_Internal_get_DebugMipInfoMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.NativeMethodInfoPtr_set_debugMipInfoMode_Private_set_Void_DebugMipInfoMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x06000897 RID: 2199 RVA: 0x00028FC0 File Offset: 0x000271C0
		// (set) Token: 0x06000898 RID: 2200 RVA: 0x00029010 File Offset: 0x00027210
		public unsafe DebugPostProcessingMode debugPostProcessingMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.NativeMethodInfoPtr_get_debugPostProcessingMode_Internal_get_DebugPostProcessingMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.NativeMethodInfoPtr_set_debugPostProcessingMode_Private_set_Void_DebugPostProcessingMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x06000899 RID: 2201 RVA: 0x00029064 File Offset: 0x00027264
		// (set) Token: 0x0600089A RID: 2202 RVA: 0x000290B4 File Offset: 0x000272B4
		public unsafe bool enableMsaa
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.NativeMethodInfoPtr_get_enableMsaa_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.NativeMethodInfoPtr_set_enableMsaa_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x0600089B RID: 2203 RVA: 0x00029108 File Offset: 0x00027308
		// (set) Token: 0x0600089C RID: 2204 RVA: 0x00029158 File Offset: 0x00027358
		public unsafe bool enableHDR
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.NativeMethodInfoPtr_get_enableHDR_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.NativeMethodInfoPtr_set_enableHDR_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x0600089D RID: 2205 RVA: 0x000291AC File Offset: 0x000273AC
		// (set) Token: 0x0600089E RID: 2206 RVA: 0x000291FC File Offset: 0x000273FC
		public unsafe DebugValidationMode validationMode
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 124166, RefRangeEnd = 124167, XrefRangeStart = 124166, XrefRangeEnd = 124167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.NativeMethodInfoPtr_get_validationMode_Internal_get_DebugValidationMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 498370, RefRangeEnd = 498371, XrefRangeStart = 498370, XrefRangeEnd = 498371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.NativeMethodInfoPtr_set_validationMode_Private_set_Void_DebugValidationMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x0600089F RID: 2207 RVA: 0x00029250 File Offset: 0x00027450
		// (set) Token: 0x060008A0 RID: 2208 RVA: 0x000292A0 File Offset: 0x000274A0
		public unsafe PixelValidationChannels validationChannels
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 54349, RefRangeEnd = 54350, XrefRangeStart = 54349, XrefRangeEnd = 54350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.NativeMethodInfoPtr_get_validationChannels_Internal_get_PixelValidationChannels_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.NativeMethodInfoPtr_set_validationChannels_Private_set_Void_PixelValidationChannels_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x060008A1 RID: 2209 RVA: 0x000292F4 File Offset: 0x000274F4
		// (set) Token: 0x060008A2 RID: 2210 RVA: 0x00029344 File Offset: 0x00027544
		public unsafe float ValidationRangeMin
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.NativeMethodInfoPtr_get_ValidationRangeMin_Internal_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 485537, RefRangeEnd = 485542, XrefRangeStart = 485537, XrefRangeEnd = 485542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.NativeMethodInfoPtr_set_ValidationRangeMin_Private_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x060008A3 RID: 2211 RVA: 0x00029398 File Offset: 0x00027598
		// (set) Token: 0x060008A4 RID: 2212 RVA: 0x000293E8 File Offset: 0x000275E8
		public unsafe float ValidationRangeMax
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.NativeMethodInfoPtr_get_ValidationRangeMax_Internal_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 485546, RefRangeEnd = 485547, XrefRangeStart = 485546, XrefRangeEnd = 485547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.NativeMethodInfoPtr_set_ValidationRangeMax_Private_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x060008A5 RID: 2213 RVA: 0x0002943C File Offset: 0x0002763C
		public unsafe virtual bool AreAnySettingsActive
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.NativeMethodInfoPtr_get_AreAnySettingsActive_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x060008A6 RID: 2214 RVA: 0x0002948C File Offset: 0x0002768C
		public unsafe virtual bool IsPostProcessingAllowed
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.NativeMethodInfoPtr_get_IsPostProcessingAllowed_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x060008A7 RID: 2215 RVA: 0x000294DC File Offset: 0x000276DC
		public unsafe virtual bool IsLightingActive
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.NativeMethodInfoPtr_get_IsLightingActive_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060008A8 RID: 2216 RVA: 0x0002952C File Offset: 0x0002772C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 728640, XrefRangeEnd = 728641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool TryGetScreenClearColor(ref Color color)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &color;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.NativeMethodInfoPtr_TryGetScreenClearColor_Public_Virtual_Final_New_Boolean_byref_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x00029590 File Offset: 0x00027790
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 728641, XrefRangeEnd = 728645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IDebugDisplaySettingsPanelDisposable CreatePanel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.NativeMethodInfoPtr_CreatePanel_Public_Virtual_Final_New_IDebugDisplaySettingsPanelDisposable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDebugDisplaySettingsPanelDisposable>(intPtr3) : null;
		}

		// Token: 0x060008AA RID: 2218 RVA: 0x000295E8 File Offset: 0x000277E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 728645, XrefRangeEnd = 728646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DebugDisplaySettingsRendering()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008AB RID: 2219 RVA: 0x00029634 File Offset: 0x00027834
		// Note: this type is marked as 'beforefieldinit'.
		static DebugDisplaySettingsRendering()
		{
			Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "DebugDisplaySettingsRendering");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr);
			DebugDisplaySettingsRendering.NativeFieldInfoPtr_m_WireframeMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, "m_WireframeMode");
			DebugDisplaySettingsRendering.NativeFieldInfoPtr_m_Overdraw = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, "m_Overdraw");
			DebugDisplaySettingsRendering.NativeFieldInfoPtr_field_Private_DebugFullScreenMode_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, "<debugFullScreenMode>k__BackingField");
			DebugDisplaySettingsRendering.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, "<debugFullScreenModeOutputSizeScreenPercent>k__BackingField");
			DebugDisplaySettingsRendering.NativeFieldInfoPtr_field_Private_DebugSceneOverrideMode_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, "<debugSceneOverrideMode>k__BackingField");
			DebugDisplaySettingsRendering.NativeFieldInfoPtr_field_Private_DebugMipInfoMode_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, "<debugMipInfoMode>k__BackingField");
			DebugDisplaySettingsRendering.NativeFieldInfoPtr_field_Private_DebugPostProcessingMode_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, "<debugPostProcessingMode>k__BackingField");
			DebugDisplaySettingsRendering.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, "<enableMsaa>k__BackingField");
			DebugDisplaySettingsRendering.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, "<enableHDR>k__BackingField");
			DebugDisplaySettingsRendering.NativeFieldInfoPtr_field_Private_DebugValidationMode_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, "<validationMode>k__BackingField");
			DebugDisplaySettingsRendering.NativeFieldInfoPtr_field_Private_PixelValidationChannels_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, "<validationChannels>k__BackingField");
			DebugDisplaySettingsRendering.NativeFieldInfoPtr_field_Private_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, "<ValidationRangeMin>k__BackingField");
			DebugDisplaySettingsRendering.NativeFieldInfoPtr_field_Private_Single_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, "<ValidationRangeMax>k__BackingField");
			DebugDisplaySettingsRendering.NativeMethodInfoPtr_get_wireframeMode_Private_get_WireframeMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, 100664190);
			DebugDisplaySettingsRendering.NativeMethodInfoPtr_set_wireframeMode_Private_set_Void_WireframeMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, 100664191);
			DebugDisplaySettingsRendering.NativeMethodInfoPtr_get_overdraw_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, 100664192);
			DebugDisplaySettingsRendering.NativeMethodInfoPtr_set_overdraw_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, 100664193);
			DebugDisplaySettingsRendering.NativeMethodInfoPtr_UpdateDebugSceneOverrideMode_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, 100664194);
			DebugDisplaySettingsRendering.NativeMethodInfoPtr_get_debugFullScreenMode_Internal_get_DebugFullScreenMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, 100664195);
			DebugDisplaySettingsRendering.NativeMethodInfoPtr_set_debugFullScreenMode_Private_set_Void_DebugFullScreenMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, 100664196);
			DebugDisplaySettingsRendering.NativeMethodInfoPtr_get_debugFullScreenModeOutputSizeScreenPercent_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, 100664197);
			DebugDisplaySettingsRendering.NativeMethodInfoPtr_set_debugFullScreenModeOutputSizeScreenPercent_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, 100664198);
			DebugDisplaySettingsRendering.NativeMethodInfoPtr_get_debugSceneOverrideMode_Internal_get_DebugSceneOverrideMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, 100664199);
			DebugDisplaySettingsRendering.NativeMethodInfoPtr_set_debugSceneOverrideMode_Private_set_Void_DebugSceneOverrideMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, 100664200);
			DebugDisplaySettingsRendering.NativeMethodInfoPtr_get_debugMipInfoMode_Internal_get_DebugMipInfoMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, 100664201);
			DebugDisplaySettingsRendering.NativeMethodInfoPtr_set_debugMipInfoMode_Private_set_Void_DebugMipInfoMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, 100664202);
			DebugDisplaySettingsRendering.NativeMethodInfoPtr_get_debugPostProcessingMode_Internal_get_DebugPostProcessingMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, 100664203);
			DebugDisplaySettingsRendering.NativeMethodInfoPtr_set_debugPostProcessingMode_Private_set_Void_DebugPostProcessingMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, 100664204);
			DebugDisplaySettingsRendering.NativeMethodInfoPtr_get_enableMsaa_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, 100664205);
			DebugDisplaySettingsRendering.NativeMethodInfoPtr_set_enableMsaa_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, 100664206);
			DebugDisplaySettingsRendering.NativeMethodInfoPtr_get_enableHDR_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, 100664207);
			DebugDisplaySettingsRendering.NativeMethodInfoPtr_set_enableHDR_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, 100664208);
			DebugDisplaySettingsRendering.NativeMethodInfoPtr_get_validationMode_Internal_get_DebugValidationMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, 100664209);
			DebugDisplaySettingsRendering.NativeMethodInfoPtr_set_validationMode_Private_set_Void_DebugValidationMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, 100664210);
			DebugDisplaySettingsRendering.NativeMethodInfoPtr_get_validationChannels_Internal_get_PixelValidationChannels_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, 100664211);
			DebugDisplaySettingsRendering.NativeMethodInfoPtr_set_validationChannels_Private_set_Void_PixelValidationChannels_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, 100664212);
			DebugDisplaySettingsRendering.NativeMethodInfoPtr_get_ValidationRangeMin_Internal_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, 100664213);
			DebugDisplaySettingsRendering.NativeMethodInfoPtr_set_ValidationRangeMin_Private_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, 100664214);
			DebugDisplaySettingsRendering.NativeMethodInfoPtr_get_ValidationRangeMax_Internal_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, 100664215);
			DebugDisplaySettingsRendering.NativeMethodInfoPtr_set_ValidationRangeMax_Private_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, 100664216);
			DebugDisplaySettingsRendering.NativeMethodInfoPtr_get_AreAnySettingsActive_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, 100664217);
			DebugDisplaySettingsRendering.NativeMethodInfoPtr_get_IsPostProcessingAllowed_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, 100664218);
			DebugDisplaySettingsRendering.NativeMethodInfoPtr_get_IsLightingActive_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, 100664219);
			DebugDisplaySettingsRendering.NativeMethodInfoPtr_TryGetScreenClearColor_Public_Virtual_Final_New_Boolean_byref_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, 100664220);
			DebugDisplaySettingsRendering.NativeMethodInfoPtr_CreatePanel_Public_Virtual_Final_New_IDebugDisplaySettingsPanelDisposable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, 100664221);
			DebugDisplaySettingsRendering.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, 100664222);
		}

		// Token: 0x060008AC RID: 2220 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public DebugDisplaySettingsRendering(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x060008AD RID: 2221 RVA: 0x000299FC File Offset: 0x00027BFC
		// (set) Token: 0x060008AE RID: 2222 RVA: 0x00029A24 File Offset: 0x00027C24
		public unsafe DebugDisplaySettingsRendering.WireframeMode m_WireframeMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.NativeFieldInfoPtr_m_WireframeMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.NativeFieldInfoPtr_m_WireframeMode)) = value;
			}
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x060008AF RID: 2223 RVA: 0x00029A48 File Offset: 0x00027C48
		// (set) Token: 0x060008B0 RID: 2224 RVA: 0x00029A70 File Offset: 0x00027C70
		public unsafe bool m_Overdraw
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.NativeFieldInfoPtr_m_Overdraw);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.NativeFieldInfoPtr_m_Overdraw)) = value;
			}
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x060008B1 RID: 2225 RVA: 0x00029A94 File Offset: 0x00027C94
		// (set) Token: 0x060008B2 RID: 2226 RVA: 0x00029ABC File Offset: 0x00027CBC
		public unsafe DebugFullScreenMode field_Private_DebugFullScreenMode_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.NativeFieldInfoPtr_field_Private_DebugFullScreenMode_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.NativeFieldInfoPtr_field_Private_DebugFullScreenMode_0)) = value;
			}
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x060008B3 RID: 2227 RVA: 0x00029AE0 File Offset: 0x00027CE0
		// (set) Token: 0x060008B4 RID: 2228 RVA: 0x00029B08 File Offset: 0x00027D08
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x060008B5 RID: 2229 RVA: 0x00029B2C File Offset: 0x00027D2C
		// (set) Token: 0x060008B6 RID: 2230 RVA: 0x00029B54 File Offset: 0x00027D54
		public unsafe DebugSceneOverrideMode field_Private_DebugSceneOverrideMode_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.NativeFieldInfoPtr_field_Private_DebugSceneOverrideMode_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.NativeFieldInfoPtr_field_Private_DebugSceneOverrideMode_0)) = value;
			}
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x060008B7 RID: 2231 RVA: 0x00029B78 File Offset: 0x00027D78
		// (set) Token: 0x060008B8 RID: 2232 RVA: 0x00029BA0 File Offset: 0x00027DA0
		public unsafe DebugMipInfoMode field_Private_DebugMipInfoMode_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.NativeFieldInfoPtr_field_Private_DebugMipInfoMode_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.NativeFieldInfoPtr_field_Private_DebugMipInfoMode_0)) = value;
			}
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x060008B9 RID: 2233 RVA: 0x00029BC4 File Offset: 0x00027DC4
		// (set) Token: 0x060008BA RID: 2234 RVA: 0x00029BEC File Offset: 0x00027DEC
		public unsafe DebugPostProcessingMode field_Private_DebugPostProcessingMode_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.NativeFieldInfoPtr_field_Private_DebugPostProcessingMode_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.NativeFieldInfoPtr_field_Private_DebugPostProcessingMode_0)) = value;
			}
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x060008BB RID: 2235 RVA: 0x00029C10 File Offset: 0x00027E10
		// (set) Token: 0x060008BC RID: 2236 RVA: 0x00029C38 File Offset: 0x00027E38
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x060008BD RID: 2237 RVA: 0x00029C5C File Offset: 0x00027E5C
		// (set) Token: 0x060008BE RID: 2238 RVA: 0x00029C84 File Offset: 0x00027E84
		public unsafe bool field_Private_Boolean_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.NativeFieldInfoPtr_field_Private_Boolean_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
			}
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x060008BF RID: 2239 RVA: 0x00029CA8 File Offset: 0x00027EA8
		// (set) Token: 0x060008C0 RID: 2240 RVA: 0x00029CD0 File Offset: 0x00027ED0
		public unsafe DebugValidationMode field_Private_DebugValidationMode_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.NativeFieldInfoPtr_field_Private_DebugValidationMode_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.NativeFieldInfoPtr_field_Private_DebugValidationMode_0)) = value;
			}
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x060008C1 RID: 2241 RVA: 0x00029CF4 File Offset: 0x00027EF4
		// (set) Token: 0x060008C2 RID: 2242 RVA: 0x00029D1C File Offset: 0x00027F1C
		public unsafe PixelValidationChannels field_Private_PixelValidationChannels_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.NativeFieldInfoPtr_field_Private_PixelValidationChannels_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.NativeFieldInfoPtr_field_Private_PixelValidationChannels_0)) = value;
			}
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x060008C3 RID: 2243 RVA: 0x00029D40 File Offset: 0x00027F40
		// (set) Token: 0x060008C4 RID: 2244 RVA: 0x00029D68 File Offset: 0x00027F68
		public unsafe float field_Private_Single_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.NativeFieldInfoPtr_field_Private_Single_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.NativeFieldInfoPtr_field_Private_Single_0)) = value;
			}
		}

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x060008C5 RID: 2245 RVA: 0x00029D8C File Offset: 0x00027F8C
		// (set) Token: 0x060008C6 RID: 2246 RVA: 0x00029DB4 File Offset: 0x00027FB4
		public unsafe float field_Private_Single_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.NativeFieldInfoPtr_field_Private_Single_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.NativeFieldInfoPtr_field_Private_Single_1)) = value;
			}
		}

		// Token: 0x0400068D RID: 1677
		private static readonly IntPtr NativeFieldInfoPtr_m_WireframeMode;

		// Token: 0x0400068E RID: 1678
		private static readonly IntPtr NativeFieldInfoPtr_m_Overdraw;

		// Token: 0x0400068F RID: 1679
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_DebugFullScreenMode_0;

		// Token: 0x04000690 RID: 1680
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04000691 RID: 1681
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_DebugSceneOverrideMode_0;

		// Token: 0x04000692 RID: 1682
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_DebugMipInfoMode_0;

		// Token: 0x04000693 RID: 1683
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_DebugPostProcessingMode_0;

		// Token: 0x04000694 RID: 1684
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04000695 RID: 1685
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

		// Token: 0x04000696 RID: 1686
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_DebugValidationMode_0;

		// Token: 0x04000697 RID: 1687
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_PixelValidationChannels_0;

		// Token: 0x04000698 RID: 1688
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_0;

		// Token: 0x04000699 RID: 1689
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_1;

		// Token: 0x0400069A RID: 1690
		private static readonly IntPtr NativeMethodInfoPtr_get_wireframeMode_Private_get_WireframeMode_0;

		// Token: 0x0400069B RID: 1691
		private static readonly IntPtr NativeMethodInfoPtr_set_wireframeMode_Private_set_Void_WireframeMode_0;

		// Token: 0x0400069C RID: 1692
		private static readonly IntPtr NativeMethodInfoPtr_get_overdraw_Private_get_Boolean_0;

		// Token: 0x0400069D RID: 1693
		private static readonly IntPtr NativeMethodInfoPtr_set_overdraw_Private_set_Void_Boolean_0;

		// Token: 0x0400069E RID: 1694
		private static readonly IntPtr NativeMethodInfoPtr_UpdateDebugSceneOverrideMode_Private_Void_0;

		// Token: 0x0400069F RID: 1695
		private static readonly IntPtr NativeMethodInfoPtr_get_debugFullScreenMode_Internal_get_DebugFullScreenMode_0;

		// Token: 0x040006A0 RID: 1696
		private static readonly IntPtr NativeMethodInfoPtr_set_debugFullScreenMode_Private_set_Void_DebugFullScreenMode_0;

		// Token: 0x040006A1 RID: 1697
		private static readonly IntPtr NativeMethodInfoPtr_get_debugFullScreenModeOutputSizeScreenPercent_Internal_get_Int32_0;

		// Token: 0x040006A2 RID: 1698
		private static readonly IntPtr NativeMethodInfoPtr_set_debugFullScreenModeOutputSizeScreenPercent_Private_set_Void_Int32_0;

		// Token: 0x040006A3 RID: 1699
		private static readonly IntPtr NativeMethodInfoPtr_get_debugSceneOverrideMode_Internal_get_DebugSceneOverrideMode_0;

		// Token: 0x040006A4 RID: 1700
		private static readonly IntPtr NativeMethodInfoPtr_set_debugSceneOverrideMode_Private_set_Void_DebugSceneOverrideMode_0;

		// Token: 0x040006A5 RID: 1701
		private static readonly IntPtr NativeMethodInfoPtr_get_debugMipInfoMode_Internal_get_DebugMipInfoMode_0;

		// Token: 0x040006A6 RID: 1702
		private static readonly IntPtr NativeMethodInfoPtr_set_debugMipInfoMode_Private_set_Void_DebugMipInfoMode_0;

		// Token: 0x040006A7 RID: 1703
		private static readonly IntPtr NativeMethodInfoPtr_get_debugPostProcessingMode_Internal_get_DebugPostProcessingMode_0;

		// Token: 0x040006A8 RID: 1704
		private static readonly IntPtr NativeMethodInfoPtr_set_debugPostProcessingMode_Private_set_Void_DebugPostProcessingMode_0;

		// Token: 0x040006A9 RID: 1705
		private static readonly IntPtr NativeMethodInfoPtr_get_enableMsaa_Internal_get_Boolean_0;

		// Token: 0x040006AA RID: 1706
		private static readonly IntPtr NativeMethodInfoPtr_set_enableMsaa_Private_set_Void_Boolean_0;

		// Token: 0x040006AB RID: 1707
		private static readonly IntPtr NativeMethodInfoPtr_get_enableHDR_Internal_get_Boolean_0;

		// Token: 0x040006AC RID: 1708
		private static readonly IntPtr NativeMethodInfoPtr_set_enableHDR_Private_set_Void_Boolean_0;

		// Token: 0x040006AD RID: 1709
		private static readonly IntPtr NativeMethodInfoPtr_get_validationMode_Internal_get_DebugValidationMode_0;

		// Token: 0x040006AE RID: 1710
		private static readonly IntPtr NativeMethodInfoPtr_set_validationMode_Private_set_Void_DebugValidationMode_0;

		// Token: 0x040006AF RID: 1711
		private static readonly IntPtr NativeMethodInfoPtr_get_validationChannels_Internal_get_PixelValidationChannels_0;

		// Token: 0x040006B0 RID: 1712
		private static readonly IntPtr NativeMethodInfoPtr_set_validationChannels_Private_set_Void_PixelValidationChannels_0;

		// Token: 0x040006B1 RID: 1713
		private static readonly IntPtr NativeMethodInfoPtr_get_ValidationRangeMin_Internal_get_Single_0;

		// Token: 0x040006B2 RID: 1714
		private static readonly IntPtr NativeMethodInfoPtr_set_ValidationRangeMin_Private_set_Void_Single_0;

		// Token: 0x040006B3 RID: 1715
		private static readonly IntPtr NativeMethodInfoPtr_get_ValidationRangeMax_Internal_get_Single_0;

		// Token: 0x040006B4 RID: 1716
		private static readonly IntPtr NativeMethodInfoPtr_set_ValidationRangeMax_Private_set_Void_Single_0;

		// Token: 0x040006B5 RID: 1717
		private static readonly IntPtr NativeMethodInfoPtr_get_AreAnySettingsActive_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x040006B6 RID: 1718
		private static readonly IntPtr NativeMethodInfoPtr_get_IsPostProcessingAllowed_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x040006B7 RID: 1719
		private static readonly IntPtr NativeMethodInfoPtr_get_IsLightingActive_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x040006B8 RID: 1720
		private static readonly IntPtr NativeMethodInfoPtr_TryGetScreenClearColor_Public_Virtual_Final_New_Boolean_byref_Color_0;

		// Token: 0x040006B9 RID: 1721
		private static readonly IntPtr NativeMethodInfoPtr_CreatePanel_Public_Virtual_Final_New_IDebugDisplaySettingsPanelDisposable_0;

		// Token: 0x040006BA RID: 1722
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000092 RID: 146
		public enum WireframeMode
		{
			// Token: 0x040006BC RID: 1724
			None,
			// Token: 0x040006BD RID: 1725
			Wireframe,
			// Token: 0x040006BE RID: 1726
			SolidWireframe,
			// Token: 0x040006BF RID: 1727
			ShadedWireframe
		}

		// Token: 0x02000093 RID: 147
		public static class Strings : Object
		{
			// Token: 0x060008C7 RID: 2247 RVA: 0x00029DD8 File Offset: 0x00027FD8
			// Note: this type is marked as 'beforefieldinit'.
			static Strings()
			{
				Il2CppClassPointerStore<DebugDisplaySettingsRendering.Strings>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, "Strings");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsRendering.Strings>.NativeClassPtr);
				DebugDisplaySettingsRendering.Strings.NativeFieldInfoPtr_RangeValidationSettingsContainerName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering.Strings>.NativeClassPtr, "RangeValidationSettingsContainerName");
				DebugDisplaySettingsRendering.Strings.NativeFieldInfoPtr_MapOverlays = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering.Strings>.NativeClassPtr, "MapOverlays");
				DebugDisplaySettingsRendering.Strings.NativeFieldInfoPtr_MapSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering.Strings>.NativeClassPtr, "MapSize");
				DebugDisplaySettingsRendering.Strings.NativeFieldInfoPtr_AdditionalWireframeModes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering.Strings>.NativeClassPtr, "AdditionalWireframeModes");
				DebugDisplaySettingsRendering.Strings.NativeFieldInfoPtr_WireframeNotSupportedWarning = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering.Strings>.NativeClassPtr, "WireframeNotSupportedWarning");
				DebugDisplaySettingsRendering.Strings.NativeFieldInfoPtr_Overdraw = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering.Strings>.NativeClassPtr, "Overdraw");
				DebugDisplaySettingsRendering.Strings.NativeFieldInfoPtr_PostProcessing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering.Strings>.NativeClassPtr, "PostProcessing");
				DebugDisplaySettingsRendering.Strings.NativeFieldInfoPtr_field_Public_Static_NameAndTooltip_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering.Strings>.NativeClassPtr, "MSAA");
				DebugDisplaySettingsRendering.Strings.NativeFieldInfoPtr_field_Public_Static_NameAndTooltip_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering.Strings>.NativeClassPtr, "HDR");
				DebugDisplaySettingsRendering.Strings.NativeFieldInfoPtr_PixelValidationMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering.Strings>.NativeClassPtr, "PixelValidationMode");
				DebugDisplaySettingsRendering.Strings.NativeFieldInfoPtr_Channels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering.Strings>.NativeClassPtr, "Channels");
				DebugDisplaySettingsRendering.Strings.NativeFieldInfoPtr_ValueRangeMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering.Strings>.NativeClassPtr, "ValueRangeMin");
				DebugDisplaySettingsRendering.Strings.NativeFieldInfoPtr_ValueRangeMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering.Strings>.NativeClassPtr, "ValueRangeMax");
			}

			// Token: 0x060008C8 RID: 2248 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public Strings(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000329 RID: 809
			// (get) Token: 0x060008C9 RID: 2249 RVA: 0x00029F08 File Offset: 0x00028108
			// (set) Token: 0x060008CA RID: 2250 RVA: 0x00029F28 File Offset: 0x00028128
			public unsafe static string RangeValidationSettingsContainerName
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsRendering.Strings.NativeFieldInfoPtr_RangeValidationSettingsContainerName, (void*)(&intPtr));
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsRendering.Strings.NativeFieldInfoPtr_RangeValidationSettingsContainerName, IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700032A RID: 810
			// (get) Token: 0x060008CB RID: 2251 RVA: 0x00029F40 File Offset: 0x00028140
			// (set) Token: 0x060008CC RID: 2252 RVA: 0x00029F83 File Offset: 0x00028183
			public unsafe static DebugUI.Widget.NameAndTooltip MapOverlays
			{
				get
				{
					IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, (UIntPtr)0)];
					IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsRendering.Strings.NativeFieldInfoPtr_MapOverlays, intPtr);
					return new DebugUI.Widget.NameAndTooltip(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, intPtr));
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsRendering.Strings.NativeFieldInfoPtr_MapOverlays, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
				}
			}

			// Token: 0x1700032B RID: 811
			// (get) Token: 0x060008CD RID: 2253 RVA: 0x00029FA0 File Offset: 0x000281A0
			// (set) Token: 0x060008CE RID: 2254 RVA: 0x00029FE3 File Offset: 0x000281E3
			public unsafe static DebugUI.Widget.NameAndTooltip MapSize
			{
				get
				{
					IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, (UIntPtr)0)];
					IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsRendering.Strings.NativeFieldInfoPtr_MapSize, intPtr);
					return new DebugUI.Widget.NameAndTooltip(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, intPtr));
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsRendering.Strings.NativeFieldInfoPtr_MapSize, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
				}
			}

			// Token: 0x1700032C RID: 812
			// (get) Token: 0x060008CF RID: 2255 RVA: 0x0002A000 File Offset: 0x00028200
			// (set) Token: 0x060008D0 RID: 2256 RVA: 0x0002A043 File Offset: 0x00028243
			public unsafe static DebugUI.Widget.NameAndTooltip AdditionalWireframeModes
			{
				get
				{
					IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, (UIntPtr)0)];
					IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsRendering.Strings.NativeFieldInfoPtr_AdditionalWireframeModes, intPtr);
					return new DebugUI.Widget.NameAndTooltip(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, intPtr));
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsRendering.Strings.NativeFieldInfoPtr_AdditionalWireframeModes, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
				}
			}

			// Token: 0x1700032D RID: 813
			// (get) Token: 0x060008D1 RID: 2257 RVA: 0x0002A060 File Offset: 0x00028260
			// (set) Token: 0x060008D2 RID: 2258 RVA: 0x0002A0A3 File Offset: 0x000282A3
			public unsafe static DebugUI.Widget.NameAndTooltip WireframeNotSupportedWarning
			{
				get
				{
					IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, (UIntPtr)0)];
					IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsRendering.Strings.NativeFieldInfoPtr_WireframeNotSupportedWarning, intPtr);
					return new DebugUI.Widget.NameAndTooltip(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, intPtr));
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsRendering.Strings.NativeFieldInfoPtr_WireframeNotSupportedWarning, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
				}
			}

			// Token: 0x1700032E RID: 814
			// (get) Token: 0x060008D3 RID: 2259 RVA: 0x0002A0C0 File Offset: 0x000282C0
			// (set) Token: 0x060008D4 RID: 2260 RVA: 0x0002A103 File Offset: 0x00028303
			public unsafe static DebugUI.Widget.NameAndTooltip Overdraw
			{
				get
				{
					IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, (UIntPtr)0)];
					IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsRendering.Strings.NativeFieldInfoPtr_Overdraw, intPtr);
					return new DebugUI.Widget.NameAndTooltip(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, intPtr));
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsRendering.Strings.NativeFieldInfoPtr_Overdraw, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
				}
			}

			// Token: 0x1700032F RID: 815
			// (get) Token: 0x060008D5 RID: 2261 RVA: 0x0002A120 File Offset: 0x00028320
			// (set) Token: 0x060008D6 RID: 2262 RVA: 0x0002A163 File Offset: 0x00028363
			public unsafe static DebugUI.Widget.NameAndTooltip PostProcessing
			{
				get
				{
					IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, (UIntPtr)0)];
					IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsRendering.Strings.NativeFieldInfoPtr_PostProcessing, intPtr);
					return new DebugUI.Widget.NameAndTooltip(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, intPtr));
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsRendering.Strings.NativeFieldInfoPtr_PostProcessing, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
				}
			}

			// Token: 0x17000330 RID: 816
			// (get) Token: 0x060008D7 RID: 2263 RVA: 0x0002A180 File Offset: 0x00028380
			// (set) Token: 0x060008D8 RID: 2264 RVA: 0x0002A1C3 File Offset: 0x000283C3
			public unsafe static DebugUI.Widget.NameAndTooltip field_Public_Static_NameAndTooltip_0
			{
				get
				{
					IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, (UIntPtr)0)];
					IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsRendering.Strings.NativeFieldInfoPtr_field_Public_Static_NameAndTooltip_0, intPtr);
					return new DebugUI.Widget.NameAndTooltip(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, intPtr));
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsRendering.Strings.NativeFieldInfoPtr_field_Public_Static_NameAndTooltip_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
				}
			}

			// Token: 0x17000331 RID: 817
			// (get) Token: 0x060008D9 RID: 2265 RVA: 0x0002A1E0 File Offset: 0x000283E0
			// (set) Token: 0x060008DA RID: 2266 RVA: 0x0002A223 File Offset: 0x00028423
			public unsafe static DebugUI.Widget.NameAndTooltip field_Public_Static_NameAndTooltip_1
			{
				get
				{
					IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, (UIntPtr)0)];
					IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsRendering.Strings.NativeFieldInfoPtr_field_Public_Static_NameAndTooltip_1, intPtr);
					return new DebugUI.Widget.NameAndTooltip(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, intPtr));
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsRendering.Strings.NativeFieldInfoPtr_field_Public_Static_NameAndTooltip_1, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
				}
			}

			// Token: 0x17000332 RID: 818
			// (get) Token: 0x060008DB RID: 2267 RVA: 0x0002A240 File Offset: 0x00028440
			// (set) Token: 0x060008DC RID: 2268 RVA: 0x0002A283 File Offset: 0x00028483
			public unsafe static DebugUI.Widget.NameAndTooltip PixelValidationMode
			{
				get
				{
					IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, (UIntPtr)0)];
					IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsRendering.Strings.NativeFieldInfoPtr_PixelValidationMode, intPtr);
					return new DebugUI.Widget.NameAndTooltip(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, intPtr));
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsRendering.Strings.NativeFieldInfoPtr_PixelValidationMode, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
				}
			}

			// Token: 0x17000333 RID: 819
			// (get) Token: 0x060008DD RID: 2269 RVA: 0x0002A2A0 File Offset: 0x000284A0
			// (set) Token: 0x060008DE RID: 2270 RVA: 0x0002A2E3 File Offset: 0x000284E3
			public unsafe static DebugUI.Widget.NameAndTooltip Channels
			{
				get
				{
					IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, (UIntPtr)0)];
					IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsRendering.Strings.NativeFieldInfoPtr_Channels, intPtr);
					return new DebugUI.Widget.NameAndTooltip(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, intPtr));
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsRendering.Strings.NativeFieldInfoPtr_Channels, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
				}
			}

			// Token: 0x17000334 RID: 820
			// (get) Token: 0x060008DF RID: 2271 RVA: 0x0002A300 File Offset: 0x00028500
			// (set) Token: 0x060008E0 RID: 2272 RVA: 0x0002A343 File Offset: 0x00028543
			public unsafe static DebugUI.Widget.NameAndTooltip ValueRangeMin
			{
				get
				{
					IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, (UIntPtr)0)];
					IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsRendering.Strings.NativeFieldInfoPtr_ValueRangeMin, intPtr);
					return new DebugUI.Widget.NameAndTooltip(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, intPtr));
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsRendering.Strings.NativeFieldInfoPtr_ValueRangeMin, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
				}
			}

			// Token: 0x17000335 RID: 821
			// (get) Token: 0x060008E1 RID: 2273 RVA: 0x0002A360 File Offset: 0x00028560
			// (set) Token: 0x060008E2 RID: 2274 RVA: 0x0002A3A3 File Offset: 0x000285A3
			public unsafe static DebugUI.Widget.NameAndTooltip ValueRangeMax
			{
				get
				{
					IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, (UIntPtr)0)];
					IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsRendering.Strings.NativeFieldInfoPtr_ValueRangeMax, intPtr);
					return new DebugUI.Widget.NameAndTooltip(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, intPtr));
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsRendering.Strings.NativeFieldInfoPtr_ValueRangeMax, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
				}
			}

			// Token: 0x040006C0 RID: 1728
			private static readonly IntPtr NativeFieldInfoPtr_RangeValidationSettingsContainerName;

			// Token: 0x040006C1 RID: 1729
			private static readonly IntPtr NativeFieldInfoPtr_MapOverlays;

			// Token: 0x040006C2 RID: 1730
			private static readonly IntPtr NativeFieldInfoPtr_MapSize;

			// Token: 0x040006C3 RID: 1731
			private static readonly IntPtr NativeFieldInfoPtr_AdditionalWireframeModes;

			// Token: 0x040006C4 RID: 1732
			private static readonly IntPtr NativeFieldInfoPtr_WireframeNotSupportedWarning;

			// Token: 0x040006C5 RID: 1733
			private static readonly IntPtr NativeFieldInfoPtr_Overdraw;

			// Token: 0x040006C6 RID: 1734
			private static readonly IntPtr NativeFieldInfoPtr_PostProcessing;

			// Token: 0x040006C7 RID: 1735
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Static_NameAndTooltip_0;

			// Token: 0x040006C8 RID: 1736
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Static_NameAndTooltip_1;

			// Token: 0x040006C9 RID: 1737
			private static readonly IntPtr NativeFieldInfoPtr_PixelValidationMode;

			// Token: 0x040006CA RID: 1738
			private static readonly IntPtr NativeFieldInfoPtr_Channels;

			// Token: 0x040006CB RID: 1739
			private static readonly IntPtr NativeFieldInfoPtr_ValueRangeMin;

			// Token: 0x040006CC RID: 1740
			private static readonly IntPtr NativeFieldInfoPtr_ValueRangeMax;
		}

		// Token: 0x02000094 RID: 148
		public static class WidgetFactory : Object
		{
			// Token: 0x060008E3 RID: 2275 RVA: 0x0002A3C0 File Offset: 0x000285C0
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 727990, RefRangeEnd = 727991, XrefRangeStart = 727932, XrefRangeEnd = 727990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static DebugUI.Widget CreateMapOverlays(DebugDisplaySettingsRendering data)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.NativeMethodInfoPtr_CreateMapOverlays_Internal_Static_Widget_DebugDisplaySettingsRendering_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugUI.Widget>(intPtr3) : null;
				}
			}

			// Token: 0x060008E4 RID: 2276 RVA: 0x0002A420 File Offset: 0x00028620
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 728057, RefRangeEnd = 728058, XrefRangeStart = 727991, XrefRangeEnd = 728057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static DebugUI.Widget CreateMapOverlaySize(DebugDisplaySettingsRendering data)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.NativeMethodInfoPtr_CreateMapOverlaySize_Internal_Static_Widget_DebugDisplaySettingsRendering_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugUI.Widget>(intPtr3) : null;
				}
			}

			// Token: 0x060008E5 RID: 2277 RVA: 0x0002A480 File Offset: 0x00028680
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 728131, RefRangeEnd = 728133, XrefRangeStart = 728058, XrefRangeEnd = 728131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static DebugUI.Widget CreateAdditionalWireframeShaderViews(DebugDisplaySettingsRendering data)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.NativeMethodInfoPtr_CreateAdditionalWireframeShaderViews_Internal_Static_Widget_DebugDisplaySettingsRendering_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugUI.Widget>(intPtr3) : null;
				}
			}

			// Token: 0x060008E6 RID: 2278 RVA: 0x0002A4E0 File Offset: 0x000286E0
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 728154, RefRangeEnd = 728156, XrefRangeStart = 728133, XrefRangeEnd = 728154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static DebugUI.Widget CreateWireframeNotSupportedWarning(DebugDisplaySettingsRendering data)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.NativeMethodInfoPtr_CreateWireframeNotSupportedWarning_Internal_Static_Widget_DebugDisplaySettingsRendering_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugUI.Widget>(intPtr3) : null;
				}
			}

			// Token: 0x060008E7 RID: 2279 RVA: 0x0002A540 File Offset: 0x00028740
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 728186, RefRangeEnd = 728188, XrefRangeStart = 728156, XrefRangeEnd = 728186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static DebugUI.Widget CreateOverdraw(DebugDisplaySettingsRendering data)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.NativeMethodInfoPtr_CreateOverdraw_Internal_Static_Widget_DebugDisplaySettingsRendering_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugUI.Widget>(intPtr3) : null;
				}
			}

			// Token: 0x060008E8 RID: 2280 RVA: 0x0002A5A0 File Offset: 0x000287A0
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 728237, RefRangeEnd = 728239, XrefRangeStart = 728188, XrefRangeEnd = 728237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static DebugUI.Widget CreatePostProcessing(DebugDisplaySettingsRendering data)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.NativeMethodInfoPtr_CreatePostProcessing_Internal_Static_Widget_DebugDisplaySettingsRendering_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugUI.Widget>(intPtr3) : null;
				}
			}

			// Token: 0x060008E9 RID: 2281 RVA: 0x0002A600 File Offset: 0x00028800
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 728269, RefRangeEnd = 728271, XrefRangeStart = 728239, XrefRangeEnd = 728269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static DebugUI.Widget CreateMSAA(DebugDisplaySettingsRendering data)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.NativeMethodInfoPtr_CreateMSAA_Internal_Static_Widget_DebugDisplaySettingsRendering_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugUI.Widget>(intPtr3) : null;
				}
			}

			// Token: 0x060008EA RID: 2282 RVA: 0x0002A660 File Offset: 0x00028860
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 728301, RefRangeEnd = 728303, XrefRangeStart = 728271, XrefRangeEnd = 728301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static DebugUI.Widget CreateHDR(DebugDisplaySettingsRendering data)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.NativeMethodInfoPtr_CreateHDR_Internal_Static_Widget_DebugDisplaySettingsRendering_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugUI.Widget>(intPtr3) : null;
				}
			}

			// Token: 0x060008EB RID: 2283 RVA: 0x0002A6C0 File Offset: 0x000288C0
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 728376, RefRangeEnd = 728377, XrefRangeStart = 728303, XrefRangeEnd = 728376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static DebugUI.Widget CreatePixelValidationMode(DebugDisplaySettingsRendering data)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.NativeMethodInfoPtr_CreatePixelValidationMode_Internal_Static_Widget_DebugDisplaySettingsRendering_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugUI.Widget>(intPtr3) : null;
				}
			}

			// Token: 0x060008EC RID: 2284 RVA: 0x0002A720 File Offset: 0x00028920
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 728435, RefRangeEnd = 728436, XrefRangeStart = 728377, XrefRangeEnd = 728435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static DebugUI.Widget CreatePixelValidationChannels(DebugDisplaySettingsRendering data)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.NativeMethodInfoPtr_CreatePixelValidationChannels_Internal_Static_Widget_DebugDisplaySettingsRendering_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugUI.Widget>(intPtr3) : null;
				}
			}

			// Token: 0x060008ED RID: 2285 RVA: 0x0002A780 File Offset: 0x00028980
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 728436, XrefRangeEnd = 728466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static DebugUI.Widget CreatePixelValueRangeMin(DebugDisplaySettingsRendering data)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.NativeMethodInfoPtr_CreatePixelValueRangeMin_Internal_Static_Widget_DebugDisplaySettingsRendering_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugUI.Widget>(intPtr3) : null;
				}
			}

			// Token: 0x060008EE RID: 2286 RVA: 0x0002A7E0 File Offset: 0x000289E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 728466, XrefRangeEnd = 728496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static DebugUI.Widget CreatePixelValueRangeMax(DebugDisplaySettingsRendering data)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.NativeMethodInfoPtr_CreatePixelValueRangeMax_Internal_Static_Widget_DebugDisplaySettingsRendering_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugUI.Widget>(intPtr3) : null;
				}
			}

			// Token: 0x060008EF RID: 2287 RVA: 0x0002A840 File Offset: 0x00028A40
			// Note: this type is marked as 'beforefieldinit'.
			static WidgetFactory()
			{
				Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, "WidgetFactory");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory>.NativeClassPtr);
				DebugDisplaySettingsRendering.WidgetFactory.NativeMethodInfoPtr_CreateMapOverlays_Internal_Static_Widget_DebugDisplaySettingsRendering_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory>.NativeClassPtr, 100664224);
				DebugDisplaySettingsRendering.WidgetFactory.NativeMethodInfoPtr_CreateMapOverlaySize_Internal_Static_Widget_DebugDisplaySettingsRendering_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory>.NativeClassPtr, 100664225);
				DebugDisplaySettingsRendering.WidgetFactory.NativeMethodInfoPtr_CreateAdditionalWireframeShaderViews_Internal_Static_Widget_DebugDisplaySettingsRendering_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory>.NativeClassPtr, 100664226);
				DebugDisplaySettingsRendering.WidgetFactory.NativeMethodInfoPtr_CreateWireframeNotSupportedWarning_Internal_Static_Widget_DebugDisplaySettingsRendering_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory>.NativeClassPtr, 100664227);
				DebugDisplaySettingsRendering.WidgetFactory.NativeMethodInfoPtr_CreateOverdraw_Internal_Static_Widget_DebugDisplaySettingsRendering_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory>.NativeClassPtr, 100664228);
				DebugDisplaySettingsRendering.WidgetFactory.NativeMethodInfoPtr_CreatePostProcessing_Internal_Static_Widget_DebugDisplaySettingsRendering_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory>.NativeClassPtr, 100664229);
				DebugDisplaySettingsRendering.WidgetFactory.NativeMethodInfoPtr_CreateMSAA_Internal_Static_Widget_DebugDisplaySettingsRendering_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory>.NativeClassPtr, 100664230);
				DebugDisplaySettingsRendering.WidgetFactory.NativeMethodInfoPtr_CreateHDR_Internal_Static_Widget_DebugDisplaySettingsRendering_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory>.NativeClassPtr, 100664231);
				DebugDisplaySettingsRendering.WidgetFactory.NativeMethodInfoPtr_CreatePixelValidationMode_Internal_Static_Widget_DebugDisplaySettingsRendering_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory>.NativeClassPtr, 100664232);
				DebugDisplaySettingsRendering.WidgetFactory.NativeMethodInfoPtr_CreatePixelValidationChannels_Internal_Static_Widget_DebugDisplaySettingsRendering_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory>.NativeClassPtr, 100664233);
				DebugDisplaySettingsRendering.WidgetFactory.NativeMethodInfoPtr_CreatePixelValueRangeMin_Internal_Static_Widget_DebugDisplaySettingsRendering_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory>.NativeClassPtr, 100664234);
				DebugDisplaySettingsRendering.WidgetFactory.NativeMethodInfoPtr_CreatePixelValueRangeMax_Internal_Static_Widget_DebugDisplaySettingsRendering_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory>.NativeClassPtr, 100664235);
			}

			// Token: 0x060008F0 RID: 2288 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public WidgetFactory(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040006CD RID: 1741
			private static readonly IntPtr NativeMethodInfoPtr_CreateMapOverlays_Internal_Static_Widget_DebugDisplaySettingsRendering_0;

			// Token: 0x040006CE RID: 1742
			private static readonly IntPtr NativeMethodInfoPtr_CreateMapOverlaySize_Internal_Static_Widget_DebugDisplaySettingsRendering_0;

			// Token: 0x040006CF RID: 1743
			private static readonly IntPtr NativeMethodInfoPtr_CreateAdditionalWireframeShaderViews_Internal_Static_Widget_DebugDisplaySettingsRendering_0;

			// Token: 0x040006D0 RID: 1744
			private static readonly IntPtr NativeMethodInfoPtr_CreateWireframeNotSupportedWarning_Internal_Static_Widget_DebugDisplaySettingsRendering_0;

			// Token: 0x040006D1 RID: 1745
			private static readonly IntPtr NativeMethodInfoPtr_CreateOverdraw_Internal_Static_Widget_DebugDisplaySettingsRendering_0;

			// Token: 0x040006D2 RID: 1746
			private static readonly IntPtr NativeMethodInfoPtr_CreatePostProcessing_Internal_Static_Widget_DebugDisplaySettingsRendering_0;

			// Token: 0x040006D3 RID: 1747
			private static readonly IntPtr NativeMethodInfoPtr_CreateMSAA_Internal_Static_Widget_DebugDisplaySettingsRendering_0;

			// Token: 0x040006D4 RID: 1748
			private static readonly IntPtr NativeMethodInfoPtr_CreateHDR_Internal_Static_Widget_DebugDisplaySettingsRendering_0;

			// Token: 0x040006D5 RID: 1749
			private static readonly IntPtr NativeMethodInfoPtr_CreatePixelValidationMode_Internal_Static_Widget_DebugDisplaySettingsRendering_0;

			// Token: 0x040006D6 RID: 1750
			private static readonly IntPtr NativeMethodInfoPtr_CreatePixelValidationChannels_Internal_Static_Widget_DebugDisplaySettingsRendering_0;

			// Token: 0x040006D7 RID: 1751
			private static readonly IntPtr NativeMethodInfoPtr_CreatePixelValueRangeMin_Internal_Static_Widget_DebugDisplaySettingsRendering_0;

			// Token: 0x040006D8 RID: 1752
			private static readonly IntPtr NativeMethodInfoPtr_CreatePixelValueRangeMax_Internal_Static_Widget_DebugDisplaySettingsRendering_0;

			// Token: 0x02000095 RID: 149
			[ObfuscatedName("UnityEngine.Rendering.Universal.DebugDisplaySettingsRendering/WidgetFactory/<>c__DisplayClass0_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn0 : Object
			{
				// Token: 0x060008F1 RID: 2289 RVA: 0x0002A95C File Offset: 0x00028B5C
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn0()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn0>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060008F2 RID: 2290 RVA: 0x0002A9A8 File Offset: 0x00028BA8
				[CallerCount(167)]
				[CachedScanResults(RefRangeStart = 726975, RefRangeEnd = 727142, XrefRangeStart = 726975, XrefRangeEnd = 727142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe int _CreateMapOverlays_b__0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn0.NativeMethodInfoPtr__CreateMapOverlays_b__0_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060008F3 RID: 2291 RVA: 0x0002A9F8 File Offset: 0x00028BF8
				[CallerCount(167)]
				[CachedScanResults(RefRangeStart = 726975, RefRangeEnd = 727142, XrefRangeStart = 726975, XrefRangeEnd = 727142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe int _CreateMapOverlays_b__2()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn0.NativeMethodInfoPtr__CreateMapOverlays_b__2_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060008F4 RID: 2292 RVA: 0x0002AA48 File Offset: 0x00028C48
				[CallerCount(0)]
				public unsafe void _CreateMapOverlays_b__3(int value)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn0.NativeMethodInfoPtr__CreateMapOverlays_b__3_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x060008F5 RID: 2293 RVA: 0x0002AA9C File Offset: 0x00028C9C
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn0()
				{
					Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory>.NativeClassPtr, "<>c__DisplayClass0_0");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn0>.NativeClassPtr);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn0.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn0>.NativeClassPtr, "data");
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn0>.NativeClassPtr, 100664236);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn0.NativeMethodInfoPtr__CreateMapOverlays_b__0_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn0>.NativeClassPtr, 100664237);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn0.NativeMethodInfoPtr__CreateMapOverlays_b__2_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn0>.NativeClassPtr, 100664238);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn0.NativeMethodInfoPtr__CreateMapOverlays_b__3_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn0>.NativeClassPtr, 100664239);
				}

				// Token: 0x060008F6 RID: 2294 RVA: 0x00003CC3 File Offset: 0x00001EC3
				public ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn0(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000336 RID: 822
				// (get) Token: 0x060008F7 RID: 2295 RVA: 0x0002AB2C File Offset: 0x00028D2C
				// (set) Token: 0x060008F8 RID: 2296 RVA: 0x0002AB60 File Offset: 0x00028D60
				public unsafe DebugDisplaySettingsRendering data
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn0.NativeFieldInfoPtr_data);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettingsRendering>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn0.NativeFieldInfoPtr_data), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040006D9 RID: 1753
				private static readonly IntPtr NativeFieldInfoPtr_data;

				// Token: 0x040006DA RID: 1754
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x040006DB RID: 1755
				private static readonly IntPtr NativeMethodInfoPtr__CreateMapOverlays_b__0_Internal_Int32_0;

				// Token: 0x040006DC RID: 1756
				private static readonly IntPtr NativeMethodInfoPtr__CreateMapOverlays_b__2_Internal_Int32_0;

				// Token: 0x040006DD RID: 1757
				private static readonly IntPtr NativeMethodInfoPtr__CreateMapOverlays_b__3_Internal_Void_Int32_0;
			}

			// Token: 0x02000096 RID: 150
			[ObfuscatedName("UnityEngine.Rendering.Universal.DebugDisplaySettingsRendering/WidgetFactory/<>c")]
			[Serializable]
			public sealed class ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique : Object
			{
				// Token: 0x060008F9 RID: 2297 RVA: 0x0002AB88 File Offset: 0x00028D88
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060008FA RID: 2298 RVA: 0x0002ABD4 File Offset: 0x00028DD4
				[CallerCount(14744)]
				[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void _CreateMapOverlays_b__0_1(int value)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique.NativeMethodInfoPtr__CreateMapOverlays_b__0_1_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x060008FB RID: 2299 RVA: 0x0002AC28 File Offset: 0x00028E28
				[CallerCount(113)]
				[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe int _CreateMapOverlaySize_b__1_2()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique.NativeMethodInfoPtr__CreateMapOverlaySize_b__1_2_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060008FC RID: 2300 RVA: 0x0002AC78 File Offset: 0x00028E78
				[CallerCount(0)]
				public unsafe int _CreateMapOverlaySize_b__1_3()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique.NativeMethodInfoPtr__CreateMapOverlaySize_b__1_3_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060008FD RID: 2301 RVA: 0x0002ACC8 File Offset: 0x00028EC8
				[CallerCount(14744)]
				[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void _CreateAdditionalWireframeShaderViews_b__2_1(int value)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique.NativeMethodInfoPtr__CreateAdditionalWireframeShaderViews_b__2_1_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x060008FE RID: 2302 RVA: 0x0002AD1C File Offset: 0x00028F1C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 727919, XrefRangeEnd = 727925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void _CreateAdditionalWireframeShaderViews_b__2_4(DebugUI.Field<int> _, int _)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref _;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique.NativeMethodInfoPtr__CreateAdditionalWireframeShaderViews_b__2_4_Internal_Void_Field_1_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060008FF RID: 2303 RVA: 0x0002AD88 File Offset: 0x00028F88
				[CallerCount(14744)]
				[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void _CreatePixelValidationMode_b__8_1(int value)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique.NativeMethodInfoPtr__CreatePixelValidationMode_b__8_1_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x06000900 RID: 2304 RVA: 0x0002ADDC File Offset: 0x00028FDC
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 727925, XrefRangeEnd = 727931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void _CreatePixelValidationMode_b__8_4(DebugUI.Field<int> _, int _)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref _;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique.NativeMethodInfoPtr__CreatePixelValidationMode_b__8_4_Internal_Void_Field_1_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000901 RID: 2305 RVA: 0x0002AE48 File Offset: 0x00029048
				[CallerCount(14744)]
				[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void _CreatePixelValidationChannels_b__9_1(int value)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique.NativeMethodInfoPtr__CreatePixelValidationChannels_b__9_1_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x06000902 RID: 2306 RVA: 0x0002AE9C File Offset: 0x0002909C
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique()
				{
					Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory>.NativeClassPtr, "<>c");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique>.NativeClassPtr);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique>.NativeClassPtr, "<>9");
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique.NativeFieldInfoPtr___9__0_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique>.NativeClassPtr, "<>9__0_1");
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique.NativeFieldInfoPtr___9__1_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique>.NativeClassPtr, "<>9__1_2");
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique.NativeFieldInfoPtr___9__1_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique>.NativeClassPtr, "<>9__1_3");
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique.NativeFieldInfoPtr___9__2_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique>.NativeClassPtr, "<>9__2_1");
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique.NativeFieldInfoPtr___9__2_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique>.NativeClassPtr, "<>9__2_4");
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique.NativeFieldInfoPtr___9__8_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique>.NativeClassPtr, "<>9__8_1");
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique.NativeFieldInfoPtr___9__8_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique>.NativeClassPtr, "<>9__8_4");
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique.NativeFieldInfoPtr___9__9_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique>.NativeClassPtr, "<>9__9_1");
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique>.NativeClassPtr, 100664241);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique.NativeMethodInfoPtr__CreateMapOverlays_b__0_1_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique>.NativeClassPtr, 100664242);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique.NativeMethodInfoPtr__CreateMapOverlaySize_b__1_2_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique>.NativeClassPtr, 100664243);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique.NativeMethodInfoPtr__CreateMapOverlaySize_b__1_3_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique>.NativeClassPtr, 100664244);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique.NativeMethodInfoPtr__CreateAdditionalWireframeShaderViews_b__2_1_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique>.NativeClassPtr, 100664245);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique.NativeMethodInfoPtr__CreateAdditionalWireframeShaderViews_b__2_4_Internal_Void_Field_1_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique>.NativeClassPtr, 100664246);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique.NativeMethodInfoPtr__CreatePixelValidationMode_b__8_1_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique>.NativeClassPtr, 100664247);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique.NativeMethodInfoPtr__CreatePixelValidationMode_b__8_4_Internal_Void_Field_1_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique>.NativeClassPtr, 100664248);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique.NativeMethodInfoPtr__CreatePixelValidationChannels_b__9_1_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique>.NativeClassPtr, 100664249);
				}

				// Token: 0x06000903 RID: 2307 RVA: 0x00003CC3 File Offset: 0x00001EC3
				public ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000337 RID: 823
				// (get) Token: 0x06000904 RID: 2308 RVA: 0x0002B030 File Offset: 0x00029230
				// (set) Token: 0x06000905 RID: 2309 RVA: 0x0002B05B File Offset: 0x0002925B
				public unsafe static DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique __9
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000338 RID: 824
				// (get) Token: 0x06000906 RID: 2310 RVA: 0x0002B070 File Offset: 0x00029270
				// (set) Token: 0x06000907 RID: 2311 RVA: 0x0002B09B File Offset: 0x0002929B
				public unsafe static Action<int> __9__0_1
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique.NativeFieldInfoPtr___9__0_1, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int>>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique.NativeFieldInfoPtr___9__0_1, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000339 RID: 825
				// (get) Token: 0x06000908 RID: 2312 RVA: 0x0002B0B0 File Offset: 0x000292B0
				// (set) Token: 0x06000909 RID: 2313 RVA: 0x0002B0DB File Offset: 0x000292DB
				public unsafe static Func<int> __9__1_2
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique.NativeFieldInfoPtr___9__1_2, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int>>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique.NativeFieldInfoPtr___9__1_2, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x1700033A RID: 826
				// (get) Token: 0x0600090A RID: 2314 RVA: 0x0002B0F0 File Offset: 0x000292F0
				// (set) Token: 0x0600090B RID: 2315 RVA: 0x0002B11B File Offset: 0x0002931B
				public unsafe static Func<int> __9__1_3
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique.NativeFieldInfoPtr___9__1_3, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int>>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique.NativeFieldInfoPtr___9__1_3, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x1700033B RID: 827
				// (get) Token: 0x0600090C RID: 2316 RVA: 0x0002B130 File Offset: 0x00029330
				// (set) Token: 0x0600090D RID: 2317 RVA: 0x0002B15B File Offset: 0x0002935B
				public unsafe static Action<int> __9__2_1
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique.NativeFieldInfoPtr___9__2_1, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int>>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique.NativeFieldInfoPtr___9__2_1, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x1700033C RID: 828
				// (get) Token: 0x0600090E RID: 2318 RVA: 0x0002B170 File Offset: 0x00029370
				// (set) Token: 0x0600090F RID: 2319 RVA: 0x0002B19B File Offset: 0x0002939B
				public unsafe static Action<DebugUI.Field<int>, int> __9__2_4
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique.NativeFieldInfoPtr___9__2_4, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<DebugUI.Field<int>, int>>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique.NativeFieldInfoPtr___9__2_4, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x1700033D RID: 829
				// (get) Token: 0x06000910 RID: 2320 RVA: 0x0002B1B0 File Offset: 0x000293B0
				// (set) Token: 0x06000911 RID: 2321 RVA: 0x0002B1DB File Offset: 0x000293DB
				public unsafe static Action<int> __9__8_1
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique.NativeFieldInfoPtr___9__8_1, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int>>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique.NativeFieldInfoPtr___9__8_1, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x1700033E RID: 830
				// (get) Token: 0x06000912 RID: 2322 RVA: 0x0002B1F0 File Offset: 0x000293F0
				// (set) Token: 0x06000913 RID: 2323 RVA: 0x0002B21B File Offset: 0x0002941B
				public unsafe static Action<DebugUI.Field<int>, int> __9__8_4
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique.NativeFieldInfoPtr___9__8_4, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<DebugUI.Field<int>, int>>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique.NativeFieldInfoPtr___9__8_4, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x1700033F RID: 831
				// (get) Token: 0x06000914 RID: 2324 RVA: 0x0002B230 File Offset: 0x00029430
				// (set) Token: 0x06000915 RID: 2325 RVA: 0x0002B25B File Offset: 0x0002945B
				public unsafe static Action<int> __9__9_1
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique.NativeFieldInfoPtr___9__9_1, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int>>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InFu21InFuAcUnique.NativeFieldInfoPtr___9__9_1, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040006DE RID: 1758
				private static readonly IntPtr NativeFieldInfoPtr___9;

				// Token: 0x040006DF RID: 1759
				private static readonly IntPtr NativeFieldInfoPtr___9__0_1;

				// Token: 0x040006E0 RID: 1760
				private static readonly IntPtr NativeFieldInfoPtr___9__1_2;

				// Token: 0x040006E1 RID: 1761
				private static readonly IntPtr NativeFieldInfoPtr___9__1_3;

				// Token: 0x040006E2 RID: 1762
				private static readonly IntPtr NativeFieldInfoPtr___9__2_1;

				// Token: 0x040006E3 RID: 1763
				private static readonly IntPtr NativeFieldInfoPtr___9__2_4;

				// Token: 0x040006E4 RID: 1764
				private static readonly IntPtr NativeFieldInfoPtr___9__8_1;

				// Token: 0x040006E5 RID: 1765
				private static readonly IntPtr NativeFieldInfoPtr___9__8_4;

				// Token: 0x040006E6 RID: 1766
				private static readonly IntPtr NativeFieldInfoPtr___9__9_1;

				// Token: 0x040006E7 RID: 1767
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x040006E8 RID: 1768
				private static readonly IntPtr NativeMethodInfoPtr__CreateMapOverlays_b__0_1_Internal_Void_Int32_0;

				// Token: 0x040006E9 RID: 1769
				private static readonly IntPtr NativeMethodInfoPtr__CreateMapOverlaySize_b__1_2_Internal_Int32_0;

				// Token: 0x040006EA RID: 1770
				private static readonly IntPtr NativeMethodInfoPtr__CreateMapOverlaySize_b__1_3_Internal_Int32_0;

				// Token: 0x040006EB RID: 1771
				private static readonly IntPtr NativeMethodInfoPtr__CreateAdditionalWireframeShaderViews_b__2_1_Internal_Void_Int32_0;

				// Token: 0x040006EC RID: 1772
				private static readonly IntPtr NativeMethodInfoPtr__CreateAdditionalWireframeShaderViews_b__2_4_Internal_Void_Field_1_Int32_Int32_0;

				// Token: 0x040006ED RID: 1773
				private static readonly IntPtr NativeMethodInfoPtr__CreatePixelValidationMode_b__8_1_Internal_Void_Int32_0;

				// Token: 0x040006EE RID: 1774
				private static readonly IntPtr NativeMethodInfoPtr__CreatePixelValidationMode_b__8_4_Internal_Void_Field_1_Int32_Int32_0;

				// Token: 0x040006EF RID: 1775
				private static readonly IntPtr NativeMethodInfoPtr__CreatePixelValidationChannels_b__9_1_Internal_Void_Int32_0;
			}

			// Token: 0x02000097 RID: 151
			[ObfuscatedName("UnityEngine.Rendering.Universal.DebugDisplaySettingsRendering/WidgetFactory/<>c__DisplayClass1_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedDedaVoInvaVoInUnique : Object
			{
				// Token: 0x06000916 RID: 2326 RVA: 0x0002B270 File Offset: 0x00029470
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedDedaVoInvaVoInUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaVoInUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaVoInUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000917 RID: 2327 RVA: 0x0002B2BC File Offset: 0x000294BC
				[CallerCount(0)]
				public unsafe int _CreateMapOverlaySize_b__0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaVoInUnique.NativeMethodInfoPtr__CreateMapOverlaySize_b__0_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000918 RID: 2328 RVA: 0x0002B30C File Offset: 0x0002950C
				[CallerCount(0)]
				public unsafe void _CreateMapOverlaySize_b__1(int value)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaVoInUnique.NativeMethodInfoPtr__CreateMapOverlaySize_b__1_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x06000919 RID: 2329 RVA: 0x0002B360 File Offset: 0x00029560
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedDedaVoInvaVoInUnique()
				{
					Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaVoInUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory>.NativeClassPtr, "<>c__DisplayClass1_0");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaVoInUnique>.NativeClassPtr);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaVoInUnique.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaVoInUnique>.NativeClassPtr, "data");
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaVoInUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaVoInUnique>.NativeClassPtr, 100664250);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaVoInUnique.NativeMethodInfoPtr__CreateMapOverlaySize_b__0_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaVoInUnique>.NativeClassPtr, 100664251);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaVoInUnique.NativeMethodInfoPtr__CreateMapOverlaySize_b__1_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaVoInUnique>.NativeClassPtr, 100664252);
				}

				// Token: 0x0600091A RID: 2330 RVA: 0x00003CC3 File Offset: 0x00001EC3
				public ObjectCompilerGeneratedNPrivateSealedDedaVoInvaVoInUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000340 RID: 832
				// (get) Token: 0x0600091B RID: 2331 RVA: 0x0002B3DC File Offset: 0x000295DC
				// (set) Token: 0x0600091C RID: 2332 RVA: 0x0002B410 File Offset: 0x00029610
				public unsafe DebugDisplaySettingsRendering data
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaVoInUnique.NativeFieldInfoPtr_data);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettingsRendering>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaVoInUnique.NativeFieldInfoPtr_data), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040006F0 RID: 1776
				private static readonly IntPtr NativeFieldInfoPtr_data;

				// Token: 0x040006F1 RID: 1777
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x040006F2 RID: 1778
				private static readonly IntPtr NativeMethodInfoPtr__CreateMapOverlaySize_b__0_Internal_Int32_0;

				// Token: 0x040006F3 RID: 1779
				private static readonly IntPtr NativeMethodInfoPtr__CreateMapOverlaySize_b__1_Internal_Void_Int32_0;
			}

			// Token: 0x02000098 RID: 152
			[ObfuscatedName("UnityEngine.Rendering.Universal.DebugDisplaySettingsRendering/WidgetFactory/<>c__DisplayClass2_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn1 : Object
			{
				// Token: 0x0600091D RID: 2333 RVA: 0x0002B438 File Offset: 0x00029638
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn1()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn1>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn1.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600091E RID: 2334 RVA: 0x0002B484 File Offset: 0x00029684
				[CallerCount(0)]
				public unsafe int _CreateAdditionalWireframeShaderViews_b__0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn1.NativeMethodInfoPtr__CreateAdditionalWireframeShaderViews_b__0_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x0600091F RID: 2335 RVA: 0x0002B4D4 File Offset: 0x000296D4
				[CallerCount(0)]
				public unsafe int _CreateAdditionalWireframeShaderViews_b__2()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn1.NativeMethodInfoPtr__CreateAdditionalWireframeShaderViews_b__2_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000920 RID: 2336 RVA: 0x0002B524 File Offset: 0x00029724
				[CallerCount(0)]
				public unsafe void _CreateAdditionalWireframeShaderViews_b__3(int value)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn1.NativeMethodInfoPtr__CreateAdditionalWireframeShaderViews_b__3_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x06000921 RID: 2337 RVA: 0x0002B578 File Offset: 0x00029778
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn1()
				{
					Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory>.NativeClassPtr, "<>c__DisplayClass2_0");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn1>.NativeClassPtr);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn1.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn1>.NativeClassPtr, "data");
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn1.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn1>.NativeClassPtr, 100664253);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn1.NativeMethodInfoPtr__CreateAdditionalWireframeShaderViews_b__0_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn1>.NativeClassPtr, 100664254);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn1.NativeMethodInfoPtr__CreateAdditionalWireframeShaderViews_b__2_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn1>.NativeClassPtr, 100664255);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn1.NativeMethodInfoPtr__CreateAdditionalWireframeShaderViews_b__3_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn1>.NativeClassPtr, 100664256);
				}

				// Token: 0x06000922 RID: 2338 RVA: 0x00003CC3 File Offset: 0x00001EC3
				public ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn1(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000341 RID: 833
				// (get) Token: 0x06000923 RID: 2339 RVA: 0x0002B608 File Offset: 0x00029808
				// (set) Token: 0x06000924 RID: 2340 RVA: 0x0002B63C File Offset: 0x0002983C
				public unsafe DebugDisplaySettingsRendering data
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn1.NativeFieldInfoPtr_data);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettingsRendering>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn1.NativeFieldInfoPtr_data), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040006F4 RID: 1780
				private static readonly IntPtr NativeFieldInfoPtr_data;

				// Token: 0x040006F5 RID: 1781
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x040006F6 RID: 1782
				private static readonly IntPtr NativeMethodInfoPtr__CreateAdditionalWireframeShaderViews_b__0_Internal_Int32_0;

				// Token: 0x040006F7 RID: 1783
				private static readonly IntPtr NativeMethodInfoPtr__CreateAdditionalWireframeShaderViews_b__2_Internal_Int32_0;

				// Token: 0x040006F8 RID: 1784
				private static readonly IntPtr NativeMethodInfoPtr__CreateAdditionalWireframeShaderViews_b__3_Internal_Void_Int32_0;
			}

			// Token: 0x02000099 RID: 153
			[ObfuscatedName("UnityEngine.Rendering.Universal.DebugDisplaySettingsRendering/WidgetFactory/<>c__DisplayClass3_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedDedaVoBoUnique : Object
			{
				// Token: 0x06000925 RID: 2341 RVA: 0x0002B664 File Offset: 0x00029864
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedDedaVoBoUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBoUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000926 RID: 2342 RVA: 0x0002B6B0 File Offset: 0x000298B0
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 727931, XrefRangeEnd = 727932, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe bool _CreateWireframeNotSupportedWarning_b__0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBoUnique.NativeMethodInfoPtr__CreateWireframeNotSupportedWarning_b__0_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000927 RID: 2343 RVA: 0x0002B700 File Offset: 0x00029900
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedDedaVoBoUnique()
				{
					Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory>.NativeClassPtr, "<>c__DisplayClass3_0");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBoUnique>.NativeClassPtr);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBoUnique.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBoUnique>.NativeClassPtr, "data");
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBoUnique>.NativeClassPtr, 100664257);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBoUnique.NativeMethodInfoPtr__CreateWireframeNotSupportedWarning_b__0_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBoUnique>.NativeClassPtr, 100664258);
				}

				// Token: 0x06000928 RID: 2344 RVA: 0x00003CC3 File Offset: 0x00001EC3
				public ObjectCompilerGeneratedNPrivateSealedDedaVoBoUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000342 RID: 834
				// (get) Token: 0x06000929 RID: 2345 RVA: 0x0002B768 File Offset: 0x00029968
				// (set) Token: 0x0600092A RID: 2346 RVA: 0x0002B79C File Offset: 0x0002999C
				public unsafe DebugDisplaySettingsRendering data
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBoUnique.NativeFieldInfoPtr_data);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettingsRendering>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBoUnique.NativeFieldInfoPtr_data), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040006F9 RID: 1785
				private static readonly IntPtr NativeFieldInfoPtr_data;

				// Token: 0x040006FA RID: 1786
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x040006FB RID: 1787
				private static readonly IntPtr NativeMethodInfoPtr__CreateWireframeNotSupportedWarning_b__0_Internal_Boolean_0;
			}

			// Token: 0x0200009A RID: 154
			[ObfuscatedName("UnityEngine.Rendering.Universal.DebugDisplaySettingsRendering/WidgetFactory/<>c__DisplayClass4_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo0 : Object
			{
				// Token: 0x0600092B RID: 2347 RVA: 0x0002B7C4 File Offset: 0x000299C4
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo0()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo0>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600092C RID: 2348 RVA: 0x0002B810 File Offset: 0x00029A10
				[CallerCount(0)]
				public unsafe bool _CreateOverdraw_b__0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo0.NativeMethodInfoPtr__CreateOverdraw_b__0_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x0600092D RID: 2349 RVA: 0x0002B860 File Offset: 0x00029A60
				[CallerCount(0)]
				public unsafe void _CreateOverdraw_b__1(bool value)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo0.NativeMethodInfoPtr__CreateOverdraw_b__1_Internal_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x0600092E RID: 2350 RVA: 0x0002B8B4 File Offset: 0x00029AB4
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo0()
				{
					Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory>.NativeClassPtr, "<>c__DisplayClass4_0");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo0>.NativeClassPtr);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo0.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo0>.NativeClassPtr, "data");
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo0>.NativeClassPtr, 100664259);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo0.NativeMethodInfoPtr__CreateOverdraw_b__0_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo0>.NativeClassPtr, 100664260);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo0.NativeMethodInfoPtr__CreateOverdraw_b__1_Internal_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo0>.NativeClassPtr, 100664261);
				}

				// Token: 0x0600092F RID: 2351 RVA: 0x00003CC3 File Offset: 0x00001EC3
				public ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo0(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000343 RID: 835
				// (get) Token: 0x06000930 RID: 2352 RVA: 0x0002B930 File Offset: 0x00029B30
				// (set) Token: 0x06000931 RID: 2353 RVA: 0x0002B964 File Offset: 0x00029B64
				public unsafe DebugDisplaySettingsRendering data
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo0.NativeFieldInfoPtr_data);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettingsRendering>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo0.NativeFieldInfoPtr_data), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040006FC RID: 1788
				private static readonly IntPtr NativeFieldInfoPtr_data;

				// Token: 0x040006FD RID: 1789
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x040006FE RID: 1790
				private static readonly IntPtr NativeMethodInfoPtr__CreateOverdraw_b__0_Internal_Boolean_0;

				// Token: 0x040006FF RID: 1791
				private static readonly IntPtr NativeMethodInfoPtr__CreateOverdraw_b__1_Internal_Void_Boolean_0;
			}

			// Token: 0x0200009B RID: 155
			[ObfuscatedName("UnityEngine.Rendering.Universal.DebugDisplaySettingsRendering/WidgetFactory/<>c__DisplayClass5_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedDedaVoInvaVoInvaInVoUnique : Object
			{
				// Token: 0x06000932 RID: 2354 RVA: 0x0002B98C File Offset: 0x00029B8C
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedDedaVoInvaVoInvaInVoUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaVoInvaInVoUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaVoInvaInVoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000933 RID: 2355 RVA: 0x0002B9D8 File Offset: 0x00029BD8
				[CallerCount(0)]
				public unsafe int _CreatePostProcessing_b__0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaVoInvaInVoUnique.NativeMethodInfoPtr__CreatePostProcessing_b__0_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000934 RID: 2356 RVA: 0x0002BA28 File Offset: 0x00029C28
				[CallerCount(0)]
				public unsafe void _CreatePostProcessing_b__1(int value)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaVoInvaInVoUnique.NativeMethodInfoPtr__CreatePostProcessing_b__1_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x06000935 RID: 2357 RVA: 0x0002BA7C File Offset: 0x00029C7C
				[CallerCount(0)]
				public unsafe int _CreatePostProcessing_b__2()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaVoInvaInVoUnique.NativeMethodInfoPtr__CreatePostProcessing_b__2_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000936 RID: 2358 RVA: 0x0002BACC File Offset: 0x00029CCC
				[CallerCount(0)]
				public unsafe void _CreatePostProcessing_b__3(int value)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaVoInvaInVoUnique.NativeMethodInfoPtr__CreatePostProcessing_b__3_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x06000937 RID: 2359 RVA: 0x0002BB20 File Offset: 0x00029D20
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedDedaVoInvaVoInvaInVoUnique()
				{
					Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaVoInvaInVoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory>.NativeClassPtr, "<>c__DisplayClass5_0");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaVoInvaInVoUnique>.NativeClassPtr);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaVoInvaInVoUnique.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaVoInvaInVoUnique>.NativeClassPtr, "data");
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaVoInvaInVoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaVoInvaInVoUnique>.NativeClassPtr, 100664262);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaVoInvaInVoUnique.NativeMethodInfoPtr__CreatePostProcessing_b__0_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaVoInvaInVoUnique>.NativeClassPtr, 100664263);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaVoInvaInVoUnique.NativeMethodInfoPtr__CreatePostProcessing_b__1_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaVoInvaInVoUnique>.NativeClassPtr, 100664264);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaVoInvaInVoUnique.NativeMethodInfoPtr__CreatePostProcessing_b__2_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaVoInvaInVoUnique>.NativeClassPtr, 100664265);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaVoInvaInVoUnique.NativeMethodInfoPtr__CreatePostProcessing_b__3_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaVoInvaInVoUnique>.NativeClassPtr, 100664266);
				}

				// Token: 0x06000938 RID: 2360 RVA: 0x00003CC3 File Offset: 0x00001EC3
				public ObjectCompilerGeneratedNPrivateSealedDedaVoInvaVoInvaInVoUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000344 RID: 836
				// (get) Token: 0x06000939 RID: 2361 RVA: 0x0002BBC4 File Offset: 0x00029DC4
				// (set) Token: 0x0600093A RID: 2362 RVA: 0x0002BBF8 File Offset: 0x00029DF8
				public unsafe DebugDisplaySettingsRendering data
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaVoInvaInVoUnique.NativeFieldInfoPtr_data);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettingsRendering>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaVoInvaInVoUnique.NativeFieldInfoPtr_data), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000700 RID: 1792
				private static readonly IntPtr NativeFieldInfoPtr_data;

				// Token: 0x04000701 RID: 1793
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x04000702 RID: 1794
				private static readonly IntPtr NativeMethodInfoPtr__CreatePostProcessing_b__0_Internal_Int32_0;

				// Token: 0x04000703 RID: 1795
				private static readonly IntPtr NativeMethodInfoPtr__CreatePostProcessing_b__1_Internal_Void_Int32_0;

				// Token: 0x04000704 RID: 1796
				private static readonly IntPtr NativeMethodInfoPtr__CreatePostProcessing_b__2_Internal_Int32_0;

				// Token: 0x04000705 RID: 1797
				private static readonly IntPtr NativeMethodInfoPtr__CreatePostProcessing_b__3_Internal_Void_Int32_0;
			}

			// Token: 0x0200009C RID: 156
			[ObfuscatedName("UnityEngine.Rendering.Universal.DebugDisplaySettingsRendering/WidgetFactory/<>c__DisplayClass6_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo1 : Object
			{
				// Token: 0x0600093B RID: 2363 RVA: 0x0002BC20 File Offset: 0x00029E20
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo1()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo1>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo1.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600093C RID: 2364 RVA: 0x0002BC6C File Offset: 0x00029E6C
				[CallerCount(0)]
				public unsafe bool _CreateMSAA_b__0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo1.NativeMethodInfoPtr__CreateMSAA_b__0_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x0600093D RID: 2365 RVA: 0x0002BCBC File Offset: 0x00029EBC
				[CallerCount(0)]
				public unsafe void _CreateMSAA_b__1(bool value)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo1.NativeMethodInfoPtr__CreateMSAA_b__1_Internal_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x0600093E RID: 2366 RVA: 0x0002BD10 File Offset: 0x00029F10
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo1()
				{
					Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory>.NativeClassPtr, "<>c__DisplayClass6_0");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo1>.NativeClassPtr);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo1.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo1>.NativeClassPtr, "data");
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo1.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo1>.NativeClassPtr, 100664267);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo1.NativeMethodInfoPtr__CreateMSAA_b__0_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo1>.NativeClassPtr, 100664268);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo1.NativeMethodInfoPtr__CreateMSAA_b__1_Internal_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo1>.NativeClassPtr, 100664269);
				}

				// Token: 0x0600093F RID: 2367 RVA: 0x00003CC3 File Offset: 0x00001EC3
				public ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo1(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000345 RID: 837
				// (get) Token: 0x06000940 RID: 2368 RVA: 0x0002BD8C File Offset: 0x00029F8C
				// (set) Token: 0x06000941 RID: 2369 RVA: 0x0002BDC0 File Offset: 0x00029FC0
				public unsafe DebugDisplaySettingsRendering data
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo1.NativeFieldInfoPtr_data);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettingsRendering>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo1.NativeFieldInfoPtr_data), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000706 RID: 1798
				private static readonly IntPtr NativeFieldInfoPtr_data;

				// Token: 0x04000707 RID: 1799
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x04000708 RID: 1800
				private static readonly IntPtr NativeMethodInfoPtr__CreateMSAA_b__0_Internal_Boolean_0;

				// Token: 0x04000709 RID: 1801
				private static readonly IntPtr NativeMethodInfoPtr__CreateMSAA_b__1_Internal_Void_Boolean_0;
			}

			// Token: 0x0200009D RID: 157
			[ObfuscatedName("UnityEngine.Rendering.Universal.DebugDisplaySettingsRendering/WidgetFactory/<>c__DisplayClass7_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo2 : Object
			{
				// Token: 0x06000942 RID: 2370 RVA: 0x0002BDE8 File Offset: 0x00029FE8
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo2()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo2>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo2.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000943 RID: 2371 RVA: 0x0002BE34 File Offset: 0x0002A034
				[CallerCount(0)]
				public unsafe bool _CreateHDR_b__0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo2.NativeMethodInfoPtr__CreateHDR_b__0_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000944 RID: 2372 RVA: 0x0002BE84 File Offset: 0x0002A084
				[CallerCount(0)]
				public unsafe void _CreateHDR_b__1(bool value)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo2.NativeMethodInfoPtr__CreateHDR_b__1_Internal_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x06000945 RID: 2373 RVA: 0x0002BED8 File Offset: 0x0002A0D8
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo2()
				{
					Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo2>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory>.NativeClassPtr, "<>c__DisplayClass7_0");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo2>.NativeClassPtr);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo2.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo2>.NativeClassPtr, "data");
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo2.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo2>.NativeClassPtr, 100664270);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo2.NativeMethodInfoPtr__CreateHDR_b__0_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo2>.NativeClassPtr, 100664271);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo2.NativeMethodInfoPtr__CreateHDR_b__1_Internal_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo2>.NativeClassPtr, 100664272);
				}

				// Token: 0x06000946 RID: 2374 RVA: 0x00003CC3 File Offset: 0x00001EC3
				public ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo2(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000346 RID: 838
				// (get) Token: 0x06000947 RID: 2375 RVA: 0x0002BF54 File Offset: 0x0002A154
				// (set) Token: 0x06000948 RID: 2376 RVA: 0x0002BF88 File Offset: 0x0002A188
				public unsafe DebugDisplaySettingsRendering data
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo2.NativeFieldInfoPtr_data);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettingsRendering>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoBovaVoBo2.NativeFieldInfoPtr_data), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x0400070A RID: 1802
				private static readonly IntPtr NativeFieldInfoPtr_data;

				// Token: 0x0400070B RID: 1803
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x0400070C RID: 1804
				private static readonly IntPtr NativeMethodInfoPtr__CreateHDR_b__0_Internal_Boolean_0;

				// Token: 0x0400070D RID: 1805
				private static readonly IntPtr NativeMethodInfoPtr__CreateHDR_b__1_Internal_Void_Boolean_0;
			}

			// Token: 0x0200009E RID: 158
			[ObfuscatedName("UnityEngine.Rendering.Universal.DebugDisplaySettingsRendering/WidgetFactory/<>c__DisplayClass8_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn2 : Object
			{
				// Token: 0x06000949 RID: 2377 RVA: 0x0002BFB0 File Offset: 0x0002A1B0
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn2()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn2>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn2.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600094A RID: 2378 RVA: 0x0002BFFC File Offset: 0x0002A1FC
				[CallerCount(0)]
				public unsafe int _CreatePixelValidationMode_b__0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn2.NativeMethodInfoPtr__CreatePixelValidationMode_b__0_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x0600094B RID: 2379 RVA: 0x0002C04C File Offset: 0x0002A24C
				[CallerCount(0)]
				public unsafe int _CreatePixelValidationMode_b__2()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn2.NativeMethodInfoPtr__CreatePixelValidationMode_b__2_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x0600094C RID: 2380 RVA: 0x0002C09C File Offset: 0x0002A29C
				[CallerCount(0)]
				public unsafe void _CreatePixelValidationMode_b__3(int value)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn2.NativeMethodInfoPtr__CreatePixelValidationMode_b__3_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x0600094D RID: 2381 RVA: 0x0002C0F0 File Offset: 0x0002A2F0
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn2()
				{
					Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn2>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory>.NativeClassPtr, "<>c__DisplayClass8_0");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn2>.NativeClassPtr);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn2.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn2>.NativeClassPtr, "data");
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn2.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn2>.NativeClassPtr, 100664273);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn2.NativeMethodInfoPtr__CreatePixelValidationMode_b__0_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn2>.NativeClassPtr, 100664274);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn2.NativeMethodInfoPtr__CreatePixelValidationMode_b__2_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn2>.NativeClassPtr, 100664275);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn2.NativeMethodInfoPtr__CreatePixelValidationMode_b__3_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn2>.NativeClassPtr, 100664276);
				}

				// Token: 0x0600094E RID: 2382 RVA: 0x00003CC3 File Offset: 0x00001EC3
				public ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn2(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000347 RID: 839
				// (get) Token: 0x0600094F RID: 2383 RVA: 0x0002C180 File Offset: 0x0002A380
				// (set) Token: 0x06000950 RID: 2384 RVA: 0x0002C1B4 File Offset: 0x0002A3B4
				public unsafe DebugDisplaySettingsRendering data
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn2.NativeFieldInfoPtr_data);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettingsRendering>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn2.NativeFieldInfoPtr_data), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x0400070E RID: 1806
				private static readonly IntPtr NativeFieldInfoPtr_data;

				// Token: 0x0400070F RID: 1807
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x04000710 RID: 1808
				private static readonly IntPtr NativeMethodInfoPtr__CreatePixelValidationMode_b__0_Internal_Int32_0;

				// Token: 0x04000711 RID: 1809
				private static readonly IntPtr NativeMethodInfoPtr__CreatePixelValidationMode_b__2_Internal_Int32_0;

				// Token: 0x04000712 RID: 1810
				private static readonly IntPtr NativeMethodInfoPtr__CreatePixelValidationMode_b__3_Internal_Void_Int32_0;
			}

			// Token: 0x0200009F RID: 159
			[ObfuscatedName("UnityEngine.Rendering.Universal.DebugDisplaySettingsRendering/WidgetFactory/<>c__DisplayClass9_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn3 : Object
			{
				// Token: 0x06000951 RID: 2385 RVA: 0x0002C1DC File Offset: 0x0002A3DC
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn3()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn3>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn3.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000952 RID: 2386 RVA: 0x0002C228 File Offset: 0x0002A428
				[CallerCount(0)]
				public unsafe int _CreatePixelValidationChannels_b__0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn3.NativeMethodInfoPtr__CreatePixelValidationChannels_b__0_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000953 RID: 2387 RVA: 0x0002C278 File Offset: 0x0002A478
				[CallerCount(0)]
				public unsafe int _CreatePixelValidationChannels_b__2()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn3.NativeMethodInfoPtr__CreatePixelValidationChannels_b__2_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000954 RID: 2388 RVA: 0x0002C2C8 File Offset: 0x0002A4C8
				[CallerCount(0)]
				public unsafe void _CreatePixelValidationChannels_b__3(int value)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn3.NativeMethodInfoPtr__CreatePixelValidationChannels_b__3_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x06000955 RID: 2389 RVA: 0x0002C31C File Offset: 0x0002A51C
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn3()
				{
					Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn3>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory>.NativeClassPtr, "<>c__DisplayClass9_0");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn3>.NativeClassPtr);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn3.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn3>.NativeClassPtr, "data");
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn3.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn3>.NativeClassPtr, 100664277);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn3.NativeMethodInfoPtr__CreatePixelValidationChannels_b__0_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn3>.NativeClassPtr, 100664278);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn3.NativeMethodInfoPtr__CreatePixelValidationChannels_b__2_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn3>.NativeClassPtr, 100664279);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn3.NativeMethodInfoPtr__CreatePixelValidationChannels_b__3_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn3>.NativeClassPtr, 100664280);
				}

				// Token: 0x06000956 RID: 2390 RVA: 0x00003CC3 File Offset: 0x00001EC3
				public ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn3(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000348 RID: 840
				// (get) Token: 0x06000957 RID: 2391 RVA: 0x0002C3AC File Offset: 0x0002A5AC
				// (set) Token: 0x06000958 RID: 2392 RVA: 0x0002C3E0 File Offset: 0x0002A5E0
				public unsafe DebugDisplaySettingsRendering data
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn3.NativeFieldInfoPtr_data);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettingsRendering>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn3.NativeFieldInfoPtr_data), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000713 RID: 1811
				private static readonly IntPtr NativeFieldInfoPtr_data;

				// Token: 0x04000714 RID: 1812
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x04000715 RID: 1813
				private static readonly IntPtr NativeMethodInfoPtr__CreatePixelValidationChannels_b__0_Internal_Int32_0;

				// Token: 0x04000716 RID: 1814
				private static readonly IntPtr NativeMethodInfoPtr__CreatePixelValidationChannels_b__2_Internal_Int32_0;

				// Token: 0x04000717 RID: 1815
				private static readonly IntPtr NativeMethodInfoPtr__CreatePixelValidationChannels_b__3_Internal_Void_Int32_0;
			}

			// Token: 0x020000A0 RID: 160
			[ObfuscatedName("UnityEngine.Rendering.Universal.DebugDisplaySettingsRendering/WidgetFactory/<>c__DisplayClass10_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi0 : Object
			{
				// Token: 0x06000959 RID: 2393 RVA: 0x0002C408 File Offset: 0x0002A608
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi0()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi0>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600095A RID: 2394 RVA: 0x0002C454 File Offset: 0x0002A654
				[CallerCount(0)]
				public unsafe float _CreatePixelValueRangeMin_b__0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi0.NativeMethodInfoPtr__CreatePixelValueRangeMin_b__0_Internal_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x0600095B RID: 2395 RVA: 0x0002C4A4 File Offset: 0x0002A6A4
				[CallerCount(0)]
				public unsafe void _CreatePixelValueRangeMin_b__1(float value)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi0.NativeMethodInfoPtr__CreatePixelValueRangeMin_b__1_Internal_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x0600095C RID: 2396 RVA: 0x0002C4F8 File Offset: 0x0002A6F8
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi0()
				{
					Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory>.NativeClassPtr, "<>c__DisplayClass10_0");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi0>.NativeClassPtr);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi0.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi0>.NativeClassPtr, "data");
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi0>.NativeClassPtr, 100664281);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi0.NativeMethodInfoPtr__CreatePixelValueRangeMin_b__0_Internal_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi0>.NativeClassPtr, 100664282);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi0.NativeMethodInfoPtr__CreatePixelValueRangeMin_b__1_Internal_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi0>.NativeClassPtr, 100664283);
				}

				// Token: 0x0600095D RID: 2397 RVA: 0x00003CC3 File Offset: 0x00001EC3
				public ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi0(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000349 RID: 841
				// (get) Token: 0x0600095E RID: 2398 RVA: 0x0002C574 File Offset: 0x0002A774
				// (set) Token: 0x0600095F RID: 2399 RVA: 0x0002C5A8 File Offset: 0x0002A7A8
				public unsafe DebugDisplaySettingsRendering data
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi0.NativeFieldInfoPtr_data);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettingsRendering>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi0.NativeFieldInfoPtr_data), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000718 RID: 1816
				private static readonly IntPtr NativeFieldInfoPtr_data;

				// Token: 0x04000719 RID: 1817
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x0400071A RID: 1818
				private static readonly IntPtr NativeMethodInfoPtr__CreatePixelValueRangeMin_b__0_Internal_Single_0;

				// Token: 0x0400071B RID: 1819
				private static readonly IntPtr NativeMethodInfoPtr__CreatePixelValueRangeMin_b__1_Internal_Void_Single_0;
			}

			// Token: 0x020000A1 RID: 161
			[ObfuscatedName("UnityEngine.Rendering.Universal.DebugDisplaySettingsRendering/WidgetFactory/<>c__DisplayClass11_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi1 : Object
			{
				// Token: 0x06000960 RID: 2400 RVA: 0x0002C5D0 File Offset: 0x0002A7D0
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi1()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi1>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi1.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000961 RID: 2401 RVA: 0x0002C61C File Offset: 0x0002A81C
				[CallerCount(0)]
				public unsafe float _CreatePixelValueRangeMax_b__0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi1.NativeMethodInfoPtr__CreatePixelValueRangeMax_b__0_Internal_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000962 RID: 2402 RVA: 0x0002C66C File Offset: 0x0002A86C
				[CallerCount(0)]
				public unsafe void _CreatePixelValueRangeMax_b__1(float value)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi1.NativeMethodInfoPtr__CreatePixelValueRangeMax_b__1_Internal_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x06000963 RID: 2403 RVA: 0x0002C6C0 File Offset: 0x0002A8C0
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi1()
				{
					Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory>.NativeClassPtr, "<>c__DisplayClass11_0");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi1>.NativeClassPtr);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi1.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi1>.NativeClassPtr, "data");
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi1.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi1>.NativeClassPtr, 100664284);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi1.NativeMethodInfoPtr__CreatePixelValueRangeMax_b__0_Internal_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi1>.NativeClassPtr, 100664285);
					DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi1.NativeMethodInfoPtr__CreatePixelValueRangeMax_b__1_Internal_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi1>.NativeClassPtr, 100664286);
				}

				// Token: 0x06000964 RID: 2404 RVA: 0x00003CC3 File Offset: 0x00001EC3
				public ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi1(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x1700034A RID: 842
				// (get) Token: 0x06000965 RID: 2405 RVA: 0x0002C73C File Offset: 0x0002A93C
				// (set) Token: 0x06000966 RID: 2406 RVA: 0x0002C770 File Offset: 0x0002A970
				public unsafe DebugDisplaySettingsRendering data
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi1.NativeFieldInfoPtr_data);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettingsRendering>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi1.NativeFieldInfoPtr_data), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x0400071C RID: 1820
				private static readonly IntPtr NativeFieldInfoPtr_data;

				// Token: 0x0400071D RID: 1821
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x0400071E RID: 1822
				private static readonly IntPtr NativeMethodInfoPtr__CreatePixelValueRangeMax_b__0_Internal_Single_0;

				// Token: 0x0400071F RID: 1823
				private static readonly IntPtr NativeMethodInfoPtr__CreatePixelValueRangeMax_b__1_Internal_Void_Single_0;
			}
		}

		// Token: 0x020000A2 RID: 162
		public class SettingsPanel : DebugDisplaySettingsPanel
		{
			// Token: 0x1700034B RID: 843
			// (get) Token: 0x06000967 RID: 2407 RVA: 0x0002C798 File Offset: 0x0002A998
			public unsafe override string PanelName
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 728496, XrefRangeEnd = 728498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugDisplaySettingsRendering.SettingsPanel.NativeMethodInfoPtr_get_PanelName_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06000968 RID: 2408 RVA: 0x0002C7F0 File Offset: 0x0002A9F0
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 728639, RefRangeEnd = 728640, XrefRangeStart = 728498, XrefRangeEnd = 728639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SettingsPanel(DebugDisplaySettingsRendering data)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugDisplaySettingsRendering.SettingsPanel>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.SettingsPanel.NativeMethodInfoPtr__ctor_Public_Void_DebugDisplaySettingsRendering_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000969 RID: 2409 RVA: 0x0002C854 File Offset: 0x0002AA54
			// Note: this type is marked as 'beforefieldinit'.
			static SettingsPanel()
			{
				Il2CppClassPointerStore<DebugDisplaySettingsRendering.SettingsPanel>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugDisplaySettingsRendering>.NativeClassPtr, "SettingsPanel");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsRendering.SettingsPanel>.NativeClassPtr);
				DebugDisplaySettingsRendering.SettingsPanel.NativeMethodInfoPtr_get_PanelName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.SettingsPanel>.NativeClassPtr, 100664287);
				DebugDisplaySettingsRendering.SettingsPanel.NativeMethodInfoPtr__ctor_Public_Void_DebugDisplaySettingsRendering_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.SettingsPanel>.NativeClassPtr, 100664288);
			}

			// Token: 0x0600096A RID: 2410 RVA: 0x000244B3 File Offset: 0x000226B3
			public SettingsPanel(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000720 RID: 1824
			private static readonly IntPtr NativeMethodInfoPtr_get_PanelName_Public_Virtual_get_String_0;

			// Token: 0x04000721 RID: 1825
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DebugDisplaySettingsRendering_0;

			// Token: 0x020000A3 RID: 163
			[ObfuscatedName("UnityEngine.Rendering.Universal.DebugDisplaySettingsRendering/SettingsPanel/<>c__DisplayClass2_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedDedaUnique : Object
			{
				// Token: 0x0600096B RID: 2411 RVA: 0x0002C8A8 File Offset: 0x0002AAA8
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedDedaUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugDisplaySettingsRendering.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedDedaUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedDedaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600096C RID: 2412 RVA: 0x0002C8F4 File Offset: 0x0002AAF4
				[CallerCount(0)]
				public unsafe bool __ctor_b__0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsRendering.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedDedaUnique.NativeMethodInfoPtr___ctor_b__0_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x0600096D RID: 2413 RVA: 0x0002C944 File Offset: 0x0002AB44
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedDedaUnique()
				{
					Il2CppClassPointerStore<DebugDisplaySettingsRendering.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedDedaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugDisplaySettingsRendering.SettingsPanel>.NativeClassPtr, "<>c__DisplayClass2_0");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsRendering.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedDedaUnique>.NativeClassPtr);
					DebugDisplaySettingsRendering.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedDedaUnique.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsRendering.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedDedaUnique>.NativeClassPtr, "data");
					DebugDisplaySettingsRendering.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedDedaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedDedaUnique>.NativeClassPtr, 100664289);
					DebugDisplaySettingsRendering.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedDedaUnique.NativeMethodInfoPtr___ctor_b__0_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsRendering.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedDedaUnique>.NativeClassPtr, 100664290);
				}

				// Token: 0x0600096E RID: 2414 RVA: 0x00003CC3 File Offset: 0x00001EC3
				public ObjectCompilerGeneratedNPrivateSealedDedaUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x1700034C RID: 844
				// (get) Token: 0x0600096F RID: 2415 RVA: 0x0002C9AC File Offset: 0x0002ABAC
				// (set) Token: 0x06000970 RID: 2416 RVA: 0x0002C9E0 File Offset: 0x0002ABE0
				public unsafe DebugDisplaySettingsRendering data
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedDedaUnique.NativeFieldInfoPtr_data);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettingsRendering>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsRendering.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedDedaUnique.NativeFieldInfoPtr_data), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000722 RID: 1826
				private static readonly IntPtr NativeFieldInfoPtr_data;

				// Token: 0x04000723 RID: 1827
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x04000724 RID: 1828
				private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_Internal_Boolean_0;
			}
		}
	}
}
