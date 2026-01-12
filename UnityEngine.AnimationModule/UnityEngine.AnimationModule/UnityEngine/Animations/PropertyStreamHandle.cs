using System;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Animations
{
	// Token: 0x0200020F RID: 527
	public struct PropertyStreamHandle
	{
		// Token: 0x060008C2 RID: 2242 RVA: 0x0000FB68 File Offset: 0x0000DD68
		public bool IsValid(AnimationStream stream)
		{
			return this.IsValidInternal(ref stream);
		}

		// Token: 0x060008C3 RID: 2243 RVA: 0x0000FB84 File Offset: 0x0000DD84
		public bool IsValidInternal(ref AnimationStream stream)
		{
			return stream.isValid && this.createdByNative && this.hasHandleIndex && this.hasBindType;
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060008C4 RID: 2244 RVA: 0x0000FBB8 File Offset: 0x0000DDB8
		public bool createdByNative
		{
			get
			{
				return this.animatorBindingsVersion > 0U;
			}
		}

		// Token: 0x060008C5 RID: 2245 RVA: 0x0000FBD4 File Offset: 0x0000DDD4
		public bool IsSameVersionAsStream(ref AnimationStream stream)
		{
			return this.animatorBindingsVersion == stream.animatorBindingsVersion;
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060008C6 RID: 2246 RVA: 0x0000FBF4 File Offset: 0x0000DDF4
		public bool hasHandleIndex
		{
			get
			{
				return this.handleIndex != -1;
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060008C7 RID: 2247 RVA: 0x0000FC14 File Offset: 0x0000DE14
		public bool hasValueArrayIndex
		{
			get
			{
				return this.valueArrayIndex != -1;
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060008C8 RID: 2248 RVA: 0x0000FC34 File Offset: 0x0000DE34
		public bool hasBindType
		{
			get
			{
				return this.bindType != 0;
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060008CA RID: 2250 RVA: 0x0000FC5C File Offset: 0x0000DE5C
		// (set) Token: 0x060008C9 RID: 2249 RVA: 0x0000FC4F File Offset: 0x0000DE4F
		public uint animatorBindingsVersion
		{
			get
			{
				return this.m_AnimatorBindingsVersion;
			}
			set
			{
				this.m_AnimatorBindingsVersion = value;
			}
		}

		// Token: 0x060008CB RID: 2251 RVA: 0x0000FC74 File Offset: 0x0000DE74
		public void Resolve(AnimationStream stream)
		{
			this.CheckIsValidAndResolve(ref stream);
		}

		// Token: 0x060008CC RID: 2252 RVA: 0x0000FC80 File Offset: 0x0000DE80
		public bool IsResolved(AnimationStream stream)
		{
			return this.IsResolvedInternal(ref stream);
		}

		// Token: 0x060008CD RID: 2253 RVA: 0x0000FC9C File Offset: 0x0000DE9C
		public bool IsResolvedInternal(ref AnimationStream stream)
		{
			return this.IsValidInternal(ref stream) && this.IsSameVersionAsStream(ref stream) && this.hasValueArrayIndex;
		}

		// Token: 0x060008CE RID: 2254 RVA: 0x0000FCCC File Offset: 0x0000DECC
		public void CheckIsValidAndResolve(ref AnimationStream stream)
		{
			stream.CheckIsValid();
			bool flag = this.IsResolvedInternal(ref stream);
			if (!flag)
			{
				bool flag2 = !this.createdByNative || !this.hasHandleIndex || !this.hasBindType;
				if (flag2)
				{
					throw new InvalidOperationException("The PropertyStreamHandle is invalid. Please use proper function to create the handle.");
				}
				bool flag3 = !this.IsSameVersionAsStream(ref stream) || (this.hasHandleIndex && !this.hasValueArrayIndex);
				if (flag3)
				{
					this.ResolveInternal(ref stream);
				}
				bool flag4 = this.hasHandleIndex && !this.hasValueArrayIndex;
				if (flag4)
				{
					throw new InvalidOperationException("The PropertyStreamHandle cannot be resolved.");
				}
			}
		}

		// Token: 0x060008CF RID: 2255 RVA: 0x0000FD6C File Offset: 0x0000DF6C
		public float GetFloat(AnimationStream stream)
		{
			this.CheckIsValidAndResolve(ref stream);
			bool flag = this.bindType != 5;
			if (flag)
			{
				throw new InvalidOperationException("GetValue type doesn't match PropertyStreamHandle bound type.");
			}
			return this.GetFloatInternal(ref stream);
		}

		// Token: 0x060008D0 RID: 2256 RVA: 0x0000FDAC File Offset: 0x0000DFAC
		public void SetFloat(AnimationStream stream, float value)
		{
			this.CheckIsValidAndResolve(ref stream);
			bool flag = this.bindType != 5;
			if (flag)
			{
				throw new InvalidOperationException("SetValue type doesn't match PropertyStreamHandle bound type.");
			}
			this.SetFloatInternal(ref stream, value);
		}

		// Token: 0x060008D1 RID: 2257 RVA: 0x0000FDE8 File Offset: 0x0000DFE8
		public int GetInt(AnimationStream stream)
		{
			this.CheckIsValidAndResolve(ref stream);
			bool flag = this.bindType != 10 && this.bindType != 11 && this.bindType != 9;
			if (flag)
			{
				throw new InvalidOperationException("GetValue type doesn't match PropertyStreamHandle bound type.");
			}
			return this.GetIntInternal(ref stream);
		}

		// Token: 0x060008D2 RID: 2258 RVA: 0x0000FE40 File Offset: 0x0000E040
		public void SetInt(AnimationStream stream, int value)
		{
			this.CheckIsValidAndResolve(ref stream);
			bool flag = this.bindType != 10 && this.bindType != 11 && this.bindType != 9;
			if (flag)
			{
				throw new InvalidOperationException("SetValue type doesn't match PropertyStreamHandle bound type.");
			}
			this.SetIntInternal(ref stream, value);
		}

		// Token: 0x060008D3 RID: 2259 RVA: 0x0000FE94 File Offset: 0x0000E094
		public bool GetBool(AnimationStream stream)
		{
			this.CheckIsValidAndResolve(ref stream);
			bool flag = this.bindType != 6 && this.bindType != 7;
			if (flag)
			{
				throw new InvalidOperationException("GetValue type doesn't match PropertyStreamHandle bound type.");
			}
			return this.GetBoolInternal(ref stream);
		}

		// Token: 0x060008D4 RID: 2260 RVA: 0x0000FEE0 File Offset: 0x0000E0E0
		public void SetBool(AnimationStream stream, bool value)
		{
			this.CheckIsValidAndResolve(ref stream);
			bool flag = this.bindType != 6 && this.bindType != 7;
			if (flag)
			{
				throw new InvalidOperationException("SetValue type doesn't match PropertyStreamHandle bound type.");
			}
			this.SetBoolInternal(ref stream, value);
		}

		// Token: 0x060008D5 RID: 2261 RVA: 0x0000FF28 File Offset: 0x0000E128
		public bool GetReadMask(AnimationStream stream)
		{
			this.CheckIsValidAndResolve(ref stream);
			return this.GetReadMaskInternal(ref stream);
		}

		// Token: 0x060008D6 RID: 2262 RVA: 0x0000FF4B File Offset: 0x0000E14B
		public void ResolveInternal(ref AnimationStream stream)
		{
			PropertyStreamHandle.ResolveInternal_Injected(ref this, ref stream);
		}

		// Token: 0x060008D7 RID: 2263 RVA: 0x0000FF54 File Offset: 0x0000E154
		public float GetFloatInternal(ref AnimationStream stream)
		{
			return PropertyStreamHandle.GetFloatInternal_Injected(ref this, ref stream);
		}

		// Token: 0x060008D8 RID: 2264 RVA: 0x0000FF5D File Offset: 0x0000E15D
		public void SetFloatInternal(ref AnimationStream stream, float value)
		{
			PropertyStreamHandle.SetFloatInternal_Injected(ref this, ref stream, value);
		}

		// Token: 0x060008D9 RID: 2265 RVA: 0x0000FF67 File Offset: 0x0000E167
		public int GetIntInternal(ref AnimationStream stream)
		{
			return PropertyStreamHandle.GetIntInternal_Injected(ref this, ref stream);
		}

		// Token: 0x060008DA RID: 2266 RVA: 0x0000FF70 File Offset: 0x0000E170
		public void SetIntInternal(ref AnimationStream stream, int value)
		{
			PropertyStreamHandle.SetIntInternal_Injected(ref this, ref stream, value);
		}

		// Token: 0x060008DB RID: 2267 RVA: 0x0000FF7A File Offset: 0x0000E17A
		public bool GetBoolInternal(ref AnimationStream stream)
		{
			return PropertyStreamHandle.GetBoolInternal_Injected(ref this, ref stream);
		}

		// Token: 0x060008DC RID: 2268 RVA: 0x0000FF83 File Offset: 0x0000E183
		public void SetBoolInternal(ref AnimationStream stream, bool value)
		{
			PropertyStreamHandle.SetBoolInternal_Injected(ref this, ref stream, value);
		}

		// Token: 0x060008DD RID: 2269 RVA: 0x0000FF8D File Offset: 0x0000E18D
		public bool GetReadMaskInternal(ref AnimationStream stream)
		{
			return PropertyStreamHandle.GetReadMaskInternal_Injected(ref this, ref stream);
		}

		// Token: 0x060008DE RID: 2270 RVA: 0x0000FF96 File Offset: 0x0000E196
		public static void ResolveInternal_Injected(ref PropertyStreamHandle _unity_self, ref AnimationStream stream)
		{
			PropertyStreamHandle.ResolveInternal_InjectedDelegateField(ref _unity_self, ref stream);
		}

		// Token: 0x060008E0 RID: 2272 RVA: 0x00010031 File Offset: 0x0000E231
		public static float GetFloatInternal_Injected(ref PropertyStreamHandle _unity_self, ref AnimationStream stream)
		{
			return PropertyStreamHandle.GetFloatInternal_InjectedDelegateField(ref _unity_self, ref stream);
		}

		// Token: 0x060008E1 RID: 2273 RVA: 0x00010045 File Offset: 0x0000E245
		public static void SetFloatInternal_Injected(ref PropertyStreamHandle _unity_self, ref AnimationStream stream, float value)
		{
			PropertyStreamHandle.SetFloatInternal_InjectedDelegateField(ref _unity_self, ref stream, value);
		}

		// Token: 0x060008E2 RID: 2274 RVA: 0x0001005D File Offset: 0x0000E25D
		public static int GetIntInternal_Injected(ref PropertyStreamHandle _unity_self, ref AnimationStream stream)
		{
			return PropertyStreamHandle.GetIntInternal_InjectedDelegateField(ref _unity_self, ref stream);
		}

		// Token: 0x060008E3 RID: 2275 RVA: 0x00010071 File Offset: 0x0000E271
		public static void SetIntInternal_Injected(ref PropertyStreamHandle _unity_self, ref AnimationStream stream, int value)
		{
			PropertyStreamHandle.SetIntInternal_InjectedDelegateField(ref _unity_self, ref stream, value);
		}

		// Token: 0x060008E4 RID: 2276 RVA: 0x00010089 File Offset: 0x0000E289
		public static bool GetBoolInternal_Injected(ref PropertyStreamHandle _unity_self, ref AnimationStream stream)
		{
			return PropertyStreamHandle.GetBoolInternal_InjectedDelegateField(ref _unity_self, ref stream);
		}

		// Token: 0x060008E5 RID: 2277 RVA: 0x0001009D File Offset: 0x0000E29D
		public static void SetBoolInternal_Injected(ref PropertyStreamHandle _unity_self, ref AnimationStream stream, bool value)
		{
			PropertyStreamHandle.SetBoolInternal_InjectedDelegateField(ref _unity_self, ref stream, value);
		}

		// Token: 0x060008E6 RID: 2278 RVA: 0x000100B5 File Offset: 0x0000E2B5
		public static bool GetReadMaskInternal_Injected(ref PropertyStreamHandle _unity_self, ref AnimationStream stream)
		{
			return PropertyStreamHandle.GetReadMaskInternal_InjectedDelegateField(ref _unity_self, ref stream);
		}

		// Token: 0x040003CB RID: 971
		public uint m_AnimatorBindingsVersion;

		// Token: 0x040003CC RID: 972
		public int handleIndex;

		// Token: 0x040003CD RID: 973
		public int valueArrayIndex;

		// Token: 0x040003CE RID: 974
		public int bindType;

		// Token: 0x040003CF RID: 975
		private static readonly PropertyStreamHandle.ResolveInternal_InjectedDelegate ResolveInternal_InjectedDelegateField = IL2CPP.ResolveICall<PropertyStreamHandle.ResolveInternal_InjectedDelegate>("UnityEngine.Animations.PropertyStreamHandle::ResolveInternal_Injected");

		// Token: 0x040003D0 RID: 976
		private static readonly PropertyStreamHandle.GetFloatInternal_InjectedDelegate GetFloatInternal_InjectedDelegateField = IL2CPP.ResolveICall<PropertyStreamHandle.GetFloatInternal_InjectedDelegate>("UnityEngine.Animations.PropertyStreamHandle::GetFloatInternal_Injected");

		// Token: 0x040003D1 RID: 977
		private static readonly PropertyStreamHandle.SetFloatInternal_InjectedDelegate SetFloatInternal_InjectedDelegateField = IL2CPP.ResolveICall<PropertyStreamHandle.SetFloatInternal_InjectedDelegate>("UnityEngine.Animations.PropertyStreamHandle::SetFloatInternal_Injected");

		// Token: 0x040003D2 RID: 978
		private static readonly PropertyStreamHandle.GetIntInternal_InjectedDelegate GetIntInternal_InjectedDelegateField = IL2CPP.ResolveICall<PropertyStreamHandle.GetIntInternal_InjectedDelegate>("UnityEngine.Animations.PropertyStreamHandle::GetIntInternal_Injected");

		// Token: 0x040003D3 RID: 979
		private static readonly PropertyStreamHandle.SetIntInternal_InjectedDelegate SetIntInternal_InjectedDelegateField = IL2CPP.ResolveICall<PropertyStreamHandle.SetIntInternal_InjectedDelegate>("UnityEngine.Animations.PropertyStreamHandle::SetIntInternal_Injected");

		// Token: 0x040003D4 RID: 980
		private static readonly PropertyStreamHandle.GetBoolInternal_InjectedDelegate GetBoolInternal_InjectedDelegateField = IL2CPP.ResolveICall<PropertyStreamHandle.GetBoolInternal_InjectedDelegate>("UnityEngine.Animations.PropertyStreamHandle::GetBoolInternal_Injected");

		// Token: 0x040003D5 RID: 981
		private static readonly PropertyStreamHandle.SetBoolInternal_InjectedDelegate SetBoolInternal_InjectedDelegateField = IL2CPP.ResolveICall<PropertyStreamHandle.SetBoolInternal_InjectedDelegate>("UnityEngine.Animations.PropertyStreamHandle::SetBoolInternal_Injected");

		// Token: 0x040003D6 RID: 982
		private static readonly PropertyStreamHandle.GetReadMaskInternal_InjectedDelegate GetReadMaskInternal_InjectedDelegateField = IL2CPP.ResolveICall<PropertyStreamHandle.GetReadMaskInternal_InjectedDelegate>("UnityEngine.Animations.PropertyStreamHandle::GetReadMaskInternal_Injected");

		// Token: 0x02000210 RID: 528
		// (Invoke) Token: 0x060008E8 RID: 2280
		private delegate void ResolveInternal_InjectedDelegate(IntPtr _unity_self, IntPtr stream);

		// Token: 0x02000211 RID: 529
		// (Invoke) Token: 0x060008EA RID: 2282
		private delegate float GetFloatInternal_InjectedDelegate(IntPtr _unity_self, IntPtr stream);

		// Token: 0x02000212 RID: 530
		// (Invoke) Token: 0x060008EC RID: 2284
		private delegate void SetFloatInternal_InjectedDelegate(IntPtr _unity_self, IntPtr stream, float value);

		// Token: 0x02000213 RID: 531
		// (Invoke) Token: 0x060008EE RID: 2286
		private delegate int GetIntInternal_InjectedDelegate(IntPtr _unity_self, IntPtr stream);

		// Token: 0x02000214 RID: 532
		// (Invoke) Token: 0x060008F0 RID: 2288
		private delegate void SetIntInternal_InjectedDelegate(IntPtr _unity_self, IntPtr stream, int value);

		// Token: 0x02000215 RID: 533
		// (Invoke) Token: 0x060008F2 RID: 2290
		private delegate bool GetBoolInternal_InjectedDelegate(IntPtr _unity_self, IntPtr stream);

		// Token: 0x02000216 RID: 534
		// (Invoke) Token: 0x060008F4 RID: 2292
		private delegate void SetBoolInternal_InjectedDelegate(IntPtr _unity_self, IntPtr stream, bool value);

		// Token: 0x02000217 RID: 535
		// (Invoke) Token: 0x060008F6 RID: 2294
		private delegate bool GetReadMaskInternal_InjectedDelegate(IntPtr _unity_self, IntPtr stream);
	}
}
