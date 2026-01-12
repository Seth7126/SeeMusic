using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x0200019F RID: 415
	public class Datatype_language : Datatype_token
	{
		// Token: 0x17000A5C RID: 2652
		// (get) Token: 0x06001F47 RID: 8007 RVA: 0x000AAC58 File Offset: 0x000A8E58
		public unsafe override XmlTypeCode TypeCode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Datatype_language.NativeMethodInfoPtr_get_TypeCode_Public_Virtual_get_XmlTypeCode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001F48 RID: 8008 RVA: 0x000AACB4 File Offset: 0x000A8EB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Datatype_language()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Datatype_language>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Datatype_language.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F49 RID: 8009 RVA: 0x000AAD00 File Offset: 0x000A8F00
		// Note: this type is marked as 'beforefieldinit'.
		static Datatype_language()
		{
			Il2CppClassPointerStore<Datatype_language>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "Datatype_language");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Datatype_language>.NativeClassPtr);
			Datatype_language.NativeMethodInfoPtr_get_TypeCode_Public_Virtual_get_XmlTypeCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Datatype_language>.NativeClassPtr, 100667552);
			Datatype_language.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Datatype_language>.NativeClassPtr, 100667553);
		}

		// Token: 0x06001F4A RID: 8010 RVA: 0x000AAD58 File Offset: 0x000A8F58
		public Datatype_language(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040018B7 RID: 6327
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeCode_Public_Virtual_get_XmlTypeCode_0;

		// Token: 0x040018B8 RID: 6328
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
