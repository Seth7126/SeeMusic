using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace TMPro
{
	// Token: 0x0200001F RID: 31
	[StructLayout(2)]
	public struct TagAttribute
	{
		// Token: 0x06000309 RID: 777 RVA: 0x0000F458 File Offset: 0x0000D658
		// Note: this type is marked as 'beforefieldinit'.
		static TagAttribute()
		{
			Il2CppClassPointerStore<TagAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "TagAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TagAttribute>.NativeClassPtr);
			TagAttribute.NativeFieldInfoPtr_startIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TagAttribute>.NativeClassPtr, "startIndex");
			TagAttribute.NativeFieldInfoPtr_length = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TagAttribute>.NativeClassPtr, "length");
			TagAttribute.NativeFieldInfoPtr_hashCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TagAttribute>.NativeClassPtr, "hashCode");
		}

		// Token: 0x0600030A RID: 778 RVA: 0x0000F4C4 File Offset: 0x0000D6C4
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TagAttribute>.NativeClassPtr, ref this));
		}

		// Token: 0x0400022B RID: 555
		private static readonly IntPtr NativeFieldInfoPtr_startIndex;

		// Token: 0x0400022C RID: 556
		private static readonly IntPtr NativeFieldInfoPtr_length;

		// Token: 0x0400022D RID: 557
		private static readonly IntPtr NativeFieldInfoPtr_hashCode;

		// Token: 0x0400022E RID: 558
		[FieldOffset(0)]
		public int startIndex;

		// Token: 0x0400022F RID: 559
		[FieldOffset(4)]
		public int length;

		// Token: 0x04000230 RID: 560
		[FieldOffset(8)]
		public int hashCode;
	}
}
