using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Experimental.Rendering
{
	// Token: 0x02000030 RID: 48
	[Serializable]
	[StructLayout(2)]
	public struct ProbeVolumeBakingProcessSettings
	{
		// Token: 0x06000290 RID: 656 RVA: 0x0000CED4 File Offset: 0x0000B0D4
		// Note: this type is marked as 'beforefieldinit'.
		static ProbeVolumeBakingProcessSettings()
		{
			Il2CppClassPointerStore<ProbeVolumeBakingProcessSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Experimental.Rendering", "ProbeVolumeBakingProcessSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProbeVolumeBakingProcessSettings>.NativeClassPtr);
			ProbeVolumeBakingProcessSettings.NativeFieldInfoPtr_dilationSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeBakingProcessSettings>.NativeClassPtr, "dilationSettings");
			ProbeVolumeBakingProcessSettings.NativeFieldInfoPtr_virtualOffsetSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeBakingProcessSettings>.NativeClassPtr, "virtualOffsetSettings");
		}

		// Token: 0x06000291 RID: 657 RVA: 0x0000CF2C File Offset: 0x0000B12C
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ProbeVolumeBakingProcessSettings>.NativeClassPtr, ref this));
		}

		// Token: 0x040001FD RID: 509
		private static readonly IntPtr NativeFieldInfoPtr_dilationSettings;

		// Token: 0x040001FE RID: 510
		private static readonly IntPtr NativeFieldInfoPtr_virtualOffsetSettings;

		// Token: 0x040001FF RID: 511
		[FieldOffset(0)]
		public ProbeDilationSettings dilationSettings;

		// Token: 0x04000200 RID: 512
		[FieldOffset(20)]
		public VirtualOffsetSettings virtualOffsetSettings;
	}
}
