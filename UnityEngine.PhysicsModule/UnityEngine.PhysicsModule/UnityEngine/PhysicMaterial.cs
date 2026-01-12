using System;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x02000146 RID: 326
	public class PhysicMaterial : Object
	{
		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060005BC RID: 1468 RVA: 0x0000B314 File Offset: 0x00009514
		// (set) Token: 0x060005BD RID: 1469 RVA: 0x0000B32C File Offset: 0x0000952C
		public float bouncyness
		{
			get
			{
				return this.bounciness;
			}
			set
			{
				this.bounciness = value;
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060005BE RID: 1470 RVA: 0x0000B338 File Offset: 0x00009538
		// (set) Token: 0x060005BF RID: 1471 RVA: 0x000044A7 File Offset: 0x000026A7
		public Vector3 frictionDirection2
		{
			get
			{
				return Vector3.zero;
			}
			set
			{
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060005C0 RID: 1472 RVA: 0x0000B350 File Offset: 0x00009550
		// (set) Token: 0x060005C1 RID: 1473 RVA: 0x000044A7 File Offset: 0x000026A7
		public float dynamicFriction2
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060005C2 RID: 1474 RVA: 0x0000B368 File Offset: 0x00009568
		// (set) Token: 0x060005C3 RID: 1475 RVA: 0x000044A7 File Offset: 0x000026A7
		public float staticFriction2
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060005C4 RID: 1476 RVA: 0x0000B380 File Offset: 0x00009580
		// (set) Token: 0x060005C5 RID: 1477 RVA: 0x000044A7 File Offset: 0x000026A7
		public Vector3 frictionDirection
		{
			get
			{
				return Vector3.zero;
			}
			set
			{
			}
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x0000B397 File Offset: 0x00009597
		public static void Internal_CreateDynamicsMaterial(PhysicMaterial mat, string name)
		{
			PhysicMaterial.Internal_CreateDynamicsMaterialDelegateField(IL2CPP.Il2CppObjectBaseToPtr(mat), IL2CPP.ManagedStringToIl2Cpp(name));
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060005C8 RID: 1480 RVA: 0x0000B46A File Offset: 0x0000966A
		// (set) Token: 0x060005C9 RID: 1481 RVA: 0x0000B47C File Offset: 0x0000967C
		public float bounciness
		{
			get
			{
				return PhysicMaterial.get_bouncinessDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				PhysicMaterial.set_bouncinessDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060005CA RID: 1482 RVA: 0x0000B492 File Offset: 0x00009692
		// (set) Token: 0x060005CB RID: 1483 RVA: 0x0000B4A4 File Offset: 0x000096A4
		public float dynamicFriction
		{
			get
			{
				return PhysicMaterial.get_dynamicFrictionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				PhysicMaterial.set_dynamicFrictionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060005CC RID: 1484 RVA: 0x0000B4BA File Offset: 0x000096BA
		// (set) Token: 0x060005CD RID: 1485 RVA: 0x0000B4CC File Offset: 0x000096CC
		public float staticFriction
		{
			get
			{
				return PhysicMaterial.get_staticFrictionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				PhysicMaterial.set_staticFrictionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060005CE RID: 1486 RVA: 0x0000B4E2 File Offset: 0x000096E2
		// (set) Token: 0x060005CF RID: 1487 RVA: 0x0000B4F4 File Offset: 0x000096F4
		public PhysicMaterialCombine frictionCombine
		{
			get
			{
				return PhysicMaterial.get_frictionCombineDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				PhysicMaterial.set_frictionCombineDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060005D0 RID: 1488 RVA: 0x0000B50A File Offset: 0x0000970A
		// (set) Token: 0x060005D1 RID: 1489 RVA: 0x0000B51C File Offset: 0x0000971C
		public PhysicMaterialCombine bounceCombine
		{
			get
			{
				return PhysicMaterial.get_bounceCombineDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				PhysicMaterial.set_bounceCombineDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x0400021C RID: 540
		private static readonly PhysicMaterial.Internal_CreateDynamicsMaterialDelegate Internal_CreateDynamicsMaterialDelegateField = IL2CPP.ResolveICall<PhysicMaterial.Internal_CreateDynamicsMaterialDelegate>("UnityEngine.PhysicMaterial::Internal_CreateDynamicsMaterial");

		// Token: 0x0400021D RID: 541
		private static readonly PhysicMaterial.get_bouncinessDelegate get_bouncinessDelegateField = IL2CPP.ResolveICall<PhysicMaterial.get_bouncinessDelegate>("UnityEngine.PhysicMaterial::get_bounciness");

		// Token: 0x0400021E RID: 542
		private static readonly PhysicMaterial.set_bouncinessDelegate set_bouncinessDelegateField = IL2CPP.ResolveICall<PhysicMaterial.set_bouncinessDelegate>("UnityEngine.PhysicMaterial::set_bounciness");

		// Token: 0x0400021F RID: 543
		private static readonly PhysicMaterial.get_dynamicFrictionDelegate get_dynamicFrictionDelegateField = IL2CPP.ResolveICall<PhysicMaterial.get_dynamicFrictionDelegate>("UnityEngine.PhysicMaterial::get_dynamicFriction");

		// Token: 0x04000220 RID: 544
		private static readonly PhysicMaterial.set_dynamicFrictionDelegate set_dynamicFrictionDelegateField = IL2CPP.ResolveICall<PhysicMaterial.set_dynamicFrictionDelegate>("UnityEngine.PhysicMaterial::set_dynamicFriction");

		// Token: 0x04000221 RID: 545
		private static readonly PhysicMaterial.get_staticFrictionDelegate get_staticFrictionDelegateField = IL2CPP.ResolveICall<PhysicMaterial.get_staticFrictionDelegate>("UnityEngine.PhysicMaterial::get_staticFriction");

		// Token: 0x04000222 RID: 546
		private static readonly PhysicMaterial.set_staticFrictionDelegate set_staticFrictionDelegateField = IL2CPP.ResolveICall<PhysicMaterial.set_staticFrictionDelegate>("UnityEngine.PhysicMaterial::set_staticFriction");

		// Token: 0x04000223 RID: 547
		private static readonly PhysicMaterial.get_frictionCombineDelegate get_frictionCombineDelegateField = IL2CPP.ResolveICall<PhysicMaterial.get_frictionCombineDelegate>("UnityEngine.PhysicMaterial::get_frictionCombine");

		// Token: 0x04000224 RID: 548
		private static readonly PhysicMaterial.set_frictionCombineDelegate set_frictionCombineDelegateField = IL2CPP.ResolveICall<PhysicMaterial.set_frictionCombineDelegate>("UnityEngine.PhysicMaterial::set_frictionCombine");

		// Token: 0x04000225 RID: 549
		private static readonly PhysicMaterial.get_bounceCombineDelegate get_bounceCombineDelegateField = IL2CPP.ResolveICall<PhysicMaterial.get_bounceCombineDelegate>("UnityEngine.PhysicMaterial::get_bounceCombine");

		// Token: 0x04000226 RID: 550
		private static readonly PhysicMaterial.set_bounceCombineDelegate set_bounceCombineDelegateField = IL2CPP.ResolveICall<PhysicMaterial.set_bounceCombineDelegate>("UnityEngine.PhysicMaterial::set_bounceCombine");

		// Token: 0x02000147 RID: 327
		// (Invoke) Token: 0x060005D3 RID: 1491
		private delegate void Internal_CreateDynamicsMaterialDelegate(IntPtr mat, IntPtr name);

		// Token: 0x02000148 RID: 328
		// (Invoke) Token: 0x060005D5 RID: 1493
		private delegate float get_bouncinessDelegate(IntPtr @this);

		// Token: 0x02000149 RID: 329
		// (Invoke) Token: 0x060005D7 RID: 1495
		private delegate void set_bouncinessDelegate(IntPtr @this, float value);

		// Token: 0x0200014A RID: 330
		// (Invoke) Token: 0x060005D9 RID: 1497
		private delegate float get_dynamicFrictionDelegate(IntPtr @this);

		// Token: 0x0200014B RID: 331
		// (Invoke) Token: 0x060005DB RID: 1499
		private delegate void set_dynamicFrictionDelegate(IntPtr @this, float value);

		// Token: 0x0200014C RID: 332
		// (Invoke) Token: 0x060005DD RID: 1501
		private delegate float get_staticFrictionDelegate(IntPtr @this);

		// Token: 0x0200014D RID: 333
		// (Invoke) Token: 0x060005DF RID: 1503
		private delegate void set_staticFrictionDelegate(IntPtr @this, float value);

		// Token: 0x0200014E RID: 334
		// (Invoke) Token: 0x060005E1 RID: 1505
		private delegate PhysicMaterialCombine get_frictionCombineDelegate(IntPtr @this);

		// Token: 0x0200014F RID: 335
		// (Invoke) Token: 0x060005E3 RID: 1507
		private delegate void set_frictionCombineDelegate(IntPtr @this, PhysicMaterialCombine value);

		// Token: 0x02000150 RID: 336
		// (Invoke) Token: 0x060005E5 RID: 1509
		private delegate PhysicMaterialCombine get_bounceCombineDelegate(IntPtr @this);

		// Token: 0x02000151 RID: 337
		// (Invoke) Token: 0x060005E7 RID: 1511
		private delegate void set_bounceCombineDelegate(IntPtr @this, PhysicMaterialCombine value);
	}
}
