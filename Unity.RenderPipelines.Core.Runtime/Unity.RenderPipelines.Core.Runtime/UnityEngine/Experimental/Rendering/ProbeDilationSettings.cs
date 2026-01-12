using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Experimental.Rendering
{
	// Token: 0x0200002E RID: 46
	[Serializable]
	[StructLayout(2)]
	public struct ProbeDilationSettings
	{
		// Token: 0x0600028C RID: 652 RVA: 0x0000CDAC File Offset: 0x0000AFAC
		// Note: this type is marked as 'beforefieldinit'.
		static ProbeDilationSettings()
		{
			Il2CppClassPointerStore<ProbeDilationSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Experimental.Rendering", "ProbeDilationSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProbeDilationSettings>.NativeClassPtr);
			ProbeDilationSettings.NativeFieldInfoPtr_enableDilation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeDilationSettings>.NativeClassPtr, "enableDilation");
			ProbeDilationSettings.NativeFieldInfoPtr_dilationDistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeDilationSettings>.NativeClassPtr, "dilationDistance");
			ProbeDilationSettings.NativeFieldInfoPtr_dilationValidityThreshold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeDilationSettings>.NativeClassPtr, "dilationValidityThreshold");
			ProbeDilationSettings.NativeFieldInfoPtr_dilationIterations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeDilationSettings>.NativeClassPtr, "dilationIterations");
			ProbeDilationSettings.NativeFieldInfoPtr_squaredDistWeighting = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeDilationSettings>.NativeClassPtr, "squaredDistWeighting");
		}

		// Token: 0x0600028D RID: 653 RVA: 0x0000CE40 File Offset: 0x0000B040
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ProbeDilationSettings>.NativeClassPtr, ref this));
		}

		// Token: 0x040001ED RID: 493
		private static readonly IntPtr NativeFieldInfoPtr_enableDilation;

		// Token: 0x040001EE RID: 494
		private static readonly IntPtr NativeFieldInfoPtr_dilationDistance;

		// Token: 0x040001EF RID: 495
		private static readonly IntPtr NativeFieldInfoPtr_dilationValidityThreshold;

		// Token: 0x040001F0 RID: 496
		private static readonly IntPtr NativeFieldInfoPtr_dilationIterations;

		// Token: 0x040001F1 RID: 497
		private static readonly IntPtr NativeFieldInfoPtr_squaredDistWeighting;

		// Token: 0x040001F2 RID: 498
		[FieldOffset(0)]
		[MarshalAs(4)]
		public bool enableDilation;

		// Token: 0x040001F3 RID: 499
		[FieldOffset(4)]
		public float dilationDistance;

		// Token: 0x040001F4 RID: 500
		[FieldOffset(8)]
		public float dilationValidityThreshold;

		// Token: 0x040001F5 RID: 501
		[FieldOffset(12)]
		public int dilationIterations;

		// Token: 0x040001F6 RID: 502
		[FieldOffset(16)]
		[MarshalAs(4)]
		public bool squaredDistWeighting;
	}
}
