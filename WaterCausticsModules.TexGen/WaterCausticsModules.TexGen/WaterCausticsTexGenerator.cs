using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using MH.WaterCausticsModules.TexGen;
using UnityEngine;

namespace MH.WaterCausticsModules
{
	// Token: 0x02000003 RID: 3
	public class WaterCausticsTexGenerator : MonoBehaviour
	{
		// Token: 0x17000048 RID: 72
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002474 File Offset: 0x00000674
		public unsafe bool useChromAbe
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_get_useChromAbe_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600001D RID: 29 RVA: 0x000024C4 File Offset: 0x000006C4
		public unsafe int bufSize3or1
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_get_bufSize3or1_Private_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600001E RID: 30 RVA: 0x00002514 File Offset: 0x00000714
		// (set) Token: 0x0600001F RID: 31 RVA: 0x00002564 File Offset: 0x00000764
		public unsafe bool generateInEditMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_get_generateInEditMode_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_set_generateInEditMode_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000020 RID: 32 RVA: 0x000025B8 File Offset: 0x000007B8
		// (set) Token: 0x06000021 RID: 33 RVA: 0x00002608 File Offset: 0x00000808
		public unsafe bool animateInEditMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_get_animateInEditMode_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 228009, RefRangeEnd = 228010, XrefRangeStart = 228009, XrefRangeEnd = 228010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_set_animateInEditMode_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000022 RID: 34 RVA: 0x0000265C File Offset: 0x0000085C
		// (set) Token: 0x06000023 RID: 35 RVA: 0x000026AC File Offset: 0x000008AC
		public unsafe bool pause
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_get_pause_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_set_pause_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000024 RID: 36 RVA: 0x00002700 File Offset: 0x00000900
		// (set) Token: 0x06000025 RID: 37 RVA: 0x00002750 File Offset: 0x00000950
		public unsafe float density
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_get_density_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1172354, RefRangeEnd = 1172356, XrefRangeStart = 1172354, XrefRangeEnd = 1172354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_set_density_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000026 RID: 38 RVA: 0x000027A4 File Offset: 0x000009A4
		// (set) Token: 0x06000027 RID: 39 RVA: 0x000027F4 File Offset: 0x000009F4
		public unsafe float height
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_get_height_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1172356, RefRangeEnd = 1172358, XrefRangeStart = 1172356, XrefRangeEnd = 1172356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_set_height_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000028 RID: 40 RVA: 0x00002848 File Offset: 0x00000A48
		// (set) Token: 0x06000029 RID: 41 RVA: 0x00002898 File Offset: 0x00000A98
		public unsafe float speed
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_get_speed_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1172358, RefRangeEnd = 1172360, XrefRangeStart = 1172358, XrefRangeEnd = 1172358, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_set_speed_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600002A RID: 42 RVA: 0x000028EC File Offset: 0x00000AEC
		// (set) Token: 0x0600002B RID: 43 RVA: 0x0000293C File Offset: 0x00000B3C
		public unsafe float flow
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_get_flow_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 394899, RefRangeEnd = 394900, XrefRangeStart = 394899, XrefRangeEnd = 394900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_set_flow_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x0600002C RID: 44 RVA: 0x00002990 File Offset: 0x00000B90
		// (set) Token: 0x0600002D RID: 45 RVA: 0x000029E0 File Offset: 0x00000BE0
		public unsafe float flowDirection
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_get_flowDirection_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172360, XrefRangeEnd = 1172365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_set_flowDirection_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00002A34 File Offset: 0x00000C34
		public unsafe List<WaterCausticsTexGenerator.Wave> waves
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_get_waves_Public_get_List_1_Wave_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<WaterCausticsTexGenerator.Wave>>(intPtr3) : null;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600002F RID: 47 RVA: 0x00002A8C File Offset: 0x00000C8C
		// (set) Token: 0x06000030 RID: 48 RVA: 0x00002ADC File Offset: 0x00000CDC
		public unsafe CalcRes calculateResolution
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 72264, RefRangeEnd = 72267, XrefRangeStart = 72264, XrefRangeEnd = 72267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_get_calculateResolution_Public_get_CalcRes_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_set_calculateResolution_Public_set_Void_CalcRes_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000031 RID: 49 RVA: 0x00002B30 File Offset: 0x00000D30
		// (set) Token: 0x06000032 RID: 50 RVA: 0x00002B88 File Offset: 0x00000D88
		public unsafe RenderTexture renderTexture
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_get_renderTexture_Public_get_RenderTexture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_set_renderTexture_Public_set_Void_RenderTexture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000033 RID: 51 RVA: 0x00002BE4 File Offset: 0x00000DE4
		// (set) Token: 0x06000034 RID: 52 RVA: 0x00002C34 File Offset: 0x00000E34
		public unsafe float fillGapAmount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_get_fillGapAmount_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_set_fillGapAmount_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000035 RID: 53 RVA: 0x00002C88 File Offset: 0x00000E88
		// (set) Token: 0x06000036 RID: 54 RVA: 0x00002CD8 File Offset: 0x00000ED8
		public unsafe LightRay lightRayType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_get_lightRayType_Public_get_LightRay_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 54245, RefRangeEnd = 54250, XrefRangeStart = 54245, XrefRangeEnd = 54250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_set_lightRayType_Public_set_Void_LightRay_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000037 RID: 55 RVA: 0x00002D2C File Offset: 0x00000F2C
		// (set) Token: 0x06000038 RID: 56 RVA: 0x00002D84 File Offset: 0x00000F84
		public unsafe Transform lightTransform
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_get_lightTransform_Public_get_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_set_lightTransform_Public_set_Void_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000039 RID: 57 RVA: 0x00002DE0 File Offset: 0x00000FE0
		// (set) Token: 0x0600003A RID: 58 RVA: 0x00002E30 File Offset: 0x00001030
		public unsafe Vector3 lightVector
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_get_lightVector_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_set_lightVector_Public_set_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x0600003B RID: 59 RVA: 0x00002E84 File Offset: 0x00001084
		// (set) Token: 0x0600003C RID: 60 RVA: 0x00002ED4 File Offset: 0x000010D4
		public unsafe float lightDirection
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_get_lightDirection_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172365, XrefRangeEnd = 1172366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_set_lightDirection_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600003D RID: 61 RVA: 0x00002F28 File Offset: 0x00001128
		// (set) Token: 0x0600003E RID: 62 RVA: 0x00002F78 File Offset: 0x00001178
		public unsafe float lightIncidentAngle
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_get_lightIncidentAngle_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_set_lightIncidentAngle_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600003F RID: 63 RVA: 0x00002FCC File Offset: 0x000011CC
		// (set) Token: 0x06000040 RID: 64 RVA: 0x0000301C File Offset: 0x0000121C
		public unsafe Style style
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_get_style_Public_get_Style_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_set_style_Public_set_Void_Style_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000041 RID: 65 RVA: 0x00003070 File Offset: 0x00001270
		// (set) Token: 0x06000042 RID: 66 RVA: 0x000030C0 File Offset: 0x000012C0
		public unsafe RefractedRay refractedRayProcessing
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_get_refractedRayProcessing_Public_get_RefractedRay_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_set_refractedRayProcessing_Public_set_Void_RefractedRay_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000043 RID: 67 RVA: 0x00003114 File Offset: 0x00001314
		// (set) Token: 0x06000044 RID: 68 RVA: 0x00003164 File Offset: 0x00001364
		public unsafe float brightness
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_get_brightness_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_set_brightness_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000045 RID: 69 RVA: 0x000031B8 File Offset: 0x000013B8
		// (set) Token: 0x06000046 RID: 70 RVA: 0x00003208 File Offset: 0x00001408
		public unsafe float gamma
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_get_gamma_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_set_gamma_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000047 RID: 71 RVA: 0x0000325C File Offset: 0x0000145C
		// (set) Token: 0x06000048 RID: 72 RVA: 0x000032AC File Offset: 0x000014AC
		public unsafe float clamp
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_get_clamp_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_set_clamp_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000049 RID: 73 RVA: 0x00003300 File Offset: 0x00001500
		// (set) Token: 0x0600004A RID: 74 RVA: 0x00003350 File Offset: 0x00001550
		public unsafe float refractionIndex
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_get_refractionIndex_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_set_refractionIndex_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600004B RID: 75 RVA: 0x000033A4 File Offset: 0x000015A4
		// (set) Token: 0x0600004C RID: 76 RVA: 0x000033F4 File Offset: 0x000015F4
		public unsafe bool useChromaticAberration
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_get_useChromaticAberration_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_set_useChromaticAberration_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x0600004D RID: 77 RVA: 0x00003448 File Offset: 0x00001648
		// (set) Token: 0x0600004E RID: 78 RVA: 0x00003498 File Offset: 0x00001698
		public unsafe float chromaticAberration
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_get_chromaticAberration_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_set_chromaticAberration_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x0600004F RID: 79 RVA: 0x000034EC File Offset: 0x000016EC
		// (set) Token: 0x06000050 RID: 80 RVA: 0x0000353C File Offset: 0x0000173C
		public unsafe bool usePostProcessing
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_get_usePostProcessing_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_set_usePostProcessing_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000051 RID: 81 RVA: 0x00003590 File Offset: 0x00001790
		// (set) Token: 0x06000052 RID: 82 RVA: 0x000035E0 File Offset: 0x000017E0
		public unsafe bool useBlur
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_get_useBlur_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_set_useBlur_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00003634 File Offset: 0x00001834
		// (set) Token: 0x06000054 RID: 84 RVA: 0x00003684 File Offset: 0x00001884
		public unsafe int blurIterations
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_get_blurIterations_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_set_blurIterations_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000055 RID: 85 RVA: 0x000036D8 File Offset: 0x000018D8
		// (set) Token: 0x06000056 RID: 86 RVA: 0x00003728 File Offset: 0x00001928
		public unsafe float blurSpread
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_get_blurSpread_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_set_blurSpread_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000057 RID: 87 RVA: 0x0000377C File Offset: 0x0000197C
		// (set) Token: 0x06000058 RID: 88 RVA: 0x000037CC File Offset: 0x000019CC
		public unsafe MSAASamples msaa
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_get_msaa_Public_get_MSAASamples_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_set_msaa_Public_set_Void_MSAASamples_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000059 RID: 89 RVA: 0x00003820 File Offset: 0x00001A20
		// (set) Token: 0x0600005A RID: 90 RVA: 0x00003870 File Offset: 0x00001A70
		public unsafe float blurDirectional
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_get_blurDirectional_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_set_blurDirectional_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x0600005B RID: 91 RVA: 0x000038C4 File Offset: 0x00001AC4
		// (set) Token: 0x0600005C RID: 92 RVA: 0x00003914 File Offset: 0x00001B14
		public unsafe float blurDirection
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_get_blurDirection_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172366, XrefRangeEnd = 1172367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_set_blurDirection_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x0600005D RID: 93 RVA: 0x00003968 File Offset: 0x00001B68
		// (set) Token: 0x0600005E RID: 94 RVA: 0x000039B8 File Offset: 0x00001BB8
		public unsafe float colorShift
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_get_colorShift_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_set_colorShift_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x0600005F RID: 95 RVA: 0x00003A0C File Offset: 0x00001C0C
		// (set) Token: 0x06000060 RID: 96 RVA: 0x00003A5C File Offset: 0x00001C5C
		public unsafe float colorShiftDirection
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_get_colorShiftDirection_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172367, XrefRangeEnd = 1172368, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_set_colorShiftDirection_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000061 RID: 97 RVA: 0x00003AB0 File Offset: 0x00001CB0
		// (set) Token: 0x06000062 RID: 98 RVA: 0x00003B00 File Offset: 0x00001D00
		public unsafe bool useSyncDirection
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_get_useSyncDirection_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_set_useSyncDirection_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000063 RID: 99 RVA: 0x00003B54 File Offset: 0x00001D54
		// (set) Token: 0x06000064 RID: 100 RVA: 0x00003BA4 File Offset: 0x00001DA4
		public unsafe float postContrast
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_get_postContrast_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_set_postContrast_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000065 RID: 101 RVA: 0x00003BF8 File Offset: 0x00001DF8
		// (set) Token: 0x06000066 RID: 102 RVA: 0x00003C48 File Offset: 0x00001E48
		public unsafe float postBrightness
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_get_postBrightness_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_set_postBrightness_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00003C9C File Offset: 0x00001E9C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1172377, RefRangeEnd = 1172380, XrefRangeStart = 1172368, XrefRangeEnd = 1172377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void syncDir(ref float prop, float dir)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &prop;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dir;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_syncDir_Private_Void_byref_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00003D04 File Offset: 0x00001F04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172380, XrefRangeEnd = 1172384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float round2Dec(float val)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_round2Dec_Private_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00003D58 File Offset: 0x00001F58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172384, XrefRangeEnd = 1172388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float round2Dec5(float val)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_round2Dec5_Private_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00003DAC File Offset: 0x00001FAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float wrapAngle180(float angle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref angle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_wrapAngle180_Private_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00003E00 File Offset: 0x00002000
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 dirToVec(float dir)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dir;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_dirToVec_Private_Static_Vector2_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00003E54 File Offset: 0x00002054
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172388, XrefRangeEnd = 1172398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float vecToDir(Vector2 v)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_vecToDir_Private_Static_Single_Vector2_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00003EA8 File Offset: 0x000020A8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_Reset_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00003EEC File Offset: 0x000020EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1172415, RefRangeEnd = 1172416, XrefRangeStart = 1172398, XrefRangeEnd = 1172415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void VersionCheck()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_VersionCheck_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00003F30 File Offset: 0x00002130
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172416, XrefRangeEnd = 1172419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00003F74 File Offset: 0x00002174
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00003FB8 File Offset: 0x000021B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172419, XrefRangeEnd = 1172421, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00003FFC File Offset: 0x000021FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172421, XrefRangeEnd = 1172422, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00004040 File Offset: 0x00002240
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1172435, RefRangeEnd = 1172437, XrefRangeStart = 1172422, XrefRangeEnd = 1172435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void destroyAllBuffers()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_destroyAllBuffers_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00004084 File Offset: 0x00002284
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1172445, RefRangeEnd = 1172448, XrefRangeStart = 1172437, XrefRangeEnd = 1172445, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void destroy<T>(ref T o) where T : global::UnityEngine.Object
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(o);
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.MethodInfoStoreGeneric_destroy_Private_Void_byref_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				o = ((intPtr4 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr4, false, false));
			}
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00004100 File Offset: 0x00002300
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1172476, RefRangeEnd = 1172478, XrefRangeStart = 1172448, XrefRangeEnd = 1172476, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ComputeShader getComputeShader()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_getComputeShader_Private_ComputeShader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ComputeShader>(intPtr3) : null;
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00004158 File Offset: 0x00002358
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1172493, RefRangeEnd = 1172495, XrefRangeStart = 1172478, XrefRangeEnd = 1172493, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Material getMat()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_getMat_Private_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
		}

