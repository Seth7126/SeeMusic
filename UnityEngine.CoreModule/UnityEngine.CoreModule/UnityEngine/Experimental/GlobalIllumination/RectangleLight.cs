using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Experimental.GlobalIllumination
{
	// Token: 0x02000998 RID: 2456
	[StructLayout(2)]
	public struct RectangleLight
	{
		// Token: 0x06003416 RID: 13334 RVA: 0x000A9C1C File Offset: 0x000A7E1C
		// Note: this type is marked as 'beforefieldinit'.
		static RectangleLight()
		{
			Il2CppClassPointerStore<RectangleLight>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Experimental.GlobalIllumination", "RectangleLight");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RectangleLight>.NativeClassPtr);
			RectangleLight.NativeFieldInfoPtr_instanceID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RectangleLight>.NativeClassPtr, "instanceID");
			RectangleLight.NativeFieldInfoPtr_shadow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RectangleLight>.NativeClassPtr, "shadow");
			RectangleLight.NativeFieldInfoPtr_mode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RectangleLight>.NativeClassPtr, "mode");
			RectangleLight.NativeFieldInfoPtr_position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RectangleLight>.NativeClassPtr, "position");
			RectangleLight.NativeFieldInfoPtr_orientation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RectangleLight>.NativeClassPtr, "orientation");
			RectangleLight.NativeFieldInfoPtr_color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RectangleLight>.NativeClassPtr, "color");
			RectangleLight.NativeFieldInfoPtr_indirectColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RectangleLight>.NativeClassPtr, "indirectColor");
			RectangleLight.NativeFieldInfoPtr_range = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RectangleLight>.NativeClassPtr, "range");
			RectangleLight.NativeFieldInfoPtr_width = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RectangleLight>.NativeClassPtr, "width");
			RectangleLight.NativeFieldInfoPtr_height = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RectangleLight>.NativeClassPtr, "height");
			RectangleLight.NativeFieldInfoPtr_falloff = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RectangleLight>.NativeClassPtr, "falloff");
		}

		// Token: 0x06003417 RID: 13335 RVA: 0x000A9D28 File Offset: 0x000A7F28
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<RectangleLight>.NativeClassPtr, ref this));
		}

		// Token: 0x04002189 RID: 8585
		private static readonly IntPtr NativeFieldInfoPtr_instanceID;

		// Token: 0x0400218A RID: 8586
		private static readonly IntPtr NativeFieldInfoPtr_shadow;

		// Token: 0x0400218B RID: 8587
		private static readonly IntPtr NativeFieldInfoPtr_mode;

		// Token: 0x0400218C RID: 8588
		private static readonly IntPtr NativeFieldInfoPtr_position;

		// Token: 0x0400218D RID: 8589
		private static readonly IntPtr NativeFieldInfoPtr_orientation;

		// Token: 0x0400218E RID: 8590
		private static readonly IntPtr NativeFieldInfoPtr_color;

		// Token: 0x0400218F RID: 8591
		private static readonly IntPtr NativeFieldInfoPtr_indirectColor;

		// Token: 0x04002190 RID: 8592
		private static readonly IntPtr NativeFieldInfoPtr_range;

		// Token: 0x04002191 RID: 8593
		private static readonly IntPtr NativeFieldInfoPtr_width;

		// Token: 0x04002192 RID: 8594
		private static readonly IntPtr NativeFieldInfoPtr_height;

		// Token: 0x04002193 RID: 8595
		private static readonly IntPtr NativeFieldInfoPtr_falloff;

		// Token: 0x04002194 RID: 8596
		[FieldOffset(0)]
		public int instanceID;

		// Token: 0x04002195 RID: 8597
		[FieldOffset(4)]
		[MarshalAs(4)]
		public bool shadow;

		// Token: 0x04002196 RID: 8598
		[FieldOffset(5)]
		public LightMode mode;

		// Token: 0x04002197 RID: 8599
		[FieldOffset(8)]
		public Vector3 position;

		// Token: 0x04002198 RID: 8600
		[FieldOffset(20)]
		public Quaternion orientation;

		// Token: 0x04002199 RID: 8601
		[FieldOffset(36)]
		public LinearColor color;

		// Token: 0x0400219A RID: 8602
		[FieldOffset(52)]
		public LinearColor indirectColor;

		// Token: 0x0400219B RID: 8603
		[FieldOffset(68)]
		public float range;

		// Token: 0x0400219C RID: 8604
		[FieldOffset(72)]
		public float width;

		// Token: 0x0400219D RID: 8605
		[FieldOffset(76)]
		public float height;

		// Token: 0x0400219E RID: 8606
		[FieldOffset(80)]
		public FalloffType falloff;
	}
}
