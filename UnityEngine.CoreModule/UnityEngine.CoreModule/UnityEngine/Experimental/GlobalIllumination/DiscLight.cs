using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Experimental.GlobalIllumination
{
	// Token: 0x02000999 RID: 2457
	[StructLayout(2)]
	public struct DiscLight
	{
		// Token: 0x06003418 RID: 13336 RVA: 0x000A9D3C File Offset: 0x000A7F3C
		// Note: this type is marked as 'beforefieldinit'.
		static DiscLight()
		{
			Il2CppClassPointerStore<DiscLight>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Experimental.GlobalIllumination", "DiscLight");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DiscLight>.NativeClassPtr);
			DiscLight.NativeFieldInfoPtr_instanceID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiscLight>.NativeClassPtr, "instanceID");
			DiscLight.NativeFieldInfoPtr_shadow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiscLight>.NativeClassPtr, "shadow");
			DiscLight.NativeFieldInfoPtr_mode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiscLight>.NativeClassPtr, "mode");
			DiscLight.NativeFieldInfoPtr_position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiscLight>.NativeClassPtr, "position");
			DiscLight.NativeFieldInfoPtr_orientation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiscLight>.NativeClassPtr, "orientation");
			DiscLight.NativeFieldInfoPtr_color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiscLight>.NativeClassPtr, "color");
			DiscLight.NativeFieldInfoPtr_indirectColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiscLight>.NativeClassPtr, "indirectColor");
			DiscLight.NativeFieldInfoPtr_range = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiscLight>.NativeClassPtr, "range");
			DiscLight.NativeFieldInfoPtr_radius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiscLight>.NativeClassPtr, "radius");
			DiscLight.NativeFieldInfoPtr_falloff = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiscLight>.NativeClassPtr, "falloff");
		}

		// Token: 0x06003419 RID: 13337 RVA: 0x000A9E34 File Offset: 0x000A8034
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DiscLight>.NativeClassPtr, ref this));
		}

		// Token: 0x0400219F RID: 8607
		private static readonly IntPtr NativeFieldInfoPtr_instanceID;

		// Token: 0x040021A0 RID: 8608
		private static readonly IntPtr NativeFieldInfoPtr_shadow;

		// Token: 0x040021A1 RID: 8609
		private static readonly IntPtr NativeFieldInfoPtr_mode;

		// Token: 0x040021A2 RID: 8610
		private static readonly IntPtr NativeFieldInfoPtr_position;

		// Token: 0x040021A3 RID: 8611
		private static readonly IntPtr NativeFieldInfoPtr_orientation;

		// Token: 0x040021A4 RID: 8612
		private static readonly IntPtr NativeFieldInfoPtr_color;

		// Token: 0x040021A5 RID: 8613
		private static readonly IntPtr NativeFieldInfoPtr_indirectColor;

		// Token: 0x040021A6 RID: 8614
		private static readonly IntPtr NativeFieldInfoPtr_range;

		// Token: 0x040021A7 RID: 8615
		private static readonly IntPtr NativeFieldInfoPtr_radius;

		// Token: 0x040021A8 RID: 8616
		private static readonly IntPtr NativeFieldInfoPtr_falloff;

		// Token: 0x040021A9 RID: 8617
		[FieldOffset(0)]
		public int instanceID;

		// Token: 0x040021AA RID: 8618
		[FieldOffset(4)]
		[MarshalAs(4)]
		public bool shadow;

		// Token: 0x040021AB RID: 8619
		[FieldOffset(5)]
		public LightMode mode;

		// Token: 0x040021AC RID: 8620
		[FieldOffset(8)]
		public Vector3 position;

		// Token: 0x040021AD RID: 8621
		[FieldOffset(20)]
		public Quaternion orientation;

		// Token: 0x040021AE RID: 8622
		[FieldOffset(36)]
		public LinearColor color;

		// Token: 0x040021AF RID: 8623
		[FieldOffset(52)]
		public LinearColor indirectColor;

		// Token: 0x040021B0 RID: 8624
		[FieldOffset(68)]
		public float range;

		// Token: 0x040021B1 RID: 8625
		[FieldOffset(72)]
		public float radius;

		// Token: 0x040021B2 RID: 8626
		[FieldOffset(76)]
		public FalloffType falloff;
	}
}
