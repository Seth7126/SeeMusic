using System;
using UnityEngine.Animations;

namespace UnityEngine.Playables
{
	// Token: 0x020001E0 RID: 480
	public static class AnimationPlayableUtilities
	{
		// Token: 0x06000801 RID: 2049 RVA: 0x00005CD9 File Offset: 0x00003ED9
		public static void Play(Animator animator, Playable playable, PlayableGraph graph)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000802 RID: 2050 RVA: 0x00005CD9 File Offset: 0x00003ED9
		public static AnimationClipPlayable PlayClip(Animator animator, AnimationClip clip, out PlayableGraph graph)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000803 RID: 2051 RVA: 0x00005CD9 File Offset: 0x00003ED9
		public static AnimationMixerPlayable PlayMixer(Animator animator, int inputCount, out PlayableGraph graph)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000804 RID: 2052 RVA: 0x00005CD9 File Offset: 0x00003ED9
		public static AnimationLayerMixerPlayable PlayLayerMixer(Animator animator, int inputCount, out PlayableGraph graph)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000805 RID: 2053 RVA: 0x00005CD9 File Offset: 0x00003ED9
		public static AnimatorControllerPlayable PlayAnimatorController(Animator animator, RuntimeAnimatorController controller, out PlayableGraph graph)
		{
			throw new NotSupportedException("Method unstripping failed");
		}
	}
}
