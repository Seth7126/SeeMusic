using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000177 RID: 375
	[StructLayout(2)]
	public struct PreTile
	{
		// Token: 0x060015E9 RID: 5609 RVA: 0x000612A0 File Offset: 0x0005F4A0
		// Note: this type is marked as 'beforefieldinit'.
		static PreTile()
		{
			Il2CppClassPointerStore<PreTile>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "PreTile");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PreTile>.NativeClassPtr);
			PreTile.NativeFieldInfoPtr_planeLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PreTile>.NativeClassPtr, "planeLeft");
			PreTile.NativeFieldInfoPtr_planeRight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PreTile>.NativeClassPtr, "planeRight");
			PreTile.NativeFieldInfoPtr_planeBottom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PreTile>.NativeClassPtr, "planeBottom");
			PreTile.NativeFieldInfoPtr_planeTop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PreTile>.NativeClassPtr, "planeTop");
		}

		// Token: 0x060015EA RID: 5610 RVA: 0x00061320 File Offset: 0x0005F520
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<PreTile>.NativeClassPtr, ref this));
		}

		// Token: 0x04000FA6 RID: 4006
		private static readonly IntPtr NativeFieldInfoPtr_planeLeft;

		// Token: 0x04000FA7 RID: 4007
		private static readonly IntPtr NativeFieldInfoPtr_planeRight;

		// Token: 0x04000FA8 RID: 4008
		private static readonly IntPtr NativeFieldInfoPtr_planeBottom;

		// Token: 0x04000FA9 RID: 4009
		private static readonly IntPtr NativeFieldInfoPtr_planeTop;

		// Token: 0x04000FAA RID: 4010
		[FieldOffset(0)]
		public float4 planeLeft;

		// Token: 0x04000FAB RID: 4011
		[FieldOffset(16)]
		public float4 planeRight;

		// Token: 0x04000FAC RID: 4012
		[FieldOffset(32)]
		public float4 planeBottom;

		// Token: 0x04000FAD RID: 4013
		[FieldOffset(48)]
		public float4 planeTop;
	}
}
