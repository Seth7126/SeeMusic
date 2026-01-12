using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.VFX
{
	// Token: 0x02000011 RID: 17
	public class VFXRuntimeResources : ScriptableObject
	{
		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600008A RID: 138 RVA: 0x000042B8 File Offset: 0x000024B8
		// (set) Token: 0x0600008B RID: 139 RVA: 0x00004310 File Offset: 0x00002510
		public unsafe ComputeShader sdfRayMapCS
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXRuntimeResources.NativeMethodInfoPtr_get_sdfRayMapCS_Internal_get_ComputeShader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ComputeShader>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXRuntimeResources.NativeMethodInfoPtr_set_sdfRayMapCS_Internal_set_Void_ComputeShader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600008C RID: 140 RVA: 0x0000436C File Offset: 0x0000256C
		// (set) Token: 0x0600008D RID: 141 RVA: 0x000043C4 File Offset: 0x000025C4
		public unsafe ComputeShader sdfNormalsCS
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXRuntimeResources.NativeMethodInfoPtr_get_sdfNormalsCS_Internal_get_ComputeShader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ComputeShader>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXRuntimeResources.NativeMethodInfoPtr_set_sdfNormalsCS_Internal_set_Void_ComputeShader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600008E RID: 142 RVA: 0x00004420 File Offset: 0x00002620
		// (set) Token: 0x0600008F RID: 143 RVA: 0x00004478 File Offset: 0x00002678
		public unsafe Shader sdfRayMapShader
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXRuntimeResources.NativeMethodInfoPtr_get_sdfRayMapShader_Internal_get_Shader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXRuntimeResources.NativeMethodInfoPtr_set_sdfRayMapShader_Internal_set_Void_Shader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000090 RID: 144 RVA: 0x000044D4 File Offset: 0x000026D4
		public unsafe static VFXRuntimeResources runtimeResources
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1136949, RefRangeEnd = 1136951, XrefRangeStart = 1136944, XrefRangeEnd = 1136949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXRuntimeResources.NativeMethodInfoPtr_get_runtimeResources_Public_Static_get_VFXRuntimeResources_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VFXRuntimeResources>(intPtr3) : null;
			}
		}

		// Token: 0x06000091 RID: 145 RVA: 0x0000451C File Offset: 0x0000271C
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 54210, RefRangeEnd = 54229, XrefRangeStart = 54210, XrefRangeEnd = 54229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VFXRuntimeResources()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VFXRuntimeResources>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXRuntimeResources.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00004568 File Offset: 0x00002768
		// Note: this type is marked as 'beforefieldinit'.
		static VFXRuntimeResources()
		{
			Il2CppClassPointerStore<VFXRuntimeResources>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.VisualEffectGraph.Runtime.dll", "UnityEngine.VFX", "VFXRuntimeResources");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VFXRuntimeResources>.NativeClassPtr);
			VFXRuntimeResources.NativeFieldInfoPtr_m_SDFRayMapCS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXRuntimeResources>.NativeClassPtr, "m_SDFRayMapCS");
			VFXRuntimeResources.NativeFieldInfoPtr_m_SDFNormalsCS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXRuntimeResources>.NativeClassPtr, "m_SDFNormalsCS");
			VFXRuntimeResources.NativeFieldInfoPtr_m_SDFRayMapShader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXRuntimeResources>.NativeClassPtr, "m_SDFRayMapShader");
			VFXRuntimeResources.NativeMethodInfoPtr_get_sdfRayMapCS_Internal_get_ComputeShader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXRuntimeResources>.NativeClassPtr, 100663339);
			VFXRuntimeResources.NativeMethodInfoPtr_set_sdfRayMapCS_Internal_set_Void_ComputeShader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXRuntimeResources>.NativeClassPtr, 100663340);
			VFXRuntimeResources.NativeMethodInfoPtr_get_sdfNormalsCS_Internal_get_ComputeShader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXRuntimeResources>.NativeClassPtr, 100663341);
			VFXRuntimeResources.NativeMethodInfoPtr_set_sdfNormalsCS_Internal_set_Void_ComputeShader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXRuntimeResources>.NativeClassPtr, 100663342);
			VFXRuntimeResources.NativeMethodInfoPtr_get_sdfRayMapShader_Internal_get_Shader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXRuntimeResources>.NativeClassPtr, 100663343);
			VFXRuntimeResources.NativeMethodInfoPtr_set_sdfRayMapShader_Internal_set_Void_Shader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXRuntimeResources>.NativeClassPtr, 100663344);
			VFXRuntimeResources.NativeMethodInfoPtr_get_runtimeResources_Public_Static_get_VFXRuntimeResources_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXRuntimeResources>.NativeClassPtr, 100663345);
			VFXRuntimeResources.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXRuntimeResources>.NativeClassPtr, 100663346);
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00004674 File Offset: 0x00002874
		public VFXRuntimeResources(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00004680 File Offset: 0x00002880
		// (set) Token: 0x06000095 RID: 149 RVA: 0x000046B4 File Offset: 0x000028B4
		public unsafe ComputeShader m_SDFRayMapCS
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXRuntimeResources.NativeFieldInfoPtr_m_SDFRayMapCS);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ComputeShader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXRuntimeResources.NativeFieldInfoPtr_m_SDFRayMapCS), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000096 RID: 150 RVA: 0x000046DC File Offset: 0x000028DC
		// (set) Token: 0x06000097 RID: 151 RVA: 0x00004710 File Offset: 0x00002910
		public unsafe ComputeShader m_SDFNormalsCS
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXRuntimeResources.NativeFieldInfoPtr_m_SDFNormalsCS);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ComputeShader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXRuntimeResources.NativeFieldInfoPtr_m_SDFNormalsCS), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000098 RID: 152 RVA: 0x00004738 File Offset: 0x00002938
		// (set) Token: 0x06000099 RID: 153 RVA: 0x0000476C File Offset: 0x0000296C
		public unsafe Shader m_SDFRayMapShader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXRuntimeResources.NativeFieldInfoPtr_m_SDFRayMapShader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXRuntimeResources.NativeFieldInfoPtr_m_SDFRayMapShader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000057 RID: 87
		private static readonly IntPtr NativeFieldInfoPtr_m_SDFRayMapCS;

		// Token: 0x04000058 RID: 88
		private static readonly IntPtr NativeFieldInfoPtr_m_SDFNormalsCS;

		// Token: 0x04000059 RID: 89
		private static readonly IntPtr NativeFieldInfoPtr_m_SDFRayMapShader;

		// Token: 0x0400005A RID: 90
		private static readonly IntPtr NativeMethodInfoPtr_get_sdfRayMapCS_Internal_get_ComputeShader_0;

		// Token: 0x0400005B RID: 91
		private static readonly IntPtr NativeMethodInfoPtr_set_sdfRayMapCS_Internal_set_Void_ComputeShader_0;

		// Token: 0x0400005C RID: 92
		private static readonly IntPtr NativeMethodInfoPtr_get_sdfNormalsCS_Internal_get_ComputeShader_0;

		// Token: 0x0400005D RID: 93
		private static readonly IntPtr NativeMethodInfoPtr_set_sdfNormalsCS_Internal_set_Void_ComputeShader_0;

		// Token: 0x0400005E RID: 94
		private static readonly IntPtr NativeMethodInfoPtr_get_sdfRayMapShader_Internal_get_Shader_0;

		// Token: 0x0400005F RID: 95
		private static readonly IntPtr NativeMethodInfoPtr_set_sdfRayMapShader_Internal_set_Void_Shader_0;

		// Token: 0x04000060 RID: 96
		private static readonly IntPtr NativeMethodInfoPtr_get_runtimeResources_Public_Static_get_VFXRuntimeResources_0;

		// Token: 0x04000061 RID: 97
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
