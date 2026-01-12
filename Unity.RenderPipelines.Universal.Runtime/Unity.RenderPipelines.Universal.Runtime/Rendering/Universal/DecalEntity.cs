using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x020000C3 RID: 195
	[StructLayout(2)]
	public struct DecalEntity
	{
		// Token: 0x06000B78 RID: 2936 RVA: 0x00035744 File Offset: 0x00033944
		// Note: this type is marked as 'beforefieldinit'.
		static DecalEntity()
		{
			Il2CppClassPointerStore<DecalEntity>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "DecalEntity");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DecalEntity>.NativeClassPtr);
			DecalEntity.NativeFieldInfoPtr_index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalEntity>.NativeClassPtr, "index");
			DecalEntity.NativeFieldInfoPtr_version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalEntity>.NativeClassPtr, "version");
		}

		// Token: 0x06000B79 RID: 2937 RVA: 0x0003579C File Offset: 0x0003399C
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DecalEntity>.NativeClassPtr, ref this));
		}

		// Token: 0x04000875 RID: 2165
		private static readonly IntPtr NativeFieldInfoPtr_index;

		// Token: 0x04000876 RID: 2166
		private static readonly IntPtr NativeFieldInfoPtr_version;

		// Token: 0x04000877 RID: 2167
		[FieldOffset(0)]
		public int index;

		// Token: 0x04000878 RID: 2168
		[FieldOffset(4)]
		public int version;
	}
}
