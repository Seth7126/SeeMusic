using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics;
using Il2CppMicrosoft.CSharp.RuntimeBinder.Syntax;
using Il2CppSystem;
using Il2CppSystem.Text;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Errors
{
	// Token: 0x020000E6 RID: 230
	public sealed class UserStringBuilder : ValueType
	{
		// Token: 0x06000B21 RID: 2849 RVA: 0x00041C8C File Offset: 0x0003FE8C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 976144, RefRangeEnd = 976148, XrefRangeStart = 976139, XrefRangeEnd = 976144, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BeginString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserStringBuilder.NativeMethodInfoPtr_BeginString_Private_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B22 RID: 2850 RVA: 0x00041CD4 File Offset: 0x0003FED4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 976149, RefRangeEnd = 976151, XrefRangeStart = 976148, XrefRangeEnd = 976149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string EndString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserStringBuilder.NativeMethodInfoPtr_EndString_Private_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000B23 RID: 2851 RVA: 0x00041D24 File Offset: 0x0003FF24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976151, XrefRangeEnd = 976160, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ErrSK(EnumPrivateSealedvaSK11SKSKSKSKSKSKSKUnique sk)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sk;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserStringBuilder.NativeMethodInfoPtr_ErrSK_Private_Static_String_EnumPrivateSealedvaSK11SKSKSKSKSKSKSKUnique_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000B24 RID: 2852 RVA: 0x00041D74 File Offset: 0x0003FF74
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 976171, RefRangeEnd = 976172, XrefRangeStart = 976160, XrefRangeEnd = 976171, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ErrAppendParamList(TypeArray @params, bool isParamArray)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@params);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isParamArray;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserStringBuilder.NativeMethodInfoPtr_ErrAppendParamList_Private_Void_TypeArray_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B25 RID: 2853 RVA: 0x00041DE8 File Offset: 0x0003FFE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976172, XrefRangeEnd = 976174, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ErrAppendString(string str)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserStringBuilder.NativeMethodInfoPtr_ErrAppendString_Private_Void_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B26 RID: 2854 RVA: 0x00041E48 File Offset: 0x00040048
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976174, XrefRangeEnd = 976176, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ErrAppendChar(char ch)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserStringBuilder.NativeMethodInfoPtr_ErrAppendChar_Private_Void_Char_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B27 RID: 2855 RVA: 0x00041EA4 File Offset: 0x000400A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976176, XrefRangeEnd = 976183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ErrAppendPrintf(string format, Il2CppReferenceArray<Object> args = null)
		{
			if (args == null)
			{
				args = new Il2CppReferenceArray<Object>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserStringBuilder.NativeMethodInfoPtr_ErrAppendPrintf_Private_Void_String_Il2CppReferenceArray_1_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B28 RID: 2856 RVA: 0x00041F30 File Offset: 0x00040130
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 976192, RefRangeEnd = 976196, XrefRangeStart = 976183, XrefRangeEnd = 976192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ErrAppendName(Name name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserStringBuilder.NativeMethodInfoPtr_ErrAppendName_Private_Void_Name_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B29 RID: 2857 RVA: 0x00041F90 File Offset: 0x00040190
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976196, XrefRangeEnd = 976198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ErrAppendParentSym(Symbol sym, SubstContext pctx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sym);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pctx);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserStringBuilder.NativeMethodInfoPtr_ErrAppendParentSym_Private_Void_Symbol_SubstContext_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B2A RID: 2858 RVA: 0x00042008 File Offset: 0x00040208
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 976215, RefRangeEnd = 976219, XrefRangeStart = 976198, XrefRangeEnd = 976215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ErrAppendParentCore(Symbol parent, SubstContext pctx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parent);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pctx);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserStringBuilder.NativeMethodInfoPtr_ErrAppendParentCore_Private_Void_Symbol_SubstContext_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B2B RID: 2859 RVA: 0x00042080 File Offset: 0x00040280
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 976231, RefRangeEnd = 976232, XrefRangeStart = 976219, XrefRangeEnd = 976231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ErrAppendTypeParameters(TypeArray @params, SubstContext pctx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@params);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pctx);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserStringBuilder.NativeMethodInfoPtr_ErrAppendTypeParameters_Private_Void_TypeArray_SubstContext_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B2C RID: 2860 RVA: 0x000420F8 File Offset: 0x000402F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976232, XrefRangeEnd = 976258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ErrAppendMethod(MethodSymbol meth, SubstContext pctx, bool fArgs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(meth);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pctx);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fArgs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserStringBuilder.NativeMethodInfoPtr_ErrAppendMethod_Private_Void_MethodSymbol_SubstContext_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B2D RID: 2861 RVA: 0x00042184 File Offset: 0x00040384
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976258, XrefRangeEnd = 976268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ErrAppendIndexer(IndexerSymbol indexer, SubstContext pctx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(indexer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pctx);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserStringBuilder.NativeMethodInfoPtr_ErrAppendIndexer_Private_Void_IndexerSymbol_SubstContext_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B2E RID: 2862 RVA: 0x000421FC File Offset: 0x000403FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976268, XrefRangeEnd = 976275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ErrAppendProperty(PropertySymbol prop, SubstContext pctx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(prop);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pctx);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserStringBuilder.NativeMethodInfoPtr_ErrAppendProperty_Private_Void_PropertySymbol_SubstContext_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B2F RID: 2863 RVA: 0x00042274 File Offset: 0x00040474
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976275, XrefRangeEnd = 976278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ErrAppendId(MessageID id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserStringBuilder.NativeMethodInfoPtr_ErrAppendId_Private_Void_MessageID_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B30 RID: 2864 RVA: 0x000422D0 File Offset: 0x000404D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976278, XrefRangeEnd = 976279, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ErrAppendSym(Symbol sym, SubstContext pctx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sym);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pctx);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserStringBuilder.NativeMethodInfoPtr_ErrAppendSym_Private_Void_Symbol_SubstContext_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B31 RID: 2865 RVA: 0x00042348 File Offset: 0x00040548
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 976300, RefRangeEnd = 976306, XrefRangeStart = 976279, XrefRangeEnd = 976300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ErrAppendSym(Symbol sym, SubstContext pctx, bool fArgs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sym);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pctx);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fArgs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserStringBuilder.NativeMethodInfoPtr_ErrAppendSym_Private_Void_Symbol_SubstContext_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B32 RID: 2866 RVA: 0x000423D4 File Offset: 0x000405D4
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 976368, RefRangeEnd = 976376, XrefRangeStart = 976306, XrefRangeEnd = 976368, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ErrAppendType(CType pType, SubstContext pctx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pctx);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserStringBuilder.NativeMethodInfoPtr_ErrAppendType_Private_Void_CType_SubstContext_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B33 RID: 2867 RVA: 0x0004244C File Offset: 0x0004064C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 976421, RefRangeEnd = 976422, XrefRangeStart = 976376, XrefRangeEnd = 976421, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ErrArgToString(out string psz, ErrArg parg, out bool fUserStrings)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = 0;
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parg);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &fUserStrings;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(UserStringBuilder.NativeMethodInfoPtr_ErrArgToString_Public_Boolean_byref_String_ErrArg_byref_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			psz = IL2CPP.Il2CppStringToManaged(intPtr);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000B34 RID: 2868 RVA: 0x000424F4 File Offset: 0x000406F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976422, XrefRangeEnd = 976423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ErrId(MessageID id)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserStringBuilder.NativeMethodInfoPtr_ErrId_Private_Static_String_MessageID_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000B35 RID: 2869 RVA: 0x00042542 File Offset: 0x00040742
		public void ErrAppendPrintf(string format, params Object[] args)
		{
			this.ErrAppendPrintf(format, new Il2CppReferenceArray<Object>(args));
		}

		// Token: 0x06000B36 RID: 2870 RVA: 0x00042558 File Offset: 0x00040758
		// Note: this type is marked as 'beforefieldinit'.
		static UserStringBuilder()
		{
			Il2CppClassPointerStore<UserStringBuilder>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Errors", "UserStringBuilder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UserStringBuilder>.NativeClassPtr);
			UserStringBuilder.NativeFieldInfoPtr__strBuilder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UserStringBuilder>.NativeClassPtr, "_strBuilder");
			UserStringBuilder.NativeMethodInfoPtr_BeginString_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserStringBuilder>.NativeClassPtr, 100664867);
			UserStringBuilder.NativeMethodInfoPtr_EndString_Private_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserStringBuilder>.NativeClassPtr, 100664868);
			UserStringBuilder.NativeMethodInfoPtr_ErrSK_Private_Static_String_EnumPrivateSealedvaSK11SKSKSKSKSKSKSKUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserStringBuilder>.NativeClassPtr, 100664869);
			UserStringBuilder.NativeMethodInfoPtr_ErrAppendParamList_Private_Void_TypeArray_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserStringBuilder>.NativeClassPtr, 100664870);
			UserStringBuilder.NativeMethodInfoPtr_ErrAppendString_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserStringBuilder>.NativeClassPtr, 100664871);
			UserStringBuilder.NativeMethodInfoPtr_ErrAppendChar_Private_Void_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserStringBuilder>.NativeClassPtr, 100664872);
			UserStringBuilder.NativeMethodInfoPtr_ErrAppendPrintf_Private_Void_String_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserStringBuilder>.NativeClassPtr, 100664873);
			UserStringBuilder.NativeMethodInfoPtr_ErrAppendName_Private_Void_Name_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserStringBuilder>.NativeClassPtr, 100664874);
			UserStringBuilder.NativeMethodInfoPtr_ErrAppendParentSym_Private_Void_Symbol_SubstContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserStringBuilder>.NativeClassPtr, 100664875);
			UserStringBuilder.NativeMethodInfoPtr_ErrAppendParentCore_Private_Void_Symbol_SubstContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserStringBuilder>.NativeClassPtr, 100664876);
			UserStringBuilder.NativeMethodInfoPtr_ErrAppendTypeParameters_Private_Void_TypeArray_SubstContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserStringBuilder>.NativeClassPtr, 100664877);
			UserStringBuilder.NativeMethodInfoPtr_ErrAppendMethod_Private_Void_MethodSymbol_SubstContext_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserStringBuilder>.NativeClassPtr, 100664878);
			UserStringBuilder.NativeMethodInfoPtr_ErrAppendIndexer_Private_Void_IndexerSymbol_SubstContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserStringBuilder>.NativeClassPtr, 100664879);
			UserStringBuilder.NativeMethodInfoPtr_ErrAppendProperty_Private_Void_PropertySymbol_SubstContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserStringBuilder>.NativeClassPtr, 100664880);
			UserStringBuilder.NativeMethodInfoPtr_ErrAppendId_Private_Void_MessageID_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserStringBuilder>.NativeClassPtr, 100664881);
			UserStringBuilder.NativeMethodInfoPtr_ErrAppendSym_Private_Void_Symbol_SubstContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserStringBuilder>.NativeClassPtr, 100664882);
			UserStringBuilder.NativeMethodInfoPtr_ErrAppendSym_Private_Void_Symbol_SubstContext_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserStringBuilder>.NativeClassPtr, 100664883);
			UserStringBuilder.NativeMethodInfoPtr_ErrAppendType_Private_Void_CType_SubstContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserStringBuilder>.NativeClassPtr, 100664884);
			UserStringBuilder.NativeMethodInfoPtr_ErrArgToString_Public_Boolean_byref_String_ErrArg_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserStringBuilder>.NativeClassPtr, 100664885);
			UserStringBuilder.NativeMethodInfoPtr_ErrId_Private_Static_String_MessageID_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserStringBuilder>.NativeClassPtr, 100664886);
		}

		// Token: 0x06000B37 RID: 2871 RVA: 0x00002218 File Offset: 0x00000418
		public UserStringBuilder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000B38 RID: 2872 RVA: 0x0004272C File Offset: 0x0004092C
		public UserStringBuilder()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UserStringBuilder>.NativeClassPtr))
		{
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06000B39 RID: 2873 RVA: 0x00042740 File Offset: 0x00040940
		// (set) Token: 0x06000B3A RID: 2874 RVA: 0x00042774 File Offset: 0x00040974
		public unsafe StringBuilder _strBuilder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserStringBuilder.NativeFieldInfoPtr__strBuilder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserStringBuilder.NativeFieldInfoPtr__strBuilder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000B87 RID: 2951
		private static readonly IntPtr NativeFieldInfoPtr__strBuilder;

		// Token: 0x04000B88 RID: 2952
		private static readonly IntPtr NativeMethodInfoPtr_BeginString_Private_Void_0;

		// Token: 0x04000B89 RID: 2953
		private static readonly IntPtr NativeMethodInfoPtr_EndString_Private_String_0;

		// Token: 0x04000B8A RID: 2954
		private static readonly IntPtr NativeMethodInfoPtr_ErrSK_Private_Static_String_EnumPrivateSealedvaSK11SKSKSKSKSKSKSKUnique_0;

		// Token: 0x04000B8B RID: 2955
		private static readonly IntPtr NativeMethodInfoPtr_ErrAppendParamList_Private_Void_TypeArray_Boolean_0;

		// Token: 0x04000B8C RID: 2956
		private static readonly IntPtr NativeMethodInfoPtr_ErrAppendString_Private_Void_String_0;

		// Token: 0x04000B8D RID: 2957
		private static readonly IntPtr NativeMethodInfoPtr_ErrAppendChar_Private_Void_Char_0;

		// Token: 0x04000B8E RID: 2958
		private static readonly IntPtr NativeMethodInfoPtr_ErrAppendPrintf_Private_Void_String_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04000B8F RID: 2959
		private static readonly IntPtr NativeMethodInfoPtr_ErrAppendName_Private_Void_Name_0;

		// Token: 0x04000B90 RID: 2960
		private static readonly IntPtr NativeMethodInfoPtr_ErrAppendParentSym_Private_Void_Symbol_SubstContext_0;

		// Token: 0x04000B91 RID: 2961
		private static readonly IntPtr NativeMethodInfoPtr_ErrAppendParentCore_Private_Void_Symbol_SubstContext_0;

		// Token: 0x04000B92 RID: 2962
		private static readonly IntPtr NativeMethodInfoPtr_ErrAppendTypeParameters_Private_Void_TypeArray_SubstContext_0;

		// Token: 0x04000B93 RID: 2963
		private static readonly IntPtr NativeMethodInfoPtr_ErrAppendMethod_Private_Void_MethodSymbol_SubstContext_Boolean_0;

		// Token: 0x04000B94 RID: 2964
		private static readonly IntPtr NativeMethodInfoPtr_ErrAppendIndexer_Private_Void_IndexerSymbol_SubstContext_0;

		// Token: 0x04000B95 RID: 2965
		private static readonly IntPtr NativeMethodInfoPtr_ErrAppendProperty_Private_Void_PropertySymbol_SubstContext_0;

		// Token: 0x04000B96 RID: 2966
		private static readonly IntPtr NativeMethodInfoPtr_ErrAppendId_Private_Void_MessageID_0;

		// Token: 0x04000B97 RID: 2967
		private static readonly IntPtr NativeMethodInfoPtr_ErrAppendSym_Private_Void_Symbol_SubstContext_0;

		// Token: 0x04000B98 RID: 2968
		private static readonly IntPtr NativeMethodInfoPtr_ErrAppendSym_Private_Void_Symbol_SubstContext_Boolean_0;

		// Token: 0x04000B99 RID: 2969
		private static readonly IntPtr NativeMethodInfoPtr_ErrAppendType_Private_Void_CType_SubstContext_0;

		// Token: 0x04000B9A RID: 2970
		private static readonly IntPtr NativeMethodInfoPtr_ErrArgToString_Public_Boolean_byref_String_ErrArg_byref_Boolean_0;

		// Token: 0x04000B9B RID: 2971
		private static readonly IntPtr NativeMethodInfoPtr_ErrId_Private_Static_String_MessageID_0;
	}
}
