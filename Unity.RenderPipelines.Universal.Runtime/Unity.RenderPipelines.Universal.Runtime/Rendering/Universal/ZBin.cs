using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000152 RID: 338
	[StructLayout(2)]
	public struct ZBin
	{
		// Token: 0x060012F9 RID: 4857 RVA: 0x000559D0 File Offset: 0x00053BD0
		// Note: this type is marked as 'beforefieldinit'.
		static ZBin()
		{
			Il2CppClassPointerStore<ZBin>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "ZBin");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ZBin>.NativeClassPtr);
			ZBin.NativeFieldInfoPtr_minIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZBin>.NativeClassPtr, "minIndex");
			ZBin.NativeFieldInfoPtr_maxIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZBin>.NativeClassPtr, "maxIndex");
		}

		// Token: 0x060012FA RID: 4858 RVA: 0x00055A28 File Offset: 0x00053C28
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ZBin>.NativeClassPtr, ref this));
		}

		// Token: 0x04000DA1 RID: 3489
		private static readonly IntPtr NativeFieldInfoPtr_minIndex;

		// Token: 0x04000DA2 RID: 3490
		private static readonly IntPtr NativeFieldInfoPtr_maxIndex;

		// Token: 0x04000DA3 RID: 3491
		[FieldOffset(0)]
		public ushort minIndex;

		// Token: 0x04000DA4 RID: 3492
		[FieldOffset(2)]
		public ushort maxIndex;
	}
}
