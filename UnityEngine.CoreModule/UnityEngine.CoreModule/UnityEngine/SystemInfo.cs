using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace UnityEngine
{
	// Token: 0x020005E7 RID: 1511
	public sealed class SystemInfo : Object
	{
		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x06001F57 RID: 8023 RVA: 0x00065E60 File Offset: 0x00064060
		public unsafe static float batteryLevel
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 822648, RefRangeEnd = 822666, XrefRangeStart = 822646, XrefRangeEnd = 822648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_get_batteryLevel_Public_Static_get_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x06001F58 RID: 8024 RVA: 0x00065EA4 File Offset: 0x000640A4
		public unsafe static string operatingSystem
		{
			[CallerCount(29)]
			[CachedScanResults(RefRangeStart = 822668, RefRangeEnd = 822697, XrefRangeStart = 822666, XrefRangeEnd = 822668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_get_operatingSystem_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x06001F59 RID: 8025 RVA: 0x00065EE0 File Offset: 0x000640E0
		public unsafe static OperatingSystemFamily operatingSystemFamily
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 822699, RefRangeEnd = 822720, XrefRangeStart = 822697, XrefRangeEnd = 822699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_get_operatingSystemFamily_Public_Static_get_OperatingSystemFamily_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x06001F5A RID: 8026 RVA: 0x00065F24 File Offset: 0x00064124
		public unsafe static string processorType
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 822722, RefRangeEnd = 822723, XrefRangeStart = 822720, XrefRangeEnd = 822722, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_get_processorType_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x06001F5B RID: 8027 RVA: 0x00065F60 File Offset: 0x00064160
		public unsafe static int systemMemorySize
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 822725, RefRangeEnd = 822741, XrefRangeStart = 822723, XrefRangeEnd = 822725, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_get_systemMemorySize_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x06001F5C RID: 8028 RVA: 0x00065FA4 File Offset: 0x000641A4
		public unsafe static string deviceUniqueIdentifier
		{
			[CallerCount(25)]
			[CachedScanResults(RefRangeStart = 822743, RefRangeEnd = 822768, XrefRangeStart = 822741, XrefRangeEnd = 822743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_get_deviceUniqueIdentifier_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x06001F5D RID: 8029 RVA: 0x00065FE0 File Offset: 0x000641E0
		public unsafe static string deviceName
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 822770, RefRangeEnd = 822771, XrefRangeStart = 822768, XrefRangeEnd = 822770, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_get_deviceName_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x06001F5E RID: 8030 RVA: 0x0006601C File Offset: 0x0006421C
		public unsafe static string deviceModel
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 822773, RefRangeEnd = 822791, XrefRangeStart = 822771, XrefRangeEnd = 822773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_get_deviceModel_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x06001F5F RID: 8031 RVA: 0x00066058 File Offset: 0x00064258
		public unsafe static DeviceType deviceType
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 822793, RefRangeEnd = 822811, XrefRangeStart = 822791, XrefRangeEnd = 822793, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_get_deviceType_Public_Static_get_DeviceType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x06001F60 RID: 8032 RVA: 0x0006609C File Offset: 0x0006429C
		public unsafe static int graphicsMemorySize
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 822813, RefRangeEnd = 822829, XrefRangeStart = 822811, XrefRangeEnd = 822813, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_get_graphicsMemorySize_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x06001F61 RID: 8033 RVA: 0x000660E0 File Offset: 0x000642E0
		public unsafe static string graphicsDeviceName
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 822831, RefRangeEnd = 822852, XrefRangeStart = 822829, XrefRangeEnd = 822831, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_get_graphicsDeviceName_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x06001F62 RID: 8034 RVA: 0x0006611C File Offset: 0x0006431C
		public unsafe static string graphicsDeviceVendor
		{
			[CallerCount(17)]
			[CachedScanResults(RefRangeStart = 822854, RefRangeEnd = 822871, XrefRangeStart = 822852, XrefRangeEnd = 822854, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_get_graphicsDeviceVendor_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x06001F63 RID: 8035 RVA: 0x00066158 File Offset: 0x00064358
		public unsafe static UnityEngine.Rendering.GraphicsDeviceType graphicsDeviceType
		{
			[CallerCount(82)]
			[CachedScanResults(RefRangeStart = 822873, RefRangeEnd = 822955, XrefRangeStart = 822871, XrefRangeEnd = 822873, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_get_graphicsDeviceType_Public_Static_get_GraphicsDeviceType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x06001F64 RID: 8036 RVA: 0x0006619C File Offset: 0x0006439C
		public unsafe static bool graphicsUVStartsAtTop
		{
			[CallerCount(13)]
			[CachedScanResults(RefRangeStart = 822957, RefRangeEnd = 822970, XrefRangeStart = 822955, XrefRangeEnd = 822957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_get_graphicsUVStartsAtTop_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x06001F65 RID: 8037 RVA: 0x000661E0 File Offset: 0x000643E0
		public unsafe static string graphicsDeviceVersion
		{
			[CallerCount(45)]
			[CachedScanResults(RefRangeStart = 822972, RefRangeEnd = 823017, XrefRangeStart = 822970, XrefRangeEnd = 822972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_get_graphicsDeviceVersion_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x06001F66 RID: 8038 RVA: 0x0006621C File Offset: 0x0006441C
		public unsafe static int graphicsShaderLevel
		{
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 823019, RefRangeEnd = 823029, XrefRangeStart = 823017, XrefRangeEnd = 823019, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_get_graphicsShaderLevel_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x06001F67 RID: 8039 RVA: 0x00066260 File Offset: 0x00064460
		public unsafe static bool graphicsMultiThreaded
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 823031, RefRangeEnd = 823032, XrefRangeStart = 823029, XrefRangeEnd = 823031, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_get_graphicsMultiThreaded_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x06001F68 RID: 8040 RVA: 0x000662A4 File Offset: 0x000644A4
		public unsafe static bool hasHiddenSurfaceRemovalOnGPU
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 823034, RefRangeEnd = 823035, XrefRangeStart = 823032, XrefRangeEnd = 823034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_get_hasHiddenSurfaceRemovalOnGPU_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x06001F69 RID: 8041 RVA: 0x000662E8 File Offset: 0x000644E8
		public unsafe static bool supportsShadows
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 823037, RefRangeEnd = 823039, XrefRangeStart = 823035, XrefRangeEnd = 823037, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_get_supportsShadows_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x06001F6A RID: 8042 RVA: 0x0006632C File Offset: 0x0006452C
		public unsafe static UnityEngine.Rendering.CopyTextureSupport copyTextureSupport
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 823041, RefRangeEnd = 823042, XrefRangeStart = 823039, XrefRangeEnd = 823041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_get_copyTextureSupport_Public_Static_get_CopyTextureSupport_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x06001F6B RID: 8043 RVA: 0x00066370 File Offset: 0x00064570
		public unsafe static bool supportsComputeShaders
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 823044, RefRangeEnd = 823046, XrefRangeStart = 823042, XrefRangeEnd = 823044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_get_supportsComputeShaders_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06001F6C RID: 8044 RVA: 0x000663B4 File Offset: 0x000645B4
		public unsafe static bool supportsRenderTargetArrayIndexFromVertexShader
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 823048, RefRangeEnd = 823049, XrefRangeStart = 823046, XrefRangeEnd = 823048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_get_supportsRenderTargetArrayIndexFromVertexShader_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x06001F6D RID: 8045 RVA: 0x000663F8 File Offset: 0x000645F8
		public unsafe static bool supportsInstancing
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 823051, RefRangeEnd = 823056, XrefRangeStart = 823049, XrefRangeEnd = 823051, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_get_supportsInstancing_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06001F6E RID: 8046 RVA: 0x0006643C File Offset: 0x0006463C
		public unsafe static int supportedRenderTargetCount
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 823058, RefRangeEnd = 823062, XrefRangeStart = 823056, XrefRangeEnd = 823058, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_get_supportedRenderTargetCount_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x06001F6F RID: 8047 RVA: 0x00066480 File Offset: 0x00064680
		public unsafe static int supportsMultisampledTextures
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 823064, RefRangeEnd = 823067, XrefRangeStart = 823062, XrefRangeEnd = 823064, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_get_supportsMultisampledTextures_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x06001F70 RID: 8048 RVA: 0x000664C4 File Offset: 0x000646C4
		public unsafe static bool supportsMultisampleAutoResolve
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 823069, RefRangeEnd = 823071, XrefRangeStart = 823067, XrefRangeEnd = 823069, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_get_supportsMultisampleAutoResolve_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x06001F71 RID: 8049 RVA: 0x00066508 File Offset: 0x00064708
		public unsafe static bool usesReversedZBuffer
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 823073, RefRangeEnd = 823077, XrefRangeStart = 823071, XrefRangeEnd = 823073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_get_usesReversedZBuffer_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001F72 RID: 8050 RVA: 0x0006654C File Offset: 0x0006474C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 823077, XrefRangeEnd = 823082, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsValidEnumValue(Enum value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_IsValidEnumValue_Private_Static_Boolean_Enum_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001F73 RID: 8051 RVA: 0x000665AC File Offset: 0x000647AC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 823092, RefRangeEnd = 823096, XrefRangeStart = 823082, XrefRangeEnd = 823092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SupportsRenderTextureFormat(RenderTextureFormat format)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_SupportsRenderTextureFormat_Public_Static_Boolean_RenderTextureFormat_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001F74 RID: 8052 RVA: 0x00066600 File Offset: 0x00064800
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 823106, RefRangeEnd = 823107, XrefRangeStart = 823096, XrefRangeEnd = 823106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SupportsTextureFormat(TextureFormat format)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_SupportsTextureFormat_Public_Static_Boolean_TextureFormat_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x06001F75 RID: 8053 RVA: 0x00066654 File Offset: 0x00064854
		public unsafe static int maxTextureSize
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 823109, RefRangeEnd = 823116, XrefRangeStart = 823107, XrefRangeEnd = 823109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_get_maxTextureSize_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x06001F76 RID: 8054 RVA: 0x00066698 File Offset: 0x00064898
		public unsafe static int maxCubemapSize
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 823116, XrefRangeEnd = 823118, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_get_maxCubemapSize_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x06001F77 RID: 8055 RVA: 0x000666DC File Offset: 0x000648DC
		public unsafe static int maxRenderTextureSize
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 823120, RefRangeEnd = 823122, XrefRangeStart = 823118, XrefRangeEnd = 823120, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_get_maxRenderTextureSize_Internal_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x06001F78 RID: 8056 RVA: 0x00066720 File Offset: 0x00064920
		public unsafe static bool supportsGraphicsFence
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 823122, XrefRangeEnd = 823124, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_get_supportsGraphicsFence_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x06001F79 RID: 8057 RVA: 0x00066764 File Offset: 0x00064964
		public unsafe static bool supportsAsyncGPUReadback
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 823124, XrefRangeEnd = 823126, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_get_supportsAsyncGPUReadback_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x06001F7A RID: 8058 RVA: 0x000667A8 File Offset: 0x000649A8
		public unsafe static long maxGraphicsBufferSize
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 823128, RefRangeEnd = 823130, XrefRangeStart = 823126, XrefRangeEnd = 823128, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_get_maxGraphicsBufferSize_Public_Static_get_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x06001F7B RID: 8059 RVA: 0x000667EC File Offset: 0x000649EC
		public unsafe static bool supportsMultiview
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 823132, RefRangeEnd = 823134, XrefRangeStart = 823130, XrefRangeEnd = 823132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_get_supportsMultiview_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x06001F7C RID: 8060 RVA: 0x00066830 File Offset: 0x00064A30
		public unsafe static bool supportsStoreAndResolveAction
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 823136, RefRangeEnd = 823137, XrefRangeStart = 823134, XrefRangeEnd = 823136, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_get_supportsStoreAndResolveAction_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001F7D RID: 8061 RVA: 0x00066874 File Offset: 0x00064A74
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 822648, RefRangeEnd = 822666, XrefRangeStart = 822648, XrefRangeEnd = 822666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float GetBatteryLevel()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_GetBatteryLevel_Private_Static_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F7E RID: 8062 RVA: 0x000668B8 File Offset: 0x00064AB8
		[CallerCount(29)]
		[CachedScanResults(RefRangeStart = 822668, RefRangeEnd = 822697, XrefRangeStart = 822668, XrefRangeEnd = 822697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetOperatingSystem()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_GetOperatingSystem_Private_Static_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001F7F RID: 8063 RVA: 0x000668F4 File Offset: 0x00064AF4
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 822699, RefRangeEnd = 822720, XrefRangeStart = 822699, XrefRangeEnd = 822720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static OperatingSystemFamily GetOperatingSystemFamily()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_GetOperatingSystemFamily_Private_Static_OperatingSystemFamily_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F80 RID: 8064 RVA: 0x00066938 File Offset: 0x00064B38
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 822722, RefRangeEnd = 822723, XrefRangeStart = 822722, XrefRangeEnd = 822723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetProcessorType()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_GetProcessorType_Private_Static_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001F81 RID: 8065 RVA: 0x00066974 File Offset: 0x00064B74
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 822725, RefRangeEnd = 822741, XrefRangeStart = 822725, XrefRangeEnd = 822741, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetPhysicalMemoryMB()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_GetPhysicalMemoryMB_Private_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F82 RID: 8066 RVA: 0x000669B8 File Offset: 0x00064BB8
		[CallerCount(25)]
		[CachedScanResults(RefRangeStart = 822743, RefRangeEnd = 822768, XrefRangeStart = 822743, XrefRangeEnd = 822768, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetDeviceUniqueIdentifier()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_GetDeviceUniqueIdentifier_Private_Static_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001F83 RID: 8067 RVA: 0x000669F4 File Offset: 0x00064BF4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 822770, RefRangeEnd = 822771, XrefRangeStart = 822770, XrefRangeEnd = 822771, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetDeviceName()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_GetDeviceName_Private_Static_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001F84 RID: 8068 RVA: 0x00066A30 File Offset: 0x00064C30
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 822773, RefRangeEnd = 822791, XrefRangeStart = 822773, XrefRangeEnd = 822791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetDeviceModel()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_GetDeviceModel_Private_Static_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001F85 RID: 8069 RVA: 0x00066A6C File Offset: 0x00064C6C
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 822793, RefRangeEnd = 822811, XrefRangeStart = 822793, XrefRangeEnd = 822811, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DeviceType GetDeviceType()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_GetDeviceType_Private_Static_DeviceType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F86 RID: 8070 RVA: 0x00066AB0 File Offset: 0x00064CB0
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 822813, RefRangeEnd = 822829, XrefRangeStart = 822813, XrefRangeEnd = 822829, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetGraphicsMemorySize()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_GetGraphicsMemorySize_Private_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F87 RID: 8071 RVA: 0x00066AF4 File Offset: 0x00064CF4
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 822831, RefRangeEnd = 822852, XrefRangeStart = 822831, XrefRangeEnd = 822852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetGraphicsDeviceName()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_GetGraphicsDeviceName_Private_Static_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001F88 RID: 8072 RVA: 0x00066B30 File Offset: 0x00064D30
		[CallerCount(17)]
		[CachedScanResults(RefRangeStart = 822854, RefRangeEnd = 822871, XrefRangeStart = 822854, XrefRangeEnd = 822871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetGraphicsDeviceVendor()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_GetGraphicsDeviceVendor_Private_Static_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001F89 RID: 8073 RVA: 0x00066B6C File Offset: 0x00064D6C
		[CallerCount(82)]
		[CachedScanResults(RefRangeStart = 822873, RefRangeEnd = 822955, XrefRangeStart = 822873, XrefRangeEnd = 822955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnityEngine.Rendering.GraphicsDeviceType GetGraphicsDeviceType()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_GetGraphicsDeviceType_Private_Static_GraphicsDeviceType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F8A RID: 8074 RVA: 0x00066BB0 File Offset: 0x00064DB0
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 822957, RefRangeEnd = 822970, XrefRangeStart = 822957, XrefRangeEnd = 822970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetGraphicsUVStartsAtTop()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_GetGraphicsUVStartsAtTop_Private_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F8B RID: 8075 RVA: 0x00066BF4 File Offset: 0x00064DF4
		[CallerCount(45)]
		[CachedScanResults(RefRangeStart = 822972, RefRangeEnd = 823017, XrefRangeStart = 822972, XrefRangeEnd = 823017, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetGraphicsDeviceVersion()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_GetGraphicsDeviceVersion_Private_Static_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001F8C RID: 8076 RVA: 0x00066C30 File Offset: 0x00064E30
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 823019, RefRangeEnd = 823029, XrefRangeStart = 823019, XrefRangeEnd = 823029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetGraphicsShaderLevel()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_GetGraphicsShaderLevel_Private_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F8D RID: 8077 RVA: 0x00066C74 File Offset: 0x00064E74
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 823031, RefRangeEnd = 823032, XrefRangeStart = 823031, XrefRangeEnd = 823032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetGraphicsMultiThreaded()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_GetGraphicsMultiThreaded_Private_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F8E RID: 8078 RVA: 0x00066CB8 File Offset: 0x00064EB8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 823034, RefRangeEnd = 823035, XrefRangeStart = 823034, XrefRangeEnd = 823035, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasHiddenSurfaceRemovalOnGPU()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_HasHiddenSurfaceRemovalOnGPU_Private_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F8F RID: 8079 RVA: 0x00066CFC File Offset: 0x00064EFC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 823037, RefRangeEnd = 823039, XrefRangeStart = 823037, XrefRangeEnd = 823039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SupportsShadows()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_SupportsShadows_Private_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F90 RID: 8080 RVA: 0x00066D40 File Offset: 0x00064F40
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 823041, RefRangeEnd = 823042, XrefRangeStart = 823041, XrefRangeEnd = 823042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnityEngine.Rendering.CopyTextureSupport GetCopyTextureSupport()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_GetCopyTextureSupport_Private_Static_CopyTextureSupport_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F91 RID: 8081 RVA: 0x00066D84 File Offset: 0x00064F84
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 823044, RefRangeEnd = 823046, XrefRangeStart = 823044, XrefRangeEnd = 823046, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SupportsComputeShaders()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_SupportsComputeShaders_Private_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F92 RID: 8082 RVA: 0x00066DC8 File Offset: 0x00064FC8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 823048, RefRangeEnd = 823049, XrefRangeStart = 823048, XrefRangeEnd = 823049, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SupportsRenderTargetArrayIndexFromVertexShader()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_SupportsRenderTargetArrayIndexFromVertexShader_Private_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F93 RID: 8083 RVA: 0x00066E0C File Offset: 0x0006500C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 823051, RefRangeEnd = 823056, XrefRangeStart = 823051, XrefRangeEnd = 823056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SupportsInstancing()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_SupportsInstancing_Private_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F94 RID: 8084 RVA: 0x00066E50 File Offset: 0x00065050
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 823058, RefRangeEnd = 823062, XrefRangeStart = 823058, XrefRangeEnd = 823062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SupportedRenderTargetCount()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_SupportedRenderTargetCount_Private_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F95 RID: 8085 RVA: 0x00066E94 File Offset: 0x00065094
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 823064, RefRangeEnd = 823067, XrefRangeStart = 823064, XrefRangeEnd = 823067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SupportsMultisampledTextures()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_SupportsMultisampledTextures_Private_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F96 RID: 8086 RVA: 0x00066ED8 File Offset: 0x000650D8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 823069, RefRangeEnd = 823071, XrefRangeStart = 823069, XrefRangeEnd = 823071, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SupportsMultisampleAutoResolve()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_SupportsMultisampleAutoResolve_Private_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F97 RID: 8087 RVA: 0x00066F1C File Offset: 0x0006511C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 823073, RefRangeEnd = 823077, XrefRangeStart = 823073, XrefRangeEnd = 823077, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool UsesReversedZBuffer()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_UsesReversedZBuffer_Private_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F98 RID: 8088 RVA: 0x00066F60 File Offset: 0x00065160
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 823137, XrefRangeEnd = 823139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasRenderTextureNative(RenderTextureFormat format)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_HasRenderTextureNative_Private_Static_Boolean_RenderTextureFormat_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001F99 RID: 8089 RVA: 0x00066FB4 File Offset: 0x000651B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 823139, XrefRangeEnd = 823141, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SupportsTextureFormatNative(TextureFormat format)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_SupportsTextureFormatNative_Private_Static_Boolean_TextureFormat_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001F9A RID: 8090 RVA: 0x00067008 File Offset: 0x00065208
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 823109, RefRangeEnd = 823116, XrefRangeStart = 823109, XrefRangeEnd = 823116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetMaxTextureSize()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_GetMaxTextureSize_Private_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F9B RID: 8091 RVA: 0x0006704C File Offset: 0x0006524C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetMaxCubemapSize()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_GetMaxCubemapSize_Private_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F9C RID: 8092 RVA: 0x00067090 File Offset: 0x00065290
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 823120, RefRangeEnd = 823122, XrefRangeStart = 823120, XrefRangeEnd = 823122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetMaxRenderTextureSize()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_GetMaxRenderTextureSize_Private_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F9D RID: 8093 RVA: 0x000670D4 File Offset: 0x000652D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SupportsGPUFence()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_SupportsGPUFence_Private_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F9E RID: 8094 RVA: 0x00067118 File Offset: 0x00065318
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SupportsAsyncGPUReadback()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_SupportsAsyncGPUReadback_Private_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F9F RID: 8095 RVA: 0x0006715C File Offset: 0x0006535C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 823128, RefRangeEnd = 823130, XrefRangeStart = 823128, XrefRangeEnd = 823130, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long MaxGraphicsBufferSize()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_MaxGraphicsBufferSize_Private_Static_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001FA0 RID: 8096 RVA: 0x000671A0 File Offset: 0x000653A0
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 823143, RefRangeEnd = 823161, XrefRangeStart = 823141, XrefRangeEnd = 823143, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsFormatSupported(UnityEngine.Experimental.Rendering.GraphicsFormat format, UnityEngine.Experimental.Rendering.FormatUsage usage)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref usage;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_IsFormatSupported_Public_Static_Boolean_GraphicsFormat_FormatUsage_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001FA1 RID: 8097 RVA: 0x00067208 File Offset: 0x00065408
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 823163, RefRangeEnd = 823166, XrefRangeStart = 823161, XrefRangeEnd = 823163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnityEngine.Experimental.Rendering.GraphicsFormat GetCompatibleFormat(UnityEngine.Experimental.Rendering.GraphicsFormat format, UnityEngine.Experimental.Rendering.FormatUsage usage)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref usage;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_GetCompatibleFormat_Public_Static_GraphicsFormat_GraphicsFormat_FormatUsage_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001FA2 RID: 8098 RVA: 0x00067270 File Offset: 0x00065470
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 823168, RefRangeEnd = 823187, XrefRangeStart = 823166, XrefRangeEnd = 823168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnityEngine.Experimental.Rendering.GraphicsFormat GetGraphicsFormat(UnityEngine.Experimental.Rendering.DefaultFormat format)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_GetGraphicsFormat_Public_Static_GraphicsFormat_DefaultFormat_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001FA3 RID: 8099 RVA: 0x000672C4 File Offset: 0x000654C4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 823189, RefRangeEnd = 823193, XrefRangeStart = 823187, XrefRangeEnd = 823189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetRenderTextureSupportedMSAASampleCount(RenderTextureDescriptor desc)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref desc;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_GetRenderTextureSupportedMSAASampleCount_Public_Static_Int32_RenderTextureDescriptor_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001FA4 RID: 8100 RVA: 0x00067318 File Offset: 0x00065518
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 823132, RefRangeEnd = 823134, XrefRangeStart = 823132, XrefRangeEnd = 823134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SupportsMultiview()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_SupportsMultiview_Private_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001FA5 RID: 8101 RVA: 0x0006735C File Offset: 0x0006555C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 823136, RefRangeEnd = 823137, XrefRangeStart = 823136, XrefRangeEnd = 823137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SupportsStoreAndResolveAction()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_SupportsStoreAndResolveAction_Private_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001FA6 RID: 8102 RVA: 0x000673A0 File Offset: 0x000655A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 823193, XrefRangeEnd = 823195, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetRenderTextureSupportedMSAASampleCount_Injected(ref RenderTextureDescriptor desc)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &desc;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemInfo.NativeMethodInfoPtr_GetRenderTextureSupportedMSAASampleCount_Injected_Private_Static_Int32_byref_RenderTextureDescriptor_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001FA7 RID: 8103 RVA: 0x000673F4 File Offset: 0x000655F4
		// Note: this type is marked as 'beforefieldinit'.
		static SystemInfo()
		{
			Il2CppClassPointerStore<SystemInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "SystemInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr);
			SystemInfo.NativeMethodInfoPtr_get_batteryLevel_Public_Static_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665637);
			SystemInfo.NativeMethodInfoPtr_get_operatingSystem_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665638);
			SystemInfo.NativeMethodInfoPtr_get_operatingSystemFamily_Public_Static_get_OperatingSystemFamily_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665639);
			SystemInfo.NativeMethodInfoPtr_get_processorType_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665640);
			SystemInfo.NativeMethodInfoPtr_get_systemMemorySize_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665641);
			SystemInfo.NativeMethodInfoPtr_get_deviceUniqueIdentifier_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665642);
			SystemInfo.NativeMethodInfoPtr_get_deviceName_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665643);
			SystemInfo.NativeMethodInfoPtr_get_deviceModel_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665644);
			SystemInfo.NativeMethodInfoPtr_get_deviceType_Public_Static_get_DeviceType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665645);
			SystemInfo.NativeMethodInfoPtr_get_graphicsMemorySize_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665646);
			SystemInfo.NativeMethodInfoPtr_get_graphicsDeviceName_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665647);
			SystemInfo.NativeMethodInfoPtr_get_graphicsDeviceVendor_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665648);
			SystemInfo.NativeMethodInfoPtr_get_graphicsDeviceType_Public_Static_get_GraphicsDeviceType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665649);
			SystemInfo.NativeMethodInfoPtr_get_graphicsUVStartsAtTop_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665650);
			SystemInfo.NativeMethodInfoPtr_get_graphicsDeviceVersion_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665651);
			SystemInfo.NativeMethodInfoPtr_get_graphicsShaderLevel_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665652);
			SystemInfo.NativeMethodInfoPtr_get_graphicsMultiThreaded_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665653);
			SystemInfo.NativeMethodInfoPtr_get_hasHiddenSurfaceRemovalOnGPU_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665654);
			SystemInfo.NativeMethodInfoPtr_get_supportsShadows_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665655);
			SystemInfo.NativeMethodInfoPtr_get_copyTextureSupport_Public_Static_get_CopyTextureSupport_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665656);
			SystemInfo.NativeMethodInfoPtr_get_supportsComputeShaders_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665657);
			SystemInfo.NativeMethodInfoPtr_get_supportsRenderTargetArrayIndexFromVertexShader_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665658);
			SystemInfo.NativeMethodInfoPtr_get_supportsInstancing_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665659);
			SystemInfo.NativeMethodInfoPtr_get_supportedRenderTargetCount_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665660);
			SystemInfo.NativeMethodInfoPtr_get_supportsMultisampledTextures_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665661);
			SystemInfo.NativeMethodInfoPtr_get_supportsMultisampleAutoResolve_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665662);
			SystemInfo.NativeMethodInfoPtr_get_usesReversedZBuffer_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665663);
			SystemInfo.NativeMethodInfoPtr_IsValidEnumValue_Private_Static_Boolean_Enum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665664);
			SystemInfo.NativeMethodInfoPtr_SupportsRenderTextureFormat_Public_Static_Boolean_RenderTextureFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665665);
			SystemInfo.NativeMethodInfoPtr_SupportsTextureFormat_Public_Static_Boolean_TextureFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665666);
			SystemInfo.NativeMethodInfoPtr_get_maxTextureSize_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665667);
			SystemInfo.NativeMethodInfoPtr_get_maxCubemapSize_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665668);
			SystemInfo.NativeMethodInfoPtr_get_maxRenderTextureSize_Internal_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665669);
			SystemInfo.NativeMethodInfoPtr_get_supportsGraphicsFence_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665670);
			SystemInfo.NativeMethodInfoPtr_get_supportsAsyncGPUReadback_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665671);
			SystemInfo.NativeMethodInfoPtr_get_maxGraphicsBufferSize_Public_Static_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665672);
			SystemInfo.NativeMethodInfoPtr_get_supportsMultiview_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665673);
			SystemInfo.NativeMethodInfoPtr_get_supportsStoreAndResolveAction_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665674);
			SystemInfo.NativeMethodInfoPtr_GetBatteryLevel_Private_Static_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665675);
			SystemInfo.NativeMethodInfoPtr_GetOperatingSystem_Private_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665676);
			SystemInfo.NativeMethodInfoPtr_GetOperatingSystemFamily_Private_Static_OperatingSystemFamily_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665677);
			SystemInfo.NativeMethodInfoPtr_GetProcessorType_Private_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665678);
			SystemInfo.NativeMethodInfoPtr_GetPhysicalMemoryMB_Private_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665679);
			SystemInfo.NativeMethodInfoPtr_GetDeviceUniqueIdentifier_Private_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665680);
			SystemInfo.NativeMethodInfoPtr_GetDeviceName_Private_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665681);
			SystemInfo.NativeMethodInfoPtr_GetDeviceModel_Private_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665682);
			SystemInfo.NativeMethodInfoPtr_GetDeviceType_Private_Static_DeviceType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665683);
			SystemInfo.NativeMethodInfoPtr_GetGraphicsMemorySize_Private_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665684);
			SystemInfo.NativeMethodInfoPtr_GetGraphicsDeviceName_Private_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665685);
			SystemInfo.NativeMethodInfoPtr_GetGraphicsDeviceVendor_Private_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665686);
			SystemInfo.NativeMethodInfoPtr_GetGraphicsDeviceType_Private_Static_GraphicsDeviceType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665687);
			SystemInfo.NativeMethodInfoPtr_GetGraphicsUVStartsAtTop_Private_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665688);
			SystemInfo.NativeMethodInfoPtr_GetGraphicsDeviceVersion_Private_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665689);
			SystemInfo.NativeMethodInfoPtr_GetGraphicsShaderLevel_Private_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665690);
			SystemInfo.NativeMethodInfoPtr_GetGraphicsMultiThreaded_Private_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665691);
			SystemInfo.NativeMethodInfoPtr_HasHiddenSurfaceRemovalOnGPU_Private_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665692);
			SystemInfo.NativeMethodInfoPtr_SupportsShadows_Private_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665693);
			SystemInfo.NativeMethodInfoPtr_GetCopyTextureSupport_Private_Static_CopyTextureSupport_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665694);
			SystemInfo.NativeMethodInfoPtr_SupportsComputeShaders_Private_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665695);
			SystemInfo.NativeMethodInfoPtr_SupportsRenderTargetArrayIndexFromVertexShader_Private_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665696);
			SystemInfo.NativeMethodInfoPtr_SupportsInstancing_Private_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665697);
			SystemInfo.NativeMethodInfoPtr_SupportedRenderTargetCount_Private_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665698);
			SystemInfo.NativeMethodInfoPtr_SupportsMultisampledTextures_Private_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665699);
			SystemInfo.NativeMethodInfoPtr_SupportsMultisampleAutoResolve_Private_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665700);
			SystemInfo.NativeMethodInfoPtr_UsesReversedZBuffer_Private_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665701);
			SystemInfo.NativeMethodInfoPtr_HasRenderTextureNative_Private_Static_Boolean_RenderTextureFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665702);
			SystemInfo.NativeMethodInfoPtr_SupportsTextureFormatNative_Private_Static_Boolean_TextureFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665703);
			SystemInfo.NativeMethodInfoPtr_GetMaxTextureSize_Private_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665704);
			SystemInfo.NativeMethodInfoPtr_GetMaxCubemapSize_Private_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665705);
			SystemInfo.NativeMethodInfoPtr_GetMaxRenderTextureSize_Private_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665706);
			SystemInfo.NativeMethodInfoPtr_SupportsGPUFence_Private_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665707);
			SystemInfo.NativeMethodInfoPtr_SupportsAsyncGPUReadback_Private_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665708);
			SystemInfo.NativeMethodInfoPtr_MaxGraphicsBufferSize_Private_Static_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665709);
			SystemInfo.NativeMethodInfoPtr_IsFormatSupported_Public_Static_Boolean_GraphicsFormat_FormatUsage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665710);
			SystemInfo.NativeMethodInfoPtr_GetCompatibleFormat_Public_Static_GraphicsFormat_GraphicsFormat_FormatUsage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665711);
			SystemInfo.NativeMethodInfoPtr_GetGraphicsFormat_Public_Static_GraphicsFormat_DefaultFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665712);
			SystemInfo.NativeMethodInfoPtr_GetRenderTextureSupportedMSAASampleCount_Public_Static_Int32_RenderTextureDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665713);
			SystemInfo.NativeMethodInfoPtr_SupportsMultiview_Private_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665714);
			SystemInfo.NativeMethodInfoPtr_SupportsStoreAndResolveAction_Private_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665715);
			SystemInfo.NativeMethodInfoPtr_GetRenderTextureSupportedMSAASampleCount_Injected_Private_Static_Int32_byref_RenderTextureDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemInfo>.NativeClassPtr, 100665716);
			SystemInfo.GetBatteryStatusDelegateField = IL2CPP.ResolveICall<SystemInfo.GetBatteryStatusDelegate>("UnityEngine.SystemInfo::GetBatteryStatus");
			SystemInfo.GetProcessorFrequencyMHzDelegateField = IL2CPP.ResolveICall<SystemInfo.GetProcessorFrequencyMHzDelegate>("UnityEngine.SystemInfo::GetProcessorFrequencyMHz");
			SystemInfo.GetProcessorCountDelegateField = IL2CPP.ResolveICall<SystemInfo.GetProcessorCountDelegate>("UnityEngine.SystemInfo::GetProcessorCount");
			SystemInfo.SupportsAccelerometerDelegateField = IL2CPP.ResolveICall<SystemInfo.SupportsAccelerometerDelegate>("UnityEngine.SystemInfo::SupportsAccelerometer");
			SystemInfo.IsGyroAvailableDelegateField = IL2CPP.ResolveICall<SystemInfo.IsGyroAvailableDelegate>("UnityEngine.SystemInfo::IsGyroAvailable");
			SystemInfo.SupportsLocationServiceDelegateField = IL2CPP.ResolveICall<SystemInfo.SupportsLocationServiceDelegate>("UnityEngine.SystemInfo::SupportsLocationService");
			SystemInfo.SupportsVibrationDelegateField = IL2CPP.ResolveICall<SystemInfo.SupportsVibrationDelegate>("UnityEngine.SystemInfo::SupportsVibration");
			SystemInfo.SupportsAudioDelegateField = IL2CPP.ResolveICall<SystemInfo.SupportsAudioDelegate>("UnityEngine.SystemInfo::SupportsAudio");
			SystemInfo.GetGraphicsDeviceIDDelegateField = IL2CPP.ResolveICall<SystemInfo.GetGraphicsDeviceIDDelegate>("UnityEngine.SystemInfo::GetGraphicsDeviceID");
			SystemInfo.GetGraphicsDeviceVendorIDDelegateField = IL2CPP.ResolveICall<SystemInfo.GetGraphicsDeviceVendorIDDelegate>("UnityEngine.SystemInfo::GetGraphicsDeviceVendorID");
			SystemInfo.GetRenderingThreadingModeDelegateField = IL2CPP.ResolveICall<SystemInfo.GetRenderingThreadingModeDelegate>("UnityEngine.SystemInfo::GetRenderingThreadingMode");
			SystemInfo.HasDynamicUniformArrayIndexingInFragmentShadersDelegateField = IL2CPP.ResolveICall<SystemInfo.HasDynamicUniformArrayIndexingInFragmentShadersDelegate>("UnityEngine.SystemInfo::HasDynamicUniformArrayIndexingInFragmentShaders");
			SystemInfo.SupportsRawShadowDepthSamplingDelegateField = IL2CPP.ResolveICall<SystemInfo.SupportsRawShadowDepthSamplingDelegate>("UnityEngine.SystemInfo::SupportsRawShadowDepthSampling");
			SystemInfo.SupportsMotionVectorsDelegateField = IL2CPP.ResolveICall<SystemInfo.SupportsMotionVectorsDelegate>("UnityEngine.SystemInfo::SupportsMotionVectors");
			SystemInfo.Supports3DTexturesDelegateField = IL2CPP.ResolveICall<SystemInfo.Supports3DTexturesDelegate>("UnityEngine.SystemInfo::Supports3DTextures");
			SystemInfo.SupportsCompressed3DTexturesDelegateField = IL2CPP.ResolveICall<SystemInfo.SupportsCompressed3DTexturesDelegate>("UnityEngine.SystemInfo::SupportsCompressed3DTextures");
			SystemInfo.Supports2DArrayTexturesDelegateField = IL2CPP.ResolveICall<SystemInfo.Supports2DArrayTexturesDelegate>("UnityEngine.SystemInfo::Supports2DArrayTextures");
			SystemInfo.Supports3DRenderTexturesDelegateField = IL2CPP.ResolveICall<SystemInfo.Supports3DRenderTexturesDelegate>("UnityEngine.SystemInfo::Supports3DRenderTextures");
			SystemInfo.SupportsCubemapArrayTexturesDelegateField = IL2CPP.ResolveICall<SystemInfo.SupportsCubemapArrayTexturesDelegate>("UnityEngine.SystemInfo::SupportsCubemapArrayTextures");
			SystemInfo.SupportsAnisotropicFilterDelegateField = IL2CPP.ResolveICall<SystemInfo.SupportsAnisotropicFilterDelegate>("UnityEngine.SystemInfo::SupportsAnisotropicFilter");
			SystemInfo.SupportsGeometryShadersDelegateField = IL2CPP.ResolveICall<SystemInfo.SupportsGeometryShadersDelegate>("UnityEngine.SystemInfo::SupportsGeometryShaders");
			SystemInfo.SupportsTessellationShadersDelegateField = IL2CPP.ResolveICall<SystemInfo.SupportsTessellationShadersDelegate>("UnityEngine.SystemInfo::SupportsTessellationShaders");
			SystemInfo.SupportsHardwareQuadTopologyDelegateField = IL2CPP.ResolveICall<SystemInfo.SupportsHardwareQuadTopologyDelegate>("UnityEngine.SystemInfo::SupportsHardwareQuadTopology");
			SystemInfo.Supports32bitsIndexBufferDelegateField = IL2CPP.ResolveICall<SystemInfo.Supports32bitsIndexBufferDelegate>("UnityEngine.SystemInfo::Supports32bitsIndexBuffer");
			SystemInfo.SupportsSparseTexturesDelegateField = IL2CPP.ResolveICall<SystemInfo.SupportsSparseTexturesDelegate>("UnityEngine.SystemInfo::SupportsSparseTextures");
			SystemInfo.SupportsSeparatedRenderTargetsBlendDelegateField = IL2CPP.ResolveICall<SystemInfo.SupportsSeparatedRenderTargetsBlendDelegate>("UnityEngine.SystemInfo::SupportsSeparatedRenderTargetsBlend");
			SystemInfo.SupportedRandomWriteTargetCountDelegateField = IL2CPP.ResolveICall<SystemInfo.SupportedRandomWriteTargetCountDelegate>("UnityEngine.SystemInfo::SupportedRandomWriteTargetCount");
			SystemInfo.MaxComputeBufferInputsVertexDelegateField = IL2CPP.ResolveICall<SystemInfo.MaxComputeBufferInputsVertexDelegate>("UnityEngine.SystemInfo::MaxComputeBufferInputsVertex");
			SystemInfo.MaxComputeBufferInputsFragmentDelegateField = IL2CPP.ResolveICall<SystemInfo.MaxComputeBufferInputsFragmentDelegate>("UnityEngine.SystemInfo::MaxComputeBufferInputsFragment");
			SystemInfo.MaxComputeBufferInputsGeometryDelegateField = IL2CPP.ResolveICall<SystemInfo.MaxComputeBufferInputsGeometryDelegate>("UnityEngine.SystemInfo::MaxComputeBufferInputsGeometry");
			SystemInfo.MaxComputeBufferInputsDomainDelegateField = IL2CPP.ResolveICall<SystemInfo.MaxComputeBufferInputsDomainDelegate>("UnityEngine.SystemInfo::MaxComputeBufferInputsDomain");
			SystemInfo.MaxComputeBufferInputsHullDelegateField = IL2CPP.ResolveICall<SystemInfo.MaxComputeBufferInputsHullDelegate>("UnityEngine.SystemInfo::MaxComputeBufferInputsHull");
			SystemInfo.MaxComputeBufferInputsComputeDelegateField = IL2CPP.ResolveICall<SystemInfo.MaxComputeBufferInputsComputeDelegate>("UnityEngine.SystemInfo::MaxComputeBufferInputsCompute");
			SystemInfo.SupportsMultisampled2DArrayTexturesDelegateField = IL2CPP.ResolveICall<SystemInfo.SupportsMultisampled2DArrayTexturesDelegate>("UnityEngine.SystemInfo::SupportsMultisampled2DArrayTextures");
			SystemInfo.SupportsTextureWrapMirrorOnceDelegateField = IL2CPP.ResolveICall<SystemInfo.SupportsTextureWrapMirrorOnceDelegate>("UnityEngine.SystemInfo::SupportsTextureWrapMirrorOnce");
			SystemInfo.SupportsBlendingOnRenderTextureFormatNativeDelegateField = IL2CPP.ResolveICall<SystemInfo.SupportsBlendingOnRenderTextureFormatNativeDelegate>("UnityEngine.SystemInfo::SupportsBlendingOnRenderTextureFormatNative");
			SystemInfo.SupportsRandomWriteOnRenderTextureFormatNativeDelegateField = IL2CPP.ResolveICall<SystemInfo.SupportsRandomWriteOnRenderTextureFormatNativeDelegate>("UnityEngine.SystemInfo::SupportsRandomWriteOnRenderTextureFormatNative");
			SystemInfo.SupportsVertexAttributeFormatNativeDelegateField = IL2CPP.ResolveICall<SystemInfo.SupportsVertexAttributeFormatNativeDelegate>("UnityEngine.SystemInfo::SupportsVertexAttributeFormatNative");
			SystemInfo.GetNPOTSupportDelegateField = IL2CPP.ResolveICall<SystemInfo.GetNPOTSupportDelegate>("UnityEngine.SystemInfo::GetNPOTSupport");
			SystemInfo.GetMaxTexture3DSizeDelegateField = IL2CPP.ResolveICall<SystemInfo.GetMaxTexture3DSizeDelegate>("UnityEngine.SystemInfo::GetMaxTexture3DSize");
			SystemInfo.GetMaxTextureArraySlicesDelegateField = IL2CPP.ResolveICall<SystemInfo.GetMaxTextureArraySlicesDelegate>("UnityEngine.SystemInfo::GetMaxTextureArraySlices");
			SystemInfo.GetMaxAnisotropyLevelDelegateField = IL2CPP.ResolveICall<SystemInfo.GetMaxAnisotropyLevelDelegate>("UnityEngine.SystemInfo::GetMaxAnisotropyLevel");
			SystemInfo.GetMaxComputeWorkGroupSizeDelegateField = IL2CPP.ResolveICall<SystemInfo.GetMaxComputeWorkGroupSizeDelegate>("UnityEngine.SystemInfo::GetMaxComputeWorkGroupSize");
			SystemInfo.GetMaxComputeWorkGroupSizeXDelegateField = IL2CPP.ResolveICall<SystemInfo.GetMaxComputeWorkGroupSizeXDelegate>("UnityEngine.SystemInfo::GetMaxComputeWorkGroupSizeX");
			SystemInfo.GetMaxComputeWorkGroupSizeYDelegateField = IL2CPP.ResolveICall<SystemInfo.GetMaxComputeWorkGroupSizeYDelegate>("UnityEngine.SystemInfo::GetMaxComputeWorkGroupSizeY");
			SystemInfo.GetMaxComputeWorkGroupSizeZDelegateField = IL2CPP.ResolveICall<SystemInfo.GetMaxComputeWorkGroupSizeZDelegate>("UnityEngine.SystemInfo::GetMaxComputeWorkGroupSizeZ");
			SystemInfo.GetComputeSubGroupSizeDelegateField = IL2CPP.ResolveICall<SystemInfo.GetComputeSubGroupSizeDelegate>("UnityEngine.SystemInfo::GetComputeSubGroupSize");
			SystemInfo.SupportsAsyncComputeDelegateField = IL2CPP.ResolveICall<SystemInfo.SupportsAsyncComputeDelegate>("UnityEngine.SystemInfo::SupportsAsyncCompute");
			SystemInfo.SupportsGpuRecorderDelegateField = IL2CPP.ResolveICall<SystemInfo.SupportsGpuRecorderDelegate>("UnityEngine.SystemInfo::SupportsGpuRecorder");
			SystemInfo.SupportsRayTracingDelegateField = IL2CPP.ResolveICall<SystemInfo.SupportsRayTracingDelegate>("UnityEngine.SystemInfo::SupportsRayTracing");
			SystemInfo.SupportsSetConstantBufferDelegateField = IL2CPP.ResolveICall<SystemInfo.SupportsSetConstantBufferDelegate>("UnityEngine.SystemInfo::SupportsSetConstantBuffer");
			SystemInfo.MinConstantBufferOffsetAlignmentDelegateField = IL2CPP.ResolveICall<SystemInfo.MinConstantBufferOffsetAlignmentDelegate>("UnityEngine.SystemInfo::MinConstantBufferOffsetAlignment");
			SystemInfo.HasMipMaxLevelDelegateField = IL2CPP.ResolveICall<SystemInfo.HasMipMaxLevelDelegate>("UnityEngine.SystemInfo::HasMipMaxLevel");
			SystemInfo.SupportsMipStreamingDelegateField = IL2CPP.ResolveICall<SystemInfo.SupportsMipStreamingDelegate>("UnityEngine.SystemInfo::SupportsMipStreaming");
			SystemInfo.UsesLoadStoreActionsDelegateField = IL2CPP.ResolveICall<SystemInfo.UsesLoadStoreActionsDelegate>("UnityEngine.SystemInfo::UsesLoadStoreActions");
			SystemInfo.GetHDRDisplaySupportFlagsDelegateField = IL2CPP.ResolveICall<SystemInfo.GetHDRDisplaySupportFlagsDelegate>("UnityEngine.SystemInfo::GetHDRDisplaySupportFlags");
			SystemInfo.SupportsConservativeRasterDelegateField = IL2CPP.ResolveICall<SystemInfo.SupportsConservativeRasterDelegate>("UnityEngine.SystemInfo::SupportsConservativeRaster");
			SystemInfo.SupportsMultisampleResolveDepthDelegateField = IL2CPP.ResolveICall<SystemInfo.SupportsMultisampleResolveDepthDelegate>("UnityEngine.SystemInfo::SupportsMultisampleResolveDepth");
		}

		// Token: 0x06001FA8 RID: 8104 RVA: 0x000039F2 File Offset: 0x00001BF2
		public SystemInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x06001FA9 RID: 8105 RVA: 0x00067DCC File Offset: 0x00065FCC
		public static BatteryStatus batteryStatus
		{
			get
			{
				return SystemInfo.GetBatteryStatus();
			}
		}

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x06001FAA RID: 8106 RVA: 0x00067DE4 File Offset: 0x00065FE4
		public static int processorFrequency
		{
			get
			{
				return SystemInfo.GetProcessorFrequencyMHz();
			}
		}

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x06001FAB RID: 8107 RVA: 0x00067DFC File Offset: 0x00065FFC
		public static int processorCount
		{
			get
			{
				return SystemInfo.GetProcessorCount();
			}
		}

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x06001FAC RID: 8108 RVA: 0x00067E14 File Offset: 0x00066014
		public static bool supportsAccelerometer
		{
			get
			{
				return SystemInfo.SupportsAccelerometer();
			}
		}

		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x06001FAD RID: 8109 RVA: 0x00067E2C File Offset: 0x0006602C
		public static bool supportsGyroscope
		{
			get
			{
				return SystemInfo.IsGyroAvailable();
			}
		}

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x06001FAE RID: 8110 RVA: 0x00067E44 File Offset: 0x00066044
		public static bool supportsLocationService
		{
			get
			{
				return SystemInfo.SupportsLocationService();
			}
		}

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x06001FAF RID: 8111 RVA: 0x00067E5C File Offset: 0x0006605C
		public static bool supportsVibration
		{
			get
			{
				return SystemInfo.SupportsVibration();
			}
		}

		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x06001FB0 RID: 8112 RVA: 0x00067E74 File Offset: 0x00066074
		public static bool supportsAudio
		{
			get
			{
				return SystemInfo.SupportsAudio();
			}
		}

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x06001FB1 RID: 8113 RVA: 0x00067E8C File Offset: 0x0006608C
		public static int graphicsDeviceID
		{
			get
			{
				return SystemInfo.GetGraphicsDeviceID();
			}
		}

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x06001FB2 RID: 8114 RVA: 0x00067EA4 File Offset: 0x000660A4
		public static int graphicsDeviceVendorID
		{
			get
			{
				return SystemInfo.GetGraphicsDeviceVendorID();
			}
		}

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x06001FB3 RID: 8115 RVA: 0x00067EBC File Offset: 0x000660BC
		public static UnityEngine.Rendering.RenderingThreadingMode renderingThreadingMode
		{
			get
			{
				return SystemInfo.GetRenderingThreadingMode();
			}
		}

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x06001FB4 RID: 8116 RVA: 0x00067ED4 File Offset: 0x000660D4
		public static bool hasDynamicUniformArrayIndexingInFragmentShaders
		{
			get
			{
				return SystemInfo.HasDynamicUniformArrayIndexingInFragmentShaders();
			}
		}

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x06001FB5 RID: 8117 RVA: 0x00067EEC File Offset: 0x000660EC
		public static bool supportsRawShadowDepthSampling
		{
			get
			{
				return SystemInfo.SupportsRawShadowDepthSampling();
			}
		}

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x06001FB6 RID: 8118 RVA: 0x00067F04 File Offset: 0x00066104
		public static bool supportsRenderTextures
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x06001FB7 RID: 8119 RVA: 0x00067F18 File Offset: 0x00066118
		public static bool supportsMotionVectors
		{
			get
			{
				return SystemInfo.SupportsMotionVectors();
			}
		}

		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x06001FB8 RID: 8120 RVA: 0x00067F30 File Offset: 0x00066130
		public static bool supportsRenderToCubemap
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x06001FB9 RID: 8121 RVA: 0x00067F44 File Offset: 0x00066144
		public static bool supportsImageEffects
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x06001FBA RID: 8122 RVA: 0x00067F58 File Offset: 0x00066158
		public static bool supports3DTextures
		{
			get
			{
				return SystemInfo.Supports3DTextures();
			}
		}

		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x06001FBB RID: 8123 RVA: 0x00067F70 File Offset: 0x00066170
		public static bool supportsCompressed3DTextures
		{
			get
			{
				return SystemInfo.SupportsCompressed3DTextures();
			}
		}

		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x06001FBC RID: 8124 RVA: 0x00067F88 File Offset: 0x00066188
		public static bool supports2DArrayTextures
		{
			get
			{
				return SystemInfo.Supports2DArrayTextures();
			}
		}

		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x06001FBD RID: 8125 RVA: 0x00067FA0 File Offset: 0x000661A0
		public static bool supports3DRenderTextures
		{
			get
			{
				return SystemInfo.Supports3DRenderTextures();
			}
		}

		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x06001FBE RID: 8126 RVA: 0x00067FB8 File Offset: 0x000661B8
		public static bool supportsCubemapArrayTextures
		{
			get
			{
				return SystemInfo.SupportsCubemapArrayTextures();
			}
		}

		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x06001FBF RID: 8127 RVA: 0x00067FD0 File Offset: 0x000661D0
		public static bool supportsAnisotropicFilter
		{
			get
			{
				return SystemInfo.SupportsAnisotropicFilter();
			}
		}

		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x06001FC0 RID: 8128 RVA: 0x00067FE8 File Offset: 0x000661E8
		public static bool supportsGeometryShaders
		{
			get
			{
				return SystemInfo.SupportsGeometryShaders();
			}
		}

		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x06001FC1 RID: 8129 RVA: 0x00068000 File Offset: 0x00066200
		public static bool supportsTessellationShaders
		{
			get
			{
				return SystemInfo.SupportsTessellationShaders();
			}
		}

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x06001FC2 RID: 8130 RVA: 0x00068018 File Offset: 0x00066218
		public static bool supportsHardwareQuadTopology
		{
			get
			{
				return SystemInfo.SupportsHardwareQuadTopology();
			}
		}

		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x06001FC3 RID: 8131 RVA: 0x00068030 File Offset: 0x00066230
		public static bool supports32bitsIndexBuffer
		{
			get
			{
				return SystemInfo.Supports32bitsIndexBuffer();
			}
		}

		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x06001FC4 RID: 8132 RVA: 0x00068048 File Offset: 0x00066248
		public static bool supportsSparseTextures
		{
			get
			{
				return SystemInfo.SupportsSparseTextures();
			}
		}

		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x06001FC5 RID: 8133 RVA: 0x00068060 File Offset: 0x00066260
		public static bool supportsSeparatedRenderTargetsBlend
		{
			get
			{
				return SystemInfo.SupportsSeparatedRenderTargetsBlend();
			}
		}

		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x06001FC6 RID: 8134 RVA: 0x00068078 File Offset: 0x00066278
		public static int supportedRandomWriteTargetCount
		{
			get
			{
				return SystemInfo.SupportedRandomWriteTargetCount();
			}
		}

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x06001FC7 RID: 8135 RVA: 0x00068090 File Offset: 0x00066290
		public static bool supportsMultisampled2DArrayTextures
		{
			get
			{
				return SystemInfo.SupportsMultisampled2DArrayTextures();
			}
		}

		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x06001FC8 RID: 8136 RVA: 0x000680A8 File Offset: 0x000662A8
		public static int supportsTextureWrapMirrorOnce
		{
			get
			{
				return SystemInfo.SupportsTextureWrapMirrorOnce();
			}
		}

		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x06001FC9 RID: 8137 RVA: 0x000680C0 File Offset: 0x000662C0
		public static int supportsStencil
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06001FCA RID: 8138 RVA: 0x000680D4 File Offset: 0x000662D4
		public static bool SupportsBlendingOnRenderTextureFormat(RenderTextureFormat format)
		{
			bool flag = !SystemInfo.IsValidEnumValue(format);
			if (flag)
			{
				throw new ArgumentException("Failed SupportsBlendingOnRenderTextureFormat; format is not a valid RenderTextureFormat");
			}
			return SystemInfo.SupportsBlendingOnRenderTextureFormatNative(format);
		}

		// Token: 0x06001FCB RID: 8139 RVA: 0x0006810C File Offset: 0x0006630C
		public static bool SupportsRandomWriteOnRenderTextureFormat(RenderTextureFormat format)
		{
			bool flag = !SystemInfo.IsValidEnumValue(format);
			if (flag)
			{
				throw new ArgumentException("Failed SupportsRandomWriteOnRenderTextureFormat; format is not a valid RenderTextureFormat");
			}
			return SystemInfo.SupportsRandomWriteOnRenderTextureFormatNative(format);
		}

		// Token: 0x06001FCC RID: 8140 RVA: 0x00068144 File Offset: 0x00066344
		public static bool SupportsVertexAttributeFormat(UnityEngine.Rendering.VertexAttributeFormat format, int dimension)
		{
			bool flag = !SystemInfo.IsValidEnumValue(format);
			if (flag)
			{
				throw new ArgumentException("Failed SupportsVertexAttributeFormat; format is not a valid VertexAttributeFormat");
			}
			bool flag2 = dimension < 1 || dimension > 4;
			if (flag2)
			{
				throw new ArgumentException("Failed SupportsVertexAttributeFormat; dimension must be in 1..4 range");
			}
			return SystemInfo.SupportsVertexAttributeFormatNative(format, dimension);
		}

		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x06001FCD RID: 8141 RVA: 0x00068194 File Offset: 0x00066394
		public static NPOTSupport npotSupport
		{
			get
			{
				return SystemInfo.GetNPOTSupport();
			}
		}

		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x06001FCE RID: 8142 RVA: 0x000681AC File Offset: 0x000663AC
		public static int maxTexture3DSize
		{
			get
			{
				return SystemInfo.GetMaxTexture3DSize();
			}
		}

		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x06001FCF RID: 8143 RVA: 0x000681C4 File Offset: 0x000663C4
		public static int maxTextureArraySlices
		{
			get
			{
				return SystemInfo.GetMaxTextureArraySlices();
			}
		}

		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x06001FD0 RID: 8144 RVA: 0x000681DC File Offset: 0x000663DC
		public static int maxAnisotropyLevel
		{
			get
			{
				return SystemInfo.GetMaxAnisotropyLevel();
			}
		}

		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x06001FD1 RID: 8145 RVA: 0x000681F4 File Offset: 0x000663F4
		public static int maxComputeBufferInputsVertex
		{
			get
			{
				return SystemInfo.MaxComputeBufferInputsVertex();
			}
		}

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x06001FD2 RID: 8146 RVA: 0x0006820C File Offset: 0x0006640C
		public static int maxComputeBufferInputsFragment
		{
			get
			{
				return SystemInfo.MaxComputeBufferInputsFragment();
			}
		}

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x06001FD3 RID: 8147 RVA: 0x00068224 File Offset: 0x00066424
		public static int maxComputeBufferInputsGeometry
		{
			get
			{
				return SystemInfo.MaxComputeBufferInputsGeometry();
			}
		}

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x06001FD4 RID: 8148 RVA: 0x0006823C File Offset: 0x0006643C
		public static int maxComputeBufferInputsDomain
		{
			get
			{
				return SystemInfo.MaxComputeBufferInputsDomain();
			}
		}

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x06001FD5 RID: 8149 RVA: 0x00068254 File Offset: 0x00066454
		public static int maxComputeBufferInputsHull
		{
			get
			{
				return SystemInfo.MaxComputeBufferInputsHull();
			}
		}

		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x06001FD6 RID: 8150 RVA: 0x0006826C File Offset: 0x0006646C
		public static int maxComputeBufferInputsCompute
		{
			get
			{
				return SystemInfo.MaxComputeBufferInputsCompute();
			}
		}

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x06001FD7 RID: 8151 RVA: 0x00068284 File Offset: 0x00066484
		public static int maxComputeWorkGroupSize
		{
			get
			{
				return SystemInfo.GetMaxComputeWorkGroupSize();
			}
		}

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x06001FD8 RID: 8152 RVA: 0x0006829C File Offset: 0x0006649C
		public static int maxComputeWorkGroupSizeX
		{
			get
			{
				return SystemInfo.GetMaxComputeWorkGroupSizeX();
			}
		}

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x06001FD9 RID: 8153 RVA: 0x000682B4 File Offset: 0x000664B4
		public static int maxComputeWorkGroupSizeY
		{
			get
			{
				return SystemInfo.GetMaxComputeWorkGroupSizeY();
			}
		}

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x06001FDA RID: 8154 RVA: 0x000682CC File Offset: 0x000664CC
		public static int maxComputeWorkGroupSizeZ
		{
			get
			{
				return SystemInfo.GetMaxComputeWorkGroupSizeZ();
			}
		}

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x06001FDB RID: 8155 RVA: 0x000682E4 File Offset: 0x000664E4
		public static int computeSubGroupSize
		{
			get
			{
				return SystemInfo.GetComputeSubGroupSize();
			}
		}

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x06001FDC RID: 8156 RVA: 0x000682FC File Offset: 0x000664FC
		public static bool supportsAsyncCompute
		{
			get
			{
				return SystemInfo.SupportsAsyncCompute();
			}
		}

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x06001FDD RID: 8157 RVA: 0x00068314 File Offset: 0x00066514
		public static bool supportsGpuRecorder
		{
			get
			{
				return SystemInfo.SupportsGpuRecorder();
			}
		}

		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x06001FDE RID: 8158 RVA: 0x0006832C File Offset: 0x0006652C
		public static bool supportsRayTracing
		{
			get
			{
				return SystemInfo.SupportsRayTracing();
			}
		}

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x06001FDF RID: 8159 RVA: 0x00068344 File Offset: 0x00066544
		public static bool supportsSetConstantBuffer
		{
			get
			{
				return SystemInfo.SupportsSetConstantBuffer();
			}
		}

		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x06001FE0 RID: 8160 RVA: 0x0006835C File Offset: 0x0006655C
		public static int constantBufferOffsetAlignment
		{
			get
			{
				return SystemInfo.MinConstantBufferOffsetAlignment();
			}
		}

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x06001FE1 RID: 8161 RVA: 0x00068374 File Offset: 0x00066574
		public static bool minConstantBufferOffsetAlignment
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x06001FE2 RID: 8162 RVA: 0x00068388 File Offset: 0x00066588
		public static bool hasMipMaxLevel
		{
			get
			{
				return SystemInfo.HasMipMaxLevel();
			}
		}

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x06001FE3 RID: 8163 RVA: 0x000683A0 File Offset: 0x000665A0
		public static bool supportsMipStreaming
		{
			get
			{
				return SystemInfo.SupportsMipStreaming();
			}
		}

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x06001FE4 RID: 8164 RVA: 0x000683B8 File Offset: 0x000665B8
		public static int graphicsPixelFillrate
		{
			get
			{
				return -1;
			}
		}

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x06001FE5 RID: 8165 RVA: 0x000683CC File Offset: 0x000665CC
		public static bool usesLoadStoreActions
		{
			get
			{
				return SystemInfo.UsesLoadStoreActions();
			}
		}

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x06001FE6 RID: 8166 RVA: 0x000683E4 File Offset: 0x000665E4
		public static HDRDisplaySupportFlags hdrDisplaySupportFlags
		{
			get
			{
				return SystemInfo.GetHDRDisplaySupportFlags();
			}
		}

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x06001FE7 RID: 8167 RVA: 0x000683FC File Offset: 0x000665FC
		public static bool supportsConservativeRaster
		{
			get
			{
				return SystemInfo.SupportsConservativeRaster();
			}
		}

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x06001FE8 RID: 8168 RVA: 0x00068414 File Offset: 0x00066614
		public static bool supportsMultisampleResolveDepth
		{
			get
			{
				return SystemInfo.SupportsMultisampleResolveDepth();
			}
		}

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x06001FE9 RID: 8169 RVA: 0x0006842C File Offset: 0x0006662C
		public static bool supportsVertexPrograms
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001FEA RID: 8170 RVA: 0x0006843F File Offset: 0x0006663F
		public static BatteryStatus GetBatteryStatus()
		{
			return SystemInfo.GetBatteryStatusDelegateField();
		}

		// Token: 0x06001FEB RID: 8171 RVA: 0x0006844B File Offset: 0x0006664B
		public static int GetProcessorFrequencyMHz()
		{
			return SystemInfo.GetProcessorFrequencyMHzDelegateField();
		}

		// Token: 0x06001FEC RID: 8172 RVA: 0x00068457 File Offset: 0x00066657
		public static int GetProcessorCount()
		{
			return SystemInfo.GetProcessorCountDelegateField();
		}

		// Token: 0x06001FED RID: 8173 RVA: 0x00068463 File Offset: 0x00066663
		public static bool SupportsAccelerometer()
		{
			return SystemInfo.SupportsAccelerometerDelegateField();
		}

		// Token: 0x06001FEE RID: 8174 RVA: 0x0006846F File Offset: 0x0006666F
		public static bool IsGyroAvailable()
		{
			return SystemInfo.IsGyroAvailableDelegateField();
		}

		// Token: 0x06001FEF RID: 8175 RVA: 0x0006847B File Offset: 0x0006667B
		public static bool SupportsLocationService()
		{
			return SystemInfo.SupportsLocationServiceDelegateField();
		}

		// Token: 0x06001FF0 RID: 8176 RVA: 0x00068487 File Offset: 0x00066687
		public static bool SupportsVibration()
		{
			return SystemInfo.SupportsVibrationDelegateField();
		}

		// Token: 0x06001FF1 RID: 8177 RVA: 0x00068493 File Offset: 0x00066693
		public static bool SupportsAudio()
		{
			return SystemInfo.SupportsAudioDelegateField();
		}

		// Token: 0x06001FF2 RID: 8178 RVA: 0x0006849F File Offset: 0x0006669F
		public static int GetGraphicsDeviceID()
		{
			return SystemInfo.GetGraphicsDeviceIDDelegateField();
		}

		// Token: 0x06001FF3 RID: 8179 RVA: 0x000684AB File Offset: 0x000666AB
		public static int GetGraphicsDeviceVendorID()
		{
			return SystemInfo.GetGraphicsDeviceVendorIDDelegateField();
		}

		// Token: 0x06001FF4 RID: 8180 RVA: 0x000684B7 File Offset: 0x000666B7
		public static UnityEngine.Rendering.RenderingThreadingMode GetRenderingThreadingMode()
		{
			return SystemInfo.GetRenderingThreadingModeDelegateField();
		}

		// Token: 0x06001FF5 RID: 8181 RVA: 0x000684C3 File Offset: 0x000666C3
		public static bool HasDynamicUniformArrayIndexingInFragmentShaders()
		{
			return SystemInfo.HasDynamicUniformArrayIndexingInFragmentShadersDelegateField();
		}

		// Token: 0x06001FF6 RID: 8182 RVA: 0x000684CF File Offset: 0x000666CF
		public static bool SupportsRawShadowDepthSampling()
		{
			return SystemInfo.SupportsRawShadowDepthSamplingDelegateField();
		}

		// Token: 0x06001FF7 RID: 8183 RVA: 0x000684DB File Offset: 0x000666DB
		public static bool SupportsMotionVectors()
		{
			return SystemInfo.SupportsMotionVectorsDelegateField();
		}

		// Token: 0x06001FF8 RID: 8184 RVA: 0x000684E7 File Offset: 0x000666E7
		public static bool Supports3DTextures()
		{
			return SystemInfo.Supports3DTexturesDelegateField();
		}

		// Token: 0x06001FF9 RID: 8185 RVA: 0x000684F3 File Offset: 0x000666F3
		public static bool SupportsCompressed3DTextures()
		{
			return SystemInfo.SupportsCompressed3DTexturesDelegateField();
		}

		// Token: 0x06001FFA RID: 8186 RVA: 0x000684FF File Offset: 0x000666FF
		public static bool Supports2DArrayTextures()
		{
			return SystemInfo.Supports2DArrayTexturesDelegateField();
		}

		// Token: 0x06001FFB RID: 8187 RVA: 0x0006850B File Offset: 0x0006670B
		public static bool Supports3DRenderTextures()
		{
			return SystemInfo.Supports3DRenderTexturesDelegateField();
		}

		// Token: 0x06001FFC RID: 8188 RVA: 0x00068517 File Offset: 0x00066717
		public static bool SupportsCubemapArrayTextures()
		{
			return SystemInfo.SupportsCubemapArrayTexturesDelegateField();
		}

		// Token: 0x06001FFD RID: 8189 RVA: 0x00068523 File Offset: 0x00066723
		public static bool SupportsAnisotropicFilter()
		{
			return SystemInfo.SupportsAnisotropicFilterDelegateField();
		}

		// Token: 0x06001FFE RID: 8190 RVA: 0x0006852F File Offset: 0x0006672F
		public static bool SupportsGeometryShaders()
		{
			return SystemInfo.SupportsGeometryShadersDelegateField();
		}

		// Token: 0x06001FFF RID: 8191 RVA: 0x0006853B File Offset: 0x0006673B
		public static bool SupportsTessellationShaders()
		{
			return SystemInfo.SupportsTessellationShadersDelegateField();
		}

		// Token: 0x06002000 RID: 8192 RVA: 0x00068547 File Offset: 0x00066747
		public static bool SupportsHardwareQuadTopology()
		{
			return SystemInfo.SupportsHardwareQuadTopologyDelegateField();
		}

		// Token: 0x06002001 RID: 8193 RVA: 0x00068553 File Offset: 0x00066753
		public static bool Supports32bitsIndexBuffer()
		{
			return SystemInfo.Supports32bitsIndexBufferDelegateField();
		}

		// Token: 0x06002002 RID: 8194 RVA: 0x0006855F File Offset: 0x0006675F
		public static bool SupportsSparseTextures()
		{
			return SystemInfo.SupportsSparseTexturesDelegateField();
		}

		// Token: 0x06002003 RID: 8195 RVA: 0x0006856B File Offset: 0x0006676B
		public static bool SupportsSeparatedRenderTargetsBlend()
		{
			return SystemInfo.SupportsSeparatedRenderTargetsBlendDelegateField();
		}

		// Token: 0x06002004 RID: 8196 RVA: 0x00068577 File Offset: 0x00066777
		public static int SupportedRandomWriteTargetCount()
		{
			return SystemInfo.SupportedRandomWriteTargetCountDelegateField();
		}

		// Token: 0x06002005 RID: 8197 RVA: 0x00068583 File Offset: 0x00066783
		public static int MaxComputeBufferInputsVertex()
		{
			return SystemInfo.MaxComputeBufferInputsVertexDelegateField();
		}

		// Token: 0x06002006 RID: 8198 RVA: 0x0006858F File Offset: 0x0006678F
		public static int MaxComputeBufferInputsFragment()
		{
			return SystemInfo.MaxComputeBufferInputsFragmentDelegateField();
		}

		// Token: 0x06002007 RID: 8199 RVA: 0x0006859B File Offset: 0x0006679B
		public static int MaxComputeBufferInputsGeometry()
		{
			return SystemInfo.MaxComputeBufferInputsGeometryDelegateField();
		}

		// Token: 0x06002008 RID: 8200 RVA: 0x000685A7 File Offset: 0x000667A7
		public static int MaxComputeBufferInputsDomain()
		{
			return SystemInfo.MaxComputeBufferInputsDomainDelegateField();
		}

		// Token: 0x06002009 RID: 8201 RVA: 0x000685B3 File Offset: 0x000667B3
		public static int MaxComputeBufferInputsHull()
		{
			return SystemInfo.MaxComputeBufferInputsHullDelegateField();
		}

		// Token: 0x0600200A RID: 8202 RVA: 0x000685BF File Offset: 0x000667BF
		public static int MaxComputeBufferInputsCompute()
		{
			return SystemInfo.MaxComputeBufferInputsComputeDelegateField();
		}

		// Token: 0x0600200B RID: 8203 RVA: 0x000685CB File Offset: 0x000667CB
		public static bool SupportsMultisampled2DArrayTextures()
		{
			return SystemInfo.SupportsMultisampled2DArrayTexturesDelegateField();
		}

		// Token: 0x0600200C RID: 8204 RVA: 0x000685D7 File Offset: 0x000667D7
		public static int SupportsTextureWrapMirrorOnce()
		{
			return SystemInfo.SupportsTextureWrapMirrorOnceDelegateField();
		}

		// Token: 0x0600200D RID: 8205 RVA: 0x000685E3 File Offset: 0x000667E3
		public static bool SupportsBlendingOnRenderTextureFormatNative(RenderTextureFormat format)
		{
			return SystemInfo.SupportsBlendingOnRenderTextureFormatNativeDelegateField(format);
		}

		// Token: 0x0600200E RID: 8206 RVA: 0x000685F3 File Offset: 0x000667F3
		public static bool SupportsRandomWriteOnRenderTextureFormatNative(RenderTextureFormat format)
		{
			return SystemInfo.SupportsRandomWriteOnRenderTextureFormatNativeDelegateField(format);
		}

		// Token: 0x0600200F RID: 8207 RVA: 0x00068603 File Offset: 0x00066803
		public static bool SupportsVertexAttributeFormatNative(UnityEngine.Rendering.VertexAttributeFormat format, int dimension)
		{
			return SystemInfo.SupportsVertexAttributeFormatNativeDelegateField(format, dimension);
		}

		// Token: 0x06002010 RID: 8208 RVA: 0x00068617 File Offset: 0x00066817
		public static NPOTSupport GetNPOTSupport()
		{
			return SystemInfo.GetNPOTSupportDelegateField();
		}

		// Token: 0x06002011 RID: 8209 RVA: 0x00068623 File Offset: 0x00066823
		public static int GetMaxTexture3DSize()
		{
			return SystemInfo.GetMaxTexture3DSizeDelegateField();
		}

		// Token: 0x06002012 RID: 8210 RVA: 0x0006862F File Offset: 0x0006682F
		public static int GetMaxTextureArraySlices()
		{
			return SystemInfo.GetMaxTextureArraySlicesDelegateField();
		}

		// Token: 0x06002013 RID: 8211 RVA: 0x0006863B File Offset: 0x0006683B
		public static int GetMaxAnisotropyLevel()
		{
			return SystemInfo.GetMaxAnisotropyLevelDelegateField();
		}

		// Token: 0x06002014 RID: 8212 RVA: 0x00068647 File Offset: 0x00066847
		public static int GetMaxComputeWorkGroupSize()
		{
			return SystemInfo.GetMaxComputeWorkGroupSizeDelegateField();
		}

		// Token: 0x06002015 RID: 8213 RVA: 0x00068653 File Offset: 0x00066853
		public static int GetMaxComputeWorkGroupSizeX()
		{
			return SystemInfo.GetMaxComputeWorkGroupSizeXDelegateField();
		}

		// Token: 0x06002016 RID: 8214 RVA: 0x0006865F File Offset: 0x0006685F
		public static int GetMaxComputeWorkGroupSizeY()
		{
			return SystemInfo.GetMaxComputeWorkGroupSizeYDelegateField();
		}

		// Token: 0x06002017 RID: 8215 RVA: 0x0006866B File Offset: 0x0006686B
		public static int GetMaxComputeWorkGroupSizeZ()
		{
			return SystemInfo.GetMaxComputeWorkGroupSizeZDelegateField();
		}

		// Token: 0x06002018 RID: 8216 RVA: 0x00068677 File Offset: 0x00066877
		public static int GetComputeSubGroupSize()
		{
			return SystemInfo.GetComputeSubGroupSizeDelegateField();
		}

		// Token: 0x06002019 RID: 8217 RVA: 0x00068683 File Offset: 0x00066883
		public static bool SupportsAsyncCompute()
		{
			return SystemInfo.SupportsAsyncComputeDelegateField();
		}

		// Token: 0x0600201A RID: 8218 RVA: 0x0006868F File Offset: 0x0006688F
		public static bool SupportsGpuRecorder()
		{
			return SystemInfo.SupportsGpuRecorderDelegateField();
		}

		// Token: 0x0600201B RID: 8219 RVA: 0x0006869B File Offset: 0x0006689B
		public static bool SupportsRayTracing()
		{
			return SystemInfo.SupportsRayTracingDelegateField();
		}

		// Token: 0x0600201C RID: 8220 RVA: 0x000686A7 File Offset: 0x000668A7
		public static bool SupportsSetConstantBuffer()
		{
			return SystemInfo.SupportsSetConstantBufferDelegateField();
		}

		// Token: 0x0600201D RID: 8221 RVA: 0x000686B3 File Offset: 0x000668B3
		public static int MinConstantBufferOffsetAlignment()
		{
			return SystemInfo.MinConstantBufferOffsetAlignmentDelegateField();
		}

		// Token: 0x0600201E RID: 8222 RVA: 0x000686BF File Offset: 0x000668BF
		public static bool HasMipMaxLevel()
		{
			return SystemInfo.HasMipMaxLevelDelegateField();
		}

		// Token: 0x0600201F RID: 8223 RVA: 0x000686CB File Offset: 0x000668CB
		public static bool SupportsMipStreaming()
		{
			return SystemInfo.SupportsMipStreamingDelegateField();
		}

		// Token: 0x06002020 RID: 8224 RVA: 0x000686D7 File Offset: 0x000668D7
		public static bool UsesLoadStoreActions()
		{
			return SystemInfo.UsesLoadStoreActionsDelegateField();
		}

		// Token: 0x06002021 RID: 8225 RVA: 0x000686E3 File Offset: 0x000668E3
		public static HDRDisplaySupportFlags GetHDRDisplaySupportFlags()
		{
			return SystemInfo.GetHDRDisplaySupportFlagsDelegateField();
		}

		// Token: 0x06002022 RID: 8226 RVA: 0x000686EF File Offset: 0x000668EF
		public static bool SupportsConservativeRaster()
		{
			return SystemInfo.SupportsConservativeRasterDelegateField();
		}

		// Token: 0x06002023 RID: 8227 RVA: 0x000686FB File Offset: 0x000668FB
		public static bool SupportsMultisampleResolveDepth()
		{
			return SystemInfo.SupportsMultisampleResolveDepthDelegateField();
		}

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x06002024 RID: 8228 RVA: 0x00068708 File Offset: 0x00066908
		public static bool supportsGPUFence
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04001396 RID: 5014
		private static readonly IntPtr NativeMethodInfoPtr_get_batteryLevel_Public_Static_get_Single_0;

		// Token: 0x04001397 RID: 5015
		private static readonly IntPtr NativeMethodInfoPtr_get_operatingSystem_Public_Static_get_String_0;

		// Token: 0x04001398 RID: 5016
		private static readonly IntPtr NativeMethodInfoPtr_get_operatingSystemFamily_Public_Static_get_OperatingSystemFamily_0;

		// Token: 0x04001399 RID: 5017
		private static readonly IntPtr NativeMethodInfoPtr_get_processorType_Public_Static_get_String_0;

		// Token: 0x0400139A RID: 5018
		private static readonly IntPtr NativeMethodInfoPtr_get_systemMemorySize_Public_Static_get_Int32_0;

		// Token: 0x0400139B RID: 5019
		private static readonly IntPtr NativeMethodInfoPtr_get_deviceUniqueIdentifier_Public_Static_get_String_0;

		// Token: 0x0400139C RID: 5020
		private static readonly IntPtr NativeMethodInfoPtr_get_deviceName_Public_Static_get_String_0;

		// Token: 0x0400139D RID: 5021
		private static readonly IntPtr NativeMethodInfoPtr_get_deviceModel_Public_Static_get_String_0;

		// Token: 0x0400139E RID: 5022
		private static readonly IntPtr NativeMethodInfoPtr_get_deviceType_Public_Static_get_DeviceType_0;

		// Token: 0x0400139F RID: 5023
		private static readonly IntPtr NativeMethodInfoPtr_get_graphicsMemorySize_Public_Static_get_Int32_0;

		// Token: 0x040013A0 RID: 5024
		private static readonly IntPtr NativeMethodInfoPtr_get_graphicsDeviceName_Public_Static_get_String_0;

		// Token: 0x040013A1 RID: 5025
		private static readonly IntPtr NativeMethodInfoPtr_get_graphicsDeviceVendor_Public_Static_get_String_0;

		// Token: 0x040013A2 RID: 5026
		private static readonly IntPtr NativeMethodInfoPtr_get_graphicsDeviceType_Public_Static_get_GraphicsDeviceType_0;

		// Token: 0x040013A3 RID: 5027
		private static readonly IntPtr NativeMethodInfoPtr_get_graphicsUVStartsAtTop_Public_Static_get_Boolean_0;

		// Token: 0x040013A4 RID: 5028
		private static readonly IntPtr NativeMethodInfoPtr_get_graphicsDeviceVersion_Public_Static_get_String_0;

		// Token: 0x040013A5 RID: 5029
		private static readonly IntPtr NativeMethodInfoPtr_get_graphicsShaderLevel_Public_Static_get_Int32_0;

		// Token: 0x040013A6 RID: 5030
		private static readonly IntPtr NativeMethodInfoPtr_get_graphicsMultiThreaded_Public_Static_get_Boolean_0;

		// Token: 0x040013A7 RID: 5031
		private static readonly IntPtr NativeMethodInfoPtr_get_hasHiddenSurfaceRemovalOnGPU_Public_Static_get_Boolean_0;

		// Token: 0x040013A8 RID: 5032
		private static readonly IntPtr NativeMethodInfoPtr_get_supportsShadows_Public_Static_get_Boolean_0;

		// Token: 0x040013A9 RID: 5033
		private static readonly IntPtr NativeMethodInfoPtr_get_copyTextureSupport_Public_Static_get_CopyTextureSupport_0;

		// Token: 0x040013AA RID: 5034
		private static readonly IntPtr NativeMethodInfoPtr_get_supportsComputeShaders_Public_Static_get_Boolean_0;

		// Token: 0x040013AB RID: 5035
		private static readonly IntPtr NativeMethodInfoPtr_get_supportsRenderTargetArrayIndexFromVertexShader_Public_Static_get_Boolean_0;

		// Token: 0x040013AC RID: 5036
		private static readonly IntPtr NativeMethodInfoPtr_get_supportsInstancing_Public_Static_get_Boolean_0;

		// Token: 0x040013AD RID: 5037
		private static readonly IntPtr NativeMethodInfoPtr_get_supportedRenderTargetCount_Public_Static_get_Int32_0;

		// Token: 0x040013AE RID: 5038
		private static readonly IntPtr NativeMethodInfoPtr_get_supportsMultisampledTextures_Public_Static_get_Int32_0;

		// Token: 0x040013AF RID: 5039
		private static readonly IntPtr NativeMethodInfoPtr_get_supportsMultisampleAutoResolve_Public_Static_get_Boolean_0;

		// Token: 0x040013B0 RID: 5040
		private static readonly IntPtr NativeMethodInfoPtr_get_usesReversedZBuffer_Public_Static_get_Boolean_0;

		// Token: 0x040013B1 RID: 5041
		private static readonly IntPtr NativeMethodInfoPtr_IsValidEnumValue_Private_Static_Boolean_Enum_0;

		// Token: 0x040013B2 RID: 5042
		private static readonly IntPtr NativeMethodInfoPtr_SupportsRenderTextureFormat_Public_Static_Boolean_RenderTextureFormat_0;

		// Token: 0x040013B3 RID: 5043
		private static readonly IntPtr NativeMethodInfoPtr_SupportsTextureFormat_Public_Static_Boolean_TextureFormat_0;

		// Token: 0x040013B4 RID: 5044
		private static readonly IntPtr NativeMethodInfoPtr_get_maxTextureSize_Public_Static_get_Int32_0;

		// Token: 0x040013B5 RID: 5045
		private static readonly IntPtr NativeMethodInfoPtr_get_maxCubemapSize_Public_Static_get_Int32_0;

		// Token: 0x040013B6 RID: 5046
		private static readonly IntPtr NativeMethodInfoPtr_get_maxRenderTextureSize_Internal_Static_get_Int32_0;

		// Token: 0x040013B7 RID: 5047
		private static readonly IntPtr NativeMethodInfoPtr_get_supportsGraphicsFence_Public_Static_get_Boolean_0;

		// Token: 0x040013B8 RID: 5048
		private static readonly IntPtr NativeMethodInfoPtr_get_supportsAsyncGPUReadback_Public_Static_get_Boolean_0;

		// Token: 0x040013B9 RID: 5049
		private static readonly IntPtr NativeMethodInfoPtr_get_maxGraphicsBufferSize_Public_Static_get_Int64_0;

		// Token: 0x040013BA RID: 5050
		private static readonly IntPtr NativeMethodInfoPtr_get_supportsMultiview_Public_Static_get_Boolean_0;

		// Token: 0x040013BB RID: 5051
		private static readonly IntPtr NativeMethodInfoPtr_get_supportsStoreAndResolveAction_Public_Static_get_Boolean_0;

		// Token: 0x040013BC RID: 5052
		private static readonly IntPtr NativeMethodInfoPtr_GetBatteryLevel_Private_Static_Single_0;

		// Token: 0x040013BD RID: 5053
		private static readonly IntPtr NativeMethodInfoPtr_GetOperatingSystem_Private_Static_String_0;

		// Token: 0x040013BE RID: 5054
		private static readonly IntPtr NativeMethodInfoPtr_GetOperatingSystemFamily_Private_Static_OperatingSystemFamily_0;

		// Token: 0x040013BF RID: 5055
		private static readonly IntPtr NativeMethodInfoPtr_GetProcessorType_Private_Static_String_0;

		// Token: 0x040013C0 RID: 5056
		private static readonly IntPtr NativeMethodInfoPtr_GetPhysicalMemoryMB_Private_Static_Int32_0;

		// Token: 0x040013C1 RID: 5057
		private static readonly IntPtr NativeMethodInfoPtr_GetDeviceUniqueIdentifier_Private_Static_String_0;

		// Token: 0x040013C2 RID: 5058
		private static readonly IntPtr NativeMethodInfoPtr_GetDeviceName_Private_Static_String_0;

		// Token: 0x040013C3 RID: 5059
		private static readonly IntPtr NativeMethodInfoPtr_GetDeviceModel_Private_Static_String_0;

		// Token: 0x040013C4 RID: 5060
		private static readonly IntPtr NativeMethodInfoPtr_GetDeviceType_Private_Static_DeviceType_0;

		// Token: 0x040013C5 RID: 5061
		private static readonly IntPtr NativeMethodInfoPtr_GetGraphicsMemorySize_Private_Static_Int32_0;

		// Token: 0x040013C6 RID: 5062
		private static readonly IntPtr NativeMethodInfoPtr_GetGraphicsDeviceName_Private_Static_String_0;

		// Token: 0x040013C7 RID: 5063
		private static readonly IntPtr NativeMethodInfoPtr_GetGraphicsDeviceVendor_Private_Static_String_0;

		// Token: 0x040013C8 RID: 5064
		private static readonly IntPtr NativeMethodInfoPtr_GetGraphicsDeviceType_Private_Static_GraphicsDeviceType_0;

		// Token: 0x040013C9 RID: 5065
		private static readonly IntPtr NativeMethodInfoPtr_GetGraphicsUVStartsAtTop_Private_Static_Boolean_0;

		// Token: 0x040013CA RID: 5066
		private static readonly IntPtr NativeMethodInfoPtr_GetGraphicsDeviceVersion_Private_Static_String_0;

		// Token: 0x040013CB RID: 5067
		private static readonly IntPtr NativeMethodInfoPtr_GetGraphicsShaderLevel_Private_Static_Int32_0;

		// Token: 0x040013CC RID: 5068
		private static readonly IntPtr NativeMethodInfoPtr_GetGraphicsMultiThreaded_Private_Static_Boolean_0;

		// Token: 0x040013CD RID: 5069
		private static readonly IntPtr NativeMethodInfoPtr_HasHiddenSurfaceRemovalOnGPU_Private_Static_Boolean_0;

		// Token: 0x040013CE RID: 5070
		private static readonly IntPtr NativeMethodInfoPtr_SupportsShadows_Private_Static_Boolean_0;

		// Token: 0x040013CF RID: 5071
		private static readonly IntPtr NativeMethodInfoPtr_GetCopyTextureSupport_Private_Static_CopyTextureSupport_0;

		// Token: 0x040013D0 RID: 5072
		private static readonly IntPtr NativeMethodInfoPtr_SupportsComputeShaders_Private_Static_Boolean_0;

		// Token: 0x040013D1 RID: 5073
		private static readonly IntPtr NativeMethodInfoPtr_SupportsRenderTargetArrayIndexFromVertexShader_Private_Static_Boolean_0;

		// Token: 0x040013D2 RID: 5074
		private static readonly IntPtr NativeMethodInfoPtr_SupportsInstancing_Private_Static_Boolean_0;

		// Token: 0x040013D3 RID: 5075
		private static readonly IntPtr NativeMethodInfoPtr_SupportedRenderTargetCount_Private_Static_Int32_0;

		// Token: 0x040013D4 RID: 5076
		private static readonly IntPtr NativeMethodInfoPtr_SupportsMultisampledTextures_Private_Static_Int32_0;

		// Token: 0x040013D5 RID: 5077
		private static readonly IntPtr NativeMethodInfoPtr_SupportsMultisampleAutoResolve_Private_Static_Boolean_0;

		// Token: 0x040013D6 RID: 5078
		private static readonly IntPtr NativeMethodInfoPtr_UsesReversedZBuffer_Private_Static_Boolean_0;

		// Token: 0x040013D7 RID: 5079
		private static readonly IntPtr NativeMethodInfoPtr_HasRenderTextureNative_Private_Static_Boolean_RenderTextureFormat_0;

		// Token: 0x040013D8 RID: 5080
		private static readonly IntPtr NativeMethodInfoPtr_SupportsTextureFormatNative_Private_Static_Boolean_TextureFormat_0;

		// Token: 0x040013D9 RID: 5081
		private static readonly IntPtr NativeMethodInfoPtr_GetMaxTextureSize_Private_Static_Int32_0;

		// Token: 0x040013DA RID: 5082
		private static readonly IntPtr NativeMethodInfoPtr_GetMaxCubemapSize_Private_Static_Int32_0;

		// Token: 0x040013DB RID: 5083
		private static readonly IntPtr NativeMethodInfoPtr_GetMaxRenderTextureSize_Private_Static_Int32_0;

		// Token: 0x040013DC RID: 5084
		private static readonly IntPtr NativeMethodInfoPtr_SupportsGPUFence_Private_Static_Boolean_0;

		// Token: 0x040013DD RID: 5085
		private static readonly IntPtr NativeMethodInfoPtr_SupportsAsyncGPUReadback_Private_Static_Boolean_0;

		// Token: 0x040013DE RID: 5086
		private static readonly IntPtr NativeMethodInfoPtr_MaxGraphicsBufferSize_Private_Static_Int64_0;

		// Token: 0x040013DF RID: 5087
		private static readonly IntPtr NativeMethodInfoPtr_IsFormatSupported_Public_Static_Boolean_GraphicsFormat_FormatUsage_0;

		// Token: 0x040013E0 RID: 5088
		private static readonly IntPtr NativeMethodInfoPtr_GetCompatibleFormat_Public_Static_GraphicsFormat_GraphicsFormat_FormatUsage_0;

		// Token: 0x040013E1 RID: 5089
		private static readonly IntPtr NativeMethodInfoPtr_GetGraphicsFormat_Public_Static_GraphicsFormat_DefaultFormat_0;

		// Token: 0x040013E2 RID: 5090
		private static readonly IntPtr NativeMethodInfoPtr_GetRenderTextureSupportedMSAASampleCount_Public_Static_Int32_RenderTextureDescriptor_0;

		// Token: 0x040013E3 RID: 5091
		private static readonly IntPtr NativeMethodInfoPtr_SupportsMultiview_Private_Static_Boolean_0;

		// Token: 0x040013E4 RID: 5092
		private static readonly IntPtr NativeMethodInfoPtr_SupportsStoreAndResolveAction_Private_Static_Boolean_0;

		// Token: 0x040013E5 RID: 5093
		private static readonly IntPtr NativeMethodInfoPtr_GetRenderTextureSupportedMSAASampleCount_Injected_Private_Static_Int32_byref_RenderTextureDescriptor_0;

		// Token: 0x040013E6 RID: 5094
		private static readonly SystemInfo.GetBatteryStatusDelegate GetBatteryStatusDelegateField;

		// Token: 0x040013E7 RID: 5095
		private static readonly SystemInfo.GetProcessorFrequencyMHzDelegate GetProcessorFrequencyMHzDelegateField;

		// Token: 0x040013E8 RID: 5096
		private static readonly SystemInfo.GetProcessorCountDelegate GetProcessorCountDelegateField;

		// Token: 0x040013E9 RID: 5097
		private static readonly SystemInfo.SupportsAccelerometerDelegate SupportsAccelerometerDelegateField;

		// Token: 0x040013EA RID: 5098
		private static readonly SystemInfo.IsGyroAvailableDelegate IsGyroAvailableDelegateField;

		// Token: 0x040013EB RID: 5099
		private static readonly SystemInfo.SupportsLocationServiceDelegate SupportsLocationServiceDelegateField;

		// Token: 0x040013EC RID: 5100
		private static readonly SystemInfo.SupportsVibrationDelegate SupportsVibrationDelegateField;

		// Token: 0x040013ED RID: 5101
		private static readonly SystemInfo.SupportsAudioDelegate SupportsAudioDelegateField;

		// Token: 0x040013EE RID: 5102
		private static readonly SystemInfo.GetGraphicsDeviceIDDelegate GetGraphicsDeviceIDDelegateField;

		// Token: 0x040013EF RID: 5103
		private static readonly SystemInfo.GetGraphicsDeviceVendorIDDelegate GetGraphicsDeviceVendorIDDelegateField;

		// Token: 0x040013F0 RID: 5104
		private static readonly SystemInfo.GetRenderingThreadingModeDelegate GetRenderingThreadingModeDelegateField;

		// Token: 0x040013F1 RID: 5105
		private static readonly SystemInfo.HasDynamicUniformArrayIndexingInFragmentShadersDelegate HasDynamicUniformArrayIndexingInFragmentShadersDelegateField;

		// Token: 0x040013F2 RID: 5106
		private static readonly SystemInfo.SupportsRawShadowDepthSamplingDelegate SupportsRawShadowDepthSamplingDelegateField;

		// Token: 0x040013F3 RID: 5107
		private static readonly SystemInfo.SupportsMotionVectorsDelegate SupportsMotionVectorsDelegateField;

		// Token: 0x040013F4 RID: 5108
		private static readonly SystemInfo.Supports3DTexturesDelegate Supports3DTexturesDelegateField;

		// Token: 0x040013F5 RID: 5109
		private static readonly SystemInfo.SupportsCompressed3DTexturesDelegate SupportsCompressed3DTexturesDelegateField;

		// Token: 0x040013F6 RID: 5110
		private static readonly SystemInfo.Supports2DArrayTexturesDelegate Supports2DArrayTexturesDelegateField;

		// Token: 0x040013F7 RID: 5111
		private static readonly SystemInfo.Supports3DRenderTexturesDelegate Supports3DRenderTexturesDelegateField;

		// Token: 0x040013F8 RID: 5112
		private static readonly SystemInfo.SupportsCubemapArrayTexturesDelegate SupportsCubemapArrayTexturesDelegateField;

		// Token: 0x040013F9 RID: 5113
		private static readonly SystemInfo.SupportsAnisotropicFilterDelegate SupportsAnisotropicFilterDelegateField;

		// Token: 0x040013FA RID: 5114
		private static readonly SystemInfo.SupportsGeometryShadersDelegate SupportsGeometryShadersDelegateField;

		// Token: 0x040013FB RID: 5115
		private static readonly SystemInfo.SupportsTessellationShadersDelegate SupportsTessellationShadersDelegateField;

		// Token: 0x040013FC RID: 5116
		private static readonly SystemInfo.SupportsHardwareQuadTopologyDelegate SupportsHardwareQuadTopologyDelegateField;

		// Token: 0x040013FD RID: 5117
		private static readonly SystemInfo.Supports32bitsIndexBufferDelegate Supports32bitsIndexBufferDelegateField;

		// Token: 0x040013FE RID: 5118
		private static readonly SystemInfo.SupportsSparseTexturesDelegate SupportsSparseTexturesDelegateField;

		// Token: 0x040013FF RID: 5119
		private static readonly SystemInfo.SupportsSeparatedRenderTargetsBlendDelegate SupportsSeparatedRenderTargetsBlendDelegateField;

		// Token: 0x04001400 RID: 5120
		private static readonly SystemInfo.SupportedRandomWriteTargetCountDelegate SupportedRandomWriteTargetCountDelegateField;

		// Token: 0x04001401 RID: 5121
		private static readonly SystemInfo.MaxComputeBufferInputsVertexDelegate MaxComputeBufferInputsVertexDelegateField;

		// Token: 0x04001402 RID: 5122
		private static readonly SystemInfo.MaxComputeBufferInputsFragmentDelegate MaxComputeBufferInputsFragmentDelegateField;

		// Token: 0x04001403 RID: 5123
		private static readonly SystemInfo.MaxComputeBufferInputsGeometryDelegate MaxComputeBufferInputsGeometryDelegateField;

		// Token: 0x04001404 RID: 5124
		private static readonly SystemInfo.MaxComputeBufferInputsDomainDelegate MaxComputeBufferInputsDomainDelegateField;

		// Token: 0x04001405 RID: 5125
		private static readonly SystemInfo.MaxComputeBufferInputsHullDelegate MaxComputeBufferInputsHullDelegateField;

		// Token: 0x04001406 RID: 5126
		private static readonly SystemInfo.MaxComputeBufferInputsComputeDelegate MaxComputeBufferInputsComputeDelegateField;

		// Token: 0x04001407 RID: 5127
		private static readonly SystemInfo.SupportsMultisampled2DArrayTexturesDelegate SupportsMultisampled2DArrayTexturesDelegateField;

		// Token: 0x04001408 RID: 5128
		private static readonly SystemInfo.SupportsTextureWrapMirrorOnceDelegate SupportsTextureWrapMirrorOnceDelegateField;

		// Token: 0x04001409 RID: 5129
		private static readonly SystemInfo.SupportsBlendingOnRenderTextureFormatNativeDelegate SupportsBlendingOnRenderTextureFormatNativeDelegateField;

		// Token: 0x0400140A RID: 5130
		private static readonly SystemInfo.SupportsRandomWriteOnRenderTextureFormatNativeDelegate SupportsRandomWriteOnRenderTextureFormatNativeDelegateField;

		// Token: 0x0400140B RID: 5131
		private static readonly SystemInfo.SupportsVertexAttributeFormatNativeDelegate SupportsVertexAttributeFormatNativeDelegateField;

		// Token: 0x0400140C RID: 5132
		private static readonly SystemInfo.GetNPOTSupportDelegate GetNPOTSupportDelegateField;

		// Token: 0x0400140D RID: 5133
		private static readonly SystemInfo.GetMaxTexture3DSizeDelegate GetMaxTexture3DSizeDelegateField;

		// Token: 0x0400140E RID: 5134
		private static readonly SystemInfo.GetMaxTextureArraySlicesDelegate GetMaxTextureArraySlicesDelegateField;

		// Token: 0x0400140F RID: 5135
		private static readonly SystemInfo.GetMaxAnisotropyLevelDelegate GetMaxAnisotropyLevelDelegateField;

		// Token: 0x04001410 RID: 5136
		private static readonly SystemInfo.GetMaxComputeWorkGroupSizeDelegate GetMaxComputeWorkGroupSizeDelegateField;

		// Token: 0x04001411 RID: 5137
		private static readonly SystemInfo.GetMaxComputeWorkGroupSizeXDelegate GetMaxComputeWorkGroupSizeXDelegateField;

		// Token: 0x04001412 RID: 5138
		private static readonly SystemInfo.GetMaxComputeWorkGroupSizeYDelegate GetMaxComputeWorkGroupSizeYDelegateField;

		// Token: 0x04001413 RID: 5139
		private static readonly SystemInfo.GetMaxComputeWorkGroupSizeZDelegate GetMaxComputeWorkGroupSizeZDelegateField;

		// Token: 0x04001414 RID: 5140
		private static readonly SystemInfo.GetComputeSubGroupSizeDelegate GetComputeSubGroupSizeDelegateField;

		// Token: 0x04001415 RID: 5141
		private static readonly SystemInfo.SupportsAsyncComputeDelegate SupportsAsyncComputeDelegateField;

		// Token: 0x04001416 RID: 5142
		private static readonly SystemInfo.SupportsGpuRecorderDelegate SupportsGpuRecorderDelegateField;

		// Token: 0x04001417 RID: 5143
		private static readonly SystemInfo.SupportsRayTracingDelegate SupportsRayTracingDelegateField;

		// Token: 0x04001418 RID: 5144
		private static readonly SystemInfo.SupportsSetConstantBufferDelegate SupportsSetConstantBufferDelegateField;

		// Token: 0x04001419 RID: 5145
		private static readonly SystemInfo.MinConstantBufferOffsetAlignmentDelegate MinConstantBufferOffsetAlignmentDelegateField;

		// Token: 0x0400141A RID: 5146
		private static readonly SystemInfo.HasMipMaxLevelDelegate HasMipMaxLevelDelegateField;

		// Token: 0x0400141B RID: 5147
		private static readonly SystemInfo.SupportsMipStreamingDelegate SupportsMipStreamingDelegateField;

		// Token: 0x0400141C RID: 5148
		private static readonly SystemInfo.UsesLoadStoreActionsDelegate UsesLoadStoreActionsDelegateField;

		// Token: 0x0400141D RID: 5149
		private static readonly SystemInfo.GetHDRDisplaySupportFlagsDelegate GetHDRDisplaySupportFlagsDelegateField;

		// Token: 0x0400141E RID: 5150
		private static readonly SystemInfo.SupportsConservativeRasterDelegate SupportsConservativeRasterDelegateField;

		// Token: 0x0400141F RID: 5151
		private static readonly SystemInfo.SupportsMultisampleResolveDepthDelegate SupportsMultisampleResolveDepthDelegateField;

		// Token: 0x020005E8 RID: 1512
		// (Invoke) Token: 0x06002026 RID: 8230
		private delegate BatteryStatus GetBatteryStatusDelegate();

		// Token: 0x020005E9 RID: 1513
		// (Invoke) Token: 0x06002028 RID: 8232
		private delegate int GetProcessorFrequencyMHzDelegate();

		// Token: 0x020005EA RID: 1514
		// (Invoke) Token: 0x0600202A RID: 8234
		private delegate int GetProcessorCountDelegate();

		// Token: 0x020005EB RID: 1515
		// (Invoke) Token: 0x0600202C RID: 8236
		private delegate bool SupportsAccelerometerDelegate();

		// Token: 0x020005EC RID: 1516
		// (Invoke) Token: 0x0600202E RID: 8238
		private delegate bool IsGyroAvailableDelegate();

		// Token: 0x020005ED RID: 1517
		// (Invoke) Token: 0x06002030 RID: 8240
		private delegate bool SupportsLocationServiceDelegate();

		// Token: 0x020005EE RID: 1518
		// (Invoke) Token: 0x06002032 RID: 8242
		private delegate bool SupportsVibrationDelegate();

		// Token: 0x020005EF RID: 1519
		// (Invoke) Token: 0x06002034 RID: 8244
		private delegate bool SupportsAudioDelegate();

		// Token: 0x020005F0 RID: 1520
		// (Invoke) Token: 0x06002036 RID: 8246
		private delegate int GetGraphicsDeviceIDDelegate();

		// Token: 0x020005F1 RID: 1521
		// (Invoke) Token: 0x06002038 RID: 8248
		private delegate int GetGraphicsDeviceVendorIDDelegate();

		// Token: 0x020005F2 RID: 1522
		// (Invoke) Token: 0x0600203A RID: 8250
		private delegate UnityEngine.Rendering.RenderingThreadingMode GetRenderingThreadingModeDelegate();

		// Token: 0x020005F3 RID: 1523
		// (Invoke) Token: 0x0600203C RID: 8252
		private delegate bool HasDynamicUniformArrayIndexingInFragmentShadersDelegate();

		// Token: 0x020005F4 RID: 1524
		// (Invoke) Token: 0x0600203E RID: 8254
		private delegate bool SupportsRawShadowDepthSamplingDelegate();

		// Token: 0x020005F5 RID: 1525
		// (Invoke) Token: 0x06002040 RID: 8256
		private delegate bool SupportsMotionVectorsDelegate();

		// Token: 0x020005F6 RID: 1526
		// (Invoke) Token: 0x06002042 RID: 8258
		private delegate bool Supports3DTexturesDelegate();

		// Token: 0x020005F7 RID: 1527
		// (Invoke) Token: 0x06002044 RID: 8260
		private delegate bool SupportsCompressed3DTexturesDelegate();

		// Token: 0x020005F8 RID: 1528
		// (Invoke) Token: 0x06002046 RID: 8262
		private delegate bool Supports2DArrayTexturesDelegate();

		// Token: 0x020005F9 RID: 1529
		// (Invoke) Token: 0x06002048 RID: 8264
		private delegate bool Supports3DRenderTexturesDelegate();

		// Token: 0x020005FA RID: 1530
		// (Invoke) Token: 0x0600204A RID: 8266
		private delegate bool SupportsCubemapArrayTexturesDelegate();

		// Token: 0x020005FB RID: 1531
		// (Invoke) Token: 0x0600204C RID: 8268
		private delegate bool SupportsAnisotropicFilterDelegate();

		// Token: 0x020005FC RID: 1532
		// (Invoke) Token: 0x0600204E RID: 8270
		private delegate bool SupportsGeometryShadersDelegate();

		// Token: 0x020005FD RID: 1533
		// (Invoke) Token: 0x06002050 RID: 8272
		private delegate bool SupportsTessellationShadersDelegate();

		// Token: 0x020005FE RID: 1534
		// (Invoke) Token: 0x06002052 RID: 8274
		private delegate bool SupportsHardwareQuadTopologyDelegate();

		// Token: 0x020005FF RID: 1535
		// (Invoke) Token: 0x06002054 RID: 8276
		private delegate bool Supports32bitsIndexBufferDelegate();

		// Token: 0x02000600 RID: 1536
		// (Invoke) Token: 0x06002056 RID: 8278
		private delegate bool SupportsSparseTexturesDelegate();

		// Token: 0x02000601 RID: 1537
		// (Invoke) Token: 0x06002058 RID: 8280
		private delegate bool SupportsSeparatedRenderTargetsBlendDelegate();

		// Token: 0x02000602 RID: 1538
		// (Invoke) Token: 0x0600205A RID: 8282
		private delegate int SupportedRandomWriteTargetCountDelegate();

		// Token: 0x02000603 RID: 1539
		// (Invoke) Token: 0x0600205C RID: 8284
		private delegate int MaxComputeBufferInputsVertexDelegate();

		// Token: 0x02000604 RID: 1540
		// (Invoke) Token: 0x0600205E RID: 8286
		private delegate int MaxComputeBufferInputsFragmentDelegate();

		// Token: 0x02000605 RID: 1541
		// (Invoke) Token: 0x06002060 RID: 8288
		private delegate int MaxComputeBufferInputsGeometryDelegate();

		// Token: 0x02000606 RID: 1542
		// (Invoke) Token: 0x06002062 RID: 8290
		private delegate int MaxComputeBufferInputsDomainDelegate();

		// Token: 0x02000607 RID: 1543
		// (Invoke) Token: 0x06002064 RID: 8292
		private delegate int MaxComputeBufferInputsHullDelegate();

		// Token: 0x02000608 RID: 1544
		// (Invoke) Token: 0x06002066 RID: 8294
		private delegate int MaxComputeBufferInputsComputeDelegate();

		// Token: 0x02000609 RID: 1545
		// (Invoke) Token: 0x06002068 RID: 8296
		private delegate bool SupportsMultisampled2DArrayTexturesDelegate();

		// Token: 0x0200060A RID: 1546
		// (Invoke) Token: 0x0600206A RID: 8298
		private delegate int SupportsTextureWrapMirrorOnceDelegate();

		// Token: 0x0200060B RID: 1547
		// (Invoke) Token: 0x0600206C RID: 8300
		private delegate bool SupportsBlendingOnRenderTextureFormatNativeDelegate(RenderTextureFormat format);

		// Token: 0x0200060C RID: 1548
		// (Invoke) Token: 0x0600206E RID: 8302
		private delegate bool SupportsRandomWriteOnRenderTextureFormatNativeDelegate(RenderTextureFormat format);

		// Token: 0x0200060D RID: 1549
		// (Invoke) Token: 0x06002070 RID: 8304
		private delegate bool SupportsVertexAttributeFormatNativeDelegate(UnityEngine.Rendering.VertexAttributeFormat format, int dimension);

		// Token: 0x0200060E RID: 1550
		// (Invoke) Token: 0x06002072 RID: 8306
		private delegate NPOTSupport GetNPOTSupportDelegate();

		// Token: 0x0200060F RID: 1551
		// (Invoke) Token: 0x06002074 RID: 8308
		private delegate int GetMaxTexture3DSizeDelegate();

		// Token: 0x02000610 RID: 1552
		// (Invoke) Token: 0x06002076 RID: 8310
		private delegate int GetMaxTextureArraySlicesDelegate();

		// Token: 0x02000611 RID: 1553
		// (Invoke) Token: 0x06002078 RID: 8312
		private delegate int GetMaxAnisotropyLevelDelegate();

		// Token: 0x02000612 RID: 1554
		// (Invoke) Token: 0x0600207A RID: 8314
		private delegate int GetMaxComputeWorkGroupSizeDelegate();

		// Token: 0x02000613 RID: 1555
		// (Invoke) Token: 0x0600207C RID: 8316
		private delegate int GetMaxComputeWorkGroupSizeXDelegate();

		// Token: 0x02000614 RID: 1556
		// (Invoke) Token: 0x0600207E RID: 8318
		private delegate int GetMaxComputeWorkGroupSizeYDelegate();

		// Token: 0x02000615 RID: 1557
		// (Invoke) Token: 0x06002080 RID: 8320
		private delegate int GetMaxComputeWorkGroupSizeZDelegate();

		// Token: 0x02000616 RID: 1558
		// (Invoke) Token: 0x06002082 RID: 8322
		private delegate int GetComputeSubGroupSizeDelegate();

		// Token: 0x02000617 RID: 1559
		// (Invoke) Token: 0x06002084 RID: 8324
		private delegate bool SupportsAsyncComputeDelegate();

		// Token: 0x02000618 RID: 1560
		// (Invoke) Token: 0x06002086 RID: 8326
		private delegate bool SupportsGpuRecorderDelegate();

		// Token: 0x02000619 RID: 1561
		// (Invoke) Token: 0x06002088 RID: 8328
		private delegate bool SupportsRayTracingDelegate();

		// Token: 0x0200061A RID: 1562
		// (Invoke) Token: 0x0600208A RID: 8330
		private delegate bool SupportsSetConstantBufferDelegate();

		// Token: 0x0200061B RID: 1563
		// (Invoke) Token: 0x0600208C RID: 8332
		private delegate int MinConstantBufferOffsetAlignmentDelegate();

		// Token: 0x0200061C RID: 1564
		// (Invoke) Token: 0x0600208E RID: 8334
		private delegate bool HasMipMaxLevelDelegate();

		// Token: 0x0200061D RID: 1565
		// (Invoke) Token: 0x06002090 RID: 8336
		private delegate bool SupportsMipStreamingDelegate();

		// Token: 0x0200061E RID: 1566
		// (Invoke) Token: 0x06002092 RID: 8338
		private delegate bool UsesLoadStoreActionsDelegate();

		// Token: 0x0200061F RID: 1567
		// (Invoke) Token: 0x06002094 RID: 8340
		private delegate HDRDisplaySupportFlags GetHDRDisplaySupportFlagsDelegate();

		// Token: 0x02000620 RID: 1568
		// (Invoke) Token: 0x06002096 RID: 8342
		private delegate bool SupportsConservativeRasterDelegate();

		// Token: 0x02000621 RID: 1569
		// (Invoke) Token: 0x06002098 RID: 8344
		private delegate bool SupportsMultisampleResolveDepthDelegate();
	}
}
