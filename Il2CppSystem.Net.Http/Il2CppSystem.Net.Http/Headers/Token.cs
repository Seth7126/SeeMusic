using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Net.Http.Headers
{
	// Token: 0x02000040 RID: 64
	[StructLayout(2)]
	public struct Token
	{
		// Token: 0x06000329 RID: 809 RVA: 0x00011818 File Offset: 0x0000FA18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1130334, RefRangeEnd = 1130335, XrefRangeStart = 1130331, XrefRangeEnd = 1130334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Token(Token.Type type, int startPosition, int endPosition)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startPosition;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endPosition;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Token.NativeMethodInfoPtr__ctor_Public_Void_Type_Int32_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x0600032A RID: 810 RVA: 0x00011884 File Offset: 0x0000FA84
		// (set) Token: 0x0600032B RID: 811 RVA: 0x000118C8 File Offset: 0x0000FAC8
		public unsafe int StartPosition
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Token.NativeMethodInfoPtr_get_StartPosition_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 760509, RefRangeEnd = 760527, XrefRangeStart = 760509, XrefRangeEnd = 760527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Token.NativeMethodInfoPtr_set_StartPosition_Private_set_Void_Int32_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x0600032C RID: 812 RVA: 0x00011910 File Offset: 0x0000FB10
		// (set) Token: 0x0600032D RID: 813 RVA: 0x00011954 File Offset: 0x0000FB54
		public unsafe int EndPosition
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Token.NativeMethodInfoPtr_get_EndPosition_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 172954, RefRangeEnd = 172966, XrefRangeStart = 172954, XrefRangeEnd = 172966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Token.NativeMethodInfoPtr_set_EndPosition_Private_set_Void_Int32_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x0600032E RID: 814 RVA: 0x0001199C File Offset: 0x0000FB9C
		public unsafe Token.Type Kind
		{
			[CallerCount(132)]
			[CachedScanResults(RefRangeStart = 34294, RefRangeEnd = 34426, XrefRangeStart = 34294, XrefRangeEnd = 34426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Token.NativeMethodInfoPtr_get_Kind_Public_get_Type_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600032F RID: 815 RVA: 0x000119E0 File Offset: 0x0000FBE0
		[CallerCount(132)]
		[CachedScanResults(RefRangeStart = 34294, RefRangeEnd = 34426, XrefRangeStart = 34294, XrefRangeEnd = 34426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator Token.Type(Token token)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref token;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Token.NativeMethodInfoPtr_op_Implicit_Public_Static_Type_Token_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000330 RID: 816 RVA: 0x00011A34 File Offset: 0x0000FC34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1130335, XrefRangeEnd = 1130338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Token.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000331 RID: 817 RVA: 0x00011A70 File Offset: 0x0000FC70
		// Note: this type is marked as 'beforefieldinit'.
		static Token()
		{
			Il2CppClassPointerStore<Token>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Net.Http.dll", "System.Net.Http.Headers", "Token");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Token>.NativeClassPtr);
			Token.NativeFieldInfoPtr_Empty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Token>.NativeClassPtr, "Empty");
			Token.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Token>.NativeClassPtr, "type");
			Token.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Token>.NativeClassPtr, "<StartPosition>k__BackingField");
			Token.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Token>.NativeClassPtr, "<EndPosition>k__BackingField");
			Token.NativeMethodInfoPtr__ctor_Public_Void_Type_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Token>.NativeClassPtr, 100663637);
			Token.NativeMethodInfoPtr_get_StartPosition_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Token>.NativeClassPtr, 100663638);
			Token.NativeMethodInfoPtr_set_StartPosition_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Token>.NativeClassPtr, 100663639);
			Token.NativeMethodInfoPtr_get_EndPosition_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Token>.NativeClassPtr, 100663640);
			Token.NativeMethodInfoPtr_set_EndPosition_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Token>.NativeClassPtr, 100663641);
			Token.NativeMethodInfoPtr_get_Kind_Public_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Token>.NativeClassPtr, 100663642);
			Token.NativeMethodInfoPtr_op_Implicit_Public_Static_Type_Token_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Token>.NativeClassPtr, 100663643);
			Token.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Token>.NativeClassPtr, 100663644);
		}

		// Token: 0x06000332 RID: 818 RVA: 0x00011B90 File Offset: 0x0000FD90
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Token>.NativeClassPtr, ref this));
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000333 RID: 819 RVA: 0x00011BA4 File Offset: 0x0000FDA4
		// (set) Token: 0x06000334 RID: 820 RVA: 0x00011BC2 File Offset: 0x0000FDC2
		public unsafe static Token Empty
		{
			get
			{
				Token token;
				IL2CPP.il2cpp_field_static_get_value(Token.NativeFieldInfoPtr_Empty, (void*)(&token));
				return token;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Token.NativeFieldInfoPtr_Empty, (void*)(&value));
			}
		}

		// Token: 0x0400021A RID: 538
		private static readonly IntPtr NativeFieldInfoPtr_Empty;

		// Token: 0x0400021B RID: 539
		private static readonly IntPtr NativeFieldInfoPtr_type;

		// Token: 0x0400021C RID: 540
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x0400021D RID: 541
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

		// Token: 0x0400021E RID: 542
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_Int32_Int32_0;

		// Token: 0x0400021F RID: 543
		private static readonly IntPtr NativeMethodInfoPtr_get_StartPosition_Public_get_Int32_0;

		// Token: 0x04000220 RID: 544
		private static readonly IntPtr NativeMethodInfoPtr_set_StartPosition_Private_set_Void_Int32_0;

		// Token: 0x04000221 RID: 545
		private static readonly IntPtr NativeMethodInfoPtr_get_EndPosition_Public_get_Int32_0;

		// Token: 0x04000222 RID: 546
		private static readonly IntPtr NativeMethodInfoPtr_set_EndPosition_Private_set_Void_Int32_0;

		// Token: 0x04000223 RID: 547
		private static readonly IntPtr NativeMethodInfoPtr_get_Kind_Public_get_Type_0;

		// Token: 0x04000224 RID: 548
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_Type_Token_0;

		// Token: 0x04000225 RID: 549
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000226 RID: 550
		[FieldOffset(0)]
		public readonly Token.Type type;

		// Token: 0x04000227 RID: 551
		[FieldOffset(4)]
		public int field_Private_Int32_0;

		// Token: 0x04000228 RID: 552
		[FieldOffset(8)]
		public int field_Private_Int32_1;

		// Token: 0x02000041 RID: 65
		public enum Type
		{
			// Token: 0x0400022A RID: 554
			Error,
			// Token: 0x0400022B RID: 555
			End,
			// Token: 0x0400022C RID: 556
			Token,
			// Token: 0x0400022D RID: 557
			QuotedString,
			// Token: 0x0400022E RID: 558
			SeparatorEqual,
			// Token: 0x0400022F RID: 559
			SeparatorSemicolon,
			// Token: 0x04000230 RID: 560
			SeparatorSlash,
			// Token: 0x04000231 RID: 561
			SeparatorDash,
			// Token: 0x04000232 RID: 562
			SeparatorComma,
			// Token: 0x04000233 RID: 563
			OpenParens
		}
	}
}
