using System;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x020001D6 RID: 470
	public class BuoyancyEffector2D : Effector2D
	{
		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060007C5 RID: 1989 RVA: 0x0000DAD1 File Offset: 0x0000BCD1
		// (set) Token: 0x060007C7 RID: 1991 RVA: 0x0000DBC3 File Offset: 0x0000BDC3
		public float surfaceLevel
		{
			get
			{
				return BuoyancyEffector2D.get_surfaceLevelDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				BuoyancyEffector2D.set_surfaceLevelDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060007C8 RID: 1992 RVA: 0x0000DBD9 File Offset: 0x0000BDD9
		// (set) Token: 0x060007C9 RID: 1993 RVA: 0x0000DBEB File Offset: 0x0000BDEB
		public float density
		{
			get
			{
				return BuoyancyEffector2D.get_densityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				BuoyancyEffector2D.set_densityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060007CA RID: 1994 RVA: 0x0000DC01 File Offset: 0x0000BE01
		// (set) Token: 0x060007CB RID: 1995 RVA: 0x0000DC13 File Offset: 0x0000BE13
		public float linearDrag
		{
			get
			{
				return BuoyancyEffector2D.get_linearDragDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				BuoyancyEffector2D.set_linearDragDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060007CC RID: 1996 RVA: 0x0000DC29 File Offset: 0x0000BE29
		// (set) Token: 0x060007CD RID: 1997 RVA: 0x0000DC3B File Offset: 0x0000BE3B
		public float angularDrag
		{
			get
			{
				return BuoyancyEffector2D.get_angularDragDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				BuoyancyEffector2D.set_angularDragDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060007CE RID: 1998 RVA: 0x0000DC51 File Offset: 0x0000BE51
		// (set) Token: 0x060007CF RID: 1999 RVA: 0x0000DC63 File Offset: 0x0000BE63
		public float flowAngle
		{
			get
			{
				return BuoyancyEffector2D.get_flowAngleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				BuoyancyEffector2D.set_flowAngleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060007D0 RID: 2000 RVA: 0x0000DC79 File Offset: 0x0000BE79
		// (set) Token: 0x060007D1 RID: 2001 RVA: 0x0000DC8B File Offset: 0x0000BE8B
		public float flowMagnitude
		{
			get
			{
				return BuoyancyEffector2D.get_flowMagnitudeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				BuoyancyEffector2D.set_flowMagnitudeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060007D2 RID: 2002 RVA: 0x0000DCA1 File Offset: 0x0000BEA1
		// (set) Token: 0x060007D3 RID: 2003 RVA: 0x0000DCB3 File Offset: 0x0000BEB3
		public float flowVariation
		{
			get
			{
				return BuoyancyEffector2D.get_flowVariationDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				BuoyancyEffector2D.set_flowVariationDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x0400028A RID: 650
		private static readonly BuoyancyEffector2D.get_surfaceLevelDelegate get_surfaceLevelDelegateField = IL2CPP.ResolveICall<BuoyancyEffector2D.get_surfaceLevelDelegate>("UnityEngine.BuoyancyEffector2D::get_surfaceLevel");

		// Token: 0x0400028B RID: 651
		private static readonly BuoyancyEffector2D.set_surfaceLevelDelegate set_surfaceLevelDelegateField = IL2CPP.ResolveICall<BuoyancyEffector2D.set_surfaceLevelDelegate>("UnityEngine.BuoyancyEffector2D::set_surfaceLevel");

		// Token: 0x0400028C RID: 652
		private static readonly BuoyancyEffector2D.get_densityDelegate get_densityDelegateField = IL2CPP.ResolveICall<BuoyancyEffector2D.get_densityDelegate>("UnityEngine.BuoyancyEffector2D::get_density");

		// Token: 0x0400028D RID: 653
		private static readonly BuoyancyEffector2D.set_densityDelegate set_densityDelegateField = IL2CPP.ResolveICall<BuoyancyEffector2D.set_densityDelegate>("UnityEngine.BuoyancyEffector2D::set_density");

		// Token: 0x0400028E RID: 654
		private static readonly BuoyancyEffector2D.get_linearDragDelegate get_linearDragDelegateField = IL2CPP.ResolveICall<BuoyancyEffector2D.get_linearDragDelegate>("UnityEngine.BuoyancyEffector2D::get_linearDrag");

		// Token: 0x0400028F RID: 655
		private static readonly BuoyancyEffector2D.set_linearDragDelegate set_linearDragDelegateField = IL2CPP.ResolveICall<BuoyancyEffector2D.set_linearDragDelegate>("UnityEngine.BuoyancyEffector2D::set_linearDrag");

		// Token: 0x04000290 RID: 656
		private static readonly BuoyancyEffector2D.get_angularDragDelegate get_angularDragDelegateField = IL2CPP.ResolveICall<BuoyancyEffector2D.get_angularDragDelegate>("UnityEngine.BuoyancyEffector2D::get_angularDrag");

		// Token: 0x04000291 RID: 657
		private static readonly BuoyancyEffector2D.set_angularDragDelegate set_angularDragDelegateField = IL2CPP.ResolveICall<BuoyancyEffector2D.set_angularDragDelegate>("UnityEngine.BuoyancyEffector2D::set_angularDrag");

		// Token: 0x04000292 RID: 658
		private static readonly BuoyancyEffector2D.get_flowAngleDelegate get_flowAngleDelegateField = IL2CPP.ResolveICall<BuoyancyEffector2D.get_flowAngleDelegate>("UnityEngine.BuoyancyEffector2D::get_flowAngle");

		// Token: 0x04000293 RID: 659
		private static readonly BuoyancyEffector2D.set_flowAngleDelegate set_flowAngleDelegateField = IL2CPP.ResolveICall<BuoyancyEffector2D.set_flowAngleDelegate>("UnityEngine.BuoyancyEffector2D::set_flowAngle");

		// Token: 0x04000294 RID: 660
		private static readonly BuoyancyEffector2D.get_flowMagnitudeDelegate get_flowMagnitudeDelegateField = IL2CPP.ResolveICall<BuoyancyEffector2D.get_flowMagnitudeDelegate>("UnityEngine.BuoyancyEffector2D::get_flowMagnitude");

		// Token: 0x04000295 RID: 661
		private static readonly BuoyancyEffector2D.set_flowMagnitudeDelegate set_flowMagnitudeDelegateField = IL2CPP.ResolveICall<BuoyancyEffector2D.set_flowMagnitudeDelegate>("UnityEngine.BuoyancyEffector2D::set_flowMagnitude");

		// Token: 0x04000296 RID: 662
		private static readonly BuoyancyEffector2D.get_flowVariationDelegate get_flowVariationDelegateField = IL2CPP.ResolveICall<BuoyancyEffector2D.get_flowVariationDelegate>("UnityEngine.BuoyancyEffector2D::get_flowVariation");

		// Token: 0x04000297 RID: 663
		private static readonly BuoyancyEffector2D.set_flowVariationDelegate set_flowVariationDelegateField = IL2CPP.ResolveICall<BuoyancyEffector2D.set_flowVariationDelegate>("UnityEngine.BuoyancyEffector2D::set_flowVariation");

		// Token: 0x020001D7 RID: 471
		// (Invoke) Token: 0x060007D5 RID: 2005
		private delegate float get_surfaceLevelDelegate(IntPtr @this);

		// Token: 0x020001D8 RID: 472
		// (Invoke) Token: 0x060007D7 RID: 2007
		private delegate void set_surfaceLevelDelegate(IntPtr @this, float value);

		// Token: 0x020001D9 RID: 473
		// (Invoke) Token: 0x060007D9 RID: 2009
		private delegate float get_densityDelegate(IntPtr @this);

		// Token: 0x020001DA RID: 474
		// (Invoke) Token: 0x060007DB RID: 2011
		private delegate void set_densityDelegate(IntPtr @this, float value);

		// Token: 0x020001DB RID: 475
		// (Invoke) Token: 0x060007DD RID: 2013
		private delegate float get_linearDragDelegate(IntPtr @this);

		// Token: 0x020001DC RID: 476
		// (Invoke) Token: 0x060007DF RID: 2015
		private delegate void set_linearDragDelegate(IntPtr @this, float value);

		// Token: 0x020001DD RID: 477
		// (Invoke) Token: 0x060007E1 RID: 2017
		private delegate float get_angularDragDelegate(IntPtr @this);

		// Token: 0x020001DE RID: 478
		// (Invoke) Token: 0x060007E3 RID: 2019
		private delegate void set_angularDragDelegate(IntPtr @this, float value);

		// Token: 0x020001DF RID: 479
		// (Invoke) Token: 0x060007E5 RID: 2021
		private delegate float get_flowAngleDelegate(IntPtr @this);

		// Token: 0x020001E0 RID: 480
		// (Invoke) Token: 0x060007E7 RID: 2023
		private delegate void set_flowAngleDelegate(IntPtr @this, float value);

		// Token: 0x020001E1 RID: 481
		// (Invoke) Token: 0x060007E9 RID: 2025
		private delegate float get_flowMagnitudeDelegate(IntPtr @this);

		// Token: 0x020001E2 RID: 482
		// (Invoke) Token: 0x060007EB RID: 2027
		private delegate void set_flowMagnitudeDelegate(IntPtr @this, float value);

		// Token: 0x020001E3 RID: 483
		// (Invoke) Token: 0x060007ED RID: 2029
		private delegate float get_flowVariationDelegate(IntPtr @this);

		// Token: 0x020001E4 RID: 484
		// (Invoke) Token: 0x060007EF RID: 2031
		private delegate void set_flowVariationDelegate(IntPtr @this, float value);
	}
}
