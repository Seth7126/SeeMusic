using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x0200018F RID: 399
	public class Datatype_timeTimeZone : Datatype_dateTimeBase
	{
		// Token: 0x06001ED3 RID: 7891 RVA: 0x000A8690 File Offset: 0x000A6890
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 525999, XrefRangeEnd = 526003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Datatype_timeTimeZone()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Datatype_timeTimeZone>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Datatype_timeTimeZone.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001ED4 RID: 7892 RVA: 0x000A86DB File Offset: 0x000A68DB
		// Note: this type is marked as 'beforefieldinit'.
		static Datatype_timeTimeZone()
		{
			Il2CppClassPointerStore<Datatype_timeTimeZone>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "Datatype_timeTimeZone");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Datatype_timeTimeZone>.NativeClassPtr);
			Datatype_timeTimeZone.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Datatype_timeTimeZone>.NativeClassPtr, 100667480);
		}

		// Token: 0x06001ED5 RID: 7893 RVA: 0x000A84F8 File Offset: 0x000A66F8
		public Datatype_timeTimeZone(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400186B RID: 6251
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;
	}
}
