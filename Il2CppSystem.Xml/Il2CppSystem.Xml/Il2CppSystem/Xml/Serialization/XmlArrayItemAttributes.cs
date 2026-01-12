using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Text;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x0200010A RID: 266
	public class XmlArrayItemAttributes : CollectionBase
	{
		// Token: 0x17000702 RID: 1794
		public unsafe XmlArrayItemAttribute this[int index]
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 515733, XrefRangeEnd = 515739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlArrayItemAttributes.NativeMethodInfoPtr_get_Item_Public_get_XmlArrayItemAttribute_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlArrayItemAttribute>(intPtr3) : null;
				}
			}
		}

		// Token: 0x060015D9 RID: 5593 RVA: 0x0007AAFC File Offset: 0x00078CFC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 515744, RefRangeEnd = 515745, XrefRangeStart = 515739, XrefRangeEnd = 515744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Add(XmlArrayItemAttribute attribute)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attribute);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlArrayItemAttributes.NativeMethodInfoPtr_Add_Public_Int32_XmlArrayItemAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060015DA RID: 5594 RVA: 0x0007AB64 File Offset: 0x00078D64
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 515774, RefRangeEnd = 515775, XrefRangeStart = 515745, XrefRangeEnd = 515774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddKeyHash(StringBuilder sb)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlArrayItemAttributes.NativeMethodInfoPtr_AddKeyHash_Internal_Void_StringBuilder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060015DB RID: 5595 RVA: 0x0007ABC0 File Offset: 0x00078DC0
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 515669, RefRangeEnd = 515691, XrefRangeStart = 515669, XrefRangeEnd = 515691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlArrayItemAttributes()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlArrayItemAttributes>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlArrayItemAttributes.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060015DC RID: 5596 RVA: 0x0007AC0C File Offset: 0x00078E0C
		// Note: this type is marked as 'beforefieldinit'.
		static XmlArrayItemAttributes()
		{
			Il2CppClassPointerStore<XmlArrayItemAttributes>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "XmlArrayItemAttributes");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlArrayItemAttributes>.NativeClassPtr);
			XmlArrayItemAttributes.NativeMethodInfoPtr_get_Item_Public_get_XmlArrayItemAttribute_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlArrayItemAttributes>.NativeClassPtr, 100666447);
			XmlArrayItemAttributes.NativeMethodInfoPtr_Add_Public_Int32_XmlArrayItemAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlArrayItemAttributes>.NativeClassPtr, 100666448);
			XmlArrayItemAttributes.NativeMethodInfoPtr_AddKeyHash_Internal_Void_StringBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlArrayItemAttributes>.NativeClassPtr, 100666449);
			XmlArrayItemAttributes.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlArrayItemAttributes>.NativeClassPtr, 100666450);
		}

		// Token: 0x060015DD RID: 5597 RVA: 0x00079D84 File Offset: 0x00077F84
		public XmlArrayItemAttributes(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400125E RID: 4702
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_XmlArrayItemAttribute_Int32_0;

		// Token: 0x0400125F RID: 4703
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Int32_XmlArrayItemAttribute_0;

		// Token: 0x04001260 RID: 4704
		private static readonly IntPtr NativeMethodInfoPtr_AddKeyHash_Internal_Void_StringBuilder_0;

		// Token: 0x04001261 RID: 4705
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
