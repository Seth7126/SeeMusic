using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements.StyleSheets.Syntax
{
	// Token: 0x02000376 RID: 886
	public sealed class StyleSyntaxToken : ValueType
	{
		// Token: 0x06002FAF RID: 12207 RVA: 0x000DFB1C File Offset: 0x000DDD1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 676449, XrefRangeEnd = 676450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StyleSyntaxToken(StyleSyntaxTokenType t)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StyleSyntaxToken>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSyntaxToken.NativeMethodInfoPtr__ctor_Public_Void_StyleSyntaxTokenType_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002FB0 RID: 12208 RVA: 0x000DFB80 File Offset: 0x000DDD80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 676450, XrefRangeEnd = 676451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StyleSyntaxToken(StyleSyntaxTokenType type, string text)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StyleSyntaxToken>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(text);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSyntaxToken.NativeMethodInfoPtr__ctor_Public_Void_StyleSyntaxTokenType_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FB1 RID: 12209 RVA: 0x000DFBFC File Offset: 0x000DDDFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 676451, XrefRangeEnd = 676452, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StyleSyntaxToken(StyleSyntaxTokenType type, int number)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StyleSyntaxToken>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref number;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSyntaxToken.NativeMethodInfoPtr__ctor_Public_Void_StyleSyntaxTokenType_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FB2 RID: 12210 RVA: 0x000DFC74 File Offset: 0x000DDE74
		// Note: this type is marked as 'beforefieldinit'.
		static StyleSyntaxToken()
		{
			Il2CppClassPointerStore<StyleSyntaxToken>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.StyleSheets.Syntax", "StyleSyntaxToken");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StyleSyntaxToken>.NativeClassPtr);
			StyleSyntaxToken.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleSyntaxToken>.NativeClassPtr, "type");
			StyleSyntaxToken.NativeFieldInfoPtr_text = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleSyntaxToken>.NativeClassPtr, "text");
			StyleSyntaxToken.NativeFieldInfoPtr_number = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleSyntaxToken>.NativeClassPtr, "number");
			StyleSyntaxToken.NativeMethodInfoPtr__ctor_Public_Void_StyleSyntaxTokenType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSyntaxToken>.NativeClassPtr, 100668681);
			StyleSyntaxToken.NativeMethodInfoPtr__ctor_Public_Void_StyleSyntaxTokenType_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSyntaxToken>.NativeClassPtr, 100668682);
			StyleSyntaxToken.NativeMethodInfoPtr__ctor_Public_Void_StyleSyntaxTokenType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSyntaxToken>.NativeClassPtr, 100668683);
		}

		// Token: 0x06002FB3 RID: 12211 RVA: 0x0000679C File Offset: 0x0000499C
		public StyleSyntaxToken(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06002FB4 RID: 12212 RVA: 0x000DFD1C File Offset: 0x000DDF1C
		public StyleSyntaxToken()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StyleSyntaxToken>.NativeClassPtr))
		{
		}

		// Token: 0x17000F06 RID: 3846
		// (get) Token: 0x06002FB5 RID: 12213 RVA: 0x000DFD30 File Offset: 0x000DDF30
		// (set) Token: 0x06002FB6 RID: 12214 RVA: 0x000DFD58 File Offset: 0x000DDF58
		public unsafe StyleSyntaxTokenType type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSyntaxToken.NativeFieldInfoPtr_type);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSyntaxToken.NativeFieldInfoPtr_type)) = value;
			}
		}

		// Token: 0x17000F07 RID: 3847
		// (get) Token: 0x06002FB7 RID: 12215 RVA: 0x000DFD7C File Offset: 0x000DDF7C
		// (set) Token: 0x06002FB8 RID: 12216 RVA: 0x000DFDA5 File Offset: 0x000DDFA5
		public unsafe string text
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSyntaxToken.NativeFieldInfoPtr_text);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSyntaxToken.NativeFieldInfoPtr_text), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000F08 RID: 3848
		// (get) Token: 0x06002FB9 RID: 12217 RVA: 0x000DFDCC File Offset: 0x000DDFCC
		// (set) Token: 0x06002FBA RID: 12218 RVA: 0x000DFDF4 File Offset: 0x000DDFF4
		public unsafe int number
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSyntaxToken.NativeFieldInfoPtr_number);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSyntaxToken.NativeFieldInfoPtr_number)) = value;
			}
		}

		// Token: 0x04002214 RID: 8724
		private static readonly IntPtr NativeFieldInfoPtr_type;

		// Token: 0x04002215 RID: 8725
		private static readonly IntPtr NativeFieldInfoPtr_text;

		// Token: 0x04002216 RID: 8726
		private static readonly IntPtr NativeFieldInfoPtr_number;

		// Token: 0x04002217 RID: 8727
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_StyleSyntaxTokenType_0;

		// Token: 0x04002218 RID: 8728
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_StyleSyntaxTokenType_String_0;

		// Token: 0x04002219 RID: 8729
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_StyleSyntaxTokenType_Int32_0;
	}
}
