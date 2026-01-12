using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace UnityEngine
{
	// Token: 0x02000196 RID: 406
	public sealed class Animation : Behaviour
	{
		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x0600072C RID: 1836 RVA: 0x0000E214 File Offset: 0x0000C414
		// (set) Token: 0x0600072E RID: 1838 RVA: 0x0000E466 File Offset: 0x0000C666
		public AnimationClip clip
		{
			get
			{
				IntPtr intPtr = Animation.get_clipDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationClip>(intPtr2) : null;
			}
			set
			{
				Animation.set_clipDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x0600072F RID: 1839 RVA: 0x0000E481 File Offset: 0x0000C681
		// (set) Token: 0x06000730 RID: 1840 RVA: 0x0000E493 File Offset: 0x0000C693
		public bool playAutomatically
		{
			get
			{
				return Animation.get_playAutomaticallyDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Animation.set_playAutomaticallyDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000731 RID: 1841 RVA: 0x0000E4A9 File Offset: 0x0000C6A9
		// (set) Token: 0x06000732 RID: 1842 RVA: 0x0000E4BB File Offset: 0x0000C6BB
		public WrapMode wrapMode
		{
			get
			{
				return Animation.get_wrapModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Animation.set_wrapModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x06000733 RID: 1843 RVA: 0x0000E4D1 File Offset: 0x0000C6D1
		public void Stop()
		{
			Animation.StopDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x0000E4E3 File Offset: 0x0000C6E3
		public void Stop(string name)
		{
			this.StopNamed(name);
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x0000E4EE File Offset: 0x0000C6EE
		public void StopNamed(string name)
		{
			Animation.StopNamedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(name));
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x0000E509 File Offset: 0x0000C709
		public void Rewind()
		{
			Animation.RewindDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x0000E51B File Offset: 0x0000C71B
		public void Rewind(string name)
		{
			this.RewindNamed(name);
		}

		// Token: 0x06000738 RID: 1848 RVA: 0x0000E526 File Offset: 0x0000C726
		public void RewindNamed(string name)
		{
			Animation.RewindNamedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(name));
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x0000E541 File Offset: 0x0000C741
		public void Sample()
		{
			Animation.SampleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x0600073A RID: 1850 RVA: 0x0000E553 File Offset: 0x0000C753
		public bool isPlaying
		{
			get
			{
				return Animation.get_isPlayingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x0600073B RID: 1851 RVA: 0x0000E565 File Offset: 0x0000C765
		public bool IsPlaying(string name)
		{
			return Animation.IsPlayingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(name));
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x0600073C RID: 1852 RVA: 0x0000E580 File Offset: 0x0000C780
		public AnimationState Item
		{
			get
			{
				return this.GetState(name);
			}
		}

		// Token: 0x0600073D RID: 1853 RVA: 0x0000E59C File Offset: 0x0000C79C
		public bool Play()
		{
			return this.Play(PlayMode.StopSameLayer);
		}

		// Token: 0x0600073E RID: 1854 RVA: 0x0000E5B8 File Offset: 0x0000C7B8
		public bool Play(PlayMode mode)
		{
			return this.PlayDefaultAnimation(mode);
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x0000E5D1 File Offset: 0x0000C7D1
		public bool PlayDefaultAnimation(PlayMode mode)
		{
			return Animation.PlayDefaultAnimationDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), mode);
		}

		// Token: 0x06000740 RID: 1856 RVA: 0x0000E5E8 File Offset: 0x0000C7E8
		public bool Play(string animation)
		{
			return this.Play(animation, PlayMode.StopSameLayer);
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x0000E602 File Offset: 0x0000C802
		public bool Play(string animation, PlayMode mode)
		{
			return Animation.PlayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(animation), mode);
		}

		// Token: 0x06000742 RID: 1858 RVA: 0x0000E621 File Offset: 0x0000C821
		public void CrossFade(string animation)
		{
			this.CrossFade(animation, 0.3f);
		}

		// Token: 0x06000743 RID: 1859 RVA: 0x0000E631 File Offset: 0x0000C831
		public void CrossFade(string animation, float fadeLength)
		{
			this.CrossFade(animation, fadeLength, PlayMode.StopSameLayer);
		}

		// Token: 0x06000744 RID: 1860 RVA: 0x0000E63E File Offset: 0x0000C83E
		public void CrossFade(string animation, float fadeLength, PlayMode mode)
		{
			Animation.CrossFadeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(animation), fadeLength, mode);
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x0000E661 File Offset: 0x0000C861
		public void Blend(string animation)
		{
			this.Blend(animation, 1f);
		}

		// Token: 0x06000746 RID: 1862 RVA: 0x0000E671 File Offset: 0x0000C871
		public void Blend(string animation, float targetWeight)
		{
			this.Blend(animation, targetWeight, 0.3f);
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x0000E682 File Offset: 0x0000C882
		public void Blend(string animation, float targetWeight, float fadeLength)
		{
			Animation.BlendDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(animation), targetWeight, fadeLength);
		}

		// Token: 0x06000748 RID: 1864 RVA: 0x0000E6A8 File Offset: 0x0000C8A8
		public AnimationState CrossFadeQueued(string animation)
		{
			return this.CrossFadeQueued(animation, 0.3f);
		}

		// Token: 0x06000749 RID: 1865 RVA: 0x0000E6C8 File Offset: 0x0000C8C8
		public AnimationState CrossFadeQueued(string animation, float fadeLength)
		{
			return this.CrossFadeQueued(animation, fadeLength, QueueMode.CompleteOthers);
		}

		// Token: 0x0600074A RID: 1866 RVA: 0x0000E6E4 File Offset: 0x0000C8E4
		public AnimationState CrossFadeQueued(string animation, float fadeLength, QueueMode queue)
		{
			return this.CrossFadeQueued(animation, fadeLength, queue, PlayMode.StopSameLayer);
		}

		// Token: 0x0600074B RID: 1867 RVA: 0x0000E700 File Offset: 0x0000C900
		public AnimationState CrossFadeQueued(string animation, float fadeLength, QueueMode queue, PlayMode mode)
		{
			IntPtr intPtr = Animation.CrossFadeQueuedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(animation), fadeLength, queue, mode);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationState>(intPtr2) : null;
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x0000E74C File Offset: 0x0000C94C
		public AnimationState PlayQueued(string animation)
		{
			return this.PlayQueued(animation, QueueMode.CompleteOthers);
		}

		// Token: 0x0600074D RID: 1869 RVA: 0x0000E768 File Offset: 0x0000C968
		public AnimationState PlayQueued(string animation, QueueMode queue)
		{
			return this.PlayQueued(animation, queue, PlayMode.StopSameLayer);
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x0000E784 File Offset: 0x0000C984
		public AnimationState PlayQueued(string animation, QueueMode queue, PlayMode mode)
		{
			IntPtr intPtr = Animation.PlayQueuedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(animation), queue, mode);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationState>(intPtr2) : null;
		}

		// Token: 0x0600074F RID: 1871 RVA: 0x0000E7CA File Offset: 0x0000C9CA
		public void AddClip(AnimationClip clip, string newName)
		{
			this.AddClip(clip, newName, int.MinValue, int.MaxValue);
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x0000E7E0 File Offset: 0x0000C9E0
		public void AddClip(AnimationClip clip, string newName, int firstFrame, int lastFrame)
		{
			this.AddClip(clip, newName, firstFrame, lastFrame, false);
		}

		// Token: 0x06000751 RID: 1873 RVA: 0x0000E7F0 File Offset: 0x0000C9F0
		public void AddClip(AnimationClip clip, string newName, int firstFrame, int lastFrame, bool addLoopFrame)
		{
			Animation.AddClipDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(clip), IL2CPP.ManagedStringToIl2Cpp(newName), firstFrame, lastFrame, addLoopFrame);
		}

		// Token: 0x06000752 RID: 1874 RVA: 0x0000E820 File Offset: 0x0000CA20
		public void RemoveClip(AnimationClip clip)
		{
			Animation.RemoveClipDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(clip));
		}

		// Token: 0x06000753 RID: 1875 RVA: 0x0000E83B File Offset: 0x0000CA3B
		public void RemoveClip(string clipName)
		{
			this.RemoveClipNamed(clipName);
		}

		// Token: 0x06000754 RID: 1876 RVA: 0x0000E846 File Offset: 0x0000CA46
		public void RemoveClipNamed(string clipName)
		{
			Animation.RemoveClipNamedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(clipName));
		}

		// Token: 0x06000755 RID: 1877 RVA: 0x0000E861 File Offset: 0x0000CA61
		public int GetClipCount()
		{
			return Animation.GetClipCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000756 RID: 1878 RVA: 0x0000E874 File Offset: 0x0000CA74
		public bool Play(AnimationPlayMode mode)
		{
			return this.PlayDefaultAnimation((PlayMode)mode);
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x0000E890 File Offset: 0x0000CA90
		public bool Play(string animation, AnimationPlayMode mode)
		{
			return this.Play(animation, (PlayMode)mode);
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x0000E8AA File Offset: 0x0000CAAA
		public void SyncLayer(int layer)
		{
			Animation.SyncLayerDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), layer);
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x0000E8C0 File Offset: 0x0000CAC0
		public IEnumerator GetEnumerator()
		{
			return new Animation.Enumerator(this);
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x0000E8D8 File Offset: 0x0000CAD8
		public AnimationState GetState(string name)
		{
			IntPtr intPtr = Animation.GetStateDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(name));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationState>(intPtr2) : null;
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x0000E918 File Offset: 0x0000CB18
		public AnimationState GetStateAtIndex(int index)
		{
			IntPtr intPtr = Animation.GetStateAtIndexDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationState>(intPtr2) : null;
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x0000E951 File Offset: 0x0000CB51
		public int GetStateCount()
		{
			return Animation.GetStateCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x0000E964 File Offset: 0x0000CB64
		public AnimationClip GetClip(string name)
		{
			AnimationState state = this.GetState(name);
			bool flag = state;
			AnimationClip animationClip;
			if (flag)
			{
				animationClip = state.clip;
			}
			else
			{
				animationClip = null;
			}
			return animationClip;
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x0600075E RID: 1886 RVA: 0x0000E992 File Offset: 0x0000CB92
		// (set) Token: 0x0600075F RID: 1887 RVA: 0x0000E9A4 File Offset: 0x0000CBA4
		public bool animatePhysics
		{
			get
			{
				return Animation.get_animatePhysicsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Animation.set_animatePhysicsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000760 RID: 1888 RVA: 0x0000E9BA File Offset: 0x0000CBBA
		// (set) Token: 0x06000761 RID: 1889 RVA: 0x0000E9CC File Offset: 0x0000CBCC
		public bool animateOnlyIfVisible
		{
			get
			{
				return Animation.get_animateOnlyIfVisibleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Animation.set_animateOnlyIfVisibleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000762 RID: 1890 RVA: 0x0000E9E2 File Offset: 0x0000CBE2
		// (set) Token: 0x06000763 RID: 1891 RVA: 0x0000E9F4 File Offset: 0x0000CBF4
		public AnimationCullingType cullingType
		{
			get
			{
				return Animation.get_cullingTypeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Animation.set_cullingTypeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000764 RID: 1892 RVA: 0x0000EA0C File Offset: 0x0000CC0C
		// (set) Token: 0x06000765 RID: 1893 RVA: 0x0000EA22 File Offset: 0x0000CC22
		public Bounds localBounds
		{
			get
			{
				Bounds bounds;
				this.get_localBounds_Injected(out bounds);
				return bounds;
			}
			set
			{
				this.set_localBounds_Injected(ref value);
			}
		}

		// Token: 0x06000766 RID: 1894 RVA: 0x0000EA2C File Offset: 0x0000CC2C
		public void get_localBounds_Injected(out Bounds ret)
		{
			Animation.get_localBounds_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000767 RID: 1895 RVA: 0x0000EA42 File Offset: 0x0000CC42
		public void set_localBounds_Injected(ref Bounds value)
		{
			Animation.set_localBounds_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x0400032F RID: 815
		private static readonly Animation.get_clipDelegate get_clipDelegateField = IL2CPP.ResolveICall<Animation.get_clipDelegate>("UnityEngine.Animation::get_clip");

		// Token: 0x04000330 RID: 816
		private static readonly Animation.set_clipDelegate set_clipDelegateField = IL2CPP.ResolveICall<Animation.set_clipDelegate>("UnityEngine.Animation::set_clip");

		// Token: 0x04000331 RID: 817
		private static readonly Animation.get_playAutomaticallyDelegate get_playAutomaticallyDelegateField = IL2CPP.ResolveICall<Animation.get_playAutomaticallyDelegate>("UnityEngine.Animation::get_playAutomatically");

		// Token: 0x04000332 RID: 818
		private static readonly Animation.set_playAutomaticallyDelegate set_playAutomaticallyDelegateField = IL2CPP.ResolveICall<Animation.set_playAutomaticallyDelegate>("UnityEngine.Animation::set_playAutomatically");

		// Token: 0x04000333 RID: 819
		private static readonly Animation.get_wrapModeDelegate get_wrapModeDelegateField = IL2CPP.ResolveICall<Animation.get_wrapModeDelegate>("UnityEngine.Animation::get_wrapMode");

		// Token: 0x04000334 RID: 820
		private static readonly Animation.set_wrapModeDelegate set_wrapModeDelegateField = IL2CPP.ResolveICall<Animation.set_wrapModeDelegate>("UnityEngine.Animation::set_wrapMode");

		// Token: 0x04000335 RID: 821
		private static readonly Animation.StopDelegate StopDelegateField = IL2CPP.ResolveICall<Animation.StopDelegate>("UnityEngine.Animation::Stop");

		// Token: 0x04000336 RID: 822
		private static readonly Animation.StopNamedDelegate StopNamedDelegateField = IL2CPP.ResolveICall<Animation.StopNamedDelegate>("UnityEngine.Animation::StopNamed");

		// Token: 0x04000337 RID: 823
		private static readonly Animation.RewindDelegate RewindDelegateField = IL2CPP.ResolveICall<Animation.RewindDelegate>("UnityEngine.Animation::Rewind");

		// Token: 0x04000338 RID: 824
		private static readonly Animation.RewindNamedDelegate RewindNamedDelegateField = IL2CPP.ResolveICall<Animation.RewindNamedDelegate>("UnityEngine.Animation::RewindNamed");

		// Token: 0x04000339 RID: 825
		private static readonly Animation.SampleDelegate SampleDelegateField = IL2CPP.ResolveICall<Animation.SampleDelegate>("UnityEngine.Animation::Sample");

		// Token: 0x0400033A RID: 826
		private static readonly Animation.get_isPlayingDelegate get_isPlayingDelegateField = IL2CPP.ResolveICall<Animation.get_isPlayingDelegate>("UnityEngine.Animation::get_isPlaying");

		// Token: 0x0400033B RID: 827
		private static readonly Animation.IsPlayingDelegate IsPlayingDelegateField = IL2CPP.ResolveICall<Animation.IsPlayingDelegate>("UnityEngine.Animation::IsPlaying");

		// Token: 0x0400033C RID: 828
		private static readonly Animation.PlayDefaultAnimationDelegate PlayDefaultAnimationDelegateField = IL2CPP.ResolveICall<Animation.PlayDefaultAnimationDelegate>("UnityEngine.Animation::PlayDefaultAnimation");

		// Token: 0x0400033D RID: 829
		private static readonly Animation.PlayDelegate PlayDelegateField = IL2CPP.ResolveICall<Animation.PlayDelegate>("UnityEngine.Animation::Play");

		// Token: 0x0400033E RID: 830
		private static readonly Animation.CrossFadeDelegate CrossFadeDelegateField = IL2CPP.ResolveICall<Animation.CrossFadeDelegate>("UnityEngine.Animation::CrossFade");

		// Token: 0x0400033F RID: 831
		private static readonly Animation.BlendDelegate BlendDelegateField = IL2CPP.ResolveICall<Animation.BlendDelegate>("UnityEngine.Animation::Blend");

		// Token: 0x04000340 RID: 832
		private static readonly Animation.CrossFadeQueuedDelegate CrossFadeQueuedDelegateField = IL2CPP.ResolveICall<Animation.CrossFadeQueuedDelegate>("UnityEngine.Animation::CrossFadeQueued");

		// Token: 0x04000341 RID: 833
		private static readonly Animation.PlayQueuedDelegate PlayQueuedDelegateField = IL2CPP.ResolveICall<Animation.PlayQueuedDelegate>("UnityEngine.Animation::PlayQueued");

		// Token: 0x04000342 RID: 834
		private static readonly Animation.AddClipDelegate AddClipDelegateField = IL2CPP.ResolveICall<Animation.AddClipDelegate>("UnityEngine.Animation::AddClip");

		// Token: 0x04000343 RID: 835
		private static readonly Animation.RemoveClipDelegate RemoveClipDelegateField = IL2CPP.ResolveICall<Animation.RemoveClipDelegate>("UnityEngine.Animation::RemoveClip");

		// Token: 0x04000344 RID: 836
		private static readonly Animation.RemoveClipNamedDelegate RemoveClipNamedDelegateField = IL2CPP.ResolveICall<Animation.RemoveClipNamedDelegate>("UnityEngine.Animation::RemoveClipNamed");

		// Token: 0x04000345 RID: 837
		private static readonly Animation.GetClipCountDelegate GetClipCountDelegateField = IL2CPP.ResolveICall<Animation.GetClipCountDelegate>("UnityEngine.Animation::GetClipCount");

		// Token: 0x04000346 RID: 838
		private static readonly Animation.SyncLayerDelegate SyncLayerDelegateField = IL2CPP.ResolveICall<Animation.SyncLayerDelegate>("UnityEngine.Animation::SyncLayer");

		// Token: 0x04000347 RID: 839
		private static readonly Animation.GetStateDelegate GetStateDelegateField = IL2CPP.ResolveICall<Animation.GetStateDelegate>("UnityEngine.Animation::GetState");

		// Token: 0x04000348 RID: 840
		private static readonly Animation.GetStateAtIndexDelegate GetStateAtIndexDelegateField = IL2CPP.ResolveICall<Animation.GetStateAtIndexDelegate>("UnityEngine.Animation::GetStateAtIndex");

		// Token: 0x04000349 RID: 841
		private static readonly Animation.GetStateCountDelegate GetStateCountDelegateField = IL2CPP.ResolveICall<Animation.GetStateCountDelegate>("UnityEngine.Animation::GetStateCount");

		// Token: 0x0400034A RID: 842
		private static readonly Animation.get_animatePhysicsDelegate get_animatePhysicsDelegateField = IL2CPP.ResolveICall<Animation.get_animatePhysicsDelegate>("UnityEngine.Animation::get_animatePhysics");

		// Token: 0x0400034B RID: 843
		private static readonly Animation.set_animatePhysicsDelegate set_animatePhysicsDelegateField = IL2CPP.ResolveICall<Animation.set_animatePhysicsDelegate>("UnityEngine.Animation::set_animatePhysics");

		// Token: 0x0400034C RID: 844
		private static readonly Animation.get_animateOnlyIfVisibleDelegate get_animateOnlyIfVisibleDelegateField = IL2CPP.ResolveICall<Animation.get_animateOnlyIfVisibleDelegate>("UnityEngine.Animation::get_animateOnlyIfVisible");

		// Token: 0x0400034D RID: 845
		private static readonly Animation.set_animateOnlyIfVisibleDelegate set_animateOnlyIfVisibleDelegateField = IL2CPP.ResolveICall<Animation.set_animateOnlyIfVisibleDelegate>("UnityEngine.Animation::set_animateOnlyIfVisible");

		// Token: 0x0400034E RID: 846
		private static readonly Animation.get_cullingTypeDelegate get_cullingTypeDelegateField = IL2CPP.ResolveICall<Animation.get_cullingTypeDelegate>("UnityEngine.Animation::get_cullingType");

		// Token: 0x0400034F RID: 847
		private static readonly Animation.set_cullingTypeDelegate set_cullingTypeDelegateField = IL2CPP.ResolveICall<Animation.set_cullingTypeDelegate>("UnityEngine.Animation::set_cullingType");

		// Token: 0x04000350 RID: 848
		private static readonly Animation.get_localBounds_InjectedDelegate get_localBounds_InjectedDelegateField = IL2CPP.ResolveICall<Animation.get_localBounds_InjectedDelegate>("UnityEngine.Animation::get_localBounds_Injected");

		// Token: 0x04000351 RID: 849
		private static readonly Animation.set_localBounds_InjectedDelegate set_localBounds_InjectedDelegateField = IL2CPP.ResolveICall<Animation.set_localBounds_InjectedDelegate>("UnityEngine.Animation::set_localBounds_Injected");

		// Token: 0x02000197 RID: 407
		public sealed class Enumerator
		{
		}

		// Token: 0x02000198 RID: 408
		// (Invoke) Token: 0x06000769 RID: 1897
		private delegate IntPtr get_clipDelegate(IntPtr @this);

		// Token: 0x02000199 RID: 409
		// (Invoke) Token: 0x0600076B RID: 1899
		private delegate void set_clipDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200019A RID: 410
		// (Invoke) Token: 0x0600076D RID: 1901
		private delegate bool get_playAutomaticallyDelegate(IntPtr @this);

		// Token: 0x0200019B RID: 411
		// (Invoke) Token: 0x0600076F RID: 1903
		private delegate void set_playAutomaticallyDelegate(IntPtr @this, bool value);

		// Token: 0x0200019C RID: 412
		// (Invoke) Token: 0x06000771 RID: 1905
		private delegate WrapMode get_wrapModeDelegate(IntPtr @this);

		// Token: 0x0200019D RID: 413
		// (Invoke) Token: 0x06000773 RID: 1907
		private delegate void set_wrapModeDelegate(IntPtr @this, WrapMode value);

		// Token: 0x0200019E RID: 414
		// (Invoke) Token: 0x06000775 RID: 1909
		private delegate void StopDelegate(IntPtr @this);

		// Token: 0x0200019F RID: 415
		// (Invoke) Token: 0x06000777 RID: 1911
		private delegate void StopNamedDelegate(IntPtr @this, IntPtr name);

		// Token: 0x020001A0 RID: 416
		// (Invoke) Token: 0x06000779 RID: 1913
		private delegate void RewindDelegate(IntPtr @this);

		// Token: 0x020001A1 RID: 417
		// (Invoke) Token: 0x0600077B RID: 1915
		private delegate void RewindNamedDelegate(IntPtr @this, IntPtr name);

		// Token: 0x020001A2 RID: 418
		// (Invoke) Token: 0x0600077D RID: 1917
		private delegate void SampleDelegate(IntPtr @this);

		// Token: 0x020001A3 RID: 419
		// (Invoke) Token: 0x0600077F RID: 1919
		private delegate bool get_isPlayingDelegate(IntPtr @this);

		// Token: 0x020001A4 RID: 420
		// (Invoke) Token: 0x06000781 RID: 1921
		private delegate bool IsPlayingDelegate(IntPtr @this, IntPtr name);

		// Token: 0x020001A5 RID: 421
		// (Invoke) Token: 0x06000783 RID: 1923
		private delegate bool PlayDefaultAnimationDelegate(IntPtr @this, PlayMode mode);

		// Token: 0x020001A6 RID: 422
		// (Invoke) Token: 0x06000785 RID: 1925
		private delegate bool PlayDelegate(IntPtr @this, IntPtr animation, PlayMode mode);

		// Token: 0x020001A7 RID: 423
		// (Invoke) Token: 0x06000787 RID: 1927
		private delegate void CrossFadeDelegate(IntPtr @this, IntPtr animation, float fadeLength, PlayMode mode);

		// Token: 0x020001A8 RID: 424
		// (Invoke) Token: 0x06000789 RID: 1929
		private delegate void BlendDelegate(IntPtr @this, IntPtr animation, float targetWeight, float fadeLength);

		// Token: 0x020001A9 RID: 425
		// (Invoke) Token: 0x0600078B RID: 1931
		private delegate IntPtr CrossFadeQueuedDelegate(IntPtr @this, IntPtr animation, float fadeLength, QueueMode queue, PlayMode mode);

		// Token: 0x020001AA RID: 426
		// (Invoke) Token: 0x0600078D RID: 1933
		private delegate IntPtr PlayQueuedDelegate(IntPtr @this, IntPtr animation, QueueMode queue, PlayMode mode);

		// Token: 0x020001AB RID: 427
		// (Invoke) Token: 0x0600078F RID: 1935
		private delegate void AddClipDelegate(IntPtr @this, IntPtr clip, IntPtr newName, int firstFrame, int lastFrame, bool addLoopFrame);

		// Token: 0x020001AC RID: 428
		// (Invoke) Token: 0x06000791 RID: 1937
		private delegate void RemoveClipDelegate(IntPtr @this, IntPtr clip);

		// Token: 0x020001AD RID: 429
		// (Invoke) Token: 0x06000793 RID: 1939
		private delegate void RemoveClipNamedDelegate(IntPtr @this, IntPtr clipName);

		// Token: 0x020001AE RID: 430
		// (Invoke) Token: 0x06000795 RID: 1941
		private delegate int GetClipCountDelegate(IntPtr @this);

		// Token: 0x020001AF RID: 431
		// (Invoke) Token: 0x06000797 RID: 1943
		private delegate void SyncLayerDelegate(IntPtr @this, int layer);

		// Token: 0x020001B0 RID: 432
		// (Invoke) Token: 0x06000799 RID: 1945
		private delegate IntPtr GetStateDelegate(IntPtr @this, IntPtr name);

		// Token: 0x020001B1 RID: 433
		// (Invoke) Token: 0x0600079B RID: 1947
		private delegate IntPtr GetStateAtIndexDelegate(IntPtr @this, int index);

		// Token: 0x020001B2 RID: 434
		// (Invoke) Token: 0x0600079D RID: 1949
		private delegate int GetStateCountDelegate(IntPtr @this);

		// Token: 0x020001B3 RID: 435
		// (Invoke) Token: 0x0600079F RID: 1951
		private delegate bool get_animatePhysicsDelegate(IntPtr @this);

		// Token: 0x020001B4 RID: 436
		// (Invoke) Token: 0x060007A1 RID: 1953
		private delegate void set_animatePhysicsDelegate(IntPtr @this, bool value);

		// Token: 0x020001B5 RID: 437
		// (Invoke) Token: 0x060007A3 RID: 1955
		private delegate bool get_animateOnlyIfVisibleDelegate(IntPtr @this);

		// Token: 0x020001B6 RID: 438
		// (Invoke) Token: 0x060007A5 RID: 1957
		private delegate void set_animateOnlyIfVisibleDelegate(IntPtr @this, bool value);

		// Token: 0x020001B7 RID: 439
		// (Invoke) Token: 0x060007A7 RID: 1959
		private delegate AnimationCullingType get_cullingTypeDelegate(IntPtr @this);

		// Token: 0x020001B8 RID: 440
		// (Invoke) Token: 0x060007A9 RID: 1961
		private delegate void set_cullingTypeDelegate(IntPtr @this, AnimationCullingType value);

		// Token: 0x020001B9 RID: 441
		// (Invoke) Token: 0x060007AB RID: 1963
		private delegate void get_localBounds_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020001BA RID: 442
		// (Invoke) Token: 0x060007AD RID: 1965
		private delegate void set_localBounds_InjectedDelegate(IntPtr @this, IntPtr value);
	}
}
