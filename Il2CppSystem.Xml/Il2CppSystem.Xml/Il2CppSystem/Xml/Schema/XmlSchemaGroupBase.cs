using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x02000228 RID: 552
	public class XmlSchemaGroupBase : XmlSchemaParticle
	{
		// Token: 0x17000E5F RID: 3679
		// (get) Token: 0x06002A76 RID: 10870 RVA: 0x000E3D34 File Offset: 0x000E1F34
		public unsafe virtual XmlSchemaObjectCollection Items
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlSchemaGroupBase.NativeMethodInfoPtr_get_Items_Public_Abstract_Virtual_New_get_XmlSchemaObjectCollection_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaObjectCollection>(intPtr3) : null;
			}
		}

		// Token: 0x06002A77 RID: 10871 RVA: 0x000E3D98 File Offset: 0x000E1F98
		[CallerCount(0)]
		public unsafe virtual void SetItems(XmlSchemaObjectCollection newItems)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(newItems);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlSchemaGroupBase.NativeMethodInfoPtr_SetItems_Internal_Abstract_Virtual_New_Void_XmlSchemaObjectCollection_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002A78 RID: 10872 RVA: 0x000E3DFC File Offset: 0x000E1FFC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 545196, RefRangeEnd = 545197, XrefRangeStart = 545192, XrefRangeEnd = 545196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaGroupBase()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSchemaGroupBase>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaGroupBase.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A79 RID: 10873 RVA: 0x000E3E48 File Offset: 0x000E2048
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSchemaGroupBase()
		{
			Il2CppClassPointerStore<XmlSchemaGroupBase>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "XmlSchemaGroupBase");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSchemaGroupBase>.NativeClassPtr);
			XmlSchemaGroupBase.NativeMethodInfoPtr_get_Items_Public_Abstract_Virtual_New_get_XmlSchemaObjectCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaGroupBase>.NativeClassPtr, 100668884);
			XmlSchemaGroupBase.NativeMethodInfoPtr_SetItems_Internal_Abstract_Virtual_New_Void_XmlSchemaObjectCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaGroupBase>.NativeClassPtr, 100668885);
			XmlSchemaGroupBase.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaGroupBase>.NativeClassPtr, 100668886);
		}

		// Token: 0x06002A7A RID: 10874 RVA: 0x000D7714 File Offset: 0x000D5914
		public XmlSchemaGroupBase(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002135 RID: 8501
		private static readonly IntPtr NativeMethodInfoPtr_get_Items_Public_Abstract_Virtual_New_get_XmlSchemaObjectCollection_0;

		// Token: 0x04002136 RID: 8502
		private static readonly IntPtr NativeMethodInfoPtr_SetItems_Internal_Abstract_Virtual_New_Void_XmlSchemaObjectCollection_0;

		// Token: 0x04002137 RID: 8503
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
