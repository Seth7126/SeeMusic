using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine.Events;

namespace Crosstales.FB
{
	// Token: 0x0200005C RID: 92
	[Serializable]
	public class OnOpenFilesCompleted : UnityEvent<bool, string, string>
	{
		// Token: 0x06000568 RID: 1384 RVA: 0x0001A868 File Offset: 0x00018A68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1034787, XrefRangeEnd = 1034790, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OnOpenFilesCompleted()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OnOpenFilesCompleted>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OnOpenFilesCompleted.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x0001A8B3 File Offset: 0x00018AB3
		// Note: this type is marked as 'beforefieldinit'.
		static OnOpenFilesCompleted()
		{
			Il2CppClassPointerStore<OnOpenFilesCompleted>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Crosstales.FB", "OnOpenFilesCompleted");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OnOpenFilesCompleted>.NativeClassPtr);
			OnOpenFilesCompleted.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OnOpenFilesCompleted>.NativeClassPtr, 100663890);
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x0001A8EC File Offset: 0x00018AEC
		public OnOpenFilesCompleted(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040003E0 RID: 992
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
