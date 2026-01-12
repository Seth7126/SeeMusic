using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Xml.Schema;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x020000FA RID: 250
	public class IXmlSerializable : Il2CppObjectBase
	{
		// Token: 0x06001508 RID: 5384 RVA: 0x00076D68 File Offset: 0x00074F68
		[CallerCount(0)]
		public unsafe virtual XmlSchema GetSchema()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IXmlSerializable.NativeMethodInfoPtr_GetSchema_Public_Abstract_Virtual_New_XmlSchema_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchema>(intPtr3) : null;
		}

		// Token: 0x06001509 RID: 5385 RVA: 0x00076DCC File Offset: 0x00074FCC
		[CallerCount(0)]
		public unsafe virtual void ReadXml(XmlReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IXmlSerializable.NativeMethodInfoPtr_ReadXml_Public_Abstract_Virtual_New_Void_XmlReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600150A RID: 5386 RVA: 0x00076E30 File Offset: 0x00075030
		[CallerCount(0)]
		public unsafe virtual void WriteXml(XmlWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IXmlSerializable.NativeMethodInfoPtr_WriteXml_Public_Abstract_Virtual_New_Void_XmlWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600150B RID: 5387 RVA: 0x00076E94 File Offset: 0x00075094
		// Note: this type is marked as 'beforefieldinit'.
		static IXmlSerializable()
		{
			Il2CppClassPointerStore<IXmlSerializable>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "IXmlSerializable");
			IXmlSerializable.NativeMethodInfoPtr_GetSchema_Public_Abstract_Virtual_New_XmlSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IXmlSerializable>.NativeClassPtr, 100666356);
			IXmlSerializable.NativeMethodInfoPtr_ReadXml_Public_Abstract_Virtual_New_Void_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IXmlSerializable>.NativeClassPtr, 100666357);
			IXmlSerializable.NativeMethodInfoPtr_WriteXml_Public_Abstract_Virtual_New_Void_XmlWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IXmlSerializable>.NativeClassPtr, 100666358);
		}

		// Token: 0x0600150C RID: 5388 RVA: 0x0000F896 File Offset: 0x0000DA96
		public IXmlSerializable(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040011D0 RID: 4560
		private static readonly IntPtr NativeMethodInfoPtr_GetSchema_Public_Abstract_Virtual_New_XmlSchema_0;

		// Token: 0x040011D1 RID: 4561
		private static readonly IntPtr NativeMethodInfoPtr_ReadXml_Public_Abstract_Virtual_New_Void_XmlReader_0;

		// Token: 0x040011D2 RID: 4562
		private static readonly IntPtr NativeMethodInfoPtr_WriteXml_Public_Abstract_Virtual_New_Void_XmlWriter_0;
	}
}
