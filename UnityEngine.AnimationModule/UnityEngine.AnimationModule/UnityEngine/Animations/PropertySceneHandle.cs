using System;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Animations
{
	// Token: 0x02000221 RID: 545
	public struct PropertySceneHandle
	{
		// Token: 0x06000928 RID: 2344 RVA: 0x00010460 File Offset: 0x0000E660
		public bool IsValid(AnimationStream stream)
		{
			return this.IsValidInternal(ref stream);
		}

		// Token: 0x06000929 RID: 2345 RVA: 0x0001047C File Offset: 0x0000E67C
		public bool IsValidInternal(ref AnimationStream stream)
		{
			return stream.isValid && this.createdByNative && this.hasHandleIndex && this.HasValidTransform(ref stream);
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x0600092A RID: 2346 RVA: 0x000104B0 File Offset: 0x0000E6B0
		public bool createdByNative
		{
			get
			{
				return this.valid > 0U;
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x0600092B RID: 2347 RVA: 0x000104CC File Offset: 0x0000E6CC
		public bool hasHandleIndex
		{
			get
			{
				return this.handleIndex != -1;
			}
		}

		// Token: 0x0600092C RID: 2348 RVA: 0x000104EA File Offset: 0x0000E6EA
		public void Resolve(AnimationStream stream)
		{
			this.CheckIsValid(ref stream);
			this.ResolveInternal(ref stream);
		}

		// Token: 0x0600092D RID: 2349 RVA: 0x00010500 File Offset: 0x0000E700
		public bool IsResolved(AnimationStream stream)
		{
			return this.IsValidInternal(ref stream) && this.IsBound(ref stream);
		}

		// Token: 0x0600092E RID: 2350 RVA: 0x00010528 File Offset: 0x0000E728
		public void CheckIsValid(ref AnimationStream stream)
		{
			stream.CheckIsValid();
			bool flag = !this.createdByNative || !this.hasHandleIndex;
			if (flag)
			{
				throw new InvalidOperationException("The PropertySceneHandle is invalid. Please use proper function to create the handle.");
			}
			bool flag2 = !this.HasValidTransform(ref stream);
			if (flag2)
			{
				throw new NullReferenceException("The transform is invalid.");
			}
		}

		// Token: 0x0600092F RID: 2351 RVA: 0x0001057C File Offset: 0x0000E77C
		public float GetFloat(AnimationStream stream)
		{
			this.CheckIsValid(ref stream);
			return this.GetFloatInternal(ref stream);
		}

		// Token: 0x06000930 RID: 2352 RVA: 0x0000633C File Offset: 0x0000453C
		public void SetFloat(AnimationStream stream, float value)
		{
		}

		// Token: 0x06000931 RID: 2353 RVA: 0x000105A0 File Offset: 0x0000E7A0
		public int GetInt(AnimationStream stream)
		{
			this.CheckIsValid(ref stream);
			return this.GetIntInternal(ref stream);
		}

		// Token: 0x06000932 RID: 2354 RVA: 0x0000633C File Offset: 0x0000453C
		public void SetInt(AnimationStream stream, int value)
		{
		}

		// Token: 0x06000933 RID: 2355 RVA: 0x000105C4 File Offset: 0x0000E7C4
		public bool GetBool(AnimationStream stream)
		{
			this.CheckIsValid(ref stream);
			return this.GetBoolInternal(ref stream);
		}

		// Token: 0x06000934 RID: 2356 RVA: 0x0000633C File Offset: 0x0000453C
		public void SetBool(AnimationStream stream, bool value)
		{
		}

		// Token: 0x06000935 RID: 2357 RVA: 0x000105E7 File Offset: 0x0000E7E7
		public bool HasValidTransform(ref AnimationStream stream)
		{
			return PropertySceneHandle.HasValidTransform_Injected(ref this, ref stream);
		}

		// Token: 0x06000936 RID: 2358 RVA: 0x000105F0 File Offset: 0x0000E7F0
		public bool IsBound(ref AnimationStream stream)
		{
			return PropertySceneHandle.IsBound_Injected(ref this, ref stream);
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x000105F9 File Offset: 0x0000E7F9
		public void ResolveInternal(ref AnimationStream stream)
		{
			PropertySceneHandle.ResolveInternal_Injected(ref this, ref stream);
		}

		// Token: 0x06000938 RID: 2360 RVA: 0x00010602 File Offset: 0x0000E802
		public float GetFloatInternal(ref AnimationStream stream)
		{
			return PropertySceneHandle.GetFloatInternal_Injected(ref this, ref stream);
		}

		// Token: 0x06000939 RID: 2361 RVA: 0x0001060B File Offset: 0x0000E80B
		public int GetIntInternal(ref AnimationStream stream)
		{
			return PropertySceneHandle.GetIntInternal_Injected(ref this, ref stream);
		}

		// Token: 0x0600093A RID: 2362 RVA: 0x00010614 File Offset: 0x0000E814
		public bool GetBoolInternal(ref AnimationStream stream)
		{
			return PropertySceneHandle.GetBoolInternal_Injected(ref this, ref stream);
		}

		// Token: 0x0600093B RID: 2363 RVA: 0x0001061D File Offset: 0x0000E81D
		public static bool HasValidTransform_Injected(ref PropertySceneHandle _unity_self, ref AnimationStream stream)
		{
			return PropertySceneHandle.HasValidTransform_InjectedDelegateField(ref _unity_self, ref stream);
		}

		// Token: 0x0600093D RID: 2365 RVA: 0x0001069B File Offset: 0x0000E89B
		public static bool IsBound_Injected(ref PropertySceneHandle _unity_self, ref AnimationStream stream)
		{
			return PropertySceneHandle.IsBound_InjectedDelegateField(ref _unity_self, ref stream);
		}

		// Token: 0x0600093E RID: 2366 RVA: 0x000106AF File Offset: 0x0000E8AF
		public static void ResolveInternal_Injected(ref PropertySceneHandle _unity_self, ref AnimationStream stream)
		{
			PropertySceneHandle.ResolveInternal_InjectedDelegateField(ref _unity_self, ref stream);
		}

		// Token: 0x0600093F RID: 2367 RVA: 0x000106C3 File Offset: 0x0000E8C3
		public static float GetFloatInternal_Injected(ref PropertySceneHandle _unity_self, ref AnimationStream stream)
		{
			return PropertySceneHandle.GetFloatInternal_InjectedDelegateField(ref _unity_self, ref stream);
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x000106D7 File Offset: 0x0000E8D7
		public static int GetIntInternal_Injected(ref PropertySceneHandle _unity_self, ref AnimationStream stream)
		{
			return PropertySceneHandle.GetIntInternal_InjectedDelegateField(ref _unity_self, ref stream);
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x000106EB File Offset: 0x0000E8EB
		public static bool GetBoolInternal_Injected(ref PropertySceneHandle _unity_self, ref AnimationStream stream)
		{
			return PropertySceneHandle.GetBoolInternal_InjectedDelegateField(ref _unity_self, ref stream);
		}

		// Token: 0x040003E1 RID: 993
		public uint valid;

		// Token: 0x040003E2 RID: 994
		public int handleIndex;

		// Token: 0x040003E3 RID: 995
		private static readonly PropertySceneHandle.HasValidTransform_InjectedDelegate HasValidTransform_InjectedDelegateField = IL2CPP.ResolveICall<PropertySceneHandle.HasValidTransform_InjectedDelegate>("UnityEngine.Animations.PropertySceneHandle::HasValidTransform_Injected");

		// Token: 0x040003E4 RID: 996
		private static readonly PropertySceneHandle.IsBound_InjectedDelegate IsBound_InjectedDelegateField = IL2CPP.ResolveICall<PropertySceneHandle.IsBound_InjectedDelegate>("UnityEngine.Animations.PropertySceneHandle::IsBound_Injected");

		// Token: 0x040003E5 RID: 997
		private static readonly PropertySceneHandle.ResolveInternal_InjectedDelegate ResolveInternal_InjectedDelegateField = IL2CPP.ResolveICall<PropertySceneHandle.ResolveInternal_InjectedDelegate>("UnityEngine.Animations.PropertySceneHandle::ResolveInternal_Injected");

		// Token: 0x040003E6 RID: 998
		private static readonly PropertySceneHandle.GetFloatInternal_InjectedDelegate GetFloatInternal_InjectedDelegateField = IL2CPP.ResolveICall<PropertySceneHandle.GetFloatInternal_InjectedDelegate>("UnityEngine.Animations.PropertySceneHandle::GetFloatInternal_Injected");

		// Token: 0x040003E7 RID: 999
		private static readonly PropertySceneHandle.GetIntInternal_InjectedDelegate GetIntInternal_InjectedDelegateField = IL2CPP.ResolveICall<PropertySceneHandle.GetIntInternal_InjectedDelegate>("UnityEngine.Animations.PropertySceneHandle::GetIntInternal_Injected");

		// Token: 0x040003E8 RID: 1000
		private static readonly PropertySceneHandle.GetBoolInternal_InjectedDelegate GetBoolInternal_InjectedDelegateField = IL2CPP.ResolveICall<PropertySceneHandle.GetBoolInternal_InjectedDelegate>("UnityEngine.Animations.PropertySceneHandle::GetBoolInternal_Injected");

		// Token: 0x02000222 RID: 546
		// (Invoke) Token: 0x06000943 RID: 2371
		private delegate bool HasValidTransform_InjectedDelegate(IntPtr _unity_self, IntPtr stream);

		// Token: 0x02000223 RID: 547
		// (Invoke) Token: 0x06000945 RID: 2373
		private delegate bool IsBound_InjectedDelegate(IntPtr _unity_self, IntPtr stream);

		// Token: 0x02000224 RID: 548
		// (Invoke) Token: 0x06000947 RID: 2375
		private delegate void ResolveInternal_InjectedDelegate(IntPtr _unity_self, IntPtr stream);

		// Token: 0x02000225 RID: 549
		// (Invoke) Token: 0x06000949 RID: 2377
		private delegate float GetFloatInternal_InjectedDelegate(IntPtr _unity_self, IntPtr stream);

		// Token: 0x02000226 RID: 550
		// (Invoke) Token: 0x0600094B RID: 2379
		private delegate int GetIntInternal_InjectedDelegate(IntPtr _unity_self, IntPtr stream);

		// Token: 0x02000227 RID: 551
		// (Invoke) Token: 0x0600094D RID: 2381
		private delegate bool GetBoolInternal_InjectedDelegate(IntPtr _unity_self, IntPtr stream);
	}
}
