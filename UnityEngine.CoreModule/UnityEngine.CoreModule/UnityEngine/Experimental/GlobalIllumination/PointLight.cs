using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Experimental.GlobalIllumination
{
	// Token: 0x02000996 RID: 2454
	[StructLayout(2)]
	public struct PointLight
	{
		// Token: 0x06003412 RID: 13330 RVA: 0x000A99C8 File Offset: 0x000A7BC8
		// Note: this type is marked as 'beforefieldinit'.
		static PointLight()
		{
			Il2CppClassPointerStore<PointLight>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Experimental.GlobalIllumination", "PointLight");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PointLight>.NativeClassPtr);
			PointLight.NativeFieldInfoPtr_instanceID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointLight>.NativeClassPtr, "instanceID");
			PointLight.NativeFieldInfoPtr_shadow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointLight>.NativeClassPtr, "shadow");
			PointLight.NativeFieldInfoPtr_mode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointLight>.NativeClassPtr, "mode");
			PointLight.NativeFieldInfoPtr_position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointLight>.NativeClassPtr, "position");
			PointLight.NativeFieldInfoPtr_orientation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointLight>.NativeClassPtr, "orientation");
			PointLight.NativeFieldInfoPtr_color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointLight>.NativeClassPtr, "color");
			PointLight.NativeFieldInfoPtr_indirectColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointLight>.NativeClassPtr, "indirectColor");
			PointLight.NativeFieldInfoPtr_range = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointLight>.NativeClassPtr, "range");
			PointLight.NativeFieldInfoPtr_sphereRadius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointLight>.NativeClassPtr, "sphereRadius");
			PointLight.NativeFieldInfoPtr_falloff = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointLight>.NativeClassPtr, "falloff");
		}

		// Token: 0x06003413 RID: 13331 RVA: 0x000A9AC0 File Offset: 0x000A7CC0
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<PointLight>.NativeClassPtr, ref this));
		}

		// Token: 0x0400215B RID: 8539
		private static readonly IntPtr NativeFieldInfoPtr_instanceID;

		// Token: 0x0400215C RID: 8540
		private static readonly IntPtr NativeFieldInfoPtr_shadow;

		// Token: 0x0400215D RID: 8541
		private static readonly IntPtr NativeFieldInfoPtr_mode;

		// Token: 0x0400215E RID: 8542
		private static readonly IntPtr NativeFieldInfoPtr_position;

		// Token: 0x0400215F RID: 8543
		private static readonly IntPtr NativeFieldInfoPtr_orientation;

		// Token: 0x04002160 RID: 8544
		private static readonly IntPtr NativeFieldInfoPtr_color;

		// Token: 0x04002161 RID: 8545
		private static readonly IntPtr NativeFieldInfoPtr_indirectColor;

		// Token: 0x04002162 RID: 8546
		private static readonly IntPtr NativeFieldInfoPtr_range;

		// Token: 0x04002163 RID: 8547
		private static readonly IntPtr NativeFieldInfoPtr_sphereRadius;

		// Token: 0x04002164 RID: 8548
		private static readonly IntPtr NativeFieldInfoPtr_falloff;

		// Token: 0x04002165 RID: 8549
		[FieldOffset(0)]
		public int instanceID;

		// Token: 0x04002166 RID: 8550
		[FieldOffset(4)]
		[MarshalAs(4)]
		public bool shadow;

		// Token: 0x04002167 RID: 8551
		[FieldOffset(5)]
		public LightMode mode;

		// Token: 0x04002168 RID: 8552
		[FieldOffset(8)]
		public Vector3 position;

		// Token: 0x04002169 RID: 8553
		[FieldOffset(20)]
		public Quaternion orientation;

		// Token: 0x0400216A RID: 8554
		[FieldOffset(36)]
		public LinearColor color;

		// Token: 0x0400216B RID: 8555
		[FieldOffset(52)]
		public LinearColor indirectColor;

		// Token: 0x0400216C RID: 8556
		[FieldOffset(68)]
		public float range;

		// Token: 0x0400216D RID: 8557
		[FieldOffset(72)]
		public float sphereRadius;

		// Token: 0x0400216E RID: 8558
		[FieldOffset(76)]
		public FalloffType falloff;
	}
}
