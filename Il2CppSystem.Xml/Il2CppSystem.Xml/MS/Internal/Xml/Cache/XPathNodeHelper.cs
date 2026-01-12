using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace MS.Internal.Xml.Cache
{
	// Token: 0x0200028A RID: 650
	public class XPathNodeHelper : Object
	{
		// Token: 0x060032DD RID: 13021 RVA: 0x00110368 File Offset: 0x0010E568
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 560105, XrefRangeEnd = 560106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetLocalNamespaces(Il2CppReferenceArray<XPathNode> pageElem, int idxElem, out Il2CppReferenceArray<XPathNode> pageNmsp)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pageElem);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref idxElem;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(XPathNodeHelper.NativeMethodInfoPtr_GetLocalNamespaces_Public_Static_Int32_Il2CppReferenceArray_1_XPathNode_Int32_byref_Il2CppReferenceArray_1_XPathNode_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			pageNmsp = ((intPtr4 == 0) ? null : new Il2CppReferenceArray(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060032DE RID: 13022 RVA: 0x00110404 File Offset: 0x0010E604
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 560106, XrefRangeEnd = 560107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetInScopeNamespaces(Il2CppReferenceArray<XPathNode> pageElem, int idxElem, out Il2CppReferenceArray<XPathNode> pageNmsp)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pageElem);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref idxElem;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(XPathNodeHelper.NativeMethodInfoPtr_GetInScopeNamespaces_Public_Static_Int32_Il2CppReferenceArray_1_XPathNode_Int32_byref_Il2CppReferenceArray_1_XPathNode_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			pageNmsp = ((intPtr4 == 0) ? null : new Il2CppReferenceArray(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060032DF RID: 13023 RVA: 0x001104A0 File Offset: 0x0010E6A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 560107, XrefRangeEnd = 560108, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetParent(ref Il2CppReferenceArray<XPathNode> pageNode, ref int idxNode)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(pageNode);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &idxNode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathNodeHelper.NativeMethodInfoPtr_GetParent_Public_Static_Boolean_byref_Il2CppReferenceArray_1_XPathNode_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060032E0 RID: 13024 RVA: 0x00110510 File Offset: 0x0010E710
		[CallerCount(0)]
		public unsafe static int GetLocation(Il2CppReferenceArray<XPathNode> pageNode, int idxNode)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pageNode);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref idxNode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathNodeHelper.NativeMethodInfoPtr_GetLocation_Public_Static_Int32_Il2CppReferenceArray_1_XPathNode_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060032E1 RID: 13025 RVA: 0x0011057C File Offset: 0x0010E77C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 560113, RefRangeEnd = 560115, XrefRangeStart = 560108, XrefRangeEnd = 560113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetTextFollowing(ref Il2CppReferenceArray<XPathNode> pageCurrent, ref int idxCurrent, Il2CppReferenceArray<XPathNode> pageEnd, int idxEnd)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(pageCurrent);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &idxCurrent;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pageEnd);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref idxEnd;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathNodeHelper.NativeMethodInfoPtr_GetTextFollowing_Public_Static_Boolean_byref_Il2CppReferenceArray_1_XPathNode_byref_Int32_Il2CppReferenceArray_1_XPathNode_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060032E2 RID: 13026 RVA: 0x00110614 File Offset: 0x0010E814
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 560115, XrefRangeEnd = 560117, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetNonDescendant(ref Il2CppReferenceArray<XPathNode> pageNode, ref int idxNode)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(pageNode);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &idxNode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathNodeHelper.NativeMethodInfoPtr_GetNonDescendant_Public_Static_Boolean_byref_Il2CppReferenceArray_1_XPathNode_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060032E3 RID: 13027 RVA: 0x00110684 File Offset: 0x0010E884
		// Note: this type is marked as 'beforefieldinit'.
		static XPathNodeHelper()
		{
			Il2CppClassPointerStore<XPathNodeHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "MS.Internal.Xml.Cache", "XPathNodeHelper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XPathNodeHelper>.NativeClassPtr);
			XPathNodeHelper.NativeMethodInfoPtr_GetLocalNamespaces_Public_Static_Int32_Il2CppReferenceArray_1_XPathNode_Int32_byref_Il2CppReferenceArray_1_XPathNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathNodeHelper>.NativeClassPtr, 100669993);
			XPathNodeHelper.NativeMethodInfoPtr_GetInScopeNamespaces_Public_Static_Int32_Il2CppReferenceArray_1_XPathNode_Int32_byref_Il2CppReferenceArray_1_XPathNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathNodeHelper>.NativeClassPtr, 100669994);
			XPathNodeHelper.NativeMethodInfoPtr_GetParent_Public_Static_Boolean_byref_Il2CppReferenceArray_1_XPathNode_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathNodeHelper>.NativeClassPtr, 100669995);
			XPathNodeHelper.NativeMethodInfoPtr_GetLocation_Public_Static_Int32_Il2CppReferenceArray_1_XPathNode_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathNodeHelper>.NativeClassPtr, 100669996);
			XPathNodeHelper.NativeMethodInfoPtr_GetTextFollowing_Public_Static_Boolean_byref_Il2CppReferenceArray_1_XPathNode_byref_Int32_Il2CppReferenceArray_1_XPathNode_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathNodeHelper>.NativeClassPtr, 100669997);
			XPathNodeHelper.NativeMethodInfoPtr_GetNonDescendant_Public_Static_Boolean_byref_Il2CppReferenceArray_1_XPathNode_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathNodeHelper>.NativeClassPtr, 100669998);
		}

		// Token: 0x060032E4 RID: 13028 RVA: 0x000021EC File Offset: 0x000003EC
		public XPathNodeHelper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002868 RID: 10344
		private static readonly IntPtr NativeMethodInfoPtr_GetLocalNamespaces_Public_Static_Int32_Il2CppReferenceArray_1_XPathNode_Int32_byref_Il2CppReferenceArray_1_XPathNode_0;

		// Token: 0x04002869 RID: 10345
		private static readonly IntPtr NativeMethodInfoPtr_GetInScopeNamespaces_Public_Static_Int32_Il2CppReferenceArray_1_XPathNode_Int32_byref_Il2CppReferenceArray_1_XPathNode_0;

		// Token: 0x0400286A RID: 10346
		private static readonly IntPtr NativeMethodInfoPtr_GetParent_Public_Static_Boolean_byref_Il2CppReferenceArray_1_XPathNode_byref_Int32_0;

		// Token: 0x0400286B RID: 10347
		private static readonly IntPtr NativeMethodInfoPtr_GetLocation_Public_Static_Int32_Il2CppReferenceArray_1_XPathNode_Int32_0;

		// Token: 0x0400286C RID: 10348
		private static readonly IntPtr NativeMethodInfoPtr_GetTextFollowing_Public_Static_Boolean_byref_Il2CppReferenceArray_1_XPathNode_byref_Int32_Il2CppReferenceArray_1_XPathNode_Int32_0;

		// Token: 0x0400286D RID: 10349
		private static readonly IntPtr NativeMethodInfoPtr_GetNonDescendant_Public_Static_Boolean_byref_Il2CppReferenceArray_1_XPathNode_byref_Int32_0;
	}
}
