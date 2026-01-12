using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x0200018B RID: 395
	public class Datatype_dateTimeNoTimeZone : Datatype_dateTimeBase
	{
		// Token: 0x06001EC7 RID: 7879 RVA: 0x000A8474 File Offset: 0x000A6674
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 525983, XrefRangeEnd = 525987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Datatype_dateTimeNoTimeZone()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Datatype_dateTimeNoTimeZone>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Datatype_dateTimeNoTimeZone.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001EC8 RID: 7880 RVA: 0x000A84BF File Offset: 0x000A66BF
		// Note: this type is marked as 'beforefieldinit'.
		static Datatype_dateTimeNoTimeZone()
		{
			Il2CppClassPointerStore<Datatype_dateTimeNoTimeZone>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "Datatype_dateTimeNoTimeZone");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Datatype_dateTimeNoTimeZone>.NativeClassPtr);
			Datatype_dateTimeNoTimeZone.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Datatype_dateTimeNoTimeZone>.NativeClassPtr, 100667476);
		}

		// Token: 0x06001EC9 RID: 7881 RVA: 0x000A84F8 File Offset: 0x000A66F8
		public Datatype_dateTimeNoTimeZone(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001867 RID: 6247
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;
	}
}
