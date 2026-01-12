using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Unity.Jobs;

namespace UnityEngine.Rendering
{
	// Token: 0x020008B3 RID: 2227
	[StructLayout(2)]
	public struct BatchRendererCullingOutput
	{
		// Token: 0x06002D9C RID: 11676 RVA: 0x00091DD8 File Offset: 0x0008FFD8
		// Note: this type is marked as 'beforefieldinit'.
		static BatchRendererCullingOutput()
		{
			Il2CppClassPointerStore<BatchRendererCullingOutput>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Rendering", "BatchRendererCullingOutput");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BatchRendererCullingOutput>.NativeClassPtr);
			BatchRendererCullingOutput.NativeFieldInfoPtr_cullingJobsFence = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BatchRendererCullingOutput>.NativeClassPtr, "cullingJobsFence");
			BatchRendererCullingOutput.NativeFieldInfoPtr_cullingMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BatchRendererCullingOutput>.NativeClassPtr, "cullingMatrix");
			BatchRendererCullingOutput.NativeFieldInfoPtr_cullingPlanes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BatchRendererCullingOutput>.NativeClassPtr, "cullingPlanes");
			BatchRendererCullingOutput.NativeFieldInfoPtr_batchVisibility = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BatchRendererCullingOutput>.NativeClassPtr, "batchVisibility");
			BatchRendererCullingOutput.NativeFieldInfoPtr_visibleIndices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BatchRendererCullingOutput>.NativeClassPtr, "visibleIndices");
			BatchRendererCullingOutput.NativeFieldInfoPtr_visibleIndicesY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BatchRendererCullingOutput>.NativeClassPtr, "visibleIndicesY");
			BatchRendererCullingOutput.NativeFieldInfoPtr_cullingPlanesCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BatchRendererCullingOutput>.NativeClassPtr, "cullingPlanesCount");
			BatchRendererCullingOutput.NativeFieldInfoPtr_batchVisibilityCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BatchRendererCullingOutput>.NativeClassPtr, "batchVisibilityCount");
			BatchRendererCullingOutput.NativeFieldInfoPtr_visibleIndicesCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BatchRendererCullingOutput>.NativeClassPtr, "visibleIndicesCount");
			BatchRendererCullingOutput.NativeFieldInfoPtr_nearPlane = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BatchRendererCullingOutput>.NativeClassPtr, "nearPlane");
		}

		// Token: 0x06002D9D RID: 11677 RVA: 0x00091ED0 File Offset: 0x000900D0
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<BatchRendererCullingOutput>.NativeClassPtr, ref this));
		}

		// Token: 0x04001BC5 RID: 7109
		private static readonly IntPtr NativeFieldInfoPtr_cullingJobsFence;

		// Token: 0x04001BC6 RID: 7110
		private static readonly IntPtr NativeFieldInfoPtr_cullingMatrix;

		// Token: 0x04001BC7 RID: 7111
		private static readonly IntPtr NativeFieldInfoPtr_cullingPlanes;

		// Token: 0x04001BC8 RID: 7112
		private static readonly IntPtr NativeFieldInfoPtr_batchVisibility;

		// Token: 0x04001BC9 RID: 7113
		private static readonly IntPtr NativeFieldInfoPtr_visibleIndices;

		// Token: 0x04001BCA RID: 7114
		private static readonly IntPtr NativeFieldInfoPtr_visibleIndicesY;

		// Token: 0x04001BCB RID: 7115
		private static readonly IntPtr NativeFieldInfoPtr_cullingPlanesCount;

		// Token: 0x04001BCC RID: 7116
		private static readonly IntPtr NativeFieldInfoPtr_batchVisibilityCount;

		// Token: 0x04001BCD RID: 7117
		private static readonly IntPtr NativeFieldInfoPtr_visibleIndicesCount;

		// Token: 0x04001BCE RID: 7118
		private static readonly IntPtr NativeFieldInfoPtr_nearPlane;

		// Token: 0x04001BCF RID: 7119
		[FieldOffset(0)]
		public Unity.Jobs.JobHandle cullingJobsFence;

		// Token: 0x04001BD0 RID: 7120
		[FieldOffset(16)]
		public Matrix4x4 cullingMatrix;

		// Token: 0x04001BD1 RID: 7121
		[FieldOffset(80)]
		public IntPtr cullingPlanes;

		// Token: 0x04001BD2 RID: 7122
		[FieldOffset(88)]
		public IntPtr batchVisibility;

		// Token: 0x04001BD3 RID: 7123
		[FieldOffset(96)]
		public IntPtr visibleIndices;

		// Token: 0x04001BD4 RID: 7124
		[FieldOffset(104)]
		public IntPtr visibleIndicesY;

		// Token: 0x04001BD5 RID: 7125
		[FieldOffset(112)]
		public int cullingPlanesCount;

		// Token: 0x04001BD6 RID: 7126
		[FieldOffset(116)]
		public int batchVisibilityCount;

		// Token: 0x04001BD7 RID: 7127
		[FieldOffset(120)]
		public int visibleIndicesCount;

		// Token: 0x04001BD8 RID: 7128
		[FieldOffset(124)]
		public float nearPlane;
	}
}
