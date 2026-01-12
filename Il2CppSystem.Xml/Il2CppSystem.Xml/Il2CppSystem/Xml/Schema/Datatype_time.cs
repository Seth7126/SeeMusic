using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x02000190 RID: 400
	public class Datatype_time : Datatype_dateTimeBase
	{
		// Token: 0x17000A2B RID: 2603
		// (get) Token: 0x06001ED6 RID: 7894 RVA: 0x000A8714 File Offset: 0x000A6914
		public unsafe override XmlTypeCode TypeCode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Datatype_time.NativeMethodInfoPtr_get_TypeCode_Public_Virtual_get_XmlTypeCode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001ED7 RID: 7895 RVA: 0x000A8770 File Offset: 0x000A6970
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 526003, XrefRangeEnd = 526007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Datatype_time()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Datatype_time>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Datatype_time.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001ED8 RID: 7896 RVA: 0x000A87BC File Offset: 0x000A69BC
		// Note: this type is marked as 'beforefieldinit'.
		static Datatype_time()
		{
			Il2CppClassPointerStore<Datatype_time>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "Datatype_time");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Datatype_time>.NativeClassPtr);
			Datatype_time.NativeMethodInfoPtr_get_TypeCode_Public_Virtual_get_XmlTypeCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Datatype_time>.NativeClassPtr, 100667481);
			Datatype_time.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Datatype_time>.NativeClassPtr, 100667482);
		}

		// Token: 0x06001ED9 RID: 7897 RVA: 0x000A84F8 File Offset: 0x000A66F8
		public Datatype_time(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400186C RID: 6252
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeCode_Public_Virtual_get_XmlTypeCode_0;

		// Token: 0x0400186D RID: 6253
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;
	}
}
