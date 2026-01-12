using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.AI
{
	// Token: 0x0200005B RID: 91
	public sealed class OffMeshLink : Behaviour
	{
		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000140 RID: 320 RVA: 0x00003484 File Offset: 0x00001684
		// (set) Token: 0x06000142 RID: 322 RVA: 0x00003595 File Offset: 0x00001795
		public bool activated
		{
			get
			{
				return OffMeshLink.get_activatedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				OffMeshLink.set_activatedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000143 RID: 323 RVA: 0x000035AB File Offset: 0x000017AB
		public bool occupied
		{
			get
			{
				return OffMeshLink.get_occupiedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000144 RID: 324 RVA: 0x000035BD File Offset: 0x000017BD
		// (set) Token: 0x06000145 RID: 325 RVA: 0x000035CF File Offset: 0x000017CF
		public float costOverride
		{
			get
			{
				return OffMeshLink.get_costOverrideDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				OffMeshLink.set_costOverrideDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000146 RID: 326 RVA: 0x000035E5 File Offset: 0x000017E5
		// (set) Token: 0x06000147 RID: 327 RVA: 0x000035F7 File Offset: 0x000017F7
		public bool biDirectional
		{
			get
			{
				return OffMeshLink.get_biDirectionalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				OffMeshLink.set_biDirectionalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x06000148 RID: 328 RVA: 0x0000360D File Offset: 0x0000180D
		public void UpdatePositions()
		{
			OffMeshLink.UpdatePositionsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000149 RID: 329 RVA: 0x00003620 File Offset: 0x00001820
		// (set) Token: 0x0600014A RID: 330 RVA: 0x00003638 File Offset: 0x00001838
		public int navMeshLayer
		{
			get
			{
				return this.area;
			}
			set
			{
				this.area = value;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600014B RID: 331 RVA: 0x00003643 File Offset: 0x00001843
		// (set) Token: 0x0600014C RID: 332 RVA: 0x00003655 File Offset: 0x00001855
		public int area
		{
			get
			{
				return OffMeshLink.get_areaDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				OffMeshLink.set_areaDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600014D RID: 333 RVA: 0x0000366B File Offset: 0x0000186B
		// (set) Token: 0x0600014E RID: 334 RVA: 0x0000367D File Offset: 0x0000187D
		public bool autoUpdatePositions
		{
			get
			{
				return OffMeshLink.get_autoUpdatePositionsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				OffMeshLink.set_autoUpdatePositionsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600014F RID: 335 RVA: 0x00003694 File Offset: 0x00001894
		// (set) Token: 0x06000150 RID: 336 RVA: 0x000036C9 File Offset: 0x000018C9
		public Transform startTransform
		{
			get
			{
				IntPtr intPtr = OffMeshLink.get_startTransformDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				OffMeshLink.set_startTransformDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000151 RID: 337 RVA: 0x000036E4 File Offset: 0x000018E4
		// (set) Token: 0x06000152 RID: 338 RVA: 0x00003719 File Offset: 0x00001919
		public Transform endTransform
		{
			get
			{
				IntPtr intPtr = OffMeshLink.get_endTransformDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				OffMeshLink.set_endTransformDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400009B RID: 155
		private static readonly OffMeshLink.get_activatedDelegate get_activatedDelegateField = IL2CPP.ResolveICall<OffMeshLink.get_activatedDelegate>("UnityEngine.AI.OffMeshLink::get_activated");

		// Token: 0x0400009C RID: 156
		private static readonly OffMeshLink.set_activatedDelegate set_activatedDelegateField = IL2CPP.ResolveICall<OffMeshLink.set_activatedDelegate>("UnityEngine.AI.OffMeshLink::set_activated");

		// Token: 0x0400009D RID: 157
		private static readonly OffMeshLink.get_occupiedDelegate get_occupiedDelegateField = IL2CPP.ResolveICall<OffMeshLink.get_occupiedDelegate>("UnityEngine.AI.OffMeshLink::get_occupied");

		// Token: 0x0400009E RID: 158
		private static readonly OffMeshLink.get_costOverrideDelegate get_costOverrideDelegateField = IL2CPP.ResolveICall<OffMeshLink.get_costOverrideDelegate>("UnityEngine.AI.OffMeshLink::get_costOverride");

		// Token: 0x0400009F RID: 159
		private static readonly OffMeshLink.set_costOverrideDelegate set_costOverrideDelegateField = IL2CPP.ResolveICall<OffMeshLink.set_costOverrideDelegate>("UnityEngine.AI.OffMeshLink::set_costOverride");

		// Token: 0x040000A0 RID: 160
		private static readonly OffMeshLink.get_biDirectionalDelegate get_biDirectionalDelegateField = IL2CPP.ResolveICall<OffMeshLink.get_biDirectionalDelegate>("UnityEngine.AI.OffMeshLink::get_biDirectional");

		// Token: 0x040000A1 RID: 161
		private static readonly OffMeshLink.set_biDirectionalDelegate set_biDirectionalDelegateField = IL2CPP.ResolveICall<OffMeshLink.set_biDirectionalDelegate>("UnityEngine.AI.OffMeshLink::set_biDirectional");

		// Token: 0x040000A2 RID: 162
		private static readonly OffMeshLink.UpdatePositionsDelegate UpdatePositionsDelegateField = IL2CPP.ResolveICall<OffMeshLink.UpdatePositionsDelegate>("UnityEngine.AI.OffMeshLink::UpdatePositions");

		// Token: 0x040000A3 RID: 163
		private static readonly OffMeshLink.get_areaDelegate get_areaDelegateField = IL2CPP.ResolveICall<OffMeshLink.get_areaDelegate>("UnityEngine.AI.OffMeshLink::get_area");

		// Token: 0x040000A4 RID: 164
		private static readonly OffMeshLink.set_areaDelegate set_areaDelegateField = IL2CPP.ResolveICall<OffMeshLink.set_areaDelegate>("UnityEngine.AI.OffMeshLink::set_area");

		// Token: 0x040000A5 RID: 165
		private static readonly OffMeshLink.get_autoUpdatePositionsDelegate get_autoUpdatePositionsDelegateField = IL2CPP.ResolveICall<OffMeshLink.get_autoUpdatePositionsDelegate>("UnityEngine.AI.OffMeshLink::get_autoUpdatePositions");

		// Token: 0x040000A6 RID: 166
		private static readonly OffMeshLink.set_autoUpdatePositionsDelegate set_autoUpdatePositionsDelegateField = IL2CPP.ResolveICall<OffMeshLink.set_autoUpdatePositionsDelegate>("UnityEngine.AI.OffMeshLink::set_autoUpdatePositions");

		// Token: 0x040000A7 RID: 167
		private static readonly OffMeshLink.get_startTransformDelegate get_startTransformDelegateField = IL2CPP.ResolveICall<OffMeshLink.get_startTransformDelegate>("UnityEngine.AI.OffMeshLink::get_startTransform");

		// Token: 0x040000A8 RID: 168
		private static readonly OffMeshLink.set_startTransformDelegate set_startTransformDelegateField = IL2CPP.ResolveICall<OffMeshLink.set_startTransformDelegate>("UnityEngine.AI.OffMeshLink::set_startTransform");

		// Token: 0x040000A9 RID: 169
		private static readonly OffMeshLink.get_endTransformDelegate get_endTransformDelegateField = IL2CPP.ResolveICall<OffMeshLink.get_endTransformDelegate>("UnityEngine.AI.OffMeshLink::get_endTransform");

		// Token: 0x040000AA RID: 170
		private static readonly OffMeshLink.set_endTransformDelegate set_endTransformDelegateField = IL2CPP.ResolveICall<OffMeshLink.set_endTransformDelegate>("UnityEngine.AI.OffMeshLink::set_endTransform");

		// Token: 0x0200005C RID: 92
		// (Invoke) Token: 0x06000154 RID: 340
		private delegate bool get_activatedDelegate(IntPtr @this);

		// Token: 0x0200005D RID: 93
		// (Invoke) Token: 0x06000156 RID: 342
		private delegate void set_activatedDelegate(IntPtr @this, bool value);

		// Token: 0x0200005E RID: 94
		// (Invoke) Token: 0x06000158 RID: 344
		private delegate bool get_occupiedDelegate(IntPtr @this);

		// Token: 0x0200005F RID: 95
		// (Invoke) Token: 0x0600015A RID: 346
		private delegate float get_costOverrideDelegate(IntPtr @this);

		// Token: 0x02000060 RID: 96
		// (Invoke) Token: 0x0600015C RID: 348
		private delegate void set_costOverrideDelegate(IntPtr @this, float value);

		// Token: 0x02000061 RID: 97
		// (Invoke) Token: 0x0600015E RID: 350
		private delegate bool get_biDirectionalDelegate(IntPtr @this);

		// Token: 0x02000062 RID: 98
		// (Invoke) Token: 0x06000160 RID: 352
		private delegate void set_biDirectionalDelegate(IntPtr @this, bool value);

		// Token: 0x02000063 RID: 99
		// (Invoke) Token: 0x06000162 RID: 354
		private delegate void UpdatePositionsDelegate(IntPtr @this);

		// Token: 0x02000064 RID: 100
		// (Invoke) Token: 0x06000164 RID: 356
		private delegate int get_areaDelegate(IntPtr @this);

		// Token: 0x02000065 RID: 101
		// (Invoke) Token: 0x06000166 RID: 358
		private delegate void set_areaDelegate(IntPtr @this, int value);

		// Token: 0x02000066 RID: 102
		// (Invoke) Token: 0x06000168 RID: 360
		private delegate bool get_autoUpdatePositionsDelegate(IntPtr @this);

		// Token: 0x02000067 RID: 103
		// (Invoke) Token: 0x0600016A RID: 362
		private delegate void set_autoUpdatePositionsDelegate(IntPtr @this, bool value);

		// Token: 0x02000068 RID: 104
		// (Invoke) Token: 0x0600016C RID: 364
		private delegate IntPtr get_startTransformDelegate(IntPtr @this);

		// Token: 0x02000069 RID: 105
		// (Invoke) Token: 0x0600016E RID: 366
		private delegate void set_startTransformDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200006A RID: 106
		// (Invoke) Token: 0x06000170 RID: 368
		private delegate IntPtr get_endTransformDelegate(IntPtr @this);

		// Token: 0x0200006B RID: 107
		// (Invoke) Token: 0x06000172 RID: 370
		private delegate void set_endTransformDelegate(IntPtr @this, IntPtr value);
	}
}
