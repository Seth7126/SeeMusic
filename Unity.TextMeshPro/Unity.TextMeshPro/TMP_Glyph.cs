using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace TMPro
{
	// Token: 0x02000042 RID: 66
	[Serializable]
	public class TMP_Glyph : TMP_TextElement_Legacy
	{
		// Token: 0x060005F0 RID: 1520 RVA: 0x0001C258 File Offset: 0x0001A458
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 910411, XrefRangeEnd = 910415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TMP_Glyph Clone(TMP_Glyph source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Glyph.NativeMethodInfoPtr_Clone_Public_Static_TMP_Glyph_TMP_Glyph_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TMP_Glyph>(intPtr3) : null;
			}
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x0001C2B8 File Offset: 0x0001A4B8
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TMP_Glyph()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TMP_Glyph>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Glyph.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x0001C304 File Offset: 0x0001A504
		// Note: this type is marked as 'beforefieldinit'.
		static TMP_Glyph()
		{
			Il2CppClassPointerStore<TMP_Glyph>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "TMP_Glyph");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_Glyph>.NativeClassPtr);
			TMP_Glyph.NativeMethodInfoPtr_Clone_Public_Static_TMP_Glyph_TMP_Glyph_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Glyph>.NativeClassPtr, 100663863);
			TMP_Glyph.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Glyph>.NativeClassPtr, 100663864);
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x0001C35C File Offset: 0x0001A55C
		public TMP_Glyph(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400044A RID: 1098
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Public_Static_TMP_Glyph_TMP_Glyph_0;

		// Token: 0x0400044B RID: 1099
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
