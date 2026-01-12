using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x02000136 RID: 310
	public class XmlSerializerImplementation : Object
	{
		// Token: 0x170007DE RID: 2014
		// (get) Token: 0x060018EE RID: 6382 RVA: 0x0008BAA0 File Offset: 0x00089CA0
		public unsafe virtual XmlSerializationWriter Writer
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 520862, XrefRangeEnd = 520868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlSerializerImplementation.NativeMethodInfoPtr_get_Writer_Public_Virtual_New_get_XmlSerializationWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSerializationWriter>(intPtr3) : null;
			}
		}

		// Token: 0x060018EF RID: 6383 RVA: 0x0008BB01 File Offset: 0x00089D01
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSerializerImplementation()
		{
			Il2CppClassPointerStore<XmlSerializerImplementation>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "XmlSerializerImplementation");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSerializerImplementation>.NativeClassPtr);
			XmlSerializerImplementation.NativeMethodInfoPtr_get_Writer_Public_Virtual_New_get_XmlSerializationWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializerImplementation>.NativeClassPtr, 100666838);
		}

		// Token: 0x060018F0 RID: 6384 RVA: 0x000021EC File Offset: 0x000003EC
		public XmlSerializerImplementation(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400147B RID: 5243
		private static readonly IntPtr NativeMethodInfoPtr_get_Writer_Public_Virtual_New_get_XmlSerializationWriter_0;
	}
}
