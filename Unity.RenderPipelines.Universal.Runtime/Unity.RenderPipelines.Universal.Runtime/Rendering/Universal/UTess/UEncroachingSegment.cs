using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal.UTess
{
	// Token: 0x020001E3 RID: 483
	[StructLayout(2)]
	public struct UEncroachingSegment
	{
		// Token: 0x06002015 RID: 8213 RVA: 0x0008B12C File Offset: 0x0008932C
		// Note: this type is marked as 'beforefieldinit'.
		static UEncroachingSegment()
		{
			Il2CppClassPointerStore<UEncroachingSegment>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.UTess", "UEncroachingSegment");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UEncroachingSegment>.NativeClassPtr);
			UEncroachingSegment.NativeFieldInfoPtr_a = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UEncroachingSegment>.NativeClassPtr, "a");
			UEncroachingSegment.NativeFieldInfoPtr_b = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UEncroachingSegment>.NativeClassPtr, "b");
			UEncroachingSegment.NativeFieldInfoPtr_index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UEncroachingSegment>.NativeClassPtr, "index");
		}

		// Token: 0x06002016 RID: 8214 RVA: 0x0008B198 File Offset: 0x00089398
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UEncroachingSegment>.NativeClassPtr, ref this));
		}

		// Token: 0x04001665 RID: 5733
		private static readonly IntPtr NativeFieldInfoPtr_a;

		// Token: 0x04001666 RID: 5734
		private static readonly IntPtr NativeFieldInfoPtr_b;

		// Token: 0x04001667 RID: 5735
		private static readonly IntPtr NativeFieldInfoPtr_index;

		// Token: 0x04001668 RID: 5736
		[FieldOffset(0)]
		public float2 a;

		// Token: 0x04001669 RID: 5737
		[FieldOffset(8)]
		public float2 b;

		// Token: 0x0400166A RID: 5738
		[FieldOffset(16)]
		public int index;
	}
}
