using System;
using System.Collections.Generic;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine
{
	// Token: 0x020000BC RID: 188
	public class AnimatorOverrideController : RuntimeAnimatorController
	{
		// Token: 0x06000314 RID: 788 RVA: 0x00006B9C File Offset: 0x00004D9C
		[CallerCount(0)]
		public unsafe static void OnInvalidateOverrideController(AnimatorOverrideController controller)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(controller);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimatorOverrideController.NativeMethodInfoPtr_OnInvalidateOverrideController_Internal_Static_Void_AnimatorOverrideController_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000315 RID: 789 RVA: 0x00006BE8 File Offset: 0x00004DE8
		// Note: this type is marked as 'beforefieldinit'.
		static AnimatorOverrideController()
		{
			Il2CppClassPointerStore<AnimatorOverrideController>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AnimationModule.dll", "UnityEngine", "AnimatorOverrideController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AnimatorOverrideController>.NativeClassPtr);
			AnimatorOverrideController.NativeFieldInfoPtr_OnOverrideControllerDirty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimatorOverrideController>.NativeClassPtr, "OnOverrideControllerDirty");
			AnimatorOverrideController.NativeMethodInfoPtr_OnInvalidateOverrideController_Internal_Static_Void_AnimatorOverrideController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimatorOverrideController>.NativeClassPtr, 100663343);
			AnimatorOverrideController.Internal_CreateDelegateField = IL2CPP.ResolveICall<AnimatorOverrideController.Internal_CreateDelegate>("UnityEngine.AnimatorOverrideController::Internal_Create");
			AnimatorOverrideController.get_runtimeAnimatorControllerDelegateField = IL2CPP.ResolveICall<AnimatorOverrideController.get_runtimeAnimatorControllerDelegate>("UnityEngine.AnimatorOverrideController::get_runtimeAnimatorController");
			AnimatorOverrideController.set_runtimeAnimatorControllerDelegateField = IL2CPP.ResolveICall<AnimatorOverrideController.set_runtimeAnimatorControllerDelegate>("UnityEngine.AnimatorOverrideController::set_runtimeAnimatorController");
			AnimatorOverrideController.Internal_GetClipByNameDelegateField = IL2CPP.ResolveICall<AnimatorOverrideController.Internal_GetClipByNameDelegate>("UnityEngine.AnimatorOverrideController::Internal_GetClipByName");
			AnimatorOverrideController.Internal_SetClipByNameDelegateField = IL2CPP.ResolveICall<AnimatorOverrideController.Internal_SetClipByNameDelegate>("UnityEngine.AnimatorOverrideController::Internal_SetClipByName");
			AnimatorOverrideController.GetClipDelegateField = IL2CPP.ResolveICall<AnimatorOverrideController.GetClipDelegate>("UnityEngine.AnimatorOverrideController::GetClip");
			AnimatorOverrideController.SetClipDelegateField = IL2CPP.ResolveICall<AnimatorOverrideController.SetClipDelegate>("UnityEngine.AnimatorOverrideController::SetClip");
			AnimatorOverrideController.SendNotificationDelegateField = IL2CPP.ResolveICall<AnimatorOverrideController.SendNotificationDelegate>("UnityEngine.AnimatorOverrideController::SendNotification");
			AnimatorOverrideController.GetOriginalClipDelegateField = IL2CPP.ResolveICall<AnimatorOverrideController.GetOriginalClipDelegate>("UnityEngine.AnimatorOverrideController::GetOriginalClip");
			AnimatorOverrideController.GetOverrideClipDelegateField = IL2CPP.ResolveICall<AnimatorOverrideController.GetOverrideClipDelegate>("UnityEngine.AnimatorOverrideController::GetOverrideClip");
			AnimatorOverrideController.get_overridesCountDelegateField = IL2CPP.ResolveICall<AnimatorOverrideController.get_overridesCountDelegate>("UnityEngine.AnimatorOverrideController::get_overridesCount");
			AnimatorOverrideController.PerformOverrideClipListCleanupDelegateField = IL2CPP.ResolveICall<AnimatorOverrideController.PerformOverrideClipListCleanupDelegate>("UnityEngine.AnimatorOverrideController::PerformOverrideClipListCleanup");
		}

		// Token: 0x06000316 RID: 790 RVA: 0x00006CF4 File Offset: 0x00004EF4
		public AnimatorOverrideController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000317 RID: 791 RVA: 0x00006D00 File Offset: 0x00004F00
		// (set) Token: 0x06000318 RID: 792 RVA: 0x00006D34 File Offset: 0x00004F34
		public unsafe AnimatorOverrideController.OnOverrideControllerDirtyCallback OnOverrideControllerDirty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimatorOverrideController.NativeFieldInfoPtr_OnOverrideControllerDirty);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimatorOverrideController.OnOverrideControllerDirtyCallback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimatorOverrideController.NativeFieldInfoPtr_OnOverrideControllerDirty), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x06000319 RID: 793 RVA: 0x00006D59 File Offset: 0x00004F59
		public static void Internal_Create(AnimatorOverrideController self, RuntimeAnimatorController controller)
		{
			AnimatorOverrideController.Internal_CreateDelegateField(IL2CPP.Il2CppObjectBaseToPtr(self), IL2CPP.Il2CppObjectBaseToPtr(controller));
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600031A RID: 794 RVA: 0x00006D78 File Offset: 0x00004F78
		// (set) Token: 0x0600031B RID: 795 RVA: 0x00006DAD File Offset: 0x00004FAD
		public RuntimeAnimatorController runtimeAnimatorController
		{
			get
			{
				IntPtr intPtr = AnimatorOverrideController.get_runtimeAnimatorControllerDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RuntimeAnimatorController>(intPtr2) : null;
			}
			set
			{
				AnimatorOverrideController.set_runtimeAnimatorControllerDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700007F RID: 127
		public AnimationClip this[string name]
		{
			get
			{
				return this.Internal_GetClipByName(name, true);
			}
			set
			{
				this.Internal_SetClipByName(name, value);
			}
		}

		// Token: 0x0600031E RID: 798 RVA: 0x00006DF0 File Offset: 0x00004FF0
		public AnimationClip Internal_GetClipByName(string name, bool returnEffectiveClip)
		{
			IntPtr intPtr = AnimatorOverrideController.Internal_GetClipByNameDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(name), returnEffectiveClip);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationClip>(intPtr2) : null;
		}

		// Token: 0x0600031F RID: 799 RVA: 0x00006E32 File Offset: 0x00005032
		public void Internal_SetClipByName(string name, AnimationClip clip)
		{
			AnimatorOverrideController.Internal_SetClipByNameDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(name), IL2CPP.Il2CppObjectBaseToPtr(clip));
		}

		// Token: 0x17000080 RID: 128
		public AnimationClip this[AnimationClip clip]
		{
			get
			{
				return this.GetClip(clip, true);
			}
			set
			{
				this.SetClip(clip, value, true);
			}
		}

		// Token: 0x06000322 RID: 802 RVA: 0x00006E80 File Offset: 0x00005080
		public AnimationClip GetClip(AnimationClip originalClip, bool returnEffectiveClip)
		{
			IntPtr intPtr = AnimatorOverrideController.GetClipDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(originalClip), returnEffectiveClip);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationClip>(intPtr2) : null;
		}

		// Token: 0x06000323 RID: 803 RVA: 0x00006EC2 File Offset: 0x000050C2
		public void SetClip(AnimationClip originalClip, AnimationClip overrideClip, bool notify)
		{
			AnimatorOverrideController.SetClipDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(originalClip), IL2CPP.Il2CppObjectBaseToPtr(overrideClip), notify);
		}

		// Token: 0x06000324 RID: 804 RVA: 0x00006EEA File Offset: 0x000050EA
		public void SendNotification()
		{
			AnimatorOverrideController.SendNotificationDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000325 RID: 805 RVA: 0x00006EFC File Offset: 0x000050FC
		public AnimationClip GetOriginalClip(int index)
		{
			IntPtr intPtr = AnimatorOverrideController.GetOriginalClipDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationClip>(intPtr2) : null;
		}

		// Token: 0x06000326 RID: 806 RVA: 0x00006F38 File Offset: 0x00005138
		public AnimationClip GetOverrideClip(AnimationClip originalClip)
		{
			IntPtr intPtr = AnimatorOverrideController.GetOverrideClipDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(originalClip));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationClip>(intPtr2) : null;
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000327 RID: 807 RVA: 0x00006F76 File Offset: 0x00005176
		public int overridesCount
		{
			get
			{
				return AnimatorOverrideController.get_overridesCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x06000328 RID: 808 RVA: 0x00005CD9 File Offset: 0x00003ED9
		public void GetOverrides(List<KeyValuePair<AnimationClip, AnimationClip>> overrides)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000329 RID: 809 RVA: 0x00005CD9 File Offset: 0x00003ED9
		public void ApplyOverrides(IList<KeyValuePair<AnimationClip, AnimationClip>> overrides)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x0600032A RID: 810 RVA: 0x00005CD9 File Offset: 0x00003ED9
		// (set) Token: 0x0600032B RID: 811 RVA: 0x00005CD9 File Offset: 0x00003ED9
		public Il2CppReferenceArray<AnimationClipPair> clips
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x0600032C RID: 812 RVA: 0x00006F88 File Offset: 0x00005188
		public void PerformOverrideClipListCleanup()
		{
			AnimatorOverrideController.PerformOverrideClipListCleanupDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x04000118 RID: 280
		private static readonly IntPtr NativeFieldInfoPtr_OnOverrideControllerDirty;

		// Token: 0x04000119 RID: 281
		private static readonly IntPtr NativeMethodInfoPtr_OnInvalidateOverrideController_Internal_Static_Void_AnimatorOverrideController_0;

		// Token: 0x0400011A RID: 282
		private static readonly AnimatorOverrideController.Internal_CreateDelegate Internal_CreateDelegateField;

		// Token: 0x0400011B RID: 283
		private static readonly AnimatorOverrideController.get_runtimeAnimatorControllerDelegate get_runtimeAnimatorControllerDelegateField;

		// Token: 0x0400011C RID: 284
		private static readonly AnimatorOverrideController.set_runtimeAnimatorControllerDelegate set_runtimeAnimatorControllerDelegateField;

		// Token: 0x0400011D RID: 285
		private static readonly AnimatorOverrideController.Internal_GetClipByNameDelegate Internal_GetClipByNameDelegateField;

		// Token: 0x0400011E RID: 286
		private static readonly AnimatorOverrideController.Internal_SetClipByNameDelegate Internal_SetClipByNameDelegateField;

		// Token: 0x0400011F RID: 287
		private static readonly AnimatorOverrideController.GetClipDelegate GetClipDelegateField;

		// Token: 0x04000120 RID: 288
		private static readonly AnimatorOverrideController.SetClipDelegate SetClipDelegateField;

		// Token: 0x04000121 RID: 289
		private static readonly AnimatorOverrideController.SendNotificationDelegate SendNotificationDelegateField;

		// Token: 0x04000122 RID: 290
		private static readonly AnimatorOverrideController.GetOriginalClipDelegate GetOriginalClipDelegateField;

		// Token: 0x04000123 RID: 291
		private static readonly AnimatorOverrideController.GetOverrideClipDelegate GetOverrideClipDelegateField;

		// Token: 0x04000124 RID: 292
		private static readonly AnimatorOverrideController.get_overridesCountDelegate get_overridesCountDelegateField;

		// Token: 0x04000125 RID: 293
		private static readonly AnimatorOverrideController.PerformOverrideClipListCleanupDelegate PerformOverrideClipListCleanupDelegateField;

		// Token: 0x020000BD RID: 189
		public sealed class OnOverrideControllerDirtyCallback : MulticastDelegate
		{
			// Token: 0x0600032D RID: 813 RVA: 0x00006F9C File Offset: 0x0000519C
			[CallerCount(1182)]
			[CachedScanResults(RefRangeStart = 159423, RefRangeEnd = 160605, XrefRangeStart = 159423, XrefRangeEnd = 160605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnOverrideControllerDirtyCallback(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AnimatorOverrideController.OnOverrideControllerDirtyCallback>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimatorOverrideController.OnOverrideControllerDirtyCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600032E RID: 814 RVA: 0x00007014 File Offset: 0x00005214
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Invoke()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimatorOverrideController.OnOverrideControllerDirtyCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600032F RID: 815 RVA: 0x00007056 File Offset: 0x00005256
			// Note: this type is marked as 'beforefieldinit'.
			static OnOverrideControllerDirtyCallback()
			{
				Il2CppClassPointerStore<AnimatorOverrideController.OnOverrideControllerDirtyCallback>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AnimatorOverrideController>.NativeClassPtr, "OnOverrideControllerDirtyCallback");
				AnimatorOverrideController.OnOverrideControllerDirtyCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimatorOverrideController.OnOverrideControllerDirtyCallback>.NativeClassPtr, 100663344);
				AnimatorOverrideController.OnOverrideControllerDirtyCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimatorOverrideController.OnOverrideControllerDirtyCallback>.NativeClassPtr, 100663345);
			}

			// Token: 0x06000330 RID: 816 RVA: 0x00007094 File Offset: 0x00005294
			public OnOverrideControllerDirtyCallback(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000331 RID: 817 RVA: 0x0000709D File Offset: 0x0000529D
			public static implicit operator AnimatorOverrideController.OnOverrideControllerDirtyCallback(Action A_0)
			{
				return DelegateSupport.ConvertDelegate<AnimatorOverrideController.OnOverrideControllerDirtyCallback>(A_0);
			}

			// Token: 0x06000332 RID: 818 RVA: 0x000070A5 File Offset: 0x000052A5
			public static AnimatorOverrideController.OnOverrideControllerDirtyCallback operator +(AnimatorOverrideController.OnOverrideControllerDirtyCallback A_0, AnimatorOverrideController.OnOverrideControllerDirtyCallback A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<AnimatorOverrideController.OnOverrideControllerDirtyCallback>();
			}

			// Token: 0x06000333 RID: 819 RVA: 0x000070B3 File Offset: 0x000052B3
			public static AnimatorOverrideController.OnOverrideControllerDirtyCallback operator -(AnimatorOverrideController.OnOverrideControllerDirtyCallback A_0, AnimatorOverrideController.OnOverrideControllerDirtyCallback A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<AnimatorOverrideController.OnOverrideControllerDirtyCallback>();
				}
				return delegate2;
			}

			// Token: 0x04000126 RID: 294
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000127 RID: 295
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0;
		}

		// Token: 0x020000BE RID: 190
		// (Invoke) Token: 0x06000335 RID: 821
		private delegate void Internal_CreateDelegate(IntPtr self, IntPtr controller);

		// Token: 0x020000BF RID: 191
		// (Invoke) Token: 0x06000337 RID: 823
		private delegate IntPtr get_runtimeAnimatorControllerDelegate(IntPtr @this);

		// Token: 0x020000C0 RID: 192
		// (Invoke) Token: 0x06000339 RID: 825
		private delegate void set_runtimeAnimatorControllerDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020000C1 RID: 193
		// (Invoke) Token: 0x0600033B RID: 827
		private delegate IntPtr Internal_GetClipByNameDelegate(IntPtr @this, IntPtr name, bool returnEffectiveClip);

		// Token: 0x020000C2 RID: 194
		// (Invoke) Token: 0x0600033D RID: 829
		private delegate void Internal_SetClipByNameDelegate(IntPtr @this, IntPtr name, IntPtr clip);

		// Token: 0x020000C3 RID: 195
		// (Invoke) Token: 0x0600033F RID: 831
		private delegate IntPtr GetClipDelegate(IntPtr @this, IntPtr originalClip, bool returnEffectiveClip);

		// Token: 0x020000C4 RID: 196
		// (Invoke) Token: 0x06000341 RID: 833
		private delegate void SetClipDelegate(IntPtr @this, IntPtr originalClip, IntPtr overrideClip, bool notify);

		// Token: 0x020000C5 RID: 197
		// (Invoke) Token: 0x06000343 RID: 835
		private delegate void SendNotificationDelegate(IntPtr @this);

		// Token: 0x020000C6 RID: 198
		// (Invoke) Token: 0x06000345 RID: 837
		private delegate IntPtr GetOriginalClipDelegate(IntPtr @this, int index);

		// Token: 0x020000C7 RID: 199
		// (Invoke) Token: 0x06000347 RID: 839
		private delegate IntPtr GetOverrideClipDelegate(IntPtr @this, IntPtr originalClip);

		// Token: 0x020000C8 RID: 200
		// (Invoke) Token: 0x06000349 RID: 841
		private delegate int get_overridesCountDelegate(IntPtr @this);

		// Token: 0x020000C9 RID: 201
		// (Invoke) Token: 0x0600034B RID: 843
		private delegate void PerformOverrideClipListCleanupDelegate(IntPtr @this);
	}
}
