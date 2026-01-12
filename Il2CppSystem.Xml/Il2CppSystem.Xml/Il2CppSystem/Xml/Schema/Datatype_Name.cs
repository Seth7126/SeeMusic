using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x020001A1 RID: 417
	public class Datatype_Name : Datatype_token
	{
		// Token: 0x17000A5F RID: 2655
		// (get) Token: 0x06001F50 RID: 8016 RVA: 0x000AAED4 File Offset: 0x000A90D4
		public unsafe override XmlTypeCode TypeCode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Datatype_Name.NativeMethodInfoPtr_get_TypeCode_Public_Virtual_get_XmlTypeCode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001F51 RID: 8017 RVA: 0x000AAF30 File Offset: 0x000A9130
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Datatype_Name()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Datatype_Name>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Datatype_Name.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F52 RID: 8018 RVA: 0x000AAF7C File Offset: 0x000A917C
		// Note: this type is marked as 'beforefieldinit'.
		static Datatype_Name()
		{
			Il2CppClassPointerStore<Datatype_Name>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "Datatype_Name");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Datatype_Name>.NativeClassPtr);
			Datatype_Name.NativeMethodInfoPtr_get_TypeCode_Public_Virtual_get_XmlTypeCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Datatype_Name>.NativeClassPtr, 100667557);
			Datatype_Name.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Datatype_Name>.NativeClassPtr, 100667558);
		}

		// Token: 0x06001F53 RID: 8019 RVA: 0x000AAD58 File Offset: 0x000A8F58
		public Datatype_Name(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040018BC RID: 6332
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeCode_Public_Virtual_get_XmlTypeCode_0;

		// Token: 0x040018BD RID: 6333
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
