using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace TMPro
{
	// Token: 0x020000A7 RID: 167
	[StructLayout(2)]
	public struct TMP_FontStyleStack
	{
		// Token: 0x06000F80 RID: 3968 RVA: 0x00047410 File Offset: 0x00045610
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 920279, RefRangeEnd = 920284, XrefRangeStart = 920279, XrefRangeEnd = 920279, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_FontStyleStack.NativeMethodInfoPtr_Clear_Public_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F81 RID: 3969 RVA: 0x00047444 File Offset: 0x00045644
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 920284, RefRangeEnd = 920285, XrefRangeStart = 920284, XrefRangeEnd = 920284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe byte Add(FontStyles style)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref style;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_FontStyleStack.NativeMethodInfoPtr_Add_Public_Byte_FontStyles_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F82 RID: 3970 RVA: 0x00047498 File Offset: 0x00045698
		[CallerCount(0)]
		public unsafe byte Remove(FontStyles style)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref style;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_FontStyleStack.NativeMethodInfoPtr_Remove_Public_Byte_FontStyles_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F83 RID: 3971 RVA: 0x000474EC File Offset: 0x000456EC
		// Note: this type is marked as 'beforefieldinit'.
		static TMP_FontStyleStack()
		{
			Il2CppClassPointerStore<TMP_FontStyleStack>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "TMP_FontStyleStack");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_FontStyleStack>.NativeClassPtr);
			TMP_FontStyleStack.NativeFieldInfoPtr_bold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_FontStyleStack>.NativeClassPtr, "bold");
			TMP_FontStyleStack.NativeFieldInfoPtr_italic = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_FontStyleStack>.NativeClassPtr, "italic");
			TMP_FontStyleStack.NativeFieldInfoPtr_underline = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_FontStyleStack>.NativeClassPtr, "underline");
			TMP_FontStyleStack.NativeFieldInfoPtr_strikethrough = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_FontStyleStack>.NativeClassPtr, "strikethrough");
			TMP_FontStyleStack.NativeFieldInfoPtr_highlight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_FontStyleStack>.NativeClassPtr, "highlight");
			TMP_FontStyleStack.NativeFieldInfoPtr_superscript = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_FontStyleStack>.NativeClassPtr, "superscript");
			TMP_FontStyleStack.NativeFieldInfoPtr_subscript = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_FontStyleStack>.NativeClassPtr, "subscript");
			TMP_FontStyleStack.NativeFieldInfoPtr_uppercase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_FontStyleStack>.NativeClassPtr, "uppercase");
			TMP_FontStyleStack.NativeFieldInfoPtr_lowercase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_FontStyleStack>.NativeClassPtr, "lowercase");
			TMP_FontStyleStack.NativeFieldInfoPtr_smallcaps = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_FontStyleStack>.NativeClassPtr, "smallcaps");
			TMP_FontStyleStack.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_FontStyleStack>.NativeClassPtr, 100664835);
			TMP_FontStyleStack.NativeMethodInfoPtr_Add_Public_Byte_FontStyles_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_FontStyleStack>.NativeClassPtr, 100664836);
			TMP_FontStyleStack.NativeMethodInfoPtr_Remove_Public_Byte_FontStyles_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_FontStyleStack>.NativeClassPtr, 100664837);
		}

		// Token: 0x06000F84 RID: 3972 RVA: 0x00047620 File Offset: 0x00045820
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TMP_FontStyleStack>.NativeClassPtr, ref this));
		}

		// Token: 0x04000C15 RID: 3093
		private static readonly IntPtr NativeFieldInfoPtr_bold;

		// Token: 0x04000C16 RID: 3094
		private static readonly IntPtr NativeFieldInfoPtr_italic;

		// Token: 0x04000C17 RID: 3095
		private static readonly IntPtr NativeFieldInfoPtr_underline;

		// Token: 0x04000C18 RID: 3096
		private static readonly IntPtr NativeFieldInfoPtr_strikethrough;

		// Token: 0x04000C19 RID: 3097
		private static readonly IntPtr NativeFieldInfoPtr_highlight;

		// Token: 0x04000C1A RID: 3098
		private static readonly IntPtr NativeFieldInfoPtr_superscript;

		// Token: 0x04000C1B RID: 3099
		private static readonly IntPtr NativeFieldInfoPtr_subscript;

		// Token: 0x04000C1C RID: 3100
		private static readonly IntPtr NativeFieldInfoPtr_uppercase;

		// Token: 0x04000C1D RID: 3101
		private static readonly IntPtr NativeFieldInfoPtr_lowercase;

		// Token: 0x04000C1E RID: 3102
		private static readonly IntPtr NativeFieldInfoPtr_smallcaps;

		// Token: 0x04000C1F RID: 3103
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;

		// Token: 0x04000C20 RID: 3104
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Byte_FontStyles_0;

		// Token: 0x04000C21 RID: 3105
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Byte_FontStyles_0;

		// Token: 0x04000C22 RID: 3106
		[FieldOffset(0)]
		public byte bold;

		// Token: 0x04000C23 RID: 3107
		[FieldOffset(1)]
		public byte italic;

		// Token: 0x04000C24 RID: 3108
		[FieldOffset(2)]
		public byte underline;

		// Token: 0x04000C25 RID: 3109
		[FieldOffset(3)]
		public byte strikethrough;

		// Token: 0x04000C26 RID: 3110
		[FieldOffset(4)]
		public byte highlight;

		// Token: 0x04000C27 RID: 3111
		[FieldOffset(5)]
		public byte superscript;

		// Token: 0x04000C28 RID: 3112
		[FieldOffset(6)]
		public byte subscript;

		// Token: 0x04000C29 RID: 3113
		[FieldOffset(7)]
		public byte uppercase;

		// Token: 0x04000C2A RID: 3114
		[FieldOffset(8)]
		public byte lowercase;

		// Token: 0x04000C2B RID: 3115
		[FieldOffset(9)]
		public byte smallcaps;
	}
}
