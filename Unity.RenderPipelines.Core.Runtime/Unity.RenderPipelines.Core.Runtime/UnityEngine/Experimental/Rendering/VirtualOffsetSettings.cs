using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Experimental.Rendering
{
	// Token: 0x0200002F RID: 47
	[Serializable]
	[StructLayout(2)]
	public struct VirtualOffsetSettings
	{
		// Token: 0x0600028E RID: 654 RVA: 0x0000CE54 File Offset: 0x0000B054
		// Note: this type is marked as 'beforefieldinit'.
		static VirtualOffsetSettings()
		{
			Il2CppClassPointerStore<VirtualOffsetSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Experimental.Rendering", "VirtualOffsetSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VirtualOffsetSettings>.NativeClassPtr);
			VirtualOffsetSettings.NativeFieldInfoPtr_useVirtualOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VirtualOffsetSettings>.NativeClassPtr, "useVirtualOffset");
			VirtualOffsetSettings.NativeFieldInfoPtr_outOfGeoOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VirtualOffsetSettings>.NativeClassPtr, "outOfGeoOffset");
			VirtualOffsetSettings.NativeFieldInfoPtr_searchMultiplier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VirtualOffsetSettings>.NativeClassPtr, "searchMultiplier");
		}

		// Token: 0x0600028F RID: 655 RVA: 0x0000CEC0 File Offset: 0x0000B0C0
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<VirtualOffsetSettings>.NativeClassPtr, ref this));
		}

		// Token: 0x040001F7 RID: 503
		private static readonly IntPtr NativeFieldInfoPtr_useVirtualOffset;

		// Token: 0x040001F8 RID: 504
		private static readonly IntPtr NativeFieldInfoPtr_outOfGeoOffset;

		// Token: 0x040001F9 RID: 505
		private static readonly IntPtr NativeFieldInfoPtr_searchMultiplier;

		// Token: 0x040001FA RID: 506
		[FieldOffset(0)]
		[MarshalAs(4)]
		public bool useVirtualOffset;

		// Token: 0x040001FB RID: 507
		[FieldOffset(4)]
		public float outOfGeoOffset;

		// Token: 0x040001FC RID: 508
		[FieldOffset(8)]
		public float searchMultiplier;
	}
}
