using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000551 RID: 1361
	public sealed class ExecuteInEditMode : Attribute
	{
		// Token: 0x06001C66 RID: 7270 RVA: 0x00059A28 File Offset: 0x00057C28
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExecuteInEditMode()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExecuteInEditMode>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteInEditMode.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C67 RID: 7271 RVA: 0x00059A73 File Offset: 0x00057C73
		// Note: this type is marked as 'beforefieldinit'.
		static ExecuteInEditMode()
		{
			Il2CppClassPointerStore<ExecuteInEditMode>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "ExecuteInEditMode");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExecuteInEditMode>.NativeClassPtr);
			ExecuteInEditMode.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteInEditMode>.NativeClassPtr, 100665331);
		}

		// Token: 0x06001C68 RID: 7272 RVA: 0x000020D4 File Offset: 0x000002D4
		public ExecuteInEditMode(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040011CD RID: 4557
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
