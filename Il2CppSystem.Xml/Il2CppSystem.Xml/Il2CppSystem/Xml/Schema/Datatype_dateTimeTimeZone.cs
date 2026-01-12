using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x0200018C RID: 396
	public class Datatype_dateTimeTimeZone : Datatype_dateTimeBase
	{
		// Token: 0x06001ECA RID: 7882 RVA: 0x000A8504 File Offset: 0x000A6704
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 525987, XrefRangeEnd = 525991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Datatype_dateTimeTimeZone()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Datatype_dateTimeTimeZone>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Datatype_dateTimeTimeZone.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001ECB RID: 7883 RVA: 0x000A854F File Offset: 0x000A674F
		// Note: this type is marked as 'beforefieldinit'.
		static Datatype_dateTimeTimeZone()
		{
			Il2CppClassPointerStore<Datatype_dateTimeTimeZone>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "Datatype_dateTimeTimeZone");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Datatype_dateTimeTimeZone>.NativeClassPtr);
			Datatype_dateTimeTimeZone.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Datatype_dateTimeTimeZone>.NativeClassPtr, 100667477);
		}

		// Token: 0x06001ECC RID: 7884 RVA: 0x000A84F8 File Offset: 0x000A66F8
		public Datatype_dateTimeTimeZone(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001868 RID: 6248
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;
	}
}
