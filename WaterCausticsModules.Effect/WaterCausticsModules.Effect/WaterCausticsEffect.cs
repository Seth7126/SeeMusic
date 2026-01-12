using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using MH.WaterCausticsModules.Effect;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MH.WaterCausticsModules
{
	// Token: 0x02000004 RID: 4
	public class WaterCausticsEffect : MonoBehaviour
	{
		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002870 File Offset: 0x00000A70
		public unsafe RenderPassEvent eventAdjusted
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_eventAdjusted_Private_get_RenderPassEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600001B RID: 27 RVA: 0x000028C0 File Offset: 0x00000AC0
		public unsafe bool existOpaqueTex
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1162626, RefRangeEnd = 1162630, XrefRangeStart = 1162621, XrefRangeEnd = 1162626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_existOpaqueTex_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002910 File Offset: 0x00000B10
		public unsafe bool useBlendMultiply
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_useBlendMultiply_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600001D RID: 29 RVA: 0x00002960 File Offset: 0x00000B60
		public unsafe float multiplyByTex
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162630, XrefRangeEnd = 1162631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_multiplyByTex_Private_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x0600001E RID: 30 RVA: 0x000029B0 File Offset: 0x00000BB0
		public unsafe float multiplyRaw
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_multiplyRaw_Private_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002A00 File Offset: 0x00000C00
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1162636, RefRangeEnd = 1162638, XrefRangeStart = 1162631, XrefRangeEnd = 1162636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2 calcColorShiftVec()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_calcColorShiftVec_Private_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00002A50 File Offset: 0x00000C50
		public unsafe float finalMainLit
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_finalMainLit_Private_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000021 RID: 33 RVA: 0x00002AA0 File Offset: 0x00000CA0
		public unsafe float finalAddLit
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_finalAddLit_Private_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00002AF0 File Offset: 0x00000CF0
		public unsafe bool isIntensityZero
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1162639, RefRangeEnd = 1162640, XrefRangeStart = 1162638, XrefRangeEnd = 1162639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_isIntensityZero_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000023 RID: 35 RVA: 0x00002B40 File Offset: 0x00000D40
		public unsafe bool useClipOutside
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_useClipOutside_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002B90 File Offset: 0x00000D90
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1162640, RefRangeEnd = 1162650, XrefRangeStart = 1162640, XrefRangeEnd = 1162640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void setValAndNeedSetMat<T>(ref T prop, T val)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(prop);
				ptr2 = &intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(T).IsValueType)
			{
				T t = val;
				intPtr2 = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref val;
			}
			ptr3 = intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.MethodInfoStoreGeneric_setValAndNeedSetMat_Private_Void_byref_T_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			prop = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr5, false, false));
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000025 RID: 37 RVA: 0x00002C64 File Offset: 0x00000E64
		// (set) Token: 0x06000026 RID: 38 RVA: 0x00002CB4 File Offset: 0x00000EB4
		public unsafe Method method
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_method_Public_get_Method_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162650, XrefRangeEnd = 1162653, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_method_Public_set_Void_Method_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000027 RID: 39 RVA: 0x00002D08 File Offset: 0x00000F08
		// (set) Token: 0x06000028 RID: 40 RVA: 0x00002D58 File Offset: 0x00000F58
		public unsafe NormalSrc normalSrc
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_normalSrc_Public_get_NormalSrc_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162653, XrefRangeEnd = 1162656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_normalSrc_Public_set_Void_NormalSrc_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000029 RID: 41 RVA: 0x00002DAC File Offset: 0x00000FAC
		// (set) Token: 0x0600002A RID: 42 RVA: 0x00002DFC File Offset: 0x00000FFC
		public unsafe bool debugInfo
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_debugInfo_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162656, XrefRangeEnd = 1162659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_debugInfo_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x0600002B RID: 43 RVA: 0x00002E50 File Offset: 0x00001050
		// (set) Token: 0x0600002C RID: 44 RVA: 0x00002EA0 File Offset: 0x000010A0
		public unsafe DebugMode debugMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_debugMode_Public_get_DebugMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162659, XrefRangeEnd = 1162662, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_debugMode_Public_set_Void_DebugMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600002D RID: 45 RVA: 0x00002EF4 File Offset: 0x000010F4
		// (set) Token: 0x0600002E RID: 46 RVA: 0x00002F44 File Offset: 0x00001144
		public unsafe uint renderingLayerMask
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 124166, RefRangeEnd = 124167, XrefRangeStart = 124166, XrefRangeEnd = 124167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_renderingLayerMask_Public_get_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162662, XrefRangeEnd = 1162665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_renderingLayerMask_Public_set_Void_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600002F RID: 47 RVA: 0x00002F98 File Offset: 0x00001198
		// (set) Token: 0x06000030 RID: 48 RVA: 0x00002FE8 File Offset: 0x000011E8
		public unsafe LayerMask layerMask
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 54349, RefRangeEnd = 54350, XrefRangeStart = 54349, XrefRangeEnd = 54350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_layerMask_Public_get_LayerMask_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_layerMask_Public_set_Void_LayerMask_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000031 RID: 49 RVA: 0x0000303C File Offset: 0x0000123C
		// (set) Token: 0x06000032 RID: 50 RVA: 0x0000308C File Offset: 0x0000128C
		public unsafe bool clipOutside
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_clipOutside_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162665, XrefRangeEnd = 1162668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_clipOutside_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000033 RID: 51 RVA: 0x000030E0 File Offset: 0x000012E0
		// (set) Token: 0x06000034 RID: 52 RVA: 0x00003138 File Offset: 0x00001338
		public unsafe Texture texture
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_texture_Public_get_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162668, XrefRangeEnd = 1162671, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_texture_Public_set_Void_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000035 RID: 53 RVA: 0x00003194 File Offset: 0x00001394
		// (set) Token: 0x06000036 RID: 54 RVA: 0x000031E4 File Offset: 0x000013E4
		public unsafe TexChannel textureChannel
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 72264, RefRangeEnd = 72267, XrefRangeStart = 72264, XrefRangeEnd = 72267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_textureChannel_Public_get_TexChannel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162671, XrefRangeEnd = 1162674, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_textureChannel_Public_set_Void_TexChannel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000037 RID: 55 RVA: 0x00003238 File Offset: 0x00001438
		// (set) Token: 0x06000038 RID: 56 RVA: 0x00003288 File Offset: 0x00001488
		public unsafe float textureRotation
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_textureRotation_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162674, XrefRangeEnd = 1162679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_textureRotation_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000039 RID: 57 RVA: 0x000032DC File Offset: 0x000014DC
		// (set) Token: 0x0600003A RID: 58 RVA: 0x0000332C File Offset: 0x0000152C
		public unsafe bool useRandomTiling
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_useRandomTiling_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162679, XrefRangeEnd = 1162682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_useRandomTiling_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600003B RID: 59 RVA: 0x00003380 File Offset: 0x00001580
		// (set) Token: 0x0600003C RID: 60 RVA: 0x000033D0 File Offset: 0x000015D0
		public unsafe int tilingSeed
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_tilingSeed_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162682, XrefRangeEnd = 1162685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_tilingSeed_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x0600003D RID: 61 RVA: 0x00003424 File Offset: 0x00001624
		// (set) Token: 0x0600003E RID: 62 RVA: 0x00003474 File Offset: 0x00001674
		public unsafe float tilingRotation
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_tilingRotation_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162685, XrefRangeEnd = 1162689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_tilingRotation_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600003F RID: 63 RVA: 0x000034C8 File Offset: 0x000016C8
		// (set) Token: 0x06000040 RID: 64 RVA: 0x00003518 File Offset: 0x00001718
		public unsafe float tilingHardness
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_tilingHardness_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162689, XrefRangeEnd = 1162692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_tilingHardness_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000041 RID: 65 RVA: 0x0000356C File Offset: 0x0000176C
		// (set) Token: 0x06000042 RID: 66 RVA: 0x000035BC File Offset: 0x000017BC
		public unsafe float intensity
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_intensity_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162692, XrefRangeEnd = 1162695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_intensity_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000043 RID: 67 RVA: 0x00003610 File Offset: 0x00001810
		// (set) Token: 0x06000044 RID: 68 RVA: 0x00003660 File Offset: 0x00001860
		public unsafe float mainLightIntensity
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_mainLightIntensity_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162695, XrefRangeEnd = 1162698, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_mainLightIntensity_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000045 RID: 69 RVA: 0x000036B4 File Offset: 0x000018B4
		// (set) Token: 0x06000046 RID: 70 RVA: 0x00003704 File Offset: 0x00001904
		public unsafe float additionalLightsIntensity
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_additionalLightsIntensity_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162698, XrefRangeEnd = 1162701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_additionalLightsIntensity_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000047 RID: 71 RVA: 0x00003758 File Offset: 0x00001958
		// (set) Token: 0x06000048 RID: 72 RVA: 0x000037A8 File Offset: 0x000019A8
		public unsafe float scale
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_scale_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162701, XrefRangeEnd = 1162704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_scale_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000049 RID: 73 RVA: 0x000037FC File Offset: 0x000019FC
		// (set) Token: 0x0600004A RID: 74 RVA: 0x0000384C File Offset: 0x00001A4C
		public unsafe float colorShift
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_colorShift_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162704, XrefRangeEnd = 1162707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_colorShift_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x0600004B RID: 75 RVA: 0x000038A0 File Offset: 0x00001AA0
		// (set) Token: 0x0600004C RID: 76 RVA: 0x000038F0 File Offset: 0x00001AF0
		public unsafe float colorShiftDirection
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_colorShiftDirection_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162707, XrefRangeEnd = 1162715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_colorShiftDirection_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x0600004D RID: 77 RVA: 0x00003944 File Offset: 0x00001B44
		// (set) Token: 0x0600004E RID: 78 RVA: 0x00003994 File Offset: 0x00001B94
		public unsafe float surfaceY
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_surfaceY_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162715, XrefRangeEnd = 1162718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_surfaceY_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x0600004F RID: 79 RVA: 0x000039E8 File Offset: 0x00001BE8
		// (set) Token: 0x06000050 RID: 80 RVA: 0x00003A38 File Offset: 0x00001C38
		public unsafe float surfaceFadeStart
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_surfaceFadeStart_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162718, XrefRangeEnd = 1162721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_surfaceFadeStart_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000051 RID: 81 RVA: 0x00003A8C File Offset: 0x00001C8C
		// (set) Token: 0x06000052 RID: 82 RVA: 0x00003ADC File Offset: 0x00001CDC
		public unsafe float surfaceFadeEnd
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_surfaceFadeEnd_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162721, XrefRangeEnd = 1162724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_surfaceFadeEnd_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00003B30 File Offset: 0x00001D30
		// (set) Token: 0x06000054 RID: 84 RVA: 0x00003B80 File Offset: 0x00001D80
		public unsafe bool useDepthFade
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_useDepthFade_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162724, XrefRangeEnd = 1162727, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_useDepthFade_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000055 RID: 85 RVA: 0x00003BD4 File Offset: 0x00001DD4
		// (set) Token: 0x06000056 RID: 86 RVA: 0x00003C24 File Offset: 0x00001E24
		public unsafe float depthAttenStart
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_depthAttenStart_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162727, XrefRangeEnd = 1162730, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_depthAttenStart_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000057 RID: 87 RVA: 0x00003C78 File Offset: 0x00001E78
		// (set) Token: 0x06000058 RID: 88 RVA: 0x00003CC8 File Offset: 0x00001EC8
		public unsafe float depthAttenEnd
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_depthAttenEnd_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162730, XrefRangeEnd = 1162733, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_depthAttenEnd_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000059 RID: 89 RVA: 0x00003D1C File Offset: 0x00001F1C
		// (set) Token: 0x0600005A RID: 90 RVA: 0x00003D6C File Offset: 0x00001F6C
		public unsafe bool useDistanceAtten
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_useDistanceAtten_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162733, XrefRangeEnd = 1162736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_useDistanceAtten_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x0600005B RID: 91 RVA: 0x00003DC0 File Offset: 0x00001FC0
		// (set) Token: 0x0600005C RID: 92 RVA: 0x00003E10 File Offset: 0x00002010
		public unsafe float distanceAttenStart
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_distanceAttenStart_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162736, XrefRangeEnd = 1162739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_distanceAttenStart_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x0600005D RID: 93 RVA: 0x00003E64 File Offset: 0x00002064
		// (set) Token: 0x0600005E RID: 94 RVA: 0x00003EB4 File Offset: 0x000020B4
		public unsafe float distanceAttenEnd
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_distanceAttenEnd_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162739, XrefRangeEnd = 1162742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_distanceAttenEnd_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x0600005F RID: 95 RVA: 0x00003F08 File Offset: 0x00002108
		// (set) Token: 0x06000060 RID: 96 RVA: 0x00003F58 File Offset: 0x00002158
		public unsafe float lightSaturation
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_lightSaturation_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162742, XrefRangeEnd = 1162745, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_lightSaturation_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000061 RID: 97 RVA: 0x00003FAC File Offset: 0x000021AC
		// (set) Token: 0x06000062 RID: 98 RVA: 0x00003FFC File Offset: 0x000021FC
		public unsafe bool receiveShadows
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_receiveShadows_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162745, XrefRangeEnd = 1162748, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_receiveShadows_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000063 RID: 99 RVA: 0x00004050 File Offset: 0x00002250
		// (set) Token: 0x06000064 RID: 100 RVA: 0x000040A0 File Offset: 0x000022A0
		public unsafe float shadowIntensity
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_shadowIntensity_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162748, XrefRangeEnd = 1162751, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_shadowIntensity_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000065 RID: 101 RVA: 0x000040F4 File Offset: 0x000022F4
		// (set) Token: 0x06000066 RID: 102 RVA: 0x00004144 File Offset: 0x00002344
		public unsafe bool useMainLight
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_useMainLight_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162751, XrefRangeEnd = 1162754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_useMainLight_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000067 RID: 103 RVA: 0x00004198 File Offset: 0x00002398
		// (set) Token: 0x06000068 RID: 104 RVA: 0x000041E8 File Offset: 0x000023E8
		public unsafe bool useAdditionalLights
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_useAdditionalLights_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162754, XrefRangeEnd = 1162757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_useAdditionalLights_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000069 RID: 105 RVA: 0x0000423C File Offset: 0x0000243C
		// (set) Token: 0x0600006A RID: 106 RVA: 0x0000428C File Offset: 0x0000248C
		public unsafe float multiplyWithBaseColor
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_multiplyWithBaseColor_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162757, XrefRangeEnd = 1162761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_multiplyWithBaseColor_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600006B RID: 107 RVA: 0x000042E0 File Offset: 0x000024E0
		// (set) Token: 0x0600006C RID: 108 RVA: 0x00004330 File Offset: 0x00002530
		public unsafe float normalAttenRate
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_normalAttenRate_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162761, XrefRangeEnd = 1162764, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_normalAttenRate_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x0600006D RID: 109 RVA: 0x00004384 File Offset: 0x00002584
		// (set) Token: 0x0600006E RID: 110 RVA: 0x000043D4 File Offset: 0x000025D4
		public unsafe float normalAtten
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_normalAtten_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162764, XrefRangeEnd = 1162768, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_normalAtten_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x0600006F RID: 111 RVA: 0x00004428 File Offset: 0x00002628
		// (set) Token: 0x06000070 RID: 112 RVA: 0x00004478 File Offset: 0x00002678
		public unsafe float TransparentBack
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_TransparentBack_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162768, XrefRangeEnd = 1162772, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_TransparentBack_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000071 RID: 113 RVA: 0x000044CC File Offset: 0x000026CC
		// (set) Token: 0x06000072 RID: 114 RVA: 0x0000451C File Offset: 0x0000271C
		public unsafe float backsideShadow
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_backsideShadow_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162772, XrefRangeEnd = 1162776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_backsideShadow_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00004570 File Offset: 0x00002770
		// (set) Token: 0x06000074 RID: 116 RVA: 0x000045C0 File Offset: 0x000027C0
		public unsafe int stencilRef
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_stencilRef_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162776, XrefRangeEnd = 1162780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_stencilRef_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000075 RID: 117 RVA: 0x00004614 File Offset: 0x00002814
		// (set) Token: 0x06000076 RID: 118 RVA: 0x00004664 File Offset: 0x00002864
		public unsafe int stencilReadMask
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_stencilReadMask_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162780, XrefRangeEnd = 1162784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_stencilReadMask_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000077 RID: 119 RVA: 0x000046B8 File Offset: 0x000028B8
		// (set) Token: 0x06000078 RID: 120 RVA: 0x00004708 File Offset: 0x00002908
		public unsafe int stencilWriteMask
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_stencilWriteMask_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162784, XrefRangeEnd = 1162788, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_stencilWriteMask_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000079 RID: 121 RVA: 0x0000475C File Offset: 0x0000295C
		// (set) Token: 0x0600007A RID: 122 RVA: 0x000047AC File Offset: 0x000029AC
		public unsafe CompareFunction stencilComp
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_stencilComp_Public_get_CompareFunction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162788, XrefRangeEnd = 1162791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_stencilComp_Public_set_Void_CompareFunction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x0600007B RID: 123 RVA: 0x00004800 File Offset: 0x00002A00
		// (set) Token: 0x0600007C RID: 124 RVA: 0x00004850 File Offset: 0x00002A50
		public unsafe StencilOp stencilPass
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_stencilPass_Public_get_StencilOp_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162791, XrefRangeEnd = 1162794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_stencilPass_Public_set_Void_StencilOp_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x0600007D RID: 125 RVA: 0x000048A4 File Offset: 0x00002AA4
		// (set) Token: 0x0600007E RID: 126 RVA: 0x000048F4 File Offset: 0x00002AF4
		public unsafe StencilOp stencilFail
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_stencilFail_Public_get_StencilOp_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162794, XrefRangeEnd = 1162797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_stencilFail_Public_set_Void_StencilOp_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x0600007F RID: 127 RVA: 0x00004948 File Offset: 0x00002B48
		// (set) Token: 0x06000080 RID: 128 RVA: 0x00004998 File Offset: 0x00002B98
		public unsafe StencilOp stencilZFail
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_stencilZFail_Public_get_StencilOp_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162797, XrefRangeEnd = 1162800, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_stencilZFail_Public_set_Void_StencilOp_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000081 RID: 129 RVA: 0x000049EC File Offset: 0x00002BEC
		// (set) Token: 0x06000082 RID: 130 RVA: 0x00004A3C File Offset: 0x00002C3C
		public unsafe CullMode cullMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_cullMode_Public_get_CullMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162800, XrefRangeEnd = 1162803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_cullMode_Public_set_Void_CullMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000083 RID: 131 RVA: 0x00004A90 File Offset: 0x00002C90
		// (set) Token: 0x06000084 RID: 132 RVA: 0x00004AE0 File Offset: 0x00002CE0
		public unsafe bool zWriteMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_zWriteMode_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162803, XrefRangeEnd = 1162806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_zWriteMode_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000085 RID: 133 RVA: 0x00004B34 File Offset: 0x00002D34
		// (set) Token: 0x06000086 RID: 134 RVA: 0x00004B84 File Offset: 0x00002D84
		public unsafe CompareFunction zTestMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_zTestMode_Public_get_CompareFunction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162806, XrefRangeEnd = 1162809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_zTestMode_Public_set_Void_CompareFunction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000087 RID: 135 RVA: 0x00004BD8 File Offset: 0x00002DD8
		// (set) Token: 0x06000088 RID: 136 RVA: 0x00004C28 File Offset: 0x00002E28
		public unsafe float depthOffsetFactor
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_depthOffsetFactor_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162809, XrefRangeEnd = 1162812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_depthOffsetFactor_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000089 RID: 137 RVA: 0x00004C7C File Offset: 0x00002E7C
		// (set) Token: 0x0600008A RID: 138 RVA: 0x00004CCC File Offset: 0x00002ECC
		public unsafe float depthOffsetUnits
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_depthOffsetUnits_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162812, XrefRangeEnd = 1162815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_depthOffsetUnits_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x0600008B RID: 139 RVA: 0x00004D20 File Offset: 0x00002F20
		// (set) Token: 0x0600008C RID: 140 RVA: 0x00004D70 File Offset: 0x00002F70
		public unsafe bool useImageMask
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_useImageMask_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162815, XrefRangeEnd = 1162818, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_useImageMask_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x0600008D RID: 141 RVA: 0x00004DC4 File Offset: 0x00002FC4
		// (set) Token: 0x0600008E RID: 142 RVA: 0x00004E1C File Offset: 0x0000301C
		public unsafe Texture imageMaskTexture
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_imageMaskTexture_Public_get_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162818, XrefRangeEnd = 1162821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_imageMaskTexture_Public_set_Void_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x0600008F RID: 143 RVA: 0x00004E78 File Offset: 0x00003078
		// (set) Token: 0x06000090 RID: 144 RVA: 0x00004EC8 File Offset: 0x000030C8
		public unsafe bool supportCustomFunction
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_supportCustomFunction_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_supportCustomFunction_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000091 RID: 145 RVA: 0x00004F1C File Offset: 0x0000311C
		// (set) Token: 0x06000092 RID: 146 RVA: 0x00004F6C File Offset: 0x0000316C
		public unsafe RenderPassEvent renderEvent
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_renderEvent_Public_get_RenderPassEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162821, XrefRangeEnd = 1162824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_renderEvent_Public_set_Void_RenderPassEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000093 RID: 147 RVA: 0x00004FC0 File Offset: 0x000031C0
		// (set) Token: 0x06000094 RID: 148 RVA: 0x00005010 File Offset: 0x00003210
		public unsafe int renderEventAdjust
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_renderEventAdjust_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162824, XrefRangeEnd = 1162827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_set_renderEventAdjust_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00005064 File Offset: 0x00003264
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162827, XrefRangeEnd = 1162828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ForceApplyChanges()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_ForceApplyChanges_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000096 RID: 150 RVA: 0x000050A8 File Offset: 0x000032A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162828, XrefRangeEnd = 1162832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float round2Dec(float val)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_round2Dec_Private_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000097 RID: 151 RVA: 0x000050FC File Offset: 0x000032FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162832, XrefRangeEnd = 1162836, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float round2Dec5(float val)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_round2Dec5_Private_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00005150 File Offset: 0x00003350
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162836, XrefRangeEnd = 1162838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float wrapAngle180(float angle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref angle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_wrapAngle180_Private_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000099 RID: 153 RVA: 0x000051A4 File Offset: 0x000033A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162838, XrefRangeEnd = 1162840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 dirToVec(float dir)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dir;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_dirToVec_Private_Static_Vector2_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600009A RID: 154 RVA: 0x000051F8 File Offset: 0x000033F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162840, XrefRangeEnd = 1162850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float vecToDir(Vector2 v)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_vecToDir_Private_Static_Single_Vector2_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600009B RID: 155 RVA: 0x0000524C File Offset: 0x0000344C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162850, XrefRangeEnd = 1162858, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_Reset_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00005290 File Offset: 0x00003490
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1162886, RefRangeEnd = 1162887, XrefRangeStart = 1162858, XrefRangeEnd = 1162886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void VersionCheck()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_VersionCheck_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600009D RID: 157 RVA: 0x000052D4 File Offset: 0x000034D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162887, XrefRangeEnd = 1162888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00005318 File Offset: 0x00003518
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162888, XrefRangeEnd = 1162908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600009F RID: 159 RVA: 0x0000535C File Offset: 0x0000355C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162908, XrefRangeEnd = 1162935, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x000053A0 File Offset: 0x000035A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162935, XrefRangeEnd = 1162946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x000053E4 File Offset: 0x000035E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1162951, RefRangeEnd = 1162952, XrefRangeStart = 1162946, XrefRangeEnd = 1162951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.MethodInfoStoreGeneric_destroy_Private_Void_byref_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				o = ((intPtr4 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr4, false, false));
			}
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00005460 File Offset: 0x00003660
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1162962, RefRangeEnd = 1162963, XrefRangeStart = 1162952, XrefRangeEnd = 1162962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void destroy(global::UnityEngine.Object o)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_destroy_Private_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x000054BC File Offset: 0x000036BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162963, XrefRangeEnd = 1162987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00005500 File Offset: 0x00003700
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162987, XrefRangeEnd = 1163018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LateUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_LateUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00005544 File Offset: 0x00003744
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1163023, RefRangeEnd = 1163026, XrefRangeStart = 1163018, XrefRangeEnd = 1163023, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Material getMat()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_getMat_Private_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x0000559C File Offset: 0x0000379C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1163026, XrefRangeEnd = 1163044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Material createMat(Shader shader, string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(shader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_createMat_Private_Material_Shader_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00005624 File Offset: 0x00003824
		[CallerCount(0)]
		public unsafe float calcFadeCoef(float depth)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref depth;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_calcFadeCoef_Private_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00005688 File Offset: 0x00003888
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1163202, RefRangeEnd = 1163204, XrefRangeStart = 1163044, XrefRangeEnd = 1163202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void updateMaterialValues()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_updateMaterialValues_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x000056CC File Offset: 0x000038CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1163204, XrefRangeEnd = 1163207, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void setMatKeyword(Material mat, bool isEnable, string keyword)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_setMatKeyword_Private_Void_Material_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00005750 File Offset: 0x00003950
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1163207, XrefRangeEnd = 1163227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void onDisableForCF()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_onDisableForCF_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00005794 File Offset: 0x00003994
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void updateForCF()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_updateForCF_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000AC RID: 172 RVA: 0x000057D8 File Offset: 0x000039D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1163227, XrefRangeEnd = 1163244, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void lateUpdateForCF()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_lateUpdateForCF_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000AD RID: 173 RVA: 0x0000581C File Offset: 0x00003A1C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1163337, RefRangeEnd = 1163339, XrefRangeStart = 1163244, XrefRangeEnd = 1163337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void setCustomFunc()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_setCustomFunc_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00005860 File Offset: 0x00003A60
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1163346, RefRangeEnd = 1163348, XrefRangeStart = 1163339, XrefRangeEnd = 1163346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void setCFIntensityZero()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_setCFIntensityZero_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000AF RID: 175 RVA: 0x000058A4 File Offset: 0x00003AA4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1163356, RefRangeEnd = 1163359, XrefRangeStart = 1163348, XrefRangeEnd = 1163356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void setCFIntensity()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_setCFIntensity_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x000058E8 File Offset: 0x00003AE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1163359, XrefRangeEnd = 1163369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void tellCustomFuncNeedDraw(bool needDraw)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref needDraw;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_tellCustomFuncNeedDraw_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x0000593C File Offset: 0x00003B3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1163369, XrefRangeEnd = 1163389, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void onEnableForPass()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_onEnableForPass_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00005980 File Offset: 0x00003B80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1163389, XrefRangeEnd = 1163397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void onDisableForPass()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_onDisableForPass_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x000059C4 File Offset: 0x00003BC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1163397, XrefRangeEnd = 1163442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void enqueuePass(ScriptableRenderer renderer, Camera cam)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cam);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_enqueuePass_Private_Void_ScriptableRenderer_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00005A38 File Offset: 0x00003C38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1163442, XrefRangeEnd = 1163447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool insightCheck(Camera cam)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cam);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_insightCheck_Private_Boolean_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00005AA0 File Offset: 0x00003CA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1163447, XrefRangeEnd = 1163455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool checkNeedDraw(Camera cam)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cam);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_checkNeedDraw_Private_Boolean_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x00005B08 File Offset: 0x00003D08
		public unsafe AtOnce atOnce
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_get_atOnce_Internal_get_AtOnce_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AtOnce>(intPtr3) : null;
			}
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00005B60 File Offset: 0x00003D60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1163455, XrefRangeEnd = 1163462, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void onDestroyForAtOnce()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_onDestroyForAtOnce_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00005BA4 File Offset: 0x00003DA4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1163480, RefRangeEnd = 1163482, XrefRangeStart = 1163462, XrefRangeEnd = 1163480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void prepAtOnce()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr_prepAtOnce_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00005BE8 File Offset: 0x00003DE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1163482, XrefRangeEnd = 1163510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WaterCausticsEffect()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00005C34 File Offset: 0x00003E34
		// Note: this type is marked as 'beforefieldinit'.
		static WaterCausticsEffect()
		{
			Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr = IL2CPP.GetIl2CppClass("WaterCausticsModules.Effect.dll", "MH.WaterCausticsModules", "WaterCausticsEffect");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr);
			WaterCausticsEffect.NativeFieldInfoPtr__texChannelVec = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "_texChannelVec");
			WaterCausticsEffect.NativeFieldInfoPtr_SYS_OPAQUE_TEX_EVENT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "SYS_OPAQUE_TEX_EVENT");
			WaterCausticsEffect.NativeFieldInfoPtr_RENDER_EVENT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "RENDER_EVENT");
			WaterCausticsEffect.NativeFieldInfoPtr_RENDER_EVENT_ADJ = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "RENDER_EVENT_ADJ");
			WaterCausticsEffect.NativeFieldInfoPtr_m_method = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_method");
			WaterCausticsEffect.NativeFieldInfoPtr_m_normalSrc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_normalSrc");
			WaterCausticsEffect.NativeFieldInfoPtr_m_debugInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_debugInfo");
			WaterCausticsEffect.NativeFieldInfoPtr_m_debugMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_debugMode");
			WaterCausticsEffect.NativeFieldInfoPtr_m_renderLayerMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_renderLayerMask");
			WaterCausticsEffect.NativeFieldInfoPtr_m_layerMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_layerMask");
			WaterCausticsEffect.NativeFieldInfoPtr_m_clipOutside = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_clipOutside");
			WaterCausticsEffect.NativeFieldInfoPtr_m_useImageMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_useImageMask");
			WaterCausticsEffect.NativeFieldInfoPtr_m_imageMaskTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_imageMaskTexture");
			WaterCausticsEffect.NativeFieldInfoPtr_m_texture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_texture");
			WaterCausticsEffect.NativeFieldInfoPtr_m_textureChannel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_textureChannel");
			WaterCausticsEffect.NativeFieldInfoPtr_m_textureRotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_textureRotation");
			WaterCausticsEffect.NativeFieldInfoPtr_m_texRotSinCos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_texRotSinCos");
			WaterCausticsEffect.NativeFieldInfoPtr_m_useRandomTiling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_useRandomTiling");
			WaterCausticsEffect.NativeFieldInfoPtr_m_tilingSeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_tilingSeed");
			WaterCausticsEffect.NativeFieldInfoPtr_m_tilingRotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_tilingRotation");
			WaterCausticsEffect.NativeFieldInfoPtr_m_tilingHardness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_tilingHardness");
			WaterCausticsEffect.NativeFieldInfoPtr_m_scale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_scale");
			WaterCausticsEffect.NativeFieldInfoPtr_m_surfaceY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_surfaceY");
			WaterCausticsEffect.NativeFieldInfoPtr_m_surfFadeStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_surfFadeStart");
			WaterCausticsEffect.NativeFieldInfoPtr_m_surfFadeEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_surfFadeEnd");
			WaterCausticsEffect.NativeFieldInfoPtr_m_useDepthFade = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_useDepthFade");
			WaterCausticsEffect.NativeFieldInfoPtr_m_depthFadeStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_depthFadeStart");
			WaterCausticsEffect.NativeFieldInfoPtr_m_depthFadeEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_depthFadeEnd");
			WaterCausticsEffect.NativeFieldInfoPtr_m_useDistanceFade = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_useDistanceFade");
			WaterCausticsEffect.NativeFieldInfoPtr_m_distanceFadeStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_distanceFadeStart");
			WaterCausticsEffect.NativeFieldInfoPtr_m_distanceFadeEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_distanceFadeEnd");
			WaterCausticsEffect.NativeFieldInfoPtr_m_intensity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_intensity");
			WaterCausticsEffect.NativeFieldInfoPtr_m_mainLit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_mainLit");
			WaterCausticsEffect.NativeFieldInfoPtr_m_addLit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_addLit");
			WaterCausticsEffect.NativeFieldInfoPtr_m_colorShiftU = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_colorShiftU");
			WaterCausticsEffect.NativeFieldInfoPtr_m_colorShiftV = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_colorShiftV");
			WaterCausticsEffect.NativeFieldInfoPtr_m_colorShift = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_colorShift");
			WaterCausticsEffect.NativeFieldInfoPtr_m_colorShiftDir = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_colorShiftDir");
			WaterCausticsEffect.NativeFieldInfoPtr_m_litSaturation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_litSaturation");
			WaterCausticsEffect.NativeFieldInfoPtr_m_useMultiply = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_useMultiply");
			WaterCausticsEffect.NativeFieldInfoPtr_m_multiply = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_multiply");
			WaterCausticsEffect.NativeFieldInfoPtr_m_normalAtten = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_normalAtten");
			WaterCausticsEffect.NativeFieldInfoPtr_m_normalAttenRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_normalAttenRate");
			WaterCausticsEffect.NativeFieldInfoPtr_m_transparentBackside = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_transparentBackside");
			WaterCausticsEffect.NativeFieldInfoPtr_m_backsideShadow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_backsideShadow");
			WaterCausticsEffect.NativeFieldInfoPtr_m_receiveShadows = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_receiveShadows");
			WaterCausticsEffect.NativeFieldInfoPtr_m_shadowIntensity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_shadowIntensity");
			WaterCausticsEffect.NativeFieldInfoPtr_m_version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_version");
			WaterCausticsEffect.NativeFieldInfoPtr_m_useMainLit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_useMainLit");
			WaterCausticsEffect.NativeFieldInfoPtr_m_useAddLit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_useAddLit");
			WaterCausticsEffect.NativeFieldInfoPtr_m_useCustomFunc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_useCustomFunc");
			WaterCausticsEffect.NativeFieldInfoPtr_m_renderEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_renderEvent");
			WaterCausticsEffect.NativeFieldInfoPtr_m_renderEventAdjust = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_renderEventAdjust");
			WaterCausticsEffect.NativeFieldInfoPtr_m_stencilRef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_stencilRef");
			WaterCausticsEffect.NativeFieldInfoPtr_m_stencilReadMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_stencilReadMask");
			WaterCausticsEffect.NativeFieldInfoPtr_m_stencilWriteMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_stencilWriteMask");
			WaterCausticsEffect.NativeFieldInfoPtr_m_stencilComp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_stencilComp");
			WaterCausticsEffect.NativeFieldInfoPtr_m_stencilPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_stencilPass");
			WaterCausticsEffect.NativeFieldInfoPtr_m_stencilFail = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_stencilFail");
			WaterCausticsEffect.NativeFieldInfoPtr_m_stencilZFail = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_stencilZFail");
			WaterCausticsEffect.NativeFieldInfoPtr_m_cullMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_cullMode");
			WaterCausticsEffect.NativeFieldInfoPtr_m_zWriteMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_zWriteMode");
			WaterCausticsEffect.NativeFieldInfoPtr_m_zTestMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_zTestMode");
			WaterCausticsEffect.NativeFieldInfoPtr_m_depthOffsetFactor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_depthOffsetFactor");
			WaterCausticsEffect.NativeFieldInfoPtr_m_depthOffsetUnits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_depthOffsetUnits");
			WaterCausticsEffect.NativeFieldInfoPtr_m_shader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_shader");
			WaterCausticsEffect.NativeFieldInfoPtr_m_noTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "m_noTexture");
			WaterCausticsEffect.NativeFieldInfoPtr__needUpdateMat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "_needUpdateMat");
			WaterCausticsEffect.NativeFieldInfoPtr___mat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "__mat");
			WaterCausticsEffect.NativeFieldInfoPtr_s_nextSync = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "s_nextSync");
			WaterCausticsEffect.NativeFieldInfoPtr_s_lastSync = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "s_lastSync");
			WaterCausticsEffect.NativeFieldInfoPtr__eachMeshPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "_eachMeshPass");
			WaterCausticsEffect.NativeFieldInfoPtr__atOncePass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "_atOncePass");
			WaterCausticsEffect.NativeFieldInfoPtr__points = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "_points");
			WaterCausticsEffect.NativeFieldInfoPtr__planes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "_planes");
			WaterCausticsEffect.NativeFieldInfoPtr__atOnce = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "_atOnce");
			WaterCausticsEffect.NativeMethodInfoPtr_get_eventAdjusted_Private_get_RenderPassEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663311);
			WaterCausticsEffect.NativeMethodInfoPtr_get_existOpaqueTex_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663312);
			WaterCausticsEffect.NativeMethodInfoPtr_get_useBlendMultiply_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663313);
			WaterCausticsEffect.NativeMethodInfoPtr_get_multiplyByTex_Private_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663314);
			WaterCausticsEffect.NativeMethodInfoPtr_get_multiplyRaw_Private_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663315);
			WaterCausticsEffect.NativeMethodInfoPtr_calcColorShiftVec_Private_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663316);
			WaterCausticsEffect.NativeMethodInfoPtr_get_finalMainLit_Private_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663317);
			WaterCausticsEffect.NativeMethodInfoPtr_get_finalAddLit_Private_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663318);
			WaterCausticsEffect.NativeMethodInfoPtr_get_isIntensityZero_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663319);
			WaterCausticsEffect.NativeMethodInfoPtr_get_useClipOutside_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663320);
			WaterCausticsEffect.NativeMethodInfoPtr_setValAndNeedSetMat_Private_Void_byref_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663321);
			WaterCausticsEffect.NativeMethodInfoPtr_get_method_Public_get_Method_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663322);
			WaterCausticsEffect.NativeMethodInfoPtr_set_method_Public_set_Void_Method_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663323);
			WaterCausticsEffect.NativeMethodInfoPtr_get_normalSrc_Public_get_NormalSrc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663324);
			WaterCausticsEffect.NativeMethodInfoPtr_set_normalSrc_Public_set_Void_NormalSrc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663325);
			WaterCausticsEffect.NativeMethodInfoPtr_get_debugInfo_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663326);
			WaterCausticsEffect.NativeMethodInfoPtr_set_debugInfo_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663327);
			WaterCausticsEffect.NativeMethodInfoPtr_get_debugMode_Public_get_DebugMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663328);
			WaterCausticsEffect.NativeMethodInfoPtr_set_debugMode_Public_set_Void_DebugMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663329);
			WaterCausticsEffect.NativeMethodInfoPtr_get_renderingLayerMask_Public_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663330);
			WaterCausticsEffect.NativeMethodInfoPtr_set_renderingLayerMask_Public_set_Void_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663331);
			WaterCausticsEffect.NativeMethodInfoPtr_get_layerMask_Public_get_LayerMask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663332);
			WaterCausticsEffect.NativeMethodInfoPtr_set_layerMask_Public_set_Void_LayerMask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663333);
			WaterCausticsEffect.NativeMethodInfoPtr_get_clipOutside_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663334);
			WaterCausticsEffect.NativeMethodInfoPtr_set_clipOutside_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663335);
			WaterCausticsEffect.NativeMethodInfoPtr_get_texture_Public_get_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663336);
			WaterCausticsEffect.NativeMethodInfoPtr_set_texture_Public_set_Void_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663337);
			WaterCausticsEffect.NativeMethodInfoPtr_get_textureChannel_Public_get_TexChannel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663338);
			WaterCausticsEffect.NativeMethodInfoPtr_set_textureChannel_Public_set_Void_TexChannel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663339);
			WaterCausticsEffect.NativeMethodInfoPtr_get_textureRotation_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663340);
			WaterCausticsEffect.NativeMethodInfoPtr_set_textureRotation_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663341);
			WaterCausticsEffect.NativeMethodInfoPtr_get_useRandomTiling_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663342);
			WaterCausticsEffect.NativeMethodInfoPtr_set_useRandomTiling_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663343);
			WaterCausticsEffect.NativeMethodInfoPtr_get_tilingSeed_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663344);
			WaterCausticsEffect.NativeMethodInfoPtr_set_tilingSeed_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663345);
			WaterCausticsEffect.NativeMethodInfoPtr_get_tilingRotation_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663346);
			WaterCausticsEffect.NativeMethodInfoPtr_set_tilingRotation_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663347);
			WaterCausticsEffect.NativeMethodInfoPtr_get_tilingHardness_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663348);
			WaterCausticsEffect.NativeMethodInfoPtr_set_tilingHardness_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663349);
			WaterCausticsEffect.NativeMethodInfoPtr_get_intensity_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663350);
			WaterCausticsEffect.NativeMethodInfoPtr_set_intensity_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663351);
			WaterCausticsEffect.NativeMethodInfoPtr_get_mainLightIntensity_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663352);
			WaterCausticsEffect.NativeMethodInfoPtr_set_mainLightIntensity_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663353);
			WaterCausticsEffect.NativeMethodInfoPtr_get_additionalLightsIntensity_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663354);
			WaterCausticsEffect.NativeMethodInfoPtr_set_additionalLightsIntensity_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663355);
			WaterCausticsEffect.NativeMethodInfoPtr_get_scale_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663356);
			WaterCausticsEffect.NativeMethodInfoPtr_set_scale_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663357);
			WaterCausticsEffect.NativeMethodInfoPtr_get_colorShift_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663358);
			WaterCausticsEffect.NativeMethodInfoPtr_set_colorShift_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663359);
			WaterCausticsEffect.NativeMethodInfoPtr_get_colorShiftDirection_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663360);
			WaterCausticsEffect.NativeMethodInfoPtr_set_colorShiftDirection_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663361);
			WaterCausticsEffect.NativeMethodInfoPtr_get_surfaceY_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663362);
			WaterCausticsEffect.NativeMethodInfoPtr_set_surfaceY_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663363);
			WaterCausticsEffect.NativeMethodInfoPtr_get_surfaceFadeStart_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663364);
			WaterCausticsEffect.NativeMethodInfoPtr_set_surfaceFadeStart_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663365);
			WaterCausticsEffect.NativeMethodInfoPtr_get_surfaceFadeEnd_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663366);
			WaterCausticsEffect.NativeMethodInfoPtr_set_surfaceFadeEnd_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663367);
			WaterCausticsEffect.NativeMethodInfoPtr_get_useDepthFade_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663368);
			WaterCausticsEffect.NativeMethodInfoPtr_set_useDepthFade_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663369);
			WaterCausticsEffect.NativeMethodInfoPtr_get_depthAttenStart_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663370);
			WaterCausticsEffect.NativeMethodInfoPtr_set_depthAttenStart_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663371);
			WaterCausticsEffect.NativeMethodInfoPtr_get_depthAttenEnd_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663372);
			WaterCausticsEffect.NativeMethodInfoPtr_set_depthAttenEnd_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663373);
			WaterCausticsEffect.NativeMethodInfoPtr_get_useDistanceAtten_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663374);
			WaterCausticsEffect.NativeMethodInfoPtr_set_useDistanceAtten_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663375);
			WaterCausticsEffect.NativeMethodInfoPtr_get_distanceAttenStart_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663376);
			WaterCausticsEffect.NativeMethodInfoPtr_set_distanceAttenStart_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663377);
			WaterCausticsEffect.NativeMethodInfoPtr_get_distanceAttenEnd_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663378);
			WaterCausticsEffect.NativeMethodInfoPtr_set_distanceAttenEnd_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663379);
			WaterCausticsEffect.NativeMethodInfoPtr_get_lightSaturation_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663380);
			WaterCausticsEffect.NativeMethodInfoPtr_set_lightSaturation_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663381);
			WaterCausticsEffect.NativeMethodInfoPtr_get_receiveShadows_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663382);
			WaterCausticsEffect.NativeMethodInfoPtr_set_receiveShadows_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663383);
			WaterCausticsEffect.NativeMethodInfoPtr_get_shadowIntensity_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663384);
			WaterCausticsEffect.NativeMethodInfoPtr_set_shadowIntensity_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663385);
			WaterCausticsEffect.NativeMethodInfoPtr_get_useMainLight_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663386);
			WaterCausticsEffect.NativeMethodInfoPtr_set_useMainLight_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663387);
			WaterCausticsEffect.NativeMethodInfoPtr_get_useAdditionalLights_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663388);
			WaterCausticsEffect.NativeMethodInfoPtr_set_useAdditionalLights_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663389);
			WaterCausticsEffect.NativeMethodInfoPtr_get_multiplyWithBaseColor_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663390);
			WaterCausticsEffect.NativeMethodInfoPtr_set_multiplyWithBaseColor_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663391);
			WaterCausticsEffect.NativeMethodInfoPtr_get_normalAttenRate_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663392);
			WaterCausticsEffect.NativeMethodInfoPtr_set_normalAttenRate_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663393);
			WaterCausticsEffect.NativeMethodInfoPtr_get_normalAtten_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663394);
			WaterCausticsEffect.NativeMethodInfoPtr_set_normalAtten_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663395);
			WaterCausticsEffect.NativeMethodInfoPtr_get_TransparentBack_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663396);
			WaterCausticsEffect.NativeMethodInfoPtr_set_TransparentBack_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663397);
			WaterCausticsEffect.NativeMethodInfoPtr_get_backsideShadow_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663398);
			WaterCausticsEffect.NativeMethodInfoPtr_set_backsideShadow_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663399);
			WaterCausticsEffect.NativeMethodInfoPtr_get_stencilRef_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663400);
			WaterCausticsEffect.NativeMethodInfoPtr_set_stencilRef_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663401);
			WaterCausticsEffect.NativeMethodInfoPtr_get_stencilReadMask_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663402);
			WaterCausticsEffect.NativeMethodInfoPtr_set_stencilReadMask_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663403);
			WaterCausticsEffect.NativeMethodInfoPtr_get_stencilWriteMask_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663404);
			WaterCausticsEffect.NativeMethodInfoPtr_set_stencilWriteMask_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663405);
			WaterCausticsEffect.NativeMethodInfoPtr_get_stencilComp_Public_get_CompareFunction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663406);
			WaterCausticsEffect.NativeMethodInfoPtr_set_stencilComp_Public_set_Void_CompareFunction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663407);
			WaterCausticsEffect.NativeMethodInfoPtr_get_stencilPass_Public_get_StencilOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663408);
			WaterCausticsEffect.NativeMethodInfoPtr_set_stencilPass_Public_set_Void_StencilOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663409);
			WaterCausticsEffect.NativeMethodInfoPtr_get_stencilFail_Public_get_StencilOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663410);
			WaterCausticsEffect.NativeMethodInfoPtr_set_stencilFail_Public_set_Void_StencilOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663411);
			WaterCausticsEffect.NativeMethodInfoPtr_get_stencilZFail_Public_get_StencilOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663412);
			WaterCausticsEffect.NativeMethodInfoPtr_set_stencilZFail_Public_set_Void_StencilOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663413);
			WaterCausticsEffect.NativeMethodInfoPtr_get_cullMode_Public_get_CullMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663414);
			WaterCausticsEffect.NativeMethodInfoPtr_set_cullMode_Public_set_Void_CullMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663415);
			WaterCausticsEffect.NativeMethodInfoPtr_get_zWriteMode_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663416);
			WaterCausticsEffect.NativeMethodInfoPtr_set_zWriteMode_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663417);
			WaterCausticsEffect.NativeMethodInfoPtr_get_zTestMode_Public_get_CompareFunction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663418);
			WaterCausticsEffect.NativeMethodInfoPtr_set_zTestMode_Public_set_Void_CompareFunction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663419);
			WaterCausticsEffect.NativeMethodInfoPtr_get_depthOffsetFactor_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663420);
			WaterCausticsEffect.NativeMethodInfoPtr_set_depthOffsetFactor_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663421);
			WaterCausticsEffect.NativeMethodInfoPtr_get_depthOffsetUnits_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663422);
			WaterCausticsEffect.NativeMethodInfoPtr_set_depthOffsetUnits_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663423);
			WaterCausticsEffect.NativeMethodInfoPtr_get_useImageMask_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663424);
			WaterCausticsEffect.NativeMethodInfoPtr_set_useImageMask_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663425);
			WaterCausticsEffect.NativeMethodInfoPtr_get_imageMaskTexture_Public_get_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663426);
			WaterCausticsEffect.NativeMethodInfoPtr_set_imageMaskTexture_Public_set_Void_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663427);
			WaterCausticsEffect.NativeMethodInfoPtr_get_supportCustomFunction_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663428);
			WaterCausticsEffect.NativeMethodInfoPtr_set_supportCustomFunction_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663429);
			WaterCausticsEffect.NativeMethodInfoPtr_get_renderEvent_Public_get_RenderPassEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663430);
			WaterCausticsEffect.NativeMethodInfoPtr_set_renderEvent_Public_set_Void_RenderPassEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663431);
			WaterCausticsEffect.NativeMethodInfoPtr_get_renderEventAdjust_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663432);
			WaterCausticsEffect.NativeMethodInfoPtr_set_renderEventAdjust_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663433);
			WaterCausticsEffect.NativeMethodInfoPtr_ForceApplyChanges_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663434);
			WaterCausticsEffect.NativeMethodInfoPtr_round2Dec_Private_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663435);
			WaterCausticsEffect.NativeMethodInfoPtr_round2Dec5_Private_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663436);
			WaterCausticsEffect.NativeMethodInfoPtr_wrapAngle180_Private_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663437);
			WaterCausticsEffect.NativeMethodInfoPtr_dirToVec_Private_Static_Vector2_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663438);
			WaterCausticsEffect.NativeMethodInfoPtr_vecToDir_Private_Static_Single_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663439);
			WaterCausticsEffect.NativeMethodInfoPtr_Reset_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663440);
			WaterCausticsEffect.NativeMethodInfoPtr_VersionCheck_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663441);
			WaterCausticsEffect.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663442);
			WaterCausticsEffect.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663443);
			WaterCausticsEffect.NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663444);
			WaterCausticsEffect.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663445);
			WaterCausticsEffect.NativeMethodInfoPtr_destroy_Private_Void_byref_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663446);
			WaterCausticsEffect.NativeMethodInfoPtr_destroy_Private_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663447);
			WaterCausticsEffect.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663448);
			WaterCausticsEffect.NativeMethodInfoPtr_LateUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663449);
			WaterCausticsEffect.NativeMethodInfoPtr_getMat_Private_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663450);
			WaterCausticsEffect.NativeMethodInfoPtr_createMat_Private_Material_Shader_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663451);
			WaterCausticsEffect.NativeMethodInfoPtr_calcFadeCoef_Private_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663452);
			WaterCausticsEffect.NativeMethodInfoPtr_updateMaterialValues_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663453);
			WaterCausticsEffect.NativeMethodInfoPtr_setMatKeyword_Private_Void_Material_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663454);
			WaterCausticsEffect.NativeMethodInfoPtr_onDisableForCF_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663455);
			WaterCausticsEffect.NativeMethodInfoPtr_updateForCF_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663456);
			WaterCausticsEffect.NativeMethodInfoPtr_lateUpdateForCF_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663457);
			WaterCausticsEffect.NativeMethodInfoPtr_setCustomFunc_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663458);
			WaterCausticsEffect.NativeMethodInfoPtr_setCFIntensityZero_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663459);
			WaterCausticsEffect.NativeMethodInfoPtr_setCFIntensity_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663460);
			WaterCausticsEffect.NativeMethodInfoPtr_tellCustomFuncNeedDraw_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663461);
			WaterCausticsEffect.NativeMethodInfoPtr_onEnableForPass_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663462);
			WaterCausticsEffect.NativeMethodInfoPtr_onDisableForPass_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663463);
			WaterCausticsEffect.NativeMethodInfoPtr_enqueuePass_Private_Void_ScriptableRenderer_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663464);
			WaterCausticsEffect.NativeMethodInfoPtr_insightCheck_Private_Boolean_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663465);
			WaterCausticsEffect.NativeMethodInfoPtr_checkNeedDraw_Private_Boolean_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663466);
			WaterCausticsEffect.NativeMethodInfoPtr_get_atOnce_Internal_get_AtOnce_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663467);
			WaterCausticsEffect.NativeMethodInfoPtr_onDestroyForAtOnce_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663468);
			WaterCausticsEffect.NativeMethodInfoPtr_prepAtOnce_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663469);
			WaterCausticsEffect.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, 100663470);
		}

		// Token: 0x060000BB RID: 187 RVA: 0x000026B0 File Offset: 0x000008B0
		public WaterCausticsEffect(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x060000BC RID: 188 RVA: 0x00006ED4 File Offset: 0x000050D4
		// (set) Token: 0x060000BD RID: 189 RVA: 0x00006F08 File Offset: 0x00005108
		public unsafe Il2CppStructArray<Vector3> _texChannelVec
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr__texChannelVec);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr__texChannelVec), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x060000BE RID: 190 RVA: 0x00006F30 File Offset: 0x00005130
		// (set) Token: 0x060000BF RID: 191 RVA: 0x00006F4E File Offset: 0x0000514E
		public unsafe static RenderPassEvent SYS_OPAQUE_TEX_EVENT
		{
			get
			{
				RenderPassEvent renderPassEvent;
				IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.NativeFieldInfoPtr_SYS_OPAQUE_TEX_EVENT, (void*)(&renderPassEvent));
				return renderPassEvent;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.NativeFieldInfoPtr_SYS_OPAQUE_TEX_EVENT, (void*)(&value));
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x00006F60 File Offset: 0x00005160
		// (set) Token: 0x060000C1 RID: 193 RVA: 0x00006F7E File Offset: 0x0000517E
		public unsafe static RenderPassEvent RENDER_EVENT
		{
			get
			{
				RenderPassEvent renderPassEvent;
				IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.NativeFieldInfoPtr_RENDER_EVENT, (void*)(&renderPassEvent));
				return renderPassEvent;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.NativeFieldInfoPtr_RENDER_EVENT, (void*)(&value));
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x00006F90 File Offset: 0x00005190
		// (set) Token: 0x060000C3 RID: 195 RVA: 0x00006FAE File Offset: 0x000051AE
		public unsafe static int RENDER_EVENT_ADJ
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.NativeFieldInfoPtr_RENDER_EVENT_ADJ, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.NativeFieldInfoPtr_RENDER_EVENT_ADJ, (void*)(&value));
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x00006FC0 File Offset: 0x000051C0
		// (set) Token: 0x060000C5 RID: 197 RVA: 0x00006FE8 File Offset: 0x000051E8
		public unsafe Method m_method
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_method);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_method)) = value;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x0000700C File Offset: 0x0000520C
		// (set) Token: 0x060000C7 RID: 199 RVA: 0x00007034 File Offset: 0x00005234
		public unsafe NormalSrc m_normalSrc
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_normalSrc);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_normalSrc)) = value;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x00007058 File Offset: 0x00005258
		// (set) Token: 0x060000C9 RID: 201 RVA: 0x00007080 File Offset: 0x00005280
		public unsafe bool m_debugInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_debugInfo);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_debugInfo)) = value;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x060000CA RID: 202 RVA: 0x000070A4 File Offset: 0x000052A4
		// (set) Token: 0x060000CB RID: 203 RVA: 0x000070CC File Offset: 0x000052CC
		public unsafe DebugMode m_debugMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_debugMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_debugMode)) = value;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x060000CC RID: 204 RVA: 0x000070F0 File Offset: 0x000052F0
		// (set) Token: 0x060000CD RID: 205 RVA: 0x00007118 File Offset: 0x00005318
		public unsafe uint m_renderLayerMask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_renderLayerMask);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_renderLayerMask)) = value;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x060000CE RID: 206 RVA: 0x0000713C File Offset: 0x0000533C
		// (set) Token: 0x060000CF RID: 207 RVA: 0x00007164 File Offset: 0x00005364
		public unsafe LayerMask m_layerMask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_layerMask);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_layerMask)) = value;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x00007188 File Offset: 0x00005388
		// (set) Token: 0x060000D1 RID: 209 RVA: 0x000071B0 File Offset: 0x000053B0
		public unsafe bool m_clipOutside
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_clipOutside);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_clipOutside)) = value;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x060000D2 RID: 210 RVA: 0x000071D4 File Offset: 0x000053D4
		// (set) Token: 0x060000D3 RID: 211 RVA: 0x000071FC File Offset: 0x000053FC
		public unsafe bool m_useImageMask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_useImageMask);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_useImageMask)) = value;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x00007220 File Offset: 0x00005420
		// (set) Token: 0x060000D5 RID: 213 RVA: 0x00007254 File Offset: 0x00005454
		public unsafe Texture m_imageMaskTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_imageMaskTexture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_imageMaskTexture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x0000727C File Offset: 0x0000547C
		// (set) Token: 0x060000D7 RID: 215 RVA: 0x000072B0 File Offset: 0x000054B0
		public unsafe Texture m_texture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_texture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_texture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x000072D8 File Offset: 0x000054D8
		// (set) Token: 0x060000D9 RID: 217 RVA: 0x00007300 File Offset: 0x00005500
		public unsafe TexChannel m_textureChannel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_textureChannel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_textureChannel)) = value;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x060000DA RID: 218 RVA: 0x00007324 File Offset: 0x00005524
		// (set) Token: 0x060000DB RID: 219 RVA: 0x0000734C File Offset: 0x0000554C
		public unsafe float m_textureRotation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_textureRotation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_textureRotation)) = value;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x060000DC RID: 220 RVA: 0x00007370 File Offset: 0x00005570
		// (set) Token: 0x060000DD RID: 221 RVA: 0x00007398 File Offset: 0x00005598
		public unsafe Vector2 m_texRotSinCos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_texRotSinCos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_texRotSinCos)) = value;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x060000DE RID: 222 RVA: 0x000073BC File Offset: 0x000055BC
		// (set) Token: 0x060000DF RID: 223 RVA: 0x000073E4 File Offset: 0x000055E4
		public unsafe bool m_useRandomTiling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_useRandomTiling);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_useRandomTiling)) = value;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x060000E0 RID: 224 RVA: 0x00007408 File Offset: 0x00005608
		// (set) Token: 0x060000E1 RID: 225 RVA: 0x00007430 File Offset: 0x00005630
		public unsafe int m_tilingSeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_tilingSeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_tilingSeed)) = value;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x060000E2 RID: 226 RVA: 0x00007454 File Offset: 0x00005654
		// (set) Token: 0x060000E3 RID: 227 RVA: 0x0000747C File Offset: 0x0000567C
		public unsafe float m_tilingRotation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_tilingRotation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_tilingRotation)) = value;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x060000E4 RID: 228 RVA: 0x000074A0 File Offset: 0x000056A0
		// (set) Token: 0x060000E5 RID: 229 RVA: 0x000074C8 File Offset: 0x000056C8
		public unsafe float m_tilingHardness
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_tilingHardness);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_tilingHardness)) = value;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x060000E6 RID: 230 RVA: 0x000074EC File Offset: 0x000056EC
		// (set) Token: 0x060000E7 RID: 231 RVA: 0x00007514 File Offset: 0x00005714
		public unsafe float m_scale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_scale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_scale)) = value;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060000E8 RID: 232 RVA: 0x00007538 File Offset: 0x00005738
		// (set) Token: 0x060000E9 RID: 233 RVA: 0x00007560 File Offset: 0x00005760
		public unsafe float m_surfaceY
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_surfaceY);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_surfaceY)) = value;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060000EA RID: 234 RVA: 0x00007584 File Offset: 0x00005784
		// (set) Token: 0x060000EB RID: 235 RVA: 0x000075AC File Offset: 0x000057AC
		public unsafe float m_surfFadeStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_surfFadeStart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_surfFadeStart)) = value;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060000EC RID: 236 RVA: 0x000075D0 File Offset: 0x000057D0
		// (set) Token: 0x060000ED RID: 237 RVA: 0x000075F8 File Offset: 0x000057F8
		public unsafe float m_surfFadeEnd
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_surfFadeEnd);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_surfFadeEnd)) = value;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000EE RID: 238 RVA: 0x0000761C File Offset: 0x0000581C
		// (set) Token: 0x060000EF RID: 239 RVA: 0x00007644 File Offset: 0x00005844
		public unsafe bool m_useDepthFade
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_useDepthFade);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_useDepthFade)) = value;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x00007668 File Offset: 0x00005868
		// (set) Token: 0x060000F1 RID: 241 RVA: 0x00007690 File Offset: 0x00005890
		public unsafe float m_depthFadeStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_depthFadeStart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_depthFadeStart)) = value;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x000076B4 File Offset: 0x000058B4
		// (set) Token: 0x060000F3 RID: 243 RVA: 0x000076DC File Offset: 0x000058DC
		public unsafe float m_depthFadeEnd
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_depthFadeEnd);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_depthFadeEnd)) = value;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000F4 RID: 244 RVA: 0x00007700 File Offset: 0x00005900
		// (set) Token: 0x060000F5 RID: 245 RVA: 0x00007728 File Offset: 0x00005928
		public unsafe bool m_useDistanceFade
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_useDistanceFade);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_useDistanceFade)) = value;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000F6 RID: 246 RVA: 0x0000774C File Offset: 0x0000594C
		// (set) Token: 0x060000F7 RID: 247 RVA: 0x00007774 File Offset: 0x00005974
		public unsafe float m_distanceFadeStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_distanceFadeStart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_distanceFadeStart)) = value;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000F8 RID: 248 RVA: 0x00007798 File Offset: 0x00005998
		// (set) Token: 0x060000F9 RID: 249 RVA: 0x000077C0 File Offset: 0x000059C0
		public unsafe float m_distanceFadeEnd
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_distanceFadeEnd);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_distanceFadeEnd)) = value;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000FA RID: 250 RVA: 0x000077E4 File Offset: 0x000059E4
		// (set) Token: 0x060000FB RID: 251 RVA: 0x0000780C File Offset: 0x00005A0C
		public unsafe float m_intensity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_intensity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_intensity)) = value;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000FC RID: 252 RVA: 0x00007830 File Offset: 0x00005A30
		// (set) Token: 0x060000FD RID: 253 RVA: 0x00007858 File Offset: 0x00005A58
		public unsafe float m_mainLit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_mainLit);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_mainLit)) = value;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000FE RID: 254 RVA: 0x0000787C File Offset: 0x00005A7C
		// (set) Token: 0x060000FF RID: 255 RVA: 0x000078A4 File Offset: 0x00005AA4
		public unsafe float m_addLit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_addLit);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_addLit)) = value;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000100 RID: 256 RVA: 0x000078C8 File Offset: 0x00005AC8
		// (set) Token: 0x06000101 RID: 257 RVA: 0x000078F0 File Offset: 0x00005AF0
		public unsafe float m_colorShiftU
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_colorShiftU);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_colorShiftU)) = value;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000102 RID: 258 RVA: 0x00007914 File Offset: 0x00005B14
		// (set) Token: 0x06000103 RID: 259 RVA: 0x0000793C File Offset: 0x00005B3C
		public unsafe float m_colorShiftV
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_colorShiftV);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_colorShiftV)) = value;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000104 RID: 260 RVA: 0x00007960 File Offset: 0x00005B60
		// (set) Token: 0x06000105 RID: 261 RVA: 0x00007988 File Offset: 0x00005B88
		public unsafe float m_colorShift
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_colorShift);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_colorShift)) = value;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000106 RID: 262 RVA: 0x000079AC File Offset: 0x00005BAC
		// (set) Token: 0x06000107 RID: 263 RVA: 0x000079D4 File Offset: 0x00005BD4
		public unsafe float m_colorShiftDir
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_colorShiftDir);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_colorShiftDir)) = value;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000108 RID: 264 RVA: 0x000079F8 File Offset: 0x00005BF8
		// (set) Token: 0x06000109 RID: 265 RVA: 0x00007A20 File Offset: 0x00005C20
		public unsafe float m_litSaturation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_litSaturation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_litSaturation)) = value;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600010A RID: 266 RVA: 0x00007A44 File Offset: 0x00005C44
		// (set) Token: 0x0600010B RID: 267 RVA: 0x00007A6C File Offset: 0x00005C6C
		public unsafe bool m_useMultiply
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_useMultiply);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_useMultiply)) = value;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600010C RID: 268 RVA: 0x00007A90 File Offset: 0x00005C90
		// (set) Token: 0x0600010D RID: 269 RVA: 0x00007AB8 File Offset: 0x00005CB8
		public unsafe float m_multiply
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_multiply);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_multiply)) = value;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600010E RID: 270 RVA: 0x00007ADC File Offset: 0x00005CDC
		// (set) Token: 0x0600010F RID: 271 RVA: 0x00007B04 File Offset: 0x00005D04
		public unsafe float m_normalAtten
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_normalAtten);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_normalAtten)) = value;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000110 RID: 272 RVA: 0x00007B28 File Offset: 0x00005D28
		// (set) Token: 0x06000111 RID: 273 RVA: 0x00007B50 File Offset: 0x00005D50
		public unsafe float m_normalAttenRate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_normalAttenRate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_normalAttenRate)) = value;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000112 RID: 274 RVA: 0x00007B74 File Offset: 0x00005D74
		// (set) Token: 0x06000113 RID: 275 RVA: 0x00007B9C File Offset: 0x00005D9C
		public unsafe float m_transparentBackside
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_transparentBackside);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_transparentBackside)) = value;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000114 RID: 276 RVA: 0x00007BC0 File Offset: 0x00005DC0
		// (set) Token: 0x06000115 RID: 277 RVA: 0x00007BE8 File Offset: 0x00005DE8
		public unsafe float m_backsideShadow
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_backsideShadow);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_backsideShadow)) = value;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000116 RID: 278 RVA: 0x00007C0C File Offset: 0x00005E0C
		// (set) Token: 0x06000117 RID: 279 RVA: 0x00007C34 File Offset: 0x00005E34
		public unsafe bool m_receiveShadows
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_receiveShadows);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_receiveShadows)) = value;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000118 RID: 280 RVA: 0x00007C58 File Offset: 0x00005E58
		// (set) Token: 0x06000119 RID: 281 RVA: 0x00007C80 File Offset: 0x00005E80
		public unsafe float m_shadowIntensity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_shadowIntensity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_shadowIntensity)) = value;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600011A RID: 282 RVA: 0x00007CA4 File Offset: 0x00005EA4
		// (set) Token: 0x0600011B RID: 283 RVA: 0x00007CCC File Offset: 0x00005ECC
		public unsafe int m_version
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_version);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_version)) = value;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600011C RID: 284 RVA: 0x00007CF0 File Offset: 0x00005EF0
		// (set) Token: 0x0600011D RID: 285 RVA: 0x00007D18 File Offset: 0x00005F18
		public unsafe bool m_useMainLit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_useMainLit);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_useMainLit)) = value;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600011E RID: 286 RVA: 0x00007D3C File Offset: 0x00005F3C
		// (set) Token: 0x0600011F RID: 287 RVA: 0x00007D64 File Offset: 0x00005F64
		public unsafe bool m_useAddLit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_useAddLit);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_useAddLit)) = value;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000120 RID: 288 RVA: 0x00007D88 File Offset: 0x00005F88
		// (set) Token: 0x06000121 RID: 289 RVA: 0x00007DB0 File Offset: 0x00005FB0
		public unsafe bool m_useCustomFunc
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_useCustomFunc);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_useCustomFunc)) = value;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000122 RID: 290 RVA: 0x00007DD4 File Offset: 0x00005FD4
		// (set) Token: 0x06000123 RID: 291 RVA: 0x00007DFC File Offset: 0x00005FFC
		public unsafe RenderPassEvent m_renderEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_renderEvent);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_renderEvent)) = value;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000124 RID: 292 RVA: 0x00007E20 File Offset: 0x00006020
		// (set) Token: 0x06000125 RID: 293 RVA: 0x00007E48 File Offset: 0x00006048
		public unsafe int m_renderEventAdjust
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_renderEventAdjust);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_renderEventAdjust)) = value;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000126 RID: 294 RVA: 0x00007E6C File Offset: 0x0000606C
		// (set) Token: 0x06000127 RID: 295 RVA: 0x00007E94 File Offset: 0x00006094
		public unsafe int m_stencilRef
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_stencilRef);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_stencilRef)) = value;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000128 RID: 296 RVA: 0x00007EB8 File Offset: 0x000060B8
		// (set) Token: 0x06000129 RID: 297 RVA: 0x00007EE0 File Offset: 0x000060E0
		public unsafe int m_stencilReadMask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_stencilReadMask);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_stencilReadMask)) = value;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600012A RID: 298 RVA: 0x00007F04 File Offset: 0x00006104
		// (set) Token: 0x0600012B RID: 299 RVA: 0x00007F2C File Offset: 0x0000612C
		public unsafe int m_stencilWriteMask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_stencilWriteMask);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_stencilWriteMask)) = value;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x0600012C RID: 300 RVA: 0x00007F50 File Offset: 0x00006150
		// (set) Token: 0x0600012D RID: 301 RVA: 0x00007F78 File Offset: 0x00006178
		public unsafe CompareFunction m_stencilComp
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_stencilComp);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_stencilComp)) = value;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600012E RID: 302 RVA: 0x00007F9C File Offset: 0x0000619C
		// (set) Token: 0x0600012F RID: 303 RVA: 0x00007FC4 File Offset: 0x000061C4
		public unsafe StencilOp m_stencilPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_stencilPass);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_stencilPass)) = value;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000130 RID: 304 RVA: 0x00007FE8 File Offset: 0x000061E8
		// (set) Token: 0x06000131 RID: 305 RVA: 0x00008010 File Offset: 0x00006210
		public unsafe StencilOp m_stencilFail
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_stencilFail);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_stencilFail)) = value;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000132 RID: 306 RVA: 0x00008034 File Offset: 0x00006234
		// (set) Token: 0x06000133 RID: 307 RVA: 0x0000805C File Offset: 0x0000625C
		public unsafe StencilOp m_stencilZFail
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_stencilZFail);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_stencilZFail)) = value;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000134 RID: 308 RVA: 0x00008080 File Offset: 0x00006280
		// (set) Token: 0x06000135 RID: 309 RVA: 0x000080A8 File Offset: 0x000062A8
		public unsafe CullMode m_cullMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_cullMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_cullMode)) = value;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000136 RID: 310 RVA: 0x000080CC File Offset: 0x000062CC
		// (set) Token: 0x06000137 RID: 311 RVA: 0x000080F4 File Offset: 0x000062F4
		public unsafe bool m_zWriteMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_zWriteMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_zWriteMode)) = value;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000138 RID: 312 RVA: 0x00008118 File Offset: 0x00006318
		// (set) Token: 0x06000139 RID: 313 RVA: 0x00008140 File Offset: 0x00006340
		public unsafe CompareFunction m_zTestMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_zTestMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_zTestMode)) = value;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600013A RID: 314 RVA: 0x00008164 File Offset: 0x00006364
		// (set) Token: 0x0600013B RID: 315 RVA: 0x0000818C File Offset: 0x0000638C
		public unsafe float m_depthOffsetFactor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_depthOffsetFactor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_depthOffsetFactor)) = value;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600013C RID: 316 RVA: 0x000081B0 File Offset: 0x000063B0
		// (set) Token: 0x0600013D RID: 317 RVA: 0x000081D8 File Offset: 0x000063D8
		public unsafe float m_depthOffsetUnits
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_depthOffsetUnits);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_depthOffsetUnits)) = value;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600013E RID: 318 RVA: 0x000081FC File Offset: 0x000063FC
		// (set) Token: 0x0600013F RID: 319 RVA: 0x00008230 File Offset: 0x00006430
		public unsafe Shader m_shader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_shader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_shader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000140 RID: 320 RVA: 0x00008258 File Offset: 0x00006458
		// (set) Token: 0x06000141 RID: 321 RVA: 0x0000828C File Offset: 0x0000648C
		public unsafe Texture m_noTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_noTexture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr_m_noTexture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000142 RID: 322 RVA: 0x000082B4 File Offset: 0x000064B4
		// (set) Token: 0x06000143 RID: 323 RVA: 0x000082DC File Offset: 0x000064DC
		public unsafe bool _needUpdateMat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr__needUpdateMat);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr__needUpdateMat)) = value;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000144 RID: 324 RVA: 0x00008300 File Offset: 0x00006500
		// (set) Token: 0x06000145 RID: 325 RVA: 0x00008334 File Offset: 0x00006534
		public unsafe Material __mat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr___mat);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr___mat), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000146 RID: 326 RVA: 0x0000835C File Offset: 0x0000655C
		// (set) Token: 0x06000147 RID: 327 RVA: 0x00008387 File Offset: 0x00006587
		public unsafe static WaterCausticsEffect s_nextSync
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.NativeFieldInfoPtr_s_nextSync, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WaterCausticsEffect>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.NativeFieldInfoPtr_s_nextSync, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000148 RID: 328 RVA: 0x0000839C File Offset: 0x0000659C
		// (set) Token: 0x06000149 RID: 329 RVA: 0x000083C7 File Offset: 0x000065C7
		public unsafe static WaterCausticsEffect s_lastSync
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.NativeFieldInfoPtr_s_lastSync, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WaterCausticsEffect>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.NativeFieldInfoPtr_s_lastSync, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600014A RID: 330 RVA: 0x000083DC File Offset: 0x000065DC
		// (set) Token: 0x0600014B RID: 331 RVA: 0x00008410 File Offset: 0x00006610
		public unsafe WaterCausticsEffect.WCEEachMeshPass _eachMeshPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr__eachMeshPass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WaterCausticsEffect.WCEEachMeshPass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr__eachMeshPass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600014C RID: 332 RVA: 0x00008438 File Offset: 0x00006638
		// (set) Token: 0x0600014D RID: 333 RVA: 0x0000846C File Offset: 0x0000666C
		public unsafe WaterCausticsEffect.WCEAtOncePass _atOncePass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr__atOncePass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WaterCausticsEffect.WCEAtOncePass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr__atOncePass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x0600014E RID: 334 RVA: 0x00008494 File Offset: 0x00006694
		// (set) Token: 0x0600014F RID: 335 RVA: 0x000084C8 File Offset: 0x000066C8
		public unsafe Il2CppStructArray<Vector3> _points
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr__points);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr__points), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000150 RID: 336 RVA: 0x000084F0 File Offset: 0x000066F0
		// (set) Token: 0x06000151 RID: 337 RVA: 0x00008524 File Offset: 0x00006724
		public unsafe Il2CppStructArray<Plane> _planes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr__planes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Plane>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr__planes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000152 RID: 338 RVA: 0x0000854C File Offset: 0x0000674C
		// (set) Token: 0x06000153 RID: 339 RVA: 0x00008580 File Offset: 0x00006780
		public unsafe AtOnce _atOnce
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr__atOnce);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AtOnce>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.NativeFieldInfoPtr__atOnce), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000014 RID: 20
		private static readonly IntPtr NativeFieldInfoPtr__texChannelVec;

		// Token: 0x04000015 RID: 21
		private static readonly IntPtr NativeFieldInfoPtr_SYS_OPAQUE_TEX_EVENT;

		// Token: 0x04000016 RID: 22
		private static readonly IntPtr NativeFieldInfoPtr_RENDER_EVENT;

		// Token: 0x04000017 RID: 23
		private static readonly IntPtr NativeFieldInfoPtr_RENDER_EVENT_ADJ;

		// Token: 0x04000018 RID: 24
		private static readonly IntPtr NativeFieldInfoPtr_m_method;

		// Token: 0x04000019 RID: 25
		private static readonly IntPtr NativeFieldInfoPtr_m_normalSrc;

		// Token: 0x0400001A RID: 26
		private static readonly IntPtr NativeFieldInfoPtr_m_debugInfo;

		// Token: 0x0400001B RID: 27
		private static readonly IntPtr NativeFieldInfoPtr_m_debugMode;

		// Token: 0x0400001C RID: 28
		private static readonly IntPtr NativeFieldInfoPtr_m_renderLayerMask;

		// Token: 0x0400001D RID: 29
		private static readonly IntPtr NativeFieldInfoPtr_m_layerMask;

		// Token: 0x0400001E RID: 30
		private static readonly IntPtr NativeFieldInfoPtr_m_clipOutside;

		// Token: 0x0400001F RID: 31
		private static readonly IntPtr NativeFieldInfoPtr_m_useImageMask;

		// Token: 0x04000020 RID: 32
		private static readonly IntPtr NativeFieldInfoPtr_m_imageMaskTexture;

		// Token: 0x04000021 RID: 33
		private static readonly IntPtr NativeFieldInfoPtr_m_texture;

		// Token: 0x04000022 RID: 34
		private static readonly IntPtr NativeFieldInfoPtr_m_textureChannel;

		// Token: 0x04000023 RID: 35
		private static readonly IntPtr NativeFieldInfoPtr_m_textureRotation;

		// Token: 0x04000024 RID: 36
		private static readonly IntPtr NativeFieldInfoPtr_m_texRotSinCos;

		// Token: 0x04000025 RID: 37
		private static readonly IntPtr NativeFieldInfoPtr_m_useRandomTiling;

		// Token: 0x04000026 RID: 38
		private static readonly IntPtr NativeFieldInfoPtr_m_tilingSeed;

		// Token: 0x04000027 RID: 39
		private static readonly IntPtr NativeFieldInfoPtr_m_tilingRotation;

		// Token: 0x04000028 RID: 40
		private static readonly IntPtr NativeFieldInfoPtr_m_tilingHardness;

		// Token: 0x04000029 RID: 41
		private static readonly IntPtr NativeFieldInfoPtr_m_scale;

		// Token: 0x0400002A RID: 42
		private static readonly IntPtr NativeFieldInfoPtr_m_surfaceY;

		// Token: 0x0400002B RID: 43
		private static readonly IntPtr NativeFieldInfoPtr_m_surfFadeStart;

		// Token: 0x0400002C RID: 44
		private static readonly IntPtr NativeFieldInfoPtr_m_surfFadeEnd;

		// Token: 0x0400002D RID: 45
		private static readonly IntPtr NativeFieldInfoPtr_m_useDepthFade;

		// Token: 0x0400002E RID: 46
		private static readonly IntPtr NativeFieldInfoPtr_m_depthFadeStart;

		// Token: 0x0400002F RID: 47
		private static readonly IntPtr NativeFieldInfoPtr_m_depthFadeEnd;

		// Token: 0x04000030 RID: 48
		private static readonly IntPtr NativeFieldInfoPtr_m_useDistanceFade;

		// Token: 0x04000031 RID: 49
		private static readonly IntPtr NativeFieldInfoPtr_m_distanceFadeStart;

		// Token: 0x04000032 RID: 50
		private static readonly IntPtr NativeFieldInfoPtr_m_distanceFadeEnd;

		// Token: 0x04000033 RID: 51
		private static readonly IntPtr NativeFieldInfoPtr_m_intensity;

		// Token: 0x04000034 RID: 52
		private static readonly IntPtr NativeFieldInfoPtr_m_mainLit;

		// Token: 0x04000035 RID: 53
		private static readonly IntPtr NativeFieldInfoPtr_m_addLit;

		// Token: 0x04000036 RID: 54
		private static readonly IntPtr NativeFieldInfoPtr_m_colorShiftU;

		// Token: 0x04000037 RID: 55
		private static readonly IntPtr NativeFieldInfoPtr_m_colorShiftV;

		// Token: 0x04000038 RID: 56
		private static readonly IntPtr NativeFieldInfoPtr_m_colorShift;

		// Token: 0x04000039 RID: 57
		private static readonly IntPtr NativeFieldInfoPtr_m_colorShiftDir;

		// Token: 0x0400003A RID: 58
		private static readonly IntPtr NativeFieldInfoPtr_m_litSaturation;

		// Token: 0x0400003B RID: 59
		private static readonly IntPtr NativeFieldInfoPtr_m_useMultiply;

		// Token: 0x0400003C RID: 60
		private static readonly IntPtr NativeFieldInfoPtr_m_multiply;

		// Token: 0x0400003D RID: 61
		private static readonly IntPtr NativeFieldInfoPtr_m_normalAtten;

		// Token: 0x0400003E RID: 62
		private static readonly IntPtr NativeFieldInfoPtr_m_normalAttenRate;

		// Token: 0x0400003F RID: 63
		private static readonly IntPtr NativeFieldInfoPtr_m_transparentBackside;

		// Token: 0x04000040 RID: 64
		private static readonly IntPtr NativeFieldInfoPtr_m_backsideShadow;

		// Token: 0x04000041 RID: 65
		private static readonly IntPtr NativeFieldInfoPtr_m_receiveShadows;

		// Token: 0x04000042 RID: 66
		private static readonly IntPtr NativeFieldInfoPtr_m_shadowIntensity;

		// Token: 0x04000043 RID: 67
		private static readonly IntPtr NativeFieldInfoPtr_m_version;

		// Token: 0x04000044 RID: 68
		private static readonly IntPtr NativeFieldInfoPtr_m_useMainLit;

		// Token: 0x04000045 RID: 69
		private static readonly IntPtr NativeFieldInfoPtr_m_useAddLit;

		// Token: 0x04000046 RID: 70
		private static readonly IntPtr NativeFieldInfoPtr_m_useCustomFunc;

		// Token: 0x04000047 RID: 71
		private static readonly IntPtr NativeFieldInfoPtr_m_renderEvent;

		// Token: 0x04000048 RID: 72
		private static readonly IntPtr NativeFieldInfoPtr_m_renderEventAdjust;

		// Token: 0x04000049 RID: 73
		private static readonly IntPtr NativeFieldInfoPtr_m_stencilRef;

		// Token: 0x0400004A RID: 74
		private static readonly IntPtr NativeFieldInfoPtr_m_stencilReadMask;

		// Token: 0x0400004B RID: 75
		private static readonly IntPtr NativeFieldInfoPtr_m_stencilWriteMask;

		// Token: 0x0400004C RID: 76
		private static readonly IntPtr NativeFieldInfoPtr_m_stencilComp;

		// Token: 0x0400004D RID: 77
		private static readonly IntPtr NativeFieldInfoPtr_m_stencilPass;

		// Token: 0x0400004E RID: 78
		private static readonly IntPtr NativeFieldInfoPtr_m_stencilFail;

		// Token: 0x0400004F RID: 79
		private static readonly IntPtr NativeFieldInfoPtr_m_stencilZFail;

		// Token: 0x04000050 RID: 80
		private static readonly IntPtr NativeFieldInfoPtr_m_cullMode;

		// Token: 0x04000051 RID: 81
		private static readonly IntPtr NativeFieldInfoPtr_m_zWriteMode;

		// Token: 0x04000052 RID: 82
		private static readonly IntPtr NativeFieldInfoPtr_m_zTestMode;

		// Token: 0x04000053 RID: 83
		private static readonly IntPtr NativeFieldInfoPtr_m_depthOffsetFactor;

		// Token: 0x04000054 RID: 84
		private static readonly IntPtr NativeFieldInfoPtr_m_depthOffsetUnits;

		// Token: 0x04000055 RID: 85
		private static readonly IntPtr NativeFieldInfoPtr_m_shader;

		// Token: 0x04000056 RID: 86
		private static readonly IntPtr NativeFieldInfoPtr_m_noTexture;

		// Token: 0x04000057 RID: 87
		private static readonly IntPtr NativeFieldInfoPtr__needUpdateMat;

		// Token: 0x04000058 RID: 88
		private static readonly IntPtr NativeFieldInfoPtr___mat;

		// Token: 0x04000059 RID: 89
		private static readonly IntPtr NativeFieldInfoPtr_s_nextSync;

		// Token: 0x0400005A RID: 90
		private static readonly IntPtr NativeFieldInfoPtr_s_lastSync;

		// Token: 0x0400005B RID: 91
		private static readonly IntPtr NativeFieldInfoPtr__eachMeshPass;

		// Token: 0x0400005C RID: 92
		private static readonly IntPtr NativeFieldInfoPtr__atOncePass;

		// Token: 0x0400005D RID: 93
		private static readonly IntPtr NativeFieldInfoPtr__points;

		// Token: 0x0400005E RID: 94
		private static readonly IntPtr NativeFieldInfoPtr__planes;

		// Token: 0x0400005F RID: 95
		private static readonly IntPtr NativeFieldInfoPtr__atOnce;

		// Token: 0x04000060 RID: 96
		private static readonly IntPtr NativeMethodInfoPtr_get_eventAdjusted_Private_get_RenderPassEvent_0;

		// Token: 0x04000061 RID: 97
		private static readonly IntPtr NativeMethodInfoPtr_get_existOpaqueTex_Private_get_Boolean_0;

		// Token: 0x04000062 RID: 98
		private static readonly IntPtr NativeMethodInfoPtr_get_useBlendMultiply_Private_get_Boolean_0;

		// Token: 0x04000063 RID: 99
		private static readonly IntPtr NativeMethodInfoPtr_get_multiplyByTex_Private_get_Single_0;

		// Token: 0x04000064 RID: 100
		private static readonly IntPtr NativeMethodInfoPtr_get_multiplyRaw_Private_get_Single_0;

		// Token: 0x04000065 RID: 101
		private static readonly IntPtr NativeMethodInfoPtr_calcColorShiftVec_Private_Vector2_0;

		// Token: 0x04000066 RID: 102
		private static readonly IntPtr NativeMethodInfoPtr_get_finalMainLit_Private_get_Single_0;

		// Token: 0x04000067 RID: 103
		private static readonly IntPtr NativeMethodInfoPtr_get_finalAddLit_Private_get_Single_0;

		// Token: 0x04000068 RID: 104
		private static readonly IntPtr NativeMethodInfoPtr_get_isIntensityZero_Private_get_Boolean_0;

		// Token: 0x04000069 RID: 105
		private static readonly IntPtr NativeMethodInfoPtr_get_useClipOutside_Private_get_Boolean_0;

		// Token: 0x0400006A RID: 106
		private static readonly IntPtr NativeMethodInfoPtr_setValAndNeedSetMat_Private_Void_byref_T_T_0;

		// Token: 0x0400006B RID: 107
		private static readonly IntPtr NativeMethodInfoPtr_get_method_Public_get_Method_0;

		// Token: 0x0400006C RID: 108
		private static readonly IntPtr NativeMethodInfoPtr_set_method_Public_set_Void_Method_0;

		// Token: 0x0400006D RID: 109
		private static readonly IntPtr NativeMethodInfoPtr_get_normalSrc_Public_get_NormalSrc_0;

		// Token: 0x0400006E RID: 110
		private static readonly IntPtr NativeMethodInfoPtr_set_normalSrc_Public_set_Void_NormalSrc_0;

		// Token: 0x0400006F RID: 111
		private static readonly IntPtr NativeMethodInfoPtr_get_debugInfo_Public_get_Boolean_0;

		// Token: 0x04000070 RID: 112
		private static readonly IntPtr NativeMethodInfoPtr_set_debugInfo_Public_set_Void_Boolean_0;

		// Token: 0x04000071 RID: 113
		private static readonly IntPtr NativeMethodInfoPtr_get_debugMode_Public_get_DebugMode_0;

		// Token: 0x04000072 RID: 114
		private static readonly IntPtr NativeMethodInfoPtr_set_debugMode_Public_set_Void_DebugMode_0;

		// Token: 0x04000073 RID: 115
		private static readonly IntPtr NativeMethodInfoPtr_get_renderingLayerMask_Public_get_UInt32_0;

		// Token: 0x04000074 RID: 116
		private static readonly IntPtr NativeMethodInfoPtr_set_renderingLayerMask_Public_set_Void_UInt32_0;

		// Token: 0x04000075 RID: 117
		private static readonly IntPtr NativeMethodInfoPtr_get_layerMask_Public_get_LayerMask_0;

		// Token: 0x04000076 RID: 118
		private static readonly IntPtr NativeMethodInfoPtr_set_layerMask_Public_set_Void_LayerMask_0;

		// Token: 0x04000077 RID: 119
		private static readonly IntPtr NativeMethodInfoPtr_get_clipOutside_Public_get_Boolean_0;

		// Token: 0x04000078 RID: 120
		private static readonly IntPtr NativeMethodInfoPtr_set_clipOutside_Public_set_Void_Boolean_0;

		// Token: 0x04000079 RID: 121
		private static readonly IntPtr NativeMethodInfoPtr_get_texture_Public_get_Texture_0;

		// Token: 0x0400007A RID: 122
		private static readonly IntPtr NativeMethodInfoPtr_set_texture_Public_set_Void_Texture_0;

		// Token: 0x0400007B RID: 123
		private static readonly IntPtr NativeMethodInfoPtr_get_textureChannel_Public_get_TexChannel_0;

		// Token: 0x0400007C RID: 124
		private static readonly IntPtr NativeMethodInfoPtr_set_textureChannel_Public_set_Void_TexChannel_0;

		// Token: 0x0400007D RID: 125
		private static readonly IntPtr NativeMethodInfoPtr_get_textureRotation_Public_get_Single_0;

		// Token: 0x0400007E RID: 126
		private static readonly IntPtr NativeMethodInfoPtr_set_textureRotation_Public_set_Void_Single_0;

		// Token: 0x0400007F RID: 127
		private static readonly IntPtr NativeMethodInfoPtr_get_useRandomTiling_Public_get_Boolean_0;

		// Token: 0x04000080 RID: 128
		private static readonly IntPtr NativeMethodInfoPtr_set_useRandomTiling_Public_set_Void_Boolean_0;

		// Token: 0x04000081 RID: 129
		private static readonly IntPtr NativeMethodInfoPtr_get_tilingSeed_Public_get_Int32_0;

		// Token: 0x04000082 RID: 130
		private static readonly IntPtr NativeMethodInfoPtr_set_tilingSeed_Public_set_Void_Int32_0;

		// Token: 0x04000083 RID: 131
		private static readonly IntPtr NativeMethodInfoPtr_get_tilingRotation_Public_get_Single_0;

		// Token: 0x04000084 RID: 132
		private static readonly IntPtr NativeMethodInfoPtr_set_tilingRotation_Public_set_Void_Single_0;

		// Token: 0x04000085 RID: 133
		private static readonly IntPtr NativeMethodInfoPtr_get_tilingHardness_Public_get_Single_0;

		// Token: 0x04000086 RID: 134
		private static readonly IntPtr NativeMethodInfoPtr_set_tilingHardness_Public_set_Void_Single_0;

		// Token: 0x04000087 RID: 135
		private static readonly IntPtr NativeMethodInfoPtr_get_intensity_Public_get_Single_0;

		// Token: 0x04000088 RID: 136
		private static readonly IntPtr NativeMethodInfoPtr_set_intensity_Public_set_Void_Single_0;

		// Token: 0x04000089 RID: 137
		private static readonly IntPtr NativeMethodInfoPtr_get_mainLightIntensity_Public_get_Single_0;

		// Token: 0x0400008A RID: 138
		private static readonly IntPtr NativeMethodInfoPtr_set_mainLightIntensity_Public_set_Void_Single_0;

		// Token: 0x0400008B RID: 139
		private static readonly IntPtr NativeMethodInfoPtr_get_additionalLightsIntensity_Public_get_Single_0;

		// Token: 0x0400008C RID: 140
		private static readonly IntPtr NativeMethodInfoPtr_set_additionalLightsIntensity_Public_set_Void_Single_0;

		// Token: 0x0400008D RID: 141
		private static readonly IntPtr NativeMethodInfoPtr_get_scale_Public_get_Single_0;

		// Token: 0x0400008E RID: 142
		private static readonly IntPtr NativeMethodInfoPtr_set_scale_Public_set_Void_Single_0;

		// Token: 0x0400008F RID: 143
		private static readonly IntPtr NativeMethodInfoPtr_get_colorShift_Public_get_Single_0;

		// Token: 0x04000090 RID: 144
		private static readonly IntPtr NativeMethodInfoPtr_set_colorShift_Public_set_Void_Single_0;

		// Token: 0x04000091 RID: 145
		private static readonly IntPtr NativeMethodInfoPtr_get_colorShiftDirection_Public_get_Single_0;

		// Token: 0x04000092 RID: 146
		private static readonly IntPtr NativeMethodInfoPtr_set_colorShiftDirection_Public_set_Void_Single_0;

		// Token: 0x04000093 RID: 147
		private static readonly IntPtr NativeMethodInfoPtr_get_surfaceY_Public_get_Single_0;

		// Token: 0x04000094 RID: 148
		private static readonly IntPtr NativeMethodInfoPtr_set_surfaceY_Public_set_Void_Single_0;

		// Token: 0x04000095 RID: 149
		private static readonly IntPtr NativeMethodInfoPtr_get_surfaceFadeStart_Public_get_Single_0;

		// Token: 0x04000096 RID: 150
		private static readonly IntPtr NativeMethodInfoPtr_set_surfaceFadeStart_Public_set_Void_Single_0;

		// Token: 0x04000097 RID: 151
		private static readonly IntPtr NativeMethodInfoPtr_get_surfaceFadeEnd_Public_get_Single_0;

		// Token: 0x04000098 RID: 152
		private static readonly IntPtr NativeMethodInfoPtr_set_surfaceFadeEnd_Public_set_Void_Single_0;

		// Token: 0x04000099 RID: 153
		private static readonly IntPtr NativeMethodInfoPtr_get_useDepthFade_Public_get_Boolean_0;

		// Token: 0x0400009A RID: 154
		private static readonly IntPtr NativeMethodInfoPtr_set_useDepthFade_Public_set_Void_Boolean_0;

		// Token: 0x0400009B RID: 155
		private static readonly IntPtr NativeMethodInfoPtr_get_depthAttenStart_Public_get_Single_0;

		// Token: 0x0400009C RID: 156
		private static readonly IntPtr NativeMethodInfoPtr_set_depthAttenStart_Public_set_Void_Single_0;

		// Token: 0x0400009D RID: 157
		private static readonly IntPtr NativeMethodInfoPtr_get_depthAttenEnd_Public_get_Single_0;

		// Token: 0x0400009E RID: 158
		private static readonly IntPtr NativeMethodInfoPtr_set_depthAttenEnd_Public_set_Void_Single_0;

		// Token: 0x0400009F RID: 159
		private static readonly IntPtr NativeMethodInfoPtr_get_useDistanceAtten_Public_get_Boolean_0;

		// Token: 0x040000A0 RID: 160
		private static readonly IntPtr NativeMethodInfoPtr_set_useDistanceAtten_Public_set_Void_Boolean_0;

		// Token: 0x040000A1 RID: 161
		private static readonly IntPtr NativeMethodInfoPtr_get_distanceAttenStart_Public_get_Single_0;

		// Token: 0x040000A2 RID: 162
		private static readonly IntPtr NativeMethodInfoPtr_set_distanceAttenStart_Public_set_Void_Single_0;

		// Token: 0x040000A3 RID: 163
		private static readonly IntPtr NativeMethodInfoPtr_get_distanceAttenEnd_Public_get_Single_0;

		// Token: 0x040000A4 RID: 164
		private static readonly IntPtr NativeMethodInfoPtr_set_distanceAttenEnd_Public_set_Void_Single_0;

		// Token: 0x040000A5 RID: 165
		private static readonly IntPtr NativeMethodInfoPtr_get_lightSaturation_Public_get_Single_0;

		// Token: 0x040000A6 RID: 166
		private static readonly IntPtr NativeMethodInfoPtr_set_lightSaturation_Public_set_Void_Single_0;

		// Token: 0x040000A7 RID: 167
		private static readonly IntPtr NativeMethodInfoPtr_get_receiveShadows_Public_get_Boolean_0;

		// Token: 0x040000A8 RID: 168
		private static readonly IntPtr NativeMethodInfoPtr_set_receiveShadows_Public_set_Void_Boolean_0;

		// Token: 0x040000A9 RID: 169
		private static readonly IntPtr NativeMethodInfoPtr_get_shadowIntensity_Public_get_Single_0;

		// Token: 0x040000AA RID: 170
		private static readonly IntPtr NativeMethodInfoPtr_set_shadowIntensity_Public_set_Void_Single_0;

		// Token: 0x040000AB RID: 171
		private static readonly IntPtr NativeMethodInfoPtr_get_useMainLight_Public_get_Boolean_0;

		// Token: 0x040000AC RID: 172
		private static readonly IntPtr NativeMethodInfoPtr_set_useMainLight_Public_set_Void_Boolean_0;

		// Token: 0x040000AD RID: 173
		private static readonly IntPtr NativeMethodInfoPtr_get_useAdditionalLights_Public_get_Boolean_0;

		// Token: 0x040000AE RID: 174
		private static readonly IntPtr NativeMethodInfoPtr_set_useAdditionalLights_Public_set_Void_Boolean_0;

		// Token: 0x040000AF RID: 175
		private static readonly IntPtr NativeMethodInfoPtr_get_multiplyWithBaseColor_Public_get_Single_0;

		// Token: 0x040000B0 RID: 176
		private static readonly IntPtr NativeMethodInfoPtr_set_multiplyWithBaseColor_Public_set_Void_Single_0;

		// Token: 0x040000B1 RID: 177
		private static readonly IntPtr NativeMethodInfoPtr_get_normalAttenRate_Public_get_Single_0;

		// Token: 0x040000B2 RID: 178
		private static readonly IntPtr NativeMethodInfoPtr_set_normalAttenRate_Public_set_Void_Single_0;

		// Token: 0x040000B3 RID: 179
		private static readonly IntPtr NativeMethodInfoPtr_get_normalAtten_Public_get_Single_0;

		// Token: 0x040000B4 RID: 180
		private static readonly IntPtr NativeMethodInfoPtr_set_normalAtten_Public_set_Void_Single_0;

		// Token: 0x040000B5 RID: 181
		private static readonly IntPtr NativeMethodInfoPtr_get_TransparentBack_Public_get_Single_0;

		// Token: 0x040000B6 RID: 182
		private static readonly IntPtr NativeMethodInfoPtr_set_TransparentBack_Public_set_Void_Single_0;

		// Token: 0x040000B7 RID: 183
		private static readonly IntPtr NativeMethodInfoPtr_get_backsideShadow_Public_get_Single_0;

		// Token: 0x040000B8 RID: 184
		private static readonly IntPtr NativeMethodInfoPtr_set_backsideShadow_Public_set_Void_Single_0;

		// Token: 0x040000B9 RID: 185
		private static readonly IntPtr NativeMethodInfoPtr_get_stencilRef_Public_get_Int32_0;

		// Token: 0x040000BA RID: 186
		private static readonly IntPtr NativeMethodInfoPtr_set_stencilRef_Public_set_Void_Int32_0;

		// Token: 0x040000BB RID: 187
		private static readonly IntPtr NativeMethodInfoPtr_get_stencilReadMask_Public_get_Int32_0;

		// Token: 0x040000BC RID: 188
		private static readonly IntPtr NativeMethodInfoPtr_set_stencilReadMask_Public_set_Void_Int32_0;

		// Token: 0x040000BD RID: 189
		private static readonly IntPtr NativeMethodInfoPtr_get_stencilWriteMask_Public_get_Int32_0;

		// Token: 0x040000BE RID: 190
		private static readonly IntPtr NativeMethodInfoPtr_set_stencilWriteMask_Public_set_Void_Int32_0;

		// Token: 0x040000BF RID: 191
		private static readonly IntPtr NativeMethodInfoPtr_get_stencilComp_Public_get_CompareFunction_0;

		// Token: 0x040000C0 RID: 192
		private static readonly IntPtr NativeMethodInfoPtr_set_stencilComp_Public_set_Void_CompareFunction_0;

		// Token: 0x040000C1 RID: 193
		private static readonly IntPtr NativeMethodInfoPtr_get_stencilPass_Public_get_StencilOp_0;

		// Token: 0x040000C2 RID: 194
		private static readonly IntPtr NativeMethodInfoPtr_set_stencilPass_Public_set_Void_StencilOp_0;

		// Token: 0x040000C3 RID: 195
		private static readonly IntPtr NativeMethodInfoPtr_get_stencilFail_Public_get_StencilOp_0;

		// Token: 0x040000C4 RID: 196
		private static readonly IntPtr NativeMethodInfoPtr_set_stencilFail_Public_set_Void_StencilOp_0;

		// Token: 0x040000C5 RID: 197
		private static readonly IntPtr NativeMethodInfoPtr_get_stencilZFail_Public_get_StencilOp_0;

		// Token: 0x040000C6 RID: 198
		private static readonly IntPtr NativeMethodInfoPtr_set_stencilZFail_Public_set_Void_StencilOp_0;

		// Token: 0x040000C7 RID: 199
		private static readonly IntPtr NativeMethodInfoPtr_get_cullMode_Public_get_CullMode_0;

		// Token: 0x040000C8 RID: 200
		private static readonly IntPtr NativeMethodInfoPtr_set_cullMode_Public_set_Void_CullMode_0;

		// Token: 0x040000C9 RID: 201
		private static readonly IntPtr NativeMethodInfoPtr_get_zWriteMode_Public_get_Boolean_0;

		// Token: 0x040000CA RID: 202
		private static readonly IntPtr NativeMethodInfoPtr_set_zWriteMode_Public_set_Void_Boolean_0;

		// Token: 0x040000CB RID: 203
		private static readonly IntPtr NativeMethodInfoPtr_get_zTestMode_Public_get_CompareFunction_0;

		// Token: 0x040000CC RID: 204
		private static readonly IntPtr NativeMethodInfoPtr_set_zTestMode_Public_set_Void_CompareFunction_0;

		// Token: 0x040000CD RID: 205
		private static readonly IntPtr NativeMethodInfoPtr_get_depthOffsetFactor_Public_get_Single_0;

		// Token: 0x040000CE RID: 206
		private static readonly IntPtr NativeMethodInfoPtr_set_depthOffsetFactor_Public_set_Void_Single_0;

		// Token: 0x040000CF RID: 207
		private static readonly IntPtr NativeMethodInfoPtr_get_depthOffsetUnits_Public_get_Single_0;

		// Token: 0x040000D0 RID: 208
		private static readonly IntPtr NativeMethodInfoPtr_set_depthOffsetUnits_Public_set_Void_Single_0;

		// Token: 0x040000D1 RID: 209
		private static readonly IntPtr NativeMethodInfoPtr_get_useImageMask_Public_get_Boolean_0;

		// Token: 0x040000D2 RID: 210
		private static readonly IntPtr NativeMethodInfoPtr_set_useImageMask_Public_set_Void_Boolean_0;

		// Token: 0x040000D3 RID: 211
		private static readonly IntPtr NativeMethodInfoPtr_get_imageMaskTexture_Public_get_Texture_0;

		// Token: 0x040000D4 RID: 212
		private static readonly IntPtr NativeMethodInfoPtr_set_imageMaskTexture_Public_set_Void_Texture_0;

		// Token: 0x040000D5 RID: 213
		private static readonly IntPtr NativeMethodInfoPtr_get_supportCustomFunction_Public_get_Boolean_0;

		// Token: 0x040000D6 RID: 214
		private static readonly IntPtr NativeMethodInfoPtr_set_supportCustomFunction_Public_set_Void_Boolean_0;

		// Token: 0x040000D7 RID: 215
		private static readonly IntPtr NativeMethodInfoPtr_get_renderEvent_Public_get_RenderPassEvent_0;

		// Token: 0x040000D8 RID: 216
		private static readonly IntPtr NativeMethodInfoPtr_set_renderEvent_Public_set_Void_RenderPassEvent_0;

		// Token: 0x040000D9 RID: 217
		private static readonly IntPtr NativeMethodInfoPtr_get_renderEventAdjust_Public_get_Int32_0;

		// Token: 0x040000DA RID: 218
		private static readonly IntPtr NativeMethodInfoPtr_set_renderEventAdjust_Public_set_Void_Int32_0;

		// Token: 0x040000DB RID: 219
		private static readonly IntPtr NativeMethodInfoPtr_ForceApplyChanges_Public_Void_0;

		// Token: 0x040000DC RID: 220
		private static readonly IntPtr NativeMethodInfoPtr_round2Dec_Private_Static_Single_Single_0;

		// Token: 0x040000DD RID: 221
		private static readonly IntPtr NativeMethodInfoPtr_round2Dec5_Private_Static_Single_Single_0;

		// Token: 0x040000DE RID: 222
		private static readonly IntPtr NativeMethodInfoPtr_wrapAngle180_Private_Static_Single_Single_0;

		// Token: 0x040000DF RID: 223
		private static readonly IntPtr NativeMethodInfoPtr_dirToVec_Private_Static_Vector2_Single_0;

		// Token: 0x040000E0 RID: 224
		private static readonly IntPtr NativeMethodInfoPtr_vecToDir_Private_Static_Single_Vector2_0;

		// Token: 0x040000E1 RID: 225
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Private_Void_0;

		// Token: 0x040000E2 RID: 226
		private static readonly IntPtr NativeMethodInfoPtr_VersionCheck_Internal_Void_0;

		// Token: 0x040000E3 RID: 227
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x040000E4 RID: 228
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x040000E5 RID: 229
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

		// Token: 0x040000E6 RID: 230
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

		// Token: 0x040000E7 RID: 231
		private static readonly IntPtr NativeMethodInfoPtr_destroy_Private_Void_byref_T_0;

		// Token: 0x040000E8 RID: 232
		private static readonly IntPtr NativeMethodInfoPtr_destroy_Private_Void_Object_0;

		// Token: 0x040000E9 RID: 233
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x040000EA RID: 234
		private static readonly IntPtr NativeMethodInfoPtr_LateUpdate_Private_Void_0;

		// Token: 0x040000EB RID: 235
		private static readonly IntPtr NativeMethodInfoPtr_getMat_Private_Material_0;

		// Token: 0x040000EC RID: 236
		private static readonly IntPtr NativeMethodInfoPtr_createMat_Private_Material_Shader_String_0;

		// Token: 0x040000ED RID: 237
		private static readonly IntPtr NativeMethodInfoPtr_calcFadeCoef_Private_Single_Single_0;

		// Token: 0x040000EE RID: 238
		private static readonly IntPtr NativeMethodInfoPtr_updateMaterialValues_Private_Void_0;

		// Token: 0x040000EF RID: 239
		private static readonly IntPtr NativeMethodInfoPtr_setMatKeyword_Private_Void_Material_Boolean_String_0;

		// Token: 0x040000F0 RID: 240
		private static readonly IntPtr NativeMethodInfoPtr_onDisableForCF_Private_Void_0;

		// Token: 0x040000F1 RID: 241
		private static readonly IntPtr NativeMethodInfoPtr_updateForCF_Private_Void_0;

		// Token: 0x040000F2 RID: 242
		private static readonly IntPtr NativeMethodInfoPtr_lateUpdateForCF_Private_Void_0;

		// Token: 0x040000F3 RID: 243
		private static readonly IntPtr NativeMethodInfoPtr_setCustomFunc_Private_Void_0;

		// Token: 0x040000F4 RID: 244
		private static readonly IntPtr NativeMethodInfoPtr_setCFIntensityZero_Private_Void_0;

		// Token: 0x040000F5 RID: 245
		private static readonly IntPtr NativeMethodInfoPtr_setCFIntensity_Private_Void_0;

		// Token: 0x040000F6 RID: 246
		private static readonly IntPtr NativeMethodInfoPtr_tellCustomFuncNeedDraw_Private_Void_Boolean_0;

		// Token: 0x040000F7 RID: 247
		private static readonly IntPtr NativeMethodInfoPtr_onEnableForPass_Private_Void_0;

		// Token: 0x040000F8 RID: 248
		private static readonly IntPtr NativeMethodInfoPtr_onDisableForPass_Private_Void_0;

		// Token: 0x040000F9 RID: 249
		private static readonly IntPtr NativeMethodInfoPtr_enqueuePass_Private_Void_ScriptableRenderer_Camera_0;

		// Token: 0x040000FA RID: 250
		private static readonly IntPtr NativeMethodInfoPtr_insightCheck_Private_Boolean_Camera_0;

		// Token: 0x040000FB RID: 251
		private static readonly IntPtr NativeMethodInfoPtr_checkNeedDraw_Private_Boolean_Camera_0;

		// Token: 0x040000FC RID: 252
		private static readonly IntPtr NativeMethodInfoPtr_get_atOnce_Internal_get_AtOnce_0;

		// Token: 0x040000FD RID: 253
		private static readonly IntPtr NativeMethodInfoPtr_onDestroyForAtOnce_Private_Void_0;

		// Token: 0x040000FE RID: 254
		private static readonly IntPtr NativeMethodInfoPtr_prepAtOnce_Private_Void_0;

		// Token: 0x040000FF RID: 255
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000005 RID: 5
		public class pID : global::Il2CppSystem.Object
		{
			// Token: 0x06000154 RID: 340 RVA: 0x000085A8 File Offset: 0x000067A8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe pID()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.pID.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000155 RID: 341 RVA: 0x000085F4 File Offset: 0x000067F4
			// Note: this type is marked as 'beforefieldinit'.
			static pID()
			{
				Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "pID");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr);
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_CausticsTex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCE_CausticsTex");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_TexChannels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCE_TexChannels");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_TexRotateSinCos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCE_TexRotateSinCos");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_TilingSeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCE_TilingSeed");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_TilingRot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCE_TilingRot");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_TilingHard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCE_TilingHard");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_IntensityMainLit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCE_IntensityMainLit");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_IntensityAddLit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCE_IntensityAddLit");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_Density = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCE_Density");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_ColorShift = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCE_ColorShift");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_SurfaceY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCE_SurfaceY");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_SurfFadeStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCE_SurfFadeStart");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_SurfFadeCoef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCE_SurfFadeCoef");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_DepthFadeStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCE_DepthFadeStart");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_DepthFadeCoef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCE_DepthFadeCoef");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_DistanceFadeStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCE_DistanceFadeStart");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_DistanceFadeCoef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCE_DistanceFadeCoef");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_LitSaturation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCE_LitSaturation");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_MultiplyByTex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCE_MultiplyByTex");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_NormalAtten = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCE_NormalAtten");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_NormalAttenRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCE_NormalAttenRate");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_TransparentBack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCE_TransparentBack");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_BacksideShadow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCE_BacksideShadow");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_ShadowIntensity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCE_ShadowIntensity");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_ImageMaskTex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCE_ImageMaskTex");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_WorldToObjMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCE_WorldToObjMatrix");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_ClipOutside = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCE_ClipOutside");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_UseImageMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCE_UseImageMask");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__StencilRef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_StencilRef");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__StencilReadMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_StencilReadMask");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__StencilWriteMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_StencilWriteMask");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__StencilComp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_StencilComp");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__StencilPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_StencilPass");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__StencilFail = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_StencilFail");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__StencilZFail = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_StencilZFail");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__CullMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_CullMode");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__ZWrite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_ZWrite");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__ZTest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_ZTest");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__OffsetFactor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_OffsetFactor");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__OffsetUnits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_OffsetUnits");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__BlendSrcFactor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_BlendSrcFactor");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__BlendDstFactor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_BlendDstFactor");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_TexChannels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCECF_TexChannels");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_TexRotateSinCos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCECF_TexRotateSinCos");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_TilingSeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCECF_TilingSeed");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_TilingRot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCECF_TilingRot");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_TilingHard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCECF_TilingHard");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_IntensityMainLit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCECF_IntensityMainLit");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_Density = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCECF_Density");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_ColorShift = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCECF_ColorShift");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_SurfaceY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCECF_SurfaceY");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_SurfFadeStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCECF_SurfFadeStart");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_SurfFadeCoef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCECF_SurfFadeCoef");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_DepthFadeStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCECF_DepthFadeStart");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_DepthFadeCoef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCECF_DepthFadeCoef");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_DistanceFadeStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCECF_DistanceFadeStart");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_DistanceFadeCoef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCECF_DistanceFadeCoef");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_LitSaturation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCECF_LitSaturation");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_IntensityAddLit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCECF_IntensityAddLit");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_MultiplyIntensity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCECF_MultiplyIntensity");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_NormalAttenRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCECF_NormalAttenRate");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_NormalAtten = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCECF_NormalAtten");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_TransparentBack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCECF_TransparentBack");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_BacksideShadow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCECF_BacksideShadow");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_ShadowIntensity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCECF_ShadowIntensity");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_WorldToObjMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCECF_WorldToObjMatrix");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_ClipOutside = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCECF_ClipOutside");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_UseImageMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCECF_UseImageMask");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_CausticsTex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCECF_CausticsTex");
				WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_ImageMaskTex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, "_WCECF_ImageMaskTex");
				WaterCausticsEffect.pID.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect.pID>.NativeClassPtr, 100663472);
			}

			// Token: 0x06000156 RID: 342 RVA: 0x00008BAB File Offset: 0x00006DAB
			public pID(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000094 RID: 148
			// (get) Token: 0x06000157 RID: 343 RVA: 0x00008BB4 File Offset: 0x00006DB4
			// (set) Token: 0x06000158 RID: 344 RVA: 0x00008BD2 File Offset: 0x00006DD2
			public unsafe static int _WCE_CausticsTex
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_CausticsTex, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_CausticsTex, (void*)(&value));
				}
			}

			// Token: 0x17000095 RID: 149
			// (get) Token: 0x06000159 RID: 345 RVA: 0x00008BE4 File Offset: 0x00006DE4
			// (set) Token: 0x0600015A RID: 346 RVA: 0x00008C02 File Offset: 0x00006E02
			public unsafe static int _WCE_TexChannels
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_TexChannels, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_TexChannels, (void*)(&value));
				}
			}

			// Token: 0x17000096 RID: 150
			// (get) Token: 0x0600015B RID: 347 RVA: 0x00008C14 File Offset: 0x00006E14
			// (set) Token: 0x0600015C RID: 348 RVA: 0x00008C32 File Offset: 0x00006E32
			public unsafe static int _WCE_TexRotateSinCos
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_TexRotateSinCos, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_TexRotateSinCos, (void*)(&value));
				}
			}

			// Token: 0x17000097 RID: 151
			// (get) Token: 0x0600015D RID: 349 RVA: 0x00008C44 File Offset: 0x00006E44
			// (set) Token: 0x0600015E RID: 350 RVA: 0x00008C62 File Offset: 0x00006E62
			public unsafe static int _WCE_TilingSeed
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_TilingSeed, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_TilingSeed, (void*)(&value));
				}
			}

			// Token: 0x17000098 RID: 152
			// (get) Token: 0x0600015F RID: 351 RVA: 0x00008C74 File Offset: 0x00006E74
			// (set) Token: 0x06000160 RID: 352 RVA: 0x00008C92 File Offset: 0x00006E92
			public unsafe static int _WCE_TilingRot
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_TilingRot, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_TilingRot, (void*)(&value));
				}
			}

			// Token: 0x17000099 RID: 153
			// (get) Token: 0x06000161 RID: 353 RVA: 0x00008CA4 File Offset: 0x00006EA4
			// (set) Token: 0x06000162 RID: 354 RVA: 0x00008CC2 File Offset: 0x00006EC2
			public unsafe static int _WCE_TilingHard
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_TilingHard, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_TilingHard, (void*)(&value));
				}
			}

			// Token: 0x1700009A RID: 154
			// (get) Token: 0x06000163 RID: 355 RVA: 0x00008CD4 File Offset: 0x00006ED4
			// (set) Token: 0x06000164 RID: 356 RVA: 0x00008CF2 File Offset: 0x00006EF2
			public unsafe static int _WCE_IntensityMainLit
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_IntensityMainLit, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_IntensityMainLit, (void*)(&value));
				}
			}

			// Token: 0x1700009B RID: 155
			// (get) Token: 0x06000165 RID: 357 RVA: 0x00008D04 File Offset: 0x00006F04
			// (set) Token: 0x06000166 RID: 358 RVA: 0x00008D22 File Offset: 0x00006F22
			public unsafe static int _WCE_IntensityAddLit
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_IntensityAddLit, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_IntensityAddLit, (void*)(&value));
				}
			}

			// Token: 0x1700009C RID: 156
			// (get) Token: 0x06000167 RID: 359 RVA: 0x00008D34 File Offset: 0x00006F34
			// (set) Token: 0x06000168 RID: 360 RVA: 0x00008D52 File Offset: 0x00006F52
			public unsafe static int _WCE_Density
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_Density, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_Density, (void*)(&value));
				}
			}

			// Token: 0x1700009D RID: 157
			// (get) Token: 0x06000169 RID: 361 RVA: 0x00008D64 File Offset: 0x00006F64
			// (set) Token: 0x0600016A RID: 362 RVA: 0x00008D82 File Offset: 0x00006F82
			public unsafe static int _WCE_ColorShift
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_ColorShift, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_ColorShift, (void*)(&value));
				}
			}

			// Token: 0x1700009E RID: 158
			// (get) Token: 0x0600016B RID: 363 RVA: 0x00008D94 File Offset: 0x00006F94
			// (set) Token: 0x0600016C RID: 364 RVA: 0x00008DB2 File Offset: 0x00006FB2
			public unsafe static int _WCE_SurfaceY
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_SurfaceY, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_SurfaceY, (void*)(&value));
				}
			}

			// Token: 0x1700009F RID: 159
			// (get) Token: 0x0600016D RID: 365 RVA: 0x00008DC4 File Offset: 0x00006FC4
			// (set) Token: 0x0600016E RID: 366 RVA: 0x00008DE2 File Offset: 0x00006FE2
			public unsafe static int _WCE_SurfFadeStart
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_SurfFadeStart, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_SurfFadeStart, (void*)(&value));
				}
			}

			// Token: 0x170000A0 RID: 160
			// (get) Token: 0x0600016F RID: 367 RVA: 0x00008DF4 File Offset: 0x00006FF4
			// (set) Token: 0x06000170 RID: 368 RVA: 0x00008E12 File Offset: 0x00007012
			public unsafe static int _WCE_SurfFadeCoef
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_SurfFadeCoef, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_SurfFadeCoef, (void*)(&value));
				}
			}

			// Token: 0x170000A1 RID: 161
			// (get) Token: 0x06000171 RID: 369 RVA: 0x00008E24 File Offset: 0x00007024
			// (set) Token: 0x06000172 RID: 370 RVA: 0x00008E42 File Offset: 0x00007042
			public unsafe static int _WCE_DepthFadeStart
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_DepthFadeStart, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_DepthFadeStart, (void*)(&value));
				}
			}

			// Token: 0x170000A2 RID: 162
			// (get) Token: 0x06000173 RID: 371 RVA: 0x00008E54 File Offset: 0x00007054
			// (set) Token: 0x06000174 RID: 372 RVA: 0x00008E72 File Offset: 0x00007072
			public unsafe static int _WCE_DepthFadeCoef
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_DepthFadeCoef, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_DepthFadeCoef, (void*)(&value));
				}
			}

			// Token: 0x170000A3 RID: 163
			// (get) Token: 0x06000175 RID: 373 RVA: 0x00008E84 File Offset: 0x00007084
			// (set) Token: 0x06000176 RID: 374 RVA: 0x00008EA2 File Offset: 0x000070A2
			public unsafe static int _WCE_DistanceFadeStart
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_DistanceFadeStart, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_DistanceFadeStart, (void*)(&value));
				}
			}

			// Token: 0x170000A4 RID: 164
			// (get) Token: 0x06000177 RID: 375 RVA: 0x00008EB4 File Offset: 0x000070B4
			// (set) Token: 0x06000178 RID: 376 RVA: 0x00008ED2 File Offset: 0x000070D2
			public unsafe static int _WCE_DistanceFadeCoef
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_DistanceFadeCoef, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_DistanceFadeCoef, (void*)(&value));
				}
			}

			// Token: 0x170000A5 RID: 165
			// (get) Token: 0x06000179 RID: 377 RVA: 0x00008EE4 File Offset: 0x000070E4
			// (set) Token: 0x0600017A RID: 378 RVA: 0x00008F02 File Offset: 0x00007102
			public unsafe static int _WCE_LitSaturation
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_LitSaturation, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_LitSaturation, (void*)(&value));
				}
			}

			// Token: 0x170000A6 RID: 166
			// (get) Token: 0x0600017B RID: 379 RVA: 0x00008F14 File Offset: 0x00007114
			// (set) Token: 0x0600017C RID: 380 RVA: 0x00008F32 File Offset: 0x00007132
			public unsafe static int _WCE_MultiplyByTex
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_MultiplyByTex, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_MultiplyByTex, (void*)(&value));
				}
			}

			// Token: 0x170000A7 RID: 167
			// (get) Token: 0x0600017D RID: 381 RVA: 0x00008F44 File Offset: 0x00007144
			// (set) Token: 0x0600017E RID: 382 RVA: 0x00008F62 File Offset: 0x00007162
			public unsafe static int _WCE_NormalAtten
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_NormalAtten, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_NormalAtten, (void*)(&value));
				}
			}

			// Token: 0x170000A8 RID: 168
			// (get) Token: 0x0600017F RID: 383 RVA: 0x00008F74 File Offset: 0x00007174
			// (set) Token: 0x06000180 RID: 384 RVA: 0x00008F92 File Offset: 0x00007192
			public unsafe static int _WCE_NormalAttenRate
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_NormalAttenRate, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_NormalAttenRate, (void*)(&value));
				}
			}

			// Token: 0x170000A9 RID: 169
			// (get) Token: 0x06000181 RID: 385 RVA: 0x00008FA4 File Offset: 0x000071A4
			// (set) Token: 0x06000182 RID: 386 RVA: 0x00008FC2 File Offset: 0x000071C2
			public unsafe static int _WCE_TransparentBack
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_TransparentBack, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_TransparentBack, (void*)(&value));
				}
			}

			// Token: 0x170000AA RID: 170
			// (get) Token: 0x06000183 RID: 387 RVA: 0x00008FD4 File Offset: 0x000071D4
			// (set) Token: 0x06000184 RID: 388 RVA: 0x00008FF2 File Offset: 0x000071F2
			public unsafe static int _WCE_BacksideShadow
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_BacksideShadow, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_BacksideShadow, (void*)(&value));
				}
			}

			// Token: 0x170000AB RID: 171
			// (get) Token: 0x06000185 RID: 389 RVA: 0x00009004 File Offset: 0x00007204
			// (set) Token: 0x06000186 RID: 390 RVA: 0x00009022 File Offset: 0x00007222
			public unsafe static int _WCE_ShadowIntensity
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_ShadowIntensity, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_ShadowIntensity, (void*)(&value));
				}
			}

			// Token: 0x170000AC RID: 172
			// (get) Token: 0x06000187 RID: 391 RVA: 0x00009034 File Offset: 0x00007234
			// (set) Token: 0x06000188 RID: 392 RVA: 0x00009052 File Offset: 0x00007252
			public unsafe static int _WCE_ImageMaskTex
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_ImageMaskTex, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_ImageMaskTex, (void*)(&value));
				}
			}

			// Token: 0x170000AD RID: 173
			// (get) Token: 0x06000189 RID: 393 RVA: 0x00009064 File Offset: 0x00007264
			// (set) Token: 0x0600018A RID: 394 RVA: 0x00009082 File Offset: 0x00007282
			public unsafe static int _WCE_WorldToObjMatrix
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_WorldToObjMatrix, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_WorldToObjMatrix, (void*)(&value));
				}
			}

			// Token: 0x170000AE RID: 174
			// (get) Token: 0x0600018B RID: 395 RVA: 0x00009094 File Offset: 0x00007294
			// (set) Token: 0x0600018C RID: 396 RVA: 0x000090B2 File Offset: 0x000072B2
			public unsafe static int _WCE_ClipOutside
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_ClipOutside, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_ClipOutside, (void*)(&value));
				}
			}

			// Token: 0x170000AF RID: 175
			// (get) Token: 0x0600018D RID: 397 RVA: 0x000090C4 File Offset: 0x000072C4
			// (set) Token: 0x0600018E RID: 398 RVA: 0x000090E2 File Offset: 0x000072E2
			public unsafe static int _WCE_UseImageMask
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_UseImageMask, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCE_UseImageMask, (void*)(&value));
				}
			}

			// Token: 0x170000B0 RID: 176
			// (get) Token: 0x0600018F RID: 399 RVA: 0x000090F4 File Offset: 0x000072F4
			// (set) Token: 0x06000190 RID: 400 RVA: 0x00009112 File Offset: 0x00007312
			public unsafe static int _StencilRef
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__StencilRef, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__StencilRef, (void*)(&value));
				}
			}

			// Token: 0x170000B1 RID: 177
			// (get) Token: 0x06000191 RID: 401 RVA: 0x00009124 File Offset: 0x00007324
			// (set) Token: 0x06000192 RID: 402 RVA: 0x00009142 File Offset: 0x00007342
			public unsafe static int _StencilReadMask
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__StencilReadMask, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__StencilReadMask, (void*)(&value));
				}
			}

			// Token: 0x170000B2 RID: 178
			// (get) Token: 0x06000193 RID: 403 RVA: 0x00009154 File Offset: 0x00007354
			// (set) Token: 0x06000194 RID: 404 RVA: 0x00009172 File Offset: 0x00007372
			public unsafe static int _StencilWriteMask
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__StencilWriteMask, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__StencilWriteMask, (void*)(&value));
				}
			}

			// Token: 0x170000B3 RID: 179
			// (get) Token: 0x06000195 RID: 405 RVA: 0x00009184 File Offset: 0x00007384
			// (set) Token: 0x06000196 RID: 406 RVA: 0x000091A2 File Offset: 0x000073A2
			public unsafe static int _StencilComp
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__StencilComp, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__StencilComp, (void*)(&value));
				}
			}

			// Token: 0x170000B4 RID: 180
			// (get) Token: 0x06000197 RID: 407 RVA: 0x000091B4 File Offset: 0x000073B4
			// (set) Token: 0x06000198 RID: 408 RVA: 0x000091D2 File Offset: 0x000073D2
			public unsafe static int _StencilPass
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__StencilPass, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__StencilPass, (void*)(&value));
				}
			}

			// Token: 0x170000B5 RID: 181
			// (get) Token: 0x06000199 RID: 409 RVA: 0x000091E4 File Offset: 0x000073E4
			// (set) Token: 0x0600019A RID: 410 RVA: 0x00009202 File Offset: 0x00007402
			public unsafe static int _StencilFail
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__StencilFail, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__StencilFail, (void*)(&value));
				}
			}

			// Token: 0x170000B6 RID: 182
			// (get) Token: 0x0600019B RID: 411 RVA: 0x00009214 File Offset: 0x00007414
			// (set) Token: 0x0600019C RID: 412 RVA: 0x00009232 File Offset: 0x00007432
			public unsafe static int _StencilZFail
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__StencilZFail, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__StencilZFail, (void*)(&value));
				}
			}

			// Token: 0x170000B7 RID: 183
			// (get) Token: 0x0600019D RID: 413 RVA: 0x00009244 File Offset: 0x00007444
			// (set) Token: 0x0600019E RID: 414 RVA: 0x00009262 File Offset: 0x00007462
			public unsafe static int _CullMode
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__CullMode, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__CullMode, (void*)(&value));
				}
			}

			// Token: 0x170000B8 RID: 184
			// (get) Token: 0x0600019F RID: 415 RVA: 0x00009274 File Offset: 0x00007474
			// (set) Token: 0x060001A0 RID: 416 RVA: 0x00009292 File Offset: 0x00007492
			public unsafe static int _ZWrite
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__ZWrite, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__ZWrite, (void*)(&value));
				}
			}

			// Token: 0x170000B9 RID: 185
			// (get) Token: 0x060001A1 RID: 417 RVA: 0x000092A4 File Offset: 0x000074A4
			// (set) Token: 0x060001A2 RID: 418 RVA: 0x000092C2 File Offset: 0x000074C2
			public unsafe static int _ZTest
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__ZTest, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__ZTest, (void*)(&value));
				}
			}

			// Token: 0x170000BA RID: 186
			// (get) Token: 0x060001A3 RID: 419 RVA: 0x000092D4 File Offset: 0x000074D4
			// (set) Token: 0x060001A4 RID: 420 RVA: 0x000092F2 File Offset: 0x000074F2
			public unsafe static int _OffsetFactor
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__OffsetFactor, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__OffsetFactor, (void*)(&value));
				}
			}

			// Token: 0x170000BB RID: 187
			// (get) Token: 0x060001A5 RID: 421 RVA: 0x00009304 File Offset: 0x00007504
			// (set) Token: 0x060001A6 RID: 422 RVA: 0x00009322 File Offset: 0x00007522
			public unsafe static int _OffsetUnits
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__OffsetUnits, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__OffsetUnits, (void*)(&value));
				}
			}

			// Token: 0x170000BC RID: 188
			// (get) Token: 0x060001A7 RID: 423 RVA: 0x00009334 File Offset: 0x00007534
			// (set) Token: 0x060001A8 RID: 424 RVA: 0x00009352 File Offset: 0x00007552
			public unsafe static int _BlendSrcFactor
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__BlendSrcFactor, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__BlendSrcFactor, (void*)(&value));
				}
			}

			// Token: 0x170000BD RID: 189
			// (get) Token: 0x060001A9 RID: 425 RVA: 0x00009364 File Offset: 0x00007564
			// (set) Token: 0x060001AA RID: 426 RVA: 0x00009382 File Offset: 0x00007582
			public unsafe static int _BlendDstFactor
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__BlendDstFactor, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__BlendDstFactor, (void*)(&value));
				}
			}

			// Token: 0x170000BE RID: 190
			// (get) Token: 0x060001AB RID: 427 RVA: 0x00009394 File Offset: 0x00007594
			// (set) Token: 0x060001AC RID: 428 RVA: 0x000093B2 File Offset: 0x000075B2
			public unsafe static int _WCECF_TexChannels
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_TexChannels, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_TexChannels, (void*)(&value));
				}
			}

			// Token: 0x170000BF RID: 191
			// (get) Token: 0x060001AD RID: 429 RVA: 0x000093C4 File Offset: 0x000075C4
			// (set) Token: 0x060001AE RID: 430 RVA: 0x000093E2 File Offset: 0x000075E2
			public unsafe static int _WCECF_TexRotateSinCos
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_TexRotateSinCos, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_TexRotateSinCos, (void*)(&value));
				}
			}

			// Token: 0x170000C0 RID: 192
			// (get) Token: 0x060001AF RID: 431 RVA: 0x000093F4 File Offset: 0x000075F4
			// (set) Token: 0x060001B0 RID: 432 RVA: 0x00009412 File Offset: 0x00007612
			public unsafe static int _WCECF_TilingSeed
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_TilingSeed, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_TilingSeed, (void*)(&value));
				}
			}

			// Token: 0x170000C1 RID: 193
			// (get) Token: 0x060001B1 RID: 433 RVA: 0x00009424 File Offset: 0x00007624
			// (set) Token: 0x060001B2 RID: 434 RVA: 0x00009442 File Offset: 0x00007642
			public unsafe static int _WCECF_TilingRot
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_TilingRot, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_TilingRot, (void*)(&value));
				}
			}

			// Token: 0x170000C2 RID: 194
			// (get) Token: 0x060001B3 RID: 435 RVA: 0x00009454 File Offset: 0x00007654
			// (set) Token: 0x060001B4 RID: 436 RVA: 0x00009472 File Offset: 0x00007672
			public unsafe static int _WCECF_TilingHard
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_TilingHard, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_TilingHard, (void*)(&value));
				}
			}

			// Token: 0x170000C3 RID: 195
			// (get) Token: 0x060001B5 RID: 437 RVA: 0x00009484 File Offset: 0x00007684
			// (set) Token: 0x060001B6 RID: 438 RVA: 0x000094A2 File Offset: 0x000076A2
			public unsafe static int _WCECF_IntensityMainLit
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_IntensityMainLit, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_IntensityMainLit, (void*)(&value));
				}
			}

			// Token: 0x170000C4 RID: 196
			// (get) Token: 0x060001B7 RID: 439 RVA: 0x000094B4 File Offset: 0x000076B4
			// (set) Token: 0x060001B8 RID: 440 RVA: 0x000094D2 File Offset: 0x000076D2
			public unsafe static int _WCECF_Density
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_Density, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_Density, (void*)(&value));
				}
			}

			// Token: 0x170000C5 RID: 197
			// (get) Token: 0x060001B9 RID: 441 RVA: 0x000094E4 File Offset: 0x000076E4
			// (set) Token: 0x060001BA RID: 442 RVA: 0x00009502 File Offset: 0x00007702
			public unsafe static int _WCECF_ColorShift
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_ColorShift, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_ColorShift, (void*)(&value));
				}
			}

			// Token: 0x170000C6 RID: 198
			// (get) Token: 0x060001BB RID: 443 RVA: 0x00009514 File Offset: 0x00007714
			// (set) Token: 0x060001BC RID: 444 RVA: 0x00009532 File Offset: 0x00007732
			public unsafe static int _WCECF_SurfaceY
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_SurfaceY, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_SurfaceY, (void*)(&value));
				}
			}

			// Token: 0x170000C7 RID: 199
			// (get) Token: 0x060001BD RID: 445 RVA: 0x00009544 File Offset: 0x00007744
			// (set) Token: 0x060001BE RID: 446 RVA: 0x00009562 File Offset: 0x00007762
			public unsafe static int _WCECF_SurfFadeStart
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_SurfFadeStart, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_SurfFadeStart, (void*)(&value));
				}
			}

			// Token: 0x170000C8 RID: 200
			// (get) Token: 0x060001BF RID: 447 RVA: 0x00009574 File Offset: 0x00007774
			// (set) Token: 0x060001C0 RID: 448 RVA: 0x00009592 File Offset: 0x00007792
			public unsafe static int _WCECF_SurfFadeCoef
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_SurfFadeCoef, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_SurfFadeCoef, (void*)(&value));
				}
			}

			// Token: 0x170000C9 RID: 201
			// (get) Token: 0x060001C1 RID: 449 RVA: 0x000095A4 File Offset: 0x000077A4
			// (set) Token: 0x060001C2 RID: 450 RVA: 0x000095C2 File Offset: 0x000077C2
			public unsafe static int _WCECF_DepthFadeStart
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_DepthFadeStart, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_DepthFadeStart, (void*)(&value));
				}
			}

			// Token: 0x170000CA RID: 202
			// (get) Token: 0x060001C3 RID: 451 RVA: 0x000095D4 File Offset: 0x000077D4
			// (set) Token: 0x060001C4 RID: 452 RVA: 0x000095F2 File Offset: 0x000077F2
			public unsafe static int _WCECF_DepthFadeCoef
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_DepthFadeCoef, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_DepthFadeCoef, (void*)(&value));
				}
			}

			// Token: 0x170000CB RID: 203
			// (get) Token: 0x060001C5 RID: 453 RVA: 0x00009604 File Offset: 0x00007804
			// (set) Token: 0x060001C6 RID: 454 RVA: 0x00009622 File Offset: 0x00007822
			public unsafe static int _WCECF_DistanceFadeStart
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_DistanceFadeStart, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_DistanceFadeStart, (void*)(&value));
				}
			}

			// Token: 0x170000CC RID: 204
			// (get) Token: 0x060001C7 RID: 455 RVA: 0x00009634 File Offset: 0x00007834
			// (set) Token: 0x060001C8 RID: 456 RVA: 0x00009652 File Offset: 0x00007852
			public unsafe static int _WCECF_DistanceFadeCoef
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_DistanceFadeCoef, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_DistanceFadeCoef, (void*)(&value));
				}
			}

			// Token: 0x170000CD RID: 205
			// (get) Token: 0x060001C9 RID: 457 RVA: 0x00009664 File Offset: 0x00007864
			// (set) Token: 0x060001CA RID: 458 RVA: 0x00009682 File Offset: 0x00007882
			public unsafe static int _WCECF_LitSaturation
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_LitSaturation, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_LitSaturation, (void*)(&value));
				}
			}

			// Token: 0x170000CE RID: 206
			// (get) Token: 0x060001CB RID: 459 RVA: 0x00009694 File Offset: 0x00007894
			// (set) Token: 0x060001CC RID: 460 RVA: 0x000096B2 File Offset: 0x000078B2
			public unsafe static int _WCECF_IntensityAddLit
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_IntensityAddLit, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_IntensityAddLit, (void*)(&value));
				}
			}

			// Token: 0x170000CF RID: 207
			// (get) Token: 0x060001CD RID: 461 RVA: 0x000096C4 File Offset: 0x000078C4
			// (set) Token: 0x060001CE RID: 462 RVA: 0x000096E2 File Offset: 0x000078E2
			public unsafe static int _WCECF_MultiplyIntensity
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_MultiplyIntensity, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_MultiplyIntensity, (void*)(&value));
				}
			}

			// Token: 0x170000D0 RID: 208
			// (get) Token: 0x060001CF RID: 463 RVA: 0x000096F4 File Offset: 0x000078F4
			// (set) Token: 0x060001D0 RID: 464 RVA: 0x00009712 File Offset: 0x00007912
			public unsafe static int _WCECF_NormalAttenRate
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_NormalAttenRate, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_NormalAttenRate, (void*)(&value));
				}
			}

			// Token: 0x170000D1 RID: 209
			// (get) Token: 0x060001D1 RID: 465 RVA: 0x00009724 File Offset: 0x00007924
			// (set) Token: 0x060001D2 RID: 466 RVA: 0x00009742 File Offset: 0x00007942
			public unsafe static int _WCECF_NormalAtten
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_NormalAtten, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_NormalAtten, (void*)(&value));
				}
			}

			// Token: 0x170000D2 RID: 210
			// (get) Token: 0x060001D3 RID: 467 RVA: 0x00009754 File Offset: 0x00007954
			// (set) Token: 0x060001D4 RID: 468 RVA: 0x00009772 File Offset: 0x00007972
			public unsafe static int _WCECF_TransparentBack
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_TransparentBack, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_TransparentBack, (void*)(&value));
				}
			}

			// Token: 0x170000D3 RID: 211
			// (get) Token: 0x060001D5 RID: 469 RVA: 0x00009784 File Offset: 0x00007984
			// (set) Token: 0x060001D6 RID: 470 RVA: 0x000097A2 File Offset: 0x000079A2
			public unsafe static int _WCECF_BacksideShadow
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_BacksideShadow, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_BacksideShadow, (void*)(&value));
				}
			}

			// Token: 0x170000D4 RID: 212
			// (get) Token: 0x060001D7 RID: 471 RVA: 0x000097B4 File Offset: 0x000079B4
			// (set) Token: 0x060001D8 RID: 472 RVA: 0x000097D2 File Offset: 0x000079D2
			public unsafe static int _WCECF_ShadowIntensity
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_ShadowIntensity, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_ShadowIntensity, (void*)(&value));
				}
			}

			// Token: 0x170000D5 RID: 213
			// (get) Token: 0x060001D9 RID: 473 RVA: 0x000097E4 File Offset: 0x000079E4
			// (set) Token: 0x060001DA RID: 474 RVA: 0x00009802 File Offset: 0x00007A02
			public unsafe static int _WCECF_WorldToObjMatrix
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_WorldToObjMatrix, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_WorldToObjMatrix, (void*)(&value));
				}
			}

			// Token: 0x170000D6 RID: 214
			// (get) Token: 0x060001DB RID: 475 RVA: 0x00009814 File Offset: 0x00007A14
			// (set) Token: 0x060001DC RID: 476 RVA: 0x00009832 File Offset: 0x00007A32
			public unsafe static int _WCECF_ClipOutside
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_ClipOutside, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_ClipOutside, (void*)(&value));
				}
			}

			// Token: 0x170000D7 RID: 215
			// (get) Token: 0x060001DD RID: 477 RVA: 0x00009844 File Offset: 0x00007A44
			// (set) Token: 0x060001DE RID: 478 RVA: 0x00009862 File Offset: 0x00007A62
			public unsafe static int _WCECF_UseImageMask
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_UseImageMask, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_UseImageMask, (void*)(&value));
				}
			}

			// Token: 0x170000D8 RID: 216
			// (get) Token: 0x060001DF RID: 479 RVA: 0x00009874 File Offset: 0x00007A74
			// (set) Token: 0x060001E0 RID: 480 RVA: 0x00009892 File Offset: 0x00007A92
			public unsafe static int _WCECF_CausticsTex
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_CausticsTex, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_CausticsTex, (void*)(&value));
				}
			}

			// Token: 0x170000D9 RID: 217
			// (get) Token: 0x060001E1 RID: 481 RVA: 0x000098A4 File Offset: 0x00007AA4
			// (set) Token: 0x060001E2 RID: 482 RVA: 0x000098C2 File Offset: 0x00007AC2
			public unsafe static int _WCECF_ImageMaskTex
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_ImageMaskTex, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.pID.NativeFieldInfoPtr__WCECF_ImageMaskTex, (void*)(&value));
				}
			}

			// Token: 0x04000100 RID: 256
			private static readonly IntPtr NativeFieldInfoPtr__WCE_CausticsTex;

			// Token: 0x04000101 RID: 257
			private static readonly IntPtr NativeFieldInfoPtr__WCE_TexChannels;

			// Token: 0x04000102 RID: 258
			private static readonly IntPtr NativeFieldInfoPtr__WCE_TexRotateSinCos;

			// Token: 0x04000103 RID: 259
			private static readonly IntPtr NativeFieldInfoPtr__WCE_TilingSeed;

			// Token: 0x04000104 RID: 260
			private static readonly IntPtr NativeFieldInfoPtr__WCE_TilingRot;

			// Token: 0x04000105 RID: 261
			private static readonly IntPtr NativeFieldInfoPtr__WCE_TilingHard;

			// Token: 0x04000106 RID: 262
			private static readonly IntPtr NativeFieldInfoPtr__WCE_IntensityMainLit;

			// Token: 0x04000107 RID: 263
			private static readonly IntPtr NativeFieldInfoPtr__WCE_IntensityAddLit;

			// Token: 0x04000108 RID: 264
			private static readonly IntPtr NativeFieldInfoPtr__WCE_Density;

			// Token: 0x04000109 RID: 265
			private static readonly IntPtr NativeFieldInfoPtr__WCE_ColorShift;

			// Token: 0x0400010A RID: 266
			private static readonly IntPtr NativeFieldInfoPtr__WCE_SurfaceY;

			// Token: 0x0400010B RID: 267
			private static readonly IntPtr NativeFieldInfoPtr__WCE_SurfFadeStart;

			// Token: 0x0400010C RID: 268
			private static readonly IntPtr NativeFieldInfoPtr__WCE_SurfFadeCoef;

			// Token: 0x0400010D RID: 269
			private static readonly IntPtr NativeFieldInfoPtr__WCE_DepthFadeStart;

			// Token: 0x0400010E RID: 270
			private static readonly IntPtr NativeFieldInfoPtr__WCE_DepthFadeCoef;

			// Token: 0x0400010F RID: 271
			private static readonly IntPtr NativeFieldInfoPtr__WCE_DistanceFadeStart;

			// Token: 0x04000110 RID: 272
			private static readonly IntPtr NativeFieldInfoPtr__WCE_DistanceFadeCoef;

			// Token: 0x04000111 RID: 273
			private static readonly IntPtr NativeFieldInfoPtr__WCE_LitSaturation;

			// Token: 0x04000112 RID: 274
			private static readonly IntPtr NativeFieldInfoPtr__WCE_MultiplyByTex;

			// Token: 0x04000113 RID: 275
			private static readonly IntPtr NativeFieldInfoPtr__WCE_NormalAtten;

			// Token: 0x04000114 RID: 276
			private static readonly IntPtr NativeFieldInfoPtr__WCE_NormalAttenRate;

			// Token: 0x04000115 RID: 277
			private static readonly IntPtr NativeFieldInfoPtr__WCE_TransparentBack;

			// Token: 0x04000116 RID: 278
			private static readonly IntPtr NativeFieldInfoPtr__WCE_BacksideShadow;

			// Token: 0x04000117 RID: 279
			private static readonly IntPtr NativeFieldInfoPtr__WCE_ShadowIntensity;

			// Token: 0x04000118 RID: 280
			private static readonly IntPtr NativeFieldInfoPtr__WCE_ImageMaskTex;

			// Token: 0x04000119 RID: 281
			private static readonly IntPtr NativeFieldInfoPtr__WCE_WorldToObjMatrix;

			// Token: 0x0400011A RID: 282
			private static readonly IntPtr NativeFieldInfoPtr__WCE_ClipOutside;

			// Token: 0x0400011B RID: 283
			private static readonly IntPtr NativeFieldInfoPtr__WCE_UseImageMask;

			// Token: 0x0400011C RID: 284
			private static readonly IntPtr NativeFieldInfoPtr__StencilRef;

			// Token: 0x0400011D RID: 285
			private static readonly IntPtr NativeFieldInfoPtr__StencilReadMask;

			// Token: 0x0400011E RID: 286
			private static readonly IntPtr NativeFieldInfoPtr__StencilWriteMask;

			// Token: 0x0400011F RID: 287
			private static readonly IntPtr NativeFieldInfoPtr__StencilComp;

			// Token: 0x04000120 RID: 288
			private static readonly IntPtr NativeFieldInfoPtr__StencilPass;

			// Token: 0x04000121 RID: 289
			private static readonly IntPtr NativeFieldInfoPtr__StencilFail;

			// Token: 0x04000122 RID: 290
			private static readonly IntPtr NativeFieldInfoPtr__StencilZFail;

			// Token: 0x04000123 RID: 291
			private static readonly IntPtr NativeFieldInfoPtr__CullMode;

			// Token: 0x04000124 RID: 292
			private static readonly IntPtr NativeFieldInfoPtr__ZWrite;

			// Token: 0x04000125 RID: 293
			private static readonly IntPtr NativeFieldInfoPtr__ZTest;

			// Token: 0x04000126 RID: 294
			private static readonly IntPtr NativeFieldInfoPtr__OffsetFactor;

			// Token: 0x04000127 RID: 295
			private static readonly IntPtr NativeFieldInfoPtr__OffsetUnits;

			// Token: 0x04000128 RID: 296
			private static readonly IntPtr NativeFieldInfoPtr__BlendSrcFactor;

			// Token: 0x04000129 RID: 297
			private static readonly IntPtr NativeFieldInfoPtr__BlendDstFactor;

			// Token: 0x0400012A RID: 298
			private static readonly IntPtr NativeFieldInfoPtr__WCECF_TexChannels;

			// Token: 0x0400012B RID: 299
			private static readonly IntPtr NativeFieldInfoPtr__WCECF_TexRotateSinCos;

			// Token: 0x0400012C RID: 300
			private static readonly IntPtr NativeFieldInfoPtr__WCECF_TilingSeed;

			// Token: 0x0400012D RID: 301
			private static readonly IntPtr NativeFieldInfoPtr__WCECF_TilingRot;

			// Token: 0x0400012E RID: 302
			private static readonly IntPtr NativeFieldInfoPtr__WCECF_TilingHard;

			// Token: 0x0400012F RID: 303
			private static readonly IntPtr NativeFieldInfoPtr__WCECF_IntensityMainLit;

			// Token: 0x04000130 RID: 304
			private static readonly IntPtr NativeFieldInfoPtr__WCECF_Density;

			// Token: 0x04000131 RID: 305
			private static readonly IntPtr NativeFieldInfoPtr__WCECF_ColorShift;

			// Token: 0x04000132 RID: 306
			private static readonly IntPtr NativeFieldInfoPtr__WCECF_SurfaceY;

			// Token: 0x04000133 RID: 307
			private static readonly IntPtr NativeFieldInfoPtr__WCECF_SurfFadeStart;

			// Token: 0x04000134 RID: 308
			private static readonly IntPtr NativeFieldInfoPtr__WCECF_SurfFadeCoef;

			// Token: 0x04000135 RID: 309
			private static readonly IntPtr NativeFieldInfoPtr__WCECF_DepthFadeStart;

			// Token: 0x04000136 RID: 310
			private static readonly IntPtr NativeFieldInfoPtr__WCECF_DepthFadeCoef;

			// Token: 0x04000137 RID: 311
			private static readonly IntPtr NativeFieldInfoPtr__WCECF_DistanceFadeStart;

			// Token: 0x04000138 RID: 312
			private static readonly IntPtr NativeFieldInfoPtr__WCECF_DistanceFadeCoef;

			// Token: 0x04000139 RID: 313
			private static readonly IntPtr NativeFieldInfoPtr__WCECF_LitSaturation;

			// Token: 0x0400013A RID: 314
			private static readonly IntPtr NativeFieldInfoPtr__WCECF_IntensityAddLit;

			// Token: 0x0400013B RID: 315
			private static readonly IntPtr NativeFieldInfoPtr__WCECF_MultiplyIntensity;

			// Token: 0x0400013C RID: 316
			private static readonly IntPtr NativeFieldInfoPtr__WCECF_NormalAttenRate;

			// Token: 0x0400013D RID: 317
			private static readonly IntPtr NativeFieldInfoPtr__WCECF_NormalAtten;

			// Token: 0x0400013E RID: 318
			private static readonly IntPtr NativeFieldInfoPtr__WCECF_TransparentBack;

			// Token: 0x0400013F RID: 319
			private static readonly IntPtr NativeFieldInfoPtr__WCECF_BacksideShadow;

			// Token: 0x04000140 RID: 320
			private static readonly IntPtr NativeFieldInfoPtr__WCECF_ShadowIntensity;

			// Token: 0x04000141 RID: 321
			private static readonly IntPtr NativeFieldInfoPtr__WCECF_WorldToObjMatrix;

			// Token: 0x04000142 RID: 322
			private static readonly IntPtr NativeFieldInfoPtr__WCECF_ClipOutside;

			// Token: 0x04000143 RID: 323
			private static readonly IntPtr NativeFieldInfoPtr__WCECF_UseImageMask;

			// Token: 0x04000144 RID: 324
			private static readonly IntPtr NativeFieldInfoPtr__WCECF_CausticsTex;

			// Token: 0x04000145 RID: 325
			private static readonly IntPtr NativeFieldInfoPtr__WCECF_ImageMaskTex;

			// Token: 0x04000146 RID: 326
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000006 RID: 6
		public class WCEAtOncePass : ScriptableRenderPass
		{
			// Token: 0x060001E3 RID: 483 RVA: 0x000098D4 File Offset: 0x00007AD4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162477, XrefRangeEnd = 1162478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void setRenderEvt(RenderPassEvent v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref v;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.WCEAtOncePass.NativeMethodInfoPtr_setRenderEvt_Private_Void_RenderPassEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060001E4 RID: 484 RVA: 0x00009928 File Offset: 0x00007B28
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162478, XrefRangeEnd = 1162489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe WCEAtOncePass()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WaterCausticsEffect.WCEAtOncePass>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.WCEAtOncePass.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001E5 RID: 485 RVA: 0x00009974 File Offset: 0x00007B74
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162489, XrefRangeEnd = 1162490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Setup(RenderPassEvent evt, bool useNormalTex, bool useOpaqueTex)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref evt;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useNormalTex;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useOpaqueTex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.WCEAtOncePass.NativeMethodInfoPtr_Setup_Internal_Void_RenderPassEvent_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001E6 RID: 486 RVA: 0x000099F0 File Offset: 0x00007BF0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162490, XrefRangeEnd = 1162497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void OnCameraSetup(CommandBuffer cmd, ref RenderingData rendData)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(rendData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WaterCausticsEffect.WCEAtOncePass.NativeMethodInfoPtr_OnCameraSetup_Public_Virtual_Void_CommandBuffer_byref_RenderingData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001E7 RID: 487 RVA: 0x00009A70 File Offset: 0x00007C70
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162497, XrefRangeEnd = 1162536, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void Execute(ScriptableRenderContext context, ref RenderingData rendData)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref context;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(rendData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WaterCausticsEffect.WCEAtOncePass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001E8 RID: 488 RVA: 0x00009AE8 File Offset: 0x00007CE8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162536, XrefRangeEnd = 1162544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void OnCameraCleanup(CommandBuffer cmd)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WaterCausticsEffect.WCEAtOncePass.NativeMethodInfoPtr_OnCameraCleanup_Public_Virtual_Void_CommandBuffer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060001E9 RID: 489 RVA: 0x00009B4C File Offset: 0x00007D4C
			// Note: this type is marked as 'beforefieldinit'.
			static WCEAtOncePass()
			{
				Il2CppClassPointerStore<WaterCausticsEffect.WCEAtOncePass>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "WCEAtOncePass");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WaterCausticsEffect.WCEAtOncePass>.NativeClassPtr);
				WaterCausticsEffect.WCEAtOncePass.NativeFieldInfoPtr__shaderTagId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.WCEAtOncePass>.NativeClassPtr, "_shaderTagId");
				WaterCausticsEffect.WCEAtOncePass.NativeFieldInfoPtr__useNormalTex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.WCEAtOncePass>.NativeClassPtr, "_useNormalTex");
				WaterCausticsEffect.WCEAtOncePass.NativeFieldInfoPtr__useOpaqueTex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.WCEAtOncePass>.NativeClassPtr, "_useOpaqueTex");
				WaterCausticsEffect.WCEAtOncePass.NativeFieldInfoPtr_s_hashSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.WCEAtOncePass>.NativeClassPtr, "s_hashSet");
				WaterCausticsEffect.WCEAtOncePass.NativeFieldInfoPtr___evt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.WCEAtOncePass>.NativeClassPtr, "__evt");
				WaterCausticsEffect.WCEAtOncePass.NativeFieldInfoPtr__queueRange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.WCEAtOncePass>.NativeClassPtr, "_queueRange");
				WaterCausticsEffect.WCEAtOncePass.NativeMethodInfoPtr_setRenderEvt_Private_Void_RenderPassEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect.WCEAtOncePass>.NativeClassPtr, 100663474);
				WaterCausticsEffect.WCEAtOncePass.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect.WCEAtOncePass>.NativeClassPtr, 100663475);
				WaterCausticsEffect.WCEAtOncePass.NativeMethodInfoPtr_Setup_Internal_Void_RenderPassEvent_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect.WCEAtOncePass>.NativeClassPtr, 100663476);
				WaterCausticsEffect.WCEAtOncePass.NativeMethodInfoPtr_OnCameraSetup_Public_Virtual_Void_CommandBuffer_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect.WCEAtOncePass>.NativeClassPtr, 100663477);
				WaterCausticsEffect.WCEAtOncePass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect.WCEAtOncePass>.NativeClassPtr, 100663478);
				WaterCausticsEffect.WCEAtOncePass.NativeMethodInfoPtr_OnCameraCleanup_Public_Virtual_Void_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect.WCEAtOncePass>.NativeClassPtr, 100663479);
			}

			// Token: 0x060001EA RID: 490 RVA: 0x00009C67 File Offset: 0x00007E67
			public WCEAtOncePass(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000DA RID: 218
			// (get) Token: 0x060001EB RID: 491 RVA: 0x00009C70 File Offset: 0x00007E70
			// (set) Token: 0x060001EC RID: 492 RVA: 0x00009C98 File Offset: 0x00007E98
			public unsafe ShaderTagId _shaderTagId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.WCEAtOncePass.NativeFieldInfoPtr__shaderTagId);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.WCEAtOncePass.NativeFieldInfoPtr__shaderTagId)) = value;
				}
			}

			// Token: 0x170000DB RID: 219
			// (get) Token: 0x060001ED RID: 493 RVA: 0x00009CBC File Offset: 0x00007EBC
			// (set) Token: 0x060001EE RID: 494 RVA: 0x00009CE4 File Offset: 0x00007EE4
			public unsafe bool _useNormalTex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.WCEAtOncePass.NativeFieldInfoPtr__useNormalTex);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.WCEAtOncePass.NativeFieldInfoPtr__useNormalTex)) = value;
				}
			}

			// Token: 0x170000DC RID: 220
			// (get) Token: 0x060001EF RID: 495 RVA: 0x00009D08 File Offset: 0x00007F08
			// (set) Token: 0x060001F0 RID: 496 RVA: 0x00009D30 File Offset: 0x00007F30
			public unsafe bool _useOpaqueTex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.WCEAtOncePass.NativeFieldInfoPtr__useOpaqueTex);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.WCEAtOncePass.NativeFieldInfoPtr__useOpaqueTex)) = value;
				}
			}

			// Token: 0x170000DD RID: 221
			// (get) Token: 0x060001F1 RID: 497 RVA: 0x00009D54 File Offset: 0x00007F54
			// (set) Token: 0x060001F2 RID: 498 RVA: 0x00009D7F File Offset: 0x00007F7F
			public unsafe static HashSet<RenderPassEvent> s_hashSet
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffect.WCEAtOncePass.NativeFieldInfoPtr_s_hashSet, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<RenderPassEvent>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffect.WCEAtOncePass.NativeFieldInfoPtr_s_hashSet, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000DE RID: 222
			// (get) Token: 0x060001F3 RID: 499 RVA: 0x00009D94 File Offset: 0x00007F94
			// (set) Token: 0x060001F4 RID: 500 RVA: 0x00009DBC File Offset: 0x00007FBC
			public unsafe RenderPassEvent __evt
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.WCEAtOncePass.NativeFieldInfoPtr___evt);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.WCEAtOncePass.NativeFieldInfoPtr___evt)) = value;
				}
			}

			// Token: 0x170000DF RID: 223
			// (get) Token: 0x060001F5 RID: 501 RVA: 0x00009DE0 File Offset: 0x00007FE0
			// (set) Token: 0x060001F6 RID: 502 RVA: 0x00009E08 File Offset: 0x00008008
			public unsafe RenderQueueRange _queueRange
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.WCEAtOncePass.NativeFieldInfoPtr__queueRange);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.WCEAtOncePass.NativeFieldInfoPtr__queueRange)) = value;
				}
			}

			// Token: 0x04000147 RID: 327
			private static readonly IntPtr NativeFieldInfoPtr__shaderTagId;

			// Token: 0x04000148 RID: 328
			private static readonly IntPtr NativeFieldInfoPtr__useNormalTex;

			// Token: 0x04000149 RID: 329
			private static readonly IntPtr NativeFieldInfoPtr__useOpaqueTex;

			// Token: 0x0400014A RID: 330
			private static readonly IntPtr NativeFieldInfoPtr_s_hashSet;

			// Token: 0x0400014B RID: 331
			private static readonly IntPtr NativeFieldInfoPtr___evt;

			// Token: 0x0400014C RID: 332
			private static readonly IntPtr NativeFieldInfoPtr__queueRange;

			// Token: 0x0400014D RID: 333
			private static readonly IntPtr NativeMethodInfoPtr_setRenderEvt_Private_Void_RenderPassEvent_0;

			// Token: 0x0400014E RID: 334
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

			// Token: 0x0400014F RID: 335
			private static readonly IntPtr NativeMethodInfoPtr_Setup_Internal_Void_RenderPassEvent_Boolean_Boolean_0;

			// Token: 0x04000150 RID: 336
			private static readonly IntPtr NativeMethodInfoPtr_OnCameraSetup_Public_Virtual_Void_CommandBuffer_byref_RenderingData_0;

			// Token: 0x04000151 RID: 337
			private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0;

			// Token: 0x04000152 RID: 338
			private static readonly IntPtr NativeMethodInfoPtr_OnCameraCleanup_Public_Virtual_Void_CommandBuffer_0;
		}

		// Token: 0x02000007 RID: 7
		public class WCEEachMeshPass : ScriptableRenderPass
		{
			// Token: 0x060001F7 RID: 503 RVA: 0x00009E2C File Offset: 0x0000802C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162544, XrefRangeEnd = 1162580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe WCEEachMeshPass()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WaterCausticsEffect.WCEEachMeshPass>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.WCEEachMeshPass.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001F8 RID: 504 RVA: 0x00009E78 File Offset: 0x00008078
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162580, XrefRangeEnd = 1162581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Setup(RenderPassEvent evt, Material mat, LayerMask layerMask, bool useOpaqueTex)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref evt;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mat);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerMask;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useOpaqueTex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffect.WCEEachMeshPass.NativeMethodInfoPtr_Setup_Internal_Void_RenderPassEvent_Material_LayerMask_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001F9 RID: 505 RVA: 0x00009F0C File Offset: 0x0000810C
			[CallerCount(0)]
			public unsafe override void OnCameraSetup(CommandBuffer cmd, ref RenderingData rendData)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(rendData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WaterCausticsEffect.WCEEachMeshPass.NativeMethodInfoPtr_OnCameraSetup_Public_Virtual_Void_CommandBuffer_byref_RenderingData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001FA RID: 506 RVA: 0x00009F8C File Offset: 0x0000818C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162581, XrefRangeEnd = 1162621, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void Execute(ScriptableRenderContext context, ref RenderingData rendData)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref context;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(rendData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WaterCausticsEffect.WCEEachMeshPass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001FB RID: 507 RVA: 0x0000A004 File Offset: 0x00008204
			// Note: this type is marked as 'beforefieldinit'.
			static WCEEachMeshPass()
			{
				Il2CppClassPointerStore<WaterCausticsEffect.WCEEachMeshPass>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr, "WCEEachMeshPass");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WaterCausticsEffect.WCEEachMeshPass>.NativeClassPtr);
				WaterCausticsEffect.WCEEachMeshPass.NativeFieldInfoPtr__mat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.WCEEachMeshPass>.NativeClassPtr, "_mat");
				WaterCausticsEffect.WCEEachMeshPass.NativeFieldInfoPtr__shaderTagIds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.WCEEachMeshPass>.NativeClassPtr, "_shaderTagIds");
				WaterCausticsEffect.WCEEachMeshPass.NativeFieldInfoPtr__useOpaqueTex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.WCEEachMeshPass>.NativeClassPtr, "_useOpaqueTex");
				WaterCausticsEffect.WCEEachMeshPass.NativeFieldInfoPtr__layerMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffect.WCEEachMeshPass>.NativeClassPtr, "_layerMask");
				WaterCausticsEffect.WCEEachMeshPass.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect.WCEEachMeshPass>.NativeClassPtr, 100663481);
				WaterCausticsEffect.WCEEachMeshPass.NativeMethodInfoPtr_Setup_Internal_Void_RenderPassEvent_Material_LayerMask_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect.WCEEachMeshPass>.NativeClassPtr, 100663482);
				WaterCausticsEffect.WCEEachMeshPass.NativeMethodInfoPtr_OnCameraSetup_Public_Virtual_Void_CommandBuffer_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect.WCEEachMeshPass>.NativeClassPtr, 100663483);
				WaterCausticsEffect.WCEEachMeshPass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffect.WCEEachMeshPass>.NativeClassPtr, 100663484);
			}

			// Token: 0x060001FC RID: 508 RVA: 0x00009C67 File Offset: 0x00007E67
			public WCEEachMeshPass(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000E0 RID: 224
			// (get) Token: 0x060001FD RID: 509 RVA: 0x0000A0D0 File Offset: 0x000082D0
			// (set) Token: 0x060001FE RID: 510 RVA: 0x0000A104 File Offset: 0x00008304
			public unsafe Material _mat
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.WCEEachMeshPass.NativeFieldInfoPtr__mat);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.WCEEachMeshPass.NativeFieldInfoPtr__mat), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000E1 RID: 225
			// (get) Token: 0x060001FF RID: 511 RVA: 0x0000A12C File Offset: 0x0000832C
			// (set) Token: 0x06000200 RID: 512 RVA: 0x0000A160 File Offset: 0x00008360
			public unsafe List<ShaderTagId> _shaderTagIds
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.WCEEachMeshPass.NativeFieldInfoPtr__shaderTagIds);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ShaderTagId>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.WCEEachMeshPass.NativeFieldInfoPtr__shaderTagIds), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000E2 RID: 226
			// (get) Token: 0x06000201 RID: 513 RVA: 0x0000A188 File Offset: 0x00008388
			// (set) Token: 0x06000202 RID: 514 RVA: 0x0000A1B0 File Offset: 0x000083B0
			public unsafe bool _useOpaqueTex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.WCEEachMeshPass.NativeFieldInfoPtr__useOpaqueTex);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.WCEEachMeshPass.NativeFieldInfoPtr__useOpaqueTex)) = value;
				}
			}

			// Token: 0x170000E3 RID: 227
			// (get) Token: 0x06000203 RID: 515 RVA: 0x0000A1D4 File Offset: 0x000083D4
			// (set) Token: 0x06000204 RID: 516 RVA: 0x0000A1FC File Offset: 0x000083FC
			public unsafe LayerMask _layerMask
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.WCEEachMeshPass.NativeFieldInfoPtr__layerMask);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaterCausticsEffect.WCEEachMeshPass.NativeFieldInfoPtr__layerMask)) = value;
				}
			}

			// Token: 0x04000153 RID: 339
			private static readonly IntPtr NativeFieldInfoPtr__mat;

			// Token: 0x04000154 RID: 340
			private static readonly IntPtr NativeFieldInfoPtr__shaderTagIds;

			// Token: 0x04000155 RID: 341
			private static readonly IntPtr NativeFieldInfoPtr__useOpaqueTex;

			// Token: 0x04000156 RID: 342
			private static readonly IntPtr NativeFieldInfoPtr__layerMask;

			// Token: 0x04000157 RID: 343
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

			// Token: 0x04000158 RID: 344
			private static readonly IntPtr NativeMethodInfoPtr_Setup_Internal_Void_RenderPassEvent_Material_LayerMask_Boolean_0;

			// Token: 0x04000159 RID: 345
			private static readonly IntPtr NativeMethodInfoPtr_OnCameraSetup_Public_Virtual_Void_CommandBuffer_byref_RenderingData_0;

			// Token: 0x0400015A RID: 346
			private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0;
		}

		// Token: 0x02000008 RID: 8
		private sealed class MethodInfoStoreGeneric_setValAndNeedSetMat_Private_Void_byref_T_T_0<T>
		{
			// Token: 0x0400015B RID: 347
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(WaterCausticsEffect.NativeMethodInfoPtr_setValAndNeedSetMat_Private_Void_byref_T_T_0, Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000009 RID: 9
		private sealed class MethodInfoStoreGeneric_destroy_Private_Void_byref_T_0<T>
		{
			// Token: 0x0400015C RID: 348
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(WaterCausticsEffect.NativeMethodInfoPtr_destroy_Private_Void_byref_T_0, Il2CppClassPointerStore<WaterCausticsEffect>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
