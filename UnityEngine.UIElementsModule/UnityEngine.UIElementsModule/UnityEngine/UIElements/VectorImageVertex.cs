using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x020000E4 RID: 228
	[Serializable]
	[StructLayout(2)]
	public struct VectorImageVertex
	{
		// Token: 0x06000AF5 RID: 2805 RVA: 0x0003832C File Offset: 0x0003652C
		// Note: this type is marked as 'beforefieldinit'.
		static VectorImageVertex()
		{
			Il2CppClassPointerStore<VectorImageVertex>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "VectorImageVertex");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VectorImageVertex>.NativeClassPtr);
			VectorImageVertex.NativeFieldInfoPtr_position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VectorImageVertex>.NativeClassPtr, "position");
			VectorImageVertex.NativeFieldInfoPtr_tint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VectorImageVertex>.NativeClassPtr, "tint");
			VectorImageVertex.NativeFieldInfoPtr_uv = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VectorImageVertex>.NativeClassPtr, "uv");
			VectorImageVertex.NativeFieldInfoPtr_settingIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VectorImageVertex>.NativeClassPtr, "settingIndex");
		}

		// Token: 0x06000AF6 RID: 2806 RVA: 0x000383AC File Offset: 0x000365AC
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<VectorImageVertex>.NativeClassPtr, ref this));
		}

		// Token: 0x040007E8 RID: 2024
		private static readonly IntPtr NativeFieldInfoPtr_position;

		// Token: 0x040007E9 RID: 2025
		private static readonly IntPtr NativeFieldInfoPtr_tint;

		// Token: 0x040007EA RID: 2026
		private static readonly IntPtr NativeFieldInfoPtr_uv;

		// Token: 0x040007EB RID: 2027
		private static readonly IntPtr NativeFieldInfoPtr_settingIndex;

		// Token: 0x040007EC RID: 2028
		[FieldOffset(0)]
		public Vector3 position;

		// Token: 0x040007ED RID: 2029
		[FieldOffset(12)]
		public Color32 tint;

		// Token: 0x040007EE RID: 2030
		[FieldOffset(16)]
		public Vector2 uv;

		// Token: 0x040007EF RID: 2031
		[FieldOffset(24)]
		public uint settingIndex;
	}
}
