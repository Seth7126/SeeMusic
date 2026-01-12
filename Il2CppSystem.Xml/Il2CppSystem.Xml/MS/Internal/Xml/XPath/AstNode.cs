using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000276 RID: 630
	public class AstNode : Object
	{
		// Token: 0x17001075 RID: 4213
		// (get) Token: 0x060031BD RID: 12733 RVA: 0x0010ADFC File Offset: 0x00108FFC
		public unsafe virtual AstNode.AstType Type
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AstNode.NativeMethodInfoPtr_get_Type_Public_Abstract_Virtual_New_get_AstType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001076 RID: 4214
		// (get) Token: 0x060031BE RID: 12734 RVA: 0x0010AE58 File Offset: 0x00109058
		public unsafe virtual XPathResultType ReturnType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AstNode.NativeMethodInfoPtr_get_ReturnType_Public_Abstract_Virtual_New_get_XPathResultType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060031BF RID: 12735 RVA: 0x0010AEB4 File Offset: 0x001090B4
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AstNode()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AstNode>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AstNode.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060031C0 RID: 12736 RVA: 0x0010AF00 File Offset: 0x00109100
		// Note: this type is marked as 'beforefieldinit'.
		static AstNode()
		{
			Il2CppClassPointerStore<AstNode>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "MS.Internal.Xml.XPath", "AstNode");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AstNode>.NativeClassPtr);
			AstNode.NativeMethodInfoPtr_get_Type_Public_Abstract_Virtual_New_get_AstType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AstNode>.NativeClassPtr, 100669860);
			AstNode.NativeMethodInfoPtr_get_ReturnType_Public_Abstract_Virtual_New_get_XPathResultType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AstNode>.NativeClassPtr, 100669861);
			AstNode.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AstNode>.NativeClassPtr, 100669862);
		}

		// Token: 0x060031C1 RID: 12737 RVA: 0x000021EC File Offset: 0x000003EC
		public AstNode(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002741 RID: 10049
		private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_Abstract_Virtual_New_get_AstType_0;

		// Token: 0x04002742 RID: 10050
		private static readonly IntPtr NativeMethodInfoPtr_get_ReturnType_Public_Abstract_Virtual_New_get_XPathResultType_0;

		// Token: 0x04002743 RID: 10051
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x02000277 RID: 631
		public enum AstType
		{
			// Token: 0x04002745 RID: 10053
			Axis,
			// Token: 0x04002746 RID: 10054
			Operator,
			// Token: 0x04002747 RID: 10055
			Filter,
			// Token: 0x04002748 RID: 10056
			ConstantOperand,
			// Token: 0x04002749 RID: 10057
			Function,
			// Token: 0x0400274A RID: 10058
			Group,
			// Token: 0x0400274B RID: 10059
			Root,
			// Token: 0x0400274C RID: 10060
			Variable,
			// Token: 0x0400274D RID: 10061
			Error
		}
	}
}
