using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x02000191 RID: 401
	public class Datatype_date : Datatype_dateTimeBase
	{
		// Token: 0x17000A2C RID: 2604
		// (get) Token: 0x06001EDA RID: 7898 RVA: 0x000A8814 File Offset: 0x000A6A14
		public unsafe override XmlTypeCode TypeCode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Datatype_date.NativeMethodInfoPtr_get_TypeCode_Public_Virtual_get_XmlTypeCode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001EDB RID: 7899 RVA: 0x000A8870 File Offset: 0x000A6A70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 526007, XrefRangeEnd = 526011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Datatype_date()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Datatype_date>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Datatype_date.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001EDC RID: 7900 RVA: 0x000A88BC File Offset: 0x000A6ABC
		// Note: this type is marked as 'beforefieldinit'.
		static Datatype_date()
		{
			Il2CppClassPointerStore<Datatype_date>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "Datatype_date");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Datatype_date>.NativeClassPtr);
			Datatype_date.NativeMethodInfoPtr_get_TypeCode_Public_Virtual_get_XmlTypeCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Datatype_date>.NativeClassPtr, 100667483);
			Datatype_date.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Datatype_date>.NativeClassPtr, 100667484);
		}

		// Token: 0x06001EDD RID: 7901 RVA: 0x000A84F8 File Offset: 0x000A66F8
		public Datatype_date(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400186E RID: 6254
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeCode_Public_Virtual_get_XmlTypeCode_0;

		// Token: 0x0400186F RID: 6255
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;
	}
}
