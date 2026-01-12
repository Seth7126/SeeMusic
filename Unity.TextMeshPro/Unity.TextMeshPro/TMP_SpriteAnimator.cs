using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace TMPro
{
	// Token: 0x02000081 RID: 129
	public class TMP_SpriteAnimator : MonoBehaviour
	{
		// Token: 0x06000A9E RID: 2718 RVA: 0x00030024 File Offset: 0x0002E224
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 915402, XrefRangeEnd = 915406, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_SpriteAnimator.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A9F RID: 2719 RVA: 0x00030068 File Offset: 0x0002E268
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_SpriteAnimator.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AA0 RID: 2720 RVA: 0x000300AC File Offset: 0x0002E2AC
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_SpriteAnimator.NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AA1 RID: 2721 RVA: 0x000300F0 File Offset: 0x0002E2F0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 915411, RefRangeEnd = 915413, XrefRangeStart = 915406, XrefRangeEnd = 915411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StopAllAnimations()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_SpriteAnimator.NativeMethodInfoPtr_StopAllAnimations_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AA2 RID: 2722 RVA: 0x00030134 File Offset: 0x0002E334
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 915413, XrefRangeEnd = 915426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DoSpriteAnimation(int currentCharacter, TMP_SpriteAsset spriteAsset, int start, int end, int framerate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref currentCharacter;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(spriteAsset);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref framerate;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_SpriteAnimator.NativeMethodInfoPtr_DoSpriteAnimation_Public_Void_Int32_TMP_SpriteAsset_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AA3 RID: 2723 RVA: 0x000301DC File Offset: 0x0002E3DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 915426, XrefRangeEnd = 915432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator DoSpriteAnimationInternal(int currentCharacter, TMP_SpriteAsset spriteAsset, int start, int end, int framerate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref currentCharacter;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(spriteAsset);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref framerate;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_SpriteAnimator.NativeMethodInfoPtr_DoSpriteAnimationInternal_Private_IEnumerator_Int32_TMP_SpriteAsset_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000AA4 RID: 2724 RVA: 0x00030298 File Offset: 0x0002E498
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 915432, XrefRangeEnd = 915441, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TMP_SpriteAnimator()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TMP_SpriteAnimator>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_SpriteAnimator.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AA5 RID: 2725 RVA: 0x000302E4 File Offset: 0x0002E4E4
		// Note: this type is marked as 'beforefieldinit'.
		static TMP_SpriteAnimator()
		{
			Il2CppClassPointerStore<TMP_SpriteAnimator>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "TMP_SpriteAnimator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_SpriteAnimator>.NativeClassPtr);
			TMP_SpriteAnimator.NativeFieldInfoPtr_m_animations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_SpriteAnimator>.NativeClassPtr, "m_animations");
			TMP_SpriteAnimator.NativeFieldInfoPtr_m_TextComponent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_SpriteAnimator>.NativeClassPtr, "m_TextComponent");
			TMP_SpriteAnimator.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_SpriteAnimator>.NativeClassPtr, 100664324);
			TMP_SpriteAnimator.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_SpriteAnimator>.NativeClassPtr, 100664325);
			TMP_SpriteAnimator.NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_SpriteAnimator>.NativeClassPtr, 100664326);
			TMP_SpriteAnimator.NativeMethodInfoPtr_StopAllAnimations_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_SpriteAnimator>.NativeClassPtr, 100664327);
			TMP_SpriteAnimator.NativeMethodInfoPtr_DoSpriteAnimation_Public_Void_Int32_TMP_SpriteAsset_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_SpriteAnimator>.NativeClassPtr, 100664328);
			TMP_SpriteAnimator.NativeMethodInfoPtr_DoSpriteAnimationInternal_Private_IEnumerator_Int32_TMP_SpriteAsset_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_SpriteAnimator>.NativeClassPtr, 100664329);
			TMP_SpriteAnimator.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_SpriteAnimator>.NativeClassPtr, 100664330);
		}

		// Token: 0x06000AA6 RID: 2726 RVA: 0x000166DB File Offset: 0x000148DB
		public TMP_SpriteAnimator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x06000AA7 RID: 2727 RVA: 0x000303C8 File Offset: 0x0002E5C8
		// (set) Token: 0x06000AA8 RID: 2728 RVA: 0x000303FC File Offset: 0x0002E5FC
		public unsafe Dictionary<int, bool> m_animations
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAnimator.NativeFieldInfoPtr_m_animations);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAnimator.NativeFieldInfoPtr_m_animations), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06000AA9 RID: 2729 RVA: 0x00030424 File Offset: 0x0002E624
		// (set) Token: 0x06000AAA RID: 2730 RVA: 0x00030458 File Offset: 0x0002E658
		public unsafe TMP_Text m_TextComponent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAnimator.NativeFieldInfoPtr_m_TextComponent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_Text>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAnimator.NativeFieldInfoPtr_m_TextComponent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000845 RID: 2117
		private static readonly IntPtr NativeFieldInfoPtr_m_animations;

		// Token: 0x04000846 RID: 2118
		private static readonly IntPtr NativeFieldInfoPtr_m_TextComponent;

		// Token: 0x04000847 RID: 2119
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x04000848 RID: 2120
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x04000849 RID: 2121
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

		// Token: 0x0400084A RID: 2122
		private static readonly IntPtr NativeMethodInfoPtr_StopAllAnimations_Public_Void_0;

		// Token: 0x0400084B RID: 2123
		private static readonly IntPtr NativeMethodInfoPtr_DoSpriteAnimation_Public_Void_Int32_TMP_SpriteAsset_Int32_Int32_Int32_0;

		// Token: 0x0400084C RID: 2124
		private static readonly IntPtr NativeMethodInfoPtr_DoSpriteAnimationInternal_Private_IEnumerator_Int32_TMP_SpriteAsset_Int32_Int32_Int32_0;

		// Token: 0x0400084D RID: 2125
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000082 RID: 130
		[ObfuscatedName("TMPro.TMP_SpriteAnimator/<DoSpriteAnimationInternal>d__7")]
		public sealed class _DoSpriteAnimationInternal_d__7 : global::Il2CppSystem.Object
		{
			// Token: 0x06000AAB RID: 2731 RVA: 0x00030480 File Offset: 0x0002E680
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _DoSpriteAnimationInternal_d__7(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000AAC RID: 2732 RVA: 0x000304E0 File Offset: 0x0002E6E0
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000AAD RID: 2733 RVA: 0x00030524 File Offset: 0x0002E724
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 915341, XrefRangeEnd = 915396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x170003D8 RID: 984
			// (get) Token: 0x06000AAE RID: 2734 RVA: 0x00030574 File Offset: 0x0002E774
			public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000AAF RID: 2735 RVA: 0x000305CC File Offset: 0x0002E7CC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 915396, XrefRangeEnd = 915402, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170003D9 RID: 985
			// (get) Token: 0x06000AB0 RID: 2736 RVA: 0x00030610 File Offset: 0x0002E810
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000AB1 RID: 2737 RVA: 0x00030668 File Offset: 0x0002E868
			// Note: this type is marked as 'beforefieldinit'.
			static _DoSpriteAnimationInternal_d__7()
			{
				Il2CppClassPointerStore<TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TMP_SpriteAnimator>.NativeClassPtr, "<DoSpriteAnimationInternal>d__7");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7>.NativeClassPtr);
				TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7>.NativeClassPtr, "<>1__state");
				TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7>.NativeClassPtr, "<>2__current");
				TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr_field_Public_TMP_SpriteAnimator_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7>.NativeClassPtr, "<>4__this");
				TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr_start = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7>.NativeClassPtr, "start");
				TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr_end = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7>.NativeClassPtr, "end");
				TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr_spriteAsset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7>.NativeClassPtr, "spriteAsset");
				TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr_currentCharacter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7>.NativeClassPtr, "currentCharacter");
				TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr_framerate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7>.NativeClassPtr, "framerate");
				TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr__currentFrame_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7>.NativeClassPtr, "<currentFrame>5__2");
				TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr__charInfo_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7>.NativeClassPtr, "<charInfo>5__3");
				TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr__materialIndex_5__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7>.NativeClassPtr, "<materialIndex>5__4");
				TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr__vertexIndex_5__5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7>.NativeClassPtr, "<vertexIndex>5__5");
				TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr__meshInfo_5__6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7>.NativeClassPtr, "<meshInfo>5__6");
				TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr__baseSpriteScale_5__7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7>.NativeClassPtr, "<baseSpriteScale>5__7");
				TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr__elapsedTime_5__8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7>.NativeClassPtr, "<elapsedTime>5__8");
				TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr__targetTime_5__9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7>.NativeClassPtr, "<targetTime>5__9");
				TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7>.NativeClassPtr, 100664331);
				TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7>.NativeClassPtr, 100664332);
				TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7>.NativeClassPtr, 100664333);
				TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7>.NativeClassPtr, 100664334);
				TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7>.NativeClassPtr, 100664335);
				TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7>.NativeClassPtr, 100664336);
			}

			// Token: 0x06000AB2 RID: 2738 RVA: 0x00002240 File Offset: 0x00000440
			public _DoSpriteAnimationInternal_d__7(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170003C8 RID: 968
			// (get) Token: 0x06000AB3 RID: 2739 RVA: 0x0003084C File Offset: 0x0002EA4C
			// (set) Token: 0x06000AB4 RID: 2740 RVA: 0x00030874 File Offset: 0x0002EA74
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x170003C9 RID: 969
			// (get) Token: 0x06000AB5 RID: 2741 RVA: 0x00030898 File Offset: 0x0002EA98
			// (set) Token: 0x06000AB6 RID: 2742 RVA: 0x000308CC File Offset: 0x0002EACC
			public unsafe global::Il2CppSystem.Object field_Private_Object_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr_field_Private_Object_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170003CA RID: 970
			// (get) Token: 0x06000AB7 RID: 2743 RVA: 0x000308F4 File Offset: 0x0002EAF4
			// (set) Token: 0x06000AB8 RID: 2744 RVA: 0x00030928 File Offset: 0x0002EB28
			public unsafe TMP_SpriteAnimator field_Public_TMP_SpriteAnimator_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr_field_Public_TMP_SpriteAnimator_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_SpriteAnimator>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr_field_Public_TMP_SpriteAnimator_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170003CB RID: 971
			// (get) Token: 0x06000AB9 RID: 2745 RVA: 0x00030950 File Offset: 0x0002EB50
			// (set) Token: 0x06000ABA RID: 2746 RVA: 0x00030978 File Offset: 0x0002EB78
			public unsafe int start
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr_start);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr_start)) = value;
				}
			}

			// Token: 0x170003CC RID: 972
			// (get) Token: 0x06000ABB RID: 2747 RVA: 0x0003099C File Offset: 0x0002EB9C
			// (set) Token: 0x06000ABC RID: 2748 RVA: 0x000309C4 File Offset: 0x0002EBC4
			public unsafe int end
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr_end);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr_end)) = value;
				}
			}

			// Token: 0x170003CD RID: 973
			// (get) Token: 0x06000ABD RID: 2749 RVA: 0x000309E8 File Offset: 0x0002EBE8
			// (set) Token: 0x06000ABE RID: 2750 RVA: 0x00030A1C File Offset: 0x0002EC1C
			public unsafe TMP_SpriteAsset spriteAsset
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr_spriteAsset);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_SpriteAsset>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr_spriteAsset), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170003CE RID: 974
			// (get) Token: 0x06000ABF RID: 2751 RVA: 0x00030A44 File Offset: 0x0002EC44
			// (set) Token: 0x06000AC0 RID: 2752 RVA: 0x00030A6C File Offset: 0x0002EC6C
			public unsafe int currentCharacter
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr_currentCharacter);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr_currentCharacter)) = value;
				}
			}

			// Token: 0x170003CF RID: 975
			// (get) Token: 0x06000AC1 RID: 2753 RVA: 0x00030A90 File Offset: 0x0002EC90
			// (set) Token: 0x06000AC2 RID: 2754 RVA: 0x00030AB8 File Offset: 0x0002ECB8
			public unsafe int framerate
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr_framerate);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr_framerate)) = value;
				}
			}

			// Token: 0x170003D0 RID: 976
			// (get) Token: 0x06000AC3 RID: 2755 RVA: 0x00030ADC File Offset: 0x0002ECDC
			// (set) Token: 0x06000AC4 RID: 2756 RVA: 0x00030B04 File Offset: 0x0002ED04
			public unsafe int _currentFrame_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr__currentFrame_5__2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr__currentFrame_5__2)) = value;
				}
			}

			// Token: 0x170003D1 RID: 977
			// (get) Token: 0x06000AC5 RID: 2757 RVA: 0x00030B28 File Offset: 0x0002ED28
			// (set) Token: 0x06000AC6 RID: 2758 RVA: 0x00030B5A File Offset: 0x0002ED5A
			public TMP_CharacterInfo _charInfo_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr__charInfo_5__3);
					return new TMP_CharacterInfo(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TMP_CharacterInfo>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr__charInfo_5__3), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TMP_CharacterInfo>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170003D2 RID: 978
			// (get) Token: 0x06000AC7 RID: 2759 RVA: 0x00030B90 File Offset: 0x0002ED90
			// (set) Token: 0x06000AC8 RID: 2760 RVA: 0x00030BB8 File Offset: 0x0002EDB8
			public unsafe int _materialIndex_5__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr__materialIndex_5__4);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr__materialIndex_5__4)) = value;
				}
			}

			// Token: 0x170003D3 RID: 979
			// (get) Token: 0x06000AC9 RID: 2761 RVA: 0x00030BDC File Offset: 0x0002EDDC
			// (set) Token: 0x06000ACA RID: 2762 RVA: 0x00030C04 File Offset: 0x0002EE04
			public unsafe int _vertexIndex_5__5
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr__vertexIndex_5__5);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr__vertexIndex_5__5)) = value;
				}
			}

			// Token: 0x170003D4 RID: 980
			// (get) Token: 0x06000ACB RID: 2763 RVA: 0x00030C28 File Offset: 0x0002EE28
			// (set) Token: 0x06000ACC RID: 2764 RVA: 0x00030C5A File Offset: 0x0002EE5A
			public TMP_MeshInfo _meshInfo_5__6
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr__meshInfo_5__6);
					return new TMP_MeshInfo(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TMP_MeshInfo>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr__meshInfo_5__6), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TMP_MeshInfo>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170003D5 RID: 981
			// (get) Token: 0x06000ACD RID: 2765 RVA: 0x00030C90 File Offset: 0x0002EE90
			// (set) Token: 0x06000ACE RID: 2766 RVA: 0x00030CB8 File Offset: 0x0002EEB8
			public unsafe float _baseSpriteScale_5__7
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr__baseSpriteScale_5__7);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr__baseSpriteScale_5__7)) = value;
				}
			}

			// Token: 0x170003D6 RID: 982
			// (get) Token: 0x06000ACF RID: 2767 RVA: 0x00030CDC File Offset: 0x0002EEDC
			// (set) Token: 0x06000AD0 RID: 2768 RVA: 0x00030D04 File Offset: 0x0002EF04
			public unsafe float _elapsedTime_5__8
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr__elapsedTime_5__8);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr__elapsedTime_5__8)) = value;
				}
			}

			// Token: 0x170003D7 RID: 983
			// (get) Token: 0x06000AD1 RID: 2769 RVA: 0x00030D28 File Offset: 0x0002EF28
			// (set) Token: 0x06000AD2 RID: 2770 RVA: 0x00030D50 File Offset: 0x0002EF50
			public unsafe float _targetTime_5__9
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr__targetTime_5__9);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAnimator._DoSpriteAnimationInternal_d__7.NativeFieldInfoPtr__targetTime_5__9)) = value;
				}
			}

			// Token: 0x0400084E RID: 2126
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x0400084F RID: 2127
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

			// Token: 0x04000850 RID: 2128
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_TMP_SpriteAnimator_0;

			// Token: 0x04000851 RID: 2129
			private static readonly IntPtr NativeFieldInfoPtr_start;

			// Token: 0x04000852 RID: 2130
			private static readonly IntPtr NativeFieldInfoPtr_end;

			// Token: 0x04000853 RID: 2131
			private static readonly IntPtr NativeFieldInfoPtr_spriteAsset;

			// Token: 0x04000854 RID: 2132
			private static readonly IntPtr NativeFieldInfoPtr_currentCharacter;

			// Token: 0x04000855 RID: 2133
			private static readonly IntPtr NativeFieldInfoPtr_framerate;

			// Token: 0x04000856 RID: 2134
			private static readonly IntPtr NativeFieldInfoPtr__currentFrame_5__2;

			// Token: 0x04000857 RID: 2135
			private static readonly IntPtr NativeFieldInfoPtr__charInfo_5__3;

			// Token: 0x04000858 RID: 2136
			private static readonly IntPtr NativeFieldInfoPtr__materialIndex_5__4;

			// Token: 0x04000859 RID: 2137
			private static readonly IntPtr NativeFieldInfoPtr__vertexIndex_5__5;

			// Token: 0x0400085A RID: 2138
			private static readonly IntPtr NativeFieldInfoPtr__meshInfo_5__6;

			// Token: 0x0400085B RID: 2139
			private static readonly IntPtr NativeFieldInfoPtr__baseSpriteScale_5__7;

			// Token: 0x0400085C RID: 2140
			private static readonly IntPtr NativeFieldInfoPtr__elapsedTime_5__8;

			// Token: 0x0400085D RID: 2141
			private static readonly IntPtr NativeFieldInfoPtr__targetTime_5__9;

			// Token: 0x0400085E RID: 2142
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x0400085F RID: 2143
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000860 RID: 2144
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04000861 RID: 2145
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04000862 RID: 2146
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000863 RID: 2147
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
