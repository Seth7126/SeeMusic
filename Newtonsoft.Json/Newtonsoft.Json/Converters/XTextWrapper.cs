using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Xml.Linq;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x02000142 RID: 322
	public class XTextWrapper : XObjectWrapper
	{
		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x06001067 RID: 4199 RVA: 0x0005D534 File Offset: 0x0005B734
		public unsafe XText Text
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 900080, RefRangeEnd = 900081, XrefRangeStart = 900078, XrefRangeEnd = 900080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XTextWrapper.NativeMethodInfoPtr_get_Text_Private_get_XText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XText>(intPtr3) : null;
			}
		}

		// Token: 0x06001068 RID: 4200 RVA: 0x0005D58C File Offset: 0x0005B78C
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XTextWrapper(XText text)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XTextWrapper>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(text);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XTextWrapper.NativeMethodInfoPtr__ctor_Public_Void_XText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x06001069 RID: 4201 RVA: 0x0005D5F0 File Offset: 0x0005B7F0
		public unsafe override string Value
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 900081, XrefRangeEnd = 900083, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XTextWrapper.NativeMethodInfoPtr_get_Value_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x0600106A RID: 4202 RVA: 0x0005D648 File Offset: 0x0005B848
		public unsafe override IXmlNode ParentNode
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 900083, XrefRangeEnd = 900089, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XTextWrapper.NativeMethodInfoPtr_get_ParentNode_Public_Virtual_get_IXmlNode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IXmlNode>(intPtr3) : null;
			}
		}

		// Token: 0x0600106B RID: 4203 RVA: 0x0005D6AC File Offset: 0x0005B8AC
		// Note: this type is marked as 'beforefieldinit'.
		static XTextWrapper()
		{
			Il2CppClassPointerStore<XTextWrapper>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Converters", "XTextWrapper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XTextWrapper>.NativeClassPtr);
			XTextWrapper.NativeMethodInfoPtr_get_Text_Private_get_XText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XTextWrapper>.NativeClassPtr, 100665575);
			XTextWrapper.NativeMethodInfoPtr__ctor_Public_Void_XText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XTextWrapper>.NativeClassPtr, 100665576);
			XTextWrapper.NativeMethodInfoPtr_get_Value_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XTextWrapper>.NativeClassPtr, 100665577);
			XTextWrapper.NativeMethodInfoPtr_get_ParentNode_Public_Virtual_get_IXmlNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XTextWrapper>.NativeClassPtr, 100665578);
		}

		// Token: 0x0600106C RID: 4204 RVA: 0x0005C7A8 File Offset: 0x0005A9A8
		public XTextWrapper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000C98 RID: 3224
		private static readonly IntPtr NativeMethodInfoPtr_get_Text_Private_get_XText_0;

		// Token: 0x04000C99 RID: 3225
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_XText_0;

		// Token: 0x04000C9A RID: 3226
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_Virtual_get_String_0;

		// Token: 0x04000C9B RID: 3227
		private static readonly IntPtr NativeMethodInfoPtr_get_ParentNode_Public_Virtual_get_IXmlNode_0;
	}
}
