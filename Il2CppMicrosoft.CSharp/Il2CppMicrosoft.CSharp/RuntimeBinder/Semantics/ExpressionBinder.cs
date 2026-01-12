using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.CSharp.RuntimeBinder.Errors;
using Il2CppMicrosoft.CSharp.RuntimeBinder.Syntax;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x02000035 RID: 53
	public sealed class ExpressionBinder : ValueType
	{
		// Token: 0x0600022A RID: 554 RVA: 0x0000EEEC File Offset: 0x0000D0EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 965472, XrefRangeEnd = 965490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BetterType WhichMethodIsBetterTieBreaker(CandidateFunctionMember node1, CandidateFunctionMember node2, CType pTypeThrough, ArgInfos args)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(node2);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pTypeThrough);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_WhichMethodIsBetterTieBreaker_Private_Static_BetterType_CandidateFunctionMember_CandidateFunctionMember_CType_ArgInfos_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600022B RID: 555 RVA: 0x0000EF8C File Offset: 0x0000D18C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 965506, RefRangeEnd = 965508, XrefRangeStart = 965490, XrefRangeEnd = 965506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BetterType CompareTypes(TypeArray ta1, TypeArray ta2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ta1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ta2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_CompareTypes_Private_Static_BetterType_TypeArray_TypeArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600022C RID: 556 RVA: 0x0000EFFC File Offset: 0x0000D1FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 965508, XrefRangeEnd = 965512, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int FindName(List<Name> names, Name name)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(names);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_FindName_Private_Static_Int32_List_1_Name_Name_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0000F06C File Offset: 0x0000D26C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 965548, RefRangeEnd = 965552, XrefRangeStart = 965512, XrefRangeEnd = 965548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypeArray RearrangeNamedArguments(TypeArray pta, MethPropWithInst mpwi, CType pTypeThrough, ArgInfos args)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pta);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mpwi);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pTypeThrough);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_RearrangeNamedArguments_Private_Static_TypeArray_TypeArray_MethPropWithInst_CType_ArgInfos_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr3) : null;
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0000F114 File Offset: 0x0000D314
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 965574, RefRangeEnd = 965576, XrefRangeStart = 965552, XrefRangeEnd = 965574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BetterType WhichMethodIsBetter(CandidateFunctionMember node1, CandidateFunctionMember node2, CType pTypeThrough, ArgInfos args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(node2);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pTypeThrough);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_WhichMethodIsBetter_Private_BetterType_CandidateFunctionMember_CandidateFunctionMember_CType_ArgInfos_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0000F1C8 File Offset: 0x0000D3C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 965588, RefRangeEnd = 965589, XrefRangeStart = 965576, XrefRangeEnd = 965588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BetterType WhichConversionIsBetter(CType argType, CType p1, CType p2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(argType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(p1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(p2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_WhichConversionIsBetter_Private_BetterType_CType_CType_CType_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0000F264 File Offset: 0x0000D464
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 965623, RefRangeEnd = 965625, XrefRangeStart = 965589, XrefRangeEnd = 965623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CandidateFunctionMember FindBestMethod(List<CandidateFunctionMember> list, CType pTypeThrough, ArgInfos args, out CandidateFunctionMember methAmbig1, out CandidateFunctionMember methAmbig2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pTypeThrough);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_FindBestMethod_Private_CandidateFunctionMember_List_1_CandidateFunctionMember_CType_ArgInfos_byref_CandidateFunctionMember_byref_CandidateFunctionMember_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			methAmbig1 = ((intPtr5 == 0) ? null : new CandidateFunctionMember(intPtr5));
			IntPtr intPtr6 = intPtr2;
			methAmbig2 = ((intPtr6 == 0) ? null : new CandidateFunctionMember(intPtr6));
			IntPtr intPtr7 = intPtr3;
			return (intPtr7 != 0) ? Il2CppObjectPool.Get<CandidateFunctionMember>(intPtr7) : null;
		}

		// Token: 0x06000231 RID: 561 RVA: 0x0000F364 File Offset: 0x0000D564
		[CallerCount(0)]
		public unsafe static void RoundToFloat(double d, out float f)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref d;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &f;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_RoundToFloat_Private_Static_Void_Double_byref_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0000F3C0 File Offset: 0x0000D5C0
		[CallerCount(941)]
		[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long I64(long x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_I64_Private_Static_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000233 RID: 563 RVA: 0x0000F414 File Offset: 0x0000D614
		[CallerCount(941)]
		[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long I64(ulong x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_I64_Private_Static_Int64_UInt64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0000F468 File Offset: 0x0000D668
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 965629, RefRangeEnd = 965636, XrefRangeStart = 965625, XrefRangeEnd = 965629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ConvKind GetConvKind(PredefinedType ptSrc, PredefinedType ptDst)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ptSrc;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ptDst;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_GetConvKind_Private_Static_ConvKind_PredefinedType_PredefinedType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0000F4D0 File Offset: 0x0000D6D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 965636, XrefRangeEnd = 965640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool isUserDefinedConversion(PredefinedType ptSrc, PredefinedType ptDst)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ptSrc;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ptDst;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_isUserDefinedConversion_Private_Static_Boolean_PredefinedType_PredefinedType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000236 RID: 566 RVA: 0x0000F538 File Offset: 0x0000D738
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 965644, RefRangeEnd = 965646, XrefRangeStart = 965640, XrefRangeEnd = 965644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BetterType WhichSimpleConversionIsBetter(PredefinedType pt1, PredefinedType pt2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pt1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pt2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_WhichSimpleConversionIsBetter_Private_BetterType_PredefinedType_PredefinedType_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0000F5B4 File Offset: 0x0000D7B4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 965659, RefRangeEnd = 965662, XrefRangeStart = 965646, XrefRangeEnd = 965659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BetterType WhichTypeIsBetter(PredefinedType pt1, PredefinedType pt2, CType typeGiven)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pt1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pt2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeGiven);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_WhichTypeIsBetter_Private_BetterType_PredefinedType_PredefinedType_CType_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000238 RID: 568 RVA: 0x0000F648 File Offset: 0x0000D848
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 965674, RefRangeEnd = 965678, XrefRangeStart = 965662, XrefRangeEnd = 965674, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BetterType WhichTypeIsBetter(CType type1, CType type2, CType typeGiven)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type2);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeGiven);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_WhichTypeIsBetter_Private_BetterType_CType_CType_CType_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0000F6E4 File Offset: 0x0000D8E4
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 965682, RefRangeEnd = 965695, XrefRangeStart = 965678, XrefRangeEnd = 965682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool canConvert(CType src, CType dest, EnumPrivateSealedvaNOSTISCHFO7vSTUnique flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(src);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dest);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_canConvert_Private_Boolean_CType_CType_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600023A RID: 570 RVA: 0x0000F77C File Offset: 0x0000D97C
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 965699, RefRangeEnd = 965706, XrefRangeStart = 965695, XrefRangeEnd = 965699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool canConvert(CType src, CType dest)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(src);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_canConvert_Public_Boolean_CType_CType_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600023B RID: 571 RVA: 0x0000F800 File Offset: 0x0000DA00
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 965713, RefRangeEnd = 965732, XrefRangeStart = 965706, XrefRangeEnd = 965713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool canConvert(Expr expr, CType dest)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_canConvert_Private_Boolean_Expr_CType_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600023C RID: 572 RVA: 0x0000F884 File Offset: 0x0000DA84
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 965736, RefRangeEnd = 965737, XrefRangeStart = 965732, XrefRangeEnd = 965736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool canConvert(Expr expr, CType dest, EnumPrivateSealedvaNOSTISCHFO7vSTUnique flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dest);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_canConvert_Private_Boolean_Expr_CType_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0000F91C File Offset: 0x0000DB1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 965737, XrefRangeEnd = 965741, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr mustConvertCore(Expr expr, CType destExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destExpr);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_mustConvertCore_Private_Expr_Expr_CType_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0000F9A8 File Offset: 0x0000DBA8
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 965752, RefRangeEnd = 965758, XrefRangeStart = 965741, XrefRangeEnd = 965752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr mustConvertCore(Expr expr, CType dest, EnumPrivateSealedvaNOSTISCHFO7vSTUnique flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dest);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_mustConvertCore_Private_Expr_Expr_CType_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0000FA48 File Offset: 0x0000DC48
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 965762, RefRangeEnd = 965763, XrefRangeStart = 965758, XrefRangeEnd = 965762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr tryConvert(Expr expr, CType dest)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_tryConvert_Public_Expr_Expr_CType_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0000FAD4 File Offset: 0x0000DCD4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 965767, RefRangeEnd = 965772, XrefRangeStart = 965763, XrefRangeEnd = 965767, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr tryConvert(Expr expr, CType dest, EnumPrivateSealedvaNOSTISCHFO7vSTUnique flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dest);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_tryConvert_Private_Expr_Expr_CType_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x06000241 RID: 577 RVA: 0x0000FB74 File Offset: 0x0000DD74
		[CallerCount(17)]
		[CachedScanResults(RefRangeStart = 965779, RefRangeEnd = 965796, XrefRangeStart = 965772, XrefRangeEnd = 965779, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr mustConvert(Expr expr, CType dest)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_mustConvert_Public_Expr_Expr_CType_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0000FC00 File Offset: 0x0000DE00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 965796, XrefRangeEnd = 965800, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr mustConvert(Expr expr, CType dest, EnumPrivateSealedvaNOSTISCHFO7vSTUnique flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dest);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_mustConvert_Private_Expr_Expr_CType_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x06000243 RID: 579 RVA: 0x0000FCA0 File Offset: 0x0000DEA0
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 965816, RefRangeEnd = 965831, XrefRangeStart = 965800, XrefRangeEnd = 965816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr mustCastCore(Expr expr, CType dest, EnumPrivateSealedvaNOSTISCHFO7vSTUnique flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dest);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_mustCastCore_Private_Expr_Expr_CType_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x06000244 RID: 580 RVA: 0x0000FD40 File Offset: 0x0000DF40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 965831, XrefRangeEnd = 965852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RuntimeBinderException CantConvert(Expr expr, CType dest)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_CantConvert_Private_Static_RuntimeBinderException_Expr_CType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RuntimeBinderException>(intPtr3) : null;
		}

		// Token: 0x06000245 RID: 581 RVA: 0x0000FDB8 File Offset: 0x0000DFB8
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 965859, RefRangeEnd = 965877, XrefRangeStart = 965852, XrefRangeEnd = 965859, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr mustCast(Expr expr, CType dest)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_mustCast_Public_Expr_Expr_CType_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x06000246 RID: 582 RVA: 0x0000FE44 File Offset: 0x0000E044
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 965881, RefRangeEnd = 965885, XrefRangeStart = 965877, XrefRangeEnd = 965881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr mustCast(Expr expr, CType dest, EnumPrivateSealedvaNOSTISCHFO7vSTUnique flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dest);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_mustCast_Public_Expr_Expr_CType_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0000FEE4 File Offset: 0x0000E0E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 965894, RefRangeEnd = 965895, XrefRangeStart = 965885, XrefRangeEnd = 965894, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr MustCastInUncheckedContext(Expr expr, CType dest, EnumPrivateSealedvaNOSTISCHFO7vSTUnique flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dest);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_MustCastInUncheckedContext_Private_Expr_Expr_CType_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x06000248 RID: 584 RVA: 0x0000FF84 File Offset: 0x0000E184
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 965899, RefRangeEnd = 965903, XrefRangeStart = 965895, XrefRangeEnd = 965899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool canCast(CType src, CType dest, EnumPrivateSealedvaNOSTISCHFO7vSTUnique flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(src);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dest);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_canCast_Private_Boolean_CType_CType_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000249 RID: 585 RVA: 0x0001001C File Offset: 0x0000E21C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 965909, RefRangeEnd = 965914, XrefRangeStart = 965903, XrefRangeEnd = 965909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool BindImplicitConversion(Expr pSourceExpr, CType pSourceType, CType destinationType, EnumPrivateSealedvaNOSTISCHFO7vSTUnique flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pSourceExpr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pSourceType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destinationType);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindImplicitConversion_Private_Boolean_Expr_CType_CType_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600024A RID: 586 RVA: 0x000100CC File Offset: 0x0000E2CC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 965920, RefRangeEnd = 965922, XrefRangeStart = 965914, XrefRangeEnd = 965920, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool BindImplicitConversion(Expr pSourceExpr, CType pSourceType, CType destinationType, out Expr ppDestinationExpr, EnumPrivateSealedvaNOSTISCHFO7vSTUnique flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pSourceExpr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pSourceType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destinationType);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindImplicitConversion_Private_Boolean_Expr_CType_CType_byref_Expr_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			ppDestinationExpr = ((intPtr4 == 0) ? null : new Expr(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x0600024B RID: 587 RVA: 0x000101AC File Offset: 0x0000E3AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 965928, RefRangeEnd = 965929, XrefRangeStart = 965922, XrefRangeEnd = 965928, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool BindImplicitConversion(Expr pSourceExpr, CType pSourceType, CType destinationType, bool needsExprDest, out Expr ppDestinationExpr, EnumPrivateSealedvaNOSTISCHFO7vSTUnique flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pSourceExpr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pSourceType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destinationType);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref needsExprDest;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindImplicitConversion_Private_Boolean_Expr_CType_CType_Boolean_byref_Expr_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			ppDestinationExpr = ((intPtr4 == 0) ? null : new Expr(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x0600024C RID: 588 RVA: 0x000102A0 File Offset: 0x0000E4A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 965935, RefRangeEnd = 965936, XrefRangeStart = 965929, XrefRangeEnd = 965935, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool BindExplicitConversion(Expr pSourceExpr, CType pSourceType, CType destinationType, bool needsExprDest, out Expr ppDestinationExpr, EnumPrivateSealedvaNOSTISCHFO7vSTUnique flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pSourceExpr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pSourceType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destinationType);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref needsExprDest;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindExplicitConversion_Private_Boolean_Expr_CType_CType_Boolean_byref_Expr_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			ppDestinationExpr = ((intPtr4 == 0) ? null : new Expr(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x0600024D RID: 589 RVA: 0x00010394 File Offset: 0x0000E594
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 965942, RefRangeEnd = 965943, XrefRangeStart = 965936, XrefRangeEnd = 965942, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool BindExplicitConversion(Expr pSourceExpr, CType pSourceType, CType destinationType, out Expr ppDestinationExpr, EnumPrivateSealedvaNOSTISCHFO7vSTUnique flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pSourceExpr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pSourceType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destinationType);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindExplicitConversion_Private_Boolean_Expr_CType_CType_byref_Expr_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			ppDestinationExpr = ((intPtr4 == 0) ? null : new Expr(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x0600024E RID: 590 RVA: 0x00010474 File Offset: 0x0000E674
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 965949, RefRangeEnd = 965951, XrefRangeStart = 965943, XrefRangeEnd = 965949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool BindExplicitConversion(Expr pSourceExpr, CType pSourceType, CType destinationType, EnumPrivateSealedvaNOSTISCHFO7vSTUnique flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pSourceExpr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pSourceType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destinationType);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindExplicitConversion_Private_Boolean_Expr_CType_CType_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600024F RID: 591 RVA: 0x00010524 File Offset: 0x0000E724
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 966153, RefRangeEnd = 966157, XrefRangeStart = 965951, XrefRangeEnd = 966153, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool bindUserDefinedConversion(Expr exprSrc, CType typeSrc, CType typeDst, bool needExprDest, out Expr pexprDst, bool fImplicitOnly)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exprSrc);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeSrc);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeDst);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref needExprDest;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fImplicitOnly;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_bindUserDefinedConversion_Private_Boolean_Expr_CType_CType_Boolean_byref_Expr_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			pexprDst = ((intPtr4 == 0) ? null : new Expr(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000250 RID: 592 RVA: 0x00010618 File Offset: 0x0000E818
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 966157, XrefRangeEnd = 966188, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RuntimeBinderException HandleAmbiguity(CType typeSrc, CType typeDst, List<UdConvInfo> prguci, int iuciBestSrc, int iuciBestDst)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeSrc);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeDst);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(prguci);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref iuciBestSrc;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref iuciBestDst;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_HandleAmbiguity_Private_Static_RuntimeBinderException_CType_CType_List_1_UdConvInfo_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RuntimeBinderException>(intPtr3) : null;
		}

		// Token: 0x06000251 RID: 593 RVA: 0x000106CC File Offset: 0x0000E8CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 966188, XrefRangeEnd = 966194, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MarkAsIntermediateConversion(Expr pExpr)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_MarkAsIntermediateConversion_Private_Static_Void_Expr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000252 RID: 594 RVA: 0x00010718 File Offset: 0x0000E918
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 966198, RefRangeEnd = 966200, XrefRangeStart = 966194, XrefRangeEnd = 966198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr BindUDConversionCore(Expr pFrom, CType pTypeFrom, CType pTypeTo, CType pTypeDestination, MethWithInst mwiBest)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pFrom);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pTypeFrom);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pTypeTo);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pTypeDestination);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mwiBest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindUDConversionCore_Private_Expr_Expr_CType_CType_CType_MethWithInst_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x06000253 RID: 595 RVA: 0x000107EC File Offset: 0x0000E9EC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 966208, RefRangeEnd = 966210, XrefRangeStart = 966200, XrefRangeEnd = 966208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr BindUDConversionCore(Expr pFrom, CType pTypeFrom, CType pTypeTo, CType pTypeDestination, MethWithInst mwiBest, out Expr ppTransformedArgument)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pFrom);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pTypeFrom);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pTypeTo);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pTypeDestination);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mwiBest);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindUDConversionCore_Private_Expr_Expr_CType_CType_CType_MethWithInst_byref_Expr_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			ppTransformedArgument = ((intPtr4 == 0) ? null : new Expr(intPtr4));
			IntPtr intPtr5 = intPtr2;
			return (intPtr5 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr5) : null;
		}

		// Token: 0x06000254 RID: 596 RVA: 0x000108F0 File Offset: 0x0000EAF0
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 966232, RefRangeEnd = 966237, XrefRangeStart = 966210, XrefRangeEnd = 966232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ConstCastResult bindConstantCast(Expr exprSrc, CType typeDest, bool needExprDest, out Expr pexprDest, bool explicitConversion)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exprSrc);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeDest);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref needExprDest;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref explicitConversion;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_bindConstantCast_Private_ConstCastResult_Expr_CType_Boolean_byref_Expr_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			pexprDest = ((intPtr4 == 0) ? null : new Expr(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000255 RID: 597 RVA: 0x000109CC File Offset: 0x0000EBCC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 966244, RefRangeEnd = 966246, XrefRangeStart = 966237, XrefRangeEnd = 966244, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareSrcTypesBased(CType type1, bool fImplicit1, CType type2, bool fImplicit2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fImplicit1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type2);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fImplicit2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_CompareSrcTypesBased_Private_Int32_CType_Boolean_CType_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000256 RID: 598 RVA: 0x00010A78 File Offset: 0x0000EC78
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 966251, RefRangeEnd = 966253, XrefRangeStart = 966246, XrefRangeEnd = 966251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareDstTypesBased(CType type1, bool fImplicit1, CType type2, bool fImplicit2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fImplicit1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type2);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fImplicit2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_CompareDstTypesBased_Private_Int32_CType_Boolean_CType_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000257 RID: 599 RVA: 0x00010B24 File Offset: 0x0000ED24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 966253, XrefRangeEnd = 966337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Expr BindDecimalConstCast(CType destType, CType srcType, ExprConstant src)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(destType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(srcType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(src);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindDecimalConstCast_Private_Static_Expr_CType_CType_ExprConstant_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x06000258 RID: 600 RVA: 0x00010BB4 File Offset: 0x0000EDB4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 966347, RefRangeEnd = 966348, XrefRangeStart = 966337, XrefRangeEnd = 966347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CanExplicitConversionBeBoundInUncheckedContext(Expr exprSrc, CType typeSrc, CType typeDest, EnumPrivateSealedvaNOSTISCHFO7vSTUnique flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exprSrc);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeSrc);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeDest);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_CanExplicitConversionBeBoundInUncheckedContext_Private_Boolean_Expr_CType_CType_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000259 RID: 601 RVA: 0x00010C64 File Offset: 0x0000EE64
		public unsafe BindingContext Context
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 722961, RefRangeEnd = 722967, XrefRangeStart = 722961, XrefRangeEnd = 722967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_get_Context_Public_get_BindingContext_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new BindingContext(intPtr);
			}
		}

		// Token: 0x0600025A RID: 602 RVA: 0x00010CB4 File Offset: 0x0000EEB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 966348, XrefRangeEnd = 966350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExpressionBinder(BindingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr__ctor_Public_Void_BindingContext_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600025B RID: 603 RVA: 0x00010D20 File Offset: 0x0000EF20
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 966351, RefRangeEnd = 966355, XrefRangeStart = 966350, XrefRangeEnd = 966351, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AggregateType GetPredefindType(PredefinedType pt)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pt;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_GetPredefindType_Private_Static_AggregateType_PredefinedType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateType>(intPtr3) : null;
			}
		}

		// Token: 0x0600025C RID: 604 RVA: 0x00010D7C File Offset: 0x0000EF7C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 966359, RefRangeEnd = 966360, XrefRangeStart = 966355, XrefRangeEnd = 966359, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr GenerateAssignmentConversion(Expr op1, Expr op2, bool allowExplicit)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(op1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(op2);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowExplicit;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_GenerateAssignmentConversion_Private_Expr_Expr_Expr_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x0600025D RID: 605 RVA: 0x00010E1C File Offset: 0x0000F01C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 966366, RefRangeEnd = 966367, XrefRangeStart = 966360, XrefRangeEnd = 966366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr BindAssignment(Expr op1, Expr op2, bool allowExplicit)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(op1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(op2);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowExplicit;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindAssignment_Public_Expr_Expr_Expr_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x0600025E RID: 606 RVA: 0x00010EBC File Offset: 0x0000F0BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 966395, RefRangeEnd = 966396, XrefRangeStart = 966367, XrefRangeEnd = 966395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr BindArrayIndexCore(Expr pOp1, Expr pOp2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pOp1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pOp2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindArrayIndexCore_Internal_Expr_Expr_Expr_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x0600025F RID: 607 RVA: 0x00010F48 File Offset: 0x0000F148
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 966400, RefRangeEnd = 966406, XrefRangeStart = 966396, XrefRangeEnd = 966400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void bindSimpleCast(Expr exprSrc, CType typeDest, out Expr pexprDest)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exprSrc);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeDest);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_bindSimpleCast_Private_Void_Expr_CType_byref_Expr_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			pexprDest = ((intPtr4 == 0) ? null : new Expr(intPtr4));
		}

		// Token: 0x06000260 RID: 608 RVA: 0x00010FF0 File Offset: 0x0000F1F0
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 966420, RefRangeEnd = 966435, XrefRangeStart = 966406, XrefRangeEnd = 966420, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void bindSimpleCast(Expr exprSrc, CType typeDest, out Expr pexprDest, EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique exprFlags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exprSrc);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeDest);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref exprFlags;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_bindSimpleCast_Private_Void_Expr_CType_byref_Expr_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			pexprDest = ((intPtr4 == 0) ? null : new Expr(intPtr4));
		}

		// Token: 0x06000261 RID: 609 RVA: 0x000110A8 File Offset: 0x0000F2A8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 966453, RefRangeEnd = 966455, XrefRangeStart = 966435, XrefRangeEnd = 966453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprCall BindToMethod(MethWithInst mwi, Expr pArguments, ExprMemberGroup pMemGroup, MemLookFlags flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mwi);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pArguments);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pMemGroup);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindToMethod_Private_ExprCall_MethWithInst_Expr_ExprMemberGroup_MemLookFlags_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprCall>(intPtr3) : null;
		}

		// Token: 0x06000262 RID: 610 RVA: 0x00011160 File Offset: 0x0000F360
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 966522, RefRangeEnd = 966523, XrefRangeStart = 966455, XrefRangeEnd = 966522, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr BindToField(Expr pOptionalObject, FieldWithType fwt, BindingFlag bindFlags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pOptionalObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fwt);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bindFlags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindToField_Internal_Expr_Expr_FieldWithType_BindingFlag_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x06000263 RID: 611 RVA: 0x00011200 File Offset: 0x0000F400
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 966604, RefRangeEnd = 966606, XrefRangeStart = 966523, XrefRangeEnd = 966604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprProperty BindToProperty(Expr pObject, PropWithType pwt, BindingFlag bindFlags, Expr args, ExprMemberGroup pMemGroup)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pwt);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bindFlags;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pMemGroup);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindToProperty_Internal_ExprProperty_Expr_PropWithType_BindingFlag_Expr_ExprMemberGroup_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprProperty>(intPtr3) : null;
		}

		// Token: 0x06000264 RID: 612 RVA: 0x000112D0 File Offset: 0x0000F4D0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 966703, RefRangeEnd = 966706, XrefRangeStart = 966606, XrefRangeEnd = 966703, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr bindUDUnop(ExpressionKind ek, Expr arg)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ek;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_bindUDUnop_Internal_Expr_ExpressionKind_Expr_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x06000265 RID: 613 RVA: 0x00011358 File Offset: 0x0000F558
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 966741, RefRangeEnd = 966742, XrefRangeStart = 966706, XrefRangeEnd = 966741, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprCall BindLiftedUDUnop(Expr arg, CType typeArg, MethPropWithInst mpwi)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(arg);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeArg);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mpwi);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindLiftedUDUnop_Private_ExprCall_Expr_CType_MethPropWithInst_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprCall>(intPtr3) : null;
		}

		// Token: 0x06000266 RID: 614 RVA: 0x000113FC File Offset: 0x0000F5FC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 966761, RefRangeEnd = 966763, XrefRangeStart = 966742, XrefRangeEnd = 966761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprCall BindUDUnopCall(Expr arg, CType typeArg, MethPropWithInst mpwi)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(arg);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeArg);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mpwi);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindUDUnopCall_Private_ExprCall_Expr_CType_MethPropWithInst_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprCall>(intPtr3) : null;
		}

		// Token: 0x06000267 RID: 615 RVA: 0x000114A0 File Offset: 0x0000F6A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 966780, RefRangeEnd = 966781, XrefRangeStart = 966763, XrefRangeEnd = 966780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExpressionBinder.GroupToArgsBinderResult BindMethodGroupToArgumentsCore(BindingFlag bindFlags, ExprMemberGroup grp, Expr args, int carg, ExpressionBinder.NamedArgumentsKind namedArgumentsKind)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bindFlags;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(grp);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref carg;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref namedArgumentsKind;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindMethodGroupToArgumentsCore_Private_GroupToArgsBinderResult_BindingFlag_ExprMemberGroup_Expr_Int32_NamedArgumentsKind_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExpressionBinder.GroupToArgsBinderResult>(intPtr3) : null;
		}

		// Token: 0x06000268 RID: 616 RVA: 0x00011564 File Offset: 0x0000F764
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 966803, RefRangeEnd = 966805, XrefRangeStart = 966781, XrefRangeEnd = 966803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprWithArgs BindMethodGroupToArguments(BindingFlag bindFlags, ExprMemberGroup grp, Expr args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bindFlags;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(grp);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindMethodGroupToArguments_Internal_ExprWithArgs_BindingFlag_ExprMemberGroup_Expr_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprWithArgs>(intPtr3) : null;
		}

		// Token: 0x06000269 RID: 617 RVA: 0x00011604 File Offset: 0x0000F804
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 966805, XrefRangeEnd = 966811, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExpressionBinder.NamedArgumentsKind FindNamedArgumentsType(Expr args)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(args);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_FindNamedArgumentsType_Private_Static_NamedArgumentsKind_Expr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600026A RID: 618 RVA: 0x0001165C File Offset: 0x0000F85C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 966844, RefRangeEnd = 966845, XrefRangeStart = 966811, XrefRangeEnd = 966844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RuntimeBinderException BadOperatorTypesError(Expr pOperand1, Expr pOperand2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pOperand1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pOperand2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BadOperatorTypesError_Private_Static_RuntimeBinderException_Expr_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RuntimeBinderException>(intPtr3) : null;
		}

		// Token: 0x0600026B RID: 619 RVA: 0x000116D4 File Offset: 0x0000F8D4
		[CallerCount(0)]
		public unsafe static ErrorCode GetStandardLvalueError(CheckLvalueKind kind)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref kind;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_GetStandardLvalueError_Private_Static_ErrorCode_CheckLvalueKind_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600026C RID: 620 RVA: 0x00011728 File Offset: 0x0000F928
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 966845, XrefRangeEnd = 966849, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckLvalueProp(ExprProperty prop)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(prop);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_CheckLvalueProp_Private_Void_ExprProperty_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600026D RID: 621 RVA: 0x00011788 File Offset: 0x0000F988
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 966858, RefRangeEnd = 966860, XrefRangeStart = 966849, XrefRangeEnd = 966858, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckPropertyAccess(MethWithType mwt, PropWithType pwtSlot, CType type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mwt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pwtSlot);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_CheckPropertyAccess_Private_Void_MethWithType_PropWithType_CType_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600026E RID: 622 RVA: 0x00011818 File Offset: 0x0000FA18
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 966871, RefRangeEnd = 966873, XrefRangeStart = 966860, XrefRangeEnd = 966871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckLvalue(Expr expr, CheckLvalueKind kind)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref kind;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_CheckLvalue_Private_Void_Expr_CheckLvalueKind_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600026F RID: 623 RVA: 0x0001188C File Offset: 0x0000FA8C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 966880, RefRangeEnd = 966881, XrefRangeStart = 966873, XrefRangeEnd = 966880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PostBindMethod(MethWithInst pMWI)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pMWI);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_PostBindMethod_Private_Static_Void_MethWithInst_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000270 RID: 624 RVA: 0x000118D8 File Offset: 0x0000FAD8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 966904, RefRangeEnd = 966905, XrefRangeStart = 966881, XrefRangeEnd = 966904, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PostBindProperty(PropWithType pwt, out MethWithType pmwtGet, out MethWithType pmwtSet)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pwt);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_PostBindProperty_Private_Static_Void_PropWithType_byref_MethWithType_byref_MethWithType_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			pmwtGet = ((intPtr5 == 0) ? null : new MethWithType(intPtr5));
			IntPtr intPtr6 = intPtr2;
			pmwtSet = ((intPtr6 == 0) ? null : new MethWithType(intPtr6));
		}

		// Token: 0x06000271 RID: 625 RVA: 0x00011980 File Offset: 0x0000FB80
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 966929, RefRangeEnd = 966932, XrefRangeStart = 966905, XrefRangeEnd = 966929, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr AdjustMemberObject(SymWithType swt, Expr pObject)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(swt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pObject);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_AdjustMemberObject_Private_Expr_SymWithType_Expr_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x06000272 RID: 626 RVA: 0x00011A0C File Offset: 0x0000FC0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 966932, XrefRangeEnd = 966935, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsMatchingStatic(SymWithType swt, Expr pObject)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(swt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pObject);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_IsMatchingStatic_Private_Static_Boolean_SymWithType_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000273 RID: 627 RVA: 0x00011A7C File Offset: 0x0000FC7C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 966948, RefRangeEnd = 966952, XrefRangeStart = 966935, XrefRangeEnd = 966948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void verifyMethodArgs(ExprWithArgs call, CType callingObjectType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(call);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callingObjectType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_verifyMethodArgs_Private_Void_ExprWithArgs_CType_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000274 RID: 628 RVA: 0x00011AF4 File Offset: 0x0000FCF4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 966984, RefRangeEnd = 966985, XrefRangeStart = 966952, XrefRangeEnd = 966984, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AdjustCallArgumentsForParams(CType callingObjectType, CType type, MethodOrPropertySymbol mp, TypeArray pTypeArgs, Expr argsPtr, out Expr newArgs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callingObjectType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mp);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pTypeArgs);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(argsPtr);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_AdjustCallArgumentsForParams_Private_Void_CType_CType_MethodOrPropertySymbol_TypeArray_Expr_byref_Expr_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			newArgs = ((intPtr4 == 0) ? null : new Expr(intPtr4));
		}

		// Token: 0x06000275 RID: 629 RVA: 0x00011BE4 File Offset: 0x0000FDE4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 967014, RefRangeEnd = 967015, XrefRangeStart = 966985, XrefRangeEnd = 967014, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CType ChooseArrayIndexType(Expr args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(args);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_ChooseArrayIndexType_Internal_CType_Expr_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CType>(intPtr3) : null;
			}
		}

		// Token: 0x06000276 RID: 630 RVA: 0x00011C58 File Offset: 0x0000FE58
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 967042, RefRangeEnd = 967047, XrefRangeStart = 967015, XrefRangeEnd = 967042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FillInArgInfoFromArgList(ArgInfos argInfo, Expr args)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(argInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_FillInArgInfoFromArgList_Internal_Static_Void_ArgInfos_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000277 RID: 631 RVA: 0x00011CBC File Offset: 0x0000FEBC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 967063, RefRangeEnd = 967065, XrefRangeStart = 967047, XrefRangeEnd = 967063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryGetExpandedParams(TypeArray @params, int count, out TypeArray ppExpandedParams)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@params);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_TryGetExpandedParams_Private_Static_Boolean_TypeArray_Int32_byref_TypeArray_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			ppExpandedParams = ((intPtr4 == 0) ? null : new TypeArray(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000278 RID: 632 RVA: 0x00011D58 File Offset: 0x0000FF58
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 967065, RefRangeEnd = 967066, XrefRangeStart = 967065, XrefRangeEnd = 967065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsMethPropCallable(MethodOrPropertySymbol sym, bool requireUC)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sym);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref requireUC;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_IsMethPropCallable_Public_Static_Boolean_MethodOrPropertySymbol_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000279 RID: 633 RVA: 0x00011DC4 File Offset: 0x0000FFC4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 967078, RefRangeEnd = 967079, XrefRangeStart = 967066, XrefRangeEnd = 967078, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsConvInTable(List<UdConvInfo> convTable, MethodSymbol meth, AggregateType ats, bool fSrc, bool fDst)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(convTable);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(meth);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ats);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fSrc;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fDst;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_IsConvInTable_Private_Static_Boolean_List_1_UdConvInfo_MethodSymbol_AggregateType_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600027A RID: 634 RVA: 0x00011E74 File Offset: 0x00010074
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 967083, RefRangeEnd = 967084, XrefRangeStart = 967079, XrefRangeEnd = 967083, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool isConstantInRange(ExprConstant exprSrc, CType typeDest)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exprSrc);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeDest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_isConstantInRange_Private_Static_Boolean_ExprConstant_CType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600027B RID: 635 RVA: 0x00011EE4 File Offset: 0x000100E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 967105, RefRangeEnd = 967106, XrefRangeStart = 967084, XrefRangeEnd = 967105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool isConstantInRange(ExprConstant exprSrc, CType typeDest, bool realsOk)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exprSrc);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeDest);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref realsOk;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_isConstantInRange_Private_Static_Boolean_ExprConstant_CType_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600027C RID: 636 RVA: 0x00011F68 File Offset: 0x00010168
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 967117, RefRangeEnd = 967119, XrefRangeStart = 967106, XrefRangeEnd = 967117, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Name ExpressionKindName(ExpressionKind ek)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ek;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_ExpressionKindName_Private_Static_Name_ExpressionKind_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Name>(intPtr3) : null;
			}
		}

		// Token: 0x0600027D RID: 637 RVA: 0x00011FC4 File Offset: 0x000101C4
		[CallerCount(0)]
		public unsafe static void CheckUnsafe(CType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_CheckUnsafe_Private_Static_Void_CType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x0600027E RID: 638 RVA: 0x00012010 File Offset: 0x00010210
		public unsafe AggregateSymbol ContextForMemberLookup
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 967122, RefRangeEnd = 967123, XrefRangeStart = 967119, XrefRangeEnd = 967122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_get_ContextForMemberLookup_Private_get_AggregateSymbol_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateSymbol>(intPtr3) : null;
			}
		}

		// Token: 0x0600027F RID: 639 RVA: 0x0001206C File Offset: 0x0001026C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 967123, XrefRangeEnd = 967946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprWrap WrapShortLivedExpression(Expr expr)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_WrapShortLivedExpression_Private_Static_ExprWrap_Expr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprWrap>(intPtr3) : null;
			}
		}

		// Token: 0x06000280 RID: 640 RVA: 0x000120CC File Offset: 0x000102CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 967946, XrefRangeEnd = 967947, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprAssignment GenerateOptimizedAssignment(Expr op1, Expr op2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(op1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(op2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_GenerateOptimizedAssignment_Private_Static_ExprAssignment_Expr_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprAssignment>(intPtr3) : null;
		}

		// Token: 0x06000281 RID: 641 RVA: 0x00012144 File Offset: 0x00010344
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 967947, XrefRangeEnd = 967949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CountArguments(Expr args)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(args);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_CountArguments_Internal_Static_Int32_Expr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000282 RID: 642 RVA: 0x0001219C File Offset: 0x0001039C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 967949, XrefRangeEnd = 967954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsNullableConstructor(Expr expr, out ExprCall call)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_IsNullableConstructor_Private_Static_Boolean_Expr_byref_ExprCall_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			call = ((intPtr4 == 0) ? null : new ExprCall(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000283 RID: 643 RVA: 0x00012224 File Offset: 0x00010424
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 967964, RefRangeEnd = 967966, XrefRangeStart = 967954, XrefRangeEnd = 967964, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Expr StripNullableConstructor(Expr pExpr)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_StripNullableConstructor_Private_Static_Expr_Expr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x06000284 RID: 644 RVA: 0x00012284 File Offset: 0x00010484
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 967978, RefRangeEnd = 967979, XrefRangeStart = 967966, XrefRangeEnd = 967978, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Expr BindNubValue(Expr exprSrc)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exprSrc);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindNubValue_Private_Static_Expr_Expr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x06000285 RID: 645 RVA: 0x000122E4 File Offset: 0x000104E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 967979, XrefRangeEnd = 967997, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprCall BindNubNew(Expr exprSrc)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exprSrc);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindNubNew_Private_Static_ExprCall_Expr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprCall>(intPtr3) : null;
			}
		}

		// Token: 0x06000286 RID: 646 RVA: 0x00012344 File Offset: 0x00010544
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 968008, RefRangeEnd = 968009, XrefRangeStart = 967997, XrefRangeEnd = 968008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprBinOp BindUserDefinedBinOp(ExpressionKind ek, ExpressionBinder.BinOpArgInfo info)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ek;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(info);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindUserDefinedBinOp_Private_ExprBinOp_ExpressionKind_BinOpArgInfo_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprBinOp>(intPtr3) : null;
		}

		// Token: 0x06000287 RID: 647 RVA: 0x000123CC File Offset: 0x000105CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 968010, RefRangeEnd = 968011, XrefRangeStart = 968009, XrefRangeEnd = 968010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetSpecialBinopSignatures(List<ExpressionBinder.BinOpFullSig> prgbofs, ExpressionBinder.BinOpArgInfo info)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(prgbofs);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(info);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_GetSpecialBinopSignatures_Private_Boolean_List_1_BinOpFullSig_BinOpArgInfo_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000288 RID: 648 RVA: 0x00012450 File Offset: 0x00010650
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 968071, RefRangeEnd = 968072, XrefRangeStart = 968011, XrefRangeEnd = 968071, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetStandardAndLiftedBinopSignatures(List<ExpressionBinder.BinOpFullSig> rgbofs, ExpressionBinder.BinOpArgInfo info)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rgbofs);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(info);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_GetStandardAndLiftedBinopSignatures_Private_Boolean_List_1_BinOpFullSig_BinOpArgInfo_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000289 RID: 649 RVA: 0x000124D4 File Offset: 0x000106D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 968092, RefRangeEnd = 968093, XrefRangeStart = 968072, XrefRangeEnd = 968092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int FindBestSignatureInList(List<ExpressionBinder.BinOpFullSig> binopSignatures, ExpressionBinder.BinOpArgInfo info)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(binopSignatures);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(info);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_FindBestSignatureInList_Private_Int32_List_1_BinOpFullSig_BinOpArgInfo_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600028A RID: 650 RVA: 0x00012558 File Offset: 0x00010758
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 968107, RefRangeEnd = 968108, XrefRangeStart = 968093, XrefRangeEnd = 968107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprBinOp BindNullEqualityComparison(ExpressionKind ek, ExpressionBinder.BinOpArgInfo info)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ek;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(info);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindNullEqualityComparison_Private_Static_ExprBinOp_ExpressionKind_BinOpArgInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprBinOp>(intPtr3) : null;
		}

		// Token: 0x0600028B RID: 651 RVA: 0x000125CC File Offset: 0x000107CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 968137, RefRangeEnd = 968138, XrefRangeStart = 968108, XrefRangeEnd = 968137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr BindStandardBinop(ExpressionKind ek, Expr arg1, Expr arg2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ek;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindStandardBinop_Public_Expr_ExpressionKind_Expr_Expr_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x0600028C RID: 652 RVA: 0x0001266C File Offset: 0x0001086C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 968138, XrefRangeEnd = 968152, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr BindStandardBinopCore(ExpressionBinder.BinOpArgInfo info, ExpressionBinder.BinOpFullSig bofs, ExpressionKind ek, EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bofs);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ek;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindStandardBinopCore_Private_Expr_BinOpArgInfo_BinOpFullSig_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x0600028D RID: 653 RVA: 0x0001271C File Offset: 0x0001091C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 968152, XrefRangeEnd = 968182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprBinOp BindLiftedStandardBinOp(ExpressionBinder.BinOpArgInfo info, ExpressionBinder.BinOpFullSig bofs, ExpressionKind ek, EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bofs);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ek;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindLiftedStandardBinOp_Private_ExprBinOp_BinOpArgInfo_BinOpFullSig_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprBinOp>(intPtr3) : null;
		}

		// Token: 0x0600028E RID: 654 RVA: 0x000127CC File Offset: 0x000109CC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 968216, RefRangeEnd = 968219, XrefRangeStart = 968182, XrefRangeEnd = 968216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LiftArgument(Expr pArgument, CType pParameterType, bool bConvertBeforeLift, out Expr ppLiftedArgument, out Expr ppNonLiftedArgument)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pArgument);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pParameterType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bConvertBeforeLift;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_LiftArgument_Private_Void_Expr_CType_Boolean_byref_Expr_byref_Expr_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			ppLiftedArgument = ((intPtr5 == 0) ? null : new Expr(intPtr5));
			IntPtr intPtr6 = intPtr2;
			ppNonLiftedArgument = ((intPtr6 == 0) ? null : new Expr(intPtr6));
		}

		// Token: 0x0600028F RID: 655 RVA: 0x000128B4 File Offset: 0x00010AB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 968219, XrefRangeEnd = 968251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetDelBinOpSigs(List<ExpressionBinder.BinOpFullSig> prgbofs, ExpressionBinder.BinOpArgInfo info)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(prgbofs);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(info);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_GetDelBinOpSigs_Private_Boolean_List_1_BinOpFullSig_BinOpArgInfo_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000290 RID: 656 RVA: 0x00012938 File Offset: 0x00010B38
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 968266, RefRangeEnd = 968268, XrefRangeStart = 968251, XrefRangeEnd = 968266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CanConvertArg1(ExpressionBinder.BinOpArgInfo info, CType typeDst, out LiftFlags pgrflt, out CType ptypeSig1, out CType ptypeSig2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeDst);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &pgrflt;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_CanConvertArg1_Private_Boolean_BinOpArgInfo_CType_byref_LiftFlags_byref_CType_byref_CType_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			ptypeSig1 = ((intPtr5 == 0) ? null : new CType(intPtr5));
			IntPtr intPtr6 = intPtr2;
			ptypeSig2 = ((intPtr6 == 0) ? null : new CType(intPtr6));
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x06000291 RID: 657 RVA: 0x00012A30 File Offset: 0x00010C30
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 968283, RefRangeEnd = 968285, XrefRangeStart = 968268, XrefRangeEnd = 968283, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CanConvertArg2(ExpressionBinder.BinOpArgInfo info, CType typeDst, out LiftFlags pgrflt, out CType ptypeSig1, out CType ptypeSig2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeDst);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &pgrflt;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_CanConvertArg2_Private_Boolean_BinOpArgInfo_CType_byref_LiftFlags_byref_CType_byref_CType_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			ptypeSig1 = ((intPtr5 == 0) ? null : new CType(intPtr5));
			IntPtr intPtr6 = intPtr2;
			ptypeSig2 = ((intPtr6 == 0) ? null : new CType(intPtr6));
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x06000292 RID: 658 RVA: 0x00012B28 File Offset: 0x00010D28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 968285, XrefRangeEnd = 968306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RecordBinOpSigFromArgs(List<ExpressionBinder.BinOpFullSig> prgbofs, ExpressionBinder.BinOpArgInfo info)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(prgbofs);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(info);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_RecordBinOpSigFromArgs_Private_Static_Void_List_1_BinOpFullSig_BinOpArgInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000293 RID: 659 RVA: 0x00012B8C File Offset: 0x00010D8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 968306, XrefRangeEnd = 968344, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetEnumBinOpSigs(List<ExpressionBinder.BinOpFullSig> prgbofs, ExpressionBinder.BinOpArgInfo info)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(prgbofs);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(info);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_GetEnumBinOpSigs_Private_Boolean_List_1_BinOpFullSig_BinOpArgInfo_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000294 RID: 660 RVA: 0x00012C10 File Offset: 0x00010E10
		[CallerCount(0)]
		public unsafe static bool IsEnumArithmeticBinOp(ExpressionKind ek, ExpressionBinder.BinOpArgInfo info)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ek;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(info);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_IsEnumArithmeticBinOp_Private_Static_Boolean_ExpressionKind_BinOpArgInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000295 RID: 661 RVA: 0x00012C7C File Offset: 0x00010E7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 968344, XrefRangeEnd = 968382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetRefEqualSigs(List<ExpressionBinder.BinOpFullSig> prgbofs, ExpressionBinder.BinOpArgInfo info)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(prgbofs);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(info);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_GetRefEqualSigs_Private_Boolean_List_1_BinOpFullSig_BinOpArgInfo_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000296 RID: 662 RVA: 0x00012D00 File Offset: 0x00010F00
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 968396, RefRangeEnd = 968398, XrefRangeStart = 968382, XrefRangeEnd = 968396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int WhichBofsIsBetter(ExpressionBinder.BinOpFullSig bofs1, ExpressionBinder.BinOpFullSig bofs2, CType type1, CType type2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bofs1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bofs2);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type1);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_WhichBofsIsBetter_Private_Int32_BinOpFullSig_BinOpFullSig_CType_CType_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000297 RID: 663 RVA: 0x00012DB4 File Offset: 0x00010FB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 968398, XrefRangeEnd = 968408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ValueTuple<ExpressionKind, UnaOpKind, EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique> CalculateExprAndUnaryOpKinds(OperatorKind op, bool bChecked)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref op;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bChecked;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_CalculateExprAndUnaryOpKinds_Private_Static_ValueTuple_3_ExpressionKind_UnaOpKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_OperatorKind_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new ValueTuple<ExpressionKind, UnaOpKind, EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique>(intPtr);
		}

		// Token: 0x06000298 RID: 664 RVA: 0x00012E18 File Offset: 0x00011018
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 968429, RefRangeEnd = 968431, XrefRangeStart = 968408, XrefRangeEnd = 968429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr BindStandardUnaryOperator(OperatorKind op, Expr pArgument)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref op;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pArgument);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindStandardUnaryOperator_Public_Expr_OperatorKind_Expr_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x06000299 RID: 665 RVA: 0x00012EA0 File Offset: 0x000110A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 968431, XrefRangeEnd = 968442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnaryOperatorSignatureFindResult PopulateSignatureList(Expr pArgument, UnaOpKind unaryOpKind, UnaOpMask unaryOpMask, ExpressionKind exprKind, EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique flags, List<ExpressionBinder.UnaOpFullSig> pSignatures, out Expr ppResult)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pArgument);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref unaryOpKind;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref unaryOpMask;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref exprKind;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pSignatures);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_PopulateSignatureList_Private_UnaryOperatorSignatureFindResult_Expr_UnaOpKind_UnaOpMask_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_List_1_UnaOpFullSig_byref_Expr_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			ppResult = ((intPtr4 == 0) ? null : new Expr(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x0600029A RID: 666 RVA: 0x00012FA0 File Offset: 0x000111A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 968442, XrefRangeEnd = 968500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool FindApplicableSignatures(Expr pArgument, UnaOpMask unaryOpMask, List<ExpressionBinder.UnaOpFullSig> pSignatures)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pArgument);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref unaryOpMask;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pSignatures);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_FindApplicableSignatures_Private_Boolean_Expr_UnaOpMask_List_1_UnaOpFullSig_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600029B RID: 667 RVA: 0x00013038 File Offset: 0x00011238
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 968500, XrefRangeEnd = 968511, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprOperator BindLiftedStandardUnop(ExpressionKind ek, EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique flags, Expr arg, ExpressionBinder.UnaOpFullSig uofs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ek;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(uofs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindLiftedStandardUnop_Private_ExprOperator_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_UnaOpFullSig_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprOperator>(intPtr3) : null;
		}

		// Token: 0x0600029C RID: 668 RVA: 0x000130E8 File Offset: 0x000112E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 968511, XrefRangeEnd = 968521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int WhichUofsIsBetter(ExpressionBinder.UnaOpFullSig uofs1, ExpressionBinder.UnaOpFullSig uofs2, CType typeArg)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(uofs1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(uofs2);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeArg);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_WhichUofsIsBetter_Private_Int32_UnaOpFullSig_UnaOpFullSig_CType_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600029D RID: 669 RVA: 0x00013184 File Offset: 0x00011384
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 968521, XrefRangeEnd = 968525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprOperator BindIntBinOp(ExpressionBinder binder, ExpressionKind ek, EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique flags, Expr arg1, Expr arg2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(binder));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ek;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindIntBinOp_Private_Static_ExprOperator_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprOperator>(intPtr3) : null;
		}

		// Token: 0x0600029E RID: 670 RVA: 0x00013240 File Offset: 0x00011440
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 968525, XrefRangeEnd = 968529, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprOperator BindIntUnaOp(ExpressionBinder binder, ExpressionKind ek, EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique flags, Expr arg)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(binder));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ek;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindIntUnaOp_Private_Static_ExprOperator_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprOperator>(intPtr3) : null;
		}

		// Token: 0x0600029F RID: 671 RVA: 0x000132E4 File Offset: 0x000114E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 968529, XrefRangeEnd = 968539, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprOperator BindRealBinOp(ExpressionBinder binder, ExpressionKind ek, EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique _, Expr arg1, Expr arg2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(binder));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ek;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref _;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindRealBinOp_Private_Static_ExprOperator_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprOperator>(intPtr3) : null;
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x000133A0 File Offset: 0x000115A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 968539, XrefRangeEnd = 968549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprOperator BindRealUnaOp(ExpressionBinder binder, ExpressionKind ek, EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique _, Expr arg)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(binder));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ek;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref _;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindRealUnaOp_Private_Static_ExprOperator_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprOperator>(intPtr3) : null;
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x00013444 File Offset: 0x00011644
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 968549, XrefRangeEnd = 968557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr BindIncOp(ExpressionKind ek, EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique flags, Expr arg, ExpressionBinder.UnaOpFullSig uofs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ek;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(uofs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindIncOp_Private_Expr_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_UnaOpFullSig_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x000134F4 File Offset: 0x000116F4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 968579, RefRangeEnd = 968581, XrefRangeStart = 968557, XrefRangeEnd = 968579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr BindIncOpCore(ExpressionKind ek, EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique flags, Expr exprVal, CType type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ek;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(exprVal);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindIncOpCore_Private_Expr_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_CType_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x000135A4 File Offset: 0x000117A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 968587, RefRangeEnd = 968588, XrefRangeStart = 968581, XrefRangeEnd = 968587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr LScalar(ExpressionKind ek, EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique flags, Expr exprVal, CType type, ConstVal cv, CType typeTmp)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ek;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(exprVal);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cv));
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeTmp);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_LScalar_Private_Expr_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_CType_ConstVal_CType_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x0001368C File Offset: 0x0001188C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 968600, RefRangeEnd = 968601, XrefRangeStart = 968588, XrefRangeEnd = 968600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprMulti BindNonliftedIncOp(ExpressionKind ek, EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique flags, Expr arg, ExpressionBinder.UnaOpFullSig uofs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ek;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(uofs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindNonliftedIncOp_Private_ExprMulti_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_UnaOpFullSig_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprMulti>(intPtr3) : null;
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x0001373C File Offset: 0x0001193C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 968601, XrefRangeEnd = 968617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprMulti BindLiftedIncOp(ExpressionKind ek, EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique flags, Expr arg, ExpressionBinder.UnaOpFullSig uofs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ek;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(uofs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindLiftedIncOp_Private_ExprMulti_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_UnaOpFullSig_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprMulti>(intPtr3) : null;
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x000137EC File Offset: 0x000119EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 968617, XrefRangeEnd = 968626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprBinOp BindDecBinOp(ExpressionBinder _, ExpressionKind ek, EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique flags, Expr arg1, Expr arg2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(_));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ek;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindDecBinOp_Private_Static_ExprBinOp_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprBinOp>(intPtr3) : null;
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x000138A8 File Offset: 0x00011AA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 968626, XrefRangeEnd = 968634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprUnaryOp BindDecUnaOp(ExpressionBinder _, ExpressionKind ek, EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique flags, Expr arg)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(_));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ek;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindDecUnaOp_Private_Static_ExprUnaryOp_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprUnaryOp>(intPtr3) : null;
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x0001394C File Offset: 0x00011B4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 968634, XrefRangeEnd = 968638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Expr BindStrBinOp(ExpressionBinder _, ExpressionKind ek, EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique flags, Expr arg1, Expr arg2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(_));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ek;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindStrBinOp_Private_Static_Expr_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x00013A08 File Offset: 0x00011C08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 968638, XrefRangeEnd = 968640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprBinOp BindShiftOp(ExpressionBinder _, ExpressionKind ek, EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique flags, Expr arg1, Expr arg2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(_));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ek;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindShiftOp_Private_Static_ExprBinOp_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprBinOp>(intPtr3) : null;
		}

		// Token: 0x060002AA RID: 682 RVA: 0x00013AC4 File Offset: 0x00011CC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 968640, XrefRangeEnd = 968645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprBinOp BindBoolBinOp(ExpressionBinder _, ExpressionKind ek, EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique flags, Expr arg1, Expr arg2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(_));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ek;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindBoolBinOp_Private_Static_ExprBinOp_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprBinOp>(intPtr3) : null;
		}

		// Token: 0x060002AB RID: 683 RVA: 0x00013B80 File Offset: 0x00011D80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 968645, XrefRangeEnd = 968669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprOperator BindBoolBitwiseOp(ExpressionKind ek, EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique flags, Expr expr1, Expr expr2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ek;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(expr1);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(expr2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindBoolBitwiseOp_Private_ExprOperator_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprOperator>(intPtr3) : null;
		}

		// Token: 0x060002AC RID: 684 RVA: 0x00013C30 File Offset: 0x00011E30
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Expr BindLiftedBoolBitwiseOp(ExpressionBinder _, ExpressionKind ek, EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique flags, Expr expr1, Expr expr2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(_));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ek;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(expr1);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(expr2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindLiftedBoolBitwiseOp_Private_Static_Expr_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x060002AD RID: 685 RVA: 0x00013CEC File Offset: 0x00011EEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 968669, XrefRangeEnd = 968682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Expr BindBoolUnaOp(ExpressionBinder _, ExpressionKind ek, EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique flags, Expr arg)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(_));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ek;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindBoolUnaOp_Private_Static_Expr_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x060002AE RID: 686 RVA: 0x00013D90 File Offset: 0x00011F90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 968682, XrefRangeEnd = 968687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprBinOp BindStrCmpOp(ExpressionBinder _, ExpressionKind ek, EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique flags, Expr arg1, Expr arg2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(_));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ek;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindStrCmpOp_Private_Static_ExprBinOp_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprBinOp>(intPtr3) : null;
		}

		// Token: 0x060002AF RID: 687 RVA: 0x00013E4C File Offset: 0x0001204C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 968687, XrefRangeEnd = 968702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprBinOp BindRefCmpOp(ExpressionBinder binder, ExpressionKind ek, EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique flags, Expr arg1, Expr arg2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(binder));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ek;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindRefCmpOp_Private_Static_ExprBinOp_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprBinOp>(intPtr3) : null;
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x00013F08 File Offset: 0x00012108
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 968702, XrefRangeEnd = 968716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Expr BindDelBinOp(ExpressionBinder _, ExpressionKind ek, EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique flags, Expr arg1, Expr arg2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(_));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ek;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindDelBinOp_Private_Static_Expr_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x00013FC4 File Offset: 0x000121C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 968716, XrefRangeEnd = 968745, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Expr BindEnumBinOp(ExpressionBinder binder, ExpressionKind ek, EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique flags, Expr arg1, Expr arg2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(binder));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ek;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindEnumBinOp_Private_Static_Expr_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x00014080 File Offset: 0x00012280
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 968783, RefRangeEnd = 968784, XrefRangeStart = 968745, XrefRangeEnd = 968783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr BindLiftedEnumArithmeticBinOp(ExpressionKind ek, EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique flags, Expr arg1, Expr arg2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ek;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindLiftedEnumArithmeticBinOp_Private_Expr_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x00014130 File Offset: 0x00012330
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 968784, XrefRangeEnd = 968799, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Expr BindEnumUnaOp(ExpressionBinder binder, ExpressionKind ek, EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique flags, Expr arg)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(binder));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ek;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindEnumUnaOp_Private_Static_Expr_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x000141D4 File Offset: 0x000123D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 968820, RefRangeEnd = 968821, XrefRangeStart = 968799, XrefRangeEnd = 968820, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValueTuple<BinOpKind, EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique> GetBinopKindAndFlags(ExpressionKind ek)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ek;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_GetBinopKindAndFlags_Private_ValueTuple_2_BinOpKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_ExpressionKind_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ValueTuple<BinOpKind, EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique>(intPtr);
			}
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x00014238 File Offset: 0x00012438
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 968834, RefRangeEnd = 968838, XrefRangeStart = 968821, XrefRangeEnd = 968834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprOperator BindIntOp(ExpressionKind kind, EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique flags, Expr op1, Expr op2, PredefinedType ptOp)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref kind;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(op1);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(op2);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ptOp;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindIntOp_Private_ExprOperator_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_PredefinedType_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprOperator>(intPtr3) : null;
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x000142FC File Offset: 0x000124FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 968853, RefRangeEnd = 968854, XrefRangeStart = 968838, XrefRangeEnd = 968853, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprOperator BindIntegerNeg(EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique flags, Expr op, PredefinedType ptOp)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(op);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ptOp;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindIntegerNeg_Private_ExprOperator_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_PredefinedType_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprOperator>(intPtr3) : null;
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x00014394 File Offset: 0x00012594
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 968854, XrefRangeEnd = 968861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprOperator BindFloatOp(ExpressionKind kind, Expr op1, Expr op2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref kind;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(op1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(op2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindFloatOp_Private_Static_ExprOperator_ExpressionKind_Expr_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprOperator>(intPtr3) : null;
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x00014420 File Offset: 0x00012620
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 968861, XrefRangeEnd = 968862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprConcat BindStringConcat(Expr op1, Expr op2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(op1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(op2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindStringConcat_Private_Static_ExprConcat_Expr_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprConcat>(intPtr3) : null;
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x00014498 File Offset: 0x00012698
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 968862, XrefRangeEnd = 968895, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RuntimeBinderException AmbiguousOperatorError(Expr op1, Expr op2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(op1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(op2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_AmbiguousOperatorError_Private_Static_RuntimeBinderException_Expr_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RuntimeBinderException>(intPtr3) : null;
		}

		// Token: 0x060002BA RID: 698 RVA: 0x00014510 File Offset: 0x00012710
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 968953, RefRangeEnd = 968954, XrefRangeStart = 968895, XrefRangeEnd = 968953, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr BindUserBoolOp(ExpressionKind kind, ExprCall pCall)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref kind;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pCall);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindUserBoolOp_Private_Expr_ExpressionKind_ExprCall_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x060002BB RID: 699 RVA: 0x00014598 File Offset: 0x00012798
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 968958, RefRangeEnd = 968960, XrefRangeStart = 968954, XrefRangeEnd = 968958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AggregateType GetUserDefinedBinopArgumentType(CType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_GetUserDefinedBinopArgumentType_Private_Static_AggregateType_CType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateType>(intPtr3) : null;
			}
		}

		// Token: 0x060002BC RID: 700 RVA: 0x000145F8 File Offset: 0x000127F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 968971, RefRangeEnd = 968972, XrefRangeStart = 968960, XrefRangeEnd = 968971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetUserDefinedBinopArgumentTypes(CType type1, CType type2, Il2CppReferenceArray<AggregateType> rgats)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type2);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rgats);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_GetUserDefinedBinopArgumentTypes_Private_Static_Int32_CType_CType_Il2CppReferenceArray_1_AggregateType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060002BD RID: 701 RVA: 0x00014680 File Offset: 0x00012880
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 968972, XrefRangeEnd = 968980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool UserDefinedBinaryOperatorCanBeLifted(ExpressionKind ek, MethodSymbol method, AggregateType ats, TypeArray Params)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ek;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ats);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(Params);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_UserDefinedBinaryOperatorCanBeLifted_Private_Static_Boolean_ExpressionKind_MethodSymbol_AggregateType_TypeArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060002BE RID: 702 RVA: 0x0001471C File Offset: 0x0001291C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 969010, RefRangeEnd = 969011, XrefRangeStart = 968980, XrefRangeEnd = 969010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool UserDefinedBinaryOperatorIsApplicable(List<CandidateFunctionMember> candidateList, ExpressionKind ek, MethodSymbol method, AggregateType ats, Expr arg1, Expr arg2, bool fDontLift)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(candidateList);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ek;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ats);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fDontLift;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_UserDefinedBinaryOperatorIsApplicable_Private_Boolean_List_1_CandidateFunctionMember_ExpressionKind_MethodSymbol_AggregateType_Expr_Expr_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060002BF RID: 703 RVA: 0x00014810 File Offset: 0x00012A10
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 969023, RefRangeEnd = 969024, XrefRangeStart = 969011, XrefRangeEnd = 969023, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetApplicableUserDefinedBinaryOperatorCandidates(List<CandidateFunctionMember> candidateList, ExpressionKind ek, AggregateType type, Expr arg1, Expr arg2, bool fDontLift)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(candidateList);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ek;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fDontLift;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_GetApplicableUserDefinedBinaryOperatorCandidates_Private_Boolean_List_1_CandidateFunctionMember_ExpressionKind_AggregateType_Expr_Expr_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x000148EC File Offset: 0x00012AEC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 969029, RefRangeEnd = 969031, XrefRangeStart = 969024, XrefRangeEnd = 969029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AggregateType GetApplicableUserDefinedBinaryOperatorCandidatesInBaseTypes(List<CandidateFunctionMember> candidateList, ExpressionKind ek, AggregateType type, Expr arg1, Expr arg2, bool fDontLift, AggregateType atsStop)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(candidateList);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ek;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fDontLift;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(atsStop);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_GetApplicableUserDefinedBinaryOperatorCandidatesInBaseTypes_Private_AggregateType_List_1_CandidateFunctionMember_ExpressionKind_AggregateType_Expr_Expr_Boolean_AggregateType_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateType>(intPtr3) : null;
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x000149E4 File Offset: 0x00012BE4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 969074, RefRangeEnd = 969076, XrefRangeStart = 969031, XrefRangeEnd = 969074, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprCall BindUDBinop(ExpressionKind ek, Expr arg1, Expr arg2, bool fDontLift, out MethPropWithInst ppmpwi)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ek;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fDontLift;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindUDBinop_Private_ExprCall_ExpressionKind_Expr_Expr_Boolean_byref_MethPropWithInst_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			ppmpwi = ((intPtr4 == 0) ? null : new MethPropWithInst(intPtr4));
			IntPtr intPtr5 = intPtr2;
			return (intPtr5 != 0) ? Il2CppObjectPool.Get<ExprCall>(intPtr5) : null;
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x00014AC4 File Offset: 0x00012CC4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 969093, RefRangeEnd = 969095, XrefRangeStart = 969076, XrefRangeEnd = 969093, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprCall BindUDBinopCall(Expr arg1, Expr arg2, TypeArray Params, CType typeRet, MethPropWithInst mpwi)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(Params);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeRet);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mpwi);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindUDBinopCall_Private_ExprCall_Expr_Expr_TypeArray_CType_MethPropWithInst_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprCall>(intPtr3) : null;
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x00014B98 File Offset: 0x00012D98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 969095, XrefRangeEnd = 969151, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprCall BindLiftedUDBinop(ExpressionKind ek, Expr arg1, Expr arg2, TypeArray Params, MethPropWithInst mpwi)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ek;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(Params);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mpwi);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_BindLiftedUDBinop_Private_ExprCall_ExpressionKind_Expr_Expr_TypeArray_MethPropWithInst_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprCall>(intPtr3) : null;
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x00014C68 File Offset: 0x00012E68
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 969159, RefRangeEnd = 969160, XrefRangeStart = 969151, XrefRangeEnd = 969159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AggregateType GetEnumBinOpType(ExpressionKind ek, CType argType1, CType argType2, out AggregateType ppEnumType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ek;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(argType1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(argType2);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_GetEnumBinOpType_Private_Static_AggregateType_ExpressionKind_CType_CType_byref_AggregateType_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			ppEnumType = ((intPtr4 == 0) ? null : new AggregateType(intPtr4));
			IntPtr intPtr5 = intPtr2;
			return (intPtr5 != 0) ? Il2CppObjectPool.Get<AggregateType>(intPtr5) : null;
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x00014D20 File Offset: 0x00012F20
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 969180, RefRangeEnd = 969182, XrefRangeStart = 969160, XrefRangeEnd = 969180, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprBinOp CreateBinopForPredefMethodCall(ExpressionKind ek, EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique predefMeth, CType RetType, Expr arg1, Expr arg2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ek;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref predefMeth;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(RetType);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_CreateBinopForPredefMethodCall_Private_Static_ExprBinOp_ExpressionKind_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_CType_Expr_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprBinOp>(intPtr3) : null;
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x00014DD4 File Offset: 0x00012FD4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 969202, RefRangeEnd = 969203, XrefRangeStart = 969182, XrefRangeEnd = 969202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprUnaryOp CreateUnaryOpForPredefMethodCall(ExpressionKind ek, EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique predefMeth, CType pRetType, Expr pArg)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ek;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref predefMeth;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pRetType);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pArg);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.NativeMethodInfoPtr_CreateUnaryOpForPredefMethodCall_Private_Static_ExprUnaryOp_ExpressionKind_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_CType_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprUnaryOp>(intPtr3) : null;
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x00014E70 File Offset: 0x00013070
		// Note: this type is marked as 'beforefieldinit'.
		static ExpressionBinder()
		{
			Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "ExpressionBinder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr);
			ExpressionBinder.NativeFieldInfoPtr_s_betterConversionTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, "s_betterConversionTable");
			ExpressionBinder.NativeFieldInfoPtr_s_simpleTypeConversions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, "s_simpleTypeConversions");
			ExpressionBinder.NativeFieldInfoPtr_s_simpleTypeBetter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, "s_simpleTypeBetter");
			ExpressionBinder.NativeFieldInfoPtr_field_Private_BindingContext_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, "<Context>k__BackingField");
			ExpressionBinder.NativeFieldInfoPtr_s_rgptIntOp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, "s_rgptIntOp");
			ExpressionBinder.NativeFieldInfoPtr_s_EK2NAME = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, "s_EK2NAME");
			ExpressionBinder.NativeFieldInfoPtr_s_binopSignatures = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, "s_binopSignatures");
			ExpressionBinder.NativeFieldInfoPtr_s_rguos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, "s_rguos");
			ExpressionBinder.NativeMethodInfoPtr_WhichMethodIsBetterTieBreaker_Private_Static_BetterType_CandidateFunctionMember_CandidateFunctionMember_CType_ArgInfos_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663622);
			ExpressionBinder.NativeMethodInfoPtr_CompareTypes_Private_Static_BetterType_TypeArray_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663623);
			ExpressionBinder.NativeMethodInfoPtr_FindName_Private_Static_Int32_List_1_Name_Name_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663624);
			ExpressionBinder.NativeMethodInfoPtr_RearrangeNamedArguments_Private_Static_TypeArray_TypeArray_MethPropWithInst_CType_ArgInfos_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663625);
			ExpressionBinder.NativeMethodInfoPtr_WhichMethodIsBetter_Private_BetterType_CandidateFunctionMember_CandidateFunctionMember_CType_ArgInfos_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663626);
			ExpressionBinder.NativeMethodInfoPtr_WhichConversionIsBetter_Private_BetterType_CType_CType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663627);
			ExpressionBinder.NativeMethodInfoPtr_FindBestMethod_Private_CandidateFunctionMember_List_1_CandidateFunctionMember_CType_ArgInfos_byref_CandidateFunctionMember_byref_CandidateFunctionMember_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663628);
			ExpressionBinder.NativeMethodInfoPtr_RoundToFloat_Private_Static_Void_Double_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663629);
			ExpressionBinder.NativeMethodInfoPtr_I64_Private_Static_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663630);
			ExpressionBinder.NativeMethodInfoPtr_I64_Private_Static_Int64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663631);
			ExpressionBinder.NativeMethodInfoPtr_GetConvKind_Private_Static_ConvKind_PredefinedType_PredefinedType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663632);
			ExpressionBinder.NativeMethodInfoPtr_isUserDefinedConversion_Private_Static_Boolean_PredefinedType_PredefinedType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663633);
			ExpressionBinder.NativeMethodInfoPtr_WhichSimpleConversionIsBetter_Private_BetterType_PredefinedType_PredefinedType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663634);
			ExpressionBinder.NativeMethodInfoPtr_WhichTypeIsBetter_Private_BetterType_PredefinedType_PredefinedType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663635);
			ExpressionBinder.NativeMethodInfoPtr_WhichTypeIsBetter_Private_BetterType_CType_CType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663636);
			ExpressionBinder.NativeMethodInfoPtr_canConvert_Private_Boolean_CType_CType_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663637);
			ExpressionBinder.NativeMethodInfoPtr_canConvert_Public_Boolean_CType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663638);
			ExpressionBinder.NativeMethodInfoPtr_canConvert_Private_Boolean_Expr_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663639);
			ExpressionBinder.NativeMethodInfoPtr_canConvert_Private_Boolean_Expr_CType_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663640);
			ExpressionBinder.NativeMethodInfoPtr_mustConvertCore_Private_Expr_Expr_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663641);
			ExpressionBinder.NativeMethodInfoPtr_mustConvertCore_Private_Expr_Expr_CType_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663642);
			ExpressionBinder.NativeMethodInfoPtr_tryConvert_Public_Expr_Expr_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663643);
			ExpressionBinder.NativeMethodInfoPtr_tryConvert_Private_Expr_Expr_CType_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663644);
			ExpressionBinder.NativeMethodInfoPtr_mustConvert_Public_Expr_Expr_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663645);
			ExpressionBinder.NativeMethodInfoPtr_mustConvert_Private_Expr_Expr_CType_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663646);
			ExpressionBinder.NativeMethodInfoPtr_mustCastCore_Private_Expr_Expr_CType_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663647);
			ExpressionBinder.NativeMethodInfoPtr_CantConvert_Private_Static_RuntimeBinderException_Expr_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663648);
			ExpressionBinder.NativeMethodInfoPtr_mustCast_Public_Expr_Expr_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663649);
			ExpressionBinder.NativeMethodInfoPtr_mustCast_Public_Expr_Expr_CType_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663650);
			ExpressionBinder.NativeMethodInfoPtr_MustCastInUncheckedContext_Private_Expr_Expr_CType_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663651);
			ExpressionBinder.NativeMethodInfoPtr_canCast_Private_Boolean_CType_CType_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663652);
			ExpressionBinder.NativeMethodInfoPtr_BindImplicitConversion_Private_Boolean_Expr_CType_CType_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663653);
			ExpressionBinder.NativeMethodInfoPtr_BindImplicitConversion_Private_Boolean_Expr_CType_CType_byref_Expr_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663654);
			ExpressionBinder.NativeMethodInfoPtr_BindImplicitConversion_Private_Boolean_Expr_CType_CType_Boolean_byref_Expr_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663655);
			ExpressionBinder.NativeMethodInfoPtr_BindExplicitConversion_Private_Boolean_Expr_CType_CType_Boolean_byref_Expr_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663656);
			ExpressionBinder.NativeMethodInfoPtr_BindExplicitConversion_Private_Boolean_Expr_CType_CType_byref_Expr_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663657);
			ExpressionBinder.NativeMethodInfoPtr_BindExplicitConversion_Private_Boolean_Expr_CType_CType_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663658);
			ExpressionBinder.NativeMethodInfoPtr_bindUserDefinedConversion_Private_Boolean_Expr_CType_CType_Boolean_byref_Expr_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663659);
			ExpressionBinder.NativeMethodInfoPtr_HandleAmbiguity_Private_Static_RuntimeBinderException_CType_CType_List_1_UdConvInfo_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663660);
			ExpressionBinder.NativeMethodInfoPtr_MarkAsIntermediateConversion_Private_Static_Void_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663661);
			ExpressionBinder.NativeMethodInfoPtr_BindUDConversionCore_Private_Expr_Expr_CType_CType_CType_MethWithInst_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663662);
			ExpressionBinder.NativeMethodInfoPtr_BindUDConversionCore_Private_Expr_Expr_CType_CType_CType_MethWithInst_byref_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663663);
			ExpressionBinder.NativeMethodInfoPtr_bindConstantCast_Private_ConstCastResult_Expr_CType_Boolean_byref_Expr_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663664);
			ExpressionBinder.NativeMethodInfoPtr_CompareSrcTypesBased_Private_Int32_CType_Boolean_CType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663665);
			ExpressionBinder.NativeMethodInfoPtr_CompareDstTypesBased_Private_Int32_CType_Boolean_CType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663666);
			ExpressionBinder.NativeMethodInfoPtr_BindDecimalConstCast_Private_Static_Expr_CType_CType_ExprConstant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663667);
			ExpressionBinder.NativeMethodInfoPtr_CanExplicitConversionBeBoundInUncheckedContext_Private_Boolean_Expr_CType_CType_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663668);
			ExpressionBinder.NativeMethodInfoPtr_get_Context_Public_get_BindingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663669);
			ExpressionBinder.NativeMethodInfoPtr__ctor_Public_Void_BindingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663670);
			ExpressionBinder.NativeMethodInfoPtr_GetPredefindType_Private_Static_AggregateType_PredefinedType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663671);
			ExpressionBinder.NativeMethodInfoPtr_GenerateAssignmentConversion_Private_Expr_Expr_Expr_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663672);
			ExpressionBinder.NativeMethodInfoPtr_BindAssignment_Public_Expr_Expr_Expr_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663673);
			ExpressionBinder.NativeMethodInfoPtr_BindArrayIndexCore_Internal_Expr_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663674);
			ExpressionBinder.NativeMethodInfoPtr_bindSimpleCast_Private_Void_Expr_CType_byref_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663675);
			ExpressionBinder.NativeMethodInfoPtr_bindSimpleCast_Private_Void_Expr_CType_byref_Expr_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663676);
			ExpressionBinder.NativeMethodInfoPtr_BindToMethod_Private_ExprCall_MethWithInst_Expr_ExprMemberGroup_MemLookFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663677);
			ExpressionBinder.NativeMethodInfoPtr_BindToField_Internal_Expr_Expr_FieldWithType_BindingFlag_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663678);
			ExpressionBinder.NativeMethodInfoPtr_BindToProperty_Internal_ExprProperty_Expr_PropWithType_BindingFlag_Expr_ExprMemberGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663679);
			ExpressionBinder.NativeMethodInfoPtr_bindUDUnop_Internal_Expr_ExpressionKind_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663680);
			ExpressionBinder.NativeMethodInfoPtr_BindLiftedUDUnop_Private_ExprCall_Expr_CType_MethPropWithInst_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663681);
			ExpressionBinder.NativeMethodInfoPtr_BindUDUnopCall_Private_ExprCall_Expr_CType_MethPropWithInst_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663682);
			ExpressionBinder.NativeMethodInfoPtr_BindMethodGroupToArgumentsCore_Private_GroupToArgsBinderResult_BindingFlag_ExprMemberGroup_Expr_Int32_NamedArgumentsKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663683);
			ExpressionBinder.NativeMethodInfoPtr_BindMethodGroupToArguments_Internal_ExprWithArgs_BindingFlag_ExprMemberGroup_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663684);
			ExpressionBinder.NativeMethodInfoPtr_FindNamedArgumentsType_Private_Static_NamedArgumentsKind_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663685);
			ExpressionBinder.NativeMethodInfoPtr_BadOperatorTypesError_Private_Static_RuntimeBinderException_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663686);
			ExpressionBinder.NativeMethodInfoPtr_GetStandardLvalueError_Private_Static_ErrorCode_CheckLvalueKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663687);
			ExpressionBinder.NativeMethodInfoPtr_CheckLvalueProp_Private_Void_ExprProperty_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663688);
			ExpressionBinder.NativeMethodInfoPtr_CheckPropertyAccess_Private_Void_MethWithType_PropWithType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663689);
			ExpressionBinder.NativeMethodInfoPtr_CheckLvalue_Private_Void_Expr_CheckLvalueKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663690);
			ExpressionBinder.NativeMethodInfoPtr_PostBindMethod_Private_Static_Void_MethWithInst_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663691);
			ExpressionBinder.NativeMethodInfoPtr_PostBindProperty_Private_Static_Void_PropWithType_byref_MethWithType_byref_MethWithType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663692);
			ExpressionBinder.NativeMethodInfoPtr_AdjustMemberObject_Private_Expr_SymWithType_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663693);
			ExpressionBinder.NativeMethodInfoPtr_IsMatchingStatic_Private_Static_Boolean_SymWithType_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663694);
			ExpressionBinder.NativeMethodInfoPtr_verifyMethodArgs_Private_Void_ExprWithArgs_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663695);
			ExpressionBinder.NativeMethodInfoPtr_AdjustCallArgumentsForParams_Private_Void_CType_CType_MethodOrPropertySymbol_TypeArray_Expr_byref_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663696);
			ExpressionBinder.NativeMethodInfoPtr_ChooseArrayIndexType_Internal_CType_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663697);
			ExpressionBinder.NativeMethodInfoPtr_FillInArgInfoFromArgList_Internal_Static_Void_ArgInfos_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663698);
			ExpressionBinder.NativeMethodInfoPtr_TryGetExpandedParams_Private_Static_Boolean_TypeArray_Int32_byref_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663699);
			ExpressionBinder.NativeMethodInfoPtr_IsMethPropCallable_Public_Static_Boolean_MethodOrPropertySymbol_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663700);
			ExpressionBinder.NativeMethodInfoPtr_IsConvInTable_Private_Static_Boolean_List_1_UdConvInfo_MethodSymbol_AggregateType_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663701);
			ExpressionBinder.NativeMethodInfoPtr_isConstantInRange_Private_Static_Boolean_ExprConstant_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663702);
			ExpressionBinder.NativeMethodInfoPtr_isConstantInRange_Private_Static_Boolean_ExprConstant_CType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663703);
			ExpressionBinder.NativeMethodInfoPtr_ExpressionKindName_Private_Static_Name_ExpressionKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663704);
			ExpressionBinder.NativeMethodInfoPtr_CheckUnsafe_Private_Static_Void_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663705);
			ExpressionBinder.NativeMethodInfoPtr_get_ContextForMemberLookup_Private_get_AggregateSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663706);
			ExpressionBinder.NativeMethodInfoPtr_WrapShortLivedExpression_Private_Static_ExprWrap_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663707);
			ExpressionBinder.NativeMethodInfoPtr_GenerateOptimizedAssignment_Private_Static_ExprAssignment_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663708);
			ExpressionBinder.NativeMethodInfoPtr_CountArguments_Internal_Static_Int32_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663709);
			ExpressionBinder.NativeMethodInfoPtr_IsNullableConstructor_Private_Static_Boolean_Expr_byref_ExprCall_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663710);
			ExpressionBinder.NativeMethodInfoPtr_StripNullableConstructor_Private_Static_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663711);
			ExpressionBinder.NativeMethodInfoPtr_BindNubValue_Private_Static_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663712);
			ExpressionBinder.NativeMethodInfoPtr_BindNubNew_Private_Static_ExprCall_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663713);
			ExpressionBinder.NativeMethodInfoPtr_BindUserDefinedBinOp_Private_ExprBinOp_ExpressionKind_BinOpArgInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663714);
			ExpressionBinder.NativeMethodInfoPtr_GetSpecialBinopSignatures_Private_Boolean_List_1_BinOpFullSig_BinOpArgInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663715);
			ExpressionBinder.NativeMethodInfoPtr_GetStandardAndLiftedBinopSignatures_Private_Boolean_List_1_BinOpFullSig_BinOpArgInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663716);
			ExpressionBinder.NativeMethodInfoPtr_FindBestSignatureInList_Private_Int32_List_1_BinOpFullSig_BinOpArgInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663717);
			ExpressionBinder.NativeMethodInfoPtr_BindNullEqualityComparison_Private_Static_ExprBinOp_ExpressionKind_BinOpArgInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663718);
			ExpressionBinder.NativeMethodInfoPtr_BindStandardBinop_Public_Expr_ExpressionKind_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663719);
			ExpressionBinder.NativeMethodInfoPtr_BindStandardBinopCore_Private_Expr_BinOpArgInfo_BinOpFullSig_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663720);
			ExpressionBinder.NativeMethodInfoPtr_BindLiftedStandardBinOp_Private_ExprBinOp_BinOpArgInfo_BinOpFullSig_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663721);
			ExpressionBinder.NativeMethodInfoPtr_LiftArgument_Private_Void_Expr_CType_Boolean_byref_Expr_byref_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663722);
			ExpressionBinder.NativeMethodInfoPtr_GetDelBinOpSigs_Private_Boolean_List_1_BinOpFullSig_BinOpArgInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663723);
			ExpressionBinder.NativeMethodInfoPtr_CanConvertArg1_Private_Boolean_BinOpArgInfo_CType_byref_LiftFlags_byref_CType_byref_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663724);
			ExpressionBinder.NativeMethodInfoPtr_CanConvertArg2_Private_Boolean_BinOpArgInfo_CType_byref_LiftFlags_byref_CType_byref_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663725);
			ExpressionBinder.NativeMethodInfoPtr_RecordBinOpSigFromArgs_Private_Static_Void_List_1_BinOpFullSig_BinOpArgInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663726);
			ExpressionBinder.NativeMethodInfoPtr_GetEnumBinOpSigs_Private_Boolean_List_1_BinOpFullSig_BinOpArgInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663727);
			ExpressionBinder.NativeMethodInfoPtr_IsEnumArithmeticBinOp_Private_Static_Boolean_ExpressionKind_BinOpArgInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663728);
			ExpressionBinder.NativeMethodInfoPtr_GetRefEqualSigs_Private_Boolean_List_1_BinOpFullSig_BinOpArgInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663729);
			ExpressionBinder.NativeMethodInfoPtr_WhichBofsIsBetter_Private_Int32_BinOpFullSig_BinOpFullSig_CType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663730);
			ExpressionBinder.NativeMethodInfoPtr_CalculateExprAndUnaryOpKinds_Private_Static_ValueTuple_3_ExpressionKind_UnaOpKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_OperatorKind_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663731);
			ExpressionBinder.NativeMethodInfoPtr_BindStandardUnaryOperator_Public_Expr_OperatorKind_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663732);
			ExpressionBinder.NativeMethodInfoPtr_PopulateSignatureList_Private_UnaryOperatorSignatureFindResult_Expr_UnaOpKind_UnaOpMask_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_List_1_UnaOpFullSig_byref_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663733);
			ExpressionBinder.NativeMethodInfoPtr_FindApplicableSignatures_Private_Boolean_Expr_UnaOpMask_List_1_UnaOpFullSig_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663734);
			ExpressionBinder.NativeMethodInfoPtr_BindLiftedStandardUnop_Private_ExprOperator_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_UnaOpFullSig_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663735);
			ExpressionBinder.NativeMethodInfoPtr_WhichUofsIsBetter_Private_Int32_UnaOpFullSig_UnaOpFullSig_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663736);
			ExpressionBinder.NativeMethodInfoPtr_BindIntBinOp_Private_Static_ExprOperator_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663737);
			ExpressionBinder.NativeMethodInfoPtr_BindIntUnaOp_Private_Static_ExprOperator_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663738);
			ExpressionBinder.NativeMethodInfoPtr_BindRealBinOp_Private_Static_ExprOperator_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663739);
			ExpressionBinder.NativeMethodInfoPtr_BindRealUnaOp_Private_Static_ExprOperator_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663740);
			ExpressionBinder.NativeMethodInfoPtr_BindIncOp_Private_Expr_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_UnaOpFullSig_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663741);
			ExpressionBinder.NativeMethodInfoPtr_BindIncOpCore_Private_Expr_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663742);
			ExpressionBinder.NativeMethodInfoPtr_LScalar_Private_Expr_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_CType_ConstVal_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663743);
			ExpressionBinder.NativeMethodInfoPtr_BindNonliftedIncOp_Private_ExprMulti_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_UnaOpFullSig_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663744);
			ExpressionBinder.NativeMethodInfoPtr_BindLiftedIncOp_Private_ExprMulti_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_UnaOpFullSig_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663745);
			ExpressionBinder.NativeMethodInfoPtr_BindDecBinOp_Private_Static_ExprBinOp_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663746);
			ExpressionBinder.NativeMethodInfoPtr_BindDecUnaOp_Private_Static_ExprUnaryOp_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663747);
			ExpressionBinder.NativeMethodInfoPtr_BindStrBinOp_Private_Static_Expr_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663748);
			ExpressionBinder.NativeMethodInfoPtr_BindShiftOp_Private_Static_ExprBinOp_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663749);
			ExpressionBinder.NativeMethodInfoPtr_BindBoolBinOp_Private_Static_ExprBinOp_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663750);
			ExpressionBinder.NativeMethodInfoPtr_BindBoolBitwiseOp_Private_ExprOperator_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663751);
			ExpressionBinder.NativeMethodInfoPtr_BindLiftedBoolBitwiseOp_Private_Static_Expr_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663752);
			ExpressionBinder.NativeMethodInfoPtr_BindBoolUnaOp_Private_Static_Expr_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663753);
			ExpressionBinder.NativeMethodInfoPtr_BindStrCmpOp_Private_Static_ExprBinOp_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663754);
			ExpressionBinder.NativeMethodInfoPtr_BindRefCmpOp_Private_Static_ExprBinOp_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663755);
			ExpressionBinder.NativeMethodInfoPtr_BindDelBinOp_Private_Static_Expr_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663756);
			ExpressionBinder.NativeMethodInfoPtr_BindEnumBinOp_Private_Static_Expr_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663757);
			ExpressionBinder.NativeMethodInfoPtr_BindLiftedEnumArithmeticBinOp_Private_Expr_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663758);
			ExpressionBinder.NativeMethodInfoPtr_BindEnumUnaOp_Private_Static_Expr_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663759);
			ExpressionBinder.NativeMethodInfoPtr_GetBinopKindAndFlags_Private_ValueTuple_2_BinOpKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_ExpressionKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663760);
			ExpressionBinder.NativeMethodInfoPtr_BindIntOp_Private_ExprOperator_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_PredefinedType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663761);
			ExpressionBinder.NativeMethodInfoPtr_BindIntegerNeg_Private_ExprOperator_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_PredefinedType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663762);
			ExpressionBinder.NativeMethodInfoPtr_BindFloatOp_Private_Static_ExprOperator_ExpressionKind_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663763);
			ExpressionBinder.NativeMethodInfoPtr_BindStringConcat_Private_Static_ExprConcat_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663764);
			ExpressionBinder.NativeMethodInfoPtr_AmbiguousOperatorError_Private_Static_RuntimeBinderException_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663765);
			ExpressionBinder.NativeMethodInfoPtr_BindUserBoolOp_Private_Expr_ExpressionKind_ExprCall_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663766);
			ExpressionBinder.NativeMethodInfoPtr_GetUserDefinedBinopArgumentType_Private_Static_AggregateType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663767);
			ExpressionBinder.NativeMethodInfoPtr_GetUserDefinedBinopArgumentTypes_Private_Static_Int32_CType_CType_Il2CppReferenceArray_1_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663768);
			ExpressionBinder.NativeMethodInfoPtr_UserDefinedBinaryOperatorCanBeLifted_Private_Static_Boolean_ExpressionKind_MethodSymbol_AggregateType_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663769);
			ExpressionBinder.NativeMethodInfoPtr_UserDefinedBinaryOperatorIsApplicable_Private_Boolean_List_1_CandidateFunctionMember_ExpressionKind_MethodSymbol_AggregateType_Expr_Expr_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663770);
			ExpressionBinder.NativeMethodInfoPtr_GetApplicableUserDefinedBinaryOperatorCandidates_Private_Boolean_List_1_CandidateFunctionMember_ExpressionKind_AggregateType_Expr_Expr_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663771);
			ExpressionBinder.NativeMethodInfoPtr_GetApplicableUserDefinedBinaryOperatorCandidatesInBaseTypes_Private_AggregateType_List_1_CandidateFunctionMember_ExpressionKind_AggregateType_Expr_Expr_Boolean_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663772);
			ExpressionBinder.NativeMethodInfoPtr_BindUDBinop_Private_ExprCall_ExpressionKind_Expr_Expr_Boolean_byref_MethPropWithInst_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663773);
			ExpressionBinder.NativeMethodInfoPtr_BindUDBinopCall_Private_ExprCall_Expr_Expr_TypeArray_CType_MethPropWithInst_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663774);
			ExpressionBinder.NativeMethodInfoPtr_BindLiftedUDBinop_Private_ExprCall_ExpressionKind_Expr_Expr_TypeArray_MethPropWithInst_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663775);
			ExpressionBinder.NativeMethodInfoPtr_GetEnumBinOpType_Private_Static_AggregateType_ExpressionKind_CType_CType_byref_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663776);
			ExpressionBinder.NativeMethodInfoPtr_CreateBinopForPredefMethodCall_Private_Static_ExprBinOp_ExpressionKind_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_CType_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663777);
			ExpressionBinder.NativeMethodInfoPtr_CreateUnaryOpForPredefMethodCall_Private_Static_ExprUnaryOp_ExpressionKind_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_CType_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, 100663778);
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x00002218 File Offset: 0x00000418
		public ExpressionBinder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x00015B84 File Offset: 0x00013D84
		public ExpressionBinder()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr))
		{
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060002CA RID: 714 RVA: 0x00015B98 File Offset: 0x00013D98
		// (set) Token: 0x060002CB RID: 715 RVA: 0x00015BC3 File Offset: 0x00013DC3
		public unsafe static Il2CppReferenceArray<Il2CppStructArray<byte>> s_betterConversionTable
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExpressionBinder.NativeFieldInfoPtr_s_betterConversionTable, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<byte>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExpressionBinder.NativeFieldInfoPtr_s_betterConversionTable, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060002CC RID: 716 RVA: 0x00015BD8 File Offset: 0x00013DD8
		// (set) Token: 0x060002CD RID: 717 RVA: 0x00015C03 File Offset: 0x00013E03
		public unsafe static Il2CppReferenceArray<Il2CppStructArray<byte>> s_simpleTypeConversions
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExpressionBinder.NativeFieldInfoPtr_s_simpleTypeConversions, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<byte>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExpressionBinder.NativeFieldInfoPtr_s_simpleTypeConversions, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060002CE RID: 718 RVA: 0x00015C18 File Offset: 0x00013E18
		// (set) Token: 0x060002CF RID: 719 RVA: 0x00015C43 File Offset: 0x00013E43
		public unsafe static Il2CppReferenceArray<Il2CppStructArray<byte>> s_simpleTypeBetter
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExpressionBinder.NativeFieldInfoPtr_s_simpleTypeBetter, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<byte>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExpressionBinder.NativeFieldInfoPtr_s_simpleTypeBetter, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060002D0 RID: 720 RVA: 0x00015C58 File Offset: 0x00013E58
		// (set) Token: 0x060002D1 RID: 721 RVA: 0x00015C8A File Offset: 0x00013E8A
		public BindingContext field_Private_BindingContext_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.NativeFieldInfoPtr_field_Private_BindingContext_0);
				return new BindingContext(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<BindingContext>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.NativeFieldInfoPtr_field_Private_BindingContext_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<BindingContext>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060002D2 RID: 722 RVA: 0x00015CC0 File Offset: 0x00013EC0
		// (set) Token: 0x060002D3 RID: 723 RVA: 0x00015CEB File Offset: 0x00013EEB
		public unsafe static Il2CppStructArray<PredefinedType> s_rgptIntOp
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExpressionBinder.NativeFieldInfoPtr_s_rgptIntOp, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<PredefinedType>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExpressionBinder.NativeFieldInfoPtr_s_rgptIntOp, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060002D4 RID: 724 RVA: 0x00015D00 File Offset: 0x00013F00
		// (set) Token: 0x060002D5 RID: 725 RVA: 0x00015D2B File Offset: 0x00013F2B
		public unsafe static Il2CppStructArray<PredefinedName> s_EK2NAME
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExpressionBinder.NativeFieldInfoPtr_s_EK2NAME, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<PredefinedName>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExpressionBinder.NativeFieldInfoPtr_s_EK2NAME, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060002D6 RID: 726 RVA: 0x00015D40 File Offset: 0x00013F40
		// (set) Token: 0x060002D7 RID: 727 RVA: 0x00015D6B File Offset: 0x00013F6B
		public unsafe static Il2CppReferenceArray<ExpressionBinder.BinOpSig> s_binopSignatures
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExpressionBinder.NativeFieldInfoPtr_s_binopSignatures, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ExpressionBinder.BinOpSig>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExpressionBinder.NativeFieldInfoPtr_s_binopSignatures, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060002D8 RID: 728 RVA: 0x00015D80 File Offset: 0x00013F80
		// (set) Token: 0x060002D9 RID: 729 RVA: 0x00015DAB File Offset: 0x00013FAB
		public unsafe static Il2CppReferenceArray<ExpressionBinder.UnaOpSig> s_rguos
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExpressionBinder.NativeFieldInfoPtr_s_rguos, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ExpressionBinder.UnaOpSig>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExpressionBinder.NativeFieldInfoPtr_s_rguos, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040002CE RID: 718
		private static readonly IntPtr NativeFieldInfoPtr_s_betterConversionTable;

		// Token: 0x040002CF RID: 719
		private static readonly IntPtr NativeFieldInfoPtr_s_simpleTypeConversions;

		// Token: 0x040002D0 RID: 720
		private static readonly IntPtr NativeFieldInfoPtr_s_simpleTypeBetter;

		// Token: 0x040002D1 RID: 721
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_BindingContext_0;

		// Token: 0x040002D2 RID: 722
		private static readonly IntPtr NativeFieldInfoPtr_s_rgptIntOp;

		// Token: 0x040002D3 RID: 723
		private static readonly IntPtr NativeFieldInfoPtr_s_EK2NAME;

		// Token: 0x040002D4 RID: 724
		private static readonly IntPtr NativeFieldInfoPtr_s_binopSignatures;

		// Token: 0x040002D5 RID: 725
		private static readonly IntPtr NativeFieldInfoPtr_s_rguos;

		// Token: 0x040002D6 RID: 726
		private static readonly IntPtr NativeMethodInfoPtr_WhichMethodIsBetterTieBreaker_Private_Static_BetterType_CandidateFunctionMember_CandidateFunctionMember_CType_ArgInfos_0;

		// Token: 0x040002D7 RID: 727
		private static readonly IntPtr NativeMethodInfoPtr_CompareTypes_Private_Static_BetterType_TypeArray_TypeArray_0;

		// Token: 0x040002D8 RID: 728
		private static readonly IntPtr NativeMethodInfoPtr_FindName_Private_Static_Int32_List_1_Name_Name_0;

		// Token: 0x040002D9 RID: 729
		private static readonly IntPtr NativeMethodInfoPtr_RearrangeNamedArguments_Private_Static_TypeArray_TypeArray_MethPropWithInst_CType_ArgInfos_0;

		// Token: 0x040002DA RID: 730
		private static readonly IntPtr NativeMethodInfoPtr_WhichMethodIsBetter_Private_BetterType_CandidateFunctionMember_CandidateFunctionMember_CType_ArgInfos_0;

		// Token: 0x040002DB RID: 731
		private static readonly IntPtr NativeMethodInfoPtr_WhichConversionIsBetter_Private_BetterType_CType_CType_CType_0;

		// Token: 0x040002DC RID: 732
		private static readonly IntPtr NativeMethodInfoPtr_FindBestMethod_Private_CandidateFunctionMember_List_1_CandidateFunctionMember_CType_ArgInfos_byref_CandidateFunctionMember_byref_CandidateFunctionMember_0;

		// Token: 0x040002DD RID: 733
		private static readonly IntPtr NativeMethodInfoPtr_RoundToFloat_Private_Static_Void_Double_byref_Single_0;

		// Token: 0x040002DE RID: 734
		private static readonly IntPtr NativeMethodInfoPtr_I64_Private_Static_Int64_Int64_0;

		// Token: 0x040002DF RID: 735
		private static readonly IntPtr NativeMethodInfoPtr_I64_Private_Static_Int64_UInt64_0;

		// Token: 0x040002E0 RID: 736
		private static readonly IntPtr NativeMethodInfoPtr_GetConvKind_Private_Static_ConvKind_PredefinedType_PredefinedType_0;

		// Token: 0x040002E1 RID: 737
		private static readonly IntPtr NativeMethodInfoPtr_isUserDefinedConversion_Private_Static_Boolean_PredefinedType_PredefinedType_0;

		// Token: 0x040002E2 RID: 738
		private static readonly IntPtr NativeMethodInfoPtr_WhichSimpleConversionIsBetter_Private_BetterType_PredefinedType_PredefinedType_0;

		// Token: 0x040002E3 RID: 739
		private static readonly IntPtr NativeMethodInfoPtr_WhichTypeIsBetter_Private_BetterType_PredefinedType_PredefinedType_CType_0;

		// Token: 0x040002E4 RID: 740
		private static readonly IntPtr NativeMethodInfoPtr_WhichTypeIsBetter_Private_BetterType_CType_CType_CType_0;

		// Token: 0x040002E5 RID: 741
		private static readonly IntPtr NativeMethodInfoPtr_canConvert_Private_Boolean_CType_CType_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0;

		// Token: 0x040002E6 RID: 742
		private static readonly IntPtr NativeMethodInfoPtr_canConvert_Public_Boolean_CType_CType_0;

		// Token: 0x040002E7 RID: 743
		private static readonly IntPtr NativeMethodInfoPtr_canConvert_Private_Boolean_Expr_CType_0;

		// Token: 0x040002E8 RID: 744
		private static readonly IntPtr NativeMethodInfoPtr_canConvert_Private_Boolean_Expr_CType_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0;

		// Token: 0x040002E9 RID: 745
		private static readonly IntPtr NativeMethodInfoPtr_mustConvertCore_Private_Expr_Expr_CType_0;

		// Token: 0x040002EA RID: 746
		private static readonly IntPtr NativeMethodInfoPtr_mustConvertCore_Private_Expr_Expr_CType_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0;

		// Token: 0x040002EB RID: 747
		private static readonly IntPtr NativeMethodInfoPtr_tryConvert_Public_Expr_Expr_CType_0;

		// Token: 0x040002EC RID: 748
		private static readonly IntPtr NativeMethodInfoPtr_tryConvert_Private_Expr_Expr_CType_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0;

		// Token: 0x040002ED RID: 749
		private static readonly IntPtr NativeMethodInfoPtr_mustConvert_Public_Expr_Expr_CType_0;

		// Token: 0x040002EE RID: 750
		private static readonly IntPtr NativeMethodInfoPtr_mustConvert_Private_Expr_Expr_CType_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0;

		// Token: 0x040002EF RID: 751
		private static readonly IntPtr NativeMethodInfoPtr_mustCastCore_Private_Expr_Expr_CType_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0;

		// Token: 0x040002F0 RID: 752
		private static readonly IntPtr NativeMethodInfoPtr_CantConvert_Private_Static_RuntimeBinderException_Expr_CType_0;

		// Token: 0x040002F1 RID: 753
		private static readonly IntPtr NativeMethodInfoPtr_mustCast_Public_Expr_Expr_CType_0;

		// Token: 0x040002F2 RID: 754
		private static readonly IntPtr NativeMethodInfoPtr_mustCast_Public_Expr_Expr_CType_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0;

		// Token: 0x040002F3 RID: 755
		private static readonly IntPtr NativeMethodInfoPtr_MustCastInUncheckedContext_Private_Expr_Expr_CType_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0;

		// Token: 0x040002F4 RID: 756
		private static readonly IntPtr NativeMethodInfoPtr_canCast_Private_Boolean_CType_CType_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0;

		// Token: 0x040002F5 RID: 757
		private static readonly IntPtr NativeMethodInfoPtr_BindImplicitConversion_Private_Boolean_Expr_CType_CType_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0;

		// Token: 0x040002F6 RID: 758
		private static readonly IntPtr NativeMethodInfoPtr_BindImplicitConversion_Private_Boolean_Expr_CType_CType_byref_Expr_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0;

		// Token: 0x040002F7 RID: 759
		private static readonly IntPtr NativeMethodInfoPtr_BindImplicitConversion_Private_Boolean_Expr_CType_CType_Boolean_byref_Expr_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0;

		// Token: 0x040002F8 RID: 760
		private static readonly IntPtr NativeMethodInfoPtr_BindExplicitConversion_Private_Boolean_Expr_CType_CType_Boolean_byref_Expr_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0;

		// Token: 0x040002F9 RID: 761
		private static readonly IntPtr NativeMethodInfoPtr_BindExplicitConversion_Private_Boolean_Expr_CType_CType_byref_Expr_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0;

		// Token: 0x040002FA RID: 762
		private static readonly IntPtr NativeMethodInfoPtr_BindExplicitConversion_Private_Boolean_Expr_CType_CType_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0;

		// Token: 0x040002FB RID: 763
		private static readonly IntPtr NativeMethodInfoPtr_bindUserDefinedConversion_Private_Boolean_Expr_CType_CType_Boolean_byref_Expr_Boolean_0;

		// Token: 0x040002FC RID: 764
		private static readonly IntPtr NativeMethodInfoPtr_HandleAmbiguity_Private_Static_RuntimeBinderException_CType_CType_List_1_UdConvInfo_Int32_Int32_0;

		// Token: 0x040002FD RID: 765
		private static readonly IntPtr NativeMethodInfoPtr_MarkAsIntermediateConversion_Private_Static_Void_Expr_0;

		// Token: 0x040002FE RID: 766
		private static readonly IntPtr NativeMethodInfoPtr_BindUDConversionCore_Private_Expr_Expr_CType_CType_CType_MethWithInst_0;

		// Token: 0x040002FF RID: 767
		private static readonly IntPtr NativeMethodInfoPtr_BindUDConversionCore_Private_Expr_Expr_CType_CType_CType_MethWithInst_byref_Expr_0;

		// Token: 0x04000300 RID: 768
		private static readonly IntPtr NativeMethodInfoPtr_bindConstantCast_Private_ConstCastResult_Expr_CType_Boolean_byref_Expr_Boolean_0;

		// Token: 0x04000301 RID: 769
		private static readonly IntPtr NativeMethodInfoPtr_CompareSrcTypesBased_Private_Int32_CType_Boolean_CType_Boolean_0;

		// Token: 0x04000302 RID: 770
		private static readonly IntPtr NativeMethodInfoPtr_CompareDstTypesBased_Private_Int32_CType_Boolean_CType_Boolean_0;

		// Token: 0x04000303 RID: 771
		private static readonly IntPtr NativeMethodInfoPtr_BindDecimalConstCast_Private_Static_Expr_CType_CType_ExprConstant_0;

		// Token: 0x04000304 RID: 772
		private static readonly IntPtr NativeMethodInfoPtr_CanExplicitConversionBeBoundInUncheckedContext_Private_Boolean_Expr_CType_CType_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0;

		// Token: 0x04000305 RID: 773
		private static readonly IntPtr NativeMethodInfoPtr_get_Context_Public_get_BindingContext_0;

		// Token: 0x04000306 RID: 774
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_BindingContext_0;

		// Token: 0x04000307 RID: 775
		private static readonly IntPtr NativeMethodInfoPtr_GetPredefindType_Private_Static_AggregateType_PredefinedType_0;

		// Token: 0x04000308 RID: 776
		private static readonly IntPtr NativeMethodInfoPtr_GenerateAssignmentConversion_Private_Expr_Expr_Expr_Boolean_0;

		// Token: 0x04000309 RID: 777
		private static readonly IntPtr NativeMethodInfoPtr_BindAssignment_Public_Expr_Expr_Expr_Boolean_0;

		// Token: 0x0400030A RID: 778
		private static readonly IntPtr NativeMethodInfoPtr_BindArrayIndexCore_Internal_Expr_Expr_Expr_0;

		// Token: 0x0400030B RID: 779
		private static readonly IntPtr NativeMethodInfoPtr_bindSimpleCast_Private_Void_Expr_CType_byref_Expr_0;

		// Token: 0x0400030C RID: 780
		private static readonly IntPtr NativeMethodInfoPtr_bindSimpleCast_Private_Void_Expr_CType_byref_Expr_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_0;

		// Token: 0x0400030D RID: 781
		private static readonly IntPtr NativeMethodInfoPtr_BindToMethod_Private_ExprCall_MethWithInst_Expr_ExprMemberGroup_MemLookFlags_0;

		// Token: 0x0400030E RID: 782
		private static readonly IntPtr NativeMethodInfoPtr_BindToField_Internal_Expr_Expr_FieldWithType_BindingFlag_0;

		// Token: 0x0400030F RID: 783
		private static readonly IntPtr NativeMethodInfoPtr_BindToProperty_Internal_ExprProperty_Expr_PropWithType_BindingFlag_Expr_ExprMemberGroup_0;

		// Token: 0x04000310 RID: 784
		private static readonly IntPtr NativeMethodInfoPtr_bindUDUnop_Internal_Expr_ExpressionKind_Expr_0;

		// Token: 0x04000311 RID: 785
		private static readonly IntPtr NativeMethodInfoPtr_BindLiftedUDUnop_Private_ExprCall_Expr_CType_MethPropWithInst_0;

		// Token: 0x04000312 RID: 786
		private static readonly IntPtr NativeMethodInfoPtr_BindUDUnopCall_Private_ExprCall_Expr_CType_MethPropWithInst_0;

		// Token: 0x04000313 RID: 787
		private static readonly IntPtr NativeMethodInfoPtr_BindMethodGroupToArgumentsCore_Private_GroupToArgsBinderResult_BindingFlag_ExprMemberGroup_Expr_Int32_NamedArgumentsKind_0;

		// Token: 0x04000314 RID: 788
		private static readonly IntPtr NativeMethodInfoPtr_BindMethodGroupToArguments_Internal_ExprWithArgs_BindingFlag_ExprMemberGroup_Expr_0;

		// Token: 0x04000315 RID: 789
		private static readonly IntPtr NativeMethodInfoPtr_FindNamedArgumentsType_Private_Static_NamedArgumentsKind_Expr_0;

		// Token: 0x04000316 RID: 790
		private static readonly IntPtr NativeMethodInfoPtr_BadOperatorTypesError_Private_Static_RuntimeBinderException_Expr_Expr_0;

		// Token: 0x04000317 RID: 791
		private static readonly IntPtr NativeMethodInfoPtr_GetStandardLvalueError_Private_Static_ErrorCode_CheckLvalueKind_0;

		// Token: 0x04000318 RID: 792
		private static readonly IntPtr NativeMethodInfoPtr_CheckLvalueProp_Private_Void_ExprProperty_0;

		// Token: 0x04000319 RID: 793
		private static readonly IntPtr NativeMethodInfoPtr_CheckPropertyAccess_Private_Void_MethWithType_PropWithType_CType_0;

		// Token: 0x0400031A RID: 794
		private static readonly IntPtr NativeMethodInfoPtr_CheckLvalue_Private_Void_Expr_CheckLvalueKind_0;

		// Token: 0x0400031B RID: 795
		private static readonly IntPtr NativeMethodInfoPtr_PostBindMethod_Private_Static_Void_MethWithInst_0;

		// Token: 0x0400031C RID: 796
		private static readonly IntPtr NativeMethodInfoPtr_PostBindProperty_Private_Static_Void_PropWithType_byref_MethWithType_byref_MethWithType_0;

		// Token: 0x0400031D RID: 797
		private static readonly IntPtr NativeMethodInfoPtr_AdjustMemberObject_Private_Expr_SymWithType_Expr_0;

		// Token: 0x0400031E RID: 798
		private static readonly IntPtr NativeMethodInfoPtr_IsMatchingStatic_Private_Static_Boolean_SymWithType_Expr_0;

		// Token: 0x0400031F RID: 799
		private static readonly IntPtr NativeMethodInfoPtr_verifyMethodArgs_Private_Void_ExprWithArgs_CType_0;

		// Token: 0x04000320 RID: 800
		private static readonly IntPtr NativeMethodInfoPtr_AdjustCallArgumentsForParams_Private_Void_CType_CType_MethodOrPropertySymbol_TypeArray_Expr_byref_Expr_0;

		// Token: 0x04000321 RID: 801
		private static readonly IntPtr NativeMethodInfoPtr_ChooseArrayIndexType_Internal_CType_Expr_0;

		// Token: 0x04000322 RID: 802
		private static readonly IntPtr NativeMethodInfoPtr_FillInArgInfoFromArgList_Internal_Static_Void_ArgInfos_Expr_0;

		// Token: 0x04000323 RID: 803
		private static readonly IntPtr NativeMethodInfoPtr_TryGetExpandedParams_Private_Static_Boolean_TypeArray_Int32_byref_TypeArray_0;

		// Token: 0x04000324 RID: 804
		private static readonly IntPtr NativeMethodInfoPtr_IsMethPropCallable_Public_Static_Boolean_MethodOrPropertySymbol_Boolean_0;

		// Token: 0x04000325 RID: 805
		private static readonly IntPtr NativeMethodInfoPtr_IsConvInTable_Private_Static_Boolean_List_1_UdConvInfo_MethodSymbol_AggregateType_Boolean_Boolean_0;

		// Token: 0x04000326 RID: 806
		private static readonly IntPtr NativeMethodInfoPtr_isConstantInRange_Private_Static_Boolean_ExprConstant_CType_0;

		// Token: 0x04000327 RID: 807
		private static readonly IntPtr NativeMethodInfoPtr_isConstantInRange_Private_Static_Boolean_ExprConstant_CType_Boolean_0;

		// Token: 0x04000328 RID: 808
		private static readonly IntPtr NativeMethodInfoPtr_ExpressionKindName_Private_Static_Name_ExpressionKind_0;

		// Token: 0x04000329 RID: 809
		private static readonly IntPtr NativeMethodInfoPtr_CheckUnsafe_Private_Static_Void_CType_0;

		// Token: 0x0400032A RID: 810
		private static readonly IntPtr NativeMethodInfoPtr_get_ContextForMemberLookup_Private_get_AggregateSymbol_0;

		// Token: 0x0400032B RID: 811
		private static readonly IntPtr NativeMethodInfoPtr_WrapShortLivedExpression_Private_Static_ExprWrap_Expr_0;

		// Token: 0x0400032C RID: 812
		private static readonly IntPtr NativeMethodInfoPtr_GenerateOptimizedAssignment_Private_Static_ExprAssignment_Expr_Expr_0;

		// Token: 0x0400032D RID: 813
		private static readonly IntPtr NativeMethodInfoPtr_CountArguments_Internal_Static_Int32_Expr_0;

		// Token: 0x0400032E RID: 814
		private static readonly IntPtr NativeMethodInfoPtr_IsNullableConstructor_Private_Static_Boolean_Expr_byref_ExprCall_0;

		// Token: 0x0400032F RID: 815
		private static readonly IntPtr NativeMethodInfoPtr_StripNullableConstructor_Private_Static_Expr_Expr_0;

		// Token: 0x04000330 RID: 816
		private static readonly IntPtr NativeMethodInfoPtr_BindNubValue_Private_Static_Expr_Expr_0;

		// Token: 0x04000331 RID: 817
		private static readonly IntPtr NativeMethodInfoPtr_BindNubNew_Private_Static_ExprCall_Expr_0;

		// Token: 0x04000332 RID: 818
		private static readonly IntPtr NativeMethodInfoPtr_BindUserDefinedBinOp_Private_ExprBinOp_ExpressionKind_BinOpArgInfo_0;

		// Token: 0x04000333 RID: 819
		private static readonly IntPtr NativeMethodInfoPtr_GetSpecialBinopSignatures_Private_Boolean_List_1_BinOpFullSig_BinOpArgInfo_0;

		// Token: 0x04000334 RID: 820
		private static readonly IntPtr NativeMethodInfoPtr_GetStandardAndLiftedBinopSignatures_Private_Boolean_List_1_BinOpFullSig_BinOpArgInfo_0;

		// Token: 0x04000335 RID: 821
		private static readonly IntPtr NativeMethodInfoPtr_FindBestSignatureInList_Private_Int32_List_1_BinOpFullSig_BinOpArgInfo_0;

		// Token: 0x04000336 RID: 822
		private static readonly IntPtr NativeMethodInfoPtr_BindNullEqualityComparison_Private_Static_ExprBinOp_ExpressionKind_BinOpArgInfo_0;

		// Token: 0x04000337 RID: 823
		private static readonly IntPtr NativeMethodInfoPtr_BindStandardBinop_Public_Expr_ExpressionKind_Expr_Expr_0;

		// Token: 0x04000338 RID: 824
		private static readonly IntPtr NativeMethodInfoPtr_BindStandardBinopCore_Private_Expr_BinOpArgInfo_BinOpFullSig_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_0;

		// Token: 0x04000339 RID: 825
		private static readonly IntPtr NativeMethodInfoPtr_BindLiftedStandardBinOp_Private_ExprBinOp_BinOpArgInfo_BinOpFullSig_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_0;

		// Token: 0x0400033A RID: 826
		private static readonly IntPtr NativeMethodInfoPtr_LiftArgument_Private_Void_Expr_CType_Boolean_byref_Expr_byref_Expr_0;

		// Token: 0x0400033B RID: 827
		private static readonly IntPtr NativeMethodInfoPtr_GetDelBinOpSigs_Private_Boolean_List_1_BinOpFullSig_BinOpArgInfo_0;

		// Token: 0x0400033C RID: 828
		private static readonly IntPtr NativeMethodInfoPtr_CanConvertArg1_Private_Boolean_BinOpArgInfo_CType_byref_LiftFlags_byref_CType_byref_CType_0;

		// Token: 0x0400033D RID: 829
		private static readonly IntPtr NativeMethodInfoPtr_CanConvertArg2_Private_Boolean_BinOpArgInfo_CType_byref_LiftFlags_byref_CType_byref_CType_0;

		// Token: 0x0400033E RID: 830
		private static readonly IntPtr NativeMethodInfoPtr_RecordBinOpSigFromArgs_Private_Static_Void_List_1_BinOpFullSig_BinOpArgInfo_0;

		// Token: 0x0400033F RID: 831
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumBinOpSigs_Private_Boolean_List_1_BinOpFullSig_BinOpArgInfo_0;

		// Token: 0x04000340 RID: 832
		private static readonly IntPtr NativeMethodInfoPtr_IsEnumArithmeticBinOp_Private_Static_Boolean_ExpressionKind_BinOpArgInfo_0;

		// Token: 0x04000341 RID: 833
		private static readonly IntPtr NativeMethodInfoPtr_GetRefEqualSigs_Private_Boolean_List_1_BinOpFullSig_BinOpArgInfo_0;

		// Token: 0x04000342 RID: 834
		private static readonly IntPtr NativeMethodInfoPtr_WhichBofsIsBetter_Private_Int32_BinOpFullSig_BinOpFullSig_CType_CType_0;

		// Token: 0x04000343 RID: 835
		private static readonly IntPtr NativeMethodInfoPtr_CalculateExprAndUnaryOpKinds_Private_Static_ValueTuple_3_ExpressionKind_UnaOpKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_OperatorKind_Boolean_0;

		// Token: 0x04000344 RID: 836
		private static readonly IntPtr NativeMethodInfoPtr_BindStandardUnaryOperator_Public_Expr_OperatorKind_Expr_0;

		// Token: 0x04000345 RID: 837
		private static readonly IntPtr NativeMethodInfoPtr_PopulateSignatureList_Private_UnaryOperatorSignatureFindResult_Expr_UnaOpKind_UnaOpMask_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_List_1_UnaOpFullSig_byref_Expr_0;

		// Token: 0x04000346 RID: 838
		private static readonly IntPtr NativeMethodInfoPtr_FindApplicableSignatures_Private_Boolean_Expr_UnaOpMask_List_1_UnaOpFullSig_0;

		// Token: 0x04000347 RID: 839
		private static readonly IntPtr NativeMethodInfoPtr_BindLiftedStandardUnop_Private_ExprOperator_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_UnaOpFullSig_0;

		// Token: 0x04000348 RID: 840
		private static readonly IntPtr NativeMethodInfoPtr_WhichUofsIsBetter_Private_Int32_UnaOpFullSig_UnaOpFullSig_CType_0;

		// Token: 0x04000349 RID: 841
		private static readonly IntPtr NativeMethodInfoPtr_BindIntBinOp_Private_Static_ExprOperator_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_0;

		// Token: 0x0400034A RID: 842
		private static readonly IntPtr NativeMethodInfoPtr_BindIntUnaOp_Private_Static_ExprOperator_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_0;

		// Token: 0x0400034B RID: 843
		private static readonly IntPtr NativeMethodInfoPtr_BindRealBinOp_Private_Static_ExprOperator_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_0;

		// Token: 0x0400034C RID: 844
		private static readonly IntPtr NativeMethodInfoPtr_BindRealUnaOp_Private_Static_ExprOperator_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_0;

		// Token: 0x0400034D RID: 845
		private static readonly IntPtr NativeMethodInfoPtr_BindIncOp_Private_Expr_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_UnaOpFullSig_0;

		// Token: 0x0400034E RID: 846
		private static readonly IntPtr NativeMethodInfoPtr_BindIncOpCore_Private_Expr_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_CType_0;

		// Token: 0x0400034F RID: 847
		private static readonly IntPtr NativeMethodInfoPtr_LScalar_Private_Expr_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_CType_ConstVal_CType_0;

		// Token: 0x04000350 RID: 848
		private static readonly IntPtr NativeMethodInfoPtr_BindNonliftedIncOp_Private_ExprMulti_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_UnaOpFullSig_0;

		// Token: 0x04000351 RID: 849
		private static readonly IntPtr NativeMethodInfoPtr_BindLiftedIncOp_Private_ExprMulti_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_UnaOpFullSig_0;

		// Token: 0x04000352 RID: 850
		private static readonly IntPtr NativeMethodInfoPtr_BindDecBinOp_Private_Static_ExprBinOp_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_0;

		// Token: 0x04000353 RID: 851
		private static readonly IntPtr NativeMethodInfoPtr_BindDecUnaOp_Private_Static_ExprUnaryOp_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_0;

		// Token: 0x04000354 RID: 852
		private static readonly IntPtr NativeMethodInfoPtr_BindStrBinOp_Private_Static_Expr_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_0;

		// Token: 0x04000355 RID: 853
		private static readonly IntPtr NativeMethodInfoPtr_BindShiftOp_Private_Static_ExprBinOp_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_0;

		// Token: 0x04000356 RID: 854
		private static readonly IntPtr NativeMethodInfoPtr_BindBoolBinOp_Private_Static_ExprBinOp_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_0;

		// Token: 0x04000357 RID: 855
		private static readonly IntPtr NativeMethodInfoPtr_BindBoolBitwiseOp_Private_ExprOperator_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_0;

		// Token: 0x04000358 RID: 856
		private static readonly IntPtr NativeMethodInfoPtr_BindLiftedBoolBitwiseOp_Private_Static_Expr_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_0;

		// Token: 0x04000359 RID: 857
		private static readonly IntPtr NativeMethodInfoPtr_BindBoolUnaOp_Private_Static_Expr_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_0;

		// Token: 0x0400035A RID: 858
		private static readonly IntPtr NativeMethodInfoPtr_BindStrCmpOp_Private_Static_ExprBinOp_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_0;

		// Token: 0x0400035B RID: 859
		private static readonly IntPtr NativeMethodInfoPtr_BindRefCmpOp_Private_Static_ExprBinOp_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_0;

		// Token: 0x0400035C RID: 860
		private static readonly IntPtr NativeMethodInfoPtr_BindDelBinOp_Private_Static_Expr_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_0;

		// Token: 0x0400035D RID: 861
		private static readonly IntPtr NativeMethodInfoPtr_BindEnumBinOp_Private_Static_Expr_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_0;

		// Token: 0x0400035E RID: 862
		private static readonly IntPtr NativeMethodInfoPtr_BindLiftedEnumArithmeticBinOp_Private_Expr_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_0;

		// Token: 0x0400035F RID: 863
		private static readonly IntPtr NativeMethodInfoPtr_BindEnumUnaOp_Private_Static_Expr_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_0;

		// Token: 0x04000360 RID: 864
		private static readonly IntPtr NativeMethodInfoPtr_GetBinopKindAndFlags_Private_ValueTuple_2_BinOpKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_ExpressionKind_0;

		// Token: 0x04000361 RID: 865
		private static readonly IntPtr NativeMethodInfoPtr_BindIntOp_Private_ExprOperator_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_PredefinedType_0;

		// Token: 0x04000362 RID: 866
		private static readonly IntPtr NativeMethodInfoPtr_BindIntegerNeg_Private_ExprOperator_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_PredefinedType_0;

		// Token: 0x04000363 RID: 867
		private static readonly IntPtr NativeMethodInfoPtr_BindFloatOp_Private_Static_ExprOperator_ExpressionKind_Expr_Expr_0;

		// Token: 0x04000364 RID: 868
		private static readonly IntPtr NativeMethodInfoPtr_BindStringConcat_Private_Static_ExprConcat_Expr_Expr_0;

		// Token: 0x04000365 RID: 869
		private static readonly IntPtr NativeMethodInfoPtr_AmbiguousOperatorError_Private_Static_RuntimeBinderException_Expr_Expr_0;

		// Token: 0x04000366 RID: 870
		private static readonly IntPtr NativeMethodInfoPtr_BindUserBoolOp_Private_Expr_ExpressionKind_ExprCall_0;

		// Token: 0x04000367 RID: 871
		private static readonly IntPtr NativeMethodInfoPtr_GetUserDefinedBinopArgumentType_Private_Static_AggregateType_CType_0;

		// Token: 0x04000368 RID: 872
		private static readonly IntPtr NativeMethodInfoPtr_GetUserDefinedBinopArgumentTypes_Private_Static_Int32_CType_CType_Il2CppReferenceArray_1_AggregateType_0;

		// Token: 0x04000369 RID: 873
		private static readonly IntPtr NativeMethodInfoPtr_UserDefinedBinaryOperatorCanBeLifted_Private_Static_Boolean_ExpressionKind_MethodSymbol_AggregateType_TypeArray_0;

		// Token: 0x0400036A RID: 874
		private static readonly IntPtr NativeMethodInfoPtr_UserDefinedBinaryOperatorIsApplicable_Private_Boolean_List_1_CandidateFunctionMember_ExpressionKind_MethodSymbol_AggregateType_Expr_Expr_Boolean_0;

		// Token: 0x0400036B RID: 875
		private static readonly IntPtr NativeMethodInfoPtr_GetApplicableUserDefinedBinaryOperatorCandidates_Private_Boolean_List_1_CandidateFunctionMember_ExpressionKind_AggregateType_Expr_Expr_Boolean_0;

		// Token: 0x0400036C RID: 876
		private static readonly IntPtr NativeMethodInfoPtr_GetApplicableUserDefinedBinaryOperatorCandidatesInBaseTypes_Private_AggregateType_List_1_CandidateFunctionMember_ExpressionKind_AggregateType_Expr_Expr_Boolean_AggregateType_0;

		// Token: 0x0400036D RID: 877
		private static readonly IntPtr NativeMethodInfoPtr_BindUDBinop_Private_ExprCall_ExpressionKind_Expr_Expr_Boolean_byref_MethPropWithInst_0;

		// Token: 0x0400036E RID: 878
		private static readonly IntPtr NativeMethodInfoPtr_BindUDBinopCall_Private_ExprCall_Expr_Expr_TypeArray_CType_MethPropWithInst_0;

		// Token: 0x0400036F RID: 879
		private static readonly IntPtr NativeMethodInfoPtr_BindLiftedUDBinop_Private_ExprCall_ExpressionKind_Expr_Expr_TypeArray_MethPropWithInst_0;

		// Token: 0x04000370 RID: 880
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumBinOpType_Private_Static_AggregateType_ExpressionKind_CType_CType_byref_AggregateType_0;

		// Token: 0x04000371 RID: 881
		private static readonly IntPtr NativeMethodInfoPtr_CreateBinopForPredefMethodCall_Private_Static_ExprBinOp_ExpressionKind_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_CType_Expr_Expr_0;

		// Token: 0x04000372 RID: 882
		private static readonly IntPtr NativeMethodInfoPtr_CreateUnaryOpForPredefMethodCall_Private_Static_ExprUnaryOp_ExpressionKind_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_CType_Expr_0;

		// Token: 0x02000036 RID: 54
		public sealed class BinOpArgInfo : Object
		{
			// Token: 0x060002DA RID: 730 RVA: 0x00015DC0 File Offset: 0x00013FC0
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 964337, RefRangeEnd = 964338, XrefRangeStart = 964327, XrefRangeEnd = 964337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe BinOpArgInfo(Expr op1, Expr op2)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExpressionBinder.BinOpArgInfo>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(op1);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(op2);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.BinOpArgInfo.NativeMethodInfoPtr__ctor_Public_Void_Expr_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002DB RID: 731 RVA: 0x00015E3C File Offset: 0x0001403C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 964338, RefRangeEnd = 964339, XrefRangeStart = 964338, XrefRangeEnd = 964338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool ValidForDelegate()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.BinOpArgInfo.NativeMethodInfoPtr_ValidForDelegate_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060002DC RID: 732 RVA: 0x00015E8C File Offset: 0x0001408C
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 964339, RefRangeEnd = 964342, XrefRangeStart = 964339, XrefRangeEnd = 964339, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool ValidForEnumAndUnderlyingType()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.BinOpArgInfo.NativeMethodInfoPtr_ValidForEnumAndUnderlyingType_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060002DD RID: 733 RVA: 0x00015EDC File Offset: 0x000140DC
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 964342, RefRangeEnd = 964343, XrefRangeStart = 964342, XrefRangeEnd = 964342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool ValidForUnderlyingTypeAndEnum()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.BinOpArgInfo.NativeMethodInfoPtr_ValidForUnderlyingTypeAndEnum_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060002DE RID: 734 RVA: 0x00015F2C File Offset: 0x0001412C
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 964343, RefRangeEnd = 964345, XrefRangeStart = 964343, XrefRangeEnd = 964343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool ValidForEnum()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.BinOpArgInfo.NativeMethodInfoPtr_ValidForEnum_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060002DF RID: 735 RVA: 0x00015F7C File Offset: 0x0001417C
			// Note: this type is marked as 'beforefieldinit'.
			static BinOpArgInfo()
			{
				Il2CppClassPointerStore<ExpressionBinder.BinOpArgInfo>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, "BinOpArgInfo");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExpressionBinder.BinOpArgInfo>.NativeClassPtr);
				ExpressionBinder.BinOpArgInfo.NativeFieldInfoPtr_arg1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.BinOpArgInfo>.NativeClassPtr, "arg1");
				ExpressionBinder.BinOpArgInfo.NativeFieldInfoPtr_arg2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.BinOpArgInfo>.NativeClassPtr, "arg2");
				ExpressionBinder.BinOpArgInfo.NativeFieldInfoPtr_pt1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.BinOpArgInfo>.NativeClassPtr, "pt1");
				ExpressionBinder.BinOpArgInfo.NativeFieldInfoPtr_pt2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.BinOpArgInfo>.NativeClassPtr, "pt2");
				ExpressionBinder.BinOpArgInfo.NativeFieldInfoPtr_ptRaw1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.BinOpArgInfo>.NativeClassPtr, "ptRaw1");
				ExpressionBinder.BinOpArgInfo.NativeFieldInfoPtr_ptRaw2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.BinOpArgInfo>.NativeClassPtr, "ptRaw2");
				ExpressionBinder.BinOpArgInfo.NativeFieldInfoPtr_type1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.BinOpArgInfo>.NativeClassPtr, "type1");
				ExpressionBinder.BinOpArgInfo.NativeFieldInfoPtr_type2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.BinOpArgInfo>.NativeClassPtr, "type2");
				ExpressionBinder.BinOpArgInfo.NativeFieldInfoPtr_typeRaw1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.BinOpArgInfo>.NativeClassPtr, "typeRaw1");
				ExpressionBinder.BinOpArgInfo.NativeFieldInfoPtr_typeRaw2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.BinOpArgInfo>.NativeClassPtr, "typeRaw2");
				ExpressionBinder.BinOpArgInfo.NativeFieldInfoPtr_binopKind = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.BinOpArgInfo>.NativeClassPtr, "binopKind");
				ExpressionBinder.BinOpArgInfo.NativeFieldInfoPtr_mask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.BinOpArgInfo>.NativeClassPtr, "mask");
				ExpressionBinder.BinOpArgInfo.NativeMethodInfoPtr__ctor_Public_Void_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.BinOpArgInfo>.NativeClassPtr, 100663780);
				ExpressionBinder.BinOpArgInfo.NativeMethodInfoPtr_ValidForDelegate_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.BinOpArgInfo>.NativeClassPtr, 100663781);
				ExpressionBinder.BinOpArgInfo.NativeMethodInfoPtr_ValidForEnumAndUnderlyingType_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.BinOpArgInfo>.NativeClassPtr, 100663782);
				ExpressionBinder.BinOpArgInfo.NativeMethodInfoPtr_ValidForUnderlyingTypeAndEnum_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.BinOpArgInfo>.NativeClassPtr, 100663783);
				ExpressionBinder.BinOpArgInfo.NativeMethodInfoPtr_ValidForEnum_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.BinOpArgInfo>.NativeClassPtr, 100663784);
			}

			// Token: 0x060002E0 RID: 736 RVA: 0x000020F4 File Offset: 0x000002F4
			public BinOpArgInfo(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000098 RID: 152
			// (get) Token: 0x060002E1 RID: 737 RVA: 0x000160FC File Offset: 0x000142FC
			// (set) Token: 0x060002E2 RID: 738 RVA: 0x00016130 File Offset: 0x00014330
			public unsafe Expr arg1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.BinOpArgInfo.NativeFieldInfoPtr_arg1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.BinOpArgInfo.NativeFieldInfoPtr_arg1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000099 RID: 153
			// (get) Token: 0x060002E3 RID: 739 RVA: 0x00016158 File Offset: 0x00014358
			// (set) Token: 0x060002E4 RID: 740 RVA: 0x0001618C File Offset: 0x0001438C
			public unsafe Expr arg2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.BinOpArgInfo.NativeFieldInfoPtr_arg2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.BinOpArgInfo.NativeFieldInfoPtr_arg2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700009A RID: 154
			// (get) Token: 0x060002E5 RID: 741 RVA: 0x000161B4 File Offset: 0x000143B4
			// (set) Token: 0x060002E6 RID: 742 RVA: 0x000161DC File Offset: 0x000143DC
			public unsafe PredefinedType pt1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.BinOpArgInfo.NativeFieldInfoPtr_pt1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.BinOpArgInfo.NativeFieldInfoPtr_pt1)) = value;
				}
			}

			// Token: 0x1700009B RID: 155
			// (get) Token: 0x060002E7 RID: 743 RVA: 0x00016200 File Offset: 0x00014400
			// (set) Token: 0x060002E8 RID: 744 RVA: 0x00016228 File Offset: 0x00014428
			public unsafe PredefinedType pt2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.BinOpArgInfo.NativeFieldInfoPtr_pt2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.BinOpArgInfo.NativeFieldInfoPtr_pt2)) = value;
				}
			}

			// Token: 0x1700009C RID: 156
			// (get) Token: 0x060002E9 RID: 745 RVA: 0x0001624C File Offset: 0x0001444C
			// (set) Token: 0x060002EA RID: 746 RVA: 0x00016274 File Offset: 0x00014474
			public unsafe PredefinedType ptRaw1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.BinOpArgInfo.NativeFieldInfoPtr_ptRaw1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.BinOpArgInfo.NativeFieldInfoPtr_ptRaw1)) = value;
				}
			}

			// Token: 0x1700009D RID: 157
			// (get) Token: 0x060002EB RID: 747 RVA: 0x00016298 File Offset: 0x00014498
			// (set) Token: 0x060002EC RID: 748 RVA: 0x000162C0 File Offset: 0x000144C0
			public unsafe PredefinedType ptRaw2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.BinOpArgInfo.NativeFieldInfoPtr_ptRaw2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.BinOpArgInfo.NativeFieldInfoPtr_ptRaw2)) = value;
				}
			}

			// Token: 0x1700009E RID: 158
			// (get) Token: 0x060002ED RID: 749 RVA: 0x000162E4 File Offset: 0x000144E4
			// (set) Token: 0x060002EE RID: 750 RVA: 0x00016318 File Offset: 0x00014518
			public unsafe CType type1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.BinOpArgInfo.NativeFieldInfoPtr_type1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.BinOpArgInfo.NativeFieldInfoPtr_type1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700009F RID: 159
			// (get) Token: 0x060002EF RID: 751 RVA: 0x00016340 File Offset: 0x00014540
			// (set) Token: 0x060002F0 RID: 752 RVA: 0x00016374 File Offset: 0x00014574
			public unsafe CType type2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.BinOpArgInfo.NativeFieldInfoPtr_type2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.BinOpArgInfo.NativeFieldInfoPtr_type2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000A0 RID: 160
			// (get) Token: 0x060002F1 RID: 753 RVA: 0x0001639C File Offset: 0x0001459C
			// (set) Token: 0x060002F2 RID: 754 RVA: 0x000163D0 File Offset: 0x000145D0
			public unsafe CType typeRaw1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.BinOpArgInfo.NativeFieldInfoPtr_typeRaw1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.BinOpArgInfo.NativeFieldInfoPtr_typeRaw1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000A1 RID: 161
			// (get) Token: 0x060002F3 RID: 755 RVA: 0x000163F8 File Offset: 0x000145F8
			// (set) Token: 0x060002F4 RID: 756 RVA: 0x0001642C File Offset: 0x0001462C
			public unsafe CType typeRaw2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.BinOpArgInfo.NativeFieldInfoPtr_typeRaw2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.BinOpArgInfo.NativeFieldInfoPtr_typeRaw2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000A2 RID: 162
			// (get) Token: 0x060002F5 RID: 757 RVA: 0x00016454 File Offset: 0x00014654
			// (set) Token: 0x060002F6 RID: 758 RVA: 0x0001647C File Offset: 0x0001467C
			public unsafe BinOpKind binopKind
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.BinOpArgInfo.NativeFieldInfoPtr_binopKind);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.BinOpArgInfo.NativeFieldInfoPtr_binopKind)) = value;
				}
			}

			// Token: 0x170000A3 RID: 163
			// (get) Token: 0x060002F7 RID: 759 RVA: 0x000164A0 File Offset: 0x000146A0
			// (set) Token: 0x060002F8 RID: 760 RVA: 0x000164C8 File Offset: 0x000146C8
			public unsafe BinOpMask mask
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.BinOpArgInfo.NativeFieldInfoPtr_mask);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.BinOpArgInfo.NativeFieldInfoPtr_mask)) = value;
				}
			}

			// Token: 0x04000373 RID: 883
			private static readonly IntPtr NativeFieldInfoPtr_arg1;

			// Token: 0x04000374 RID: 884
			private static readonly IntPtr NativeFieldInfoPtr_arg2;

			// Token: 0x04000375 RID: 885
			private static readonly IntPtr NativeFieldInfoPtr_pt1;

			// Token: 0x04000376 RID: 886
			private static readonly IntPtr NativeFieldInfoPtr_pt2;

			// Token: 0x04000377 RID: 887
			private static readonly IntPtr NativeFieldInfoPtr_ptRaw1;

			// Token: 0x04000378 RID: 888
			private static readonly IntPtr NativeFieldInfoPtr_ptRaw2;

			// Token: 0x04000379 RID: 889
			private static readonly IntPtr NativeFieldInfoPtr_type1;

			// Token: 0x0400037A RID: 890
			private static readonly IntPtr NativeFieldInfoPtr_type2;

			// Token: 0x0400037B RID: 891
			private static readonly IntPtr NativeFieldInfoPtr_typeRaw1;

			// Token: 0x0400037C RID: 892
			private static readonly IntPtr NativeFieldInfoPtr_typeRaw2;

			// Token: 0x0400037D RID: 893
			private static readonly IntPtr NativeFieldInfoPtr_binopKind;

			// Token: 0x0400037E RID: 894
			private static readonly IntPtr NativeFieldInfoPtr_mask;

			// Token: 0x0400037F RID: 895
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Expr_Expr_0;

			// Token: 0x04000380 RID: 896
			private static readonly IntPtr NativeMethodInfoPtr_ValidForDelegate_Public_Boolean_0;

			// Token: 0x04000381 RID: 897
			private static readonly IntPtr NativeMethodInfoPtr_ValidForEnumAndUnderlyingType_Public_Boolean_0;

			// Token: 0x04000382 RID: 898
			private static readonly IntPtr NativeMethodInfoPtr_ValidForUnderlyingTypeAndEnum_Public_Boolean_0;

			// Token: 0x04000383 RID: 899
			private static readonly IntPtr NativeMethodInfoPtr_ValidForEnum_Public_Boolean_0;
		}

		// Token: 0x02000037 RID: 55
		public class BinOpSig : Object
		{
			// Token: 0x060002F9 RID: 761 RVA: 0x000164EC File Offset: 0x000146EC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe BinOpSig()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExpressionBinder.BinOpSig>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.BinOpSig.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002FA RID: 762 RVA: 0x00016538 File Offset: 0x00014738
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 964347, RefRangeEnd = 964367, XrefRangeStart = 964345, XrefRangeEnd = 964347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe BinOpSig(PredefinedType pt1, PredefinedType pt2, BinOpMask mask, int cbosSkip, ExpressionBinder.PfnBindBinOp pfn, OpSigFlags grfos, BinOpFuncKind fnkind)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExpressionBinder.BinOpSig>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref pt1;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pt2;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mask;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cbosSkip;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pfn);
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref grfos;
				ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fnkind;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.BinOpSig.NativeMethodInfoPtr__ctor_Public_Void_PredefinedType_PredefinedType_BinOpMask_Int32_PfnBindBinOp_OpSigFlags_BinOpFuncKind_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002FB RID: 763 RVA: 0x0001660C File Offset: 0x0001480C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 964367, RefRangeEnd = 964368, XrefRangeStart = 964367, XrefRangeEnd = 964367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool ConvertOperandsBeforeBinding()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.BinOpSig.NativeMethodInfoPtr_ConvertOperandsBeforeBinding_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060002FC RID: 764 RVA: 0x0001665C File Offset: 0x0001485C
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 964368, RefRangeEnd = 964370, XrefRangeStart = 964368, XrefRangeEnd = 964368, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool CanLift()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.BinOpSig.NativeMethodInfoPtr_CanLift_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060002FD RID: 765 RVA: 0x000166AC File Offset: 0x000148AC
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 964370, RefRangeEnd = 964371, XrefRangeStart = 964370, XrefRangeEnd = 964370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool AutoLift()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.BinOpSig.NativeMethodInfoPtr_AutoLift_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060002FE RID: 766 RVA: 0x000166FC File Offset: 0x000148FC
			// Note: this type is marked as 'beforefieldinit'.
			static BinOpSig()
			{
				Il2CppClassPointerStore<ExpressionBinder.BinOpSig>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, "BinOpSig");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExpressionBinder.BinOpSig>.NativeClassPtr);
				ExpressionBinder.BinOpSig.NativeFieldInfoPtr_pt1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.BinOpSig>.NativeClassPtr, "pt1");
				ExpressionBinder.BinOpSig.NativeFieldInfoPtr_pt2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.BinOpSig>.NativeClassPtr, "pt2");
				ExpressionBinder.BinOpSig.NativeFieldInfoPtr_mask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.BinOpSig>.NativeClassPtr, "mask");
				ExpressionBinder.BinOpSig.NativeFieldInfoPtr_cbosSkip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.BinOpSig>.NativeClassPtr, "cbosSkip");
				ExpressionBinder.BinOpSig.NativeFieldInfoPtr_pfn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.BinOpSig>.NativeClassPtr, "pfn");
				ExpressionBinder.BinOpSig.NativeFieldInfoPtr_grfos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.BinOpSig>.NativeClassPtr, "grfos");
				ExpressionBinder.BinOpSig.NativeFieldInfoPtr_fnkind = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.BinOpSig>.NativeClassPtr, "fnkind");
				ExpressionBinder.BinOpSig.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.BinOpSig>.NativeClassPtr, 100663785);
				ExpressionBinder.BinOpSig.NativeMethodInfoPtr__ctor_Public_Void_PredefinedType_PredefinedType_BinOpMask_Int32_PfnBindBinOp_OpSigFlags_BinOpFuncKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.BinOpSig>.NativeClassPtr, 100663786);
				ExpressionBinder.BinOpSig.NativeMethodInfoPtr_ConvertOperandsBeforeBinding_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.BinOpSig>.NativeClassPtr, 100663787);
				ExpressionBinder.BinOpSig.NativeMethodInfoPtr_CanLift_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.BinOpSig>.NativeClassPtr, 100663788);
				ExpressionBinder.BinOpSig.NativeMethodInfoPtr_AutoLift_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.BinOpSig>.NativeClassPtr, 100663789);
			}

			// Token: 0x060002FF RID: 767 RVA: 0x000020F4 File Offset: 0x000002F4
			public BinOpSig(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000A4 RID: 164
			// (get) Token: 0x06000300 RID: 768 RVA: 0x00016818 File Offset: 0x00014A18
			// (set) Token: 0x06000301 RID: 769 RVA: 0x00016840 File Offset: 0x00014A40
			public unsafe PredefinedType pt1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.BinOpSig.NativeFieldInfoPtr_pt1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.BinOpSig.NativeFieldInfoPtr_pt1)) = value;
				}
			}

			// Token: 0x170000A5 RID: 165
			// (get) Token: 0x06000302 RID: 770 RVA: 0x00016864 File Offset: 0x00014A64
			// (set) Token: 0x06000303 RID: 771 RVA: 0x0001688C File Offset: 0x00014A8C
			public unsafe PredefinedType pt2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.BinOpSig.NativeFieldInfoPtr_pt2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.BinOpSig.NativeFieldInfoPtr_pt2)) = value;
				}
			}

			// Token: 0x170000A6 RID: 166
			// (get) Token: 0x06000304 RID: 772 RVA: 0x000168B0 File Offset: 0x00014AB0
			// (set) Token: 0x06000305 RID: 773 RVA: 0x000168D8 File Offset: 0x00014AD8
			public unsafe BinOpMask mask
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.BinOpSig.NativeFieldInfoPtr_mask);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.BinOpSig.NativeFieldInfoPtr_mask)) = value;
				}
			}

			// Token: 0x170000A7 RID: 167
			// (get) Token: 0x06000306 RID: 774 RVA: 0x000168FC File Offset: 0x00014AFC
			// (set) Token: 0x06000307 RID: 775 RVA: 0x00016924 File Offset: 0x00014B24
			public unsafe int cbosSkip
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.BinOpSig.NativeFieldInfoPtr_cbosSkip);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.BinOpSig.NativeFieldInfoPtr_cbosSkip)) = value;
				}
			}

			// Token: 0x170000A8 RID: 168
			// (get) Token: 0x06000308 RID: 776 RVA: 0x00016948 File Offset: 0x00014B48
			// (set) Token: 0x06000309 RID: 777 RVA: 0x0001697C File Offset: 0x00014B7C
			public unsafe ExpressionBinder.PfnBindBinOp pfn
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.BinOpSig.NativeFieldInfoPtr_pfn);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExpressionBinder.PfnBindBinOp>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.BinOpSig.NativeFieldInfoPtr_pfn), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000A9 RID: 169
			// (get) Token: 0x0600030A RID: 778 RVA: 0x000169A4 File Offset: 0x00014BA4
			// (set) Token: 0x0600030B RID: 779 RVA: 0x000169CC File Offset: 0x00014BCC
			public unsafe OpSigFlags grfos
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.BinOpSig.NativeFieldInfoPtr_grfos);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.BinOpSig.NativeFieldInfoPtr_grfos)) = value;
				}
			}

			// Token: 0x170000AA RID: 170
			// (get) Token: 0x0600030C RID: 780 RVA: 0x000169F0 File Offset: 0x00014BF0
			// (set) Token: 0x0600030D RID: 781 RVA: 0x00016A18 File Offset: 0x00014C18
			public unsafe BinOpFuncKind fnkind
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.BinOpSig.NativeFieldInfoPtr_fnkind);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.BinOpSig.NativeFieldInfoPtr_fnkind)) = value;
				}
			}

			// Token: 0x04000384 RID: 900
			private static readonly IntPtr NativeFieldInfoPtr_pt1;

			// Token: 0x04000385 RID: 901
			private static readonly IntPtr NativeFieldInfoPtr_pt2;

			// Token: 0x04000386 RID: 902
			private static readonly IntPtr NativeFieldInfoPtr_mask;

			// Token: 0x04000387 RID: 903
			private static readonly IntPtr NativeFieldInfoPtr_cbosSkip;

			// Token: 0x04000388 RID: 904
			private static readonly IntPtr NativeFieldInfoPtr_pfn;

			// Token: 0x04000389 RID: 905
			private static readonly IntPtr NativeFieldInfoPtr_grfos;

			// Token: 0x0400038A RID: 906
			private static readonly IntPtr NativeFieldInfoPtr_fnkind;

			// Token: 0x0400038B RID: 907
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

			// Token: 0x0400038C RID: 908
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_PredefinedType_PredefinedType_BinOpMask_Int32_PfnBindBinOp_OpSigFlags_BinOpFuncKind_0;

			// Token: 0x0400038D RID: 909
			private static readonly IntPtr NativeMethodInfoPtr_ConvertOperandsBeforeBinding_Public_Boolean_0;

			// Token: 0x0400038E RID: 910
			private static readonly IntPtr NativeMethodInfoPtr_CanLift_Public_Boolean_0;

			// Token: 0x0400038F RID: 911
			private static readonly IntPtr NativeMethodInfoPtr_AutoLift_Public_Boolean_0;
		}

		// Token: 0x02000038 RID: 56
		public sealed class BinOpFullSig : ExpressionBinder.BinOpSig
		{
			// Token: 0x0600030E RID: 782 RVA: 0x00016A3C File Offset: 0x00014C3C
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 964375, RefRangeEnd = 964380, XrefRangeStart = 964371, XrefRangeEnd = 964375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe BinOpFullSig(CType type1, CType type2, ExpressionBinder.PfnBindBinOp pfn, OpSigFlags grfos, LiftFlags grflt, BinOpFuncKind fnkind)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExpressionBinder.BinOpFullSig>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(type1);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type2);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pfn);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref grfos;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref grflt;
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fnkind;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.BinOpFullSig.NativeMethodInfoPtr__ctor_Public_Void_CType_CType_PfnBindBinOp_OpSigFlags_LiftFlags_BinOpFuncKind_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600030F RID: 783 RVA: 0x00016B08 File Offset: 0x00014D08
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 964393, RefRangeEnd = 964394, XrefRangeStart = 964380, XrefRangeEnd = 964393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe BinOpFullSig(ExpressionBinder fnc, ExpressionBinder.BinOpSig bos)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExpressionBinder.BinOpFullSig>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(fnc));
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bos);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.BinOpFullSig.NativeMethodInfoPtr__ctor_Public_Void_ExpressionBinder_BinOpSig_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000310 RID: 784 RVA: 0x00016B88 File Offset: 0x00014D88
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 964394, RefRangeEnd = 964398, XrefRangeStart = 964394, XrefRangeEnd = 964394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool FPreDef()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.BinOpFullSig.NativeMethodInfoPtr_FPreDef_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000311 RID: 785 RVA: 0x00016BD8 File Offset: 0x00014DD8
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 964398, RefRangeEnd = 964400, XrefRangeStart = 964398, XrefRangeEnd = 964398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool isLifted()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.BinOpFullSig.NativeMethodInfoPtr_isLifted_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000312 RID: 786 RVA: 0x00016C28 File Offset: 0x00014E28
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 960561, RefRangeEnd = 960563, XrefRangeStart = 960561, XrefRangeEnd = 960563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool ConvertFirst()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.BinOpFullSig.NativeMethodInfoPtr_ConvertFirst_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000313 RID: 787 RVA: 0x00016C78 File Offset: 0x00014E78
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 964400, RefRangeEnd = 964401, XrefRangeStart = 964400, XrefRangeEnd = 964400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool ConvertSecond()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.BinOpFullSig.NativeMethodInfoPtr_ConvertSecond_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000314 RID: 788 RVA: 0x00016CC8 File Offset: 0x00014EC8
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CType Type1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.BinOpFullSig.NativeMethodInfoPtr_Type1_Public_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CType>(intPtr3) : null;
			}

			// Token: 0x06000315 RID: 789 RVA: 0x00016D20 File Offset: 0x00014F20
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CType Type2()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.BinOpFullSig.NativeMethodInfoPtr_Type2_Public_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CType>(intPtr3) : null;
			}

			// Token: 0x06000316 RID: 790 RVA: 0x00016D78 File Offset: 0x00014F78
			// Note: this type is marked as 'beforefieldinit'.
			static BinOpFullSig()
			{
				Il2CppClassPointerStore<ExpressionBinder.BinOpFullSig>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, "BinOpFullSig");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExpressionBinder.BinOpFullSig>.NativeClassPtr);
				ExpressionBinder.BinOpFullSig.NativeFieldInfoPtr__grflt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.BinOpFullSig>.NativeClassPtr, "_grflt");
				ExpressionBinder.BinOpFullSig.NativeFieldInfoPtr__type1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.BinOpFullSig>.NativeClassPtr, "_type1");
				ExpressionBinder.BinOpFullSig.NativeFieldInfoPtr__type2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.BinOpFullSig>.NativeClassPtr, "_type2");
				ExpressionBinder.BinOpFullSig.NativeMethodInfoPtr__ctor_Public_Void_CType_CType_PfnBindBinOp_OpSigFlags_LiftFlags_BinOpFuncKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.BinOpFullSig>.NativeClassPtr, 100663790);
				ExpressionBinder.BinOpFullSig.NativeMethodInfoPtr__ctor_Public_Void_ExpressionBinder_BinOpSig_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.BinOpFullSig>.NativeClassPtr, 100663791);
				ExpressionBinder.BinOpFullSig.NativeMethodInfoPtr_FPreDef_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.BinOpFullSig>.NativeClassPtr, 100663792);
				ExpressionBinder.BinOpFullSig.NativeMethodInfoPtr_isLifted_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.BinOpFullSig>.NativeClassPtr, 100663793);
				ExpressionBinder.BinOpFullSig.NativeMethodInfoPtr_ConvertFirst_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.BinOpFullSig>.NativeClassPtr, 100663794);
				ExpressionBinder.BinOpFullSig.NativeMethodInfoPtr_ConvertSecond_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.BinOpFullSig>.NativeClassPtr, 100663795);
				ExpressionBinder.BinOpFullSig.NativeMethodInfoPtr_Type1_Public_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.BinOpFullSig>.NativeClassPtr, 100663796);
				ExpressionBinder.BinOpFullSig.NativeMethodInfoPtr_Type2_Public_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.BinOpFullSig>.NativeClassPtr, 100663797);
			}

			// Token: 0x06000317 RID: 791 RVA: 0x00016E7F File Offset: 0x0001507F
			public BinOpFullSig(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000AB RID: 171
			// (get) Token: 0x06000318 RID: 792 RVA: 0x00016E88 File Offset: 0x00015088
			// (set) Token: 0x06000319 RID: 793 RVA: 0x00016EB0 File Offset: 0x000150B0
			public unsafe LiftFlags _grflt
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.BinOpFullSig.NativeFieldInfoPtr__grflt);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.BinOpFullSig.NativeFieldInfoPtr__grflt)) = value;
				}
			}

			// Token: 0x170000AC RID: 172
			// (get) Token: 0x0600031A RID: 794 RVA: 0x00016ED4 File Offset: 0x000150D4
			// (set) Token: 0x0600031B RID: 795 RVA: 0x00016F08 File Offset: 0x00015108
			public unsafe CType _type1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.BinOpFullSig.NativeFieldInfoPtr__type1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.BinOpFullSig.NativeFieldInfoPtr__type1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000AD RID: 173
			// (get) Token: 0x0600031C RID: 796 RVA: 0x00016F30 File Offset: 0x00015130
			// (set) Token: 0x0600031D RID: 797 RVA: 0x00016F64 File Offset: 0x00015164
			public unsafe CType _type2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.BinOpFullSig.NativeFieldInfoPtr__type2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.BinOpFullSig.NativeFieldInfoPtr__type2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000390 RID: 912
			private static readonly IntPtr NativeFieldInfoPtr__grflt;

			// Token: 0x04000391 RID: 913
			private static readonly IntPtr NativeFieldInfoPtr__type1;

			// Token: 0x04000392 RID: 914
			private static readonly IntPtr NativeFieldInfoPtr__type2;

			// Token: 0x04000393 RID: 915
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CType_CType_PfnBindBinOp_OpSigFlags_LiftFlags_BinOpFuncKind_0;

			// Token: 0x04000394 RID: 916
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ExpressionBinder_BinOpSig_0;

			// Token: 0x04000395 RID: 917
			private static readonly IntPtr NativeMethodInfoPtr_FPreDef_Public_Boolean_0;

			// Token: 0x04000396 RID: 918
			private static readonly IntPtr NativeMethodInfoPtr_isLifted_Public_Boolean_0;

			// Token: 0x04000397 RID: 919
			private static readonly IntPtr NativeMethodInfoPtr_ConvertFirst_Public_Boolean_0;

			// Token: 0x04000398 RID: 920
			private static readonly IntPtr NativeMethodInfoPtr_ConvertSecond_Public_Boolean_0;

			// Token: 0x04000399 RID: 921
			private static readonly IntPtr NativeMethodInfoPtr_Type1_Public_CType_0;

			// Token: 0x0400039A RID: 922
			private static readonly IntPtr NativeMethodInfoPtr_Type2_Public_CType_0;
		}

		// Token: 0x02000039 RID: 57
		public sealed class ConversionFunc : MulticastDelegate
		{
			// Token: 0x0600031E RID: 798 RVA: 0x00016F8C File Offset: 0x0001518C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 964413, RefRangeEnd = 964414, XrefRangeStart = 964401, XrefRangeEnd = 964413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ConversionFunc(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExpressionBinder.ConversionFunc>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.ConversionFunc.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600031F RID: 799 RVA: 0x00017004 File Offset: 0x00015204
			[CallerCount(0)]
			public unsafe bool Invoke(Expr pSourceExpr, CType pSourceType, CType pDestinationType, bool needsExprDest, out Expr ppDestinationExpr, EnumPrivateSealedvaNOSTISCHFO7vSTUnique flags)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(pSourceExpr);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pSourceType);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pDestinationType);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref needsExprDest;
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.ConversionFunc.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Boolean_Expr_CType_CType_Boolean_byref_Expr_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				ppDestinationExpr = ((intPtr4 == 0) ? null : new Expr(intPtr4));
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}

			// Token: 0x06000320 RID: 800 RVA: 0x000170F0 File Offset: 0x000152F0
			// Note: this type is marked as 'beforefieldinit'.
			static ConversionFunc()
			{
				Il2CppClassPointerStore<ExpressionBinder.ConversionFunc>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, "ConversionFunc");
				ExpressionBinder.ConversionFunc.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.ConversionFunc>.NativeClassPtr, 100663798);
				ExpressionBinder.ConversionFunc.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Boolean_Expr_CType_CType_Boolean_byref_Expr_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.ConversionFunc>.NativeClassPtr, 100663799);
			}

			// Token: 0x06000321 RID: 801 RVA: 0x0001712E File Offset: 0x0001532E
			public ConversionFunc(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400039B RID: 923
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0400039C RID: 924
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Boolean_Expr_CType_CType_Boolean_byref_Expr_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0;
		}

		// Token: 0x0200003A RID: 58
		public sealed class ExplicitConversion : Object
		{
			// Token: 0x06000322 RID: 802 RVA: 0x00017138 File Offset: 0x00015338
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 964420, RefRangeEnd = 964424, XrefRangeStart = 964414, XrefRangeEnd = 964420, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ExplicitConversion(ExpressionBinder binder, Expr exprSrc, CType typeSrc, CType typeDest, bool needsExprDest, EnumPrivateSealedvaNOSTISCHFO7vSTUnique flags)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExpressionBinder.ExplicitConversion>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(binder));
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(exprSrc);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeSrc);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeDest);
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref needsExprDest;
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.ExplicitConversion.NativeMethodInfoPtr__ctor_Public_Void_ExpressionBinder_Expr_CType_CType_Boolean_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170000B5 RID: 181
			// (get) Token: 0x06000323 RID: 803 RVA: 0x00017210 File Offset: 0x00015410
			public unsafe Expr ExprDest
			{
				[CallerCount(12)]
				[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.ExplicitConversion.NativeMethodInfoPtr_get_ExprDest_Public_get_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
				}
			}

			// Token: 0x06000324 RID: 804 RVA: 0x00017268 File Offset: 0x00015468
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 964440, RefRangeEnd = 964444, XrefRangeStart = 964424, XrefRangeEnd = 964440, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool Bind()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.ExplicitConversion.NativeMethodInfoPtr_Bind_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000325 RID: 805 RVA: 0x000172B8 File Offset: 0x000154B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 964444, XrefRangeEnd = 964459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool bindExplicitConversionFromNub()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.ExplicitConversion.NativeMethodInfoPtr_bindExplicitConversionFromNub_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000326 RID: 806 RVA: 0x00017308 File Offset: 0x00015508
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 964475, RefRangeEnd = 964476, XrefRangeStart = 964459, XrefRangeEnd = 964475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool bindExplicitConversionFromArrayToIList()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.ExplicitConversion.NativeMethodInfoPtr_bindExplicitConversionFromArrayToIList_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000327 RID: 807 RVA: 0x00017358 File Offset: 0x00015558
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 964489, RefRangeEnd = 964490, XrefRangeStart = 964476, XrefRangeEnd = 964489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool bindExplicitConversionFromIListToArray(ArrayType arrayDest)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(arrayDest);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.ExplicitConversion.NativeMethodInfoPtr_bindExplicitConversionFromIListToArray_Private_Boolean_ArrayType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000328 RID: 808 RVA: 0x000173C0 File Offset: 0x000155C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 964490, XrefRangeEnd = 964495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool bindExplicitConversionFromArrayToArray(ArrayType arraySrc, ArrayType arrayDest)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(arraySrc);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arrayDest);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.ExplicitConversion.NativeMethodInfoPtr_bindExplicitConversionFromArrayToArray_Private_Boolean_ArrayType_ArrayType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000329 RID: 809 RVA: 0x00017440 File Offset: 0x00015640
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 964509, RefRangeEnd = 964510, XrefRangeStart = 964495, XrefRangeEnd = 964509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool bindExplicitConversionToArray(ArrayType arrayDest)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(arrayDest);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.ExplicitConversion.NativeMethodInfoPtr_bindExplicitConversionToArray_Private_Boolean_ArrayType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600032A RID: 810 RVA: 0x000174A8 File Offset: 0x000156A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 964510, XrefRangeEnd = 964513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool bindExplicitConversionToPointer()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.ExplicitConversion.NativeMethodInfoPtr_bindExplicitConversionToPointer_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600032B RID: 811 RVA: 0x000174F8 File Offset: 0x000156F8
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 964521, RefRangeEnd = 964522, XrefRangeStart = 964513, XrefRangeEnd = 964521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AggCastResult bindExplicitConversionFromEnumToAggregate(AggregateType aggTypeDest)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(aggTypeDest);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.ExplicitConversion.NativeMethodInfoPtr_bindExplicitConversionFromEnumToAggregate_Private_AggCastResult_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600032C RID: 812 RVA: 0x00017560 File Offset: 0x00015760
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 964522, XrefRangeEnd = 964534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AggCastResult bindExplicitConversionFromDecimalToEnum(AggregateType aggTypeDest)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(aggTypeDest);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.ExplicitConversion.NativeMethodInfoPtr_bindExplicitConversionFromDecimalToEnum_Private_AggCastResult_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600032D RID: 813 RVA: 0x000175C8 File Offset: 0x000157C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 964534, XrefRangeEnd = 964549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AggCastResult bindExplicitConversionFromEnumToDecimal(AggregateType aggTypeDest)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(aggTypeDest);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.ExplicitConversion.NativeMethodInfoPtr_bindExplicitConversionFromEnumToDecimal_Private_AggCastResult_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600032E RID: 814 RVA: 0x00017630 File Offset: 0x00015830
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 964559, RefRangeEnd = 964560, XrefRangeStart = 964549, XrefRangeEnd = 964559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AggCastResult bindExplicitConversionToEnum(AggregateType aggTypeDest)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(aggTypeDest);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.ExplicitConversion.NativeMethodInfoPtr_bindExplicitConversionToEnum_Private_AggCastResult_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600032F RID: 815 RVA: 0x00017698 File Offset: 0x00015898
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 964568, RefRangeEnd = 964569, XrefRangeStart = 964560, XrefRangeEnd = 964568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AggCastResult bindExplicitConversionBetweenSimpleTypes(AggregateType aggTypeDest)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(aggTypeDest);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.ExplicitConversion.NativeMethodInfoPtr_bindExplicitConversionBetweenSimpleTypes_Private_AggCastResult_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000330 RID: 816 RVA: 0x00017700 File Offset: 0x00015900
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 964580, RefRangeEnd = 964581, XrefRangeStart = 964569, XrefRangeEnd = 964580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AggCastResult bindExplicitConversionBetweenAggregates(AggregateType aggTypeDest)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(aggTypeDest);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.ExplicitConversion.NativeMethodInfoPtr_bindExplicitConversionBetweenAggregates_Private_AggCastResult_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000331 RID: 817 RVA: 0x00017768 File Offset: 0x00015968
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 964581, XrefRangeEnd = 964587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AggCastResult bindExplicitConversionFromPointerToInt(AggregateType aggTypeDest)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(aggTypeDest);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.ExplicitConversion.NativeMethodInfoPtr_bindExplicitConversionFromPointerToInt_Private_AggCastResult_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000332 RID: 818 RVA: 0x000177D0 File Offset: 0x000159D0
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 964598, RefRangeEnd = 964599, XrefRangeStart = 964587, XrefRangeEnd = 964598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AggCastResult bindExplicitConversionToAggregate(AggregateType aggTypeDest)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(aggTypeDest);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.ExplicitConversion.NativeMethodInfoPtr_bindExplicitConversionToAggregate_Private_AggCastResult_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000333 RID: 819 RVA: 0x00017838 File Offset: 0x00015A38
			// Note: this type is marked as 'beforefieldinit'.
			static ExplicitConversion()
			{
				Il2CppClassPointerStore<ExpressionBinder.ExplicitConversion>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, "ExplicitConversion");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExpressionBinder.ExplicitConversion>.NativeClassPtr);
				ExpressionBinder.ExplicitConversion.NativeFieldInfoPtr__binder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.ExplicitConversion>.NativeClassPtr, "_binder");
				ExpressionBinder.ExplicitConversion.NativeFieldInfoPtr__exprSrc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.ExplicitConversion>.NativeClassPtr, "_exprSrc");
				ExpressionBinder.ExplicitConversion.NativeFieldInfoPtr__typeSrc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.ExplicitConversion>.NativeClassPtr, "_typeSrc");
				ExpressionBinder.ExplicitConversion.NativeFieldInfoPtr__typeDest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.ExplicitConversion>.NativeClassPtr, "_typeDest");
				ExpressionBinder.ExplicitConversion.NativeFieldInfoPtr__exprDest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.ExplicitConversion>.NativeClassPtr, "_exprDest");
				ExpressionBinder.ExplicitConversion.NativeFieldInfoPtr__needsExprDest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.ExplicitConversion>.NativeClassPtr, "_needsExprDest");
				ExpressionBinder.ExplicitConversion.NativeFieldInfoPtr__flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.ExplicitConversion>.NativeClassPtr, "_flags");
				ExpressionBinder.ExplicitConversion.NativeMethodInfoPtr__ctor_Public_Void_ExpressionBinder_Expr_CType_CType_Boolean_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.ExplicitConversion>.NativeClassPtr, 100663800);
				ExpressionBinder.ExplicitConversion.NativeMethodInfoPtr_get_ExprDest_Public_get_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.ExplicitConversion>.NativeClassPtr, 100663801);
				ExpressionBinder.ExplicitConversion.NativeMethodInfoPtr_Bind_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.ExplicitConversion>.NativeClassPtr, 100663802);
				ExpressionBinder.ExplicitConversion.NativeMethodInfoPtr_bindExplicitConversionFromNub_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.ExplicitConversion>.NativeClassPtr, 100663803);
				ExpressionBinder.ExplicitConversion.NativeMethodInfoPtr_bindExplicitConversionFromArrayToIList_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.ExplicitConversion>.NativeClassPtr, 100663804);
				ExpressionBinder.ExplicitConversion.NativeMethodInfoPtr_bindExplicitConversionFromIListToArray_Private_Boolean_ArrayType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.ExplicitConversion>.NativeClassPtr, 100663805);
				ExpressionBinder.ExplicitConversion.NativeMethodInfoPtr_bindExplicitConversionFromArrayToArray_Private_Boolean_ArrayType_ArrayType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.ExplicitConversion>.NativeClassPtr, 100663806);
				ExpressionBinder.ExplicitConversion.NativeMethodInfoPtr_bindExplicitConversionToArray_Private_Boolean_ArrayType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.ExplicitConversion>.NativeClassPtr, 100663807);
				ExpressionBinder.ExplicitConversion.NativeMethodInfoPtr_bindExplicitConversionToPointer_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.ExplicitConversion>.NativeClassPtr, 100663808);
				ExpressionBinder.ExplicitConversion.NativeMethodInfoPtr_bindExplicitConversionFromEnumToAggregate_Private_AggCastResult_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.ExplicitConversion>.NativeClassPtr, 100663809);
				ExpressionBinder.ExplicitConversion.NativeMethodInfoPtr_bindExplicitConversionFromDecimalToEnum_Private_AggCastResult_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.ExplicitConversion>.NativeClassPtr, 100663810);
				ExpressionBinder.ExplicitConversion.NativeMethodInfoPtr_bindExplicitConversionFromEnumToDecimal_Private_AggCastResult_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.ExplicitConversion>.NativeClassPtr, 100663811);
				ExpressionBinder.ExplicitConversion.NativeMethodInfoPtr_bindExplicitConversionToEnum_Private_AggCastResult_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.ExplicitConversion>.NativeClassPtr, 100663812);
				ExpressionBinder.ExplicitConversion.NativeMethodInfoPtr_bindExplicitConversionBetweenSimpleTypes_Private_AggCastResult_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.ExplicitConversion>.NativeClassPtr, 100663813);
				ExpressionBinder.ExplicitConversion.NativeMethodInfoPtr_bindExplicitConversionBetweenAggregates_Private_AggCastResult_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.ExplicitConversion>.NativeClassPtr, 100663814);
				ExpressionBinder.ExplicitConversion.NativeMethodInfoPtr_bindExplicitConversionFromPointerToInt_Private_AggCastResult_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.ExplicitConversion>.NativeClassPtr, 100663815);
				ExpressionBinder.ExplicitConversion.NativeMethodInfoPtr_bindExplicitConversionToAggregate_Private_AggCastResult_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.ExplicitConversion>.NativeClassPtr, 100663816);
			}

			// Token: 0x06000334 RID: 820 RVA: 0x000020F4 File Offset: 0x000002F4
			public ExplicitConversion(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000AE RID: 174
			// (get) Token: 0x06000335 RID: 821 RVA: 0x00017A44 File Offset: 0x00015C44
			// (set) Token: 0x06000336 RID: 822 RVA: 0x00017A76 File Offset: 0x00015C76
			public ExpressionBinder _binder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.ExplicitConversion.NativeFieldInfoPtr__binder);
					return new ExpressionBinder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.ExplicitConversion.NativeFieldInfoPtr__binder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170000AF RID: 175
			// (get) Token: 0x06000337 RID: 823 RVA: 0x00017AAC File Offset: 0x00015CAC
			// (set) Token: 0x06000338 RID: 824 RVA: 0x00017AE0 File Offset: 0x00015CE0
			public unsafe Expr _exprSrc
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.ExplicitConversion.NativeFieldInfoPtr__exprSrc);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.ExplicitConversion.NativeFieldInfoPtr__exprSrc), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000B0 RID: 176
			// (get) Token: 0x06000339 RID: 825 RVA: 0x00017B08 File Offset: 0x00015D08
			// (set) Token: 0x0600033A RID: 826 RVA: 0x00017B3C File Offset: 0x00015D3C
			public unsafe CType _typeSrc
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.ExplicitConversion.NativeFieldInfoPtr__typeSrc);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.ExplicitConversion.NativeFieldInfoPtr__typeSrc), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000B1 RID: 177
			// (get) Token: 0x0600033B RID: 827 RVA: 0x00017B64 File Offset: 0x00015D64
			// (set) Token: 0x0600033C RID: 828 RVA: 0x00017B98 File Offset: 0x00015D98
			public unsafe CType _typeDest
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.ExplicitConversion.NativeFieldInfoPtr__typeDest);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.ExplicitConversion.NativeFieldInfoPtr__typeDest), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000B2 RID: 178
			// (get) Token: 0x0600033D RID: 829 RVA: 0x00017BC0 File Offset: 0x00015DC0
			// (set) Token: 0x0600033E RID: 830 RVA: 0x00017BF4 File Offset: 0x00015DF4
			public unsafe Expr _exprDest
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.ExplicitConversion.NativeFieldInfoPtr__exprDest);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.ExplicitConversion.NativeFieldInfoPtr__exprDest), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000B3 RID: 179
			// (get) Token: 0x0600033F RID: 831 RVA: 0x00017C1C File Offset: 0x00015E1C
			// (set) Token: 0x06000340 RID: 832 RVA: 0x00017C44 File Offset: 0x00015E44
			public unsafe bool _needsExprDest
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.ExplicitConversion.NativeFieldInfoPtr__needsExprDest);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.ExplicitConversion.NativeFieldInfoPtr__needsExprDest)) = value;
				}
			}

			// Token: 0x170000B4 RID: 180
			// (get) Token: 0x06000341 RID: 833 RVA: 0x00017C68 File Offset: 0x00015E68
			// (set) Token: 0x06000342 RID: 834 RVA: 0x00017C90 File Offset: 0x00015E90
			public unsafe EnumPrivateSealedvaNOSTISCHFO7vSTUnique _flags
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.ExplicitConversion.NativeFieldInfoPtr__flags);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.ExplicitConversion.NativeFieldInfoPtr__flags)) = value;
				}
			}

			// Token: 0x0400039D RID: 925
			private static readonly IntPtr NativeFieldInfoPtr__binder;

			// Token: 0x0400039E RID: 926
			private static readonly IntPtr NativeFieldInfoPtr__exprSrc;

			// Token: 0x0400039F RID: 927
			private static readonly IntPtr NativeFieldInfoPtr__typeSrc;

			// Token: 0x040003A0 RID: 928
			private static readonly IntPtr NativeFieldInfoPtr__typeDest;

			// Token: 0x040003A1 RID: 929
			private static readonly IntPtr NativeFieldInfoPtr__exprDest;

			// Token: 0x040003A2 RID: 930
			private static readonly IntPtr NativeFieldInfoPtr__needsExprDest;

			// Token: 0x040003A3 RID: 931
			private static readonly IntPtr NativeFieldInfoPtr__flags;

			// Token: 0x040003A4 RID: 932
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ExpressionBinder_Expr_CType_CType_Boolean_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0;

			// Token: 0x040003A5 RID: 933
			private static readonly IntPtr NativeMethodInfoPtr_get_ExprDest_Public_get_Expr_0;

			// Token: 0x040003A6 RID: 934
			private static readonly IntPtr NativeMethodInfoPtr_Bind_Public_Boolean_0;

			// Token: 0x040003A7 RID: 935
			private static readonly IntPtr NativeMethodInfoPtr_bindExplicitConversionFromNub_Private_Boolean_0;

			// Token: 0x040003A8 RID: 936
			private static readonly IntPtr NativeMethodInfoPtr_bindExplicitConversionFromArrayToIList_Private_Boolean_0;

			// Token: 0x040003A9 RID: 937
			private static readonly IntPtr NativeMethodInfoPtr_bindExplicitConversionFromIListToArray_Private_Boolean_ArrayType_0;

			// Token: 0x040003AA RID: 938
			private static readonly IntPtr NativeMethodInfoPtr_bindExplicitConversionFromArrayToArray_Private_Boolean_ArrayType_ArrayType_0;

			// Token: 0x040003AB RID: 939
			private static readonly IntPtr NativeMethodInfoPtr_bindExplicitConversionToArray_Private_Boolean_ArrayType_0;

			// Token: 0x040003AC RID: 940
			private static readonly IntPtr NativeMethodInfoPtr_bindExplicitConversionToPointer_Private_Boolean_0;

			// Token: 0x040003AD RID: 941
			private static readonly IntPtr NativeMethodInfoPtr_bindExplicitConversionFromEnumToAggregate_Private_AggCastResult_AggregateType_0;

			// Token: 0x040003AE RID: 942
			private static readonly IntPtr NativeMethodInfoPtr_bindExplicitConversionFromDecimalToEnum_Private_AggCastResult_AggregateType_0;

			// Token: 0x040003AF RID: 943
			private static readonly IntPtr NativeMethodInfoPtr_bindExplicitConversionFromEnumToDecimal_Private_AggCastResult_AggregateType_0;

			// Token: 0x040003B0 RID: 944
			private static readonly IntPtr NativeMethodInfoPtr_bindExplicitConversionToEnum_Private_AggCastResult_AggregateType_0;

			// Token: 0x040003B1 RID: 945
			private static readonly IntPtr NativeMethodInfoPtr_bindExplicitConversionBetweenSimpleTypes_Private_AggCastResult_AggregateType_0;

			// Token: 0x040003B2 RID: 946
			private static readonly IntPtr NativeMethodInfoPtr_bindExplicitConversionBetweenAggregates_Private_AggCastResult_AggregateType_0;

			// Token: 0x040003B3 RID: 947
			private static readonly IntPtr NativeMethodInfoPtr_bindExplicitConversionFromPointerToInt_Private_AggCastResult_AggregateType_0;

			// Token: 0x040003B4 RID: 948
			private static readonly IntPtr NativeMethodInfoPtr_bindExplicitConversionToAggregate_Private_AggCastResult_AggregateType_0;
		}

		// Token: 0x0200003B RID: 59
		public sealed class PfnBindBinOp : MulticastDelegate
		{
			// Token: 0x06000343 RID: 835 RVA: 0x00017CB4 File Offset: 0x00015EB4
			[CallerCount(23)]
			[CachedScanResults(RefRangeStart = 964605, RefRangeEnd = 964628, XrefRangeStart = 964599, XrefRangeEnd = 964605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PfnBindBinOp(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExpressionBinder.PfnBindBinOp>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.PfnBindBinOp.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000344 RID: 836 RVA: 0x00017D2C File Offset: 0x00015F2C
			[CallerCount(0)]
			public unsafe Expr Invoke(ExpressionBinder binder, ExpressionKind ek, EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique flags, Expr op1, Expr op2)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(binder));
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ek;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(op1);
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(op2);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.PfnBindBinOp.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Expr_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}

			// Token: 0x06000345 RID: 837 RVA: 0x00017DF4 File Offset: 0x00015FF4
			// Note: this type is marked as 'beforefieldinit'.
			static PfnBindBinOp()
			{
				Il2CppClassPointerStore<ExpressionBinder.PfnBindBinOp>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, "PfnBindBinOp");
				ExpressionBinder.PfnBindBinOp.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.PfnBindBinOp>.NativeClassPtr, 100663817);
				ExpressionBinder.PfnBindBinOp.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Expr_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.PfnBindBinOp>.NativeClassPtr, 100663818);
			}

			// Token: 0x06000346 RID: 838 RVA: 0x0001712E File Offset: 0x0001532E
			public PfnBindBinOp(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000347 RID: 839 RVA: 0x00017E32 File Offset: 0x00016032
			public static implicit operator ExpressionBinder.PfnBindBinOp(Func<ExpressionBinder, ExpressionKind, EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique, Expr, Expr, Expr> A_0)
			{
				return DelegateSupport.ConvertDelegate<ExpressionBinder.PfnBindBinOp>(A_0);
			}

			// Token: 0x06000348 RID: 840 RVA: 0x00017E3A File Offset: 0x0001603A
			public static ExpressionBinder.PfnBindBinOp operator +(ExpressionBinder.PfnBindBinOp A_0, ExpressionBinder.PfnBindBinOp A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<ExpressionBinder.PfnBindBinOp>();
			}

			// Token: 0x06000349 RID: 841 RVA: 0x00017E48 File Offset: 0x00016048
			public static ExpressionBinder.PfnBindBinOp operator -(ExpressionBinder.PfnBindBinOp A_0, ExpressionBinder.PfnBindBinOp A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<ExpressionBinder.PfnBindBinOp>();
				}
				return delegate2;
			}

			// Token: 0x040003B5 RID: 949
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040003B6 RID: 950
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Expr_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_0;
		}

		// Token: 0x0200003C RID: 60
		public sealed class PfnBindUnaOp : MulticastDelegate
		{
			// Token: 0x0600034A RID: 842 RVA: 0x00017E5C File Offset: 0x0001605C
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 964634, RefRangeEnd = 964642, XrefRangeStart = 964628, XrefRangeEnd = 964634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PfnBindUnaOp(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExpressionBinder.PfnBindUnaOp>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.PfnBindUnaOp.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600034B RID: 843 RVA: 0x00017ED4 File Offset: 0x000160D4
			[CallerCount(0)]
			public unsafe Expr Invoke(ExpressionBinder binder, ExpressionKind ek, EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique flags, Expr op)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(binder));
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ek;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(op);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.PfnBindUnaOp.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Expr_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}

			// Token: 0x0600034C RID: 844 RVA: 0x00017F84 File Offset: 0x00016184
			// Note: this type is marked as 'beforefieldinit'.
			static PfnBindUnaOp()
			{
				Il2CppClassPointerStore<ExpressionBinder.PfnBindUnaOp>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, "PfnBindUnaOp");
				ExpressionBinder.PfnBindUnaOp.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.PfnBindUnaOp>.NativeClassPtr, 100663819);
				ExpressionBinder.PfnBindUnaOp.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Expr_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.PfnBindUnaOp>.NativeClassPtr, 100663820);
			}

			// Token: 0x0600034D RID: 845 RVA: 0x0001712E File Offset: 0x0001532E
			public PfnBindUnaOp(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600034E RID: 846 RVA: 0x00017FC2 File Offset: 0x000161C2
			public static implicit operator ExpressionBinder.PfnBindUnaOp(Func<ExpressionBinder, ExpressionKind, EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique, Expr, Expr> A_0)
			{
				return DelegateSupport.ConvertDelegate<ExpressionBinder.PfnBindUnaOp>(A_0);
			}

			// Token: 0x0600034F RID: 847 RVA: 0x00017FCA File Offset: 0x000161CA
			public static ExpressionBinder.PfnBindUnaOp operator +(ExpressionBinder.PfnBindUnaOp A_0, ExpressionBinder.PfnBindUnaOp A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<ExpressionBinder.PfnBindUnaOp>();
			}

			// Token: 0x06000350 RID: 848 RVA: 0x00017FD8 File Offset: 0x000161D8
			public static ExpressionBinder.PfnBindUnaOp operator -(ExpressionBinder.PfnBindUnaOp A_0, ExpressionBinder.PfnBindUnaOp A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<ExpressionBinder.PfnBindUnaOp>();
				}
				return delegate2;
			}

			// Token: 0x040003B7 RID: 951
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040003B8 RID: 952
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Expr_ExpressionBinder_ExpressionKind_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_0;
		}

		// Token: 0x0200003D RID: 61
		public enum NamedArgumentsKind
		{
			// Token: 0x040003BA RID: 954
			None,
			// Token: 0x040003BB RID: 955
			Positioning,
			// Token: 0x040003BC RID: 956
			NonTrailing
		}

		// Token: 0x0200003E RID: 62
		public sealed class GroupToArgsBinder : Object
		{
			// Token: 0x06000351 RID: 849 RVA: 0x00017FEC File Offset: 0x000161EC
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 964710, RefRangeEnd = 964711, XrefRangeStart = 964642, XrefRangeEnd = 964710, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe GroupToArgsBinder(ExpressionBinder exprBinder, BindingFlag bindFlags, ExprMemberGroup grp, ArgInfos args, ArgInfos originalArgs, ExpressionBinder.NamedArgumentsKind namedArgumentsKind)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(exprBinder));
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bindFlags;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(grp);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(originalArgs);
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref namedArgumentsKind;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr__ctor_Public_Void_ExpressionBinder_BindingFlag_ExprMemberGroup_ArgInfos_ArgInfos_NamedArgumentsKind_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000352 RID: 850 RVA: 0x000180C4 File Offset: 0x000162C4
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 964713, RefRangeEnd = 964714, XrefRangeStart = 964711, XrefRangeEnd = 964713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Bind()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_Bind_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000353 RID: 851 RVA: 0x00018108 File Offset: 0x00016308
			[CallerCount(0)]
			public unsafe ExpressionBinder.GroupToArgsBinderResult GetResultsOfBind()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_GetResultsOfBind_Public_GroupToArgsBinderResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExpressionBinder.GroupToArgsBinderResult>(intPtr3) : null;
			}

			// Token: 0x06000354 RID: 852 RVA: 0x00018160 File Offset: 0x00016360
			[CallerCount(0)]
			public unsafe static CType GetTypeQualifier(ExprMemberGroup pGroup)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(pGroup);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_GetTypeQualifier_Private_Static_CType_ExprMemberGroup_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<CType>(intPtr3) : null;
				}
			}

			// Token: 0x06000355 RID: 853 RVA: 0x000181C0 File Offset: 0x000163C0
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 964805, RefRangeEnd = 964806, XrefRangeStart = 964714, XrefRangeEnd = 964805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void LookForCandidates()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_LookForCandidates_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000356 RID: 854 RVA: 0x00018204 File Offset: 0x00016404
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 964817, RefRangeEnd = 964819, XrefRangeStart = 964806, XrefRangeEnd = 964817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void CopyArgInfos(ArgInfos src, ArgInfos dst)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(src);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dst);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_CopyArgInfos_Private_Static_Void_ArgInfos_ArgInfos_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000357 RID: 855 RVA: 0x00018268 File Offset: 0x00016468
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 964825, RefRangeEnd = 964826, XrefRangeStart = 964819, XrefRangeEnd = 964825, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool GetResultOfBind()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_GetResultOfBind_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000358 RID: 856 RVA: 0x000182B8 File Offset: 0x000164B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 964826, XrefRangeEnd = 964831, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool ReOrderArgsForNamedArguments()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_ReOrderArgsForNamedArguments_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000359 RID: 857 RVA: 0x00018308 File Offset: 0x00016508
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 964880, RefRangeEnd = 964883, XrefRangeStart = 964831, XrefRangeEnd = 964880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool ReOrderArgsForNamedArguments(MethodOrPropertySymbol methprop, TypeArray pCurrentParameters, AggregateType pCurrentType, ExprMemberGroup pGroup, ArgInfos pArguments)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(methprop);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pCurrentParameters);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pCurrentType);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pGroup);
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pArguments);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_ReOrderArgsForNamedArguments_Internal_Static_Boolean_MethodOrPropertySymbol_TypeArray_AggregateType_ExprMemberGroup_ArgInfos_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600035A RID: 858 RVA: 0x000183C0 File Offset: 0x000165C0
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 964941, RefRangeEnd = 964943, XrefRangeStart = 964883, XrefRangeEnd = 964941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static Expr GenerateOptionalArgument(MethodOrPropertySymbol methprop, CType type, int index)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(methprop);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_GenerateOptionalArgument_Private_Static_Expr_MethodOrPropertySymbol_CType_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}

			// Token: 0x0600035B RID: 859 RVA: 0x0001844C File Offset: 0x0001664C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 964943, XrefRangeEnd = 964945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static MethodOrPropertySymbol FindMostDerivedMethod(MethodOrPropertySymbol pMethProp, Expr pObject)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(pMethProp);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pObject);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_FindMostDerivedMethod_Private_Static_MethodOrPropertySymbol_MethodOrPropertySymbol_Expr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodOrPropertySymbol>(intPtr3) : null;
			}

			// Token: 0x0600035C RID: 860 RVA: 0x000184C4 File Offset: 0x000166C4
			[CallerCount(13)]
			[CachedScanResults(RefRangeStart = 964954, RefRangeEnd = 964967, XrefRangeStart = 964945, XrefRangeEnd = 964954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static MethodOrPropertySymbol FindMostDerivedMethod(MethodOrPropertySymbol pMethProp, CType pType)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(pMethProp);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_FindMostDerivedMethod_Public_Static_MethodOrPropertySymbol_MethodOrPropertySymbol_CType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodOrPropertySymbol>(intPtr3) : null;
			}

			// Token: 0x0600035D RID: 861 RVA: 0x0001853C File Offset: 0x0001673C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 964967, XrefRangeEnd = 964969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool HasOptionalParameters()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_HasOptionalParameters_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600035E RID: 862 RVA: 0x0001858C File Offset: 0x0001678C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 965007, RefRangeEnd = 965008, XrefRangeStart = 964969, XrefRangeEnd = 965007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool AddArgumentsForOptionalParameters()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_AddArgumentsForOptionalParameters_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600035F RID: 863 RVA: 0x000185DC File Offset: 0x000167DC
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 965014, RefRangeEnd = 965015, XrefRangeStart = 965008, XrefRangeEnd = 965014, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static Expr FindArgumentWithName(ArgInfos pArguments, Name pName)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(pArguments);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_FindArgumentWithName_Private_Static_Expr_ArgInfos_Name_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}

			// Token: 0x06000360 RID: 864 RVA: 0x00018654 File Offset: 0x00016854
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 965044, RefRangeEnd = 965046, XrefRangeStart = 965015, XrefRangeEnd = 965044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool NamedArgumentNamesAppearInParameterList(MethodOrPropertySymbol methprop)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(methprop);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_NamedArgumentNamesAppearInParameterList_Private_Boolean_MethodOrPropertySymbol_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000361 RID: 865 RVA: 0x000186BC File Offset: 0x000168BC
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 965063, RefRangeEnd = 965064, XrefRangeStart = 965046, XrefRangeEnd = 965063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool GetNextSym(CMemberLookupResults.CMethodIterator iterator)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(iterator);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_GetNextSym_Private_Boolean_CMethodIterator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000362 RID: 866 RVA: 0x00018724 File Offset: 0x00016924
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 965064, XrefRangeEnd = 965073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool ConstructExpandedParameters()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_ConstructExpandedParameters_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000363 RID: 867 RVA: 0x00018774 File Offset: 0x00016974
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 965115, RefRangeEnd = 965116, XrefRangeStart = 965073, XrefRangeEnd = 965115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ExpressionBinder.GroupToArgsBinder.Result DetermineCurrentTypeArgs()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_DetermineCurrentTypeArgs_Private_Result_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000364 RID: 868 RVA: 0x000187C4 File Offset: 0x000169C4
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 965127, RefRangeEnd = 965128, XrefRangeStart = 965116, XrefRangeEnd = 965127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool ArgumentsAreConvertible()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_ArgumentsAreConvertible_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000365 RID: 869 RVA: 0x00018814 File Offset: 0x00016A14
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 965147, RefRangeEnd = 965148, XrefRangeStart = 965128, XrefRangeEnd = 965147, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void UpdateArguments()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_UpdateArguments_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000366 RID: 870 RVA: 0x00018858 File Offset: 0x00016A58
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 965155, RefRangeEnd = 965157, XrefRangeStart = 965148, XrefRangeEnd = 965155, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool DoesTypeArgumentsContainErrorSym(CType var)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(var);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_DoesTypeArgumentsContainErrorSym_Private_Static_Boolean_CType_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000367 RID: 871 RVA: 0x000188B0 File Offset: 0x00016AB0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 965157, XrefRangeEnd = 965163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void ReportErrorsOnSuccess()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_ReportErrorsOnSuccess_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000368 RID: 872 RVA: 0x000188F4 File Offset: 0x00016AF4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 965163, XrefRangeEnd = 965184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe RuntimeBinderException ReportErrorsOnFailure()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_ReportErrorsOnFailure_Private_RuntimeBinderException_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RuntimeBinderException>(intPtr3) : null;
			}

			// Token: 0x06000369 RID: 873 RVA: 0x0001894C File Offset: 0x00016B4C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 965184, XrefRangeEnd = 965202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe RuntimeBinderException ReportErrorsForBestMatching(bool bUseDelegateErrors)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref bUseDelegateErrors;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_ReportErrorsForBestMatching_Private_RuntimeBinderException_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<RuntimeBinderException>(intPtr3) : null;
				}
			}

			// Token: 0x0600036A RID: 874 RVA: 0x000189B4 File Offset: 0x00016BB4
			// Note: this type is marked as 'beforefieldinit'.
			static GroupToArgsBinder()
			{
				Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, "GroupToArgsBinder");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr);
				ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__pExprBinder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, "_pExprBinder");
				ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__fCandidatesUnsupported = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, "_fCandidatesUnsupported");
				ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__fBindFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, "_fBindFlags");
				ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__pGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, "_pGroup");
				ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__pArguments = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, "_pArguments");
				ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__pOriginalArguments = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, "_pOriginalArguments");
				ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__namedArgumentsKind = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, "_namedArgumentsKind");
				ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__pCurrentType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, "_pCurrentType");
				ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__pCurrentSym = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, "_pCurrentSym");
				ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__pCurrentTypeArgs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, "_pCurrentTypeArgs");
				ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__pCurrentParameters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, "_pCurrentParameters");
				ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__nArgBest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, "_nArgBest");
				ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__results = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, "_results");
				ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__methList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, "_methList");
				ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__mpwiParamTypeConstraints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, "_mpwiParamTypeConstraints");
				ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__mpwiBogus = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, "_mpwiBogus");
				ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__misnamed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, "_misnamed");
				ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__mpwiCantInferInstArg = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, "_mpwiCantInferInstArg");
				ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__mwtBadArity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, "_mwtBadArity");
				ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__pInvalidSpecifiedName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, "_pInvalidSpecifiedName");
				ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__pNameUsedInPositionalArgument = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, "_pNameUsedInPositionalArgument");
				ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__pDuplicateSpecifiedName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, "_pDuplicateSpecifiedName");
				ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__HiddenTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, "_HiddenTypes");
				ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__bArgumentsChangedForNamedOrOptionalArguments = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, "_bArgumentsChangedForNamedOrOptionalArguments");
				ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr__ctor_Public_Void_ExpressionBinder_BindingFlag_ExprMemberGroup_ArgInfos_ArgInfos_NamedArgumentsKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, 100663821);
				ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_Bind_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, 100663822);
				ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_GetResultsOfBind_Public_GroupToArgsBinderResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, 100663823);
				ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_GetTypeQualifier_Private_Static_CType_ExprMemberGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, 100663824);
				ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_LookForCandidates_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, 100663825);
				ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_CopyArgInfos_Private_Static_Void_ArgInfos_ArgInfos_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, 100663826);
				ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_GetResultOfBind_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, 100663827);
				ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_ReOrderArgsForNamedArguments_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, 100663828);
				ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_ReOrderArgsForNamedArguments_Internal_Static_Boolean_MethodOrPropertySymbol_TypeArray_AggregateType_ExprMemberGroup_ArgInfos_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, 100663829);
				ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_GenerateOptionalArgument_Private_Static_Expr_MethodOrPropertySymbol_CType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, 100663830);
				ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_FindMostDerivedMethod_Private_Static_MethodOrPropertySymbol_MethodOrPropertySymbol_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, 100663831);
				ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_FindMostDerivedMethod_Public_Static_MethodOrPropertySymbol_MethodOrPropertySymbol_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, 100663832);
				ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_HasOptionalParameters_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, 100663833);
				ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_AddArgumentsForOptionalParameters_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, 100663834);
				ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_FindArgumentWithName_Private_Static_Expr_ArgInfos_Name_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, 100663835);
				ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_NamedArgumentNamesAppearInParameterList_Private_Boolean_MethodOrPropertySymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, 100663836);
				ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_GetNextSym_Private_Boolean_CMethodIterator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, 100663837);
				ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_ConstructExpandedParameters_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, 100663838);
				ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_DetermineCurrentTypeArgs_Private_Result_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, 100663839);
				ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_ArgumentsAreConvertible_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, 100663840);
				ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_UpdateArguments_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, 100663841);
				ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_DoesTypeArgumentsContainErrorSym_Private_Static_Boolean_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, 100663842);
				ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_ReportErrorsOnSuccess_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, 100663843);
				ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_ReportErrorsOnFailure_Private_RuntimeBinderException_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, 100663844);
				ExpressionBinder.GroupToArgsBinder.NativeMethodInfoPtr_ReportErrorsForBestMatching_Private_RuntimeBinderException_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinder>.NativeClassPtr, 100663845);
			}

			// Token: 0x0600036B RID: 875 RVA: 0x000020F4 File Offset: 0x000002F4
			public GroupToArgsBinder(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000B6 RID: 182
			// (get) Token: 0x0600036C RID: 876 RVA: 0x00018DB4 File Offset: 0x00016FB4
			// (set) Token: 0x0600036D RID: 877 RVA: 0x00018DE6 File Offset: 0x00016FE6
			public ExpressionBinder _pExprBinder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__pExprBinder);
					return new ExpressionBinder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__pExprBinder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170000B7 RID: 183
			// (get) Token: 0x0600036E RID: 878 RVA: 0x00018E1C File Offset: 0x0001701C
			// (set) Token: 0x0600036F RID: 879 RVA: 0x00018E44 File Offset: 0x00017044
			public unsafe bool _fCandidatesUnsupported
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__fCandidatesUnsupported);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__fCandidatesUnsupported)) = value;
				}
			}

			// Token: 0x170000B8 RID: 184
			// (get) Token: 0x06000370 RID: 880 RVA: 0x00018E68 File Offset: 0x00017068
			// (set) Token: 0x06000371 RID: 881 RVA: 0x00018E90 File Offset: 0x00017090
			public unsafe BindingFlag _fBindFlags
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__fBindFlags);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__fBindFlags)) = value;
				}
			}

			// Token: 0x170000B9 RID: 185
			// (get) Token: 0x06000372 RID: 882 RVA: 0x00018EB4 File Offset: 0x000170B4
			// (set) Token: 0x06000373 RID: 883 RVA: 0x00018EE8 File Offset: 0x000170E8
			public unsafe ExprMemberGroup _pGroup
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__pGroup);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExprMemberGroup>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__pGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000BA RID: 186
			// (get) Token: 0x06000374 RID: 884 RVA: 0x00018F10 File Offset: 0x00017110
			// (set) Token: 0x06000375 RID: 885 RVA: 0x00018F44 File Offset: 0x00017144
			public unsafe ArgInfos _pArguments
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__pArguments);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArgInfos>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__pArguments), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000BB RID: 187
			// (get) Token: 0x06000376 RID: 886 RVA: 0x00018F6C File Offset: 0x0001716C
			// (set) Token: 0x06000377 RID: 887 RVA: 0x00018FA0 File Offset: 0x000171A0
			public unsafe ArgInfos _pOriginalArguments
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__pOriginalArguments);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArgInfos>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__pOriginalArguments), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000BC RID: 188
			// (get) Token: 0x06000378 RID: 888 RVA: 0x00018FC8 File Offset: 0x000171C8
			// (set) Token: 0x06000379 RID: 889 RVA: 0x00018FF0 File Offset: 0x000171F0
			public unsafe ExpressionBinder.NamedArgumentsKind _namedArgumentsKind
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__namedArgumentsKind);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__namedArgumentsKind)) = value;
				}
			}

			// Token: 0x170000BD RID: 189
			// (get) Token: 0x0600037A RID: 890 RVA: 0x00019014 File Offset: 0x00017214
			// (set) Token: 0x0600037B RID: 891 RVA: 0x00019048 File Offset: 0x00017248
			public unsafe AggregateType _pCurrentType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__pCurrentType);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AggregateType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__pCurrentType), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000BE RID: 190
			// (get) Token: 0x0600037C RID: 892 RVA: 0x00019070 File Offset: 0x00017270
			// (set) Token: 0x0600037D RID: 893 RVA: 0x000190A4 File Offset: 0x000172A4
			public unsafe MethodOrPropertySymbol _pCurrentSym
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__pCurrentSym);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodOrPropertySymbol>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__pCurrentSym), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000BF RID: 191
			// (get) Token: 0x0600037E RID: 894 RVA: 0x000190CC File Offset: 0x000172CC
			// (set) Token: 0x0600037F RID: 895 RVA: 0x00019100 File Offset: 0x00017300
			public unsafe TypeArray _pCurrentTypeArgs
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__pCurrentTypeArgs);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__pCurrentTypeArgs), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C0 RID: 192
			// (get) Token: 0x06000380 RID: 896 RVA: 0x00019128 File Offset: 0x00017328
			// (set) Token: 0x06000381 RID: 897 RVA: 0x0001915C File Offset: 0x0001735C
			public unsafe TypeArray _pCurrentParameters
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__pCurrentParameters);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__pCurrentParameters), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C1 RID: 193
			// (get) Token: 0x06000382 RID: 898 RVA: 0x00019184 File Offset: 0x00017384
			// (set) Token: 0x06000383 RID: 899 RVA: 0x000191AC File Offset: 0x000173AC
			public unsafe int _nArgBest
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__nArgBest);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__nArgBest)) = value;
				}
			}

			// Token: 0x170000C2 RID: 194
			// (get) Token: 0x06000384 RID: 900 RVA: 0x000191D0 File Offset: 0x000173D0
			// (set) Token: 0x06000385 RID: 901 RVA: 0x00019204 File Offset: 0x00017404
			public unsafe ExpressionBinder.GroupToArgsBinderResult _results
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__results);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExpressionBinder.GroupToArgsBinderResult>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__results), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C3 RID: 195
			// (get) Token: 0x06000386 RID: 902 RVA: 0x0001922C File Offset: 0x0001742C
			// (set) Token: 0x06000387 RID: 903 RVA: 0x00019260 File Offset: 0x00017460
			public unsafe List<CandidateFunctionMember> _methList
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__methList);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<CandidateFunctionMember>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__methList), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C4 RID: 196
			// (get) Token: 0x06000388 RID: 904 RVA: 0x00019288 File Offset: 0x00017488
			// (set) Token: 0x06000389 RID: 905 RVA: 0x000192BC File Offset: 0x000174BC
			public unsafe MethPropWithInst _mpwiParamTypeConstraints
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__mpwiParamTypeConstraints);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethPropWithInst>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__mpwiParamTypeConstraints), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C5 RID: 197
			// (get) Token: 0x0600038A RID: 906 RVA: 0x000192E4 File Offset: 0x000174E4
			// (set) Token: 0x0600038B RID: 907 RVA: 0x00019318 File Offset: 0x00017518
			public unsafe MethPropWithInst _mpwiBogus
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__mpwiBogus);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethPropWithInst>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__mpwiBogus), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C6 RID: 198
			// (get) Token: 0x0600038C RID: 908 RVA: 0x00019340 File Offset: 0x00017540
			// (set) Token: 0x0600038D RID: 909 RVA: 0x00019374 File Offset: 0x00017574
			public unsafe MethPropWithInst _misnamed
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__misnamed);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethPropWithInst>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__misnamed), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C7 RID: 199
			// (get) Token: 0x0600038E RID: 910 RVA: 0x0001939C File Offset: 0x0001759C
			// (set) Token: 0x0600038F RID: 911 RVA: 0x000193D0 File Offset: 0x000175D0
			public unsafe MethPropWithInst _mpwiCantInferInstArg
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__mpwiCantInferInstArg);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethPropWithInst>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__mpwiCantInferInstArg), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C8 RID: 200
			// (get) Token: 0x06000390 RID: 912 RVA: 0x000193F8 File Offset: 0x000175F8
			// (set) Token: 0x06000391 RID: 913 RVA: 0x0001942C File Offset: 0x0001762C
			public unsafe MethWithType _mwtBadArity
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__mwtBadArity);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethWithType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__mwtBadArity), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C9 RID: 201
			// (get) Token: 0x06000392 RID: 914 RVA: 0x00019454 File Offset: 0x00017654
			// (set) Token: 0x06000393 RID: 915 RVA: 0x00019488 File Offset: 0x00017688
			public unsafe Name _pInvalidSpecifiedName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__pInvalidSpecifiedName);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Name>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__pInvalidSpecifiedName), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000CA RID: 202
			// (get) Token: 0x06000394 RID: 916 RVA: 0x000194B0 File Offset: 0x000176B0
			// (set) Token: 0x06000395 RID: 917 RVA: 0x000194E4 File Offset: 0x000176E4
			public unsafe Name _pNameUsedInPositionalArgument
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__pNameUsedInPositionalArgument);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Name>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__pNameUsedInPositionalArgument), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000CB RID: 203
			// (get) Token: 0x06000396 RID: 918 RVA: 0x0001950C File Offset: 0x0001770C
			// (set) Token: 0x06000397 RID: 919 RVA: 0x00019540 File Offset: 0x00017740
			public unsafe Name _pDuplicateSpecifiedName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__pDuplicateSpecifiedName);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Name>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__pDuplicateSpecifiedName), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000CC RID: 204
			// (get) Token: 0x06000398 RID: 920 RVA: 0x00019568 File Offset: 0x00017768
			// (set) Token: 0x06000399 RID: 921 RVA: 0x0001959C File Offset: 0x0001779C
			public unsafe List<CType> _HiddenTypes
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__HiddenTypes);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<CType>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__HiddenTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000CD RID: 205
			// (get) Token: 0x0600039A RID: 922 RVA: 0x000195C4 File Offset: 0x000177C4
			// (set) Token: 0x0600039B RID: 923 RVA: 0x000195EC File Offset: 0x000177EC
			public unsafe bool _bArgumentsChangedForNamedOrOptionalArguments
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__bArgumentsChangedForNamedOrOptionalArguments);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinder.NativeFieldInfoPtr__bArgumentsChangedForNamedOrOptionalArguments)) = value;
				}
			}

			// Token: 0x040003BD RID: 957
			private static readonly IntPtr NativeFieldInfoPtr__pExprBinder;

			// Token: 0x040003BE RID: 958
			private static readonly IntPtr NativeFieldInfoPtr__fCandidatesUnsupported;

			// Token: 0x040003BF RID: 959
			private static readonly IntPtr NativeFieldInfoPtr__fBindFlags;

			// Token: 0x040003C0 RID: 960
			private static readonly IntPtr NativeFieldInfoPtr__pGroup;

			// Token: 0x040003C1 RID: 961
			private static readonly IntPtr NativeFieldInfoPtr__pArguments;

			// Token: 0x040003C2 RID: 962
			private static readonly IntPtr NativeFieldInfoPtr__pOriginalArguments;

			// Token: 0x040003C3 RID: 963
			private static readonly IntPtr NativeFieldInfoPtr__namedArgumentsKind;

			// Token: 0x040003C4 RID: 964
			private static readonly IntPtr NativeFieldInfoPtr__pCurrentType;

			// Token: 0x040003C5 RID: 965
			private static readonly IntPtr NativeFieldInfoPtr__pCurrentSym;

			// Token: 0x040003C6 RID: 966
			private static readonly IntPtr NativeFieldInfoPtr__pCurrentTypeArgs;

			// Token: 0x040003C7 RID: 967
			private static readonly IntPtr NativeFieldInfoPtr__pCurrentParameters;

			// Token: 0x040003C8 RID: 968
			private static readonly IntPtr NativeFieldInfoPtr__nArgBest;

			// Token: 0x040003C9 RID: 969
			private static readonly IntPtr NativeFieldInfoPtr__results;

			// Token: 0x040003CA RID: 970
			private static readonly IntPtr NativeFieldInfoPtr__methList;

			// Token: 0x040003CB RID: 971
			private static readonly IntPtr NativeFieldInfoPtr__mpwiParamTypeConstraints;

			// Token: 0x040003CC RID: 972
			private static readonly IntPtr NativeFieldInfoPtr__mpwiBogus;

			// Token: 0x040003CD RID: 973
			private static readonly IntPtr NativeFieldInfoPtr__misnamed;

			// Token: 0x040003CE RID: 974
			private static readonly IntPtr NativeFieldInfoPtr__mpwiCantInferInstArg;

			// Token: 0x040003CF RID: 975
			private static readonly IntPtr NativeFieldInfoPtr__mwtBadArity;

			// Token: 0x040003D0 RID: 976
			private static readonly IntPtr NativeFieldInfoPtr__pInvalidSpecifiedName;

			// Token: 0x040003D1 RID: 977
			private static readonly IntPtr NativeFieldInfoPtr__pNameUsedInPositionalArgument;

			// Token: 0x040003D2 RID: 978
			private static readonly IntPtr NativeFieldInfoPtr__pDuplicateSpecifiedName;

			// Token: 0x040003D3 RID: 979
			private static readonly IntPtr NativeFieldInfoPtr__HiddenTypes;

			// Token: 0x040003D4 RID: 980
			private static readonly IntPtr NativeFieldInfoPtr__bArgumentsChangedForNamedOrOptionalArguments;

			// Token: 0x040003D5 RID: 981
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ExpressionBinder_BindingFlag_ExprMemberGroup_ArgInfos_ArgInfos_NamedArgumentsKind_0;

			// Token: 0x040003D6 RID: 982
			private static readonly IntPtr NativeMethodInfoPtr_Bind_Public_Void_0;

			// Token: 0x040003D7 RID: 983
			private static readonly IntPtr NativeMethodInfoPtr_GetResultsOfBind_Public_GroupToArgsBinderResult_0;

			// Token: 0x040003D8 RID: 984
			private static readonly IntPtr NativeMethodInfoPtr_GetTypeQualifier_Private_Static_CType_ExprMemberGroup_0;

			// Token: 0x040003D9 RID: 985
			private static readonly IntPtr NativeMethodInfoPtr_LookForCandidates_Private_Void_0;

			// Token: 0x040003DA RID: 986
			private static readonly IntPtr NativeMethodInfoPtr_CopyArgInfos_Private_Static_Void_ArgInfos_ArgInfos_0;

			// Token: 0x040003DB RID: 987
			private static readonly IntPtr NativeMethodInfoPtr_GetResultOfBind_Private_Boolean_0;

			// Token: 0x040003DC RID: 988
			private static readonly IntPtr NativeMethodInfoPtr_ReOrderArgsForNamedArguments_Private_Boolean_0;

			// Token: 0x040003DD RID: 989
			private static readonly IntPtr NativeMethodInfoPtr_ReOrderArgsForNamedArguments_Internal_Static_Boolean_MethodOrPropertySymbol_TypeArray_AggregateType_ExprMemberGroup_ArgInfos_0;

			// Token: 0x040003DE RID: 990
			private static readonly IntPtr NativeMethodInfoPtr_GenerateOptionalArgument_Private_Static_Expr_MethodOrPropertySymbol_CType_Int32_0;

			// Token: 0x040003DF RID: 991
			private static readonly IntPtr NativeMethodInfoPtr_FindMostDerivedMethod_Private_Static_MethodOrPropertySymbol_MethodOrPropertySymbol_Expr_0;

			// Token: 0x040003E0 RID: 992
			private static readonly IntPtr NativeMethodInfoPtr_FindMostDerivedMethod_Public_Static_MethodOrPropertySymbol_MethodOrPropertySymbol_CType_0;

			// Token: 0x040003E1 RID: 993
			private static readonly IntPtr NativeMethodInfoPtr_HasOptionalParameters_Private_Boolean_0;

			// Token: 0x040003E2 RID: 994
			private static readonly IntPtr NativeMethodInfoPtr_AddArgumentsForOptionalParameters_Private_Boolean_0;

			// Token: 0x040003E3 RID: 995
			private static readonly IntPtr NativeMethodInfoPtr_FindArgumentWithName_Private_Static_Expr_ArgInfos_Name_0;

			// Token: 0x040003E4 RID: 996
			private static readonly IntPtr NativeMethodInfoPtr_NamedArgumentNamesAppearInParameterList_Private_Boolean_MethodOrPropertySymbol_0;

			// Token: 0x040003E5 RID: 997
			private static readonly IntPtr NativeMethodInfoPtr_GetNextSym_Private_Boolean_CMethodIterator_0;

			// Token: 0x040003E6 RID: 998
			private static readonly IntPtr NativeMethodInfoPtr_ConstructExpandedParameters_Private_Boolean_0;

			// Token: 0x040003E7 RID: 999
			private static readonly IntPtr NativeMethodInfoPtr_DetermineCurrentTypeArgs_Private_Result_0;

			// Token: 0x040003E8 RID: 1000
			private static readonly IntPtr NativeMethodInfoPtr_ArgumentsAreConvertible_Private_Boolean_0;

			// Token: 0x040003E9 RID: 1001
			private static readonly IntPtr NativeMethodInfoPtr_UpdateArguments_Private_Void_0;

			// Token: 0x040003EA RID: 1002
			private static readonly IntPtr NativeMethodInfoPtr_DoesTypeArgumentsContainErrorSym_Private_Static_Boolean_CType_0;

			// Token: 0x040003EB RID: 1003
			private static readonly IntPtr NativeMethodInfoPtr_ReportErrorsOnSuccess_Private_Void_0;

			// Token: 0x040003EC RID: 1004
			private static readonly IntPtr NativeMethodInfoPtr_ReportErrorsOnFailure_Private_RuntimeBinderException_0;

			// Token: 0x040003ED RID: 1005
			private static readonly IntPtr NativeMethodInfoPtr_ReportErrorsForBestMatching_Private_RuntimeBinderException_Boolean_0;

			// Token: 0x0200003F RID: 63
			public enum Result
			{
				// Token: 0x040003EF RID: 1007
				Success,
				// Token: 0x040003F0 RID: 1008
				Failure_SearchForExpanded,
				// Token: 0x040003F1 RID: 1009
				Failure_NoSearchForExpanded
			}
		}

		// Token: 0x02000040 RID: 64
		public sealed class GroupToArgsBinderResult : Object
		{
			// Token: 0x170000D2 RID: 210
			// (get) Token: 0x0600039C RID: 924 RVA: 0x00019610 File Offset: 0x00017810
			// (set) Token: 0x0600039D RID: 925 RVA: 0x00019668 File Offset: 0x00017868
			public unsafe MethPropWithInst BestResult
			{
				[CallerCount(55)]
				[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.GroupToArgsBinderResult.NativeMethodInfoPtr_get_BestResult_Public_get_MethPropWithInst_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethPropWithInst>(intPtr3) : null;
				}
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.GroupToArgsBinderResult.NativeMethodInfoPtr_set_BestResult_Public_set_Void_MethPropWithInst_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x170000D3 RID: 211
			// (set) Token: 0x0600039E RID: 926 RVA: 0x000196C4 File Offset: 0x000178C4
			public unsafe MethPropWithInst AmbiguousResult
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.GroupToArgsBinderResult.NativeMethodInfoPtr_set_AmbiguousResult_Public_set_Void_MethPropWithInst_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x170000D4 RID: 212
			// (get) Token: 0x0600039F RID: 927 RVA: 0x00019720 File Offset: 0x00017920
			public unsafe MethPropWithInst InaccessibleResult
			{
				[CallerCount(8)]
				[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.GroupToArgsBinderResult.NativeMethodInfoPtr_get_InaccessibleResult_Public_get_MethPropWithInst_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethPropWithInst>(intPtr3) : null;
				}
			}

			// Token: 0x170000D5 RID: 213
			// (get) Token: 0x060003A0 RID: 928 RVA: 0x00019778 File Offset: 0x00017978
			public unsafe MethPropWithInst UninferableResult
			{
				[CallerCount(3)]
				[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.GroupToArgsBinderResult.NativeMethodInfoPtr_get_UninferableResult_Public_get_MethPropWithInst_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethPropWithInst>(intPtr3) : null;
				}
			}

			// Token: 0x060003A1 RID: 929 RVA: 0x000197D0 File Offset: 0x000179D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 965202, XrefRangeEnd = 965221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe GroupToArgsBinderResult()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinderResult>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.GroupToArgsBinderResult.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003A2 RID: 930 RVA: 0x0001981C File Offset: 0x00017A1C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 965221, XrefRangeEnd = 965224, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static int NumberOfErrorTypes(TypeArray pTypeArgs)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(pTypeArgs);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.GroupToArgsBinderResult.NativeMethodInfoPtr_NumberOfErrorTypes_Private_Static_Int32_TypeArray_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060003A3 RID: 931 RVA: 0x00019874 File Offset: 0x00017A74
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 965244, RefRangeEnd = 965245, XrefRangeStart = 965224, XrefRangeEnd = 965244, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool IsBetterThanCurrent(TypeArray pTypeArgs1, TypeArray pTypeArgs2)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(pTypeArgs1);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pTypeArgs2);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.GroupToArgsBinderResult.NativeMethodInfoPtr_IsBetterThanCurrent_Private_Static_Boolean_TypeArray_TypeArray_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060003A4 RID: 932 RVA: 0x000198E4 File Offset: 0x00017AE4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 965245, XrefRangeEnd = 965246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool IsBetterUninferableResult(TypeArray pTypeArguments)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(pTypeArguments);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.GroupToArgsBinderResult.NativeMethodInfoPtr_IsBetterUninferableResult_Public_Boolean_TypeArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060003A5 RID: 933 RVA: 0x0001994C File Offset: 0x00017B4C
			// Note: this type is marked as 'beforefieldinit'.
			static GroupToArgsBinderResult()
			{
				Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinderResult>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, "GroupToArgsBinderResult");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinderResult>.NativeClassPtr);
				ExpressionBinder.GroupToArgsBinderResult.NativeFieldInfoPtr_field_Private_MethPropWithInst_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinderResult>.NativeClassPtr, "<BestResult>k__BackingField");
				ExpressionBinder.GroupToArgsBinderResult.NativeFieldInfoPtr_field_Private_MethPropWithInst_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinderResult>.NativeClassPtr, "<AmbiguousResult>k__BackingField");
				ExpressionBinder.GroupToArgsBinderResult.NativeFieldInfoPtr_field_Private_MethPropWithInst_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinderResult>.NativeClassPtr, "<InaccessibleResult>k__BackingField");
				ExpressionBinder.GroupToArgsBinderResult.NativeFieldInfoPtr_field_Private_MethPropWithInst_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinderResult>.NativeClassPtr, "<UninferableResult>k__BackingField");
				ExpressionBinder.GroupToArgsBinderResult.NativeMethodInfoPtr_get_BestResult_Public_get_MethPropWithInst_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinderResult>.NativeClassPtr, 100663846);
				ExpressionBinder.GroupToArgsBinderResult.NativeMethodInfoPtr_set_BestResult_Public_set_Void_MethPropWithInst_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinderResult>.NativeClassPtr, 100663847);
				ExpressionBinder.GroupToArgsBinderResult.NativeMethodInfoPtr_set_AmbiguousResult_Public_set_Void_MethPropWithInst_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinderResult>.NativeClassPtr, 100663848);
				ExpressionBinder.GroupToArgsBinderResult.NativeMethodInfoPtr_get_InaccessibleResult_Public_get_MethPropWithInst_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinderResult>.NativeClassPtr, 100663849);
				ExpressionBinder.GroupToArgsBinderResult.NativeMethodInfoPtr_get_UninferableResult_Public_get_MethPropWithInst_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinderResult>.NativeClassPtr, 100663850);
				ExpressionBinder.GroupToArgsBinderResult.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinderResult>.NativeClassPtr, 100663851);
				ExpressionBinder.GroupToArgsBinderResult.NativeMethodInfoPtr_NumberOfErrorTypes_Private_Static_Int32_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinderResult>.NativeClassPtr, 100663852);
				ExpressionBinder.GroupToArgsBinderResult.NativeMethodInfoPtr_IsBetterThanCurrent_Private_Static_Boolean_TypeArray_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinderResult>.NativeClassPtr, 100663853);
				ExpressionBinder.GroupToArgsBinderResult.NativeMethodInfoPtr_IsBetterUninferableResult_Public_Boolean_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.GroupToArgsBinderResult>.NativeClassPtr, 100663854);
			}

			// Token: 0x060003A6 RID: 934 RVA: 0x000020F4 File Offset: 0x000002F4
			public GroupToArgsBinderResult(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000CE RID: 206
			// (get) Token: 0x060003A7 RID: 935 RVA: 0x00019A7C File Offset: 0x00017C7C
			// (set) Token: 0x060003A8 RID: 936 RVA: 0x00019AB0 File Offset: 0x00017CB0
			public unsafe MethPropWithInst field_Private_MethPropWithInst_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinderResult.NativeFieldInfoPtr_field_Private_MethPropWithInst_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethPropWithInst>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinderResult.NativeFieldInfoPtr_field_Private_MethPropWithInst_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000CF RID: 207
			// (get) Token: 0x060003A9 RID: 937 RVA: 0x00019AD8 File Offset: 0x00017CD8
			// (set) Token: 0x060003AA RID: 938 RVA: 0x00019B0C File Offset: 0x00017D0C
			public unsafe MethPropWithInst field_Private_MethPropWithInst_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinderResult.NativeFieldInfoPtr_field_Private_MethPropWithInst_1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethPropWithInst>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinderResult.NativeFieldInfoPtr_field_Private_MethPropWithInst_1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000D0 RID: 208
			// (get) Token: 0x060003AB RID: 939 RVA: 0x00019B34 File Offset: 0x00017D34
			// (set) Token: 0x060003AC RID: 940 RVA: 0x00019B68 File Offset: 0x00017D68
			public unsafe MethPropWithInst field_Private_MethPropWithInst_2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinderResult.NativeFieldInfoPtr_field_Private_MethPropWithInst_2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethPropWithInst>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinderResult.NativeFieldInfoPtr_field_Private_MethPropWithInst_2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000D1 RID: 209
			// (get) Token: 0x060003AD RID: 941 RVA: 0x00019B90 File Offset: 0x00017D90
			// (set) Token: 0x060003AE RID: 942 RVA: 0x00019BC4 File Offset: 0x00017DC4
			public unsafe MethPropWithInst field_Private_MethPropWithInst_3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinderResult.NativeFieldInfoPtr_field_Private_MethPropWithInst_3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethPropWithInst>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.GroupToArgsBinderResult.NativeFieldInfoPtr_field_Private_MethPropWithInst_3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040003F2 RID: 1010
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_MethPropWithInst_0;

			// Token: 0x040003F3 RID: 1011
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_MethPropWithInst_1;

			// Token: 0x040003F4 RID: 1012
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_MethPropWithInst_2;

			// Token: 0x040003F5 RID: 1013
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_MethPropWithInst_3;

			// Token: 0x040003F6 RID: 1014
			private static readonly IntPtr NativeMethodInfoPtr_get_BestResult_Public_get_MethPropWithInst_0;

			// Token: 0x040003F7 RID: 1015
			private static readonly IntPtr NativeMethodInfoPtr_set_BestResult_Public_set_Void_MethPropWithInst_0;

			// Token: 0x040003F8 RID: 1016
			private static readonly IntPtr NativeMethodInfoPtr_set_AmbiguousResult_Public_set_Void_MethPropWithInst_0;

			// Token: 0x040003F9 RID: 1017
			private static readonly IntPtr NativeMethodInfoPtr_get_InaccessibleResult_Public_get_MethPropWithInst_0;

			// Token: 0x040003FA RID: 1018
			private static readonly IntPtr NativeMethodInfoPtr_get_UninferableResult_Public_get_MethPropWithInst_0;

			// Token: 0x040003FB RID: 1019
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040003FC RID: 1020
			private static readonly IntPtr NativeMethodInfoPtr_NumberOfErrorTypes_Private_Static_Int32_TypeArray_0;

			// Token: 0x040003FD RID: 1021
			private static readonly IntPtr NativeMethodInfoPtr_IsBetterThanCurrent_Private_Static_Boolean_TypeArray_TypeArray_0;

			// Token: 0x040003FE RID: 1022
			private static readonly IntPtr NativeMethodInfoPtr_IsBetterUninferableResult_Public_Boolean_TypeArray_0;
		}

		// Token: 0x02000041 RID: 65
		public sealed class ImplicitConversion : Object
		{
			// Token: 0x060003AF RID: 943 RVA: 0x00019BEC File Offset: 0x00017DEC
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 965252, RefRangeEnd = 965255, XrefRangeStart = 965246, XrefRangeEnd = 965252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ImplicitConversion(ExpressionBinder binder, Expr exprSrc, CType typeSrc, CType typeDest, bool needsExprDest, EnumPrivateSealedvaNOSTISCHFO7vSTUnique flags)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExpressionBinder.ImplicitConversion>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(binder));
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(exprSrc);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeSrc);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeDest);
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref needsExprDest;
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.ImplicitConversion.NativeMethodInfoPtr__ctor_Public_Void_ExpressionBinder_Expr_CType_CType_Boolean_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170000DD RID: 221
			// (get) Token: 0x060003B0 RID: 944 RVA: 0x00019CC4 File Offset: 0x00017EC4
			public unsafe Expr ExprDest
			{
				[CallerCount(55)]
				[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.ImplicitConversion.NativeMethodInfoPtr_get_ExprDest_Public_get_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
				}
			}

			// Token: 0x060003B1 RID: 945 RVA: 0x00019D1C File Offset: 0x00017F1C
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 965320, RefRangeEnd = 965323, XrefRangeStart = 965255, XrefRangeEnd = 965320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool Bind()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.ImplicitConversion.NativeMethodInfoPtr_Bind_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060003B2 RID: 946 RVA: 0x00019D6C File Offset: 0x00017F6C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 965352, RefRangeEnd = 965353, XrefRangeStart = 965323, XrefRangeEnd = 965352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool BindNubConversion(NullableType nubDst)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(nubDst);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.ImplicitConversion.NativeMethodInfoPtr_BindNubConversion_Private_Boolean_NullableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060003B3 RID: 947 RVA: 0x00019DD4 File Offset: 0x00017FD4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 965353, XrefRangeEnd = 965354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool bindImplicitConversionFromNull()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.ImplicitConversion.NativeMethodInfoPtr_bindImplicitConversionFromNull_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060003B4 RID: 948 RVA: 0x00019E24 File Offset: 0x00018024
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 965354, XrefRangeEnd = 965365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool bindImplicitConversionFromNullable(NullableType nubSrc)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(nubSrc);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.ImplicitConversion.NativeMethodInfoPtr_bindImplicitConversionFromNullable_Private_Boolean_NullableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060003B5 RID: 949 RVA: 0x00019E8C File Offset: 0x0001808C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 965384, RefRangeEnd = 965385, XrefRangeStart = 965365, XrefRangeEnd = 965384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool bindImplicitConversionFromArray()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.ImplicitConversion.NativeMethodInfoPtr_bindImplicitConversionFromArray_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060003B6 RID: 950 RVA: 0x00019EDC File Offset: 0x000180DC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 965385, XrefRangeEnd = 965395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool bindImplicitConversionFromPointer()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.ImplicitConversion.NativeMethodInfoPtr_bindImplicitConversionFromPointer_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060003B7 RID: 951 RVA: 0x00019F2C File Offset: 0x0001812C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 965398, RefRangeEnd = 965399, XrefRangeStart = 965395, XrefRangeEnd = 965398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool bindImplicitConversionFromAgg(AggregateType aggTypeSrc)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(aggTypeSrc);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.ImplicitConversion.NativeMethodInfoPtr_bindImplicitConversionFromAgg_Private_Boolean_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060003B8 RID: 952 RVA: 0x00019F94 File Offset: 0x00018194
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 965399, XrefRangeEnd = 965408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool bindImplicitConversionToBase(AggregateType pSource)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(pSource);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.ImplicitConversion.NativeMethodInfoPtr_bindImplicitConversionToBase_Private_Boolean_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060003B9 RID: 953 RVA: 0x00019FFC File Offset: 0x000181FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 965408, XrefRangeEnd = 965415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool bindImplicitConversionFromEnum(AggregateType aggTypeSrc)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(aggTypeSrc);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.ImplicitConversion.NativeMethodInfoPtr_bindImplicitConversionFromEnum_Private_Boolean_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060003BA RID: 954 RVA: 0x0001A064 File Offset: 0x00018264
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 965415, XrefRangeEnd = 965424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool bindImplicitConversionToEnum(AggregateType aggTypeSrc)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(aggTypeSrc);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.ImplicitConversion.NativeMethodInfoPtr_bindImplicitConversionToEnum_Private_Boolean_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060003BB RID: 955 RVA: 0x0001A0CC File Offset: 0x000182CC
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 965434, RefRangeEnd = 965435, XrefRangeStart = 965424, XrefRangeEnd = 965434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool bindImplicitConversionBetweenSimpleTypes(AggregateType aggTypeSrc)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(aggTypeSrc);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.ImplicitConversion.NativeMethodInfoPtr_bindImplicitConversionBetweenSimpleTypes_Private_Boolean_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060003BC RID: 956 RVA: 0x0001A134 File Offset: 0x00018334
			// Note: this type is marked as 'beforefieldinit'.
			static ImplicitConversion()
			{
				Il2CppClassPointerStore<ExpressionBinder.ImplicitConversion>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, "ImplicitConversion");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExpressionBinder.ImplicitConversion>.NativeClassPtr);
				ExpressionBinder.ImplicitConversion.NativeFieldInfoPtr__exprDest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.ImplicitConversion>.NativeClassPtr, "_exprDest");
				ExpressionBinder.ImplicitConversion.NativeFieldInfoPtr__binder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.ImplicitConversion>.NativeClassPtr, "_binder");
				ExpressionBinder.ImplicitConversion.NativeFieldInfoPtr__exprSrc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.ImplicitConversion>.NativeClassPtr, "_exprSrc");
				ExpressionBinder.ImplicitConversion.NativeFieldInfoPtr__typeSrc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.ImplicitConversion>.NativeClassPtr, "_typeSrc");
				ExpressionBinder.ImplicitConversion.NativeFieldInfoPtr__typeDest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.ImplicitConversion>.NativeClassPtr, "_typeDest");
				ExpressionBinder.ImplicitConversion.NativeFieldInfoPtr__needsExprDest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.ImplicitConversion>.NativeClassPtr, "_needsExprDest");
				ExpressionBinder.ImplicitConversion.NativeFieldInfoPtr__flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.ImplicitConversion>.NativeClassPtr, "_flags");
				ExpressionBinder.ImplicitConversion.NativeMethodInfoPtr__ctor_Public_Void_ExpressionBinder_Expr_CType_CType_Boolean_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.ImplicitConversion>.NativeClassPtr, 100663855);
				ExpressionBinder.ImplicitConversion.NativeMethodInfoPtr_get_ExprDest_Public_get_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.ImplicitConversion>.NativeClassPtr, 100663856);
				ExpressionBinder.ImplicitConversion.NativeMethodInfoPtr_Bind_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.ImplicitConversion>.NativeClassPtr, 100663857);
				ExpressionBinder.ImplicitConversion.NativeMethodInfoPtr_BindNubConversion_Private_Boolean_NullableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.ImplicitConversion>.NativeClassPtr, 100663858);
				ExpressionBinder.ImplicitConversion.NativeMethodInfoPtr_bindImplicitConversionFromNull_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.ImplicitConversion>.NativeClassPtr, 100663859);
				ExpressionBinder.ImplicitConversion.NativeMethodInfoPtr_bindImplicitConversionFromNullable_Private_Boolean_NullableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.ImplicitConversion>.NativeClassPtr, 100663860);
				ExpressionBinder.ImplicitConversion.NativeMethodInfoPtr_bindImplicitConversionFromArray_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.ImplicitConversion>.NativeClassPtr, 100663861);
				ExpressionBinder.ImplicitConversion.NativeMethodInfoPtr_bindImplicitConversionFromPointer_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.ImplicitConversion>.NativeClassPtr, 100663862);
				ExpressionBinder.ImplicitConversion.NativeMethodInfoPtr_bindImplicitConversionFromAgg_Private_Boolean_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.ImplicitConversion>.NativeClassPtr, 100663863);
				ExpressionBinder.ImplicitConversion.NativeMethodInfoPtr_bindImplicitConversionToBase_Private_Boolean_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.ImplicitConversion>.NativeClassPtr, 100663864);
				ExpressionBinder.ImplicitConversion.NativeMethodInfoPtr_bindImplicitConversionFromEnum_Private_Boolean_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.ImplicitConversion>.NativeClassPtr, 100663865);
				ExpressionBinder.ImplicitConversion.NativeMethodInfoPtr_bindImplicitConversionToEnum_Private_Boolean_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.ImplicitConversion>.NativeClassPtr, 100663866);
				ExpressionBinder.ImplicitConversion.NativeMethodInfoPtr_bindImplicitConversionBetweenSimpleTypes_Private_Boolean_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.ImplicitConversion>.NativeClassPtr, 100663867);
			}

			// Token: 0x060003BD RID: 957 RVA: 0x000020F4 File Offset: 0x000002F4
			public ImplicitConversion(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000D6 RID: 214
			// (get) Token: 0x060003BE RID: 958 RVA: 0x0001A2F0 File Offset: 0x000184F0
			// (set) Token: 0x060003BF RID: 959 RVA: 0x0001A324 File Offset: 0x00018524
			public unsafe Expr _exprDest
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.ImplicitConversion.NativeFieldInfoPtr__exprDest);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.ImplicitConversion.NativeFieldInfoPtr__exprDest), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000D7 RID: 215
			// (get) Token: 0x060003C0 RID: 960 RVA: 0x0001A34C File Offset: 0x0001854C
			// (set) Token: 0x060003C1 RID: 961 RVA: 0x0001A37E File Offset: 0x0001857E
			public ExpressionBinder _binder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.ImplicitConversion.NativeFieldInfoPtr__binder);
					return new ExpressionBinder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.ImplicitConversion.NativeFieldInfoPtr__binder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170000D8 RID: 216
			// (get) Token: 0x060003C2 RID: 962 RVA: 0x0001A3B4 File Offset: 0x000185B4
			// (set) Token: 0x060003C3 RID: 963 RVA: 0x0001A3E8 File Offset: 0x000185E8
			public unsafe Expr _exprSrc
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.ImplicitConversion.NativeFieldInfoPtr__exprSrc);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.ImplicitConversion.NativeFieldInfoPtr__exprSrc), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000D9 RID: 217
			// (get) Token: 0x060003C4 RID: 964 RVA: 0x0001A410 File Offset: 0x00018610
			// (set) Token: 0x060003C5 RID: 965 RVA: 0x0001A444 File Offset: 0x00018644
			public unsafe CType _typeSrc
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.ImplicitConversion.NativeFieldInfoPtr__typeSrc);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.ImplicitConversion.NativeFieldInfoPtr__typeSrc), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000DA RID: 218
			// (get) Token: 0x060003C6 RID: 966 RVA: 0x0001A46C File Offset: 0x0001866C
			// (set) Token: 0x060003C7 RID: 967 RVA: 0x0001A4A0 File Offset: 0x000186A0
			public unsafe CType _typeDest
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.ImplicitConversion.NativeFieldInfoPtr__typeDest);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.ImplicitConversion.NativeFieldInfoPtr__typeDest), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000DB RID: 219
			// (get) Token: 0x060003C8 RID: 968 RVA: 0x0001A4C8 File Offset: 0x000186C8
			// (set) Token: 0x060003C9 RID: 969 RVA: 0x0001A4F0 File Offset: 0x000186F0
			public unsafe bool _needsExprDest
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.ImplicitConversion.NativeFieldInfoPtr__needsExprDest);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.ImplicitConversion.NativeFieldInfoPtr__needsExprDest)) = value;
				}
			}

			// Token: 0x170000DC RID: 220
			// (get) Token: 0x060003CA RID: 970 RVA: 0x0001A514 File Offset: 0x00018714
			// (set) Token: 0x060003CB RID: 971 RVA: 0x0001A53C File Offset: 0x0001873C
			public unsafe EnumPrivateSealedvaNOSTISCHFO7vSTUnique _flags
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.ImplicitConversion.NativeFieldInfoPtr__flags);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.ImplicitConversion.NativeFieldInfoPtr__flags)) = value;
				}
			}

			// Token: 0x040003FF RID: 1023
			private static readonly IntPtr NativeFieldInfoPtr__exprDest;

			// Token: 0x04000400 RID: 1024
			private static readonly IntPtr NativeFieldInfoPtr__binder;

			// Token: 0x04000401 RID: 1025
			private static readonly IntPtr NativeFieldInfoPtr__exprSrc;

			// Token: 0x04000402 RID: 1026
			private static readonly IntPtr NativeFieldInfoPtr__typeSrc;

			// Token: 0x04000403 RID: 1027
			private static readonly IntPtr NativeFieldInfoPtr__typeDest;

			// Token: 0x04000404 RID: 1028
			private static readonly IntPtr NativeFieldInfoPtr__needsExprDest;

			// Token: 0x04000405 RID: 1029
			private static readonly IntPtr NativeFieldInfoPtr__flags;

			// Token: 0x04000406 RID: 1030
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ExpressionBinder_Expr_CType_CType_Boolean_EnumPrivateSealedvaNOSTISCHFO7vSTUnique_0;

			// Token: 0x04000407 RID: 1031
			private static readonly IntPtr NativeMethodInfoPtr_get_ExprDest_Public_get_Expr_0;

			// Token: 0x04000408 RID: 1032
			private static readonly IntPtr NativeMethodInfoPtr_Bind_Public_Boolean_0;

			// Token: 0x04000409 RID: 1033
			private static readonly IntPtr NativeMethodInfoPtr_BindNubConversion_Private_Boolean_NullableType_0;

			// Token: 0x0400040A RID: 1034
			private static readonly IntPtr NativeMethodInfoPtr_bindImplicitConversionFromNull_Private_Boolean_0;

			// Token: 0x0400040B RID: 1035
			private static readonly IntPtr NativeMethodInfoPtr_bindImplicitConversionFromNullable_Private_Boolean_NullableType_0;

			// Token: 0x0400040C RID: 1036
			private static readonly IntPtr NativeMethodInfoPtr_bindImplicitConversionFromArray_Private_Boolean_0;

			// Token: 0x0400040D RID: 1037
			private static readonly IntPtr NativeMethodInfoPtr_bindImplicitConversionFromPointer_Private_Boolean_0;

			// Token: 0x0400040E RID: 1038
			private static readonly IntPtr NativeMethodInfoPtr_bindImplicitConversionFromAgg_Private_Boolean_AggregateType_0;

			// Token: 0x0400040F RID: 1039
			private static readonly IntPtr NativeMethodInfoPtr_bindImplicitConversionToBase_Private_Boolean_AggregateType_0;

			// Token: 0x04000410 RID: 1040
			private static readonly IntPtr NativeMethodInfoPtr_bindImplicitConversionFromEnum_Private_Boolean_AggregateType_0;

			// Token: 0x04000411 RID: 1041
			private static readonly IntPtr NativeMethodInfoPtr_bindImplicitConversionToEnum_Private_Boolean_AggregateType_0;

			// Token: 0x04000412 RID: 1042
			private static readonly IntPtr NativeMethodInfoPtr_bindImplicitConversionBetweenSimpleTypes_Private_Boolean_AggregateType_0;
		}

		// Token: 0x02000042 RID: 66
		public class UnaOpSig : Object
		{
			// Token: 0x060003CC RID: 972 RVA: 0x0001A560 File Offset: 0x00018760
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UnaOpSig()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExpressionBinder.UnaOpSig>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.UnaOpSig.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003CD RID: 973 RVA: 0x0001A5AC File Offset: 0x000187AC
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 965437, RefRangeEnd = 965453, XrefRangeStart = 965435, XrefRangeEnd = 965437, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UnaOpSig(PredefinedType pt, UnaOpMask grfuom, int cuosSkip, ExpressionBinder.PfnBindUnaOp pfn, UnaOpFuncKind fnkind)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExpressionBinder.UnaOpSig>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref pt;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref grfuom;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cuosSkip;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pfn);
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fnkind;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.UnaOpSig.NativeMethodInfoPtr__ctor_Public_Void_PredefinedType_UnaOpMask_Int32_PfnBindUnaOp_UnaOpFuncKind_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003CE RID: 974 RVA: 0x0001A65C File Offset: 0x0001885C
			// Note: this type is marked as 'beforefieldinit'.
			static UnaOpSig()
			{
				Il2CppClassPointerStore<ExpressionBinder.UnaOpSig>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, "UnaOpSig");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExpressionBinder.UnaOpSig>.NativeClassPtr);
				ExpressionBinder.UnaOpSig.NativeFieldInfoPtr_pt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.UnaOpSig>.NativeClassPtr, "pt");
				ExpressionBinder.UnaOpSig.NativeFieldInfoPtr_grfuom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.UnaOpSig>.NativeClassPtr, "grfuom");
				ExpressionBinder.UnaOpSig.NativeFieldInfoPtr_cuosSkip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.UnaOpSig>.NativeClassPtr, "cuosSkip");
				ExpressionBinder.UnaOpSig.NativeFieldInfoPtr_pfn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.UnaOpSig>.NativeClassPtr, "pfn");
				ExpressionBinder.UnaOpSig.NativeFieldInfoPtr_fnkind = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.UnaOpSig>.NativeClassPtr, "fnkind");
				ExpressionBinder.UnaOpSig.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.UnaOpSig>.NativeClassPtr, 100663868);
				ExpressionBinder.UnaOpSig.NativeMethodInfoPtr__ctor_Public_Void_PredefinedType_UnaOpMask_Int32_PfnBindUnaOp_UnaOpFuncKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.UnaOpSig>.NativeClassPtr, 100663869);
			}

			// Token: 0x060003CF RID: 975 RVA: 0x000020F4 File Offset: 0x000002F4
			public UnaOpSig(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000DE RID: 222
			// (get) Token: 0x060003D0 RID: 976 RVA: 0x0001A714 File Offset: 0x00018914
			// (set) Token: 0x060003D1 RID: 977 RVA: 0x0001A73C File Offset: 0x0001893C
			public unsafe PredefinedType pt
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.UnaOpSig.NativeFieldInfoPtr_pt);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.UnaOpSig.NativeFieldInfoPtr_pt)) = value;
				}
			}

			// Token: 0x170000DF RID: 223
			// (get) Token: 0x060003D2 RID: 978 RVA: 0x0001A760 File Offset: 0x00018960
			// (set) Token: 0x060003D3 RID: 979 RVA: 0x0001A788 File Offset: 0x00018988
			public unsafe UnaOpMask grfuom
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.UnaOpSig.NativeFieldInfoPtr_grfuom);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.UnaOpSig.NativeFieldInfoPtr_grfuom)) = value;
				}
			}

			// Token: 0x170000E0 RID: 224
			// (get) Token: 0x060003D4 RID: 980 RVA: 0x0001A7AC File Offset: 0x000189AC
			// (set) Token: 0x060003D5 RID: 981 RVA: 0x0001A7D4 File Offset: 0x000189D4
			public unsafe int cuosSkip
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.UnaOpSig.NativeFieldInfoPtr_cuosSkip);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.UnaOpSig.NativeFieldInfoPtr_cuosSkip)) = value;
				}
			}

			// Token: 0x170000E1 RID: 225
			// (get) Token: 0x060003D6 RID: 982 RVA: 0x0001A7F8 File Offset: 0x000189F8
			// (set) Token: 0x060003D7 RID: 983 RVA: 0x0001A82C File Offset: 0x00018A2C
			public unsafe ExpressionBinder.PfnBindUnaOp pfn
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.UnaOpSig.NativeFieldInfoPtr_pfn);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExpressionBinder.PfnBindUnaOp>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.UnaOpSig.NativeFieldInfoPtr_pfn), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000E2 RID: 226
			// (get) Token: 0x060003D8 RID: 984 RVA: 0x0001A854 File Offset: 0x00018A54
			// (set) Token: 0x060003D9 RID: 985 RVA: 0x0001A87C File Offset: 0x00018A7C
			public unsafe UnaOpFuncKind fnkind
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.UnaOpSig.NativeFieldInfoPtr_fnkind);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.UnaOpSig.NativeFieldInfoPtr_fnkind)) = value;
				}
			}

			// Token: 0x04000413 RID: 1043
			private static readonly IntPtr NativeFieldInfoPtr_pt;

			// Token: 0x04000414 RID: 1044
			private static readonly IntPtr NativeFieldInfoPtr_grfuom;

			// Token: 0x04000415 RID: 1045
			private static readonly IntPtr NativeFieldInfoPtr_cuosSkip;

			// Token: 0x04000416 RID: 1046
			private static readonly IntPtr NativeFieldInfoPtr_pfn;

			// Token: 0x04000417 RID: 1047
			private static readonly IntPtr NativeFieldInfoPtr_fnkind;

			// Token: 0x04000418 RID: 1048
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

			// Token: 0x04000419 RID: 1049
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_PredefinedType_UnaOpMask_Int32_PfnBindUnaOp_UnaOpFuncKind_0;
		}

		// Token: 0x02000043 RID: 67
		public sealed class UnaOpFullSig : ExpressionBinder.UnaOpSig
		{
			// Token: 0x060003DA RID: 986 RVA: 0x0001A8A0 File Offset: 0x00018AA0
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 965456, RefRangeEnd = 965457, XrefRangeStart = 965453, XrefRangeEnd = 965456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UnaOpFullSig(CType type, ExpressionBinder.PfnBindUnaOp pfn, LiftFlags grflt, UnaOpFuncKind fnkind)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExpressionBinder.UnaOpFullSig>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pfn);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref grflt;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fnkind;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.UnaOpFullSig.NativeMethodInfoPtr__ctor_Public_Void_CType_PfnBindUnaOp_LiftFlags_UnaOpFuncKind_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003DB RID: 987 RVA: 0x0001A940 File Offset: 0x00018B40
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 965465, RefRangeEnd = 965467, XrefRangeStart = 965457, XrefRangeEnd = 965465, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UnaOpFullSig(ExpressionBinder fnc, ExpressionBinder.UnaOpSig uos)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExpressionBinder.UnaOpFullSig>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(fnc));
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(uos);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.UnaOpFullSig.NativeMethodInfoPtr__ctor_Public_Void_ExpressionBinder_UnaOpSig_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003DC RID: 988 RVA: 0x0001A9C0 File Offset: 0x00018BC0
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 964394, RefRangeEnd = 964398, XrefRangeStart = 964394, XrefRangeEnd = 964398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool FPreDef()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.UnaOpFullSig.NativeMethodInfoPtr_FPreDef_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060003DD RID: 989 RVA: 0x0001AA10 File Offset: 0x00018C10
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 964398, RefRangeEnd = 964400, XrefRangeStart = 964398, XrefRangeEnd = 964400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool isLifted()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.UnaOpFullSig.NativeMethodInfoPtr_isLifted_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060003DE RID: 990 RVA: 0x0001AA60 File Offset: 0x00018C60
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 960561, RefRangeEnd = 960563, XrefRangeStart = 960561, XrefRangeEnd = 960563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool Convert()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.UnaOpFullSig.NativeMethodInfoPtr_Convert_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060003DF RID: 991 RVA: 0x0001AAB0 File Offset: 0x00018CB0
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public new unsafe CType GetIl2CppType()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.UnaOpFullSig.NativeMethodInfoPtr_GetIl2CppType_Public_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CType>(intPtr3) : null;
			}

			// Token: 0x060003E0 RID: 992 RVA: 0x0001AB08 File Offset: 0x00018D08
			// Note: this type is marked as 'beforefieldinit'.
			static UnaOpFullSig()
			{
				Il2CppClassPointerStore<ExpressionBinder.UnaOpFullSig>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, "UnaOpFullSig");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExpressionBinder.UnaOpFullSig>.NativeClassPtr);
				ExpressionBinder.UnaOpFullSig.NativeFieldInfoPtr__grflt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.UnaOpFullSig>.NativeClassPtr, "_grflt");
				ExpressionBinder.UnaOpFullSig.NativeFieldInfoPtr__type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.UnaOpFullSig>.NativeClassPtr, "_type");
				ExpressionBinder.UnaOpFullSig.NativeMethodInfoPtr__ctor_Public_Void_CType_PfnBindUnaOp_LiftFlags_UnaOpFuncKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.UnaOpFullSig>.NativeClassPtr, 100663870);
				ExpressionBinder.UnaOpFullSig.NativeMethodInfoPtr__ctor_Public_Void_ExpressionBinder_UnaOpSig_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.UnaOpFullSig>.NativeClassPtr, 100663871);
				ExpressionBinder.UnaOpFullSig.NativeMethodInfoPtr_FPreDef_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.UnaOpFullSig>.NativeClassPtr, 100663872);
				ExpressionBinder.UnaOpFullSig.NativeMethodInfoPtr_isLifted_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.UnaOpFullSig>.NativeClassPtr, 100663873);
				ExpressionBinder.UnaOpFullSig.NativeMethodInfoPtr_Convert_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.UnaOpFullSig>.NativeClassPtr, 100663874);
				ExpressionBinder.UnaOpFullSig.NativeMethodInfoPtr_GetIl2CppType_Public_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.UnaOpFullSig>.NativeClassPtr, 100663875);
			}

			// Token: 0x060003E1 RID: 993 RVA: 0x0001ABD3 File Offset: 0x00018DD3
			public UnaOpFullSig(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000E3 RID: 227
			// (get) Token: 0x060003E2 RID: 994 RVA: 0x0001ABDC File Offset: 0x00018DDC
			// (set) Token: 0x060003E3 RID: 995 RVA: 0x0001AC04 File Offset: 0x00018E04
			public unsafe LiftFlags _grflt
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.UnaOpFullSig.NativeFieldInfoPtr__grflt);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.UnaOpFullSig.NativeFieldInfoPtr__grflt)) = value;
				}
			}

			// Token: 0x170000E4 RID: 228
			// (get) Token: 0x060003E4 RID: 996 RVA: 0x0001AC28 File Offset: 0x00018E28
			// (set) Token: 0x060003E5 RID: 997 RVA: 0x0001AC5C File Offset: 0x00018E5C
			public unsafe CType _type
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.UnaOpFullSig.NativeFieldInfoPtr__type);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.UnaOpFullSig.NativeFieldInfoPtr__type), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400041A RID: 1050
			private static readonly IntPtr NativeFieldInfoPtr__grflt;

			// Token: 0x0400041B RID: 1051
			private static readonly IntPtr NativeFieldInfoPtr__type;

			// Token: 0x0400041C RID: 1052
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CType_PfnBindUnaOp_LiftFlags_UnaOpFuncKind_0;

			// Token: 0x0400041D RID: 1053
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ExpressionBinder_UnaOpSig_0;

			// Token: 0x0400041E RID: 1054
			private static readonly IntPtr NativeMethodInfoPtr_FPreDef_Public_Boolean_0;

			// Token: 0x0400041F RID: 1055
			private static readonly IntPtr NativeMethodInfoPtr_isLifted_Public_Boolean_0;

			// Token: 0x04000420 RID: 1056
			private static readonly IntPtr NativeMethodInfoPtr_Convert_Public_Boolean_0;

			// Token: 0x04000421 RID: 1057
			private static readonly IntPtr NativeMethodInfoPtr_GetIl2CppType_Public_CType_0;
		}

		// Token: 0x02000044 RID: 68
		[ObfuscatedName("Microsoft.CSharp.RuntimeBinder.Semantics.ExpressionBinder/<>c__DisplayClass78_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedExbiCTpDpICTUnique : Object
		{
			// Token: 0x060003E6 RID: 998 RVA: 0x0001AC84 File Offset: 0x00018E84
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedExbiCTpDpICTUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExpressionBinder.ObjectCompilerGeneratedNPrivateSealedExbiCTpDpICTUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.ObjectCompilerGeneratedNPrivateSealedExbiCTpDpICTUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003E7 RID: 999 RVA: 0x0001ACD0 File Offset: 0x00018ED0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 965467, XrefRangeEnd = 965472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Expr _BindArrayIndexCore_b__0(Expr x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionBinder.ObjectCompilerGeneratedNPrivateSealedExbiCTpDpICTUnique.NativeMethodInfoPtr__BindArrayIndexCore_b__0_Internal_Expr_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
				}
			}

			// Token: 0x060003E8 RID: 1000 RVA: 0x0001AD40 File Offset: 0x00018F40
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedExbiCTpDpICTUnique()
			{
				Il2CppClassPointerStore<ExpressionBinder.ObjectCompilerGeneratedNPrivateSealedExbiCTpDpICTUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, "<>c__DisplayClass78_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExpressionBinder.ObjectCompilerGeneratedNPrivateSealedExbiCTpDpICTUnique>.NativeClassPtr);
				ExpressionBinder.ObjectCompilerGeneratedNPrivateSealedExbiCTpDpICTUnique.NativeFieldInfoPtr_binder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.ObjectCompilerGeneratedNPrivateSealedExbiCTpDpICTUnique>.NativeClassPtr, "binder");
				ExpressionBinder.ObjectCompilerGeneratedNPrivateSealedExbiCTpDpICTUnique.NativeFieldInfoPtr_pDestType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.ObjectCompilerGeneratedNPrivateSealedExbiCTpDpICTUnique>.NativeClassPtr, "pDestType");
				ExpressionBinder.ObjectCompilerGeneratedNPrivateSealedExbiCTpDpICTUnique.NativeFieldInfoPtr_pIntType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionBinder.ObjectCompilerGeneratedNPrivateSealedExbiCTpDpICTUnique>.NativeClassPtr, "pIntType");
				ExpressionBinder.ObjectCompilerGeneratedNPrivateSealedExbiCTpDpICTUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.ObjectCompilerGeneratedNPrivateSealedExbiCTpDpICTUnique>.NativeClassPtr, 100663876);
				ExpressionBinder.ObjectCompilerGeneratedNPrivateSealedExbiCTpDpICTUnique.NativeMethodInfoPtr__BindArrayIndexCore_b__0_Internal_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionBinder.ObjectCompilerGeneratedNPrivateSealedExbiCTpDpICTUnique>.NativeClassPtr, 100663877);
			}

			// Token: 0x060003E9 RID: 1001 RVA: 0x000020F4 File Offset: 0x000002F4
			public ObjectCompilerGeneratedNPrivateSealedExbiCTpDpICTUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000E5 RID: 229
			// (get) Token: 0x060003EA RID: 1002 RVA: 0x0001ADD0 File Offset: 0x00018FD0
			// (set) Token: 0x060003EB RID: 1003 RVA: 0x0001AE02 File Offset: 0x00019002
			public ExpressionBinder binder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.ObjectCompilerGeneratedNPrivateSealedExbiCTpDpICTUnique.NativeFieldInfoPtr_binder);
					return new ExpressionBinder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.ObjectCompilerGeneratedNPrivateSealedExbiCTpDpICTUnique.NativeFieldInfoPtr_binder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170000E6 RID: 230
			// (get) Token: 0x060003EC RID: 1004 RVA: 0x0001AE38 File Offset: 0x00019038
			// (set) Token: 0x060003ED RID: 1005 RVA: 0x0001AE6C File Offset: 0x0001906C
			public unsafe CType pDestType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.ObjectCompilerGeneratedNPrivateSealedExbiCTpDpICTUnique.NativeFieldInfoPtr_pDestType);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.ObjectCompilerGeneratedNPrivateSealedExbiCTpDpICTUnique.NativeFieldInfoPtr_pDestType), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000E7 RID: 231
			// (get) Token: 0x060003EE RID: 1006 RVA: 0x0001AE94 File Offset: 0x00019094
			// (set) Token: 0x060003EF RID: 1007 RVA: 0x0001AEC8 File Offset: 0x000190C8
			public unsafe CType pIntType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.ObjectCompilerGeneratedNPrivateSealedExbiCTpDpICTUnique.NativeFieldInfoPtr_pIntType);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionBinder.ObjectCompilerGeneratedNPrivateSealedExbiCTpDpICTUnique.NativeFieldInfoPtr_pIntType), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000422 RID: 1058
			private static readonly IntPtr NativeFieldInfoPtr_binder;

			// Token: 0x04000423 RID: 1059
			private static readonly IntPtr NativeFieldInfoPtr_pDestType;

			// Token: 0x04000424 RID: 1060
			private static readonly IntPtr NativeFieldInfoPtr_pIntType;

			// Token: 0x04000425 RID: 1061
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000426 RID: 1062
			private static readonly IntPtr NativeMethodInfoPtr__BindArrayIndexCore_b__0_Internal_Expr_Expr_0;
		}
	}
}
