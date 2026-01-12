using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000283 RID: 643
	public class XPathParser : Object
	{
		// Token: 0x06003225 RID: 12837 RVA: 0x0010CB54 File Offset: 0x0010AD54
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XPathParser(XPathScanner scanner)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XPathParser>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(scanner);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathParser.NativeMethodInfoPtr__ctor_Private_Void_XPathScanner_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003226 RID: 12838 RVA: 0x0010CBB8 File Offset: 0x0010ADB8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 559080, RefRangeEnd = 559081, XrefRangeStart = 559064, XrefRangeEnd = 559080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AstNode ParseXPathExpression(string xpathExpression)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(xpathExpression);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathParser.NativeMethodInfoPtr_ParseXPathExpression_Public_Static_AstNode_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AstNode>(intPtr3) : null;
			}
		}

		// Token: 0x06003227 RID: 12839 RVA: 0x0010CC18 File Offset: 0x0010AE18
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 559095, RefRangeEnd = 559099, XrefRangeStart = 559081, XrefRangeEnd = 559095, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AstNode ParseExpression(AstNode qyInput)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(qyInput);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathParser.NativeMethodInfoPtr_ParseExpression_Private_AstNode_AstNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AstNode>(intPtr3) : null;
			}
		}

		// Token: 0x06003228 RID: 12840 RVA: 0x0010CC88 File Offset: 0x0010AE88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 559099, XrefRangeEnd = 559113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AstNode ParseOrExpr(AstNode qyInput)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(qyInput);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathParser.NativeMethodInfoPtr_ParseOrExpr_Private_AstNode_AstNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AstNode>(intPtr3) : null;
			}
		}

		// Token: 0x06003229 RID: 12841 RVA: 0x0010CCF8 File Offset: 0x0010AEF8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 559127, RefRangeEnd = 559131, XrefRangeStart = 559113, XrefRangeEnd = 559127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AstNode ParseAndExpr(AstNode qyInput)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(qyInput);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathParser.NativeMethodInfoPtr_ParseAndExpr_Private_AstNode_AstNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AstNode>(intPtr3) : null;
			}
		}

		// Token: 0x0600322A RID: 12842 RVA: 0x0010CD68 File Offset: 0x0010AF68
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 559142, RefRangeEnd = 559144, XrefRangeStart = 559131, XrefRangeEnd = 559142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AstNode ParseEqualityExpr(AstNode qyInput)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(qyInput);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathParser.NativeMethodInfoPtr_ParseEqualityExpr_Private_AstNode_AstNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AstNode>(intPtr3) : null;
			}
		}

		// Token: 0x0600322B RID: 12843 RVA: 0x0010CDD8 File Offset: 0x0010AFD8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 559157, RefRangeEnd = 559159, XrefRangeStart = 559144, XrefRangeEnd = 559157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AstNode ParseRelationalExpr(AstNode qyInput)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(qyInput);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathParser.NativeMethodInfoPtr_ParseRelationalExpr_Private_AstNode_AstNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AstNode>(intPtr3) : null;
			}
		}

		// Token: 0x0600322C RID: 12844 RVA: 0x0010CE48 File Offset: 0x0010B048
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 559170, RefRangeEnd = 559172, XrefRangeStart = 559159, XrefRangeEnd = 559170, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AstNode ParseAdditiveExpr(AstNode qyInput)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(qyInput);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathParser.NativeMethodInfoPtr_ParseAdditiveExpr_Private_AstNode_AstNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AstNode>(intPtr3) : null;
			}
		}

		// Token: 0x0600322D RID: 12845 RVA: 0x0010CEB8 File Offset: 0x0010B0B8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 559190, RefRangeEnd = 559192, XrefRangeStart = 559172, XrefRangeEnd = 559190, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AstNode ParseMultiplicativeExpr(AstNode qyInput)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(qyInput);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathParser.NativeMethodInfoPtr_ParseMultiplicativeExpr_Private_AstNode_AstNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AstNode>(intPtr3) : null;
			}
		}

		// Token: 0x0600322E RID: 12846 RVA: 0x0010CF28 File Offset: 0x0010B128
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 559209, RefRangeEnd = 559211, XrefRangeStart = 559192, XrefRangeEnd = 559209, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AstNode ParseUnaryExpr(AstNode qyInput)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(qyInput);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathParser.NativeMethodInfoPtr_ParseUnaryExpr_Private_AstNode_AstNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AstNode>(intPtr3) : null;
			}
		}

		// Token: 0x0600322F RID: 12847 RVA: 0x0010CF98 File Offset: 0x0010B198
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 559221, RefRangeEnd = 559222, XrefRangeStart = 559211, XrefRangeEnd = 559221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AstNode ParseUnionExpr(AstNode qyInput)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(qyInput);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathParser.NativeMethodInfoPtr_ParseUnionExpr_Private_AstNode_AstNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AstNode>(intPtr3) : null;
			}
		}

		// Token: 0x06003230 RID: 12848 RVA: 0x0010D008 File Offset: 0x0010B208
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 559226, RefRangeEnd = 559230, XrefRangeStart = 559222, XrefRangeEnd = 559226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsNodeType(XPathScanner scaner)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(scaner);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathParser.NativeMethodInfoPtr_IsNodeType_Private_Static_Boolean_XPathScanner_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003231 RID: 12849 RVA: 0x0010D060 File Offset: 0x0010B260
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 559269, RefRangeEnd = 559271, XrefRangeStart = 559230, XrefRangeEnd = 559269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AstNode ParsePathExpr(AstNode qyInput)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(qyInput);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathParser.NativeMethodInfoPtr_ParsePathExpr_Private_AstNode_AstNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AstNode>(intPtr3) : null;
			}
		}

		// Token: 0x06003232 RID: 12850 RVA: 0x0010D0D0 File Offset: 0x0010B2D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 559271, XrefRangeEnd = 559280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AstNode ParseFilterExpr(AstNode qyInput)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(qyInput);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathParser.NativeMethodInfoPtr_ParseFilterExpr_Private_AstNode_AstNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AstNode>(intPtr3) : null;
			}
		}

		// Token: 0x06003233 RID: 12851 RVA: 0x0010D140 File Offset: 0x0010B340
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 559283, RefRangeEnd = 559286, XrefRangeStart = 559280, XrefRangeEnd = 559283, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AstNode ParsePredicate(AstNode qyInput)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(qyInput);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathParser.NativeMethodInfoPtr_ParsePredicate_Private_AstNode_AstNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AstNode>(intPtr3) : null;
			}
		}

		// Token: 0x06003234 RID: 12852 RVA: 0x0010D1B0 File Offset: 0x0010B3B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 559286, XrefRangeEnd = 559305, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AstNode ParseLocationPath(AstNode qyInput)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(qyInput);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathParser.NativeMethodInfoPtr_ParseLocationPath_Private_AstNode_AstNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AstNode>(intPtr3) : null;
			}
		}

		// Token: 0x06003235 RID: 12853 RVA: 0x0010D220 File Offset: 0x0010B420
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 559315, RefRangeEnd = 559318, XrefRangeStart = 559305, XrefRangeEnd = 559315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AstNode ParseRelativeLocationPath(AstNode qyInput)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(qyInput);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathParser.NativeMethodInfoPtr_ParseRelativeLocationPath_Private_AstNode_AstNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AstNode>(intPtr3) : null;
			}
		}

		// Token: 0x06003236 RID: 12854 RVA: 0x0010D290 File Offset: 0x0010B490
		[CallerCount(0)]
		public unsafe static bool IsStep(XPathScanner.LexKind lexKind)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lexKind;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathParser.NativeMethodInfoPtr_IsStep_Private_Static_Boolean_LexKind_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003237 RID: 12855 RVA: 0x0010D2E4 File Offset: 0x0010B4E4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 559345, RefRangeEnd = 559347, XrefRangeStart = 559318, XrefRangeEnd = 559345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AstNode ParseStep(AstNode qyInput)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(qyInput);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathParser.NativeMethodInfoPtr_ParseStep_Private_AstNode_AstNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AstNode>(intPtr3) : null;
			}
		}

		// Token: 0x06003238 RID: 12856 RVA: 0x0010D354 File Offset: 0x0010B554
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 559385, RefRangeEnd = 559386, XrefRangeStart = 559347, XrefRangeEnd = 559385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AstNode ParseNodeTest(AstNode qyInput, Axis.AxisType axisType, XPathNodeType nodeType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(qyInput);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref axisType;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nodeType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathParser.NativeMethodInfoPtr_ParseNodeTest_Private_AstNode_AstNode_AxisType_XPathNodeType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AstNode>(intPtr3) : null;
		}

		// Token: 0x06003239 RID: 12857 RVA: 0x0010D3E8 File Offset: 0x0010B5E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 559386, XrefRangeEnd = 559390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsPrimaryExpr(XPathScanner scanner)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(scanner);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathParser.NativeMethodInfoPtr_IsPrimaryExpr_Private_Static_Boolean_XPathScanner_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600323A RID: 12858 RVA: 0x0010D440 File Offset: 0x0010B640
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 559423, RefRangeEnd = 559425, XrefRangeStart = 559390, XrefRangeEnd = 559423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AstNode ParsePrimaryExpr(AstNode qyInput)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(qyInput);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathParser.NativeMethodInfoPtr_ParsePrimaryExpr_Private_AstNode_AstNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AstNode>(intPtr3) : null;
			}
		}

		// Token: 0x0600323B RID: 12859 RVA: 0x0010D4B0 File Offset: 0x0010B6B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 559487, RefRangeEnd = 559488, XrefRangeStart = 559425, XrefRangeEnd = 559487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AstNode ParseMethod(AstNode qyInput)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(qyInput);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathParser.NativeMethodInfoPtr_ParseMethod_Private_AstNode_AstNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AstNode>(intPtr3) : null;
			}
		}

		// Token: 0x0600323C RID: 12860 RVA: 0x0010D520 File Offset: 0x0010B720
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 559488, RefRangeEnd = 559489, XrefRangeStart = 559488, XrefRangeEnd = 559488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckToken(XPathScanner.LexKind t)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathParser.NativeMethodInfoPtr_CheckToken_Private_Void_LexKind_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600323D RID: 12861 RVA: 0x0010D574 File Offset: 0x0010B774
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 559497, RefRangeEnd = 559500, XrefRangeStart = 559489, XrefRangeEnd = 559497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PassToken(XPathScanner.LexKind t)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathParser.NativeMethodInfoPtr_PassToken_Private_Void_LexKind_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600323E RID: 12862 RVA: 0x0010D5C8 File Offset: 0x0010B7C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 559500, XrefRangeEnd = 559502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NextLex()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathParser.NativeMethodInfoPtr_NextLex_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600323F RID: 12863 RVA: 0x0010D60C File Offset: 0x0010B80C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 559502, XrefRangeEnd = 559503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TestOp(string op)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(op);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathParser.NativeMethodInfoPtr_TestOp_Private_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003240 RID: 12864 RVA: 0x0010D674 File Offset: 0x0010B874
		[CallerCount(0)]
		public unsafe void CheckNodeSet(XPathResultType t)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathParser.NativeMethodInfoPtr_CheckNodeSet_Private_Void_XPathResultType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003241 RID: 12865 RVA: 0x0010D6C8 File Offset: 0x0010B8C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 559503, XrefRangeEnd = 559757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Dictionary<string, XPathParser.ParamInfo> CreateFunctionTable()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathParser.NativeMethodInfoPtr_CreateFunctionTable_Private_Static_Dictionary_2_String_ParamInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, XPathParser.ParamInfo>>(intPtr3) : null;
		}

		// Token: 0x06003242 RID: 12866 RVA: 0x0010D710 File Offset: 0x0010B910
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 559757, XrefRangeEnd = 559816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Dictionary<string, Axis.AxisType> CreateAxesTable()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathParser.NativeMethodInfoPtr_CreateAxesTable_Private_Static_Dictionary_2_String_AxisType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Axis.AxisType>>(intPtr3) : null;
		}

		// Token: 0x06003243 RID: 12867 RVA: 0x0010D758 File Offset: 0x0010B958
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 559816, XrefRangeEnd = 559823, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Axis.AxisType GetAxis()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathParser.NativeMethodInfoPtr_GetAxis_Private_AxisType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003244 RID: 12868 RVA: 0x0010D7A8 File Offset: 0x0010B9A8
		// Note: this type is marked as 'beforefieldinit'.
		static XPathParser()
		{
			Il2CppClassPointerStore<XPathParser>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "MS.Internal.Xml.XPath", "XPathParser");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XPathParser>.NativeClassPtr);
			XPathParser.NativeFieldInfoPtr__scanner = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathParser>.NativeClassPtr, "_scanner");
			XPathParser.NativeFieldInfoPtr__parseDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathParser>.NativeClassPtr, "_parseDepth");
			XPathParser.NativeFieldInfoPtr_s_temparray1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathParser>.NativeClassPtr, "s_temparray1");
			XPathParser.NativeFieldInfoPtr_s_temparray2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathParser>.NativeClassPtr, "s_temparray2");
			XPathParser.NativeFieldInfoPtr_s_temparray3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathParser>.NativeClassPtr, "s_temparray3");
			XPathParser.NativeFieldInfoPtr_s_temparray4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathParser>.NativeClassPtr, "s_temparray4");
			XPathParser.NativeFieldInfoPtr_s_temparray5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathParser>.NativeClassPtr, "s_temparray5");
			XPathParser.NativeFieldInfoPtr_s_temparray6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathParser>.NativeClassPtr, "s_temparray6");
			XPathParser.NativeFieldInfoPtr_s_temparray7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathParser>.NativeClassPtr, "s_temparray7");
			XPathParser.NativeFieldInfoPtr_s_temparray8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathParser>.NativeClassPtr, "s_temparray8");
			XPathParser.NativeFieldInfoPtr_s_temparray9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathParser>.NativeClassPtr, "s_temparray9");
			XPathParser.NativeFieldInfoPtr_s_functionTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathParser>.NativeClassPtr, "s_functionTable");
			XPathParser.NativeFieldInfoPtr_s_AxesTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathParser>.NativeClassPtr, "s_AxesTable");
			XPathParser.NativeMethodInfoPtr__ctor_Private_Void_XPathScanner_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathParser>.NativeClassPtr, 100669902);
			XPathParser.NativeMethodInfoPtr_ParseXPathExpression_Public_Static_AstNode_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathParser>.NativeClassPtr, 100669903);
			XPathParser.NativeMethodInfoPtr_ParseExpression_Private_AstNode_AstNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathParser>.NativeClassPtr, 100669904);
			XPathParser.NativeMethodInfoPtr_ParseOrExpr_Private_AstNode_AstNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathParser>.NativeClassPtr, 100669905);
			XPathParser.NativeMethodInfoPtr_ParseAndExpr_Private_AstNode_AstNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathParser>.NativeClassPtr, 100669906);
			XPathParser.NativeMethodInfoPtr_ParseEqualityExpr_Private_AstNode_AstNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathParser>.NativeClassPtr, 100669907);
			XPathParser.NativeMethodInfoPtr_ParseRelationalExpr_Private_AstNode_AstNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathParser>.NativeClassPtr, 100669908);
			XPathParser.NativeMethodInfoPtr_ParseAdditiveExpr_Private_AstNode_AstNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathParser>.NativeClassPtr, 100669909);
			XPathParser.NativeMethodInfoPtr_ParseMultiplicativeExpr_Private_AstNode_AstNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathParser>.NativeClassPtr, 100669910);
			XPathParser.NativeMethodInfoPtr_ParseUnaryExpr_Private_AstNode_AstNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathParser>.NativeClassPtr, 100669911);
			XPathParser.NativeMethodInfoPtr_ParseUnionExpr_Private_AstNode_AstNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathParser>.NativeClassPtr, 100669912);
			XPathParser.NativeMethodInfoPtr_IsNodeType_Private_Static_Boolean_XPathScanner_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathParser>.NativeClassPtr, 100669913);
			XPathParser.NativeMethodInfoPtr_ParsePathExpr_Private_AstNode_AstNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathParser>.NativeClassPtr, 100669914);
			XPathParser.NativeMethodInfoPtr_ParseFilterExpr_Private_AstNode_AstNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathParser>.NativeClassPtr, 100669915);
			XPathParser.NativeMethodInfoPtr_ParsePredicate_Private_AstNode_AstNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathParser>.NativeClassPtr, 100669916);
			XPathParser.NativeMethodInfoPtr_ParseLocationPath_Private_AstNode_AstNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathParser>.NativeClassPtr, 100669917);
			XPathParser.NativeMethodInfoPtr_ParseRelativeLocationPath_Private_AstNode_AstNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathParser>.NativeClassPtr, 100669918);
			XPathParser.NativeMethodInfoPtr_IsStep_Private_Static_Boolean_LexKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathParser>.NativeClassPtr, 100669919);
			XPathParser.NativeMethodInfoPtr_ParseStep_Private_AstNode_AstNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathParser>.NativeClassPtr, 100669920);
			XPathParser.NativeMethodInfoPtr_ParseNodeTest_Private_AstNode_AstNode_AxisType_XPathNodeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathParser>.NativeClassPtr, 100669921);
			XPathParser.NativeMethodInfoPtr_IsPrimaryExpr_Private_Static_Boolean_XPathScanner_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathParser>.NativeClassPtr, 100669922);
			XPathParser.NativeMethodInfoPtr_ParsePrimaryExpr_Private_AstNode_AstNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathParser>.NativeClassPtr, 100669923);
			XPathParser.NativeMethodInfoPtr_ParseMethod_Private_AstNode_AstNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathParser>.NativeClassPtr, 100669924);
			XPathParser.NativeMethodInfoPtr_CheckToken_Private_Void_LexKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathParser>.NativeClassPtr, 100669925);
			XPathParser.NativeMethodInfoPtr_PassToken_Private_Void_LexKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathParser>.NativeClassPtr, 100669926);
			XPathParser.NativeMethodInfoPtr_NextLex_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathParser>.NativeClassPtr, 100669927);
			XPathParser.NativeMethodInfoPtr_TestOp_Private_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathParser>.NativeClassPtr, 100669928);
			XPathParser.NativeMethodInfoPtr_CheckNodeSet_Private_Void_XPathResultType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathParser>.NativeClassPtr, 100669929);
			XPathParser.NativeMethodInfoPtr_CreateFunctionTable_Private_Static_Dictionary_2_String_ParamInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathParser>.NativeClassPtr, 100669930);
			XPathParser.NativeMethodInfoPtr_CreateAxesTable_Private_Static_Dictionary_2_String_AxisType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathParser>.NativeClassPtr, 100669931);
			XPathParser.NativeMethodInfoPtr_GetAxis_Private_AxisType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathParser>.NativeClassPtr, 100669932);
		}

		// Token: 0x06003245 RID: 12869 RVA: 0x000021EC File Offset: 0x000003EC
		public XPathParser(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170010A5 RID: 4261
		// (get) Token: 0x06003246 RID: 12870 RVA: 0x0010DB48 File Offset: 0x0010BD48
		// (set) Token: 0x06003247 RID: 12871 RVA: 0x0010DB7C File Offset: 0x0010BD7C
		public unsafe XPathScanner _scanner
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathParser.NativeFieldInfoPtr__scanner);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XPathScanner>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathParser.NativeFieldInfoPtr__scanner), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170010A6 RID: 4262
		// (get) Token: 0x06003248 RID: 12872 RVA: 0x0010DBA4 File Offset: 0x0010BDA4
		// (set) Token: 0x06003249 RID: 12873 RVA: 0x0010DBCC File Offset: 0x0010BDCC
		public unsafe int _parseDepth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathParser.NativeFieldInfoPtr__parseDepth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathParser.NativeFieldInfoPtr__parseDepth)) = value;
			}
		}

		// Token: 0x170010A7 RID: 4263
		// (get) Token: 0x0600324A RID: 12874 RVA: 0x0010DBF0 File Offset: 0x0010BDF0
		// (set) Token: 0x0600324B RID: 12875 RVA: 0x0010DC1B File Offset: 0x0010BE1B
		public unsafe static Il2CppStructArray<XPathResultType> s_temparray1
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XPathParser.NativeFieldInfoPtr_s_temparray1, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<XPathResultType>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XPathParser.NativeFieldInfoPtr_s_temparray1, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170010A8 RID: 4264
		// (get) Token: 0x0600324C RID: 12876 RVA: 0x0010DC30 File Offset: 0x0010BE30
		// (set) Token: 0x0600324D RID: 12877 RVA: 0x0010DC5B File Offset: 0x0010BE5B
		public unsafe static Il2CppStructArray<XPathResultType> s_temparray2
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XPathParser.NativeFieldInfoPtr_s_temparray2, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<XPathResultType>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XPathParser.NativeFieldInfoPtr_s_temparray2, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170010A9 RID: 4265
		// (get) Token: 0x0600324E RID: 12878 RVA: 0x0010DC70 File Offset: 0x0010BE70
		// (set) Token: 0x0600324F RID: 12879 RVA: 0x0010DC9B File Offset: 0x0010BE9B
		public unsafe static Il2CppStructArray<XPathResultType> s_temparray3
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XPathParser.NativeFieldInfoPtr_s_temparray3, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<XPathResultType>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XPathParser.NativeFieldInfoPtr_s_temparray3, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170010AA RID: 4266
		// (get) Token: 0x06003250 RID: 12880 RVA: 0x0010DCB0 File Offset: 0x0010BEB0
		// (set) Token: 0x06003251 RID: 12881 RVA: 0x0010DCDB File Offset: 0x0010BEDB
		public unsafe static Il2CppStructArray<XPathResultType> s_temparray4
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XPathParser.NativeFieldInfoPtr_s_temparray4, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<XPathResultType>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XPathParser.NativeFieldInfoPtr_s_temparray4, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170010AB RID: 4267
		// (get) Token: 0x06003252 RID: 12882 RVA: 0x0010DCF0 File Offset: 0x0010BEF0
		// (set) Token: 0x06003253 RID: 12883 RVA: 0x0010DD1B File Offset: 0x0010BF1B
		public unsafe static Il2CppStructArray<XPathResultType> s_temparray5
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XPathParser.NativeFieldInfoPtr_s_temparray5, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<XPathResultType>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XPathParser.NativeFieldInfoPtr_s_temparray5, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170010AC RID: 4268
		// (get) Token: 0x06003254 RID: 12884 RVA: 0x0010DD30 File Offset: 0x0010BF30
		// (set) Token: 0x06003255 RID: 12885 RVA: 0x0010DD5B File Offset: 0x0010BF5B
		public unsafe static Il2CppStructArray<XPathResultType> s_temparray6
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XPathParser.NativeFieldInfoPtr_s_temparray6, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<XPathResultType>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XPathParser.NativeFieldInfoPtr_s_temparray6, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170010AD RID: 4269
		// (get) Token: 0x06003256 RID: 12886 RVA: 0x0010DD70 File Offset: 0x0010BF70
		// (set) Token: 0x06003257 RID: 12887 RVA: 0x0010DD9B File Offset: 0x0010BF9B
		public unsafe static Il2CppStructArray<XPathResultType> s_temparray7
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XPathParser.NativeFieldInfoPtr_s_temparray7, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<XPathResultType>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XPathParser.NativeFieldInfoPtr_s_temparray7, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170010AE RID: 4270
		// (get) Token: 0x06003258 RID: 12888 RVA: 0x0010DDB0 File Offset: 0x0010BFB0
		// (set) Token: 0x06003259 RID: 12889 RVA: 0x0010DDDB File Offset: 0x0010BFDB
		public unsafe static Il2CppStructArray<XPathResultType> s_temparray8
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XPathParser.NativeFieldInfoPtr_s_temparray8, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<XPathResultType>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XPathParser.NativeFieldInfoPtr_s_temparray8, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170010AF RID: 4271
		// (get) Token: 0x0600325A RID: 12890 RVA: 0x0010DDF0 File Offset: 0x0010BFF0
		// (set) Token: 0x0600325B RID: 12891 RVA: 0x0010DE1B File Offset: 0x0010C01B
		public unsafe static Il2CppStructArray<XPathResultType> s_temparray9
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XPathParser.NativeFieldInfoPtr_s_temparray9, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<XPathResultType>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XPathParser.NativeFieldInfoPtr_s_temparray9, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170010B0 RID: 4272
		// (get) Token: 0x0600325C RID: 12892 RVA: 0x0010DE30 File Offset: 0x0010C030
		// (set) Token: 0x0600325D RID: 12893 RVA: 0x0010DE5B File Offset: 0x0010C05B
		public unsafe static Dictionary<string, XPathParser.ParamInfo> s_functionTable
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XPathParser.NativeFieldInfoPtr_s_functionTable, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, XPathParser.ParamInfo>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XPathParser.NativeFieldInfoPtr_s_functionTable, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170010B1 RID: 4273
		// (get) Token: 0x0600325E RID: 12894 RVA: 0x0010DE70 File Offset: 0x0010C070
		// (set) Token: 0x0600325F RID: 12895 RVA: 0x0010DE9B File Offset: 0x0010C09B
		public unsafe static Dictionary<string, Axis.AxisType> s_AxesTable
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XPathParser.NativeFieldInfoPtr_s_AxesTable, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Axis.AxisType>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XPathParser.NativeFieldInfoPtr_s_AxesTable, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040027C6 RID: 10182
		private static readonly IntPtr NativeFieldInfoPtr__scanner;

		// Token: 0x040027C7 RID: 10183
		private static readonly IntPtr NativeFieldInfoPtr__parseDepth;

		// Token: 0x040027C8 RID: 10184
		private static readonly IntPtr NativeFieldInfoPtr_s_temparray1;

		// Token: 0x040027C9 RID: 10185
		private static readonly IntPtr NativeFieldInfoPtr_s_temparray2;

		// Token: 0x040027CA RID: 10186
		private static readonly IntPtr NativeFieldInfoPtr_s_temparray3;

		// Token: 0x040027CB RID: 10187
		private static readonly IntPtr NativeFieldInfoPtr_s_temparray4;

		// Token: 0x040027CC RID: 10188
		private static readonly IntPtr NativeFieldInfoPtr_s_temparray5;

		// Token: 0x040027CD RID: 10189
		private static readonly IntPtr NativeFieldInfoPtr_s_temparray6;

		// Token: 0x040027CE RID: 10190
		private static readonly IntPtr NativeFieldInfoPtr_s_temparray7;

		// Token: 0x040027CF RID: 10191
		private static readonly IntPtr NativeFieldInfoPtr_s_temparray8;

		// Token: 0x040027D0 RID: 10192
		private static readonly IntPtr NativeFieldInfoPtr_s_temparray9;

		// Token: 0x040027D1 RID: 10193
		private static readonly IntPtr NativeFieldInfoPtr_s_functionTable;

		// Token: 0x040027D2 RID: 10194
		private static readonly IntPtr NativeFieldInfoPtr_s_AxesTable;

		// Token: 0x040027D3 RID: 10195
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_XPathScanner_0;

		// Token: 0x040027D4 RID: 10196
		private static readonly IntPtr NativeMethodInfoPtr_ParseXPathExpression_Public_Static_AstNode_String_0;

		// Token: 0x040027D5 RID: 10197
		private static readonly IntPtr NativeMethodInfoPtr_ParseExpression_Private_AstNode_AstNode_0;

		// Token: 0x040027D6 RID: 10198
		private static readonly IntPtr NativeMethodInfoPtr_ParseOrExpr_Private_AstNode_AstNode_0;

		// Token: 0x040027D7 RID: 10199
		private static readonly IntPtr NativeMethodInfoPtr_ParseAndExpr_Private_AstNode_AstNode_0;

		// Token: 0x040027D8 RID: 10200
		private static readonly IntPtr NativeMethodInfoPtr_ParseEqualityExpr_Private_AstNode_AstNode_0;

		// Token: 0x040027D9 RID: 10201
		private static readonly IntPtr NativeMethodInfoPtr_ParseRelationalExpr_Private_AstNode_AstNode_0;

		// Token: 0x040027DA RID: 10202
		private static readonly IntPtr NativeMethodInfoPtr_ParseAdditiveExpr_Private_AstNode_AstNode_0;

		// Token: 0x040027DB RID: 10203
		private static readonly IntPtr NativeMethodInfoPtr_ParseMultiplicativeExpr_Private_AstNode_AstNode_0;

		// Token: 0x040027DC RID: 10204
		private static readonly IntPtr NativeMethodInfoPtr_ParseUnaryExpr_Private_AstNode_AstNode_0;

		// Token: 0x040027DD RID: 10205
		private static readonly IntPtr NativeMethodInfoPtr_ParseUnionExpr_Private_AstNode_AstNode_0;

		// Token: 0x040027DE RID: 10206
		private static readonly IntPtr NativeMethodInfoPtr_IsNodeType_Private_Static_Boolean_XPathScanner_0;

		// Token: 0x040027DF RID: 10207
		private static readonly IntPtr NativeMethodInfoPtr_ParsePathExpr_Private_AstNode_AstNode_0;

		// Token: 0x040027E0 RID: 10208
		private static readonly IntPtr NativeMethodInfoPtr_ParseFilterExpr_Private_AstNode_AstNode_0;

		// Token: 0x040027E1 RID: 10209
		private static readonly IntPtr NativeMethodInfoPtr_ParsePredicate_Private_AstNode_AstNode_0;

		// Token: 0x040027E2 RID: 10210
		private static readonly IntPtr NativeMethodInfoPtr_ParseLocationPath_Private_AstNode_AstNode_0;

		// Token: 0x040027E3 RID: 10211
		private static readonly IntPtr NativeMethodInfoPtr_ParseRelativeLocationPath_Private_AstNode_AstNode_0;

		// Token: 0x040027E4 RID: 10212
		private static readonly IntPtr NativeMethodInfoPtr_IsStep_Private_Static_Boolean_LexKind_0;

		// Token: 0x040027E5 RID: 10213
		private static readonly IntPtr NativeMethodInfoPtr_ParseStep_Private_AstNode_AstNode_0;

		// Token: 0x040027E6 RID: 10214
		private static readonly IntPtr NativeMethodInfoPtr_ParseNodeTest_Private_AstNode_AstNode_AxisType_XPathNodeType_0;

		// Token: 0x040027E7 RID: 10215
		private static readonly IntPtr NativeMethodInfoPtr_IsPrimaryExpr_Private_Static_Boolean_XPathScanner_0;

		// Token: 0x040027E8 RID: 10216
		private static readonly IntPtr NativeMethodInfoPtr_ParsePrimaryExpr_Private_AstNode_AstNode_0;

		// Token: 0x040027E9 RID: 10217
		private static readonly IntPtr NativeMethodInfoPtr_ParseMethod_Private_AstNode_AstNode_0;

		// Token: 0x040027EA RID: 10218
		private static readonly IntPtr NativeMethodInfoPtr_CheckToken_Private_Void_LexKind_0;

		// Token: 0x040027EB RID: 10219
		private static readonly IntPtr NativeMethodInfoPtr_PassToken_Private_Void_LexKind_0;

		// Token: 0x040027EC RID: 10220
		private static readonly IntPtr NativeMethodInfoPtr_NextLex_Private_Void_0;

		// Token: 0x040027ED RID: 10221
		private static readonly IntPtr NativeMethodInfoPtr_TestOp_Private_Boolean_String_0;

		// Token: 0x040027EE RID: 10222
		private static readonly IntPtr NativeMethodInfoPtr_CheckNodeSet_Private_Void_XPathResultType_0;

		// Token: 0x040027EF RID: 10223
		private static readonly IntPtr NativeMethodInfoPtr_CreateFunctionTable_Private_Static_Dictionary_2_String_ParamInfo_0;

		// Token: 0x040027F0 RID: 10224
		private static readonly IntPtr NativeMethodInfoPtr_CreateAxesTable_Private_Static_Dictionary_2_String_AxisType_0;

		// Token: 0x040027F1 RID: 10225
		private static readonly IntPtr NativeMethodInfoPtr_GetAxis_Private_AxisType_0;

		// Token: 0x02000284 RID: 644
		public class ParamInfo : Object
		{
			// Token: 0x170010B6 RID: 4278
			// (get) Token: 0x06003260 RID: 12896 RVA: 0x0010DEB0 File Offset: 0x0010C0B0
			public unsafe Function.FunctionType FType
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathParser.ParamInfo.NativeMethodInfoPtr_get_FType_Public_get_FunctionType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170010B7 RID: 4279
			// (get) Token: 0x06003261 RID: 12897 RVA: 0x0010DF00 File Offset: 0x0010C100
			public unsafe int Minargs
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathParser.ParamInfo.NativeMethodInfoPtr_get_Minargs_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170010B8 RID: 4280
			// (get) Token: 0x06003262 RID: 12898 RVA: 0x0010DF50 File Offset: 0x0010C150
			public unsafe int Maxargs
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathParser.ParamInfo.NativeMethodInfoPtr_get_Maxargs_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170010B9 RID: 4281
			// (get) Token: 0x06003263 RID: 12899 RVA: 0x0010DFA0 File Offset: 0x0010C1A0
			public unsafe Il2CppStructArray<XPathResultType> ArgTypes
			{
				[CallerCount(8)]
				[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathParser.ParamInfo.NativeMethodInfoPtr_get_ArgTypes_Public_get_Il2CppStructArray_1_XPathResultType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<XPathResultType>>(intPtr3) : null;
				}
			}

			// Token: 0x06003264 RID: 12900 RVA: 0x0010DFF8 File Offset: 0x0010C1F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 559062, XrefRangeEnd = 559064, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ParamInfo(Function.FunctionType ftype, int minargs, int maxargs, Il2CppStructArray<XPathResultType> argTypes)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XPathParser.ParamInfo>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref ftype;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minargs;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxargs;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(argTypes);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathParser.ParamInfo.NativeMethodInfoPtr__ctor_Internal_Void_FunctionType_Int32_Int32_Il2CppStructArray_1_XPathResultType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06003265 RID: 12901 RVA: 0x0010E094 File Offset: 0x0010C294
			// Note: this type is marked as 'beforefieldinit'.
			static ParamInfo()
			{
				Il2CppClassPointerStore<XPathParser.ParamInfo>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XPathParser>.NativeClassPtr, "ParamInfo");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XPathParser.ParamInfo>.NativeClassPtr);
				XPathParser.ParamInfo.NativeFieldInfoPtr__ftype = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathParser.ParamInfo>.NativeClassPtr, "_ftype");
				XPathParser.ParamInfo.NativeFieldInfoPtr__minargs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathParser.ParamInfo>.NativeClassPtr, "_minargs");
				XPathParser.ParamInfo.NativeFieldInfoPtr__maxargs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathParser.ParamInfo>.NativeClassPtr, "_maxargs");
				XPathParser.ParamInfo.NativeFieldInfoPtr__argTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathParser.ParamInfo>.NativeClassPtr, "_argTypes");
				XPathParser.ParamInfo.NativeMethodInfoPtr_get_FType_Public_get_FunctionType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathParser.ParamInfo>.NativeClassPtr, 100669934);
				XPathParser.ParamInfo.NativeMethodInfoPtr_get_Minargs_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathParser.ParamInfo>.NativeClassPtr, 100669935);
				XPathParser.ParamInfo.NativeMethodInfoPtr_get_Maxargs_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathParser.ParamInfo>.NativeClassPtr, 100669936);
				XPathParser.ParamInfo.NativeMethodInfoPtr_get_ArgTypes_Public_get_Il2CppStructArray_1_XPathResultType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathParser.ParamInfo>.NativeClassPtr, 100669937);
				XPathParser.ParamInfo.NativeMethodInfoPtr__ctor_Internal_Void_FunctionType_Int32_Int32_Il2CppStructArray_1_XPathResultType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathParser.ParamInfo>.NativeClassPtr, 100669938);
			}

			// Token: 0x06003266 RID: 12902 RVA: 0x000021EC File Offset: 0x000003EC
			public ParamInfo(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170010B2 RID: 4274
			// (get) Token: 0x06003267 RID: 12903 RVA: 0x0010E174 File Offset: 0x0010C374
			// (set) Token: 0x06003268 RID: 12904 RVA: 0x0010E19C File Offset: 0x0010C39C
			public unsafe Function.FunctionType _ftype
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathParser.ParamInfo.NativeFieldInfoPtr__ftype);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathParser.ParamInfo.NativeFieldInfoPtr__ftype)) = value;
				}
			}

			// Token: 0x170010B3 RID: 4275
			// (get) Token: 0x06003269 RID: 12905 RVA: 0x0010E1C0 File Offset: 0x0010C3C0
			// (set) Token: 0x0600326A RID: 12906 RVA: 0x0010E1E8 File Offset: 0x0010C3E8
			public unsafe int _minargs
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathParser.ParamInfo.NativeFieldInfoPtr__minargs);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathParser.ParamInfo.NativeFieldInfoPtr__minargs)) = value;
				}
			}

			// Token: 0x170010B4 RID: 4276
			// (get) Token: 0x0600326B RID: 12907 RVA: 0x0010E20C File Offset: 0x0010C40C
			// (set) Token: 0x0600326C RID: 12908 RVA: 0x0010E234 File Offset: 0x0010C434
			public unsafe int _maxargs
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathParser.ParamInfo.NativeFieldInfoPtr__maxargs);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathParser.ParamInfo.NativeFieldInfoPtr__maxargs)) = value;
				}
			}

			// Token: 0x170010B5 RID: 4277
			// (get) Token: 0x0600326D RID: 12909 RVA: 0x0010E258 File Offset: 0x0010C458
			// (set) Token: 0x0600326E RID: 12910 RVA: 0x0010E28C File Offset: 0x0010C48C
			public unsafe Il2CppStructArray<XPathResultType> _argTypes
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathParser.ParamInfo.NativeFieldInfoPtr__argTypes);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<XPathResultType>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathParser.ParamInfo.NativeFieldInfoPtr__argTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040027F2 RID: 10226
			private static readonly IntPtr NativeFieldInfoPtr__ftype;

			// Token: 0x040027F3 RID: 10227
			private static readonly IntPtr NativeFieldInfoPtr__minargs;

			// Token: 0x040027F4 RID: 10228
			private static readonly IntPtr NativeFieldInfoPtr__maxargs;

			// Token: 0x040027F5 RID: 10229
			private static readonly IntPtr NativeFieldInfoPtr__argTypes;

			// Token: 0x040027F6 RID: 10230
			private static readonly IntPtr NativeMethodInfoPtr_get_FType_Public_get_FunctionType_0;

			// Token: 0x040027F7 RID: 10231
			private static readonly IntPtr NativeMethodInfoPtr_get_Minargs_Public_get_Int32_0;

			// Token: 0x040027F8 RID: 10232
			private static readonly IntPtr NativeMethodInfoPtr_get_Maxargs_Public_get_Int32_0;

			// Token: 0x040027F9 RID: 10233
			private static readonly IntPtr NativeMethodInfoPtr_get_ArgTypes_Public_get_Il2CppStructArray_1_XPathResultType_0;

			// Token: 0x040027FA RID: 10234
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_FunctionType_Int32_Int32_Il2CppStructArray_1_XPathResultType_0;
		}
	}
}
