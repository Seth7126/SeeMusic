using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Experimental.Rendering
{
	// Token: 0x02000015 RID: 21
	public sealed class ProbeVolumeSystemParameters : ValueType
	{
		// Token: 0x060000F8 RID: 248 RVA: 0x00006470 File Offset: 0x00004670
		// Note: this type is marked as 'beforefieldinit'.
		static ProbeVolumeSystemParameters()
		{
			Il2CppClassPointerStore<ProbeVolumeSystemParameters>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Experimental.Rendering", "ProbeVolumeSystemParameters");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProbeVolumeSystemParameters>.NativeClassPtr);
			ProbeVolumeSystemParameters.NativeFieldInfoPtr_memoryBudget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeSystemParameters>.NativeClassPtr, "memoryBudget");
			ProbeVolumeSystemParameters.NativeFieldInfoPtr_probeDebugMesh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeSystemParameters>.NativeClassPtr, "probeDebugMesh");
			ProbeVolumeSystemParameters.NativeFieldInfoPtr_probeDebugShader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeSystemParameters>.NativeClassPtr, "probeDebugShader");
			ProbeVolumeSystemParameters.NativeFieldInfoPtr_sceneData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeSystemParameters>.NativeClassPtr, "sceneData");
			ProbeVolumeSystemParameters.NativeFieldInfoPtr_shBands = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeSystemParameters>.NativeClassPtr, "shBands");
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x0000415B File Offset: 0x0000235B
		public ProbeVolumeSystemParameters(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00006504 File Offset: 0x00004704
		public ProbeVolumeSystemParameters()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProbeVolumeSystemParameters>.NativeClassPtr))
		{
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000FB RID: 251 RVA: 0x00006518 File Offset: 0x00004718
		// (set) Token: 0x060000FC RID: 252 RVA: 0x00006540 File Offset: 0x00004740
		public unsafe ProbeVolumeTextureMemoryBudget memoryBudget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSystemParameters.NativeFieldInfoPtr_memoryBudget);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSystemParameters.NativeFieldInfoPtr_memoryBudget)) = value;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000FD RID: 253 RVA: 0x00006564 File Offset: 0x00004764
		// (set) Token: 0x060000FE RID: 254 RVA: 0x00006598 File Offset: 0x00004798
		public unsafe Mesh probeDebugMesh
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSystemParameters.NativeFieldInfoPtr_probeDebugMesh);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSystemParameters.NativeFieldInfoPtr_probeDebugMesh), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000FF RID: 255 RVA: 0x000065C0 File Offset: 0x000047C0
		// (set) Token: 0x06000100 RID: 256 RVA: 0x000065F4 File Offset: 0x000047F4
		public unsafe Shader probeDebugShader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSystemParameters.NativeFieldInfoPtr_probeDebugShader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSystemParameters.NativeFieldInfoPtr_probeDebugShader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000101 RID: 257 RVA: 0x0000661C File Offset: 0x0000481C
		// (set) Token: 0x06000102 RID: 258 RVA: 0x00006650 File Offset: 0x00004850
		public unsafe ProbeVolumeSceneData sceneData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSystemParameters.NativeFieldInfoPtr_sceneData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProbeVolumeSceneData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSystemParameters.NativeFieldInfoPtr_sceneData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000103 RID: 259 RVA: 0x00006678 File Offset: 0x00004878
		// (set) Token: 0x06000104 RID: 260 RVA: 0x000066A0 File Offset: 0x000048A0
		public unsafe ProbeVolumeSHBands shBands
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSystemParameters.NativeFieldInfoPtr_shBands);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeSystemParameters.NativeFieldInfoPtr_shBands)) = value;
			}
		}

		// Token: 0x040000C0 RID: 192
		private static readonly IntPtr NativeFieldInfoPtr_memoryBudget;

		// Token: 0x040000C1 RID: 193
		private static readonly IntPtr NativeFieldInfoPtr_probeDebugMesh;

		// Token: 0x040000C2 RID: 194
		private static readonly IntPtr NativeFieldInfoPtr_probeDebugShader;

		// Token: 0x040000C3 RID: 195
		private static readonly IntPtr NativeFieldInfoPtr_sceneData;

		// Token: 0x040000C4 RID: 196
		private static readonly IntPtr NativeFieldInfoPtr_shBands;
	}
}
