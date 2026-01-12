using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x02000193 RID: 403
	public class Datatype_year : Datatype_dateTimeBase
	{
		// Token: 0x17000A2E RID: 2606
		// (get) Token: 0x06001EE2 RID: 7906 RVA: 0x000A8A14 File Offset: 0x000A6C14
		public unsafe override XmlTypeCode TypeCode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Datatype_year.NativeMethodInfoPtr_get_TypeCode_Public_Virtual_get_XmlTypeCode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001EE3 RID: 7907 RVA: 0x000A8A70 File Offset: 0x000A6C70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 526015, XrefRangeEnd = 526019, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Datatype_year()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Datatype_year>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Datatype_year.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001EE4 RID: 7908 RVA: 0x000A8ABC File Offset: 0x000A6CBC
		// Note: this type is marked as 'beforefieldinit'.
		static Datatype_year()
		{
			Il2CppClassPointerStore<Datatype_year>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "Datatype_year");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Datatype_year>.NativeClassPtr);
			Datatype_year.NativeMethodInfoPtr_get_TypeCode_Public_Virtual_get_XmlTypeCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Datatype_year>.NativeClassPtr, 100667487);
			Datatype_year.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Datatype_year>.NativeClassPtr, 100667488);
		}

		// Token: 0x06001EE5 RID: 7909 RVA: 0x000A84F8 File Offset: 0x000A66F8
		public Datatype_year(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001872 RID: 6258
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeCode_Public_Virtual_get_XmlTypeCode_0;

		// Token: 0x04001873 RID: 6259
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;
	}
}
