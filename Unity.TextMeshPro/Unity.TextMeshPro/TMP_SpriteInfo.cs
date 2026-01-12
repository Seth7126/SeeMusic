using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace TMPro
{
	// Token: 0x0200001B RID: 27
	[StructLayout(2)]
	public struct TMP_SpriteInfo
	{
		// Token: 0x06000276 RID: 630 RVA: 0x0000D678 File Offset: 0x0000B878
		// Note: this type is marked as 'beforefieldinit'.
		static TMP_SpriteInfo()
		{
			Il2CppClassPointerStore<TMP_SpriteInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "TMP_SpriteInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_SpriteInfo>.NativeClassPtr);
			TMP_SpriteInfo.NativeFieldInfoPtr_spriteIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_SpriteInfo>.NativeClassPtr, "spriteIndex");
			TMP_SpriteInfo.NativeFieldInfoPtr_characterIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_SpriteInfo>.NativeClassPtr, "characterIndex");
			TMP_SpriteInfo.NativeFieldInfoPtr_vertexIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_SpriteInfo>.NativeClassPtr, "vertexIndex");
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0000D6E4 File Offset: 0x0000B8E4
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TMP_SpriteInfo>.NativeClassPtr, ref this));
		}

		// Token: 0x040001D6 RID: 470
		private static readonly IntPtr NativeFieldInfoPtr_spriteIndex;

		// Token: 0x040001D7 RID: 471
		private static readonly IntPtr NativeFieldInfoPtr_characterIndex;

		// Token: 0x040001D8 RID: 472
		private static readonly IntPtr NativeFieldInfoPtr_vertexIndex;

		// Token: 0x040001D9 RID: 473
		[FieldOffset(0)]
		public int spriteIndex;

		// Token: 0x040001DA RID: 474
		[FieldOffset(4)]
		public int characterIndex;

		// Token: 0x040001DB RID: 475
		[FieldOffset(8)]
		public int vertexIndex;
	}
}
