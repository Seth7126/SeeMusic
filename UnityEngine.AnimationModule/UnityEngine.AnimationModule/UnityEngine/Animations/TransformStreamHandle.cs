using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Animations
{
	// Token: 0x020001FC RID: 508
	public struct TransformStreamHandle
	{
		// Token: 0x0600085C RID: 2140 RVA: 0x0000F3AC File Offset: 0x0000D5AC
		public bool IsValid(AnimationStream stream)
		{
			return this.IsValidInternal(ref stream);
		}

		// Token: 0x0600085D RID: 2141 RVA: 0x0000F3C8 File Offset: 0x0000D5C8
		public bool IsValidInternal(ref AnimationStream stream)
		{
			return stream.isValid && this.createdByNative && this.hasHandleIndex;
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x0600085E RID: 2142 RVA: 0x0000F3F4 File Offset: 0x0000D5F4
		public bool createdByNative
		{
			get
			{
				return this.animatorBindingsVersion > 0U;
			}
		}

		// Token: 0x0600085F RID: 2143 RVA: 0x0000F410 File Offset: 0x0000D610
		public bool IsSameVersionAsStream(ref AnimationStream stream)
		{
			return this.animatorBindingsVersion == stream.animatorBindingsVersion;
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000860 RID: 2144 RVA: 0x0000F430 File Offset: 0x0000D630
		public bool hasHandleIndex
		{
			get
			{
				return this.handleIndex != -1;
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000861 RID: 2145 RVA: 0x0000F450 File Offset: 0x0000D650
		public bool hasSkeletonIndex
		{
			get
			{
				return this.skeletonIndex != -1;
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000863 RID: 2147 RVA: 0x0000F478 File Offset: 0x0000D678
		// (set) Token: 0x06000862 RID: 2146 RVA: 0x0000F46E File Offset: 0x0000D66E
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

		// Token: 0x06000864 RID: 2148 RVA: 0x0000F490 File Offset: 0x0000D690
		public void Resolve(AnimationStream stream)
		{
			this.CheckIsValidAndResolve(ref stream);
		}

		// Token: 0x06000865 RID: 2149 RVA: 0x0000F49C File Offset: 0x0000D69C
		public bool IsResolved(AnimationStream stream)
		{
			return this.IsResolvedInternal(ref stream);
		}

		// Token: 0x06000866 RID: 2150 RVA: 0x0000F4B8 File Offset: 0x0000D6B8
		public bool IsResolvedInternal(ref AnimationStream stream)
		{
			return this.IsValidInternal(ref stream) && this.IsSameVersionAsStream(ref stream) && this.hasSkeletonIndex;
		}

		// Token: 0x06000867 RID: 2151 RVA: 0x0000F4E8 File Offset: 0x0000D6E8
		public void CheckIsValidAndResolve(ref AnimationStream stream)
		{
			stream.CheckIsValid();
			bool flag = this.IsResolvedInternal(ref stream);
			if (!flag)
			{
				bool flag2 = !this.createdByNative || !this.hasHandleIndex;
				if (flag2)
				{
					throw new InvalidOperationException("The TransformStreamHandle is invalid. Please use proper function to create the handle.");
				}
				bool flag3 = !this.IsSameVersionAsStream(ref stream) || (this.hasHandleIndex && !this.hasSkeletonIndex);
				if (flag3)
				{
					this.ResolveInternal(ref stream);
				}
				bool flag4 = this.hasHandleIndex && !this.hasSkeletonIndex;
				if (flag4)
				{
					throw new InvalidOperationException("The TransformStreamHandle cannot be resolved.");
				}
			}
		}

		// Token: 0x06000868 RID: 2152 RVA: 0x0000F580 File Offset: 0x0000D780
		public Vector3 GetPosition(AnimationStream stream)
		{
			this.CheckIsValidAndResolve(ref stream);
			return this.GetPositionInternal(ref stream);
		}

		// Token: 0x06000869 RID: 2153 RVA: 0x0000F5A3 File Offset: 0x0000D7A3
		public void SetPosition(AnimationStream stream, Vector3 position)
		{
			this.CheckIsValidAndResolve(ref stream);
			this.SetPositionInternal(ref stream, position);
		}

		// Token: 0x0600086A RID: 2154 RVA: 0x0000F5BC File Offset: 0x0000D7BC
		public Quaternion GetRotation(AnimationStream stream)
		{
			this.CheckIsValidAndResolve(ref stream);
			return this.GetRotationInternal(ref stream);
		}

		// Token: 0x0600086B RID: 2155 RVA: 0x0000F5DF File Offset: 0x0000D7DF
		public void SetRotation(AnimationStream stream, Quaternion rotation)
		{
			this.CheckIsValidAndResolve(ref stream);
			this.SetRotationInternal(ref stream, rotation);
		}

		// Token: 0x0600086C RID: 2156 RVA: 0x0000F5F8 File Offset: 0x0000D7F8
		public Vector3 GetLocalPosition(AnimationStream stream)
		{
			this.CheckIsValidAndResolve(ref stream);
			return this.GetLocalPositionInternal(ref stream);
		}

		// Token: 0x0600086D RID: 2157 RVA: 0x0000F61B File Offset: 0x0000D81B
		public void SetLocalPosition(AnimationStream stream, Vector3 position)
		{
			this.CheckIsValidAndResolve(ref stream);
			this.SetLocalPositionInternal(ref stream, position);
		}

		// Token: 0x0600086E RID: 2158 RVA: 0x0000F634 File Offset: 0x0000D834
		public Quaternion GetLocalRotation(AnimationStream stream)
		{
			this.CheckIsValidAndResolve(ref stream);
			return this.GetLocalRotationInternal(ref stream);
		}

		// Token: 0x0600086F RID: 2159 RVA: 0x0000F657 File Offset: 0x0000D857
		public void SetLocalRotation(AnimationStream stream, Quaternion rotation)
		{
			this.CheckIsValidAndResolve(ref stream);
			this.SetLocalRotationInternal(ref stream, rotation);
		}

		// Token: 0x06000870 RID: 2160 RVA: 0x0000F670 File Offset: 0x0000D870
		public Vector3 GetLocalScale(AnimationStream stream)
		{
			this.CheckIsValidAndResolve(ref stream);
			return this.GetLocalScaleInternal(ref stream);
		}

		// Token: 0x06000871 RID: 2161 RVA: 0x0000F693 File Offset: 0x0000D893
		public void SetLocalScale(AnimationStream stream, Vector3 scale)
		{
			this.CheckIsValidAndResolve(ref stream);
			this.SetLocalScaleInternal(ref stream, scale);
		}

		// Token: 0x06000872 RID: 2162 RVA: 0x0000F6AC File Offset: 0x0000D8AC
		public bool GetPositionReadMask(AnimationStream stream)
		{
			this.CheckIsValidAndResolve(ref stream);
			return this.GetPositionReadMaskInternal(ref stream);
		}

		// Token: 0x06000873 RID: 2163 RVA: 0x0000F6D0 File Offset: 0x0000D8D0
		public bool GetRotationReadMask(AnimationStream stream)
		{
			this.CheckIsValidAndResolve(ref stream);
			return this.GetRotationReadMaskInternal(ref stream);
		}

		// Token: 0x06000874 RID: 2164 RVA: 0x0000F6F4 File Offset: 0x0000D8F4
		public bool GetScaleReadMask(AnimationStream stream)
		{
			this.CheckIsValidAndResolve(ref stream);
			return this.GetScaleReadMaskInternal(ref stream);
		}

		// Token: 0x06000875 RID: 2165 RVA: 0x0000F717 File Offset: 0x0000D917
		public void GetLocalTRS(AnimationStream stream, out Vector3 position, out Quaternion rotation, out Vector3 scale)
		{
			this.CheckIsValidAndResolve(ref stream);
			this.GetLocalTRSInternal(ref stream, out position, out rotation, out scale);
		}

		// Token: 0x06000876 RID: 2166 RVA: 0x0000F730 File Offset: 0x0000D930
		public void SetLocalTRS(AnimationStream stream, Vector3 position, Quaternion rotation, Vector3 scale, bool useMask)
		{
			this.CheckIsValidAndResolve(ref stream);
			this.SetLocalTRSInternal(ref stream, position, rotation, scale, useMask);
		}

		// Token: 0x06000877 RID: 2167 RVA: 0x0000F74B File Offset: 0x0000D94B
		public void GetGlobalTR(AnimationStream stream, out Vector3 position, out Quaternion rotation)
		{
			this.CheckIsValidAndResolve(ref stream);
			this.GetGlobalTRInternal(ref stream, out position, out rotation);
		}

		// Token: 0x06000878 RID: 2168 RVA: 0x0000F762 File Offset: 0x0000D962
		public void SetGlobalTR(AnimationStream stream, Vector3 position, Quaternion rotation, bool useMask)
		{
			this.CheckIsValidAndResolve(ref stream);
			this.SetGlobalTRInternal(ref stream, position, rotation, useMask);
		}

		// Token: 0x06000879 RID: 2169 RVA: 0x0000F77B File Offset: 0x0000D97B
		public void ResolveInternal(ref AnimationStream stream)
		{
			TransformStreamHandle.ResolveInternal_Injected(ref this, ref stream);
		}

		// Token: 0x0600087A RID: 2170 RVA: 0x0000F784 File Offset: 0x0000D984
		public Vector3 GetPositionInternal(ref AnimationStream stream)
		{
			Vector3 vector;
			TransformStreamHandle.GetPositionInternal_Injected(ref this, ref stream, out vector);
			return vector;
		}

		// Token: 0x0600087B RID: 2171 RVA: 0x0000F79B File Offset: 0x0000D99B
		public void SetPositionInternal(ref AnimationStream stream, Vector3 position)
		{
			TransformStreamHandle.SetPositionInternal_Injected(ref this, ref stream, ref position);
		}

		// Token: 0x0600087C RID: 2172 RVA: 0x0000F7A8 File Offset: 0x0000D9A8
		public Quaternion GetRotationInternal(ref AnimationStream stream)
		{
			Quaternion quaternion;
			TransformStreamHandle.GetRotationInternal_Injected(ref this, ref stream, out quaternion);
			return quaternion;
		}

		// Token: 0x0600087D RID: 2173 RVA: 0x0000F7BF File Offset: 0x0000D9BF
		public void SetRotationInternal(ref AnimationStream stream, Quaternion rotation)
		{
			TransformStreamHandle.SetRotationInternal_Injected(ref this, ref stream, ref rotation);
		}

		// Token: 0x0600087E RID: 2174 RVA: 0x0000F7CC File Offset: 0x0000D9CC
		public Vector3 GetLocalPositionInternal(ref AnimationStream stream)
		{
			Vector3 vector;
			TransformStreamHandle.GetLocalPositionInternal_Injected(ref this, ref stream, out vector);
			return vector;
		}

		// Token: 0x0600087F RID: 2175 RVA: 0x0000F7E3 File Offset: 0x0000D9E3
		public void SetLocalPositionInternal(ref AnimationStream stream, Vector3 position)
		{
			TransformStreamHandle.SetLocalPositionInternal_Injected(ref this, ref stream, ref position);
		}

		// Token: 0x06000880 RID: 2176 RVA: 0x0000F7F0 File Offset: 0x0000D9F0
		public Quaternion GetLocalRotationInternal(ref AnimationStream stream)
		{
			Quaternion quaternion;
			TransformStreamHandle.GetLocalRotationInternal_Injected(ref this, ref stream, out quaternion);
			return quaternion;
		}

		// Token: 0x06000881 RID: 2177 RVA: 0x0000F807 File Offset: 0x0000DA07
		public void SetLocalRotationInternal(ref AnimationStream stream, Quaternion rotation)
		{
			TransformStreamHandle.SetLocalRotationInternal_Injected(ref this, ref stream, ref rotation);
		}

		// Token: 0x06000882 RID: 2178 RVA: 0x0000F814 File Offset: 0x0000DA14
		public Vector3 GetLocalScaleInternal(ref AnimationStream stream)
		{
			Vector3 vector;
			TransformStreamHandle.GetLocalScaleInternal_Injected(ref this, ref stream, out vector);
			return vector;
		}

		// Token: 0x06000883 RID: 2179 RVA: 0x0000F82B File Offset: 0x0000DA2B
		public void SetLocalScaleInternal(ref AnimationStream stream, Vector3 scale)
		{
			TransformStreamHandle.SetLocalScaleInternal_Injected(ref this, ref stream, ref scale);
		}

		// Token: 0x06000884 RID: 2180 RVA: 0x0000F836 File Offset: 0x0000DA36
		public bool GetPositionReadMaskInternal(ref AnimationStream stream)
		{
			return TransformStreamHandle.GetPositionReadMaskInternal_Injected(ref this, ref stream);
		}

		// Token: 0x06000885 RID: 2181 RVA: 0x0000F83F File Offset: 0x0000DA3F
		public bool GetRotationReadMaskInternal(ref AnimationStream stream)
		{
			return TransformStreamHandle.GetRotationReadMaskInternal_Injected(ref this, ref stream);
		}

		// Token: 0x06000886 RID: 2182 RVA: 0x0000F848 File Offset: 0x0000DA48
		public bool GetScaleReadMaskInternal(ref AnimationStream stream)
		{
			return TransformStreamHandle.GetScaleReadMaskInternal_Injected(ref this, ref stream);
		}

		// Token: 0x06000887 RID: 2183 RVA: 0x0000F851 File Offset: 0x0000DA51
		public void GetLocalTRSInternal(ref AnimationStream stream, out Vector3 position, out Quaternion rotation, out Vector3 scale)
		{
			TransformStreamHandle.GetLocalTRSInternal_Injected(ref this, ref stream, out position, out rotation, out scale);
		}

		// Token: 0x06000888 RID: 2184 RVA: 0x0000F85E File Offset: 0x0000DA5E
		public void SetLocalTRSInternal(ref AnimationStream stream, Vector3 position, Quaternion rotation, Vector3 scale, bool useMask)
		{
			TransformStreamHandle.SetLocalTRSInternal_Injected(ref this, ref stream, ref position, ref rotation, ref scale, useMask);
		}

		// Token: 0x06000889 RID: 2185 RVA: 0x0000F86F File Offset: 0x0000DA6F
		public void GetGlobalTRInternal(ref AnimationStream stream, out Vector3 position, out Quaternion rotation)
		{
			TransformStreamHandle.GetGlobalTRInternal_Injected(ref this, ref stream, out position, out rotation);
		}

		// Token: 0x0600088A RID: 2186 RVA: 0x0000F87A File Offset: 0x0000DA7A
		public void SetGlobalTRInternal(ref AnimationStream stream, Vector3 position, Quaternion rotation, bool useMask)
		{
			TransformStreamHandle.SetGlobalTRInternal_Injected(ref this, ref stream, ref position, ref rotation, useMask);
		}

		// Token: 0x0600088B RID: 2187 RVA: 0x0000F889 File Offset: 0x0000DA89
		public static void ResolveInternal_Injected(ref TransformStreamHandle _unity_self, ref AnimationStream stream)
		{
			TransformStreamHandle.ResolveInternal_InjectedDelegateField(ref _unity_self, ref stream);
		}

		// Token: 0x0600088D RID: 2189 RVA: 0x0000F9BB File Offset: 0x0000DBBB
		public static void GetPositionInternal_Injected(ref TransformStreamHandle _unity_self, ref AnimationStream stream, out Vector3 ret)
		{
			TransformStreamHandle.GetPositionInternal_InjectedDelegateField(ref _unity_self, ref stream, out ret);
		}

		// Token: 0x0600088E RID: 2190 RVA: 0x0000F9D3 File Offset: 0x0000DBD3
		public static void SetPositionInternal_Injected(ref TransformStreamHandle _unity_self, ref AnimationStream stream, ref Vector3 position)
		{
			TransformStreamHandle.SetPositionInternal_InjectedDelegateField(ref _unity_self, ref stream, ref position);
		}

		// Token: 0x0600088F RID: 2191 RVA: 0x0000F9EB File Offset: 0x0000DBEB
		public static void GetRotationInternal_Injected(ref TransformStreamHandle _unity_self, ref AnimationStream stream, out Quaternion ret)
		{
			TransformStreamHandle.GetRotationInternal_InjectedDelegateField(ref _unity_self, ref stream, out ret);
		}

		// Token: 0x06000890 RID: 2192 RVA: 0x0000FA03 File Offset: 0x0000DC03
		public static void SetRotationInternal_Injected(ref TransformStreamHandle _unity_self, ref AnimationStream stream, ref Quaternion rotation)
		{
			TransformStreamHandle.SetRotationInternal_InjectedDelegateField(ref _unity_self, ref stream, ref rotation);
		}

		// Token: 0x06000891 RID: 2193 RVA: 0x0000FA1B File Offset: 0x0000DC1B
		public static void GetLocalPositionInternal_Injected(ref TransformStreamHandle _unity_self, ref AnimationStream stream, out Vector3 ret)
		{
			TransformStreamHandle.GetLocalPositionInternal_InjectedDelegateField(ref _unity_self, ref stream, out ret);
		}

		// Token: 0x06000892 RID: 2194 RVA: 0x0000FA33 File Offset: 0x0000DC33
		public static void SetLocalPositionInternal_Injected(ref TransformStreamHandle _unity_self, ref AnimationStream stream, ref Vector3 position)
		{
			TransformStreamHandle.SetLocalPositionInternal_InjectedDelegateField(ref _unity_self, ref stream, ref position);
		}

		// Token: 0x06000893 RID: 2195 RVA: 0x0000FA4B File Offset: 0x0000DC4B
		public static void GetLocalRotationInternal_Injected(ref TransformStreamHandle _unity_self, ref AnimationStream stream, out Quaternion ret)
		{
			TransformStreamHandle.GetLocalRotationInternal_InjectedDelegateField(ref _unity_self, ref stream, out ret);
		}

		// Token: 0x06000894 RID: 2196 RVA: 0x0000FA63 File Offset: 0x0000DC63
		public static void SetLocalRotationInternal_Injected(ref TransformStreamHandle _unity_self, ref AnimationStream stream, ref Quaternion rotation)
		{
			TransformStreamHandle.SetLocalRotationInternal_InjectedDelegateField(ref _unity_self, ref stream, ref rotation);
		}

		// Token: 0x06000895 RID: 2197 RVA: 0x0000FA7B File Offset: 0x0000DC7B
		public static void GetLocalScaleInternal_Injected(ref TransformStreamHandle _unity_self, ref AnimationStream stream, out Vector3 ret)
		{
			TransformStreamHandle.GetLocalScaleInternal_InjectedDelegateField(ref _unity_self, ref stream, out ret);
		}

		// Token: 0x06000896 RID: 2198 RVA: 0x0000FA93 File Offset: 0x0000DC93
		public static void SetLocalScaleInternal_Injected(ref TransformStreamHandle _unity_self, ref AnimationStream stream, ref Vector3 scale)
		{
			TransformStreamHandle.SetLocalScaleInternal_InjectedDelegateField(ref _unity_self, ref stream, ref scale);
		}

		// Token: 0x06000897 RID: 2199 RVA: 0x0000FAAB File Offset: 0x0000DCAB
		public static bool GetPositionReadMaskInternal_Injected(ref TransformStreamHandle _unity_self, ref AnimationStream stream)
		{
			return TransformStreamHandle.GetPositionReadMaskInternal_InjectedDelegateField(ref _unity_self, ref stream);
		}

		// Token: 0x06000898 RID: 2200 RVA: 0x0000FABF File Offset: 0x0000DCBF
		public static bool GetRotationReadMaskInternal_Injected(ref TransformStreamHandle _unity_self, ref AnimationStream stream)
		{
			return TransformStreamHandle.GetRotationReadMaskInternal_InjectedDelegateField(ref _unity_self, ref stream);
		}

		// Token: 0x06000899 RID: 2201 RVA: 0x0000FAD3 File Offset: 0x0000DCD3
		public static bool GetScaleReadMaskInternal_Injected(ref TransformStreamHandle _unity_self, ref AnimationStream stream)
		{
			return TransformStreamHandle.GetScaleReadMaskInternal_InjectedDelegateField(ref _unity_self, ref stream);
		}

		// Token: 0x0600089A RID: 2202 RVA: 0x0000FAE7 File Offset: 0x0000DCE7
		public static void GetLocalTRSInternal_Injected(ref TransformStreamHandle _unity_self, ref AnimationStream stream, out Vector3 position, out Quaternion rotation, out Vector3 scale)
		{
			TransformStreamHandle.GetLocalTRSInternal_InjectedDelegateField(ref _unity_self, ref stream, out position, out rotation, out scale);
		}

		// Token: 0x0600089B RID: 2203 RVA: 0x0000FB07 File Offset: 0x0000DD07
		public static void SetLocalTRSInternal_Injected(ref TransformStreamHandle _unity_self, ref AnimationStream stream, ref Vector3 position, ref Quaternion rotation, ref Vector3 scale, bool useMask)
		{
			TransformStreamHandle.SetLocalTRSInternal_InjectedDelegateField(ref _unity_self, ref stream, ref position, ref rotation, ref scale, useMask);
		}

		// Token: 0x0600089C RID: 2204 RVA: 0x0000FB2B File Offset: 0x0000DD2B
		public static void GetGlobalTRInternal_Injected(ref TransformStreamHandle _unity_self, ref AnimationStream stream, out Vector3 position, out Quaternion rotation)
		{
			TransformStreamHandle.GetGlobalTRInternal_InjectedDelegateField(ref _unity_self, ref stream, out position, out rotation);
		}

		// Token: 0x0600089D RID: 2205 RVA: 0x0000FB47 File Offset: 0x0000DD47
		public static void SetGlobalTRInternal_Injected(ref TransformStreamHandle _unity_self, ref AnimationStream stream, ref Vector3 position, ref Quaternion rotation, bool useMask)
		{
			TransformStreamHandle.SetGlobalTRInternal_InjectedDelegateField(ref _unity_self, ref stream, ref position, ref rotation, useMask);
		}

		// Token: 0x040003B6 RID: 950
		public uint m_AnimatorBindingsVersion;

		// Token: 0x040003B7 RID: 951
		public int handleIndex;

		// Token: 0x040003B8 RID: 952
		public int skeletonIndex;

		// Token: 0x040003B9 RID: 953
		private static readonly TransformStreamHandle.ResolveInternal_InjectedDelegate ResolveInternal_InjectedDelegateField = IL2CPP.ResolveICall<TransformStreamHandle.ResolveInternal_InjectedDelegate>("UnityEngine.Animations.TransformStreamHandle::ResolveInternal_Injected");

		// Token: 0x040003BA RID: 954
		private static readonly TransformStreamHandle.GetPositionInternal_InjectedDelegate GetPositionInternal_InjectedDelegateField = IL2CPP.ResolveICall<TransformStreamHandle.GetPositionInternal_InjectedDelegate>("UnityEngine.Animations.TransformStreamHandle::GetPositionInternal_Injected");

		// Token: 0x040003BB RID: 955
		private static readonly TransformStreamHandle.SetPositionInternal_InjectedDelegate SetPositionInternal_InjectedDelegateField = IL2CPP.ResolveICall<TransformStreamHandle.SetPositionInternal_InjectedDelegate>("UnityEngine.Animations.TransformStreamHandle::SetPositionInternal_Injected");

		// Token: 0x040003BC RID: 956
		private static readonly TransformStreamHandle.GetRotationInternal_InjectedDelegate GetRotationInternal_InjectedDelegateField = IL2CPP.ResolveICall<TransformStreamHandle.GetRotationInternal_InjectedDelegate>("UnityEngine.Animations.TransformStreamHandle::GetRotationInternal_Injected");

		// Token: 0x040003BD RID: 957
		private static readonly TransformStreamHandle.SetRotationInternal_InjectedDelegate SetRotationInternal_InjectedDelegateField = IL2CPP.ResolveICall<TransformStreamHandle.SetRotationInternal_InjectedDelegate>("UnityEngine.Animations.TransformStreamHandle::SetRotationInternal_Injected");

		// Token: 0x040003BE RID: 958
		private static readonly TransformStreamHandle.GetLocalPositionInternal_InjectedDelegate GetLocalPositionInternal_InjectedDelegateField = IL2CPP.ResolveICall<TransformStreamHandle.GetLocalPositionInternal_InjectedDelegate>("UnityEngine.Animations.TransformStreamHandle::GetLocalPositionInternal_Injected");

		// Token: 0x040003BF RID: 959
		private static readonly TransformStreamHandle.SetLocalPositionInternal_InjectedDelegate SetLocalPositionInternal_InjectedDelegateField = IL2CPP.ResolveICall<TransformStreamHandle.SetLocalPositionInternal_InjectedDelegate>("UnityEngine.Animations.TransformStreamHandle::SetLocalPositionInternal_Injected");

		// Token: 0x040003C0 RID: 960
		private static readonly TransformStreamHandle.GetLocalRotationInternal_InjectedDelegate GetLocalRotationInternal_InjectedDelegateField = IL2CPP.ResolveICall<TransformStreamHandle.GetLocalRotationInternal_InjectedDelegate>("UnityEngine.Animations.TransformStreamHandle::GetLocalRotationInternal_Injected");

		// Token: 0x040003C1 RID: 961
		private static readonly TransformStreamHandle.SetLocalRotationInternal_InjectedDelegate SetLocalRotationInternal_InjectedDelegateField = IL2CPP.ResolveICall<TransformStreamHandle.SetLocalRotationInternal_InjectedDelegate>("UnityEngine.Animations.TransformStreamHandle::SetLocalRotationInternal_Injected");

		// Token: 0x040003C2 RID: 962
		private static readonly TransformStreamHandle.GetLocalScaleInternal_InjectedDelegate GetLocalScaleInternal_InjectedDelegateField = IL2CPP.ResolveICall<TransformStreamHandle.GetLocalScaleInternal_InjectedDelegate>("UnityEngine.Animations.TransformStreamHandle::GetLocalScaleInternal_Injected");

		// Token: 0x040003C3 RID: 963
		private static readonly TransformStreamHandle.SetLocalScaleInternal_InjectedDelegate SetLocalScaleInternal_InjectedDelegateField = IL2CPP.ResolveICall<TransformStreamHandle.SetLocalScaleInternal_InjectedDelegate>("UnityEngine.Animations.TransformStreamHandle::SetLocalScaleInternal_Injected");

		// Token: 0x040003C4 RID: 964
		private static readonly TransformStreamHandle.GetPositionReadMaskInternal_InjectedDelegate GetPositionReadMaskInternal_InjectedDelegateField = IL2CPP.ResolveICall<TransformStreamHandle.GetPositionReadMaskInternal_InjectedDelegate>("UnityEngine.Animations.TransformStreamHandle::GetPositionReadMaskInternal_Injected");

		// Token: 0x040003C5 RID: 965
		private static readonly TransformStreamHandle.GetRotationReadMaskInternal_InjectedDelegate GetRotationReadMaskInternal_InjectedDelegateField = IL2CPP.ResolveICall<TransformStreamHandle.GetRotationReadMaskInternal_InjectedDelegate>("UnityEngine.Animations.TransformStreamHandle::GetRotationReadMaskInternal_Injected");

		// Token: 0x040003C6 RID: 966
		private static readonly TransformStreamHandle.GetScaleReadMaskInternal_InjectedDelegate GetScaleReadMaskInternal_InjectedDelegateField = IL2CPP.ResolveICall<TransformStreamHandle.GetScaleReadMaskInternal_InjectedDelegate>("UnityEngine.Animations.TransformStreamHandle::GetScaleReadMaskInternal_Injected");

		// Token: 0x040003C7 RID: 967
		private static readonly TransformStreamHandle.GetLocalTRSInternal_InjectedDelegate GetLocalTRSInternal_InjectedDelegateField = IL2CPP.ResolveICall<TransformStreamHandle.GetLocalTRSInternal_InjectedDelegate>("UnityEngine.Animations.TransformStreamHandle::GetLocalTRSInternal_Injected");

		// Token: 0x040003C8 RID: 968
		private static readonly TransformStreamHandle.SetLocalTRSInternal_InjectedDelegate SetLocalTRSInternal_InjectedDelegateField = IL2CPP.ResolveICall<TransformStreamHandle.SetLocalTRSInternal_InjectedDelegate>("UnityEngine.Animations.TransformStreamHandle::SetLocalTRSInternal_Injected");

		// Token: 0x040003C9 RID: 969
		private static readonly TransformStreamHandle.GetGlobalTRInternal_InjectedDelegate GetGlobalTRInternal_InjectedDelegateField = IL2CPP.ResolveICall<TransformStreamHandle.GetGlobalTRInternal_InjectedDelegate>("UnityEngine.Animations.TransformStreamHandle::GetGlobalTRInternal_Injected");

		// Token: 0x040003CA RID: 970
		private static readonly TransformStreamHandle.SetGlobalTRInternal_InjectedDelegate SetGlobalTRInternal_InjectedDelegateField = IL2CPP.ResolveICall<TransformStreamHandle.SetGlobalTRInternal_InjectedDelegate>("UnityEngine.Animations.TransformStreamHandle::SetGlobalTRInternal_Injected");

		// Token: 0x020001FD RID: 509
		// (Invoke) Token: 0x0600089F RID: 2207
		private delegate void ResolveInternal_InjectedDelegate(IntPtr _unity_self, IntPtr stream);

		// Token: 0x020001FE RID: 510
		// (Invoke) Token: 0x060008A1 RID: 2209
		private delegate void GetPositionInternal_InjectedDelegate(IntPtr _unity_self, IntPtr stream, [Out] IntPtr ret);

		// Token: 0x020001FF RID: 511
		// (Invoke) Token: 0x060008A3 RID: 2211
		private delegate void SetPositionInternal_InjectedDelegate(IntPtr _unity_self, IntPtr stream, IntPtr position);

		// Token: 0x02000200 RID: 512
		// (Invoke) Token: 0x060008A5 RID: 2213
		private delegate void GetRotationInternal_InjectedDelegate(IntPtr _unity_self, IntPtr stream, [Out] IntPtr ret);

		// Token: 0x02000201 RID: 513
		// (Invoke) Token: 0x060008A7 RID: 2215
		private delegate void SetRotationInternal_InjectedDelegate(IntPtr _unity_self, IntPtr stream, IntPtr rotation);

		// Token: 0x02000202 RID: 514
		// (Invoke) Token: 0x060008A9 RID: 2217
		private delegate void GetLocalPositionInternal_InjectedDelegate(IntPtr _unity_self, IntPtr stream, [Out] IntPtr ret);

		// Token: 0x02000203 RID: 515
		// (Invoke) Token: 0x060008AB RID: 2219
		private delegate void SetLocalPositionInternal_InjectedDelegate(IntPtr _unity_self, IntPtr stream, IntPtr position);

		// Token: 0x02000204 RID: 516
		// (Invoke) Token: 0x060008AD RID: 2221
		private delegate void GetLocalRotationInternal_InjectedDelegate(IntPtr _unity_self, IntPtr stream, [Out] IntPtr ret);

		// Token: 0x02000205 RID: 517
		// (Invoke) Token: 0x060008AF RID: 2223
		private delegate void SetLocalRotationInternal_InjectedDelegate(IntPtr _unity_self, IntPtr stream, IntPtr rotation);

		// Token: 0x02000206 RID: 518
		// (Invoke) Token: 0x060008B1 RID: 2225
		private delegate void GetLocalScaleInternal_InjectedDelegate(IntPtr _unity_self, IntPtr stream, [Out] IntPtr ret);

		// Token: 0x02000207 RID: 519
		// (Invoke) Token: 0x060008B3 RID: 2227
		private delegate void SetLocalScaleInternal_InjectedDelegate(IntPtr _unity_self, IntPtr stream, IntPtr scale);

		// Token: 0x02000208 RID: 520
		// (Invoke) Token: 0x060008B5 RID: 2229
		private delegate bool GetPositionReadMaskInternal_InjectedDelegate(IntPtr _unity_self, IntPtr stream);

		// Token: 0x02000209 RID: 521
		// (Invoke) Token: 0x060008B7 RID: 2231
		private delegate bool GetRotationReadMaskInternal_InjectedDelegate(IntPtr _unity_self, IntPtr stream);

		// Token: 0x0200020A RID: 522
		// (Invoke) Token: 0x060008B9 RID: 2233
		private delegate bool GetScaleReadMaskInternal_InjectedDelegate(IntPtr _unity_self, IntPtr stream);

		// Token: 0x0200020B RID: 523
		// (Invoke) Token: 0x060008BB RID: 2235
		private delegate void GetLocalTRSInternal_InjectedDelegate(IntPtr _unity_self, IntPtr stream, [Out] IntPtr position, [Out] IntPtr rotation, [Out] IntPtr scale);

		// Token: 0x0200020C RID: 524
		// (Invoke) Token: 0x060008BD RID: 2237
		private delegate void SetLocalTRSInternal_InjectedDelegate(IntPtr _unity_self, IntPtr stream, IntPtr position, IntPtr rotation, IntPtr scale, bool useMask);

		// Token: 0x0200020D RID: 525
		// (Invoke) Token: 0x060008BF RID: 2239
		private delegate void GetGlobalTRInternal_InjectedDelegate(IntPtr _unity_self, IntPtr stream, [Out] IntPtr position, [Out] IntPtr rotation);

		// Token: 0x0200020E RID: 526
		// (Invoke) Token: 0x060008C1 RID: 2241
		private delegate void SetGlobalTRInternal_InjectedDelegate(IntPtr _unity_self, IntPtr stream, IntPtr position, IntPtr rotation, bool useMask);
	}
}
