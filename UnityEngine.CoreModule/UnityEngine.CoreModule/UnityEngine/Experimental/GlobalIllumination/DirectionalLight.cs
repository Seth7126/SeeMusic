using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Experimental.GlobalIllumination
{
	// Token: 0x02000995 RID: 2453
	[StructLayout(2)]
	public struct DirectionalLight
	{
		// Token: 0x06003410 RID: 13328 RVA: 0x000A98D0 File Offset: 0x000A7AD0
		// Note: this type is marked as 'beforefieldinit'.
		static DirectionalLight()
		{
			Il2CppClassPointerStore<DirectionalLight>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Experimental.GlobalIllumination", "DirectionalLight");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DirectionalLight>.NativeClassPtr);
			DirectionalLight.NativeFieldInfoPtr_instanceID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DirectionalLight>.NativeClassPtr, "instanceID");
			DirectionalLight.NativeFieldInfoPtr_shadow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DirectionalLight>.NativeClassPtr, "shadow");
			DirectionalLight.NativeFieldInfoPtr_mode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DirectionalLight>.NativeClassPtr, "mode");
			DirectionalLight.NativeFieldInfoPtr_position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DirectionalLight>.NativeClassPtr, "position");
			DirectionalLight.NativeFieldInfoPtr_orientation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DirectionalLight>.NativeClassPtr, "orientation");
			DirectionalLight.NativeFieldInfoPtr_color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DirectionalLight>.NativeClassPtr, "color");
			DirectionalLight.NativeFieldInfoPtr_indirectColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DirectionalLight>.NativeClassPtr, "indirectColor");
			DirectionalLight.NativeFieldInfoPtr_penumbraWidthRadian = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DirectionalLight>.NativeClassPtr, "penumbraWidthRadian");
			DirectionalLight.NativeFieldInfoPtr_direction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DirectionalLight>.NativeClassPtr, "direction");
		}

		// Token: 0x06003411 RID: 13329 RVA: 0x000A99B4 File Offset: 0x000A7BB4
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DirectionalLight>.NativeClassPtr, ref this));
		}

		// Token: 0x04002149 RID: 8521
		private static readonly IntPtr NativeFieldInfoPtr_instanceID;

		// Token: 0x0400214A RID: 8522
		private static readonly IntPtr NativeFieldInfoPtr_shadow;

		// Token: 0x0400214B RID: 8523
		private static readonly IntPtr NativeFieldInfoPtr_mode;

		// Token: 0x0400214C RID: 8524
		private static readonly IntPtr NativeFieldInfoPtr_position;

		// Token: 0x0400214D RID: 8525
		private static readonly IntPtr NativeFieldInfoPtr_orientation;

		// Token: 0x0400214E RID: 8526
		private static readonly IntPtr NativeFieldInfoPtr_color;

		// Token: 0x0400214F RID: 8527
		private static readonly IntPtr NativeFieldInfoPtr_indirectColor;

		// Token: 0x04002150 RID: 8528
		private static readonly IntPtr NativeFieldInfoPtr_penumbraWidthRadian;

		// Token: 0x04002151 RID: 8529
		private static readonly IntPtr NativeFieldInfoPtr_direction;

		// Token: 0x04002152 RID: 8530
		[FieldOffset(0)]
		public int instanceID;

		// Token: 0x04002153 RID: 8531
		[FieldOffset(4)]
		[MarshalAs(4)]
		public bool shadow;

		// Token: 0x04002154 RID: 8532
		[FieldOffset(5)]
		public LightMode mode;

		// Token: 0x04002155 RID: 8533
		[FieldOffset(8)]
		public Vector3 position;

		// Token: 0x04002156 RID: 8534
		[FieldOffset(20)]
		public Quaternion orientation;

		// Token: 0x04002157 RID: 8535
		[FieldOffset(36)]
		public LinearColor color;

		// Token: 0x04002158 RID: 8536
		[FieldOffset(52)]
		public LinearColor indirectColor;

		// Token: 0x04002159 RID: 8537
		[FieldOffset(68)]
		public float penumbraWidthRadian;

		// Token: 0x0400215A RID: 8538
		[FieldOffset(72)]
		public Vector3 direction;
	}
}
