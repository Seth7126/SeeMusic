using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x02000194 RID: 404
	public class Datatype_monthDay : Datatype_dateTimeBase
	{
		// Token: 0x17000A2F RID: 2607
		// (get) Token: 0x06001EE6 RID: 7910 RVA: 0x000A8B14 File Offset: 0x000A6D14
		public unsafe override XmlTypeCode TypeCode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Datatype_monthDay.NativeMethodInfoPtr_get_TypeCode_Public_Virtual_get_XmlTypeCode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001EE7 RID: 7911 RVA: 0x000A8B70 File Offset: 0x000A6D70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 526019, XrefRangeEnd = 526023, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Datatype_monthDay()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Datatype_monthDay>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Datatype_monthDay.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001EE8 RID: 7912 RVA: 0x000A8BBC File Offset: 0x000A6DBC
		// Note: this type is marked as 'beforefieldinit'.
		static Datatype_monthDay()
		{
			Il2CppClassPointerStore<Datatype_monthDay>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "Datatype_monthDay");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Datatype_monthDay>.NativeClassPtr);
			Datatype_monthDay.NativeMethodInfoPtr_get_TypeCode_Public_Virtual_get_XmlTypeCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Datatype_monthDay>.NativeClassPtr, 100667489);
			Datatype_monthDay.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Datatype_monthDay>.NativeClassPtr, 100667490);
		}

		// Token: 0x06001EE9 RID: 7913 RVA: 0x000A84F8 File Offset: 0x000A66F8
		public Datatype_monthDay(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001874 RID: 6260
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeCode_Public_Virtual_get_XmlTypeCode_0;

		// Token: 0x04001875 RID: 6261
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;
	}
}
