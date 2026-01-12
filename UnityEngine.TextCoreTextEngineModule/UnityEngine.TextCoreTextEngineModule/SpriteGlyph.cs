using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x0200001C RID: 28
	[Serializable]
	public class SpriteGlyph : Glyph
	{
		// Token: 0x060001FE RID: 510 RVA: 0x0000B5D4 File Offset: 0x000097D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SpriteGlyph()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SpriteGlyph>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpriteGlyph.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001FF RID: 511 RVA: 0x0000B620 File Offset: 0x00009820
		// Note: this type is marked as 'beforefieldinit'.
		static SpriteGlyph()
		{
			Il2CppClassPointerStore<SpriteGlyph>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.TextCoreTextEngineModule.dll", "UnityEngine.TextCore.Text", "SpriteGlyph");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SpriteGlyph>.NativeClassPtr);
			SpriteGlyph.NativeFieldInfoPtr_sprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteGlyph>.NativeClassPtr, "sprite");
			SpriteGlyph.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpriteGlyph>.NativeClassPtr, 100663496);
		}

		// Token: 0x06000200 RID: 512 RVA: 0x0000B678 File Offset: 0x00009878
		public SpriteGlyph(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000201 RID: 513 RVA: 0x0000B684 File Offset: 0x00009884
		// (set) Token: 0x06000202 RID: 514 RVA: 0x0000B6B8 File Offset: 0x000098B8
		public unsafe Sprite sprite
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpriteGlyph.NativeFieldInfoPtr_sprite);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpriteGlyph.NativeFieldInfoPtr_sprite), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000183 RID: 387
		private static readonly IntPtr NativeFieldInfoPtr_sprite;

		// Token: 0x04000184 RID: 388
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
