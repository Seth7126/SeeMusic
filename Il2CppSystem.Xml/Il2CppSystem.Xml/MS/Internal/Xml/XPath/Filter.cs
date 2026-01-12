using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x0200027A RID: 634
	public class Filter : AstNode
	{
		// Token: 0x060031DF RID: 12767 RVA: 0x0010B834 File Offset: 0x00109A34
		[CallerCount(45)]
		[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Filter(AstNode input, AstNode condition)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Filter>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(condition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Filter.NativeMethodInfoPtr__ctor_Public_Void_AstNode_AstNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001089 RID: 4233
		// (get) Token: 0x060031E0 RID: 12768 RVA: 0x0010B8B0 File Offset: 0x00109AB0
		public unsafe override AstNode.AstType Type
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 503578, RefRangeEnd = 503582, XrefRangeStart = 503578, XrefRangeEnd = 503582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Filter.NativeMethodInfoPtr_get_Type_Public_Virtual_get_AstType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700108A RID: 4234
		// (get) Token: 0x060031E1 RID: 12769 RVA: 0x0010B90C File Offset: 0x00109B0C
		public unsafe override XPathResultType ReturnType
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 506384, RefRangeEnd = 506387, XrefRangeStart = 506384, XrefRangeEnd = 506387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Filter.NativeMethodInfoPtr_get_ReturnType_Public_Virtual_get_XPathResultType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060031E2 RID: 12770 RVA: 0x0010B968 File Offset: 0x00109B68
		// Note: this type is marked as 'beforefieldinit'.
		static Filter()
		{
			Il2CppClassPointerStore<Filter>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "MS.Internal.Xml.XPath", "Filter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Filter>.NativeClassPtr);
			Filter.NativeFieldInfoPtr__input = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Filter>.NativeClassPtr, "_input");
			Filter.NativeFieldInfoPtr__condition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Filter>.NativeClassPtr, "_condition");
			Filter.NativeMethodInfoPtr__ctor_Public_Void_AstNode_AstNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Filter>.NativeClassPtr, 100669876);
			Filter.NativeMethodInfoPtr_get_Type_Public_Virtual_get_AstType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Filter>.NativeClassPtr, 100669877);
			Filter.NativeMethodInfoPtr_get_ReturnType_Public_Virtual_get_XPathResultType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Filter>.NativeClassPtr, 100669878);
		}

		// Token: 0x060031E3 RID: 12771 RVA: 0x0010B5F8 File Offset: 0x001097F8
		public Filter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001087 RID: 4231
		// (get) Token: 0x060031E4 RID: 12772 RVA: 0x0010B9FC File Offset: 0x00109BFC
		// (set) Token: 0x060031E5 RID: 12773 RVA: 0x0010BA30 File Offset: 0x00109C30
		public unsafe AstNode _input
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Filter.NativeFieldInfoPtr__input);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AstNode>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Filter.NativeFieldInfoPtr__input), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001088 RID: 4232
		// (get) Token: 0x060031E6 RID: 12774 RVA: 0x0010BA58 File Offset: 0x00109C58
		// (set) Token: 0x060031E7 RID: 12775 RVA: 0x0010BA8C File Offset: 0x00109C8C
		public unsafe AstNode _condition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Filter.NativeFieldInfoPtr__condition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AstNode>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Filter.NativeFieldInfoPtr__condition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002771 RID: 10097
		private static readonly IntPtr NativeFieldInfoPtr__input;

		// Token: 0x04002772 RID: 10098
		private static readonly IntPtr NativeFieldInfoPtr__condition;

		// Token: 0x04002773 RID: 10099
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_AstNode_AstNode_0;

		// Token: 0x04002774 RID: 10100
		private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_Virtual_get_AstType_0;

		// Token: 0x04002775 RID: 10101
		private static readonly IntPtr NativeMethodInfoPtr_get_ReturnType_Public_Virtual_get_XPathResultType_0;
	}
}
