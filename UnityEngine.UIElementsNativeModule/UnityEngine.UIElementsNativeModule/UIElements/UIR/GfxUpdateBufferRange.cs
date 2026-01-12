using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x02000042 RID: 66
	[StructLayout(2)]
	public struct GfxUpdateBufferRange
	{
		// Token: 0x060001F0 RID: 496 RVA: 0x00009040 File Offset: 0x00007240
		// Note: this type is marked as 'beforefieldinit'.
		static GfxUpdateBufferRange()
		{
			Il2CppClassPointerStore<GfxUpdateBufferRange>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsNativeModule.dll", "UnityEngine.UIElements.UIR", "GfxUpdateBufferRange");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GfxUpdateBufferRange>.NativeClassPtr);
			GfxUpdateBufferRange.NativeFieldInfoPtr_offsetFromWriteStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GfxUpdateBufferRange>.NativeClassPtr, "offsetFromWriteStart");
			GfxUpdateBufferRange.NativeFieldInfoPtr_size = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GfxUpdateBufferRange>.NativeClassPtr, "size");
			GfxUpdateBufferRange.NativeFieldInfoPtr_source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GfxUpdateBufferRange>.NativeClassPtr, "source");
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x000090AC File Offset: 0x000072AC
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<GfxUpdateBufferRange>.NativeClassPtr, ref this));
		}

		// Token: 0x0400014B RID: 331
		private static readonly IntPtr NativeFieldInfoPtr_offsetFromWriteStart;

		// Token: 0x0400014C RID: 332
		private static readonly IntPtr NativeFieldInfoPtr_size;

		// Token: 0x0400014D RID: 333
		private static readonly IntPtr NativeFieldInfoPtr_source;

		// Token: 0x0400014E RID: 334
		[FieldOffset(0)]
		public uint offsetFromWriteStart;

		// Token: 0x0400014F RID: 335
		[FieldOffset(4)]
		public uint size;

		// Token: 0x04000150 RID: 336
		[FieldOffset(8)]
		public UIntPtr source;
	}
}
