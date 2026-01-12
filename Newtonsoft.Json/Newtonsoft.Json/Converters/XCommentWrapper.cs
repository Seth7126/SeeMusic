using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Xml.Linq;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x02000143 RID: 323
	public class XCommentWrapper : XObjectWrapper
	{
		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x0600106D RID: 4205 RVA: 0x0005D72C File Offset: 0x0005B92C
		public unsafe XComment Text
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 900091, RefRangeEnd = 900092, XrefRangeStart = 900089, XrefRangeEnd = 900091, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XCommentWrapper.NativeMethodInfoPtr_get_Text_Private_get_XComment_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XComment>(intPtr3) : null;
			}
		}

		// Token: 0x0600106E RID: 4206 RVA: 0x0005D784 File Offset: 0x0005B984
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XCommentWrapper(XComment text)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XCommentWrapper>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(text);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XCommentWrapper.NativeMethodInfoPtr__ctor_Public_Void_XComment_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x0600106F RID: 4207 RVA: 0x0005D7E8 File Offset: 0x0005B9E8
		public unsafe override string Value
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 900092, XrefRangeEnd = 900094, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XCommentWrapper.NativeMethodInfoPtr_get_Value_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x06001070 RID: 4208 RVA: 0x0005D840 File Offset: 0x0005BA40
		public unsafe override IXmlNode ParentNode
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 900094, XrefRangeEnd = 900100, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XCommentWrapper.NativeMethodInfoPtr_get_ParentNode_Public_Virtual_get_IXmlNode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IXmlNode>(intPtr3) : null;
			}
		}

		// Token: 0x06001071 RID: 4209 RVA: 0x0005D8A4 File Offset: 0x0005BAA4
		// Note: this type is marked as 'beforefieldinit'.
		static XCommentWrapper()
		{
			Il2CppClassPointerStore<XCommentWrapper>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Converters", "XCommentWrapper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XCommentWrapper>.NativeClassPtr);
			XCommentWrapper.NativeMethodInfoPtr_get_Text_Private_get_XComment_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XCommentWrapper>.NativeClassPtr, 100665579);
			XCommentWrapper.NativeMethodInfoPtr__ctor_Public_Void_XComment_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XCommentWrapper>.NativeClassPtr, 100665580);
			XCommentWrapper.NativeMethodInfoPtr_get_Value_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XCommentWrapper>.NativeClassPtr, 100665581);
			XCommentWrapper.NativeMethodInfoPtr_get_ParentNode_Public_Virtual_get_IXmlNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XCommentWrapper>.NativeClassPtr, 100665582);
		}

		// Token: 0x06001072 RID: 4210 RVA: 0x0005C7A8 File Offset: 0x0005A9A8
		public XCommentWrapper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000C9C RID: 3228
		private static readonly IntPtr NativeMethodInfoPtr_get_Text_Private_get_XComment_0;

		// Token: 0x04000C9D RID: 3229
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_XComment_0;

		// Token: 0x04000C9E RID: 3230
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_Virtual_get_String_0;

		// Token: 0x04000C9F RID: 3231
		private static readonly IntPtr NativeMethodInfoPtr_get_ParentNode_Public_Virtual_get_IXmlNode_0;
	}
}
