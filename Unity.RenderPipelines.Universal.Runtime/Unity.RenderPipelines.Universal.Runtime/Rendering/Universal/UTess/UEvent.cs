using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal.UTess
{
	// Token: 0x020001DD RID: 477
	[StructLayout(2)]
	public struct UEvent
	{
		// Token: 0x06001FF5 RID: 8181 RVA: 0x0008AAC8 File Offset: 0x00088CC8
		// Note: this type is marked as 'beforefieldinit'.
		static UEvent()
		{
			Il2CppClassPointerStore<UEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.UTess", "UEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UEvent>.NativeClassPtr);
			UEvent.NativeFieldInfoPtr_a = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UEvent>.NativeClassPtr, "a");
			UEvent.NativeFieldInfoPtr_b = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UEvent>.NativeClassPtr, "b");
			UEvent.NativeFieldInfoPtr_idx = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UEvent>.NativeClassPtr, "idx");
			UEvent.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UEvent>.NativeClassPtr, "type");
		}

		// Token: 0x06001FF6 RID: 8182 RVA: 0x0008AB48 File Offset: 0x00088D48
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UEvent>.NativeClassPtr, ref this));
		}

		// Token: 0x04001640 RID: 5696
		private static readonly IntPtr NativeFieldInfoPtr_a;

		// Token: 0x04001641 RID: 5697
		private static readonly IntPtr NativeFieldInfoPtr_b;

		// Token: 0x04001642 RID: 5698
		private static readonly IntPtr NativeFieldInfoPtr_idx;

		// Token: 0x04001643 RID: 5699
		private static readonly IntPtr NativeFieldInfoPtr_type;

		// Token: 0x04001644 RID: 5700
		[FieldOffset(0)]
		public float2 a;

		// Token: 0x04001645 RID: 5701
		[FieldOffset(8)]
		public float2 b;

		// Token: 0x04001646 RID: 5702
		[FieldOffset(16)]
		public int idx;

		// Token: 0x04001647 RID: 5703
		[FieldOffset(20)]
		public int type;
	}
}
