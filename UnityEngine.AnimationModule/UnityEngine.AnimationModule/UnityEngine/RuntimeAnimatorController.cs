using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine
{
	// Token: 0x020000EA RID: 234
	public class RuntimeAnimatorController : Object
	{
		// Token: 0x06000410 RID: 1040 RVA: 0x000087FC File Offset: 0x000069FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1166897, XrefRangeEnd = 1166901, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RuntimeAnimatorController()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RuntimeAnimatorController>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeAnimatorController.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x00008848 File Offset: 0x00006A48
		// Note: this type is marked as 'beforefieldinit'.
		static RuntimeAnimatorController()
		{
			Il2CppClassPointerStore<RuntimeAnimatorController>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AnimationModule.dll", "UnityEngine", "RuntimeAnimatorController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RuntimeAnimatorController>.NativeClassPtr);
			RuntimeAnimatorController.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeAnimatorController>.NativeClassPtr, 100663356);
			RuntimeAnimatorController.get_animationClipsDelegateField = IL2CPP.ResolveICall<RuntimeAnimatorController.get_animationClipsDelegate>("UnityEngine.RuntimeAnimatorController::get_animationClips");
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x000072CE File Offset: 0x000054CE
		public RuntimeAnimatorController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000413 RID: 1043 RVA: 0x0000889C File Offset: 0x00006A9C
		public Il2CppReferenceArray<AnimationClip> animationClips
		{
			get
			{
				IntPtr intPtr = RuntimeAnimatorController.get_animationClipsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<AnimationClip>>(intPtr2) : null;
			}
		}

		// Token: 0x0400017A RID: 378
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x0400017B RID: 379
		private static readonly RuntimeAnimatorController.get_animationClipsDelegate get_animationClipsDelegateField;

		// Token: 0x020000EB RID: 235
		// (Invoke) Token: 0x06000415 RID: 1045
		private delegate IntPtr get_animationClipsDelegate(IntPtr @this);
	}
}
