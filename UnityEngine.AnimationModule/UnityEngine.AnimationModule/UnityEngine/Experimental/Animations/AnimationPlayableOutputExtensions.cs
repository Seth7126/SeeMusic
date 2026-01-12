using System;
using Il2CppInterop.Runtime;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace UnityEngine.Experimental.Animations
{
	// Token: 0x020001E2 RID: 482
	public static class AnimationPlayableOutputExtensions
	{
		// Token: 0x06000806 RID: 2054 RVA: 0x0000EEEC File Offset: 0x0000D0EC
		public static AnimationStreamSource GetAnimationStreamSource(AnimationPlayableOutput output)
		{
			return AnimationPlayableOutputExtensions.InternalGetAnimationStreamSource(output.GetHandle());
		}

		// Token: 0x06000807 RID: 2055 RVA: 0x0000EF0A File Offset: 0x0000D10A
		public static void SetAnimationStreamSource(AnimationPlayableOutput output, AnimationStreamSource streamSource)
		{
			AnimationPlayableOutputExtensions.InternalSetAnimationStreamSource(output.GetHandle(), streamSource);
		}

		// Token: 0x06000808 RID: 2056 RVA: 0x0000EF1C File Offset: 0x0000D11C
		public static ushort GetSortingOrder(AnimationPlayableOutput output)
		{
			return (ushort)AnimationPlayableOutputExtensions.InternalGetSortingOrder(output.GetHandle());
		}

		// Token: 0x06000809 RID: 2057 RVA: 0x0000EF3B File Offset: 0x0000D13B
		public static void SetSortingOrder(AnimationPlayableOutput output, ushort sortingOrder)
		{
			AnimationPlayableOutputExtensions.InternalSetSortingOrder(output.GetHandle(), (int)sortingOrder);
		}

		// Token: 0x0600080A RID: 2058 RVA: 0x0000EF4C File Offset: 0x0000D14C
		public static AnimationStreamSource InternalGetAnimationStreamSource(PlayableOutputHandle output)
		{
			return AnimationPlayableOutputExtensions.InternalGetAnimationStreamSource_Injected(ref output);
		}

		// Token: 0x0600080B RID: 2059 RVA: 0x0000EF55 File Offset: 0x0000D155
		public static void InternalSetAnimationStreamSource(PlayableOutputHandle output, AnimationStreamSource streamSource)
		{
			AnimationPlayableOutputExtensions.InternalSetAnimationStreamSource_Injected(ref output, streamSource);
		}

		// Token: 0x0600080C RID: 2060 RVA: 0x0000EF5F File Offset: 0x0000D15F
		public static int InternalGetSortingOrder(PlayableOutputHandle output)
		{
			return AnimationPlayableOutputExtensions.InternalGetSortingOrder_Injected(ref output);
		}

		// Token: 0x0600080D RID: 2061 RVA: 0x0000EF68 File Offset: 0x0000D168
		public static void InternalSetSortingOrder(PlayableOutputHandle output, int sortingOrder)
		{
			AnimationPlayableOutputExtensions.InternalSetSortingOrder_Injected(ref output, sortingOrder);
		}

		// Token: 0x0600080E RID: 2062 RVA: 0x0000EF72 File Offset: 0x0000D172
		public static AnimationStreamSource InternalGetAnimationStreamSource_Injected(ref PlayableOutputHandle output)
		{
			return AnimationPlayableOutputExtensions.InternalGetAnimationStreamSource_InjectedDelegateField(ref output);
		}

		// Token: 0x06000810 RID: 2064 RVA: 0x0000EFC0 File Offset: 0x0000D1C0
		public static void InternalSetAnimationStreamSource_Injected(ref PlayableOutputHandle output, AnimationStreamSource streamSource)
		{
			AnimationPlayableOutputExtensions.InternalSetAnimationStreamSource_InjectedDelegateField(ref output, streamSource);
		}

		// Token: 0x06000811 RID: 2065 RVA: 0x0000EFD4 File Offset: 0x0000D1D4
		public static int InternalGetSortingOrder_Injected(ref PlayableOutputHandle output)
		{
			return AnimationPlayableOutputExtensions.InternalGetSortingOrder_InjectedDelegateField(ref output);
		}

		// Token: 0x06000812 RID: 2066 RVA: 0x0000EFE4 File Offset: 0x0000D1E4
		public static void InternalSetSortingOrder_Injected(ref PlayableOutputHandle output, int sortingOrder)
		{
			AnimationPlayableOutputExtensions.InternalSetSortingOrder_InjectedDelegateField(ref output, sortingOrder);
		}

		// Token: 0x04000397 RID: 919
		private static readonly AnimationPlayableOutputExtensions.InternalGetAnimationStreamSource_InjectedDelegate InternalGetAnimationStreamSource_InjectedDelegateField = IL2CPP.ResolveICall<AnimationPlayableOutputExtensions.InternalGetAnimationStreamSource_InjectedDelegate>("UnityEngine.Experimental.Animations.AnimationPlayableOutputExtensions::InternalGetAnimationStreamSource_Injected");

		// Token: 0x04000398 RID: 920
		private static readonly AnimationPlayableOutputExtensions.InternalSetAnimationStreamSource_InjectedDelegate InternalSetAnimationStreamSource_InjectedDelegateField = IL2CPP.ResolveICall<AnimationPlayableOutputExtensions.InternalSetAnimationStreamSource_InjectedDelegate>("UnityEngine.Experimental.Animations.AnimationPlayableOutputExtensions::InternalSetAnimationStreamSource_Injected");

		// Token: 0x04000399 RID: 921
		private static readonly AnimationPlayableOutputExtensions.InternalGetSortingOrder_InjectedDelegate InternalGetSortingOrder_InjectedDelegateField = IL2CPP.ResolveICall<AnimationPlayableOutputExtensions.InternalGetSortingOrder_InjectedDelegate>("UnityEngine.Experimental.Animations.AnimationPlayableOutputExtensions::InternalGetSortingOrder_Injected");

		// Token: 0x0400039A RID: 922
		private static readonly AnimationPlayableOutputExtensions.InternalSetSortingOrder_InjectedDelegate InternalSetSortingOrder_InjectedDelegateField = IL2CPP.ResolveICall<AnimationPlayableOutputExtensions.InternalSetSortingOrder_InjectedDelegate>("UnityEngine.Experimental.Animations.AnimationPlayableOutputExtensions::InternalSetSortingOrder_Injected");

		// Token: 0x020001E3 RID: 483
		// (Invoke) Token: 0x06000814 RID: 2068
		private delegate AnimationStreamSource InternalGetAnimationStreamSource_InjectedDelegate(IntPtr output);

		// Token: 0x020001E4 RID: 484
		// (Invoke) Token: 0x06000816 RID: 2070
		private delegate void InternalSetAnimationStreamSource_InjectedDelegate(IntPtr output, AnimationStreamSource streamSource);

		// Token: 0x020001E5 RID: 485
		// (Invoke) Token: 0x06000818 RID: 2072
		private delegate int InternalGetSortingOrder_InjectedDelegate(IntPtr output);

		// Token: 0x020001E6 RID: 486
		// (Invoke) Token: 0x0600081A RID: 2074
		private delegate void InternalSetSortingOrder_InjectedDelegate(IntPtr output, int sortingOrder);
	}
}
