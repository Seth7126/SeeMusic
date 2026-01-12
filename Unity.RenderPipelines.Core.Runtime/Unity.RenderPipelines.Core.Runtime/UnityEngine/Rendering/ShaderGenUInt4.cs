using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x02000113 RID: 275
	[StructLayout(2)]
	public struct ShaderGenUInt4
	{
		// Token: 0x06000D13 RID: 3347 RVA: 0x0003DE0E File Offset: 0x0003C00E
		// Note: this type is marked as 'beforefieldinit'.
		static ShaderGenUInt4()
		{
			Il2CppClassPointerStore<ShaderGenUInt4>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "ShaderGenUInt4");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShaderGenUInt4>.NativeClassPtr);
		}

		// Token: 0x06000D14 RID: 3348 RVA: 0x0003DE33 File Offset: 0x0003C033
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ShaderGenUInt4>.NativeClassPtr, ref this));
		}
	}
}
