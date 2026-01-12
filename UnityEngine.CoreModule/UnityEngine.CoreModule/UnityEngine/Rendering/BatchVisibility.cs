using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x020008B1 RID: 2225
	[StructLayout(2)]
	public struct BatchVisibility
	{
		// Token: 0x06002D88 RID: 11656 RVA: 0x000918F4 File Offset: 0x0008FAF4
		// Note: this type is marked as 'beforefieldinit'.
		static BatchVisibility()
		{
			Il2CppClassPointerStore<BatchVisibility>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Rendering", "BatchVisibility");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BatchVisibility>.NativeClassPtr);
			BatchVisibility.NativeFieldInfoPtr_offset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BatchVisibility>.NativeClassPtr, "offset");
			BatchVisibility.NativeFieldInfoPtr_instancesCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BatchVisibility>.NativeClassPtr, "instancesCount");
			BatchVisibility.NativeFieldInfoPtr_visibleCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BatchVisibility>.NativeClassPtr, "visibleCount");
		}

		// Token: 0x06002D89 RID: 11657 RVA: 0x00091960 File Offset: 0x0008FB60
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<BatchVisibility>.NativeClassPtr, ref this));
		}

		// Token: 0x04001BB7 RID: 7095
		private static readonly IntPtr NativeFieldInfoPtr_offset;

		// Token: 0x04001BB8 RID: 7096
		private static readonly IntPtr NativeFieldInfoPtr_instancesCount;

		// Token: 0x04001BB9 RID: 7097
		private static readonly IntPtr NativeFieldInfoPtr_visibleCount;

		// Token: 0x04001BBA RID: 7098
		[FieldOffset(0)]
		public readonly int offset;

		// Token: 0x04001BBB RID: 7099
		[FieldOffset(4)]
		public readonly int instancesCount;

		// Token: 0x04001BBC RID: 7100
		[FieldOffset(8)]
		public int visibleCount;
	}
}
