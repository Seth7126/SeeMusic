using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x02000038 RID: 56
	[StructLayout(2)]
	public struct FontStyleStack
	{
		// Token: 0x060004B5 RID: 1205 RVA: 0x00015BA8 File Offset: 0x00013DA8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 920279, RefRangeEnd = 920284, XrefRangeStart = 920279, XrefRangeEnd = 920284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FontStyleStack.NativeMethodInfoPtr_Clear_Public_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x00015BDC File Offset: 0x00013DDC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 920284, RefRangeEnd = 920285, XrefRangeStart = 920284, XrefRangeEnd = 920285, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe byte Add(FontStyles style)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref style;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FontStyleStack.NativeMethodInfoPtr_Add_Public_Byte_FontStyles_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x00015C30 File Offset: 0x00013E30
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1046803, RefRangeEnd = 1046804, XrefRangeStart = 1046803, XrefRangeEnd = 1046803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe byte Remove(FontStyles style)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref style;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FontStyleStack.NativeMethodInfoPtr_Remove_Public_Byte_FontStyles_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x00015C84 File Offset: 0x00013E84
		// Note: this type is marked as 'beforefieldinit'.
		static FontStyleStack()
		{
			Il2CppClassPointerStore<FontStyleStack>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.TextCoreTextEngineModule.dll", "UnityEngine.TextCore.Text", "FontStyleStack");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FontStyleStack>.NativeClassPtr);
			FontStyleStack.NativeFieldInfoPtr_bold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FontStyleStack>.NativeClassPtr, "bold");
			FontStyleStack.NativeFieldInfoPtr_italic = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FontStyleStack>.NativeClassPtr, "italic");
			FontStyleStack.NativeFieldInfoPtr_underline = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FontStyleStack>.NativeClassPtr, "underline");
			FontStyleStack.NativeFieldInfoPtr_strikethrough = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FontStyleStack>.NativeClassPtr, "strikethrough");
			FontStyleStack.NativeFieldInfoPtr_highlight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FontStyleStack>.NativeClassPtr, "highlight");
			FontStyleStack.NativeFieldInfoPtr_superscript = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FontStyleStack>.NativeClassPtr, "superscript");
			FontStyleStack.NativeFieldInfoPtr_subscript = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FontStyleStack>.NativeClassPtr, "subscript");
			FontStyleStack.NativeFieldInfoPtr_uppercase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FontStyleStack>.NativeClassPtr, "uppercase");
			FontStyleStack.NativeFieldInfoPtr_lowercase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FontStyleStack>.NativeClassPtr, "lowercase");
			FontStyleStack.NativeFieldInfoPtr_smallcaps = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FontStyleStack>.NativeClassPtr, "smallcaps");
			FontStyleStack.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FontStyleStack>.NativeClassPtr, 100663588);
			FontStyleStack.NativeMethodInfoPtr_Add_Public_Byte_FontStyles_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FontStyleStack>.NativeClassPtr, 100663589);
			FontStyleStack.NativeMethodInfoPtr_Remove_Public_Byte_FontStyles_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FontStyleStack>.NativeClassPtr, 100663590);
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x00015DB8 File Offset: 0x00013FB8
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<FontStyleStack>.NativeClassPtr, ref this));
		}

		// Token: 0x040003F3 RID: 1011
		private static readonly IntPtr NativeFieldInfoPtr_bold;

		// Token: 0x040003F4 RID: 1012
		private static readonly IntPtr NativeFieldInfoPtr_italic;

		// Token: 0x040003F5 RID: 1013
		private static readonly IntPtr NativeFieldInfoPtr_underline;

		// Token: 0x040003F6 RID: 1014
		private static readonly IntPtr NativeFieldInfoPtr_strikethrough;

		// Token: 0x040003F7 RID: 1015
		private static readonly IntPtr NativeFieldInfoPtr_highlight;

		// Token: 0x040003F8 RID: 1016
		private static readonly IntPtr NativeFieldInfoPtr_superscript;

		// Token: 0x040003F9 RID: 1017
		private static readonly IntPtr NativeFieldInfoPtr_subscript;

		// Token: 0x040003FA RID: 1018
		private static readonly IntPtr NativeFieldInfoPtr_uppercase;

		// Token: 0x040003FB RID: 1019
		private static readonly IntPtr NativeFieldInfoPtr_lowercase;

		// Token: 0x040003FC RID: 1020
		private static readonly IntPtr NativeFieldInfoPtr_smallcaps;

		// Token: 0x040003FD RID: 1021
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;

		// Token: 0x040003FE RID: 1022
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Byte_FontStyles_0;

		// Token: 0x040003FF RID: 1023
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Byte_FontStyles_0;

		// Token: 0x04000400 RID: 1024
		[FieldOffset(0)]
		public byte bold;

		// Token: 0x04000401 RID: 1025
		[FieldOffset(1)]
		public byte italic;

		// Token: 0x04000402 RID: 1026
		[FieldOffset(2)]
		public byte underline;

		// Token: 0x04000403 RID: 1027
		[FieldOffset(3)]
		public byte strikethrough;

		// Token: 0x04000404 RID: 1028
		[FieldOffset(4)]
		public byte highlight;

		// Token: 0x04000405 RID: 1029
		[FieldOffset(5)]
		public byte superscript;

		// Token: 0x04000406 RID: 1030
		[FieldOffset(6)]
		public byte subscript;

		// Token: 0x04000407 RID: 1031
		[FieldOffset(7)]
		public byte uppercase;

		// Token: 0x04000408 RID: 1032
		[FieldOffset(8)]
		public byte lowercase;

		// Token: 0x04000409 RID: 1033
		[FieldOffset(9)]
		public byte smallcaps;
	}
}
