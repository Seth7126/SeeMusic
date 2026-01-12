using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x02000155 RID: 341
	[Serializable]
	public class ThreadStaticAttribute : Attribute
	{
		// Token: 0x0600112A RID: 4394 RVA: 0x00067A7C File Offset: 0x00065C7C
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ThreadStaticAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ThreadStaticAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadStaticAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600112B RID: 4395 RVA: 0x00067AC7 File Offset: 0x00065CC7
		// Note: this type is marked as 'beforefieldinit'.
		static ThreadStaticAttribute()
		{
			Il2CppClassPointerStore<ThreadStaticAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "ThreadStaticAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ThreadStaticAttribute>.NativeClassPtr);
			ThreadStaticAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadStaticAttribute>.NativeClassPtr, 100665959);
		}

		// Token: 0x0600112C RID: 4396 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public ThreadStaticAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000F9B RID: 3995
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
