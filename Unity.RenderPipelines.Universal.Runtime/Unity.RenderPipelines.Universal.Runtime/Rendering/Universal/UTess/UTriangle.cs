using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal.UTess
{
	// Token: 0x020001E2 RID: 482
	[StructLayout(2)]
	public struct UTriangle
	{
		// Token: 0x06002013 RID: 8211 RVA: 0x0008B070 File Offset: 0x00089270
		// Note: this type is marked as 'beforefieldinit'.
		static UTriangle()
		{
			Il2CppClassPointerStore<UTriangle>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.UTess", "UTriangle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UTriangle>.NativeClassPtr);
			UTriangle.NativeFieldInfoPtr_va = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UTriangle>.NativeClassPtr, "va");
			UTriangle.NativeFieldInfoPtr_vb = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UTriangle>.NativeClassPtr, "vb");
			UTriangle.NativeFieldInfoPtr_vc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UTriangle>.NativeClassPtr, "vc");
			UTriangle.NativeFieldInfoPtr_c = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UTriangle>.NativeClassPtr, "c");
			UTriangle.NativeFieldInfoPtr_area = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UTriangle>.NativeClassPtr, "area");
			UTriangle.NativeFieldInfoPtr_indices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UTriangle>.NativeClassPtr, "indices");
		}

		// Token: 0x06002014 RID: 8212 RVA: 0x0008B118 File Offset: 0x00089318
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UTriangle>.NativeClassPtr, ref this));
		}

		// Token: 0x04001659 RID: 5721
		private static readonly IntPtr NativeFieldInfoPtr_va;

		// Token: 0x0400165A RID: 5722
		private static readonly IntPtr NativeFieldInfoPtr_vb;

		// Token: 0x0400165B RID: 5723
		private static readonly IntPtr NativeFieldInfoPtr_vc;

		// Token: 0x0400165C RID: 5724
		private static readonly IntPtr NativeFieldInfoPtr_c;

		// Token: 0x0400165D RID: 5725
		private static readonly IntPtr NativeFieldInfoPtr_area;

		// Token: 0x0400165E RID: 5726
		private static readonly IntPtr NativeFieldInfoPtr_indices;

		// Token: 0x0400165F RID: 5727
		[FieldOffset(0)]
		public float2 va;

		// Token: 0x04001660 RID: 5728
		[FieldOffset(8)]
		public float2 vb;

		// Token: 0x04001661 RID: 5729
		[FieldOffset(16)]
		public float2 vc;

		// Token: 0x04001662 RID: 5730
		[FieldOffset(24)]
		public UCircle c;

		// Token: 0x04001663 RID: 5731
		[FieldOffset(36)]
		public float area;

		// Token: 0x04001664 RID: 5732
		[FieldOffset(40)]
		public int3 indices;
	}
}
