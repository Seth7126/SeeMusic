using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;
using Il2CppSystem.Text;

namespace Il2CppSystem.Security.Util
{
	// Token: 0x02000381 RID: 897
	public sealed class Tokenizer : Object
	{
		// Token: 0x06002B79 RID: 11129 RVA: 0x000F9668 File Offset: 0x000F7868
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1311025, XrefRangeEnd = 1311030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BasicInitialization()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tokenizer.NativeMethodInfoPtr_BasicInitialization_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B7A RID: 11130 RVA: 0x000F96AC File Offset: 0x000F78AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1311030, XrefRangeEnd = 1311034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Recycle()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tokenizer.NativeMethodInfoPtr_Recycle_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B7B RID: 11131 RVA: 0x000F96F0 File Offset: 0x000F78F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1311034, XrefRangeEnd = 1311041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Tokenizer(string input)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Tokenizer>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tokenizer.NativeMethodInfoPtr__ctor_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B7C RID: 11132 RVA: 0x000F9754 File Offset: 0x000F7954
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1311047, RefRangeEnd = 1311048, XrefRangeStart = 1311041, XrefRangeEnd = 1311047, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ChangeFormat(Encoding encoding)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(encoding);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tokenizer.NativeMethodInfoPtr_ChangeFormat_Internal_Void_Encoding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B7D RID: 11133 RVA: 0x000F97B0 File Offset: 0x000F79B0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1311072, RefRangeEnd = 1311075, XrefRangeStart = 1311048, XrefRangeEnd = 1311072, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetTokens(TokenizerStream stream, int maxNum, bool endAfterKet)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxNum;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endAfterKet;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tokenizer.NativeMethodInfoPtr_GetTokens_Internal_Void_TokenizerStream_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B7E RID: 11134 RVA: 0x000F9830 File Offset: 0x000F7A30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1311075, XrefRangeEnd = 1311077, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetStringToken()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tokenizer.NativeMethodInfoPtr_GetStringToken_Private_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06002B7F RID: 11135 RVA: 0x000F987C File Offset: 0x000F7A7C
		// Note: this type is marked as 'beforefieldinit'.
		static Tokenizer()
		{
			Il2CppClassPointerStore<Tokenizer>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Util", "Tokenizer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Tokenizer>.NativeClassPtr);
			Tokenizer.NativeFieldInfoPtr_LineNo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tokenizer>.NativeClassPtr, "LineNo");
			Tokenizer.NativeFieldInfoPtr__inProcessingTag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tokenizer>.NativeClassPtr, "_inProcessingTag");
			Tokenizer.NativeFieldInfoPtr__inBytes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tokenizer>.NativeClassPtr, "_inBytes");
			Tokenizer.NativeFieldInfoPtr__inChars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tokenizer>.NativeClassPtr, "_inChars");
			Tokenizer.NativeFieldInfoPtr__inString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tokenizer>.NativeClassPtr, "_inString");
			Tokenizer.NativeFieldInfoPtr__inIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tokenizer>.NativeClassPtr, "_inIndex");
			Tokenizer.NativeFieldInfoPtr__inSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tokenizer>.NativeClassPtr, "_inSize");
			Tokenizer.NativeFieldInfoPtr__inSavedCharacter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tokenizer>.NativeClassPtr, "_inSavedCharacter");
			Tokenizer.NativeFieldInfoPtr__inTokenSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tokenizer>.NativeClassPtr, "_inTokenSource");
			Tokenizer.NativeFieldInfoPtr__inTokenReader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tokenizer>.NativeClassPtr, "_inTokenReader");
			Tokenizer.NativeFieldInfoPtr__maker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tokenizer>.NativeClassPtr, "_maker");
			Tokenizer.NativeFieldInfoPtr__searchStrings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tokenizer>.NativeClassPtr, "_searchStrings");
			Tokenizer.NativeFieldInfoPtr__replaceStrings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tokenizer>.NativeClassPtr, "_replaceStrings");
			Tokenizer.NativeFieldInfoPtr__inNestedIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tokenizer>.NativeClassPtr, "_inNestedIndex");
			Tokenizer.NativeFieldInfoPtr__inNestedSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tokenizer>.NativeClassPtr, "_inNestedSize");
			Tokenizer.NativeFieldInfoPtr__inNestedString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tokenizer>.NativeClassPtr, "_inNestedString");
			Tokenizer.NativeMethodInfoPtr_BasicInitialization_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tokenizer>.NativeClassPtr, 100669588);
			Tokenizer.NativeMethodInfoPtr_Recycle_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tokenizer>.NativeClassPtr, 100669589);
			Tokenizer.NativeMethodInfoPtr__ctor_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tokenizer>.NativeClassPtr, 100669590);
			Tokenizer.NativeMethodInfoPtr_ChangeFormat_Internal_Void_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tokenizer>.NativeClassPtr, 100669591);
			Tokenizer.NativeMethodInfoPtr_GetTokens_Internal_Void_TokenizerStream_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tokenizer>.NativeClassPtr, 100669592);
			Tokenizer.NativeMethodInfoPtr_GetStringToken_Private_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tokenizer>.NativeClassPtr, 100669593);
		}

		// Token: 0x06002B80 RID: 11136 RVA: 0x0000215C File Offset: 0x0000035C
		public Tokenizer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170008E4 RID: 2276
		// (get) Token: 0x06002B81 RID: 11137 RVA: 0x000F9A64 File Offset: 0x000F7C64
		// (set) Token: 0x06002B82 RID: 11138 RVA: 0x000F9A8C File Offset: 0x000F7C8C
		public unsafe int LineNo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.NativeFieldInfoPtr_LineNo);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.NativeFieldInfoPtr_LineNo)) = value;
			}
		}

		// Token: 0x170008E5 RID: 2277
		// (get) Token: 0x06002B83 RID: 11139 RVA: 0x000F9AB0 File Offset: 0x000F7CB0
		// (set) Token: 0x06002B84 RID: 11140 RVA: 0x000F9AD8 File Offset: 0x000F7CD8
		public unsafe int _inProcessingTag
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.NativeFieldInfoPtr__inProcessingTag);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.NativeFieldInfoPtr__inProcessingTag)) = value;
			}
		}

		// Token: 0x170008E6 RID: 2278
		// (get) Token: 0x06002B85 RID: 11141 RVA: 0x000F9AFC File Offset: 0x000F7CFC
		// (set) Token: 0x06002B86 RID: 11142 RVA: 0x000F9B30 File Offset: 0x000F7D30
		public unsafe Il2CppStructArray<byte> _inBytes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.NativeFieldInfoPtr__inBytes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.NativeFieldInfoPtr__inBytes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008E7 RID: 2279
		// (get) Token: 0x06002B87 RID: 11143 RVA: 0x000F9B58 File Offset: 0x000F7D58
		// (set) Token: 0x06002B88 RID: 11144 RVA: 0x000F9B8C File Offset: 0x000F7D8C
		public unsafe Il2CppStructArray<char> _inChars
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.NativeFieldInfoPtr__inChars);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.NativeFieldInfoPtr__inChars), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008E8 RID: 2280
		// (get) Token: 0x06002B89 RID: 11145 RVA: 0x000F9BB4 File Offset: 0x000F7DB4
		// (set) Token: 0x06002B8A RID: 11146 RVA: 0x000F9BDD File Offset: 0x000F7DDD
		public unsafe string _inString
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.NativeFieldInfoPtr__inString);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.NativeFieldInfoPtr__inString), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170008E9 RID: 2281
		// (get) Token: 0x06002B8B RID: 11147 RVA: 0x000F9C04 File Offset: 0x000F7E04
		// (set) Token: 0x06002B8C RID: 11148 RVA: 0x000F9C2C File Offset: 0x000F7E2C
		public unsafe int _inIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.NativeFieldInfoPtr__inIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.NativeFieldInfoPtr__inIndex)) = value;
			}
		}

		// Token: 0x170008EA RID: 2282
		// (get) Token: 0x06002B8D RID: 11149 RVA: 0x000F9C50 File Offset: 0x000F7E50
		// (set) Token: 0x06002B8E RID: 11150 RVA: 0x000F9C78 File Offset: 0x000F7E78
		public unsafe int _inSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.NativeFieldInfoPtr__inSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.NativeFieldInfoPtr__inSize)) = value;
			}
		}

		// Token: 0x170008EB RID: 2283
		// (get) Token: 0x06002B8F RID: 11151 RVA: 0x000F9C9C File Offset: 0x000F7E9C
		// (set) Token: 0x06002B90 RID: 11152 RVA: 0x000F9CC4 File Offset: 0x000F7EC4
		public unsafe int _inSavedCharacter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.NativeFieldInfoPtr__inSavedCharacter);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.NativeFieldInfoPtr__inSavedCharacter)) = value;
			}
		}

		// Token: 0x170008EC RID: 2284
		// (get) Token: 0x06002B91 RID: 11153 RVA: 0x000F9CE8 File Offset: 0x000F7EE8
		// (set) Token: 0x06002B92 RID: 11154 RVA: 0x000F9D10 File Offset: 0x000F7F10
		public unsafe Tokenizer.TokenSource _inTokenSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.NativeFieldInfoPtr__inTokenSource);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.NativeFieldInfoPtr__inTokenSource)) = value;
			}
		}

		// Token: 0x170008ED RID: 2285
		// (get) Token: 0x06002B93 RID: 11155 RVA: 0x000F9D34 File Offset: 0x000F7F34
		// (set) Token: 0x06002B94 RID: 11156 RVA: 0x000F9D68 File Offset: 0x000F7F68
		public unsafe Tokenizer.ITokenReader _inTokenReader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.NativeFieldInfoPtr__inTokenReader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Tokenizer.ITokenReader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.NativeFieldInfoPtr__inTokenReader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008EE RID: 2286
		// (get) Token: 0x06002B95 RID: 11157 RVA: 0x000F9D90 File Offset: 0x000F7F90
		// (set) Token: 0x06002B96 RID: 11158 RVA: 0x000F9DC4 File Offset: 0x000F7FC4
		public unsafe Tokenizer.StringMaker _maker
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.NativeFieldInfoPtr__maker);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Tokenizer.StringMaker>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.NativeFieldInfoPtr__maker), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008EF RID: 2287
		// (get) Token: 0x06002B97 RID: 11159 RVA: 0x000F9DEC File Offset: 0x000F7FEC
		// (set) Token: 0x06002B98 RID: 11160 RVA: 0x000F9E20 File Offset: 0x000F8020
		public unsafe Il2CppStringArray _searchStrings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.NativeFieldInfoPtr__searchStrings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.NativeFieldInfoPtr__searchStrings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008F0 RID: 2288
		// (get) Token: 0x06002B99 RID: 11161 RVA: 0x000F9E48 File Offset: 0x000F8048
		// (set) Token: 0x06002B9A RID: 11162 RVA: 0x000F9E7C File Offset: 0x000F807C
		public unsafe Il2CppStringArray _replaceStrings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.NativeFieldInfoPtr__replaceStrings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.NativeFieldInfoPtr__replaceStrings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008F1 RID: 2289
		// (get) Token: 0x06002B9B RID: 11163 RVA: 0x000F9EA4 File Offset: 0x000F80A4
		// (set) Token: 0x06002B9C RID: 11164 RVA: 0x000F9ECC File Offset: 0x000F80CC
		public unsafe int _inNestedIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.NativeFieldInfoPtr__inNestedIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.NativeFieldInfoPtr__inNestedIndex)) = value;
			}
		}

		// Token: 0x170008F2 RID: 2290
		// (get) Token: 0x06002B9D RID: 11165 RVA: 0x000F9EF0 File Offset: 0x000F80F0
		// (set) Token: 0x06002B9E RID: 11166 RVA: 0x000F9F18 File Offset: 0x000F8118
		public unsafe int _inNestedSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.NativeFieldInfoPtr__inNestedSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.NativeFieldInfoPtr__inNestedSize)) = value;
			}
		}

		// Token: 0x170008F3 RID: 2291
		// (get) Token: 0x06002B9F RID: 11167 RVA: 0x000F9F3C File Offset: 0x000F813C
		// (set) Token: 0x06002BA0 RID: 11168 RVA: 0x000F9F65 File Offset: 0x000F8165
		public unsafe string _inNestedString
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.NativeFieldInfoPtr__inNestedString);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.NativeFieldInfoPtr__inNestedString), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040026CC RID: 9932
		private static readonly IntPtr NativeFieldInfoPtr_LineNo;

		// Token: 0x040026CD RID: 9933
		private static readonly IntPtr NativeFieldInfoPtr__inProcessingTag;

		// Token: 0x040026CE RID: 9934
		private static readonly IntPtr NativeFieldInfoPtr__inBytes;

		// Token: 0x040026CF RID: 9935
		private static readonly IntPtr NativeFieldInfoPtr__inChars;

		// Token: 0x040026D0 RID: 9936
		private static readonly IntPtr NativeFieldInfoPtr__inString;

		// Token: 0x040026D1 RID: 9937
		private static readonly IntPtr NativeFieldInfoPtr__inIndex;

		// Token: 0x040026D2 RID: 9938
		private static readonly IntPtr NativeFieldInfoPtr__inSize;

		// Token: 0x040026D3 RID: 9939
		private static readonly IntPtr NativeFieldInfoPtr__inSavedCharacter;

		// Token: 0x040026D4 RID: 9940
		private static readonly IntPtr NativeFieldInfoPtr__inTokenSource;

		// Token: 0x040026D5 RID: 9941
		private static readonly IntPtr NativeFieldInfoPtr__inTokenReader;

		// Token: 0x040026D6 RID: 9942
		private static readonly IntPtr NativeFieldInfoPtr__maker;

		// Token: 0x040026D7 RID: 9943
		private static readonly IntPtr NativeFieldInfoPtr__searchStrings;

		// Token: 0x040026D8 RID: 9944
		private static readonly IntPtr NativeFieldInfoPtr__replaceStrings;

		// Token: 0x040026D9 RID: 9945
		private static readonly IntPtr NativeFieldInfoPtr__inNestedIndex;

		// Token: 0x040026DA RID: 9946
		private static readonly IntPtr NativeFieldInfoPtr__inNestedSize;

		// Token: 0x040026DB RID: 9947
		private static readonly IntPtr NativeFieldInfoPtr__inNestedString;

		// Token: 0x040026DC RID: 9948
		private static readonly IntPtr NativeMethodInfoPtr_BasicInitialization_Internal_Void_0;

		// Token: 0x040026DD RID: 9949
		private static readonly IntPtr NativeMethodInfoPtr_Recycle_Public_Void_0;

		// Token: 0x040026DE RID: 9950
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_0;

		// Token: 0x040026DF RID: 9951
		private static readonly IntPtr NativeMethodInfoPtr_ChangeFormat_Internal_Void_Encoding_0;

		// Token: 0x040026E0 RID: 9952
		private static readonly IntPtr NativeMethodInfoPtr_GetTokens_Internal_Void_TokenizerStream_Int32_Boolean_0;

		// Token: 0x040026E1 RID: 9953
		private static readonly IntPtr NativeMethodInfoPtr_GetStringToken_Private_String_0;

		// Token: 0x02000382 RID: 898
		public enum TokenSource
		{
			// Token: 0x040026E3 RID: 9955
			UnicodeByteArray,
			// Token: 0x040026E4 RID: 9956
			UTF8ByteArray,
			// Token: 0x040026E5 RID: 9957
			ASCIIByteArray,
			// Token: 0x040026E6 RID: 9958
			CharArray,
			// Token: 0x040026E7 RID: 9959
			String,
			// Token: 0x040026E8 RID: 9960
			NestedStrings,
			// Token: 0x040026E9 RID: 9961
			Other
		}

		// Token: 0x02000383 RID: 899
		[Serializable]
		public sealed class StringMaker : Object
		{
			// Token: 0x06002BA1 RID: 11169 RVA: 0x000F9F8C File Offset: 0x000F818C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1310999, RefRangeEnd = 1311000, XrefRangeStart = 1310998, XrefRangeEnd = 1310999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static uint HashString(string str)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tokenizer.StringMaker.NativeMethodInfoPtr_HashString_Private_Static_UInt32_String_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002BA2 RID: 11170 RVA: 0x000F9FE4 File Offset: 0x000F81E4
			[CallerCount(0)]
			public unsafe static uint HashCharArray(Il2CppStructArray<char> a, int l)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref l;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tokenizer.StringMaker.NativeMethodInfoPtr_HashCharArray_Private_Static_UInt32_Il2CppStructArray_1_Char_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06002BA3 RID: 11171 RVA: 0x000FA050 File Offset: 0x000F8250
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1311009, RefRangeEnd = 1311010, XrefRangeStart = 1311000, XrefRangeEnd = 1311009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe StringMaker()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Tokenizer.StringMaker>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tokenizer.StringMaker.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002BA4 RID: 11172 RVA: 0x000FA09C File Offset: 0x000F829C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1311010, XrefRangeEnd = 1311011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool CompareStringAndChars(string str, Il2CppStructArray<char> a, int l)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(a);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref l;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tokenizer.StringMaker.NativeMethodInfoPtr_CompareStringAndChars_Private_Boolean_String_Il2CppStructArray_1_Char_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06002BA5 RID: 11173 RVA: 0x000FA130 File Offset: 0x000F8330
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1311020, RefRangeEnd = 1311023, XrefRangeStart = 1311011, XrefRangeEnd = 1311020, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string MakeString()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tokenizer.StringMaker.NativeMethodInfoPtr_MakeString_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06002BA6 RID: 11174 RVA: 0x000FA17C File Offset: 0x000F837C
			// Note: this type is marked as 'beforefieldinit'.
			static StringMaker()
			{
				Il2CppClassPointerStore<Tokenizer.StringMaker>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Tokenizer>.NativeClassPtr, "StringMaker");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Tokenizer.StringMaker>.NativeClassPtr);
				Tokenizer.StringMaker.NativeFieldInfoPtr_aStrings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tokenizer.StringMaker>.NativeClassPtr, "aStrings");
				Tokenizer.StringMaker.NativeFieldInfoPtr_cStringsMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tokenizer.StringMaker>.NativeClassPtr, "cStringsMax");
				Tokenizer.StringMaker.NativeFieldInfoPtr_cStringsUsed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tokenizer.StringMaker>.NativeClassPtr, "cStringsUsed");
				Tokenizer.StringMaker.NativeFieldInfoPtr__outStringBuilder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tokenizer.StringMaker>.NativeClassPtr, "_outStringBuilder");
				Tokenizer.StringMaker.NativeFieldInfoPtr__outChars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tokenizer.StringMaker>.NativeClassPtr, "_outChars");
				Tokenizer.StringMaker.NativeFieldInfoPtr__outIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tokenizer.StringMaker>.NativeClassPtr, "_outIndex");
				Tokenizer.StringMaker.NativeMethodInfoPtr_HashString_Private_Static_UInt32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tokenizer.StringMaker>.NativeClassPtr, 100669594);
				Tokenizer.StringMaker.NativeMethodInfoPtr_HashCharArray_Private_Static_UInt32_Il2CppStructArray_1_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tokenizer.StringMaker>.NativeClassPtr, 100669595);
				Tokenizer.StringMaker.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tokenizer.StringMaker>.NativeClassPtr, 100669596);
				Tokenizer.StringMaker.NativeMethodInfoPtr_CompareStringAndChars_Private_Boolean_String_Il2CppStructArray_1_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tokenizer.StringMaker>.NativeClassPtr, 100669597);
				Tokenizer.StringMaker.NativeMethodInfoPtr_MakeString_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tokenizer.StringMaker>.NativeClassPtr, 100669598);
			}

			// Token: 0x06002BA7 RID: 11175 RVA: 0x0000215C File Offset: 0x0000035C
			public StringMaker(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170008F4 RID: 2292
			// (get) Token: 0x06002BA8 RID: 11176 RVA: 0x000FA284 File Offset: 0x000F8484
			// (set) Token: 0x06002BA9 RID: 11177 RVA: 0x000FA2B8 File Offset: 0x000F84B8
			public unsafe Il2CppStringArray aStrings
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.StringMaker.NativeFieldInfoPtr_aStrings);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.StringMaker.NativeFieldInfoPtr_aStrings), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170008F5 RID: 2293
			// (get) Token: 0x06002BAA RID: 11178 RVA: 0x000FA2E0 File Offset: 0x000F84E0
			// (set) Token: 0x06002BAB RID: 11179 RVA: 0x000FA308 File Offset: 0x000F8508
			public unsafe uint cStringsMax
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.StringMaker.NativeFieldInfoPtr_cStringsMax);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.StringMaker.NativeFieldInfoPtr_cStringsMax)) = value;
				}
			}

			// Token: 0x170008F6 RID: 2294
			// (get) Token: 0x06002BAC RID: 11180 RVA: 0x000FA32C File Offset: 0x000F852C
			// (set) Token: 0x06002BAD RID: 11181 RVA: 0x000FA354 File Offset: 0x000F8554
			public unsafe uint cStringsUsed
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.StringMaker.NativeFieldInfoPtr_cStringsUsed);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.StringMaker.NativeFieldInfoPtr_cStringsUsed)) = value;
				}
			}

			// Token: 0x170008F7 RID: 2295
			// (get) Token: 0x06002BAE RID: 11182 RVA: 0x000FA378 File Offset: 0x000F8578
			// (set) Token: 0x06002BAF RID: 11183 RVA: 0x000FA3AC File Offset: 0x000F85AC
			public unsafe StringBuilder _outStringBuilder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.StringMaker.NativeFieldInfoPtr__outStringBuilder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.StringMaker.NativeFieldInfoPtr__outStringBuilder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170008F8 RID: 2296
			// (get) Token: 0x06002BB0 RID: 11184 RVA: 0x000FA3D4 File Offset: 0x000F85D4
			// (set) Token: 0x06002BB1 RID: 11185 RVA: 0x000FA408 File Offset: 0x000F8608
			public unsafe Il2CppStructArray<char> _outChars
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.StringMaker.NativeFieldInfoPtr__outChars);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.StringMaker.NativeFieldInfoPtr__outChars), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170008F9 RID: 2297
			// (get) Token: 0x06002BB2 RID: 11186 RVA: 0x000FA430 File Offset: 0x000F8630
			// (set) Token: 0x06002BB3 RID: 11187 RVA: 0x000FA458 File Offset: 0x000F8658
			public unsafe int _outIndex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.StringMaker.NativeFieldInfoPtr__outIndex);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.StringMaker.NativeFieldInfoPtr__outIndex)) = value;
				}
			}

			// Token: 0x040026EA RID: 9962
			private static readonly IntPtr NativeFieldInfoPtr_aStrings;

			// Token: 0x040026EB RID: 9963
			private static readonly IntPtr NativeFieldInfoPtr_cStringsMax;

			// Token: 0x040026EC RID: 9964
			private static readonly IntPtr NativeFieldInfoPtr_cStringsUsed;

			// Token: 0x040026ED RID: 9965
			private static readonly IntPtr NativeFieldInfoPtr__outStringBuilder;

			// Token: 0x040026EE RID: 9966
			private static readonly IntPtr NativeFieldInfoPtr__outChars;

			// Token: 0x040026EF RID: 9967
			private static readonly IntPtr NativeFieldInfoPtr__outIndex;

			// Token: 0x040026F0 RID: 9968
			private static readonly IntPtr NativeMethodInfoPtr_HashString_Private_Static_UInt32_String_0;

			// Token: 0x040026F1 RID: 9969
			private static readonly IntPtr NativeMethodInfoPtr_HashCharArray_Private_Static_UInt32_Il2CppStructArray_1_Char_Int32_0;

			// Token: 0x040026F2 RID: 9970
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040026F3 RID: 9971
			private static readonly IntPtr NativeMethodInfoPtr_CompareStringAndChars_Private_Boolean_String_Il2CppStructArray_1_Char_Int32_0;

			// Token: 0x040026F4 RID: 9972
			private static readonly IntPtr NativeMethodInfoPtr_MakeString_Public_String_0;
		}

		// Token: 0x02000384 RID: 900
		public class ITokenReader : Il2CppObjectBase
		{
			// Token: 0x06002BB4 RID: 11188 RVA: 0x000FA47C File Offset: 0x000F867C
			[CallerCount(0)]
			public unsafe virtual int Read()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Tokenizer.ITokenReader.NativeMethodInfoPtr_Read_Public_Abstract_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06002BB5 RID: 11189 RVA: 0x000FA4D7 File Offset: 0x000F86D7
			// Note: this type is marked as 'beforefieldinit'.
			static ITokenReader()
			{
				Il2CppClassPointerStore<Tokenizer.ITokenReader>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Tokenizer>.NativeClassPtr, "ITokenReader");
				Tokenizer.ITokenReader.NativeMethodInfoPtr_Read_Public_Abstract_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tokenizer.ITokenReader>.NativeClassPtr, 100669599);
			}

			// Token: 0x06002BB6 RID: 11190 RVA: 0x000068BA File Offset: 0x00004ABA
			public ITokenReader(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040026F5 RID: 9973
			private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Abstract_Virtual_New_Int32_0;
		}

		// Token: 0x02000385 RID: 901
		public class StreamTokenReader : Object
		{
			// Token: 0x06002BB7 RID: 11191 RVA: 0x000FA504 File Offset: 0x000F8704
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1311023, XrefRangeEnd = 1311025, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe StreamTokenReader(StreamReader input)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Tokenizer.StreamTokenReader>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(input);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tokenizer.StreamTokenReader.NativeMethodInfoPtr__ctor_Internal_Void_StreamReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002BB8 RID: 11192 RVA: 0x000FA568 File Offset: 0x000F8768
			[CallerCount(0)]
			public unsafe virtual int Read()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Tokenizer.StreamTokenReader.NativeMethodInfoPtr_Read_Public_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x170008FC RID: 2300
			// (get) Token: 0x06002BB9 RID: 11193 RVA: 0x000FA5C4 File Offset: 0x000F87C4
			public unsafe int NumCharEncountered
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tokenizer.StreamTokenReader.NativeMethodInfoPtr_get_NumCharEncountered_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002BBA RID: 11194 RVA: 0x000FA614 File Offset: 0x000F8814
			// Note: this type is marked as 'beforefieldinit'.
			static StreamTokenReader()
			{
				Il2CppClassPointerStore<Tokenizer.StreamTokenReader>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Tokenizer>.NativeClassPtr, "StreamTokenReader");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Tokenizer.StreamTokenReader>.NativeClassPtr);
				Tokenizer.StreamTokenReader.NativeFieldInfoPtr__in = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tokenizer.StreamTokenReader>.NativeClassPtr, "_in");
				Tokenizer.StreamTokenReader.NativeFieldInfoPtr__numCharRead = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tokenizer.StreamTokenReader>.NativeClassPtr, "_numCharRead");
				Tokenizer.StreamTokenReader.NativeMethodInfoPtr__ctor_Internal_Void_StreamReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tokenizer.StreamTokenReader>.NativeClassPtr, 100669600);
				Tokenizer.StreamTokenReader.NativeMethodInfoPtr_Read_Public_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tokenizer.StreamTokenReader>.NativeClassPtr, 100669601);
				Tokenizer.StreamTokenReader.NativeMethodInfoPtr_get_NumCharEncountered_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tokenizer.StreamTokenReader>.NativeClassPtr, 100669602);
			}

			// Token: 0x06002BBB RID: 11195 RVA: 0x0000215C File Offset: 0x0000035C
			public StreamTokenReader(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170008FA RID: 2298
			// (get) Token: 0x06002BBC RID: 11196 RVA: 0x000FA6A4 File Offset: 0x000F88A4
			// (set) Token: 0x06002BBD RID: 11197 RVA: 0x000FA6D8 File Offset: 0x000F88D8
			public unsafe StreamReader _in
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.StreamTokenReader.NativeFieldInfoPtr__in);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<StreamReader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.StreamTokenReader.NativeFieldInfoPtr__in), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170008FB RID: 2299
			// (get) Token: 0x06002BBE RID: 11198 RVA: 0x000FA700 File Offset: 0x000F8900
			// (set) Token: 0x06002BBF RID: 11199 RVA: 0x000FA728 File Offset: 0x000F8928
			public unsafe int _numCharRead
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.StreamTokenReader.NativeFieldInfoPtr__numCharRead);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tokenizer.StreamTokenReader.NativeFieldInfoPtr__numCharRead)) = value;
				}
			}

			// Token: 0x040026F6 RID: 9974
			private static readonly IntPtr NativeFieldInfoPtr__in;

			// Token: 0x040026F7 RID: 9975
			private static readonly IntPtr NativeFieldInfoPtr__numCharRead;

			// Token: 0x040026F8 RID: 9976
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_StreamReader_0;

			// Token: 0x040026F9 RID: 9977
			private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Virtual_New_Int32_0;

			// Token: 0x040026FA RID: 9978
			private static readonly IntPtr NativeMethodInfoPtr_get_NumCharEncountered_Internal_get_Int32_0;
		}
	}
}
