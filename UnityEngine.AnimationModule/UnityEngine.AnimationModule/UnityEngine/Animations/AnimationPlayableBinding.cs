using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine.Playables;

namespace UnityEngine.Animations
{
	// Token: 0x020000EC RID: 236
	public static class AnimationPlayableBinding : Object
	{
		// Token: 0x06000416 RID: 1046 RVA: 0x000088D4 File Offset: 0x00006AD4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1166917, RefRangeEnd = 1166919, XrefRangeStart = 1166901, XrefRangeEnd = 1166917, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PlayableBinding Create(string name, Object key)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(key);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationPlayableBinding.NativeMethodInfoPtr_Create_Public_Static_PlayableBinding_String_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new PlayableBinding(intPtr);
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x00008940 File Offset: 0x00006B40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1166919, XrefRangeEnd = 1166921, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PlayableOutput CreateAnimationOutput(PlayableGraph graph, string name)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref graph;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationPlayableBinding.NativeMethodInfoPtr_CreateAnimationOutput_Private_Static_PlayableOutput_PlayableGraph_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x000089AC File Offset: 0x00006BAC
		// Note: this type is marked as 'beforefieldinit'.
		static AnimationPlayableBinding()
		{
			Il2CppClassPointerStore<AnimationPlayableBinding>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AnimationModule.dll", "UnityEngine.Animations", "AnimationPlayableBinding");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AnimationPlayableBinding>.NativeClassPtr);
			AnimationPlayableBinding.NativeMethodInfoPtr_Create_Public_Static_PlayableBinding_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationPlayableBinding>.NativeClassPtr, 100663357);
			AnimationPlayableBinding.NativeMethodInfoPtr_CreateAnimationOutput_Private_Static_PlayableOutput_PlayableGraph_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationPlayableBinding>.NativeClassPtr, 100663358);
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x00002F64 File Offset: 0x00001164
		public AnimationPlayableBinding(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400017C RID: 380
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_PlayableBinding_String_Object_0;

		// Token: 0x0400017D RID: 381
		private static readonly IntPtr NativeMethodInfoPtr_CreateAnimationOutput_Private_Static_PlayableOutput_PlayableGraph_String_0;
	}
}
