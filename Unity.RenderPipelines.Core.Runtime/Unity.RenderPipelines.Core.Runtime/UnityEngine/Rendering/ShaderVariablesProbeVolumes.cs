using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x020000FF RID: 255
	[StructLayout(2)]
	public struct ShaderVariablesProbeVolumes
	{
		// Token: 0x06000BE9 RID: 3049 RVA: 0x00038994 File Offset: 0x00036B94
		// Note: this type is marked as 'beforefieldinit'.
		static ShaderVariablesProbeVolumes()
		{
			Il2CppClassPointerStore<ShaderVariablesProbeVolumes>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "ShaderVariablesProbeVolumes");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShaderVariablesProbeVolumes>.NativeClassPtr);
			ShaderVariablesProbeVolumes.NativeFieldInfoPtr__PoolDim = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderVariablesProbeVolumes>.NativeClassPtr, "_PoolDim");
			ShaderVariablesProbeVolumes.NativeFieldInfoPtr__ViewBias = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderVariablesProbeVolumes>.NativeClassPtr, "_ViewBias");
			ShaderVariablesProbeVolumes.NativeFieldInfoPtr__MinCellPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderVariablesProbeVolumes>.NativeClassPtr, "_MinCellPosition");
			ShaderVariablesProbeVolumes.NativeFieldInfoPtr__PVSamplingNoise = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderVariablesProbeVolumes>.NativeClassPtr, "_PVSamplingNoise");
			ShaderVariablesProbeVolumes.NativeFieldInfoPtr__CellIndicesDim = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderVariablesProbeVolumes>.NativeClassPtr, "_CellIndicesDim");
			ShaderVariablesProbeVolumes.NativeFieldInfoPtr__CellInMeters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderVariablesProbeVolumes>.NativeClassPtr, "_CellInMeters");
			ShaderVariablesProbeVolumes.NativeFieldInfoPtr__CellInMinBricks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderVariablesProbeVolumes>.NativeClassPtr, "_CellInMinBricks");
			ShaderVariablesProbeVolumes.NativeFieldInfoPtr__MinBrickSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderVariablesProbeVolumes>.NativeClassPtr, "_MinBrickSize");
			ShaderVariablesProbeVolumes.NativeFieldInfoPtr__IndexChunkSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderVariablesProbeVolumes>.NativeClassPtr, "_IndexChunkSize");
			ShaderVariablesProbeVolumes.NativeFieldInfoPtr__NormalBias = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderVariablesProbeVolumes>.NativeClassPtr, "_NormalBias");
		}

		// Token: 0x06000BEA RID: 3050 RVA: 0x00038A8C File Offset: 0x00036C8C
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ShaderVariablesProbeVolumes>.NativeClassPtr, ref this));
		}

		// Token: 0x04000887 RID: 2183
		private static readonly IntPtr NativeFieldInfoPtr__PoolDim;

		// Token: 0x04000888 RID: 2184
		private static readonly IntPtr NativeFieldInfoPtr__ViewBias;

		// Token: 0x04000889 RID: 2185
		private static readonly IntPtr NativeFieldInfoPtr__MinCellPosition;

		// Token: 0x0400088A RID: 2186
		private static readonly IntPtr NativeFieldInfoPtr__PVSamplingNoise;

		// Token: 0x0400088B RID: 2187
		private static readonly IntPtr NativeFieldInfoPtr__CellIndicesDim;

		// Token: 0x0400088C RID: 2188
		private static readonly IntPtr NativeFieldInfoPtr__CellInMeters;

		// Token: 0x0400088D RID: 2189
		private static readonly IntPtr NativeFieldInfoPtr__CellInMinBricks;

		// Token: 0x0400088E RID: 2190
		private static readonly IntPtr NativeFieldInfoPtr__MinBrickSize;

		// Token: 0x0400088F RID: 2191
		private static readonly IntPtr NativeFieldInfoPtr__IndexChunkSize;

		// Token: 0x04000890 RID: 2192
		private static readonly IntPtr NativeFieldInfoPtr__NormalBias;

		// Token: 0x04000891 RID: 2193
		[FieldOffset(0)]
		public Vector3 _PoolDim;

		// Token: 0x04000892 RID: 2194
		[FieldOffset(12)]
		public float _ViewBias;

		// Token: 0x04000893 RID: 2195
		[FieldOffset(16)]
		public Vector3 _MinCellPosition;

		// Token: 0x04000894 RID: 2196
		[FieldOffset(28)]
		public float _PVSamplingNoise;

		// Token: 0x04000895 RID: 2197
		[FieldOffset(32)]
		public Vector3 _CellIndicesDim;

		// Token: 0x04000896 RID: 2198
		[FieldOffset(44)]
		public float _CellInMeters;

		// Token: 0x04000897 RID: 2199
		[FieldOffset(48)]
		public float _CellInMinBricks;

		// Token: 0x04000898 RID: 2200
		[FieldOffset(52)]
		public float _MinBrickSize;

		// Token: 0x04000899 RID: 2201
		[FieldOffset(56)]
		public int _IndexChunkSize;

		// Token: 0x0400089A RID: 2202
		[FieldOffset(60)]
		public float _NormalBias;
	}
}
