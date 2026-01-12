using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace TMPro
{
	// Token: 0x02000053 RID: 83
	[StructLayout(2)]
	public struct GlyphPairKey
	{
		// Token: 0x060006AC RID: 1708 RVA: 0x0001F704 File Offset: 0x0001D904
		[CallerCount(0)]
		public unsafe GlyphPairKey(uint firstGlyphIndex, uint secondGlyphIndex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref firstGlyphIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref secondGlyphIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GlyphPairKey.NativeMethodInfoPtr__ctor_Public_Void_UInt32_UInt32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006AD RID: 1709 RVA: 0x0001F75C File Offset: 0x0001D95C
		[CallerCount(0)]
		public unsafe GlyphPairKey(TMP_GlyphPairAdjustmentRecord record)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(record);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GlyphPairKey.NativeMethodInfoPtr__ctor_Internal_Void_TMP_GlyphPairAdjustmentRecord_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x0001F7A8 File Offset: 0x0001D9A8
		// Note: this type is marked as 'beforefieldinit'.
		static GlyphPairKey()
		{
			Il2CppClassPointerStore<GlyphPairKey>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "GlyphPairKey");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GlyphPairKey>.NativeClassPtr);
			GlyphPairKey.NativeFieldInfoPtr_firstGlyphIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GlyphPairKey>.NativeClassPtr, "firstGlyphIndex");
			GlyphPairKey.NativeFieldInfoPtr_secondGlyphIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GlyphPairKey>.NativeClassPtr, "secondGlyphIndex");
			GlyphPairKey.NativeFieldInfoPtr_key = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GlyphPairKey>.NativeClassPtr, "key");
			GlyphPairKey.NativeMethodInfoPtr__ctor_Public_Void_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GlyphPairKey>.NativeClassPtr, 100663936);
			GlyphPairKey.NativeMethodInfoPtr__ctor_Internal_Void_TMP_GlyphPairAdjustmentRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GlyphPairKey>.NativeClassPtr, 100663937);
		}

		// Token: 0x060006AF RID: 1711 RVA: 0x0001F83C File Offset: 0x0001DA3C
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<GlyphPairKey>.NativeClassPtr, ref this));
		}

		// Token: 0x040004D8 RID: 1240
		private static readonly IntPtr NativeFieldInfoPtr_firstGlyphIndex;

		// Token: 0x040004D9 RID: 1241
		private static readonly IntPtr NativeFieldInfoPtr_secondGlyphIndex;

		// Token: 0x040004DA RID: 1242
		private static readonly IntPtr NativeFieldInfoPtr_key;

		// Token: 0x040004DB RID: 1243
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_UInt32_UInt32_0;

		// Token: 0x040004DC RID: 1244
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_TMP_GlyphPairAdjustmentRecord_0;

		// Token: 0x040004DD RID: 1245
		[FieldOffset(0)]
		public uint firstGlyphIndex;

		// Token: 0x040004DE RID: 1246
		[FieldOffset(4)]
		public uint secondGlyphIndex;

		// Token: 0x040004DF RID: 1247
		[FieldOffset(8)]
		public uint key;
	}
}