		// Token: 0x06000077 RID: 119 RVA: 0x000041B0 File Offset: 0x000023B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void setMaterialKeyword(Material mat, bool isEnable, string keyword)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mat);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isEnable;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(keyword);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_setMaterialKeyword_Private_Void_Material_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00004234 File Offset: 0x00002434
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172495, XrefRangeEnd = 1172496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int calcVerticesCnt(int res)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref res;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_calcVerticesCnt_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00004298 File Offset: 0x00002498
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172496, XrefRangeEnd = 1172502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Mesh getMesh()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_getMesh_Private_Mesh_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr3) : null;
		}

		// Token: 0x0600007A RID: 122 RVA: 0x000042F0 File Offset: 0x000024F0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1172525, RefRangeEnd = 1172527, XrefRangeStart = 1172502, XrefRangeEnd = 1172525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void setupMesh()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_setupMesh_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00004334 File Offset: 0x00002534
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172527, XrefRangeEnd = 1172542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void prepGraphicsBuffers()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_prepGraphicsBuffers_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00004378 File Offset: 0x00002578
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172542, XrefRangeEnd = 1172549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void checkAndRemakeCBuffer(ref GraphicsBuffer buf, int count, int stride)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(buf);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stride;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_checkAndRemakeCBuffer_Private_Void_byref_GraphicsBuffer_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			buf = ((intPtr4 == 0) ? null : new GraphicsBuffer(intPtr4));
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00004418 File Offset: 0x00002618
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172549, XrefRangeEnd = 1172553, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void releaseGraphicsBuffers()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_releaseGraphicsBuffers_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600007E RID: 126 RVA: 0x0000445C File Offset: 0x0000265C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172553, XrefRangeEnd = 1172555, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void release(ref GraphicsBuffer cb)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(cb);
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_release_Private_Void_byref_GraphicsBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				cb = ((intPtr4 == 0) ? null : new GraphicsBuffer(intPtr4));
			}
		}

		// Token: 0x0600007F RID: 127 RVA: 0x000044D8 File Offset: 0x000026D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172555, XrefRangeEnd = 1172575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool isDrawer(WaterCausticsTexGenerator texGen)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(texGen);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_isDrawer_Private_Static_Boolean_WaterCausticsTexGenerator_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00004530 File Offset: 0x00002730
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172575, XrefRangeEnd = 1172586, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00004574 File Offset: 0x00002774
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172586, XrefRangeEnd = 1172611, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LateUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_LateUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000082 RID: 130 RVA: 0x000045B8 File Offset: 0x000027B8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1172612, RefRangeEnd = 1172614, XrefRangeStart = 1172611, XrefRangeEnd = 1172612, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateManual(float deltaTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref deltaTime;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_UpdateManual_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000083 RID: 131 RVA: 0x0000460C File Offset: 0x0000280C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1172644, RefRangeEnd = 1172646, XrefRangeStart = 1172614, XrefRangeEnd = 1172644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void generate(float deltaTime, RenderTexture rt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref deltaTime;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rt);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_generate_Private_Void_Single_RenderTexture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00004678 File Offset: 0x00002878
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172646, XrefRangeEnd = 1172653, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector3 refract(Vector3 I, float eta)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref I;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eta;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_refract_Private_Vector3_Vector3_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000085 RID: 133 RVA: 0x000046F0 File Offset: 0x000028F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172653, XrefRangeEnd = 1172654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float getDecimal(float v)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_getDecimal_Private_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00004754 File Offset: 0x00002954
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1172767, RefRangeEnd = 1172768, XrefRangeStart = 1172654, XrefRangeEnd = 1172767, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void setConstantBuffer(float delteTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref delteTime;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_setConstantBuffer_Private_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000087 RID: 135 RVA: 0x000047A8 File Offset: 0x000029A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1172795, RefRangeEnd = 1172796, XrefRangeStart = 1172768, XrefRangeEnd = 1172795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void calcComputeShader()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_calcComputeShader_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000088 RID: 136 RVA: 0x000047EC File Offset: 0x000029EC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1172830, RefRangeEnd = 1172832, XrefRangeStart = 1172796, XrefRangeEnd = 1172830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void drawMesh(RenderTexture rt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_drawMesh_Private_Void_RenderTexture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00004848 File Offset: 0x00002A48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172832, XrefRangeEnd = 1172834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void storeSystemMaxMSAA()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_storeSystemMaxMSAA_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600008A RID: 138 RVA: 0x0000488C File Offset: 0x00002A8C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1172840, RefRangeEnd = 1172842, XrefRangeStart = 1172834, XrefRangeEnd = 1172840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderTexture getPPTmpRT(RenderTexture rt, bool useMSAA)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useMSAA;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_getPPTmpRT_Private_RenderTexture_RenderTexture_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr3) : null;
		}

		// Token: 0x0600008B RID: 139 RVA: 0x0000490C File Offset: 0x00002B0C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1172927, RefRangeEnd = 1172928, XrefRangeStart = 1172842, XrefRangeEnd = 1172927, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void postProcessing(RenderTexture src, RenderTexture dst)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(src);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dst);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr_postProcessing_Private_Void_RenderTexture_RenderTexture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00004980 File Offset: 0x00002B80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172928, XrefRangeEnd = 1173000, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WaterCausticsTexGenerator()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600008D RID: 141 RVA: 0x000049CC File Offset: 0x00002BCC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1173026, RefRangeEnd = 1173027, XrefRangeStart = 1173000, XrefRangeEnd = 1173026, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void _postProcessing_g__sampling_211_0(RenderTexture src, RenderTexture dst, Vector4 offV, bool useColorShift, ref WaterCausticsTexGenerator.ValueTypeCompilerGeneratedNPrivateSealedMamaUnique A_4)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(src);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dst);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offV;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useColorShift;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(A_4);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr__postProcessing_g__sampling_211_0_Internal_Static_Void_RenderTexture_RenderTexture_Vector4_Boolean_byref_ValueTypeCompilerGeneratedNPrivateSealedMamaUnique_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00004A70 File Offset: 0x00002C70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1173027, XrefRangeEnd = 1173028, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool _postProcessing_g__canDiv_211_1(float v)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.NativeMethodInfoPtr__postProcessing_g__canDiv_211_1_Internal_Static_Boolean_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00004AC4 File Offset: 0x00002CC4
		// Note: this type is marked as 'beforefieldinit'.
		static WaterCausticsTexGenerator()
		{
			Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr = IL2CPP.GetIl2CppClass("WaterCausticsModules.TexGen.dll", "MH.WaterCausticsModules", "WaterCausticsTexGenerator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr);
			WaterCausticsTexGenerator.NativeFieldInfoPtr_THREAD_SIZE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "THREAD_SIZE");
			WaterCausticsTexGenerator.NativeFieldInfoPtr_WAVE_MAX_CNT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "WAVE_MAX_CNT");
			WaterCausticsTexGenerator.NativeFieldInfoPtr__lcStyleStr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "_lcStyleStr");
			WaterCausticsTexGenerator.NativeFieldInfoPtr__lcStyleBright = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "_lcStyleBright");
			WaterCausticsTexGenerator.NativeFieldInfoPtr__lcStyleGamma = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "_lcStyleGamma");
			WaterCausticsTexGenerator.NativeFieldInfoPtr_m_generateInEditMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "m_generateInEditMode");
			WaterCausticsTexGenerator.NativeFieldInfoPtr_m_animateInEditMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "m_animateInEditMode");
			WaterCausticsTexGenerator.NativeFieldInfoPtr_m_pause = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "m_pause");
			WaterCausticsTexGenerator.NativeFieldInfoPtr_m_density = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "m_density");
			WaterCausticsTexGenerator.NativeFieldInfoPtr_m_height = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "m_height");
			WaterCausticsTexGenerator.NativeFieldInfoPtr_m_speed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "m_speed");
			WaterCausticsTexGenerator.NativeFieldInfoPtr_m_flow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "m_flow");
			WaterCausticsTexGenerator.NativeFieldInfoPtr_m_flowDirection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "m_flowDirection");
			WaterCausticsTexGenerator.NativeFieldInfoPtr_m_waves = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "m_waves");
			WaterCausticsTexGenerator.NativeFieldInfoPtr_m_calcResolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "m_calcResolution");
			WaterCausticsTexGenerator.NativeFieldInfoPtr_m_renderTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "m_renderTexture");
			WaterCausticsTexGenerator.NativeFieldInfoPtr_m_FillGap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "m_FillGap");
			WaterCausticsTexGenerator.NativeFieldInfoPtr_m_lightRay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "m_lightRay");
			WaterCausticsTexGenerator.NativeFieldInfoPtr_m_lightTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "m_lightTransform");
			WaterCausticsTexGenerator.NativeFieldInfoPtr_m_lightVector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "m_lightVector");
			WaterCausticsTexGenerator.NativeFieldInfoPtr_m_lightDirection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "m_lightDirection");
			WaterCausticsTexGenerator.NativeFieldInfoPtr_m_lightIncidentAngle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "m_lightIncidentAngle");
			WaterCausticsTexGenerator.NativeFieldInfoPtr_m_version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "m_version");
			WaterCausticsTexGenerator.NativeFieldInfoPtr_m_style = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "m_style");
			WaterCausticsTexGenerator.NativeFieldInfoPtr_m_refractedRay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "m_refractedRay");
			WaterCausticsTexGenerator.NativeFieldInfoPtr_m_brightness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "m_brightness");
			WaterCausticsTexGenerator.NativeFieldInfoPtr_m_gamma = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "m_gamma");
			WaterCausticsTexGenerator.NativeFieldInfoPtr_m_clamp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "m_clamp");
			WaterCausticsTexGenerator.NativeFieldInfoPtr_m_refractionIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "m_refractionIndex");
			WaterCausticsTexGenerator.NativeFieldInfoPtr_m_useChromaticAberration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "m_useChromaticAberration");
			WaterCausticsTexGenerator.NativeFieldInfoPtr_m_chromaticAberration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "m_chromaticAberration");
			WaterCausticsTexGenerator.NativeFieldInfoPtr_m_usePostProcessing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "m_usePostProcessing");
			WaterCausticsTexGenerator.NativeFieldInfoPtr_m_useBlur = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "m_useBlur");
			WaterCausticsTexGenerator.NativeFieldInfoPtr_m_blurIterations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "m_blurIterations");
			WaterCausticsTexGenerator.NativeFieldInfoPtr_m_blurSpread = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "m_blurSpread");
			WaterCausticsTexGenerator.NativeFieldInfoPtr_m_msaa = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "m_msaa");
			WaterCausticsTexGenerator.NativeFieldInfoPtr_m_blurDirectional = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "m_blurDirectional");
			WaterCausticsTexGenerator.NativeFieldInfoPtr_m_blurDirection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "m_blurDirection");
			WaterCausticsTexGenerator.NativeFieldInfoPtr_m_colorShift = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "m_colorShift");
			WaterCausticsTexGenerator.NativeFieldInfoPtr_m_colorShiftDir = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "m_colorShiftDir");
			WaterCausticsTexGenerator.NativeFieldInfoPtr_m_useSyncDirection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "m_useSyncDirection");
			WaterCausticsTexGenerator.NativeFieldInfoPtr_m_postBrightness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "m_postBrightness");
			WaterCausticsTexGenerator.NativeFieldInfoPtr_m_postContrast = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "m_postContrast");
			WaterCausticsTexGenerator.NativeFieldInfoPtr_m_computeShader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "m_computeShader");
			WaterCausticsTexGenerator.NativeFieldInfoPtr_m_shader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "m_shader");
			WaterCausticsTexGenerator.NativeFieldInfoPtr_ManualUpdate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "ManualUpdate");
			WaterCausticsTexGenerator.NativeFieldInfoPtr___computeShader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "__computeShader");
			WaterCausticsTexGenerator.NativeFieldInfoPtr___mat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "__mat");
			WaterCausticsTexGenerator.NativeFieldInfoPtr___mesh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "__mesh");
			WaterCausticsTexGenerator.NativeFieldInfoPtr__meshVertsCnt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "_meshVertsCnt");
			WaterCausticsTexGenerator.NativeFieldInfoPtr__bufNoise = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "_bufNoise");
			WaterCausticsTexGenerator.NativeFieldInfoPtr__bufRefract = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "_bufRefract");
			WaterCausticsTexGenerator.NativeFieldInfoPtr_s_drawer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "s_drawer");
			WaterCausticsTexGenerator.NativeFieldInfoPtr__tmpDataAry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "_tmpDataAry");
			WaterCausticsTexGenerator.NativeFieldInfoPtr__tmpUVAry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "_tmpUVAry");
			WaterCausticsTexGenerator.NativeFieldInfoPtr__tmpDirAry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "_tmpDirAry");
			WaterCausticsTexGenerator.NativeFieldInfoPtr_NOISE_RADIUS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "NOISE_RADIUS");
			WaterCausticsTexGenerator.NativeFieldInfoPtr_NOISE_CIRCUMFERENCE_INV = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "NOISE_CIRCUMFERENCE_INV");
			WaterCausticsTexGenerator.NativeFieldInfoPtr__sysMaxMSAA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "_sysMaxMSAA");
			WaterCausticsTexGenerator.NativeMethodInfoPtr_get_useChromAbe_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663298);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_get_bufSize3or1_Private_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663299);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_get_generateInEditMode_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663300);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_set_generateInEditMode_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663301);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_get_animateInEditMode_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663302);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_set_animateInEditMode_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663303);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_get_pause_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663304);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_set_pause_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663305);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_get_density_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663306);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_set_density_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663307);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_get_height_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663308);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_set_height_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663309);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_get_speed_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663310);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_set_speed_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663311);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_get_flow_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663312);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_set_flow_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663313);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_get_flowDirection_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663314);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_set_flowDirection_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663315);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_get_waves_Public_get_List_1_Wave_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663316);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_get_calculateResolution_Public_get_CalcRes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663317);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_set_calculateResolution_Public_set_Void_CalcRes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663318);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_get_renderTexture_Public_get_RenderTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663319);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_set_renderTexture_Public_set_Void_RenderTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663320);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_get_fillGapAmount_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663321);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_set_fillGapAmount_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663322);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_get_lightRayType_Public_get_LightRay_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663323);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_set_lightRayType_Public_set_Void_LightRay_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663324);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_get_lightTransform_Public_get_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663325);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_set_lightTransform_Public_set_Void_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663326);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_get_lightVector_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663327);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_set_lightVector_Public_set_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663328);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_get_lightDirection_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663329);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_set_lightDirection_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663330);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_get_lightIncidentAngle_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663331);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_set_lightIncidentAngle_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663332);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_get_style_Public_get_Style_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663333);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_set_style_Public_set_Void_Style_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663334);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_get_refractedRayProcessing_Public_get_RefractedRay_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663335);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_set_refractedRayProcessing_Public_set_Void_RefractedRay_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663336);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_get_brightness_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663337);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_set_brightness_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663338);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_get_gamma_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663339);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_set_gamma_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663340);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_get_clamp_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663341);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_set_clamp_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663342);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_get_refractionIndex_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663343);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_set_refractionIndex_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663344);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_get_useChromaticAberration_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663345);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_set_useChromaticAberration_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663346);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_get_chromaticAberration_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663347);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_set_chromaticAberration_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663348);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_get_usePostProcessing_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663349);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_set_usePostProcessing_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663350);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_get_useBlur_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663351);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_set_useBlur_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663352);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_get_blurIterations_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663353);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_set_blurIterations_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663354);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_get_blurSpread_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663355);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_set_blurSpread_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663356);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_get_msaa_Public_get_MSAASamples_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663357);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_set_msaa_Public_set_Void_MSAASamples_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663358);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_get_blurDirectional_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663359);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_set_blurDirectional_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663360);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_get_blurDirection_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663361);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_set_blurDirection_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663362);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_get_colorShift_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663363);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_set_colorShift_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663364);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_get_colorShiftDirection_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663365);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_set_colorShiftDirection_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663366);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_get_useSyncDirection_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663367);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_set_useSyncDirection_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663368);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_get_postContrast_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663369);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_set_postContrast_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663370);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_get_postBrightness_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663371);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_set_postBrightness_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663372);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_syncDir_Private_Void_byref_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663373);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_round2Dec_Private_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663374);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_round2Dec5_Private_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663375);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_wrapAngle180_Private_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663376);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_dirToVec_Private_Static_Vector2_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663377);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_vecToDir_Private_Static_Single_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663378);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_Reset_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663379);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_VersionCheck_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663380);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663381);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663382);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663383);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663384);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_destroyAllBuffers_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663385);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_destroy_Private_Void_byref_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663386);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_getComputeShader_Private_ComputeShader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663387);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_getMat_Private_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663388);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_setMaterialKeyword_Private_Void_Material_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663389);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_calcVerticesCnt_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663390);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_getMesh_Private_Mesh_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663391);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_setupMesh_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663392);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_prepGraphicsBuffers_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663393);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_checkAndRemakeCBuffer_Private_Void_byref_GraphicsBuffer_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663394);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_releaseGraphicsBuffers_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663395);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_release_Private_Void_byref_GraphicsBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663396);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_isDrawer_Private_Static_Boolean_WaterCausticsTexGenerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663397);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663398);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_LateUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663399);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_UpdateManual_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663400);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_generate_Private_Void_Single_RenderTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663401);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_refract_Private_Vector3_Vector3_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663402);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_getDecimal_Private_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663403);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_setConstantBuffer_Private_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663404);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_calcComputeShader_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663405);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_drawMesh_Private_Void_RenderTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663406);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_storeSystemMaxMSAA_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663407);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_getPPTmpRT_Private_RenderTexture_RenderTexture_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663408);
			WaterCausticsTexGenerator.NativeMethodInfoPtr_postProcessing_Private_Void_RenderTexture_RenderTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663409);
			WaterCausticsTexGenerator.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663410);
			WaterCausticsTexGenerator.NativeMethodInfoPtr__postProcessing_g__sampling_211_0_Internal_Static_Void_RenderTexture_RenderTexture_Vector4_Boolean_byref_ValueTypeCompilerGeneratedNPrivateSealedMamaUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663412);
			WaterCausticsTexGenerator.NativeMethodInfoPtr__postProcessing_g__canDiv_211_1_Internal_Static_Boolean_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, 100663413);
		}

		// Token: 0x06000090 RID: 144 RVA: 0x0000588C File Offset: 0x00003A8C
		public WaterCausticsTexGenerator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000091 RID: 145 RVA: 0x00005898 File Offset: 0x00003A98
		// (set) Token: 0x06000092 RID: 146 RVA: 0x000058B6 File Offset: 0x00003AB6
		public unsafe static int THREAD_SIZE
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(WaterCausticsTexGenerator.NativeFieldInfoPtr_THREAD_SIZE, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WaterCausticsTexGenerator.NativeFieldInfoPtr_THREAD_SIZE, (void*)(&value));
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000093 RID: 147 RVA: 0x000058C8 File Offset: 0x00003AC8
		// (set) Token: 0x06000094 RID: 148 RVA: 0x000058E6 File Offset: 0x00003AE6
		public unsafe static int WAVE_MAX_CNT
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(WaterCausticsTexGenerator.NativeFieldInfoPtr_WAVE_MAX_CNT, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WaterCausticsTexGenerator.NativeFieldInfoPtr_WAVE_MAX_CNT, (void*)(&value));
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000095 RID: 149 RVA: 0x000058F8 File Offset: 0x00003AF8
		// (set) Token: 0x06000096 RID: 150 RVA: 0x0000592C File Offset: 0x00003B2C
		public unsafe Il2CppStringArray _lcStyleStr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr__lcStyleStr);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr__lcStyleStr), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000097 RID: 151 RVA: 0x00005954 File Offset: 0x00003B54
		// (set) Token: 0x06000098 RID: 152 RVA: 0x00005988 File Offset: 0x00003B88
		public unsafe Il2CppStructArray<float> _lcStyleBright
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr__lcStyleBright);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr__lcStyleBright), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000099 RID: 153 RVA: 0x000059B0 File Offset: 0x00003BB0
		// (set) Token: 0x0600009A RID: 154 RVA: 0x000059E4 File Offset: 0x00003BE4
		public unsafe Il2CppStructArray<float> _lcStyleGamma
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr__lcStyleGamma);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr__lcStyleGamma), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600009B RID: 155 RVA: 0x00005A0C File Offset: 0x00003C0C
		// (set) Token: 0x0600009C RID: 156 RVA: 0x00005A34 File Offset: 0x00003C34
		public unsafe bool m_generateInEditMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_generateInEditMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_generateInEditMode)) = value;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600009D RID: 157 RVA: 0x00005A58 File Offset: 0x00003C58
		// (set) Token: 0x0600009E RID: 158 RVA: 0x00005A80 File Offset: 0x00003C80
		public unsafe bool m_animateInEditMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_animateInEditMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_animateInEditMode)) = value;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600009F RID: 159 RVA: 0x00005AA4 File Offset: 0x00003CA4
		// (set) Token: 0x060000A0 RID: 160 RVA: 0x00005ACC File Offset: 0x00003CCC
		public unsafe bool m_pause
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_pause);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_pause)) = value;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x00005AF0 File Offset: 0x00003CF0
		// (set) Token: 0x060000A2 RID: 162 RVA: 0x00005B18 File Offset: 0x00003D18
		public unsafe float m_density
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_density);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_density)) = value;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x00005B3C File Offset: 0x00003D3C
		// (set) Token: 0x060000A4 RID: 164 RVA: 0x00005B64 File Offset: 0x00003D64
		public unsafe float m_height
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_height);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_height)) = value;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x00005B88 File Offset: 0x00003D88
		// (set) Token: 0x060000A6 RID: 166 RVA: 0x00005BB0 File Offset: 0x00003DB0
		public unsafe float m_speed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_speed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_speed)) = value;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x00005BD4 File Offset: 0x00003DD4
		// (set) Token: 0x060000A8 RID: 168 RVA: 0x00005BFC File Offset: 0x00003DFC
		public unsafe float m_flow
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_flow);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_flow)) = value;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x00005C20 File Offset: 0x00003E20
		// (set) Token: 0x060000AA RID: 170 RVA: 0x00005C48 File Offset: 0x00003E48
		public unsafe float m_flowDirection
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_flowDirection);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_flowDirection)) = value;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x060000AB RID: 171 RVA: 0x00005C6C File Offset: 0x00003E6C
		// (set) Token: 0x060000AC RID: 172 RVA: 0x00005CA0 File Offset: 0x00003EA0
		public unsafe List<WaterCausticsTexGenerator.Wave> m_waves
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_waves);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<WaterCausticsTexGenerator.Wave>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_waves), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x060000AD RID: 173 RVA: 0x00005CC8 File Offset: 0x00003EC8
		// (set) Token: 0x060000AE RID: 174 RVA: 0x00005CF0 File Offset: 0x00003EF0
		public unsafe CalcRes m_calcResolution
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_calcResolution);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_calcResolution)) = value;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060000AF RID: 175 RVA: 0x00005D14 File Offset: 0x00003F14
		// (set) Token: 0x060000B0 RID: 176 RVA: 0x00005D48 File Offset: 0x00003F48
		public unsafe RenderTexture m_renderTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_renderTexture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_renderTexture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x00005D70 File Offset: 0x00003F70
		// (set) Token: 0x060000B2 RID: 178 RVA: 0x00005D98 File Offset: 0x00003F98
		public unsafe float m_FillGap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_FillGap);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_FillGap)) = value;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x00005DBC File Offset: 0x00003FBC
		// (set) Token: 0x060000B4 RID: 180 RVA: 0x00005DE4 File Offset: 0x00003FE4
		public unsafe LightRay m_lightRay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_lightRay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_lightRay)) = value;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x00005E08 File Offset: 0x00004008
		// (set) Token: 0x060000B6 RID: 182 RVA: 0x00005E3C File Offset: 0x0000403C
		public unsafe Transform m_lightTransform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_lightTransform);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_lightTransform), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x00005E64 File Offset: 0x00004064
		// (set) Token: 0x060000B8 RID: 184 RVA: 0x00005E8C File Offset: 0x0000408C
		public unsafe Vector3 m_lightVector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_lightVector);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_lightVector)) = value;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x00005EB0 File Offset: 0x000040B0
		// (set) Token: 0x060000BA RID: 186 RVA: 0x00005ED8 File Offset: 0x000040D8
		public unsafe float m_lightDirection
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_lightDirection);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_lightDirection)) = value;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000BB RID: 187 RVA: 0x00005EFC File Offset: 0x000040FC
		// (set) Token: 0x060000BC RID: 188 RVA: 0x00005F24 File Offset: 0x00004124
		public unsafe float m_lightIncidentAngle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_lightIncidentAngle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_lightIncidentAngle)) = value;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000BD RID: 189 RVA: 0x00005F48 File Offset: 0x00004148
		// (set) Token: 0x060000BE RID: 190 RVA: 0x00005F70 File Offset: 0x00004170
		public unsafe int m_version
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_version);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_version)) = value;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000BF RID: 191 RVA: 0x00005F94 File Offset: 0x00004194
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x00005FBC File Offset: 0x000041BC
		public unsafe Style m_style
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_style);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_style)) = value;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x00005FE0 File Offset: 0x000041E0
		// (set) Token: 0x060000C2 RID: 194 RVA: 0x00006008 File Offset: 0x00004208
		public unsafe RefractedRay m_refractedRay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_refractedRay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_refractedRay)) = value;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x0000602C File Offset: 0x0000422C
		// (set) Token: 0x060000C4 RID: 196 RVA: 0x00006054 File Offset: 0x00004254
		public unsafe float m_brightness
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_brightness);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_brightness)) = value;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x00006078 File Offset: 0x00004278
		// (set) Token: 0x060000C6 RID: 198 RVA: 0x000060A0 File Offset: 0x000042A0
		public unsafe float m_gamma
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_gamma);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_gamma)) = value;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x000060C4 File Offset: 0x000042C4
		// (set) Token: 0x060000C8 RID: 200 RVA: 0x000060EC File Offset: 0x000042EC
		public unsafe float m_clamp
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_clamp);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_clamp)) = value;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x00006110 File Offset: 0x00004310
		// (set) Token: 0x060000CA RID: 202 RVA: 0x00006138 File Offset: 0x00004338
		public unsafe float m_refractionIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_refractionIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_refractionIndex)) = value;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000CB RID: 203 RVA: 0x0000615C File Offset: 0x0000435C
		// (set) Token: 0x060000CC RID: 204 RVA: 0x00006184 File Offset: 0x00004384
		public unsafe bool m_useChromaticAberration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_useChromaticAberration);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_useChromaticAberration)) = value;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000CD RID: 205 RVA: 0x000061A8 File Offset: 0x000043A8
		// (set) Token: 0x060000CE RID: 206 RVA: 0x000061D0 File Offset: 0x000043D0
		public unsafe float m_chromaticAberration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_chromaticAberration);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_chromaticAberration)) = value;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000CF RID: 207 RVA: 0x000061F4 File Offset: 0x000043F4
		// (set) Token: 0x060000D0 RID: 208 RVA: 0x0000621C File Offset: 0x0000441C
		public unsafe bool m_usePostProcessing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_usePostProcessing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_usePostProcessing)) = value;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x00006240 File Offset: 0x00004440
		// (set) Token: 0x060000D2 RID: 210 RVA: 0x00006268 File Offset: 0x00004468
		public unsafe bool m_useBlur
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_useBlur);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_useBlur)) = value;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x0000628C File Offset: 0x0000448C
		// (set) Token: 0x060000D4 RID: 212 RVA: 0x000062B4 File Offset: 0x000044B4
		public unsafe int m_blurIterations
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_blurIterations);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_blurIterations)) = value;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x000062D8 File Offset: 0x000044D8
		// (set) Token: 0x060000D6 RID: 214 RVA: 0x00006300 File Offset: 0x00004500
		public unsafe float m_blurSpread
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_blurSpread);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_blurSpread)) = value;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x00006324 File Offset: 0x00004524
		// (set) Token: 0x060000D8 RID: 216 RVA: 0x0000634C File Offset: 0x0000454C
		public unsafe MSAASamples m_msaa
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_msaa);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_msaa)) = value;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x00006370 File Offset: 0x00004570
		// (set) Token: 0x060000DA RID: 218 RVA: 0x00006398 File Offset: 0x00004598
		public unsafe float m_blurDirectional
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_blurDirectional);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_blurDirectional)) = value;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000DB RID: 219 RVA: 0x000063BC File Offset: 0x000045BC
		// (set) Token: 0x060000DC RID: 220 RVA: 0x000063E4 File Offset: 0x000045E4
		public unsafe float m_blurDirection
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_blurDirection);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_blurDirection)) = value;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000DD RID: 221 RVA: 0x00006408 File Offset: 0x00004608
		// (set) Token: 0x060000DE RID: 222 RVA: 0x00006430 File Offset: 0x00004630
		public unsafe float m_colorShift
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_colorShift);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_colorShift)) = value;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000DF RID: 223 RVA: 0x00006454 File Offset: 0x00004654
		// (set) Token: 0x060000E0 RID: 224 RVA: 0x0000647C File Offset: 0x0000467C
		public unsafe float m_colorShiftDir
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_colorShiftDir);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_colorShiftDir)) = value;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x000064A0 File Offset: 0x000046A0
		// (set) Token: 0x060000E2 RID: 226 RVA: 0x000064C8 File Offset: 0x000046C8
		public unsafe bool m_useSyncDirection
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_useSyncDirection);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_useSyncDirection)) = value;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x000064EC File Offset: 0x000046EC
		// (set) Token: 0x060000E4 RID: 228 RVA: 0x00006514 File Offset: 0x00004714
		public unsafe float m_postBrightness
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_postBrightness);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_postBrightness)) = value;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x00006538 File Offset: 0x00004738
		// (set) Token: 0x060000E6 RID: 230 RVA: 0x00006560 File Offset: 0x00004760
		public unsafe float m_postContrast
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_postContrast);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_postContrast)) = value;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x00006584 File Offset: 0x00004784
		// (set) Token: 0x060000E8 RID: 232 RVA: 0x000065B8 File Offset: 0x000047B8
		public unsafe ComputeShader m_computeShader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_computeShader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ComputeShader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_computeShader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x000065E0 File Offset: 0x000047E0
		// (set) Token: 0x060000EA RID: 234 RVA: 0x00006614 File Offset: 0x00004814
		public unsafe Shader m_shader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_shader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_m_shader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000EB RID: 235 RVA: 0x0000663C File Offset: 0x0000483C
		// (set) Token: 0x060000EC RID: 236 RVA: 0x00006664 File Offset: 0x00004864
		public unsafe bool ManualUpdate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_ManualUpdate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr_ManualUpdate)) = value;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000ED RID: 237 RVA: 0x00006688 File Offset: 0x00004888
		// (set) Token: 0x060000EE RID: 238 RVA: 0x000066BC File Offset: 0x000048BC
		public unsafe ComputeShader __computeShader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr___computeShader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ComputeShader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr___computeShader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000EF RID: 239 RVA: 0x000066E4 File Offset: 0x000048E4
		// (set) Token: 0x060000F0 RID: 240 RVA: 0x00006718 File Offset: 0x00004918
		public unsafe Material __mat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr___mat);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr___mat), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x00006740 File Offset: 0x00004940
		// (set) Token: 0x060000F2 RID: 242 RVA: 0x00006774 File Offset: 0x00004974
		public unsafe Mesh __mesh
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr___mesh);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr___mesh), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x0000679C File Offset: 0x0000499C
		// (set) Token: 0x060000F4 RID: 244 RVA: 0x000067C4 File Offset: 0x000049C4
		public unsafe int _meshVertsCnt
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr__meshVertsCnt);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr__meshVertsCnt)) = value;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x000067E8 File Offset: 0x000049E8
		// (set) Token: 0x060000F6 RID: 246 RVA: 0x0000681C File Offset: 0x00004A1C
		public unsafe GraphicsBuffer _bufNoise
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr__bufNoise);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GraphicsBuffer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr__bufNoise), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x00006844 File Offset: 0x00004A44
		// (set) Token: 0x060000F8 RID: 248 RVA: 0x00006878 File Offset: 0x00004A78
		public unsafe GraphicsBuffer _bufRefract
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr__bufRefract);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GraphicsBuffer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr__bufRefract), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x000068A0 File Offset: 0x00004AA0
		// (set) Token: 0x060000FA RID: 250 RVA: 0x000068CB File Offset: 0x00004ACB
		public unsafe static Dictionary<RenderTexture, WaterCausticsTexGenerator> s_drawer
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(WaterCausticsTexGenerator.NativeFieldInfoPtr_s_drawer, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<RenderTexture, WaterCausticsTexGenerator>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WaterCausticsTexGenerator.NativeFieldInfoPtr_s_drawer, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000FB RID: 251 RVA: 0x000068E0 File Offset: 0x00004AE0
		// (set) Token: 0x060000FC RID: 252 RVA: 0x00006914 File Offset: 0x00004B14
		public unsafe Il2CppStructArray<Vector4> _tmpDataAry
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr__tmpDataAry);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector4>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr__tmpDataAry), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000FD RID: 253 RVA: 0x0000693C File Offset: 0x00004B3C
		// (set) Token: 0x060000FE RID: 254 RVA: 0x00006970 File Offset: 0x00004B70
		public unsafe Il2CppStructArray<Vector4> _tmpUVAry
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr__tmpUVAry);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector4>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr__tmpUVAry), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000FF RID: 255 RVA: 0x00006998 File Offset: 0x00004B98
		// (set) Token: 0x06000100 RID: 256 RVA: 0x000069CC File Offset: 0x00004BCC
		public unsafe Il2CppStructArray<Vector4> _tmpDirAry
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr__tmpDirAry);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector4>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr__tmpDirAry), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000101 RID: 257 RVA: 0x000069F4 File Offset: 0x00004BF4
		// (set) Token: 0x06000102 RID: 258 RVA: 0x00006A12 File Offset: 0x00004C12
		public unsafe static float NOISE_RADIUS
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(WaterCausticsTexGenerator.NativeFieldInfoPtr_NOISE_RADIUS, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WaterCausticsTexGenerator.NativeFieldInfoPtr_NOISE_RADIUS, (void*)(&value));
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000103 RID: 259 RVA: 0x00006A24 File Offset: 0x00004C24
		// (set) Token: 0x06000104 RID: 260 RVA: 0x00006A42 File Offset: 0x00004C42
		public unsafe static float NOISE_CIRCUMFERENCE_INV
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(WaterCausticsTexGenerator.NativeFieldInfoPtr_NOISE_CIRCUMFERENCE_INV, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WaterCausticsTexGenerator.NativeFieldInfoPtr_NOISE_CIRCUMFERENCE_INV, (void*)(&value));
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000105 RID: 261 RVA: 0x00006A54 File Offset: 0x00004C54
		// (set) Token: 0x06000106 RID: 262 RVA: 0x00006A7C File Offset: 0x00004C7C
		public unsafe int _sysMaxMSAA
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr__sysMaxMSAA);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.NativeFieldInfoPtr__sysMaxMSAA)) = value;
			}
		}

		// Token: 0x0400000E RID: 14
		private static readonly IntPtr NativeFieldInfoPtr_THREAD_SIZE;

		// Token: 0x0400000F RID: 15
		private static readonly IntPtr NativeFieldInfoPtr_WAVE_MAX_CNT;

		// Token: 0x04000010 RID: 16
		private static readonly IntPtr NativeFieldInfoPtr__lcStyleStr;

		// Token: 0x04000011 RID: 17
		private static readonly IntPtr NativeFieldInfoPtr__lcStyleBright;

		// Token: 0x04000012 RID: 18
		private static readonly IntPtr NativeFieldInfoPtr__lcStyleGamma;

		// Token: 0x04000013 RID: 19
		private static readonly IntPtr NativeFieldInfoPtr_m_generateInEditMode;

		// Token: 0x04000014 RID: 20
		private static readonly IntPtr NativeFieldInfoPtr_m_animateInEditMode;

		// Token: 0x04000015 RID: 21
		private static readonly IntPtr NativeFieldInfoPtr_m_pause;

		// Token: 0x04000016 RID: 22
		private static readonly IntPtr NativeFieldInfoPtr_m_density;

		// Token: 0x04000017 RID: 23
		private static readonly IntPtr NativeFieldInfoPtr_m_height;

		// Token: 0x04000018 RID: 24
		private static readonly IntPtr NativeFieldInfoPtr_m_speed;

		// Token: 0x04000019 RID: 25
		private static readonly IntPtr NativeFieldInfoPtr_m_flow;

		// Token: 0x0400001A RID: 26
		private static readonly IntPtr NativeFieldInfoPtr_m_flowDirection;

		// Token: 0x0400001B RID: 27
		private static readonly IntPtr NativeFieldInfoPtr_m_waves;

		// Token: 0x0400001C RID: 28
		private static readonly IntPtr NativeFieldInfoPtr_m_calcResolution;

		// Token: 0x0400001D RID: 29
		private static readonly IntPtr NativeFieldInfoPtr_m_renderTexture;

		// Token: 0x0400001E RID: 30
		private static readonly IntPtr NativeFieldInfoPtr_m_FillGap;

		// Token: 0x0400001F RID: 31
		private static readonly IntPtr NativeFieldInfoPtr_m_lightRay;

		// Token: 0x04000020 RID: 32
		private static readonly IntPtr NativeFieldInfoPtr_m_lightTransform;

		// Token: 0x04000021 RID: 33
		private static readonly IntPtr NativeFieldInfoPtr_m_lightVector;

		// Token: 0x04000022 RID: 34
		private static readonly IntPtr NativeFieldInfoPtr_m_lightDirection;

		// Token: 0x04000023 RID: 35
		private static readonly IntPtr NativeFieldInfoPtr_m_lightIncidentAngle;

		// Token: 0x04000024 RID: 36
		private static readonly IntPtr NativeFieldInfoPtr_m_version;

		// Token: 0x04000025 RID: 37
		private static readonly IntPtr NativeFieldInfoPtr_m_style;

		// Token: 0x04000026 RID: 38
		private static readonly IntPtr NativeFieldInfoPtr_m_refractedRay;

		// Token: 0x04000027 RID: 39
		private static readonly IntPtr NativeFieldInfoPtr_m_brightness;

		// Token: 0x04000028 RID: 40
		private static readonly IntPtr NativeFieldInfoPtr_m_gamma;

		// Token: 0x04000029 RID: 41
		private static readonly IntPtr NativeFieldInfoPtr_m_clamp;

		// Token: 0x0400002A RID: 42
		private static readonly IntPtr NativeFieldInfoPtr_m_refractionIndex;

		// Token: 0x0400002B RID: 43
		private static readonly IntPtr NativeFieldInfoPtr_m_useChromaticAberration;

		// Token: 0x0400002C RID: 44
		private static readonly IntPtr NativeFieldInfoPtr_m_chromaticAberration;

		// Token: 0x0400002D RID: 45
		private static readonly IntPtr NativeFieldInfoPtr_m_usePostProcessing;

		// Token: 0x0400002E RID: 46
		private static readonly IntPtr NativeFieldInfoPtr_m_useBlur;

		// Token: 0x0400002F RID: 47
		private static readonly IntPtr NativeFieldInfoPtr_m_blurIterations;

		// Token: 0x04000030 RID: 48
		private static readonly IntPtr NativeFieldInfoPtr_m_blurSpread;

		// Token: 0x04000031 RID: 49
		private static readonly IntPtr NativeFieldInfoPtr_m_msaa;

		// Token: 0x04000032 RID: 50
		private static readonly IntPtr NativeFieldInfoPtr_m_blurDirectional;

		// Token: 0x04000033 RID: 51
		private static readonly IntPtr NativeFieldInfoPtr_m_blurDirection;

		// Token: 0x04000034 RID: 52
		private static readonly IntPtr NativeFieldInfoPtr_m_colorShift;

		// Token: 0x04000035 RID: 53
		private static readonly IntPtr NativeFieldInfoPtr_m_colorShiftDir;

		// Token: 0x04000036 RID: 54
		private static readonly IntPtr NativeFieldInfoPtr_m_useSyncDirection;

		// Token: 0x04000037 RID: 55
		private static readonly IntPtr NativeFieldInfoPtr_m_postBrightness;

		// Token: 0x04000038 RID: 56
		private static readonly IntPtr NativeFieldInfoPtr_m_postContrast;

		// Token: 0x04000039 RID: 57
		private static readonly IntPtr NativeFieldInfoPtr_m_computeShader;

		// Token: 0x0400003A RID: 58
		private static readonly IntPtr NativeFieldInfoPtr_m_shader;

		// Token: 0x0400003B RID: 59
		private static readonly IntPtr NativeFieldInfoPtr_ManualUpdate;

		// Token: 0x0400003C RID: 60
		private static readonly IntPtr NativeFieldInfoPtr___computeShader;

		// Token: 0x0400003D RID: 61
		private static readonly IntPtr NativeFieldInfoPtr___mat;

		// Token: 0x0400003E RID: 62
		private static readonly IntPtr NativeFieldInfoPtr___mesh;

		// Token: 0x0400003F RID: 63
		private static readonly IntPtr NativeFieldInfoPtr__meshVertsCnt;

		// Token: 0x04000040 RID: 64
		private static readonly IntPtr NativeFieldInfoPtr__bufNoise;

		// Token: 0x04000041 RID: 65
		private static readonly IntPtr NativeFieldInfoPtr__bufRefract;

		// Token: 0x04000042 RID: 66
		private static readonly IntPtr NativeFieldInfoPtr_s_drawer;

		// Token: 0x04000043 RID: 67
		private static readonly IntPtr NativeFieldInfoPtr__tmpDataAry;

		// Token: 0x04000044 RID: 68
		private static readonly IntPtr NativeFieldInfoPtr__tmpUVAry;

		// Token: 0x04000045 RID: 69
		private static readonly IntPtr NativeFieldInfoPtr__tmpDirAry;

		// Token: 0x04000046 RID: 70
		private static readonly IntPtr NativeFieldInfoPtr_NOISE_RADIUS;

		// Token: 0x04000047 RID: 71
		private static readonly IntPtr NativeFieldInfoPtr_NOISE_CIRCUMFERENCE_INV;

		// Token: 0x04000048 RID: 72
		private static readonly IntPtr NativeFieldInfoPtr__sysMaxMSAA;

		// Token: 0x04000049 RID: 73
		private static readonly IntPtr NativeMethodInfoPtr_get_useChromAbe_Private_get_Boolean_0;

		// Token: 0x0400004A RID: 74
		private static readonly IntPtr NativeMethodInfoPtr_get_bufSize3or1_Private_get_Int32_0;

		// Token: 0x0400004B RID: 75
		private static readonly IntPtr NativeMethodInfoPtr_get_generateInEditMode_Public_get_Boolean_0;

		// Token: 0x0400004C RID: 76
		private static readonly IntPtr NativeMethodInfoPtr_set_generateInEditMode_Public_set_Void_Boolean_0;

		// Token: 0x0400004D RID: 77
		private static readonly IntPtr NativeMethodInfoPtr_get_animateInEditMode_Public_get_Boolean_0;

		// Token: 0x0400004E RID: 78
		private static readonly IntPtr NativeMethodInfoPtr_set_animateInEditMode_Public_set_Void_Boolean_0;

		// Token: 0x0400004F RID: 79
		private static readonly IntPtr NativeMethodInfoPtr_get_pause_Public_get_Boolean_0;

		// Token: 0x04000050 RID: 80
		private static readonly IntPtr NativeMethodInfoPtr_set_pause_Public_set_Void_Boolean_0;

		// Token: 0x04000051 RID: 81
		private static readonly IntPtr NativeMethodInfoPtr_get_density_Public_get_Single_0;

		// Token: 0x04000052 RID: 82
		private static readonly IntPtr NativeMethodInfoPtr_set_density_Public_set_Void_Single_0;

		// Token: 0x04000053 RID: 83
		private static readonly IntPtr NativeMethodInfoPtr_get_height_Public_get_Single_0;

		// Token: 0x04000054 RID: 84
		private static readonly IntPtr NativeMethodInfoPtr_set_height_Public_set_Void_Single_0;

		// Token: 0x04000055 RID: 85
		private static readonly IntPtr NativeMethodInfoPtr_get_speed_Public_get_Single_0;

		// Token: 0x04000056 RID: 86
		private static readonly IntPtr NativeMethodInfoPtr_set_speed_Public_set_Void_Single_0;

		// Token: 0x04000057 RID: 87
		private static readonly IntPtr NativeMethodInfoPtr_get_flow_Public_get_Single_0;

		// Token: 0x04000058 RID: 88
		private static readonly IntPtr NativeMethodInfoPtr_set_flow_Public_set_Void_Single_0;

		// Token: 0x04000059 RID: 89
		private static readonly IntPtr NativeMethodInfoPtr_get_flowDirection_Public_get_Single_0;

		// Token: 0x0400005A RID: 90
		private static readonly IntPtr NativeMethodInfoPtr_set_flowDirection_Public_set_Void_Single_0;

		// Token: 0x0400005B RID: 91
		private static readonly IntPtr NativeMethodInfoPtr_get_waves_Public_get_List_1_Wave_0;

		// Token: 0x0400005C RID: 92
		private static readonly IntPtr NativeMethodInfoPtr_get_calculateResolution_Public_get_CalcRes_0;

		// Token: 0x0400005D RID: 93
		private static readonly IntPtr NativeMethodInfoPtr_set_calculateResolution_Public_set_Void_CalcRes_0;

		// Token: 0x0400005E RID: 94
		private static readonly IntPtr NativeMethodInfoPtr_get_renderTexture_Public_get_RenderTexture_0;

		// Token: 0x0400005F RID: 95
		private static readonly IntPtr NativeMethodInfoPtr_set_renderTexture_Public_set_Void_RenderTexture_0;

		// Token: 0x04000060 RID: 96
		private static readonly IntPtr NativeMethodInfoPtr_get_fillGapAmount_Public_get_Single_0;

		// Token: 0x04000061 RID: 97
		private static readonly IntPtr NativeMethodInfoPtr_set_fillGapAmount_Public_set_Void_Single_0;

		// Token: 0x04000062 RID: 98
		private static readonly IntPtr NativeMethodInfoPtr_get_lightRayType_Public_get_LightRay_0;

		// Token: 0x04000063 RID: 99
		private static readonly IntPtr NativeMethodInfoPtr_set_lightRayType_Public_set_Void_LightRay_0;

		// Token: 0x04000064 RID: 100
		private static readonly IntPtr NativeMethodInfoPtr_get_lightTransform_Public_get_Transform_0;

		// Token: 0x04000065 RID: 101
		private static readonly IntPtr NativeMethodInfoPtr_set_lightTransform_Public_set_Void_Transform_0;

		// Token: 0x04000066 RID: 102
		private static readonly IntPtr NativeMethodInfoPtr_get_lightVector_Public_get_Vector3_0;

		// Token: 0x04000067 RID: 103
		private static readonly IntPtr NativeMethodInfoPtr_set_lightVector_Public_set_Void_Vector3_0;

		// Token: 0x04000068 RID: 104
		private static readonly IntPtr NativeMethodInfoPtr_get_lightDirection_Public_get_Single_0;

		// Token: 0x04000069 RID: 105
		private static readonly IntPtr NativeMethodInfoPtr_set_lightDirection_Public_set_Void_Single_0;

		// Token: 0x0400006A RID: 106
		private static readonly IntPtr NativeMethodInfoPtr_get_lightIncidentAngle_Public_get_Single_0;

		// Token: 0x0400006B RID: 107
		private static readonly IntPtr NativeMethodInfoPtr_set_lightIncidentAngle_Public_set_Void_Single_0;

		// Token: 0x0400006C RID: 108
		private static readonly IntPtr NativeMethodInfoPtr_get_style_Public_get_Style_0;

		// Token: 0x0400006D RID: 109
		private static readonly IntPtr NativeMethodInfoPtr_set_style_Public_set_Void_Style_0;

		// Token: 0x0400006E RID: 110
		private static readonly IntPtr NativeMethodInfoPtr_get_refractedRayProcessing_Public_get_RefractedRay_0;

		// Token: 0x0400006F RID: 111
		private static readonly IntPtr NativeMethodInfoPtr_set_refractedRayProcessing_Public_set_Void_RefractedRay_0;

		// Token: 0x04000070 RID: 112
		private static readonly IntPtr NativeMethodInfoPtr_get_brightness_Public_get_Single_0;

		// Token: 0x04000071 RID: 113
		private static readonly IntPtr NativeMethodInfoPtr_set_brightness_Public_set_Void_Single_0;

		// Token: 0x04000072 RID: 114
		private static readonly IntPtr NativeMethodInfoPtr_get_gamma_Public_get_Single_0;

		// Token: 0x04000073 RID: 115
		private static readonly IntPtr NativeMethodInfoPtr_set_gamma_Public_set_Void_Single_0;

		// Token: 0x04000074 RID: 116
		private static readonly IntPtr NativeMethodInfoPtr_get_clamp_Public_get_Single_0;

		// Token: 0x04000075 RID: 117
		private static readonly IntPtr NativeMethodInfoPtr_set_clamp_Public_set_Void_Single_0;

		// Token: 0x04000076 RID: 118
		private static readonly IntPtr NativeMethodInfoPtr_get_refractionIndex_Public_get_Single_0;

		// Token: 0x04000077 RID: 119
		private static readonly IntPtr NativeMethodInfoPtr_set_refractionIndex_Public_set_Void_Single_0;

		// Token: 0x04000078 RID: 120
		private static readonly IntPtr NativeMethodInfoPtr_get_useChromaticAberration_Public_get_Boolean_0;

		// Token: 0x04000079 RID: 121
		private static readonly IntPtr NativeMethodInfoPtr_set_useChromaticAberration_Public_set_Void_Boolean_0;

		// Token: 0x0400007A RID: 122
		private static readonly IntPtr NativeMethodInfoPtr_get_chromaticAberration_Public_get_Single_0;

		// Token: 0x0400007B RID: 123
		private static readonly IntPtr NativeMethodInfoPtr_set_chromaticAberration_Public_set_Void_Single_0;

		// Token: 0x0400007C RID: 124
		private static readonly IntPtr NativeMethodInfoPtr_get_usePostProcessing_Public_get_Boolean_0;

		// Token: 0x0400007D RID: 125
		private static readonly IntPtr NativeMethodInfoPtr_set_usePostProcessing_Public_set_Void_Boolean_0;

		// Token: 0x0400007E RID: 126
		private static readonly IntPtr NativeMethodInfoPtr_get_useBlur_Public_get_Boolean_0;

		// Token: 0x0400007F RID: 127
		private static readonly IntPtr NativeMethodInfoPtr_set_useBlur_Public_set_Void_Boolean_0;

		// Token: 0x04000080 RID: 128
		private static readonly IntPtr NativeMethodInfoPtr_get_blurIterations_Public_get_Int32_0;

		// Token: 0x04000081 RID: 129
		private static readonly IntPtr NativeMethodInfoPtr_set_blurIterations_Public_set_Void_Int32_0;

		// Token: 0x04000082 RID: 130
		private static readonly IntPtr NativeMethodInfoPtr_get_blurSpread_Public_get_Single_0;

		// Token: 0x04000083 RID: 131
		private static readonly IntPtr NativeMethodInfoPtr_set_blurSpread_Public_set_Void_Single_0;

		// Token: 0x04000084 RID: 132
		private static readonly IntPtr NativeMethodInfoPtr_get_msaa_Public_get_MSAASamples_0;

		// Token: 0x04000085 RID: 133
		private static readonly IntPtr NativeMethodInfoPtr_set_msaa_Public_set_Void_MSAASamples_0;

		// Token: 0x04000086 RID: 134
		private static readonly IntPtr NativeMethodInfoPtr_get_blurDirectional_Public_get_Single_0;

		// Token: 0x04000087 RID: 135
		private static readonly IntPtr NativeMethodInfoPtr_set_blurDirectional_Public_set_Void_Single_0;

		// Token: 0x04000088 RID: 136
		private static readonly IntPtr NativeMethodInfoPtr_get_blurDirection_Public_get_Single_0;

		// Token: 0x04000089 RID: 137
		private static readonly IntPtr NativeMethodInfoPtr_set_blurDirection_Public_set_Void_Single_0;

		// Token: 0x0400008A RID: 138
		private static readonly IntPtr NativeMethodInfoPtr_get_colorShift_Public_get_Single_0;

		// Token: 0x0400008B RID: 139
		private static readonly IntPtr NativeMethodInfoPtr_set_colorShift_Public_set_Void_Single_0;

		// Token: 0x0400008C RID: 140
		private static readonly IntPtr NativeMethodInfoPtr_get_colorShiftDirection_Public_get_Single_0;

		// Token: 0x0400008D RID: 141
		private static readonly IntPtr NativeMethodInfoPtr_set_colorShiftDirection_Public_set_Void_Single_0;

		// Token: 0x0400008E RID: 142
		private static readonly IntPtr NativeMethodInfoPtr_get_useSyncDirection_Public_get_Boolean_0;

		// Token: 0x0400008F RID: 143
		private static readonly IntPtr NativeMethodInfoPtr_set_useSyncDirection_Public_set_Void_Boolean_0;

		// Token: 0x04000090 RID: 144
		private static readonly IntPtr NativeMethodInfoPtr_get_postContrast_Public_get_Single_0;

		// Token: 0x04000091 RID: 145
		private static readonly IntPtr NativeMethodInfoPtr_set_postContrast_Public_set_Void_Single_0;

		// Token: 0x04000092 RID: 146
		private static readonly IntPtr NativeMethodInfoPtr_get_postBrightness_Public_get_Single_0;

		// Token: 0x04000093 RID: 147
		private static readonly IntPtr NativeMethodInfoPtr_set_postBrightness_Public_set_Void_Single_0;

		// Token: 0x04000094 RID: 148
		private static readonly IntPtr NativeMethodInfoPtr_syncDir_Private_Void_byref_Single_Single_0;

		// Token: 0x04000095 RID: 149
		private static readonly IntPtr NativeMethodInfoPtr_round2Dec_Private_Static_Single_Single_0;

		// Token: 0x04000096 RID: 150
		private static readonly IntPtr NativeMethodInfoPtr_round2Dec5_Private_Static_Single_Single_0;

		// Token: 0x04000097 RID: 151
		private static readonly IntPtr NativeMethodInfoPtr_wrapAngle180_Private_Static_Single_Single_0;

		// Token: 0x04000098 RID: 152
		private static readonly IntPtr NativeMethodInfoPtr_dirToVec_Private_Static_Vector2_Single_0;

		// Token: 0x04000099 RID: 153
		private static readonly IntPtr NativeMethodInfoPtr_vecToDir_Private_Static_Single_Vector2_0;

		// Token: 0x0400009A RID: 154
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Private_Void_0;

		// Token: 0x0400009B RID: 155
		private static readonly IntPtr NativeMethodInfoPtr_VersionCheck_Internal_Void_0;

		// Token: 0x0400009C RID: 156
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x0400009D RID: 157
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x0400009E RID: 158
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

		// Token: 0x0400009F RID: 159
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

		// Token: 0x040000A0 RID: 160
		private static readonly IntPtr NativeMethodInfoPtr_destroyAllBuffers_Private_Void_0;

		// Token: 0x040000A1 RID: 161
		private static readonly IntPtr NativeMethodInfoPtr_destroy_Private_Void_byref_T_0;

		// Token: 0x040000A2 RID: 162
		private static readonly IntPtr NativeMethodInfoPtr_getComputeShader_Private_ComputeShader_0;

		// Token: 0x040000A3 RID: 163
		private static readonly IntPtr NativeMethodInfoPtr_getMat_Private_Material_0;

		// Token: 0x040000A4 RID: 164
		private static readonly IntPtr NativeMethodInfoPtr_setMaterialKeyword_Private_Void_Material_Boolean_String_0;

		// Token: 0x040000A5 RID: 165
		private static readonly IntPtr NativeMethodInfoPtr_calcVerticesCnt_Private_Int32_Int32_0;

		// Token: 0x040000A6 RID: 166
		private static readonly IntPtr NativeMethodInfoPtr_getMesh_Private_Mesh_0;

		// Token: 0x040000A7 RID: 167
		private static readonly IntPtr NativeMethodInfoPtr_setupMesh_Private_Void_0;

		// Token: 0x040000A8 RID: 168
		private static readonly IntPtr NativeMethodInfoPtr_prepGraphicsBuffers_Private_Void_0;

		// Token: 0x040000A9 RID: 169
		private static readonly IntPtr NativeMethodInfoPtr_checkAndRemakeCBuffer_Private_Void_byref_GraphicsBuffer_Int32_Int32_0;

		// Token: 0x040000AA RID: 170
		private static readonly IntPtr NativeMethodInfoPtr_releaseGraphicsBuffers_Private_Void_0;

		// Token: 0x040000AB RID: 171
		private static readonly IntPtr NativeMethodInfoPtr_release_Private_Void_byref_GraphicsBuffer_0;

		// Token: 0x040000AC RID: 172
		private static readonly IntPtr NativeMethodInfoPtr_isDrawer_Private_Static_Boolean_WaterCausticsTexGenerator_0;

		// Token: 0x040000AD RID: 173
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x040000AE RID: 174
		private static readonly IntPtr NativeMethodInfoPtr_LateUpdate_Private_Void_0;

		// Token: 0x040000AF RID: 175
		private static readonly IntPtr NativeMethodInfoPtr_UpdateManual_Public_Void_Single_0;

		// Token: 0x040000B0 RID: 176
		private static readonly IntPtr NativeMethodInfoPtr_generate_Private_Void_Single_RenderTexture_0;

		// Token: 0x040000B1 RID: 177
		private static readonly IntPtr NativeMethodInfoPtr_refract_Private_Vector3_Vector3_Single_0;

		// Token: 0x040000B2 RID: 178
		private static readonly IntPtr NativeMethodInfoPtr_getDecimal_Private_Single_Single_0;

		// Token: 0x040000B3 RID: 179
		private static readonly IntPtr NativeMethodInfoPtr_setConstantBuffer_Private_Void_Single_0;

		// Token: 0x040000B4 RID: 180
		private static readonly IntPtr NativeMethodInfoPtr_calcComputeShader_Private_Void_0;

		// Token: 0x040000B5 RID: 181
		private static readonly IntPtr NativeMethodInfoPtr_drawMesh_Private_Void_RenderTexture_0;

		// Token: 0x040000B6 RID: 182
		private static readonly IntPtr NativeMethodInfoPtr_storeSystemMaxMSAA_Private_Void_0;

		// Token: 0x040000B7 RID: 183
		private static readonly IntPtr NativeMethodInfoPtr_getPPTmpRT_Private_RenderTexture_RenderTexture_Boolean_0;

		// Token: 0x040000B8 RID: 184
		private static readonly IntPtr NativeMethodInfoPtr_postProcessing_Private_Void_RenderTexture_RenderTexture_0;

		// Token: 0x040000B9 RID: 185
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040000BA RID: 186
		private static readonly IntPtr NativeMethodInfoPtr__postProcessing_g__sampling_211_0_Internal_Static_Void_RenderTexture_RenderTexture_Vector4_Boolean_byref_ValueTypeCompilerGeneratedNPrivateSealedMamaUnique_0;

		// Token: 0x040000BB RID: 187
		private static readonly IntPtr NativeMethodInfoPtr__postProcessing_g__canDiv_211_1_Internal_Static_Boolean_Single_0;

		// Token: 0x02000004 RID: 4
		public class pID : global::Il2CppSystem.Object
		{
			// Token: 0x06000107 RID: 263 RVA: 0x00006AA0 File Offset: 0x00004CA0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe pID()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WaterCausticsTexGenerator.pID>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.pID.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000108 RID: 264 RVA: 0x00006AEC File Offset: 0x00004CEC
			// Note: this type is marked as 'beforefieldinit'.
			static pID()
			{
				Il2CppClassPointerStore<WaterCausticsTexGenerator.pID>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "pID");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WaterCausticsTexGenerator.pID>.NativeClassPtr);
				WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__WaveCnt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator.pID>.NativeClassPtr, "_WaveCnt");
				WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__WaveData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator.pID>.NativeClassPtr, "_WaveData");
				WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__WaveUVShift = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator.pID>.NativeClassPtr, "_WaveUVShift");
				WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__WaveNoiseDir = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator.pID>.NativeClassPtr, "_WaveNoiseDir");
				WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__CalcResUI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator.pID>.NativeClassPtr, "_CalcResUI");
				WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__CalcTexel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator.pID>.NativeClassPtr, "_CalcTexel");
				WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__CalcTexelInv = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator.pID>.NativeClassPtr, "_CalcTexelInv");
				WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__LightDir = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator.pID>.NativeClassPtr, "_LightDir");
				WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__Eta = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator.pID>.NativeClassPtr, "_Eta");
				WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__Brightness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator.pID>.NativeClassPtr, "_Brightness");
				WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__Gamma = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator.pID>.NativeClassPtr, "_Gamma");
				WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__Clamp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator.pID>.NativeClassPtr, "_Clamp");
				WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__IdxStride = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator.pID>.NativeClassPtr, "_IdxStride");
				WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__DrawOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator.pID>.NativeClassPtr, "_DrawOffset");
				WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__BufNoiseRW = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator.pID>.NativeClassPtr, "_BufNoiseRW");
				WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__BufNoise = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator.pID>.NativeClassPtr, "_BufNoise");
				WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__BufRefractRW = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator.pID>.NativeClassPtr, "_BufRefractRW");
				WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__BufRefract = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator.pID>.NativeClassPtr, "_BufRefract");
				WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__LightDirection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator.pID>.NativeClassPtr, "_LightDirection");
				WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__Offset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator.pID>.NativeClassPtr, "_Offset");
				WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__OffsetColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator.pID>.NativeClassPtr, "_OffsetColor");
				WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__SSLinearTex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator.pID>.NativeClassPtr, "_SSLinearTex");
				WaterCausticsTexGenerator.pID.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator.pID>.NativeClassPtr, 100663414);
			}

			// Token: 0x06000109 RID: 265 RVA: 0x000021D0 File Offset: 0x000003D0
			public pID(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700006F RID: 111
			// (get) Token: 0x0600010A RID: 266 RVA: 0x00006CE4 File Offset: 0x00004EE4
			// (set) Token: 0x0600010B RID: 267 RVA: 0x00006D02 File Offset: 0x00004F02
			public unsafe static int _WaveCnt
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__WaveCnt, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__WaveCnt, (void*)(&value));
				}
			}

			// Token: 0x17000070 RID: 112
			// (get) Token: 0x0600010C RID: 268 RVA: 0x00006D14 File Offset: 0x00004F14
			// (set) Token: 0x0600010D RID: 269 RVA: 0x00006D32 File Offset: 0x00004F32
			public unsafe static int _WaveData
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__WaveData, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__WaveData, (void*)(&value));
				}
			}

			// Token: 0x17000071 RID: 113
			// (get) Token: 0x0600010E RID: 270 RVA: 0x00006D44 File Offset: 0x00004F44
			// (set) Token: 0x0600010F RID: 271 RVA: 0x00006D62 File Offset: 0x00004F62
			public unsafe static int _WaveUVShift
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__WaveUVShift, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__WaveUVShift, (void*)(&value));
				}
			}

			// Token: 0x17000072 RID: 114
			// (get) Token: 0x06000110 RID: 272 RVA: 0x00006D74 File Offset: 0x00004F74
			// (set) Token: 0x06000111 RID: 273 RVA: 0x00006D92 File Offset: 0x00004F92
			public unsafe static int _WaveNoiseDir
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__WaveNoiseDir, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__WaveNoiseDir, (void*)(&value));
				}
			}

			// Token: 0x17000073 RID: 115
			// (get) Token: 0x06000112 RID: 274 RVA: 0x00006DA4 File Offset: 0x00004FA4
			// (set) Token: 0x06000113 RID: 275 RVA: 0x00006DC2 File Offset: 0x00004FC2
			public unsafe static int _CalcResUI
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__CalcResUI, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__CalcResUI, (void*)(&value));
				}
			}

			// Token: 0x17000074 RID: 116
			// (get) Token: 0x06000114 RID: 276 RVA: 0x00006DD4 File Offset: 0x00004FD4
			// (set) Token: 0x06000115 RID: 277 RVA: 0x00006DF2 File Offset: 0x00004FF2
			public unsafe static int _CalcTexel
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__CalcTexel, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__CalcTexel, (void*)(&value));
				}
			}

			// Token: 0x17000075 RID: 117
			// (get) Token: 0x06000116 RID: 278 RVA: 0x00006E04 File Offset: 0x00005004
			// (set) Token: 0x06000117 RID: 279 RVA: 0x00006E22 File Offset: 0x00005022
			public unsafe static int _CalcTexelInv
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__CalcTexelInv, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__CalcTexelInv, (void*)(&value));
				}
			}

			// Token: 0x17000076 RID: 118
			// (get) Token: 0x06000118 RID: 280 RVA: 0x00006E34 File Offset: 0x00005034
			// (set) Token: 0x06000119 RID: 281 RVA: 0x00006E52 File Offset: 0x00005052
			public unsafe static int _LightDir
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__LightDir, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__LightDir, (void*)(&value));
				}
			}

			// Token: 0x17000077 RID: 119
			// (get) Token: 0x0600011A RID: 282 RVA: 0x00006E64 File Offset: 0x00005064
			// (set) Token: 0x0600011B RID: 283 RVA: 0x00006E82 File Offset: 0x00005082
			public unsafe static int _Eta
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__Eta, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__Eta, (void*)(&value));
				}
			}

			// Token: 0x17000078 RID: 120
			// (get) Token: 0x0600011C RID: 284 RVA: 0x00006E94 File Offset: 0x00005094
			// (set) Token: 0x0600011D RID: 285 RVA: 0x00006EB2 File Offset: 0x000050B2
			public unsafe static int _Brightness
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__Brightness, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__Brightness, (void*)(&value));
				}
			}

			// Token: 0x17000079 RID: 121
			// (get) Token: 0x0600011E RID: 286 RVA: 0x00006EC4 File Offset: 0x000050C4
			// (set) Token: 0x0600011F RID: 287 RVA: 0x00006EE2 File Offset: 0x000050E2
			public unsafe static int _Gamma
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__Gamma, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__Gamma, (void*)(&value));
				}
			}

			// Token: 0x1700007A RID: 122
			// (get) Token: 0x06000120 RID: 288 RVA: 0x00006EF4 File Offset: 0x000050F4
			// (set) Token: 0x06000121 RID: 289 RVA: 0x00006F12 File Offset: 0x00005112
			public unsafe static int _Clamp
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__Clamp, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__Clamp, (void*)(&value));
				}
			}

			// Token: 0x1700007B RID: 123
			// (get) Token: 0x06000122 RID: 290 RVA: 0x00006F24 File Offset: 0x00005124
			// (set) Token: 0x06000123 RID: 291 RVA: 0x00006F42 File Offset: 0x00005142
			public unsafe static int _IdxStride
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__IdxStride, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__IdxStride, (void*)(&value));
				}
			}

			// Token: 0x1700007C RID: 124
			// (get) Token: 0x06000124 RID: 292 RVA: 0x00006F54 File Offset: 0x00005154
			// (set) Token: 0x06000125 RID: 293 RVA: 0x00006F72 File Offset: 0x00005172
			public unsafe static int _DrawOffset
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__DrawOffset, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__DrawOffset, (void*)(&value));
				}
			}

			// Token: 0x1700007D RID: 125
			// (get) Token: 0x06000126 RID: 294 RVA: 0x00006F84 File Offset: 0x00005184
			// (set) Token: 0x06000127 RID: 295 RVA: 0x00006FA2 File Offset: 0x000051A2
			public unsafe static int _BufNoiseRW
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__BufNoiseRW, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__BufNoiseRW, (void*)(&value));
				}
			}

			// Token: 0x1700007E RID: 126
			// (get) Token: 0x06000128 RID: 296 RVA: 0x00006FB4 File Offset: 0x000051B4
			// (set) Token: 0x06000129 RID: 297 RVA: 0x00006FD2 File Offset: 0x000051D2
			public unsafe static int _BufNoise
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__BufNoise, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__BufNoise, (void*)(&value));
				}
			}

			// Token: 0x1700007F RID: 127
			// (get) Token: 0x0600012A RID: 298 RVA: 0x00006FE4 File Offset: 0x000051E4
			// (set) Token: 0x0600012B RID: 299 RVA: 0x00007002 File Offset: 0x00005202
			public unsafe static int _BufRefractRW
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__BufRefractRW, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__BufRefractRW, (void*)(&value));
				}
			}

			// Token: 0x17000080 RID: 128
			// (get) Token: 0x0600012C RID: 300 RVA: 0x00007014 File Offset: 0x00005214
			// (set) Token: 0x0600012D RID: 301 RVA: 0x00007032 File Offset: 0x00005232
			public unsafe static int _BufRefract
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__BufRefract, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__BufRefract, (void*)(&value));
				}
			}

			// Token: 0x17000081 RID: 129
			// (get) Token: 0x0600012E RID: 302 RVA: 0x00007044 File Offset: 0x00005244
			// (set) Token: 0x0600012F RID: 303 RVA: 0x00007062 File Offset: 0x00005262
			public unsafe static int _LightDirection
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__LightDirection, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__LightDirection, (void*)(&value));
				}
			}

			// Token: 0x17000082 RID: 130
			// (get) Token: 0x06000130 RID: 304 RVA: 0x00007074 File Offset: 0x00005274
			// (set) Token: 0x06000131 RID: 305 RVA: 0x00007092 File Offset: 0x00005292
			public unsafe static int _Offset
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__Offset, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__Offset, (void*)(&value));
				}
			}

			// Token: 0x17000083 RID: 131
			// (get) Token: 0x06000132 RID: 306 RVA: 0x000070A4 File Offset: 0x000052A4
			// (set) Token: 0x06000133 RID: 307 RVA: 0x000070C2 File Offset: 0x000052C2
			public unsafe static int _OffsetColor
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__OffsetColor, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__OffsetColor, (void*)(&value));
				}
			}

			// Token: 0x17000084 RID: 132
			// (get) Token: 0x06000134 RID: 308 RVA: 0x000070D4 File Offset: 0x000052D4
			// (set) Token: 0x06000135 RID: 309 RVA: 0x000070F2 File Offset: 0x000052F2
			public unsafe static int _SSLinearTex
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__SSLinearTex, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsTexGenerator.pID.NativeFieldInfoPtr__SSLinearTex, (void*)(&value));
				}
			}

			// Token: 0x040000BC RID: 188
			private static readonly IntPtr NativeFieldInfoPtr__WaveCnt;

			// Token: 0x040000BD RID: 189
			private static readonly IntPtr NativeFieldInfoPtr__WaveData;

			// Token: 0x040000BE RID: 190
			private static readonly IntPtr NativeFieldInfoPtr__WaveUVShift;

			// Token: 0x040000BF RID: 191
			private static readonly IntPtr NativeFieldInfoPtr__WaveNoiseDir;

			// Token: 0x040000C0 RID: 192
			private static readonly IntPtr NativeFieldInfoPtr__CalcResUI;

			// Token: 0x040000C1 RID: 193
			private static readonly IntPtr NativeFieldInfoPtr__CalcTexel;

			// Token: 0x040000C2 RID: 194
			private static readonly IntPtr NativeFieldInfoPtr__CalcTexelInv;

			// Token: 0x040000C3 RID: 195
			private static readonly IntPtr NativeFieldInfoPtr__LightDir;

			// Token: 0x040000C4 RID: 196
			private static readonly IntPtr NativeFieldInfoPtr__Eta;

			// Token: 0x040000C5 RID: 197
			private static readonly IntPtr NativeFieldInfoPtr__Brightness;

			// Token: 0x040000C6 RID: 198
			private static readonly IntPtr NativeFieldInfoPtr__Gamma;

			// Token: 0x040000C7 RID: 199
			private static readonly IntPtr NativeFieldInfoPtr__Clamp;

			// Token: 0x040000C8 RID: 200
			private static readonly IntPtr NativeFieldInfoPtr__IdxStride;

			// Token: 0x040000C9 RID: 201
			private static readonly IntPtr NativeFieldInfoPtr__DrawOffset;

			// Token: 0x040000CA RID: 202
			private static readonly IntPtr NativeFieldInfoPtr__BufNoiseRW;

			// Token: 0x040000CB RID: 203
			private static readonly IntPtr NativeFieldInfoPtr__BufNoise;

			// Token: 0x040000CC RID: 204
			private static readonly IntPtr NativeFieldInfoPtr__BufRefractRW;

			// Token: 0x040000CD RID: 205
			private static readonly IntPtr NativeFieldInfoPtr__BufRefract;

			// Token: 0x040000CE RID: 206
			private static readonly IntPtr NativeFieldInfoPtr__LightDirection;

			// Token: 0x040000CF RID: 207
			private static readonly IntPtr NativeFieldInfoPtr__Offset;

			// Token: 0x040000D0 RID: 208
			private static readonly IntPtr NativeFieldInfoPtr__OffsetColor;

			// Token: 0x040000D1 RID: 209
			private static readonly IntPtr NativeFieldInfoPtr__SSLinearTex;

			// Token: 0x040000D2 RID: 210
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000005 RID: 5
		public class kID : global::Il2CppSystem.Object
		{
			// Token: 0x06000136 RID: 310 RVA: 0x00007104 File Offset: 0x00005304
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172312, XrefRangeEnd = 1172325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void setKernelID(ComputeShader cs)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(cs);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.kID.NativeMethodInfoPtr_setKernelID_Internal_Static_Void_ComputeShader_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000137 RID: 311 RVA: 0x00007150 File Offset: 0x00005350
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe kID()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WaterCausticsTexGenerator.kID>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.kID.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000138 RID: 312 RVA: 0x0000719C File Offset: 0x0000539C
			// Note: this type is marked as 'beforefieldinit'.
			static kID()
			{
				Il2CppClassPointerStore<WaterCausticsTexGenerator.kID>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "kID");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WaterCausticsTexGenerator.kID>.NativeClassPtr);
				WaterCausticsTexGenerator.kID.NativeFieldInfoPtr_NoiseCS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator.kID>.NativeClassPtr, "NoiseCS");
				WaterCausticsTexGenerator.kID.NativeFieldInfoPtr_RefractCS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator.kID>.NativeClassPtr, "RefractCS");
				WaterCausticsTexGenerator.kID.NativeFieldInfoPtr_ColorCS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator.kID>.NativeClassPtr, "ColorCS");
				WaterCausticsTexGenerator.kID.NativeMethodInfoPtr_setKernelID_Internal_Static_Void_ComputeShader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator.kID>.NativeClassPtr, 100663416);
				WaterCausticsTexGenerator.kID.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator.kID>.NativeClassPtr, 100663417);
			}

			// Token: 0x06000139 RID: 313 RVA: 0x000021D0 File Offset: 0x000003D0
			public kID(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000085 RID: 133
			// (get) Token: 0x0600013A RID: 314 RVA: 0x0000722C File Offset: 0x0000542C
			// (set) Token: 0x0600013B RID: 315 RVA: 0x0000724A File Offset: 0x0000544A
			public unsafe static int NoiseCS
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsTexGenerator.kID.NativeFieldInfoPtr_NoiseCS, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsTexGenerator.kID.NativeFieldInfoPtr_NoiseCS, (void*)(&value));
				}
			}

			// Token: 0x17000086 RID: 134
			// (get) Token: 0x0600013C RID: 316 RVA: 0x0000725C File Offset: 0x0000545C
			// (set) Token: 0x0600013D RID: 317 RVA: 0x0000727A File Offset: 0x0000547A
			public unsafe static int RefractCS
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsTexGenerator.kID.NativeFieldInfoPtr_RefractCS, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsTexGenerator.kID.NativeFieldInfoPtr_RefractCS, (void*)(&value));
				}
			}

			// Token: 0x17000087 RID: 135
			// (get) Token: 0x0600013E RID: 318 RVA: 0x0000728C File Offset: 0x0000548C
			// (set) Token: 0x0600013F RID: 319 RVA: 0x000072AA File Offset: 0x000054AA
			public unsafe static int ColorCS
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsTexGenerator.kID.NativeFieldInfoPtr_ColorCS, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsTexGenerator.kID.NativeFieldInfoPtr_ColorCS, (void*)(&value));
				}
			}

			// Token: 0x040000D3 RID: 211
			private static readonly IntPtr NativeFieldInfoPtr_NoiseCS;

			// Token: 0x040000D4 RID: 212
			private static readonly IntPtr NativeFieldInfoPtr_RefractCS;

			// Token: 0x040000D5 RID: 213
			private static readonly IntPtr NativeFieldInfoPtr_ColorCS;

			// Token: 0x040000D6 RID: 214
			private static readonly IntPtr NativeMethodInfoPtr_setKernelID_Internal_Static_Void_ComputeShader_0;

			// Token: 0x040000D7 RID: 215
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000006 RID: 6
		[Serializable]
		public class Wave : global::Il2CppSystem.Object
		{
			// Token: 0x17000092 RID: 146
			// (get) Token: 0x06000140 RID: 320 RVA: 0x000072BC File Offset: 0x000054BC
			// (set) Token: 0x06000141 RID: 321 RVA: 0x0000730C File Offset: 0x0000550C
			public unsafe bool active
			{
				[CallerCount(8)]
				[CachedScanResults(RefRangeStart = 52551, RefRangeEnd = 52559, XrefRangeStart = 52551, XrefRangeEnd = 52559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.Wave.NativeMethodInfoPtr_get_active_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.Wave.NativeMethodInfoPtr_set_active_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000093 RID: 147
			// (get) Token: 0x06000142 RID: 322 RVA: 0x00007360 File Offset: 0x00005560
			// (set) Token: 0x06000143 RID: 323 RVA: 0x000073B0 File Offset: 0x000055B0
			public unsafe float density
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.Wave.NativeMethodInfoPtr_get_density_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.Wave.NativeMethodInfoPtr_set_density_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000094 RID: 148
			// (get) Token: 0x06000144 RID: 324 RVA: 0x00007404 File Offset: 0x00005604
			// (set) Token: 0x06000145 RID: 325 RVA: 0x00007454 File Offset: 0x00005654
			public unsafe float height
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.Wave.NativeMethodInfoPtr_get_height_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.Wave.NativeMethodInfoPtr_set_height_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000095 RID: 149
			// (get) Token: 0x06000146 RID: 326 RVA: 0x000074A8 File Offset: 0x000056A8
			// (set) Token: 0x06000147 RID: 327 RVA: 0x000074F8 File Offset: 0x000056F8
			public unsafe float fluctuation
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.Wave.NativeMethodInfoPtr_get_fluctuation_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.Wave.NativeMethodInfoPtr_set_fluctuation_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000096 RID: 150
			// (get) Token: 0x06000148 RID: 328 RVA: 0x0000754C File Offset: 0x0000574C
			// (set) Token: 0x06000149 RID: 329 RVA: 0x0000759C File Offset: 0x0000579C
			public unsafe float flow
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.Wave.NativeMethodInfoPtr_get_flow_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.Wave.NativeMethodInfoPtr_set_flow_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000097 RID: 151
			// (get) Token: 0x0600014A RID: 330 RVA: 0x000075F0 File Offset: 0x000057F0
			// (set) Token: 0x0600014B RID: 331 RVA: 0x00007640 File Offset: 0x00005840
			public unsafe float direction
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.Wave.NativeMethodInfoPtr_get_direction_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172325, XrefRangeEnd = 1172330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.Wave.NativeMethodInfoPtr_set_direction_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x0600014C RID: 332 RVA: 0x00007694 File Offset: 0x00005894
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172330, XrefRangeEnd = 1172331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Wave(float density, float height, float fluct, float flow, float dir)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WaterCausticsTexGenerator.Wave>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref density;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fluct;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flow;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dir;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.Wave.NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600014D RID: 333 RVA: 0x00007740 File Offset: 0x00005940
			[CallerCount(0)]
			public unsafe Vector3 getData(float adjustDensity, float adjustHeight, int idx)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref adjustDensity;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref adjustHeight;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref idx;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.Wave.NativeMethodInfoPtr_getData_Internal_Vector3_Single_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600014E RID: 334 RVA: 0x000077C8 File Offset: 0x000059C8
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1172353, RefRangeEnd = 1172354, XrefRangeStart = 1172331, XrefRangeEnd = 1172353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void renewFlowData(float scale)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref scale;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsTexGenerator.Wave.NativeMethodInfoPtr_renewFlowData_Internal_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600014F RID: 335 RVA: 0x0000781C File Offset: 0x00005A1C
			// Note: this type is marked as 'beforefieldinit'.
			static Wave()
			{
				Il2CppClassPointerStore<WaterCausticsTexGenerator.Wave>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "Wave");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WaterCausticsTexGenerator.Wave>.NativeClassPtr);
				WaterCausticsTexGenerator.Wave.NativeFieldInfoPtr_m_active = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator.Wave>.NativeClassPtr, "m_active");
				WaterCausticsTexGenerator.Wave.NativeFieldInfoPtr_m_density = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator.Wave>.NativeClassPtr, "m_density");
				WaterCausticsTexGenerator.Wave.NativeFieldInfoPtr_m_height = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator.Wave>.NativeClassPtr, "m_height");
				WaterCausticsTexGenerator.Wave.NativeFieldInfoPtr_m_fluctuation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator.Wave>.NativeClassPtr, "m_fluctuation");
				WaterCausticsTexGenerator.Wave.NativeFieldInfoPtr_m_flow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator.Wave>.NativeClassPtr, "m_flow");
				WaterCausticsTexGenerator.Wave.NativeFieldInfoPtr_m_direction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator.Wave>.NativeClassPtr, "m_direction");
				WaterCausticsTexGenerator.Wave.NativeFieldInfoPtr_Pause = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator.Wave>.NativeClassPtr, "Pause");
				WaterCausticsTexGenerator.Wave.NativeFieldInfoPtr_m_flowU = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator.Wave>.NativeClassPtr, "m_flowU");
				WaterCausticsTexGenerator.Wave.NativeFieldInfoPtr_m_flowV = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator.Wave>.NativeClassPtr, "m_flowV");
				WaterCausticsTexGenerator.Wave.NativeFieldInfoPtr_pos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator.Wave>.NativeClassPtr, "pos");
				WaterCausticsTexGenerator.Wave.NativeMethodInfoPtr_get_active_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator.Wave>.NativeClassPtr, 100663418);
				WaterCausticsTexGenerator.Wave.NativeMethodInfoPtr_set_active_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator.Wave>.NativeClassPtr, 100663419);
				WaterCausticsTexGenerator.Wave.NativeMethodInfoPtr_get_density_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator.Wave>.NativeClassPtr, 100663420);
				WaterCausticsTexGenerator.Wave.NativeMethodInfoPtr_set_density_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator.Wave>.NativeClassPtr, 100663421);
				WaterCausticsTexGenerator.Wave.NativeMethodInfoPtr_get_height_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator.Wave>.NativeClassPtr, 100663422);
				WaterCausticsTexGenerator.Wave.NativeMethodInfoPtr_set_height_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator.Wave>.NativeClassPtr, 100663423);
				WaterCausticsTexGenerator.Wave.NativeMethodInfoPtr_get_fluctuation_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator.Wave>.NativeClassPtr, 100663424);
				WaterCausticsTexGenerator.Wave.NativeMethodInfoPtr_set_fluctuation_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator.Wave>.NativeClassPtr, 100663425);
				WaterCausticsTexGenerator.Wave.NativeMethodInfoPtr_get_flow_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator.Wave>.NativeClassPtr, 100663426);
				WaterCausticsTexGenerator.Wave.NativeMethodInfoPtr_set_flow_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator.Wave>.NativeClassPtr, 100663427);
				WaterCausticsTexGenerator.Wave.NativeMethodInfoPtr_get_direction_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator.Wave>.NativeClassPtr, 100663428);
				WaterCausticsTexGenerator.Wave.NativeMethodInfoPtr_set_direction_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator.Wave>.NativeClassPtr, 100663429);
				WaterCausticsTexGenerator.Wave.NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator.Wave>.NativeClassPtr, 100663430);
				WaterCausticsTexGenerator.Wave.NativeMethodInfoPtr_getData_Internal_Vector3_Single_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator.Wave>.NativeClassPtr, 100663431);
				WaterCausticsTexGenerator.Wave.NativeMethodInfoPtr_renewFlowData_Internal_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsTexGenerator.Wave>.NativeClassPtr, 100663432);
			}

			// Token: 0x06000150 RID: 336 RVA: 0x000021D0 File Offset: 0x000003D0
			public Wave(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000088 RID: 136
			// (get) Token: 0x06000151 RID: 337 RVA: 0x00007A3C File Offset: 0x00005C3C
			// (set) Token: 0x06000152 RID: 338 RVA: 0x00007A64 File Offset: 0x00005C64
			public unsafe bool m_active
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.Wave.NativeFieldInfoPtr_m_active);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.Wave.NativeFieldInfoPtr_m_active)) = value;
				}
			}

			// Token: 0x17000089 RID: 137
			// (get) Token: 0x06000153 RID: 339 RVA: 0x00007A88 File Offset: 0x00005C88
			// (set) Token: 0x06000154 RID: 340 RVA: 0x00007AB0 File Offset: 0x00005CB0
			public unsafe float m_density
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.Wave.NativeFieldInfoPtr_m_density);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.Wave.NativeFieldInfoPtr_m_density)) = value;
				}
			}

			// Token: 0x1700008A RID: 138
			// (get) Token: 0x06000155 RID: 341 RVA: 0x00007AD4 File Offset: 0x00005CD4
			// (set) Token: 0x06000156 RID: 342 RVA: 0x00007AFC File Offset: 0x00005CFC
			public unsafe float m_height
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.Wave.NativeFieldInfoPtr_m_height);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.Wave.NativeFieldInfoPtr_m_height)) = value;
				}
			}

			// Token: 0x1700008B RID: 139
			// (get) Token: 0x06000157 RID: 343 RVA: 0x00007B20 File Offset: 0x00005D20
			// (set) Token: 0x06000158 RID: 344 RVA: 0x00007B48 File Offset: 0x00005D48
			public unsafe float m_fluctuation
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.Wave.NativeFieldInfoPtr_m_fluctuation);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.Wave.NativeFieldInfoPtr_m_fluctuation)) = value;
				}
			}

			// Token: 0x1700008C RID: 140
			// (get) Token: 0x06000159 RID: 345 RVA: 0x00007B6C File Offset: 0x00005D6C
			// (set) Token: 0x0600015A RID: 346 RVA: 0x00007B94 File Offset: 0x00005D94
			public unsafe float m_flow
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.Wave.NativeFieldInfoPtr_m_flow);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.Wave.NativeFieldInfoPtr_m_flow)) = value;
				}
			}

			// Token: 0x1700008D RID: 141
			// (get) Token: 0x0600015B RID: 347 RVA: 0x00007BB8 File Offset: 0x00005DB8
			// (set) Token: 0x0600015C RID: 348 RVA: 0x00007BE0 File Offset: 0x00005DE0
			public unsafe float m_direction
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.Wave.NativeFieldInfoPtr_m_direction);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.Wave.NativeFieldInfoPtr_m_direction)) = value;
				}
			}

			// Token: 0x1700008E RID: 142
			// (get) Token: 0x0600015D RID: 349 RVA: 0x00007C04 File Offset: 0x00005E04
			// (set) Token: 0x0600015E RID: 350 RVA: 0x00007C2C File Offset: 0x00005E2C
			public unsafe bool Pause
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.Wave.NativeFieldInfoPtr_Pause);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.Wave.NativeFieldInfoPtr_Pause)) = value;
				}
			}

			// Token: 0x1700008F RID: 143
			// (get) Token: 0x0600015F RID: 351 RVA: 0x00007C50 File Offset: 0x00005E50
			// (set) Token: 0x06000160 RID: 352 RVA: 0x00007C78 File Offset: 0x00005E78
			public unsafe float m_flowU
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.Wave.NativeFieldInfoPtr_m_flowU);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.Wave.NativeFieldInfoPtr_m_flowU)) = value;
				}
			}

			// Token: 0x17000090 RID: 144
			// (get) Token: 0x06000161 RID: 353 RVA: 0x00007C9C File Offset: 0x00005E9C
			// (set) Token: 0x06000162 RID: 354 RVA: 0x00007CC4 File Offset: 0x00005EC4
			public unsafe float m_flowV
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.Wave.NativeFieldInfoPtr_m_flowV);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.Wave.NativeFieldInfoPtr_m_flowV)) = value;
				}
			}

			// Token: 0x17000091 RID: 145
			// (get) Token: 0x06000163 RID: 355 RVA: 0x00007CE8 File Offset: 0x00005EE8
			// (set) Token: 0x06000164 RID: 356 RVA: 0x00007D10 File Offset: 0x00005F10
			public unsafe Vector3 pos
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.Wave.NativeFieldInfoPtr_pos);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.Wave.NativeFieldInfoPtr_pos)) = value;
				}
			}

			// Token: 0x040000D8 RID: 216
			private static readonly IntPtr NativeFieldInfoPtr_m_active;

			// Token: 0x040000D9 RID: 217
			private static readonly IntPtr NativeFieldInfoPtr_m_density;

			// Token: 0x040000DA RID: 218
			private static readonly IntPtr NativeFieldInfoPtr_m_height;

			// Token: 0x040000DB RID: 219
			private static readonly IntPtr NativeFieldInfoPtr_m_fluctuation;

			// Token: 0x040000DC RID: 220
			private static readonly IntPtr NativeFieldInfoPtr_m_flow;

			// Token: 0x040000DD RID: 221
			private static readonly IntPtr NativeFieldInfoPtr_m_direction;

			// Token: 0x040000DE RID: 222
			private static readonly IntPtr NativeFieldInfoPtr_Pause;

			// Token: 0x040000DF RID: 223
			private static readonly IntPtr NativeFieldInfoPtr_m_flowU;

			// Token: 0x040000E0 RID: 224
			private static readonly IntPtr NativeFieldInfoPtr_m_flowV;

			// Token: 0x040000E1 RID: 225
			private static readonly IntPtr NativeFieldInfoPtr_pos;

			// Token: 0x040000E2 RID: 226
			private static readonly IntPtr NativeMethodInfoPtr_get_active_Public_get_Boolean_0;

			// Token: 0x040000E3 RID: 227
			private static readonly IntPtr NativeMethodInfoPtr_set_active_Public_set_Void_Boolean_0;

			// Token: 0x040000E4 RID: 228
			private static readonly IntPtr NativeMethodInfoPtr_get_density_Public_get_Single_0;

			// Token: 0x040000E5 RID: 229
			private static readonly IntPtr NativeMethodInfoPtr_set_density_Public_set_Void_Single_0;

			// Token: 0x040000E6 RID: 230
			private static readonly IntPtr NativeMethodInfoPtr_get_height_Public_get_Single_0;

			// Token: 0x040000E7 RID: 231
			private static readonly IntPtr NativeMethodInfoPtr_set_height_Public_set_Void_Single_0;

			// Token: 0x040000E8 RID: 232
			private static readonly IntPtr NativeMethodInfoPtr_get_fluctuation_Public_get_Single_0;

			// Token: 0x040000E9 RID: 233
			private static readonly IntPtr NativeMethodInfoPtr_set_fluctuation_Public_set_Void_Single_0;

			// Token: 0x040000EA RID: 234
			private static readonly IntPtr NativeMethodInfoPtr_get_flow_Public_get_Single_0;

			// Token: 0x040000EB RID: 235
			private static readonly IntPtr NativeMethodInfoPtr_set_flow_Public_set_Void_Single_0;

			// Token: 0x040000EC RID: 236
			private static readonly IntPtr NativeMethodInfoPtr_get_direction_Public_get_Single_0;

			// Token: 0x040000ED RID: 237
			private static readonly IntPtr NativeMethodInfoPtr_set_direction_Public_set_Void_Single_0;

			// Token: 0x040000EE RID: 238
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_Single_Single_0;

			// Token: 0x040000EF RID: 239
			private static readonly IntPtr NativeMethodInfoPtr_getData_Internal_Vector3_Single_Single_Int32_0;

			// Token: 0x040000F0 RID: 240
			private static readonly IntPtr NativeMethodInfoPtr_renewFlowData_Internal_Void_Single_0;
		}

		// Token: 0x02000007 RID: 7
		[ObfuscatedName("MH.WaterCausticsModules.WaterCausticsTexGenerator/<>c__DisplayClass211_0")]
		public sealed class ValueTypeCompilerGeneratedNPrivateSealedMamaUnique : ValueType
		{
			// Token: 0x06000165 RID: 357 RVA: 0x00007D31 File Offset: 0x00005F31
			// Note: this type is marked as 'beforefieldinit'.
			static ValueTypeCompilerGeneratedNPrivateSealedMamaUnique()
			{
				Il2CppClassPointerStore<WaterCausticsTexGenerator.ValueTypeCompilerGeneratedNPrivateSealedMamaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr, "<>c__DisplayClass211_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WaterCausticsTexGenerator.ValueTypeCompilerGeneratedNPrivateSealedMamaUnique>.NativeClassPtr);
				WaterCausticsTexGenerator.ValueTypeCompilerGeneratedNPrivateSealedMamaUnique.NativeFieldInfoPtr_mat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsTexGenerator.ValueTypeCompilerGeneratedNPrivateSealedMamaUnique>.NativeClassPtr, "mat");
			}

			// Token: 0x06000166 RID: 358 RVA: 0x00007D65 File Offset: 0x00005F65
			public ValueTypeCompilerGeneratedNPrivateSealedMamaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000167 RID: 359 RVA: 0x00007D6E File Offset: 0x00005F6E
			public ValueTypeCompilerGeneratedNPrivateSealedMamaUnique()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WaterCausticsTexGenerator.ValueTypeCompilerGeneratedNPrivateSealedMamaUnique>.NativeClassPtr))
			{
			}

			// Token: 0x17000098 RID: 152
			// (get) Token: 0x06000168 RID: 360 RVA: 0x00007D80 File Offset: 0x00005F80
			// (set) Token: 0x06000169 RID: 361 RVA: 0x00007DB4 File Offset: 0x00005FB4
			public unsafe Material mat
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.ValueTypeCompilerGeneratedNPrivateSealedMamaUnique.NativeFieldInfoPtr_mat);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsTexGenerator.ValueTypeCompilerGeneratedNPrivateSealedMamaUnique.NativeFieldInfoPtr_mat), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040000F1 RID: 241
			private static readonly IntPtr NativeFieldInfoPtr_mat;
		}

		// Token: 0x02000008 RID: 8
		private sealed class MethodInfoStoreGeneric_destroy_Private_Void_byref_T_0<T>
		{
			// Token: 0x040000F2 RID: 242
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(WaterCausticsTexGenerator.NativeMethodInfoPtr_destroy_Private_Void_byref_T_0, Il2CppClassPointerStore<WaterCausticsTexGenerator>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
