using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Experimental.GlobalIllumination
{
	// Token: 0x02000997 RID: 2455
	[StructLayout(2)]
	public struct SpotLight
	{
		// Token: 0x06003414 RID: 13332 RVA: 0x000A9AD4 File Offset: 0x000A7CD4
		// Note: this type is marked as 'beforefieldinit'.
		static SpotLight()
		{
			Il2CppClassPointerStore<SpotLight>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Experimental.GlobalIllumination", "SpotLight");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SpotLight>.NativeClassPtr);
			SpotLight.NativeFieldInfoPtr_instanceID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpotLight>.NativeClassPtr, "instanceID");
			SpotLight.NativeFieldInfoPtr_shadow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpotLight>.NativeClassPtr, "shadow");
			SpotLight.NativeFieldInfoPtr_mode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpotLight>.NativeClassPtr, "mode");
			SpotLight.NativeFieldInfoPtr_position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpotLight>.NativeClassPtr, "position");
			SpotLight.NativeFieldInfoPtr_orientation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpotLight>.NativeClassPtr, "orientation");
			SpotLight.NativeFieldInfoPtr_color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpotLight>.NativeClassPtr, "color");
			SpotLight.NativeFieldInfoPtr_indirectColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpotLight>.NativeClassPtr, "indirectColor");
			SpotLight.NativeFieldInfoPtr_range = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpotLight>.NativeClassPtr, "range");
			SpotLight.NativeFieldInfoPtr_sphereRadius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpotLight>.NativeClassPtr, "sphereRadius");
			SpotLight.NativeFieldInfoPtr_coneAngle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpotLight>.NativeClassPtr, "coneAngle");
			SpotLight.NativeFieldInfoPtr_innerConeAngle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpotLight>.NativeClassPtr, "innerConeAngle");
			SpotLight.NativeFieldInfoPtr_falloff = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpotLight>.NativeClassPtr, "falloff");
			SpotLight.NativeFieldInfoPtr_angularFalloff = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpotLight>.NativeClassPtr, "angularFalloff");
		}

		// Token: 0x06003415 RID: 13333 RVA: 0x000A9C08 File Offset: 0x000A7E08
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<SpotLight>.NativeClassPtr, ref this));
		}

		// Token: 0x0400216F RID: 8559
		private static readonly IntPtr NativeFieldInfoPtr_instanceID;

		// Token: 0x04002170 RID: 8560
		private static readonly IntPtr NativeFieldInfoPtr_shadow;

		// Token: 0x04002171 RID: 8561
		private static readonly IntPtr NativeFieldInfoPtr_mode;

		// Token: 0x04002172 RID: 8562
		private static readonly IntPtr NativeFieldInfoPtr_position;

		// Token: 0x04002173 RID: 8563
		private static readonly IntPtr NativeFieldInfoPtr_orientation;

		// Token: 0x04002174 RID: 8564
		private static readonly IntPtr NativeFieldInfoPtr_color;

		// Token: 0x04002175 RID: 8565
		private static readonly IntPtr NativeFieldInfoPtr_indirectColor;

		// Token: 0x04002176 RID: 8566
		private static readonly IntPtr NativeFieldInfoPtr_range;

		// Token: 0x04002177 RID: 8567
		private static readonly IntPtr NativeFieldInfoPtr_sphereRadius;

		// Token: 0x04002178 RID: 8568
		private static readonly IntPtr NativeFieldInfoPtr_coneAngle;

		// Token: 0x04002179 RID: 8569
		private static readonly IntPtr NativeFieldInfoPtr_innerConeAngle;

		// Token: 0x0400217A RID: 8570
		private static readonly IntPtr NativeFieldInfoPtr_falloff;

		// Token: 0x0400217B RID: 8571
		private static readonly IntPtr NativeFieldInfoPtr_angularFalloff;

		// Token: 0x0400217C RID: 8572
		[FieldOffset(0)]
		public int instanceID;

		// Token: 0x0400217D RID: 8573
		[FieldOffset(4)]
		[MarshalAs(4)]
		public bool shadow;

		// Token: 0x0400217E RID: 8574
		[FieldOffset(5)]
		public LightMode mode;

		// Token: 0x0400217F RID: 8575
		[FieldOffset(8)]
		public Vector3 position;

		// Token: 0x04002180 RID: 8576
		[FieldOffset(20)]
		public Quaternion orientation;

		// Token: 0x04002181 RID: 8577
		[FieldOffset(36)]
		public LinearColor color;

		// Token: 0x04002182 RID: 8578
		[FieldOffset(52)]
		public LinearColor indirectColor;

		// Token: 0x04002183 RID: 8579
		[FieldOffset(68)]
		public float range;

		// Token: 0x04002184 RID: 8580
		[FieldOffset(72)]
		public float sphereRadius;

		// Token: 0x04002185 RID: 8581
		[FieldOffset(76)]
		public float coneAngle;

		// Token: 0x04002186 RID: 8582
		[FieldOffset(80)]
		public float innerConeAngle;

		// Token: 0x04002187 RID: 8583
		[FieldOffset(84)]
		public FalloffType falloff;

		// Token: 0x04002188 RID: 8584
		[FieldOffset(85)]
		public AngularFalloffType angularFalloff;
	}
}
