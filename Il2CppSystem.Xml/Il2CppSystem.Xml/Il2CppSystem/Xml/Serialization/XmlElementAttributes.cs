using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Text;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x02000112 RID: 274
	public class XmlElementAttributes : CollectionBase
	{
		// Token: 0x17000741 RID: 1857
		public unsafe XmlElementAttribute this[int index]
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 516284, RefRangeEnd = 516286, XrefRangeStart = 516278, XrefRangeEnd = 516284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlElementAttributes.NativeMethodInfoPtr_get_Item_Public_get_XmlElementAttribute_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlElementAttribute>(intPtr3) : null;
				}
			}
		}

		// Token: 0x0600165F RID: 5727 RVA: 0x0007D060 File Offset: 0x0007B260
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 516291, RefRangeEnd = 516292, XrefRangeStart = 516286, XrefRangeEnd = 516291, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Add(XmlElementAttribute attribute)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attribute);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlElementAttributes.NativeMethodInfoPtr_Add_Public_Int32_XmlElementAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001660 RID: 5728 RVA: 0x0007D0C8 File Offset: 0x0007B2C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 516315, RefRangeEnd = 516316, XrefRangeStart = 516292, XrefRangeEnd = 516315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddKeyHash(StringBuilder sb)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlElementAttributes.NativeMethodInfoPtr_AddKeyHash_Internal_Void_StringBuilder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000742 RID: 1858
		// (get) Token: 0x06001661 RID: 5729 RVA: 0x0007D124 File Offset: 0x0007B324
		public unsafe int Order
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 516329, RefRangeEnd = 516330, XrefRangeStart = 516316, XrefRangeEnd = 516329, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlElementAttributes.NativeMethodInfoPtr_get_Order_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001662 RID: 5730 RVA: 0x0007D174 File Offset: 0x0007B374
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 515669, RefRangeEnd = 515691, XrefRangeStart = 515669, XrefRangeEnd = 515691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlElementAttributes()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlElementAttributes>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlElementAttributes.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001663 RID: 5731 RVA: 0x0007D1C0 File Offset: 0x0007B3C0
		// Note: this type is marked as 'beforefieldinit'.
		static XmlElementAttributes()
		{
			Il2CppClassPointerStore<XmlElementAttributes>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "XmlElementAttributes");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlElementAttributes>.NativeClassPtr);
			XmlElementAttributes.NativeMethodInfoPtr_get_Item_Public_get_XmlElementAttribute_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlElementAttributes>.NativeClassPtr, 100666499);
			XmlElementAttributes.NativeMethodInfoPtr_Add_Public_Int32_XmlElementAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlElementAttributes>.NativeClassPtr, 100666500);
			XmlElementAttributes.NativeMethodInfoPtr_AddKeyHash_Internal_Void_StringBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlElementAttributes>.NativeClassPtr, 100666501);
			XmlElementAttributes.NativeMethodInfoPtr_get_Order_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlElementAttributes>.NativeClassPtr, 100666502);
			XmlElementAttributes.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlElementAttributes>.NativeClassPtr, 100666503);
		}

		// Token: 0x06001664 RID: 5732 RVA: 0x00079D84 File Offset: 0x00077F84
		public XmlElementAttributes(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040012B2 RID: 4786
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_XmlElementAttribute_Int32_0;

		// Token: 0x040012B3 RID: 4787
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Int32_XmlElementAttribute_0;

		// Token: 0x040012B4 RID: 4788
		private static readonly IntPtr NativeMethodInfoPtr_AddKeyHash_Internal_Void_StringBuilder_0;

		// Token: 0x040012B5 RID: 4789
		private static readonly IntPtr NativeMethodInfoPtr_get_Order_Internal_get_Int32_0;

		// Token: 0x040012B6 RID: 4790
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
