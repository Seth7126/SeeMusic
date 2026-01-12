using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000054 RID: 84
	[StructLayout(2)]
	public struct PanelClearSettings
	{
		// Token: 0x0600034F RID: 847 RVA: 0x00010E68 File Offset: 0x0000F068
		// Note: this type is marked as 'beforefieldinit'.
		static PanelClearSettings()
		{
			Il2CppClassPointerStore<PanelClearSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "PanelClearSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PanelClearSettings>.NativeClassPtr);
			PanelClearSettings.NativeFieldInfoPtr_clearDepthStencil = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelClearSettings>.NativeClassPtr, "clearDepthStencil");
			PanelClearSettings.NativeFieldInfoPtr_clearColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelClearSettings>.NativeClassPtr, "clearColor");
			PanelClearSettings.NativeFieldInfoPtr_color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelClearSettings>.NativeClassPtr, "color");
		}

		// Token: 0x06000350 RID: 848 RVA: 0x00010ED4 File Offset: 0x0000F0D4
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<PanelClearSettings>.NativeClassPtr, ref this));
		}

		// Token: 0x04000267 RID: 615
		private static readonly IntPtr NativeFieldInfoPtr_clearDepthStencil;

		// Token: 0x04000268 RID: 616
		private static readonly IntPtr NativeFieldInfoPtr_clearColor;

		// Token: 0x04000269 RID: 617
		private static readonly IntPtr NativeFieldInfoPtr_color;

		// Token: 0x0400026A RID: 618
		[FieldOffset(0)]
		[MarshalAs(4)]
		public bool clearDepthStencil;

		// Token: 0x0400026B RID: 619
		[FieldOffset(1)]
		[MarshalAs(4)]
		public bool clearColor;

		// Token: 0x0400026C RID: 620
		[FieldOffset(4)]
		public Color color;
	}
}
