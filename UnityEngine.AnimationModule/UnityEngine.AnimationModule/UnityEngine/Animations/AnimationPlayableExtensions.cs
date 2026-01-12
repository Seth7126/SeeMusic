using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Reflection;
using UnityEngine.Playables;

namespace UnityEngine.Animations
{
	// Token: 0x0200012C RID: 300
	public static class AnimationPlayableExtensions : Object
	{
		// Token: 0x0600057D RID: 1405 RVA: 0x0000B7A0 File Offset: 0x000099A0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1167398, RefRangeEnd = 1167401, XrefRangeStart = 1167393, XrefRangeEnd = 1167398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetAnimatedProperties<U>(this U playable, AnimationClip clip) where U : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(U).IsValueType)
				{
					U u = playable;
					intPtr = ((u is string) ? IL2CPP.ManagedStringToIl2Cpp(u as string) : IL2CPP.Il2CppObjectBaseToPtr(u as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref playable;
				}
				ptr2 = intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(clip);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(AnimationPlayableExtensions.MethodInfoStoreGeneric_SetAnimatedProperties_Public_Static_Void_U_AnimationClip_0<U>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x0000B840 File Offset: 0x00009A40
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1167403, RefRangeEnd = 1167404, XrefRangeStart = 1167401, XrefRangeEnd = 1167403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetAnimatedPropertiesInternal(ref PlayableHandle playable, AnimationClip animatedProperties)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &playable;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(animatedProperties);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationPlayableExtensions.NativeMethodInfoPtr_SetAnimatedPropertiesInternal_Internal_Static_Void_byref_PlayableHandle_AnimationClip_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x0000B8A0 File Offset: 0x00009AA0
		// Note: this type is marked as 'beforefieldinit'.
		static AnimationPlayableExtensions()
		{
			Il2CppClassPointerStore<AnimationPlayableExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AnimationModule.dll", "UnityEngine.Animations", "AnimationPlayableExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AnimationPlayableExtensions>.NativeClassPtr);
			AnimationPlayableExtensions.NativeMethodInfoPtr_SetAnimatedProperties_Public_Static_Void_U_AnimationClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationPlayableExtensions>.NativeClassPtr, 100663418);
			AnimationPlayableExtensions.NativeMethodInfoPtr_SetAnimatedPropertiesInternal_Internal_Static_Void_byref_PlayableHandle_AnimationClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationPlayableExtensions>.NativeClassPtr, 100663419);
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x00002F64 File Offset: 0x00001164
		public AnimationPlayableExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040001FC RID: 508
		private static readonly IntPtr NativeMethodInfoPtr_SetAnimatedProperties_Public_Static_Void_U_AnimationClip_0;

		// Token: 0x040001FD RID: 509
		private static readonly IntPtr NativeMethodInfoPtr_SetAnimatedPropertiesInternal_Internal_Static_Void_byref_PlayableHandle_AnimationClip_0;

		// Token: 0x0200012D RID: 301
		private sealed class MethodInfoStoreGeneric_SetAnimatedProperties_Public_Static_Void_U_AnimationClip_0<U>
		{
			// Token: 0x040001FE RID: 510
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(AnimationPlayableExtensions.NativeMethodInfoPtr_SetAnimatedProperties_Public_Static_Void_U_AnimationClip_0, Il2CppClassPointerStore<AnimationPlayableExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<U>.NativeClassPtr)) }))));
		}
	}
}
