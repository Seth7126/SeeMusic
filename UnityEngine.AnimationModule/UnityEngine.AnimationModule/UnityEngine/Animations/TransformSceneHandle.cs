using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Animations
{
	// Token: 0x02000218 RID: 536
	public struct TransformSceneHandle
	{
		// Token: 0x060008F7 RID: 2295 RVA: 0x000100CC File Offset: 0x0000E2CC
		public bool IsValid(AnimationStream stream)
		{
			return stream.isValid && this.createdByNative && this.hasTransformSceneHandleDefinitionIndex && this.HasValidTransform(ref stream);
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060008F8 RID: 2296 RVA: 0x00010104 File Offset: 0x0000E304
		public bool createdByNative
		{
			get
			{
				return this.valid > 0U;
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060008F9 RID: 2297 RVA: 0x00010120 File Offset: 0x0000E320
		public bool hasTransformSceneHandleDefinitionIndex
		{
			get
			{
				return this.transformSceneHandleDefinitionIndex != -1;
			}
		}

		// Token: 0x060008FA RID: 2298 RVA: 0x00010140 File Offset: 0x0000E340
		public void CheckIsValid(ref AnimationStream stream)
		{
			stream.CheckIsValid();
			bool flag = !this.createdByNative || !this.hasTransformSceneHandleDefinitionIndex;
			if (flag)
			{
				throw new InvalidOperationException("The TransformSceneHandle is invalid. Please use proper function to create the handle.");
			}
			bool flag2 = !this.HasValidTransform(ref stream);
			if (flag2)
			{
				throw new NullReferenceException("The transform is invalid.");
			}
		}

		// Token: 0x060008FB RID: 2299 RVA: 0x00010194 File Offset: 0x0000E394
		public Vector3 GetPosition(AnimationStream stream)
		{
			this.CheckIsValid(ref stream);
			return this.GetPositionInternal(ref stream);
		}

		// Token: 0x060008FC RID: 2300 RVA: 0x0000633C File Offset: 0x0000453C
		public void SetPosition(AnimationStream stream, Vector3 position)
		{
		}

		// Token: 0x060008FD RID: 2301 RVA: 0x000101B8 File Offset: 0x0000E3B8
		public Vector3 GetLocalPosition(AnimationStream stream)
		{
			this.CheckIsValid(ref stream);
			return this.GetLocalPositionInternal(ref stream);
		}

		// Token: 0x060008FE RID: 2302 RVA: 0x0000633C File Offset: 0x0000453C
		public void SetLocalPosition(AnimationStream stream, Vector3 position)
		{
		}

		// Token: 0x060008FF RID: 2303 RVA: 0x000101DC File Offset: 0x0000E3DC
		public Quaternion GetRotation(AnimationStream stream)
		{
			this.CheckIsValid(ref stream);
			return this.GetRotationInternal(ref stream);
		}

		// Token: 0x06000900 RID: 2304 RVA: 0x0000633C File Offset: 0x0000453C
		public void SetRotation(AnimationStream stream, Quaternion rotation)
		{
		}

		// Token: 0x06000901 RID: 2305 RVA: 0x00010200 File Offset: 0x0000E400
		public Quaternion GetLocalRotation(AnimationStream stream)
		{
			this.CheckIsValid(ref stream);
			return this.GetLocalRotationInternal(ref stream);
		}

		// Token: 0x06000902 RID: 2306 RVA: 0x0000633C File Offset: 0x0000453C
		public void SetLocalRotation(AnimationStream stream, Quaternion rotation)
		{
		}

		// Token: 0x06000903 RID: 2307 RVA: 0x00010224 File Offset: 0x0000E424
		public Vector3 GetLocalScale(AnimationStream stream)
		{
			this.CheckIsValid(ref stream);
			return this.GetLocalScaleInternal(ref stream);
		}

		// Token: 0x06000904 RID: 2308 RVA: 0x00010247 File Offset: 0x0000E447
		public void GetLocalTRS(AnimationStream stream, out Vector3 position, out Quaternion rotation, out Vector3 scale)
		{
			this.CheckIsValid(ref stream);
			this.GetLocalTRSInternal(ref stream, out position, out rotation, out scale);
		}

		// Token: 0x06000905 RID: 2309 RVA: 0x00010260 File Offset: 0x0000E460
		public void GetGlobalTR(AnimationStream stream, out Vector3 position, out Quaternion rotation)
		{
			this.CheckIsValid(ref stream);
			this.GetGlobalTRInternal(ref stream, out position, out rotation);
		}

		// Token: 0x06000906 RID: 2310 RVA: 0x0000633C File Offset: 0x0000453C
		public void SetLocalScale(AnimationStream stream, Vector3 scale)
		{
		}

		// Token: 0x06000907 RID: 2311 RVA: 0x00010277 File Offset: 0x0000E477
		public bool HasValidTransform(ref AnimationStream stream)
		{
			return TransformSceneHandle.HasValidTransform_Injected(ref this, ref stream);
		}

		// Token: 0x06000908 RID: 2312 RVA: 0x00010280 File Offset: 0x0000E480
		public Vector3 GetPositionInternal(ref AnimationStream stream)
		{
			Vector3 vector;
			TransformSceneHandle.GetPositionInternal_Injected(ref this, ref stream, out vector);
			return vector;
		}

		// Token: 0x06000909 RID: 2313 RVA: 0x00010298 File Offset: 0x0000E498
		public Vector3 GetLocalPositionInternal(ref AnimationStream stream)
		{
			Vector3 vector;
			TransformSceneHandle.GetLocalPositionInternal_Injected(ref this, ref stream, out vector);
			return vector;
		}

		// Token: 0x0600090A RID: 2314 RVA: 0x000102B0 File Offset: 0x0000E4B0
		public Quaternion GetRotationInternal(ref AnimationStream stream)
		{
			Quaternion quaternion;
			TransformSceneHandle.GetRotationInternal_Injected(ref this, ref stream, out quaternion);
			return quaternion;
		}

		// Token: 0x0600090B RID: 2315 RVA: 0x000102C8 File Offset: 0x0000E4C8
		public Quaternion GetLocalRotationInternal(ref AnimationStream stream)
		{
			Quaternion quaternion;
			TransformSceneHandle.GetLocalRotationInternal_Injected(ref this, ref stream, out quaternion);
			return quaternion;
		}

		// Token: 0x0600090C RID: 2316 RVA: 0x000102E0 File Offset: 0x0000E4E0
		public Vector3 GetLocalScaleInternal(ref AnimationStream stream)
		{
			Vector3 vector;
			TransformSceneHandle.GetLocalScaleInternal_Injected(ref this, ref stream, out vector);
			return vector;
		}

		// Token: 0x0600090D RID: 2317 RVA: 0x000102F7 File Offset: 0x0000E4F7
		public void GetLocalTRSInternal(ref AnimationStream stream, out Vector3 position, out Quaternion rotation, out Vector3 scale)
		{
			TransformSceneHandle.GetLocalTRSInternal_Injected(ref this, ref stream, out position, out rotation, out scale);
		}

		// Token: 0x0600090E RID: 2318 RVA: 0x00010304 File Offset: 0x0000E504
		public void GetGlobalTRInternal(ref AnimationStream stream, out Vector3 position, out Quaternion rotation)
		{
			TransformSceneHandle.GetGlobalTRInternal_Injected(ref this, ref stream, out position, out rotation);
		}

		// Token: 0x0600090F RID: 2319 RVA: 0x0001030F File Offset: 0x0000E50F
		public static bool HasValidTransform_Injected(ref TransformSceneHandle _unity_self, ref AnimationStream stream)
		{
			return TransformSceneHandle.HasValidTransform_InjectedDelegateField(ref _unity_self, ref stream);
		}

		// Token: 0x06000911 RID: 2321 RVA: 0x000103A9 File Offset: 0x0000E5A9
		public static void GetPositionInternal_Injected(ref TransformSceneHandle _unity_self, ref AnimationStream stream, out Vector3 ret)
		{
			TransformSceneHandle.GetPositionInternal_InjectedDelegateField(ref _unity_self, ref stream, out ret);
		}

		// Token: 0x06000912 RID: 2322 RVA: 0x000103C1 File Offset: 0x0000E5C1
		public static void GetLocalPositionInternal_Injected(ref TransformSceneHandle _unity_self, ref AnimationStream stream, out Vector3 ret)
		{
			TransformSceneHandle.GetLocalPositionInternal_InjectedDelegateField(ref _unity_self, ref stream, out ret);
		}

		// Token: 0x06000913 RID: 2323 RVA: 0x000103D9 File Offset: 0x0000E5D9
		public static void GetRotationInternal_Injected(ref TransformSceneHandle _unity_self, ref AnimationStream stream, out Quaternion ret)
		{
			TransformSceneHandle.GetRotationInternal_InjectedDelegateField(ref _unity_self, ref stream, out ret);
		}

		// Token: 0x06000914 RID: 2324 RVA: 0x000103F1 File Offset: 0x0000E5F1
		public static void GetLocalRotationInternal_Injected(ref TransformSceneHandle _unity_self, ref AnimationStream stream, out Quaternion ret)
		{
			TransformSceneHandle.GetLocalRotationInternal_InjectedDelegateField(ref _unity_self, ref stream, out ret);
		}

		// Token: 0x06000915 RID: 2325 RVA: 0x00010409 File Offset: 0x0000E609
		public static void GetLocalScaleInternal_Injected(ref TransformSceneHandle _unity_self, ref AnimationStream stream, out Vector3 ret)
		{
			TransformSceneHandle.GetLocalScaleInternal_InjectedDelegateField(ref _unity_self, ref stream, out ret);
		}

		// Token: 0x06000916 RID: 2326 RVA: 0x00010421 File Offset: 0x0000E621
		public static void GetLocalTRSInternal_Injected(ref TransformSceneHandle _unity_self, ref AnimationStream stream, out Vector3 position, out Quaternion rotation, out Vector3 scale)
		{
			TransformSceneHandle.GetLocalTRSInternal_InjectedDelegateField(ref _unity_self, ref stream, out position, out rotation, out scale);
		}

		// Token: 0x06000917 RID: 2327 RVA: 0x00010441 File Offset: 0x0000E641
		public static void GetGlobalTRInternal_Injected(ref TransformSceneHandle _unity_self, ref AnimationStream stream, out Vector3 position, out Quaternion rotation)
		{
			TransformSceneHandle.GetGlobalTRInternal_InjectedDelegateField(ref _unity_self, ref stream, out position, out rotation);
		}

		// Token: 0x040003D7 RID: 983
		public uint valid;

		// Token: 0x040003D8 RID: 984
		public int transformSceneHandleDefinitionIndex;

		// Token: 0x040003D9 RID: 985
		private static readonly TransformSceneHandle.HasValidTransform_InjectedDelegate HasValidTransform_InjectedDelegateField = IL2CPP.ResolveICall<TransformSceneHandle.HasValidTransform_InjectedDelegate>("UnityEngine.Animations.TransformSceneHandle::HasValidTransform_Injected");

		// Token: 0x040003DA RID: 986
		private static readonly TransformSceneHandle.GetPositionInternal_InjectedDelegate GetPositionInternal_InjectedDelegateField = IL2CPP.ResolveICall<TransformSceneHandle.GetPositionInternal_InjectedDelegate>("UnityEngine.Animations.TransformSceneHandle::GetPositionInternal_Injected");

		// Token: 0x040003DB RID: 987
		private static readonly TransformSceneHandle.GetLocalPositionInternal_InjectedDelegate GetLocalPositionInternal_InjectedDelegateField = IL2CPP.ResolveICall<TransformSceneHandle.GetLocalPositionInternal_InjectedDelegate>("UnityEngine.Animations.TransformSceneHandle::GetLocalPositionInternal_Injected");

		// Token: 0x040003DC RID: 988
		private static readonly TransformSceneHandle.GetRotationInternal_InjectedDelegate GetRotationInternal_InjectedDelegateField = IL2CPP.ResolveICall<TransformSceneHandle.GetRotationInternal_InjectedDelegate>("UnityEngine.Animations.TransformSceneHandle::GetRotationInternal_Injected");

		// Token: 0x040003DD RID: 989
		private static readonly TransformSceneHandle.GetLocalRotationInternal_InjectedDelegate GetLocalRotationInternal_InjectedDelegateField = IL2CPP.ResolveICall<TransformSceneHandle.GetLocalRotationInternal_InjectedDelegate>("UnityEngine.Animations.TransformSceneHandle::GetLocalRotationInternal_Injected");

		// Token: 0x040003DE RID: 990
		private static readonly TransformSceneHandle.GetLocalScaleInternal_InjectedDelegate GetLocalScaleInternal_InjectedDelegateField = IL2CPP.ResolveICall<TransformSceneHandle.GetLocalScaleInternal_InjectedDelegate>("UnityEngine.Animations.TransformSceneHandle::GetLocalScaleInternal_Injected");

		// Token: 0x040003DF RID: 991
		private static readonly TransformSceneHandle.GetLocalTRSInternal_InjectedDelegate GetLocalTRSInternal_InjectedDelegateField = IL2CPP.ResolveICall<TransformSceneHandle.GetLocalTRSInternal_InjectedDelegate>("UnityEngine.Animations.TransformSceneHandle::GetLocalTRSInternal_Injected");

		// Token: 0x040003E0 RID: 992
		private static readonly TransformSceneHandle.GetGlobalTRInternal_InjectedDelegate GetGlobalTRInternal_InjectedDelegateField = IL2CPP.ResolveICall<TransformSceneHandle.GetGlobalTRInternal_InjectedDelegate>("UnityEngine.Animations.TransformSceneHandle::GetGlobalTRInternal_Injected");

		// Token: 0x02000219 RID: 537
		// (Invoke) Token: 0x06000919 RID: 2329
		private delegate bool HasValidTransform_InjectedDelegate(IntPtr _unity_self, IntPtr stream);

		// Token: 0x0200021A RID: 538
		// (Invoke) Token: 0x0600091B RID: 2331
		private delegate void GetPositionInternal_InjectedDelegate(IntPtr _unity_self, IntPtr stream, [Out] IntPtr ret);

		// Token: 0x0200021B RID: 539
		// (Invoke) Token: 0x0600091D RID: 2333
		private delegate void GetLocalPositionInternal_InjectedDelegate(IntPtr _unity_self, IntPtr stream, [Out] IntPtr ret);

		// Token: 0x0200021C RID: 540
		// (Invoke) Token: 0x0600091F RID: 2335
		private delegate void GetRotationInternal_InjectedDelegate(IntPtr _unity_self, IntPtr stream, [Out] IntPtr ret);

		// Token: 0x0200021D RID: 541
		// (Invoke) Token: 0x06000921 RID: 2337
		private delegate void GetLocalRotationInternal_InjectedDelegate(IntPtr _unity_self, IntPtr stream, [Out] IntPtr ret);

		// Token: 0x0200021E RID: 542
		// (Invoke) Token: 0x06000923 RID: 2339
		private delegate void GetLocalScaleInternal_InjectedDelegate(IntPtr _unity_self, IntPtr stream, [Out] IntPtr ret);

		// Token: 0x0200021F RID: 543
		// (Invoke) Token: 0x06000925 RID: 2341
		private delegate void GetLocalTRSInternal_InjectedDelegate(IntPtr _unity_self, IntPtr stream, [Out] IntPtr position, [Out] IntPtr rotation, [Out] IntPtr scale);

		// Token: 0x02000220 RID: 544
		// (Invoke) Token: 0x06000927 RID: 2343
		private delegate void GetGlobalTRInternal_InjectedDelegate(IntPtr _unity_self, IntPtr stream, [Out] IntPtr position, [Out] IntPtr rotation);
	}
}
