using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x020000E5 RID: 229
	[Serializable]
	[StructLayout(2)]
	public struct GradientSettings
	{
		// Token: 0x06000AF7 RID: 2807 RVA: 0x000383C0 File Offset: 0x000365C0
		// Note: this type is marked as 'beforefieldinit'.
		static GradientSettings()
		{
			Il2CppClassPointerStore<GradientSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "GradientSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GradientSettings>.NativeClassPtr);
			GradientSettings.NativeFieldInfoPtr_gradientType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GradientSettings>.NativeClassPtr, "gradientType");
			GradientSettings.NativeFieldInfoPtr_addressMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GradientSettings>.NativeClassPtr, "addressMode");
			GradientSettings.NativeFieldInfoPtr_radialFocus = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GradientSettings>.NativeClassPtr, "radialFocus");
			GradientSettings.NativeFieldInfoPtr_location = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GradientSettings>.NativeClassPtr, "location");
		}

		// Token: 0x06000AF8 RID: 2808 RVA: 0x00038440 File Offset: 0x00036640
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<GradientSettings>.NativeClassPtr, ref this));
		}

		// Token: 0x040007F0 RID: 2032
		private static readonly IntPtr NativeFieldInfoPtr_gradientType;

		// Token: 0x040007F1 RID: 2033
		private static readonly IntPtr NativeFieldInfoPtr_addressMode;

		// Token: 0x040007F2 RID: 2034
		private static readonly IntPtr NativeFieldInfoPtr_radialFocus;

		// Token: 0x040007F3 RID: 2035
		private static readonly IntPtr NativeFieldInfoPtr_location;

		// Token: 0x040007F4 RID: 2036
		[FieldOffset(0)]
		public GradientType gradientType;

		// Token: 0x040007F5 RID: 2037
		[FieldOffset(4)]
		public AddressMode addressMode;

		// Token: 0x040007F6 RID: 2038
		[FieldOffset(8)]
		public Vector2 radialFocus;

		// Token: 0x040007F7 RID: 2039
		[FieldOffset(16)]
		public RectInt location;
	}
}
