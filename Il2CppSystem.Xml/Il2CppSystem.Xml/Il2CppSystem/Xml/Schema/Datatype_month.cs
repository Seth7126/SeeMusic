using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x02000196 RID: 406
	public class Datatype_month : Datatype_dateTimeBase
	{
		// Token: 0x17000A31 RID: 2609
		// (get) Token: 0x06001EEE RID: 7918 RVA: 0x000A8D14 File Offset: 0x000A6F14
		public unsafe override XmlTypeCode TypeCode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Datatype_month.NativeMethodInfoPtr_get_TypeCode_Public_Virtual_get_XmlTypeCode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001EEF RID: 7919 RVA: 0x000A8D70 File Offset: 0x000A6F70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 526027, XrefRangeEnd = 526031, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Datatype_month()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Datatype_month>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Datatype_month.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001EF0 RID: 7920 RVA: 0x000A8DBC File Offset: 0x000A6FBC
		// Note: this type is marked as 'beforefieldinit'.
		static Datatype_month()
		{
			Il2CppClassPointerStore<Datatype_month>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "Datatype_month");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Datatype_month>.NativeClassPtr);
			Datatype_month.NativeMethodInfoPtr_get_TypeCode_Public_Virtual_get_XmlTypeCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Datatype_month>.NativeClassPtr, 100667493);
			Datatype_month.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Datatype_month>.NativeClassPtr, 100667494);
		}

		// Token: 0x06001EF1 RID: 7921 RVA: 0x000A84F8 File Offset: 0x000A66F8
		public Datatype_month(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001878 RID: 6264
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeCode_Public_Virtual_get_XmlTypeCode_0;

		// Token: 0x04001879 RID: 6265
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;
	}
}
