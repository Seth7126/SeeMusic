using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;

namespace UnityEngine.AI
{
	// Token: 0x02000042 RID: 66
	public sealed class NavMeshObstacle : Behaviour
	{
		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x000030A8 File Offset: 0x000012A8
		// (set) Token: 0x060000F2 RID: 242 RVA: 0x00003204 File Offset: 0x00001404
		public float height
		{
			get
			{
				return NavMeshObstacle.get_heightDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				NavMeshObstacle.set_heightDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x0000321A File Offset: 0x0000141A
		// (set) Token: 0x060000F4 RID: 244 RVA: 0x0000322C File Offset: 0x0000142C
		public float radius
		{
			get
			{
				return NavMeshObstacle.get_radiusDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				NavMeshObstacle.set_radiusDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x00003244 File Offset: 0x00001444
		// (set) Token: 0x060000F6 RID: 246 RVA: 0x0000325A File Offset: 0x0000145A
		public Vector3 velocity
		{
			get
			{
				Vector3 vector;
				this.get_velocity_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_velocity_Injected(ref value);
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x00003264 File Offset: 0x00001464
		// (set) Token: 0x060000F8 RID: 248 RVA: 0x00003276 File Offset: 0x00001476
		public bool carving
		{
			get
			{
				return NavMeshObstacle.get_carvingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				NavMeshObstacle.set_carvingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x0000328C File Offset: 0x0000148C
		// (set) Token: 0x060000FA RID: 250 RVA: 0x0000329E File Offset: 0x0000149E
		public bool carveOnlyStationary
		{
			get
			{
				return NavMeshObstacle.get_carveOnlyStationaryDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				NavMeshObstacle.set_carveOnlyStationaryDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000FB RID: 251 RVA: 0x000032B4 File Offset: 0x000014B4
		// (set) Token: 0x060000FC RID: 252 RVA: 0x000032C6 File Offset: 0x000014C6
		public float carvingMoveThreshold
		{
			get
			{
				return NavMeshObstacle.get_carvingMoveThresholdDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				NavMeshObstacle.set_carvingMoveThresholdDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000FD RID: 253 RVA: 0x000032DC File Offset: 0x000014DC
		// (set) Token: 0x060000FE RID: 254 RVA: 0x000032EE File Offset: 0x000014EE
		public float carvingTimeToStationary
		{
			get
			{
				return NavMeshObstacle.get_carvingTimeToStationaryDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				NavMeshObstacle.set_carvingTimeToStationaryDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000FF RID: 255 RVA: 0x00003304 File Offset: 0x00001504
		// (set) Token: 0x06000100 RID: 256 RVA: 0x00003316 File Offset: 0x00001516
		public NavMeshObstacleShape shape
		{
			get
			{
				return NavMeshObstacle.get_shapeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				NavMeshObstacle.set_shapeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000101 RID: 257 RVA: 0x0000332C File Offset: 0x0000152C
		// (set) Token: 0x06000102 RID: 258 RVA: 0x00003342 File Offset: 0x00001542
		public Vector3 center
		{
			get
			{
				Vector3 vector;
				this.get_center_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_center_Injected(ref value);
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000103 RID: 259 RVA: 0x0000334C File Offset: 0x0000154C
		// (set) Token: 0x06000104 RID: 260 RVA: 0x00003362 File Offset: 0x00001562
		public Vector3 size
		{
			get
			{
				Vector3 vector;
				this.get_size_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_size_Injected(ref value);
			}
		}

		// Token: 0x06000105 RID: 261 RVA: 0x0000336C File Offset: 0x0000156C
		public void FitExtents()
		{
			NavMeshObstacle.FitExtentsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000106 RID: 262 RVA: 0x0000337E File Offset: 0x0000157E
		public void get_velocity_Injected(out Vector3 ret)
		{
			NavMeshObstacle.get_velocity_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00003394 File Offset: 0x00001594
		public void set_velocity_Injected(ref Vector3 value)
		{
			NavMeshObstacle.set_velocity_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000108 RID: 264 RVA: 0x000033AA File Offset: 0x000015AA
		public void get_center_Injected(out Vector3 ret)
		{
			NavMeshObstacle.get_center_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000109 RID: 265 RVA: 0x000033C0 File Offset: 0x000015C0
		public void set_center_Injected(ref Vector3 value)
		{
			NavMeshObstacle.set_center_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x0600010A RID: 266 RVA: 0x000033D6 File Offset: 0x000015D6
		public void get_size_Injected(out Vector3 ret)
		{
			NavMeshObstacle.get_size_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x0600010B RID: 267 RVA: 0x000033EC File Offset: 0x000015EC
		public void set_size_Injected(ref Vector3 value)
		{
			NavMeshObstacle.set_size_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x0400007B RID: 123
		private static readonly NavMeshObstacle.get_heightDelegate get_heightDelegateField = IL2CPP.ResolveICall<NavMeshObstacle.get_heightDelegate>("UnityEngine.AI.NavMeshObstacle::get_height");

		// Token: 0x0400007C RID: 124
		private static readonly NavMeshObstacle.set_heightDelegate set_heightDelegateField = IL2CPP.ResolveICall<NavMeshObstacle.set_heightDelegate>("UnityEngine.AI.NavMeshObstacle::set_height");

		// Token: 0x0400007D RID: 125
		private static readonly NavMeshObstacle.get_radiusDelegate get_radiusDelegateField = IL2CPP.ResolveICall<NavMeshObstacle.get_radiusDelegate>("UnityEngine.AI.NavMeshObstacle::get_radius");

		// Token: 0x0400007E RID: 126
		private static readonly NavMeshObstacle.set_radiusDelegate set_radiusDelegateField = IL2CPP.ResolveICall<NavMeshObstacle.set_radiusDelegate>("UnityEngine.AI.NavMeshObstacle::set_radius");

		// Token: 0x0400007F RID: 127
		private static readonly NavMeshObstacle.get_carvingDelegate get_carvingDelegateField = IL2CPP.ResolveICall<NavMeshObstacle.get_carvingDelegate>("UnityEngine.AI.NavMeshObstacle::get_carving");

		// Token: 0x04000080 RID: 128
		private static readonly NavMeshObstacle.set_carvingDelegate set_carvingDelegateField = IL2CPP.ResolveICall<NavMeshObstacle.set_carvingDelegate>("UnityEngine.AI.NavMeshObstacle::set_carving");

		// Token: 0x04000081 RID: 129
		private static readonly NavMeshObstacle.get_carveOnlyStationaryDelegate get_carveOnlyStationaryDelegateField = IL2CPP.ResolveICall<NavMeshObstacle.get_carveOnlyStationaryDelegate>("UnityEngine.AI.NavMeshObstacle::get_carveOnlyStationary");

		// Token: 0x04000082 RID: 130
		private static readonly NavMeshObstacle.set_carveOnlyStationaryDelegate set_carveOnlyStationaryDelegateField = IL2CPP.ResolveICall<NavMeshObstacle.set_carveOnlyStationaryDelegate>("UnityEngine.AI.NavMeshObstacle::set_carveOnlyStationary");

		// Token: 0x04000083 RID: 131
		private static readonly NavMeshObstacle.get_carvingMoveThresholdDelegate get_carvingMoveThresholdDelegateField = IL2CPP.ResolveICall<NavMeshObstacle.get_carvingMoveThresholdDelegate>("UnityEngine.AI.NavMeshObstacle::get_carvingMoveThreshold");

		// Token: 0x04000084 RID: 132
		private static readonly NavMeshObstacle.set_carvingMoveThresholdDelegate set_carvingMoveThresholdDelegateField = IL2CPP.ResolveICall<NavMeshObstacle.set_carvingMoveThresholdDelegate>("UnityEngine.AI.NavMeshObstacle::set_carvingMoveThreshold");

		// Token: 0x04000085 RID: 133
		private static readonly NavMeshObstacle.get_carvingTimeToStationaryDelegate get_carvingTimeToStationaryDelegateField = IL2CPP.ResolveICall<NavMeshObstacle.get_carvingTimeToStationaryDelegate>("UnityEngine.AI.NavMeshObstacle::get_carvingTimeToStationary");

		// Token: 0x04000086 RID: 134
		private static readonly NavMeshObstacle.set_carvingTimeToStationaryDelegate set_carvingTimeToStationaryDelegateField = IL2CPP.ResolveICall<NavMeshObstacle.set_carvingTimeToStationaryDelegate>("UnityEngine.AI.NavMeshObstacle::set_carvingTimeToStationary");

		// Token: 0x04000087 RID: 135
		private static readonly NavMeshObstacle.get_shapeDelegate get_shapeDelegateField = IL2CPP.ResolveICall<NavMeshObstacle.get_shapeDelegate>("UnityEngine.AI.NavMeshObstacle::get_shape");

		// Token: 0x04000088 RID: 136
		private static readonly NavMeshObstacle.set_shapeDelegate set_shapeDelegateField = IL2CPP.ResolveICall<NavMeshObstacle.set_shapeDelegate>("UnityEngine.AI.NavMeshObstacle::set_shape");

		// Token: 0x04000089 RID: 137
		private static readonly NavMeshObstacle.FitExtentsDelegate FitExtentsDelegateField = IL2CPP.ResolveICall<NavMeshObstacle.FitExtentsDelegate>("UnityEngine.AI.NavMeshObstacle::FitExtents");

		// Token: 0x0400008A RID: 138
		private static readonly NavMeshObstacle.get_velocity_InjectedDelegate get_velocity_InjectedDelegateField = IL2CPP.ResolveICall<NavMeshObstacle.get_velocity_InjectedDelegate>("UnityEngine.AI.NavMeshObstacle::get_velocity_Injected");

		// Token: 0x0400008B RID: 139
		private static readonly NavMeshObstacle.set_velocity_InjectedDelegate set_velocity_InjectedDelegateField = IL2CPP.ResolveICall<NavMeshObstacle.set_velocity_InjectedDelegate>("UnityEngine.AI.NavMeshObstacle::set_velocity_Injected");

		// Token: 0x0400008C RID: 140
		private static readonly NavMeshObstacle.get_center_InjectedDelegate get_center_InjectedDelegateField = IL2CPP.ResolveICall<NavMeshObstacle.get_center_InjectedDelegate>("UnityEngine.AI.NavMeshObstacle::get_center_Injected");

		// Token: 0x0400008D RID: 141
		private static readonly NavMeshObstacle.set_center_InjectedDelegate set_center_InjectedDelegateField = IL2CPP.ResolveICall<NavMeshObstacle.set_center_InjectedDelegate>("UnityEngine.AI.NavMeshObstacle::set_center_Injected");

		// Token: 0x0400008E RID: 142
		private static readonly NavMeshObstacle.get_size_InjectedDelegate get_size_InjectedDelegateField = IL2CPP.ResolveICall<NavMeshObstacle.get_size_InjectedDelegate>("UnityEngine.AI.NavMeshObstacle::get_size_Injected");

		// Token: 0x0400008F RID: 143
		private static readonly NavMeshObstacle.set_size_InjectedDelegate set_size_InjectedDelegateField = IL2CPP.ResolveICall<NavMeshObstacle.set_size_InjectedDelegate>("UnityEngine.AI.NavMeshObstacle::set_size_Injected");

		// Token: 0x02000043 RID: 67
		// (Invoke) Token: 0x0600010D RID: 269
		private delegate float get_heightDelegate(IntPtr @this);

		// Token: 0x02000044 RID: 68
		// (Invoke) Token: 0x0600010F RID: 271
		private delegate void set_heightDelegate(IntPtr @this, float value);

		// Token: 0x02000045 RID: 69
		// (Invoke) Token: 0x06000111 RID: 273
		private delegate float get_radiusDelegate(IntPtr @this);

		// Token: 0x02000046 RID: 70
		// (Invoke) Token: 0x06000113 RID: 275
		private delegate void set_radiusDelegate(IntPtr @this, float value);

		// Token: 0x02000047 RID: 71
		// (Invoke) Token: 0x06000115 RID: 277
		private delegate bool get_carvingDelegate(IntPtr @this);

		// Token: 0x02000048 RID: 72
		// (Invoke) Token: 0x06000117 RID: 279
		private delegate void set_carvingDelegate(IntPtr @this, bool value);

		// Token: 0x02000049 RID: 73
		// (Invoke) Token: 0x06000119 RID: 281
		private delegate bool get_carveOnlyStationaryDelegate(IntPtr @this);

		// Token: 0x0200004A RID: 74
		// (Invoke) Token: 0x0600011B RID: 283
		private delegate void set_carveOnlyStationaryDelegate(IntPtr @this, bool value);

		// Token: 0x0200004B RID: 75
		// (Invoke) Token: 0x0600011D RID: 285
		private delegate float get_carvingMoveThresholdDelegate(IntPtr @this);

		// Token: 0x0200004C RID: 76
		// (Invoke) Token: 0x0600011F RID: 287
		private delegate void set_carvingMoveThresholdDelegate(IntPtr @this, float value);

		// Token: 0x0200004D RID: 77
		// (Invoke) Token: 0x06000121 RID: 289
		private delegate float get_carvingTimeToStationaryDelegate(IntPtr @this);

		// Token: 0x0200004E RID: 78
		// (Invoke) Token: 0x06000123 RID: 291
		private delegate void set_carvingTimeToStationaryDelegate(IntPtr @this, float value);

		// Token: 0x0200004F RID: 79
		// (Invoke) Token: 0x06000125 RID: 293
		private delegate NavMeshObstacleShape get_shapeDelegate(IntPtr @this);

		// Token: 0x02000050 RID: 80
		// (Invoke) Token: 0x06000127 RID: 295
		private delegate void set_shapeDelegate(IntPtr @this, NavMeshObstacleShape value);

		// Token: 0x02000051 RID: 81
		// (Invoke) Token: 0x06000129 RID: 297
		private delegate void FitExtentsDelegate(IntPtr @this);

		// Token: 0x02000052 RID: 82
		// (Invoke) Token: 0x0600012B RID: 299
		private delegate void get_velocity_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000053 RID: 83
		// (Invoke) Token: 0x0600012D RID: 301
		private delegate void set_velocity_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000054 RID: 84
		// (Invoke) Token: 0x0600012F RID: 303
		private delegate void get_center_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000055 RID: 85
		// (Invoke) Token: 0x06000131 RID: 305
		private delegate void set_center_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000056 RID: 86
		// (Invoke) Token: 0x06000133 RID: 307
		private delegate void get_size_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000057 RID: 87
		// (Invoke) Token: 0x06000135 RID: 309
		private delegate void set_size_InjectedDelegate(IntPtr @this, IntPtr value);
	}
}
