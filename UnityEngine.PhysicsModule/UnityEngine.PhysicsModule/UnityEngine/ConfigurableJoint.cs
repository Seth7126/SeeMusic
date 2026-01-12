using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x020001A8 RID: 424
	public class ConfigurableJoint : Joint
	{
		// Token: 0x17000122 RID: 290
		// (get) Token: 0x0600070C RID: 1804 RVA: 0x0000C450 File Offset: 0x0000A650
		// (set) Token: 0x0600070D RID: 1805 RVA: 0x0000C466 File Offset: 0x0000A666
		public Vector3 secondaryAxis
		{
			get
			{
				Vector3 vector;
				this.get_secondaryAxis_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_secondaryAxis_Injected(ref value);
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x0600070E RID: 1806 RVA: 0x0000C470 File Offset: 0x0000A670
		// (set) Token: 0x06000710 RID: 1808 RVA: 0x0000C833 File Offset: 0x0000AA33
		public ConfigurableJointMotion xMotion
		{
			get
			{
				return ConfigurableJoint.get_xMotionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ConfigurableJoint.set_xMotionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000711 RID: 1809 RVA: 0x0000C849 File Offset: 0x0000AA49
		// (set) Token: 0x06000712 RID: 1810 RVA: 0x0000C85B File Offset: 0x0000AA5B
		public ConfigurableJointMotion yMotion
		{
			get
			{
				return ConfigurableJoint.get_yMotionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ConfigurableJoint.set_yMotionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000713 RID: 1811 RVA: 0x0000C871 File Offset: 0x0000AA71
		// (set) Token: 0x06000714 RID: 1812 RVA: 0x0000C883 File Offset: 0x0000AA83
		public ConfigurableJointMotion zMotion
		{
			get
			{
				return ConfigurableJoint.get_zMotionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ConfigurableJoint.set_zMotionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000715 RID: 1813 RVA: 0x0000C899 File Offset: 0x0000AA99
		// (set) Token: 0x06000716 RID: 1814 RVA: 0x0000C8AB File Offset: 0x0000AAAB
		public ConfigurableJointMotion angularXMotion
		{
			get
			{
				return ConfigurableJoint.get_angularXMotionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ConfigurableJoint.set_angularXMotionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000717 RID: 1815 RVA: 0x0000C8C1 File Offset: 0x0000AAC1
		// (set) Token: 0x06000718 RID: 1816 RVA: 0x0000C8D3 File Offset: 0x0000AAD3
		public ConfigurableJointMotion angularYMotion
		{
			get
			{
				return ConfigurableJoint.get_angularYMotionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ConfigurableJoint.set_angularYMotionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000719 RID: 1817 RVA: 0x0000C8E9 File Offset: 0x0000AAE9
		// (set) Token: 0x0600071A RID: 1818 RVA: 0x0000C8FB File Offset: 0x0000AAFB
		public ConfigurableJointMotion angularZMotion
		{
			get
			{
				return ConfigurableJoint.get_angularZMotionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ConfigurableJoint.set_angularZMotionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x0600071B RID: 1819 RVA: 0x0000C914 File Offset: 0x0000AB14
		// (set) Token: 0x0600071C RID: 1820 RVA: 0x0000C92A File Offset: 0x0000AB2A
		public SoftJointLimitSpring linearLimitSpring
		{
			get
			{
				SoftJointLimitSpring softJointLimitSpring;
				this.get_linearLimitSpring_Injected(out softJointLimitSpring);
				return softJointLimitSpring;
			}
			set
			{
				this.set_linearLimitSpring_Injected(ref value);
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x0600071D RID: 1821 RVA: 0x0000C934 File Offset: 0x0000AB34
		// (set) Token: 0x0600071E RID: 1822 RVA: 0x0000C94A File Offset: 0x0000AB4A
		public SoftJointLimitSpring angularXLimitSpring
		{
			get
			{
				SoftJointLimitSpring softJointLimitSpring;
				this.get_angularXLimitSpring_Injected(out softJointLimitSpring);
				return softJointLimitSpring;
			}
			set
			{
				this.set_angularXLimitSpring_Injected(ref value);
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x0600071F RID: 1823 RVA: 0x0000C954 File Offset: 0x0000AB54
		// (set) Token: 0x06000720 RID: 1824 RVA: 0x0000C96A File Offset: 0x0000AB6A
		public SoftJointLimitSpring angularYZLimitSpring
		{
			get
			{
				SoftJointLimitSpring softJointLimitSpring;
				this.get_angularYZLimitSpring_Injected(out softJointLimitSpring);
				return softJointLimitSpring;
			}
			set
			{
				this.set_angularYZLimitSpring_Injected(ref value);
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000721 RID: 1825 RVA: 0x0000C974 File Offset: 0x0000AB74
		// (set) Token: 0x06000722 RID: 1826 RVA: 0x0000C98A File Offset: 0x0000AB8A
		public SoftJointLimit linearLimit
		{
			get
			{
				SoftJointLimit softJointLimit;
				this.get_linearLimit_Injected(out softJointLimit);
				return softJointLimit;
			}
			set
			{
				this.set_linearLimit_Injected(ref value);
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000723 RID: 1827 RVA: 0x0000C994 File Offset: 0x0000AB94
		// (set) Token: 0x06000724 RID: 1828 RVA: 0x0000C9AA File Offset: 0x0000ABAA
		public SoftJointLimit lowAngularXLimit
		{
			get
			{
				SoftJointLimit softJointLimit;
				this.get_lowAngularXLimit_Injected(out softJointLimit);
				return softJointLimit;
			}
			set
			{
				this.set_lowAngularXLimit_Injected(ref value);
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000725 RID: 1829 RVA: 0x0000C9B4 File Offset: 0x0000ABB4
		// (set) Token: 0x06000726 RID: 1830 RVA: 0x0000C9CA File Offset: 0x0000ABCA
		public SoftJointLimit highAngularXLimit
		{
			get
			{
				SoftJointLimit softJointLimit;
				this.get_highAngularXLimit_Injected(out softJointLimit);
				return softJointLimit;
			}
			set
			{
				this.set_highAngularXLimit_Injected(ref value);
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000727 RID: 1831 RVA: 0x0000C9D4 File Offset: 0x0000ABD4
		// (set) Token: 0x06000728 RID: 1832 RVA: 0x0000C9EA File Offset: 0x0000ABEA
		public SoftJointLimit angularYLimit
		{
			get
			{
				SoftJointLimit softJointLimit;
				this.get_angularYLimit_Injected(out softJointLimit);
				return softJointLimit;
			}
			set
			{
				this.set_angularYLimit_Injected(ref value);
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000729 RID: 1833 RVA: 0x0000C9F4 File Offset: 0x0000ABF4
		// (set) Token: 0x0600072A RID: 1834 RVA: 0x0000CA0A File Offset: 0x0000AC0A
		public SoftJointLimit angularZLimit
		{
			get
			{
				SoftJointLimit softJointLimit;
				this.get_angularZLimit_Injected(out softJointLimit);
				return softJointLimit;
			}
			set
			{
				this.set_angularZLimit_Injected(ref value);
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x0600072B RID: 1835 RVA: 0x0000CA14 File Offset: 0x0000AC14
		// (set) Token: 0x0600072C RID: 1836 RVA: 0x0000CA2A File Offset: 0x0000AC2A
		public Vector3 targetPosition
		{
			get
			{
				Vector3 vector;
				this.get_targetPosition_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_targetPosition_Injected(ref value);
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x0600072D RID: 1837 RVA: 0x0000CA34 File Offset: 0x0000AC34
		// (set) Token: 0x0600072E RID: 1838 RVA: 0x0000CA4A File Offset: 0x0000AC4A
		public Vector3 targetVelocity
		{
			get
			{
				Vector3 vector;
				this.get_targetVelocity_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_targetVelocity_Injected(ref value);
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x0600072F RID: 1839 RVA: 0x0000CA54 File Offset: 0x0000AC54
		// (set) Token: 0x06000730 RID: 1840 RVA: 0x0000CA6A File Offset: 0x0000AC6A
		public JointDrive xDrive
		{
			get
			{
				JointDrive jointDrive;
				this.get_xDrive_Injected(out jointDrive);
				return jointDrive;
			}
			set
			{
				this.set_xDrive_Injected(ref value);
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000731 RID: 1841 RVA: 0x0000CA74 File Offset: 0x0000AC74
		// (set) Token: 0x06000732 RID: 1842 RVA: 0x0000CA8A File Offset: 0x0000AC8A
		public JointDrive yDrive
		{
			get
			{
				JointDrive jointDrive;
				this.get_yDrive_Injected(out jointDrive);
				return jointDrive;
			}
			set
			{
				this.set_yDrive_Injected(ref value);
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000733 RID: 1843 RVA: 0x0000CA94 File Offset: 0x0000AC94
		// (set) Token: 0x06000734 RID: 1844 RVA: 0x0000CAAA File Offset: 0x0000ACAA
		public JointDrive zDrive
		{
			get
			{
				JointDrive jointDrive;
				this.get_zDrive_Injected(out jointDrive);
				return jointDrive;
			}
			set
			{
				this.set_zDrive_Injected(ref value);
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000735 RID: 1845 RVA: 0x0000CAB4 File Offset: 0x0000ACB4
		// (set) Token: 0x06000736 RID: 1846 RVA: 0x0000CACA File Offset: 0x0000ACCA
		public Quaternion targetRotation
		{
			get
			{
				Quaternion quaternion;
				this.get_targetRotation_Injected(out quaternion);
				return quaternion;
			}
			set
			{
				this.set_targetRotation_Injected(ref value);
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000737 RID: 1847 RVA: 0x0000CAD4 File Offset: 0x0000ACD4
		// (set) Token: 0x06000738 RID: 1848 RVA: 0x0000CAEA File Offset: 0x0000ACEA
		public Vector3 targetAngularVelocity
		{
			get
			{
				Vector3 vector;
				this.get_targetAngularVelocity_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_targetAngularVelocity_Injected(ref value);
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000739 RID: 1849 RVA: 0x0000CAF4 File Offset: 0x0000ACF4
		// (set) Token: 0x0600073A RID: 1850 RVA: 0x0000CB06 File Offset: 0x0000AD06
		public RotationDriveMode rotationDriveMode
		{
			get
			{
				return ConfigurableJoint.get_rotationDriveModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ConfigurableJoint.set_rotationDriveModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x0600073B RID: 1851 RVA: 0x0000CB1C File Offset: 0x0000AD1C
		// (set) Token: 0x0600073C RID: 1852 RVA: 0x0000CB32 File Offset: 0x0000AD32
		public JointDrive angularXDrive
		{
			get
			{
				JointDrive jointDrive;
				this.get_angularXDrive_Injected(out jointDrive);
				return jointDrive;
			}
			set
			{
				this.set_angularXDrive_Injected(ref value);
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x0600073D RID: 1853 RVA: 0x0000CB3C File Offset: 0x0000AD3C
		// (set) Token: 0x0600073E RID: 1854 RVA: 0x0000CB52 File Offset: 0x0000AD52
		public JointDrive angularYZDrive
		{
			get
			{
				JointDrive jointDrive;
				this.get_angularYZDrive_Injected(out jointDrive);
				return jointDrive;
			}
			set
			{
				this.set_angularYZDrive_Injected(ref value);
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x0600073F RID: 1855 RVA: 0x0000CB5C File Offset: 0x0000AD5C
		// (set) Token: 0x06000740 RID: 1856 RVA: 0x0000CB72 File Offset: 0x0000AD72
		public JointDrive slerpDrive
		{
			get
			{
				JointDrive jointDrive;
				this.get_slerpDrive_Injected(out jointDrive);
				return jointDrive;
			}
			set
			{
				this.set_slerpDrive_Injected(ref value);
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000741 RID: 1857 RVA: 0x0000CB7C File Offset: 0x0000AD7C
		// (set) Token: 0x06000742 RID: 1858 RVA: 0x0000CB8E File Offset: 0x0000AD8E
		public JointProjectionMode projectionMode
		{
			get
			{
				return ConfigurableJoint.get_projectionModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ConfigurableJoint.set_projectionModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000743 RID: 1859 RVA: 0x0000CBA4 File Offset: 0x0000ADA4
		// (set) Token: 0x06000744 RID: 1860 RVA: 0x0000CBB6 File Offset: 0x0000ADB6
		public float projectionDistance
		{
			get
			{
				return ConfigurableJoint.get_projectionDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ConfigurableJoint.set_projectionDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000745 RID: 1861 RVA: 0x0000CBCC File Offset: 0x0000ADCC
		// (set) Token: 0x06000746 RID: 1862 RVA: 0x0000CBDE File Offset: 0x0000ADDE
		public float projectionAngle
		{
			get
			{
				return ConfigurableJoint.get_projectionAngleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ConfigurableJoint.set_projectionAngleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000747 RID: 1863 RVA: 0x0000CBF4 File Offset: 0x0000ADF4
		// (set) Token: 0x06000748 RID: 1864 RVA: 0x0000CC06 File Offset: 0x0000AE06
		public bool configuredInWorldSpace
		{
			get
			{
				return ConfigurableJoint.get_configuredInWorldSpaceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ConfigurableJoint.set_configuredInWorldSpaceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000749 RID: 1865 RVA: 0x0000CC1C File Offset: 0x0000AE1C
		// (set) Token: 0x0600074A RID: 1866 RVA: 0x0000CC2E File Offset: 0x0000AE2E
		public bool swapBodies
		{
			get
			{
				return ConfigurableJoint.get_swapBodiesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ConfigurableJoint.set_swapBodiesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x0600074B RID: 1867 RVA: 0x0000CC44 File Offset: 0x0000AE44
		public void get_secondaryAxis_Injected(out Vector3 ret)
		{
			ConfigurableJoint.get_secondaryAxis_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x0000CC5A File Offset: 0x0000AE5A
		public void set_secondaryAxis_Injected(ref Vector3 value)
		{
			ConfigurableJoint.set_secondaryAxis_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x0600074D RID: 1869 RVA: 0x0000CC70 File Offset: 0x0000AE70
		public void get_linearLimitSpring_Injected(out SoftJointLimitSpring ret)
		{
			ConfigurableJoint.get_linearLimitSpring_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x0000CC86 File Offset: 0x0000AE86
		public void set_linearLimitSpring_Injected(ref SoftJointLimitSpring value)
		{
			ConfigurableJoint.set_linearLimitSpring_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x0600074F RID: 1871 RVA: 0x0000CC9C File Offset: 0x0000AE9C
		public void get_angularXLimitSpring_Injected(out SoftJointLimitSpring ret)
		{
			ConfigurableJoint.get_angularXLimitSpring_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x0000CCB2 File Offset: 0x0000AEB2
		public void set_angularXLimitSpring_Injected(ref SoftJointLimitSpring value)
		{
			ConfigurableJoint.set_angularXLimitSpring_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000751 RID: 1873 RVA: 0x0000CCC8 File Offset: 0x0000AEC8
		public void get_angularYZLimitSpring_Injected(out SoftJointLimitSpring ret)
		{
			ConfigurableJoint.get_angularYZLimitSpring_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000752 RID: 1874 RVA: 0x0000CCDE File Offset: 0x0000AEDE
		public void set_angularYZLimitSpring_Injected(ref SoftJointLimitSpring value)
		{
			ConfigurableJoint.set_angularYZLimitSpring_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000753 RID: 1875 RVA: 0x0000CCF4 File Offset: 0x0000AEF4
		public void get_linearLimit_Injected(out SoftJointLimit ret)
		{
			ConfigurableJoint.get_linearLimit_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000754 RID: 1876 RVA: 0x0000CD0A File Offset: 0x0000AF0A
		public void set_linearLimit_Injected(ref SoftJointLimit value)
		{
			ConfigurableJoint.set_linearLimit_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000755 RID: 1877 RVA: 0x0000CD20 File Offset: 0x0000AF20
		public void get_lowAngularXLimit_Injected(out SoftJointLimit ret)
		{
			ConfigurableJoint.get_lowAngularXLimit_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000756 RID: 1878 RVA: 0x0000CD36 File Offset: 0x0000AF36
		public void set_lowAngularXLimit_Injected(ref SoftJointLimit value)
		{
			ConfigurableJoint.set_lowAngularXLimit_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x0000CD4C File Offset: 0x0000AF4C
		public void get_highAngularXLimit_Injected(out SoftJointLimit ret)
		{
			ConfigurableJoint.get_highAngularXLimit_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x0000CD62 File Offset: 0x0000AF62
		public void set_highAngularXLimit_Injected(ref SoftJointLimit value)
		{
			ConfigurableJoint.set_highAngularXLimit_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x0000CD78 File Offset: 0x0000AF78
		public void get_angularYLimit_Injected(out SoftJointLimit ret)
		{
			ConfigurableJoint.get_angularYLimit_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x0000CD8E File Offset: 0x0000AF8E
		public void set_angularYLimit_Injected(ref SoftJointLimit value)
		{
			ConfigurableJoint.set_angularYLimit_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x0000CDA4 File Offset: 0x0000AFA4
		public void get_angularZLimit_Injected(out SoftJointLimit ret)
		{
			ConfigurableJoint.get_angularZLimit_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x0000CDBA File Offset: 0x0000AFBA
		public void set_angularZLimit_Injected(ref SoftJointLimit value)
		{
			ConfigurableJoint.set_angularZLimit_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x0000CDD0 File Offset: 0x0000AFD0
		public void get_targetPosition_Injected(out Vector3 ret)
		{
			ConfigurableJoint.get_targetPosition_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x0000CDE6 File Offset: 0x0000AFE6
		public void set_targetPosition_Injected(ref Vector3 value)
		{
			ConfigurableJoint.set_targetPosition_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x0000CDFC File Offset: 0x0000AFFC
		public void get_targetVelocity_Injected(out Vector3 ret)
		{
			ConfigurableJoint.get_targetVelocity_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000760 RID: 1888 RVA: 0x0000CE12 File Offset: 0x0000B012
		public void set_targetVelocity_Injected(ref Vector3 value)
		{
			ConfigurableJoint.set_targetVelocity_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x0000CE28 File Offset: 0x0000B028
		public void get_xDrive_Injected(out JointDrive ret)
		{
			ConfigurableJoint.get_xDrive_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x0000CE3E File Offset: 0x0000B03E
		public void set_xDrive_Injected(ref JointDrive value)
		{
			ConfigurableJoint.set_xDrive_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000763 RID: 1891 RVA: 0x0000CE54 File Offset: 0x0000B054
		public void get_yDrive_Injected(out JointDrive ret)
		{
			ConfigurableJoint.get_yDrive_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000764 RID: 1892 RVA: 0x0000CE6A File Offset: 0x0000B06A
		public void set_yDrive_Injected(ref JointDrive value)
		{
			ConfigurableJoint.set_yDrive_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000765 RID: 1893 RVA: 0x0000CE80 File Offset: 0x0000B080
		public void get_zDrive_Injected(out JointDrive ret)
		{
			ConfigurableJoint.get_zDrive_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000766 RID: 1894 RVA: 0x0000CE96 File Offset: 0x0000B096
		public void set_zDrive_Injected(ref JointDrive value)
		{
			ConfigurableJoint.set_zDrive_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000767 RID: 1895 RVA: 0x0000CEAC File Offset: 0x0000B0AC
		public void get_targetRotation_Injected(out Quaternion ret)
		{
			ConfigurableJoint.get_targetRotation_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000768 RID: 1896 RVA: 0x0000CEC2 File Offset: 0x0000B0C2
		public void set_targetRotation_Injected(ref Quaternion value)
		{
			ConfigurableJoint.set_targetRotation_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x0000CED8 File Offset: 0x0000B0D8
		public void get_targetAngularVelocity_Injected(out Vector3 ret)
		{
			ConfigurableJoint.get_targetAngularVelocity_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x0000CEEE File Offset: 0x0000B0EE
		public void set_targetAngularVelocity_Injected(ref Vector3 value)
		{
			ConfigurableJoint.set_targetAngularVelocity_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x0000CF04 File Offset: 0x0000B104
		public void get_angularXDrive_Injected(out JointDrive ret)
		{
			ConfigurableJoint.get_angularXDrive_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x0000CF1A File Offset: 0x0000B11A
		public void set_angularXDrive_Injected(ref JointDrive value)
		{
			ConfigurableJoint.set_angularXDrive_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x0000CF30 File Offset: 0x0000B130
		public void get_angularYZDrive_Injected(out JointDrive ret)
		{
			ConfigurableJoint.get_angularYZDrive_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x0600076E RID: 1902 RVA: 0x0000CF46 File Offset: 0x0000B146
		public void set_angularYZDrive_Injected(ref JointDrive value)
		{
			ConfigurableJoint.set_angularYZDrive_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x0600076F RID: 1903 RVA: 0x0000CF5C File Offset: 0x0000B15C
		public void get_slerpDrive_Injected(out JointDrive ret)
		{
			ConfigurableJoint.get_slerpDrive_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x0000CF72 File Offset: 0x0000B172
		public void set_slerpDrive_Injected(ref JointDrive value)
		{
			ConfigurableJoint.set_slerpDrive_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x0400027F RID: 639
		private static readonly ConfigurableJoint.get_xMotionDelegate get_xMotionDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.get_xMotionDelegate>("UnityEngine.ConfigurableJoint::get_xMotion");

		// Token: 0x04000280 RID: 640
		private static readonly ConfigurableJoint.set_xMotionDelegate set_xMotionDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.set_xMotionDelegate>("UnityEngine.ConfigurableJoint::set_xMotion");

		// Token: 0x04000281 RID: 641
		private static readonly ConfigurableJoint.get_yMotionDelegate get_yMotionDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.get_yMotionDelegate>("UnityEngine.ConfigurableJoint::get_yMotion");

		// Token: 0x04000282 RID: 642
		private static readonly ConfigurableJoint.set_yMotionDelegate set_yMotionDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.set_yMotionDelegate>("UnityEngine.ConfigurableJoint::set_yMotion");

		// Token: 0x04000283 RID: 643
		private static readonly ConfigurableJoint.get_zMotionDelegate get_zMotionDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.get_zMotionDelegate>("UnityEngine.ConfigurableJoint::get_zMotion");

		// Token: 0x04000284 RID: 644
		private static readonly ConfigurableJoint.set_zMotionDelegate set_zMotionDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.set_zMotionDelegate>("UnityEngine.ConfigurableJoint::set_zMotion");

		// Token: 0x04000285 RID: 645
		private static readonly ConfigurableJoint.get_angularXMotionDelegate get_angularXMotionDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.get_angularXMotionDelegate>("UnityEngine.ConfigurableJoint::get_angularXMotion");

		// Token: 0x04000286 RID: 646
		private static readonly ConfigurableJoint.set_angularXMotionDelegate set_angularXMotionDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.set_angularXMotionDelegate>("UnityEngine.ConfigurableJoint::set_angularXMotion");

		// Token: 0x04000287 RID: 647
		private static readonly ConfigurableJoint.get_angularYMotionDelegate get_angularYMotionDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.get_angularYMotionDelegate>("UnityEngine.ConfigurableJoint::get_angularYMotion");

		// Token: 0x04000288 RID: 648
		private static readonly ConfigurableJoint.set_angularYMotionDelegate set_angularYMotionDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.set_angularYMotionDelegate>("UnityEngine.ConfigurableJoint::set_angularYMotion");

		// Token: 0x04000289 RID: 649
		private static readonly ConfigurableJoint.get_angularZMotionDelegate get_angularZMotionDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.get_angularZMotionDelegate>("UnityEngine.ConfigurableJoint::get_angularZMotion");

		// Token: 0x0400028A RID: 650
		private static readonly ConfigurableJoint.set_angularZMotionDelegate set_angularZMotionDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.set_angularZMotionDelegate>("UnityEngine.ConfigurableJoint::set_angularZMotion");

		// Token: 0x0400028B RID: 651
		private static readonly ConfigurableJoint.get_rotationDriveModeDelegate get_rotationDriveModeDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.get_rotationDriveModeDelegate>("UnityEngine.ConfigurableJoint::get_rotationDriveMode");

		// Token: 0x0400028C RID: 652
		private static readonly ConfigurableJoint.set_rotationDriveModeDelegate set_rotationDriveModeDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.set_rotationDriveModeDelegate>("UnityEngine.ConfigurableJoint::set_rotationDriveMode");

		// Token: 0x0400028D RID: 653
		private static readonly ConfigurableJoint.get_projectionModeDelegate get_projectionModeDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.get_projectionModeDelegate>("UnityEngine.ConfigurableJoint::get_projectionMode");

		// Token: 0x0400028E RID: 654
		private static readonly ConfigurableJoint.set_projectionModeDelegate set_projectionModeDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.set_projectionModeDelegate>("UnityEngine.ConfigurableJoint::set_projectionMode");

		// Token: 0x0400028F RID: 655
		private static readonly ConfigurableJoint.get_projectionDistanceDelegate get_projectionDistanceDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.get_projectionDistanceDelegate>("UnityEngine.ConfigurableJoint::get_projectionDistance");

		// Token: 0x04000290 RID: 656
		private static readonly ConfigurableJoint.set_projectionDistanceDelegate set_projectionDistanceDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.set_projectionDistanceDelegate>("UnityEngine.ConfigurableJoint::set_projectionDistance");

		// Token: 0x04000291 RID: 657
		private static readonly ConfigurableJoint.get_projectionAngleDelegate get_projectionAngleDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.get_projectionAngleDelegate>("UnityEngine.ConfigurableJoint::get_projectionAngle");

		// Token: 0x04000292 RID: 658
		private static readonly ConfigurableJoint.set_projectionAngleDelegate set_projectionAngleDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.set_projectionAngleDelegate>("UnityEngine.ConfigurableJoint::set_projectionAngle");

		// Token: 0x04000293 RID: 659
		private static readonly ConfigurableJoint.get_configuredInWorldSpaceDelegate get_configuredInWorldSpaceDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.get_configuredInWorldSpaceDelegate>("UnityEngine.ConfigurableJoint::get_configuredInWorldSpace");

		// Token: 0x04000294 RID: 660
		private static readonly ConfigurableJoint.set_configuredInWorldSpaceDelegate set_configuredInWorldSpaceDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.set_configuredInWorldSpaceDelegate>("UnityEngine.ConfigurableJoint::set_configuredInWorldSpace");

		// Token: 0x04000295 RID: 661
		private static readonly ConfigurableJoint.get_swapBodiesDelegate get_swapBodiesDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.get_swapBodiesDelegate>("UnityEngine.ConfigurableJoint::get_swapBodies");

		// Token: 0x04000296 RID: 662
		private static readonly ConfigurableJoint.set_swapBodiesDelegate set_swapBodiesDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.set_swapBodiesDelegate>("UnityEngine.ConfigurableJoint::set_swapBodies");

		// Token: 0x04000297 RID: 663
		private static readonly ConfigurableJoint.get_secondaryAxis_InjectedDelegate get_secondaryAxis_InjectedDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.get_secondaryAxis_InjectedDelegate>("UnityEngine.ConfigurableJoint::get_secondaryAxis_Injected");

		// Token: 0x04000298 RID: 664
		private static readonly ConfigurableJoint.set_secondaryAxis_InjectedDelegate set_secondaryAxis_InjectedDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.set_secondaryAxis_InjectedDelegate>("UnityEngine.ConfigurableJoint::set_secondaryAxis_Injected");

		// Token: 0x04000299 RID: 665
		private static readonly ConfigurableJoint.get_linearLimitSpring_InjectedDelegate get_linearLimitSpring_InjectedDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.get_linearLimitSpring_InjectedDelegate>("UnityEngine.ConfigurableJoint::get_linearLimitSpring_Injected");

		// Token: 0x0400029A RID: 666
		private static readonly ConfigurableJoint.set_linearLimitSpring_InjectedDelegate set_linearLimitSpring_InjectedDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.set_linearLimitSpring_InjectedDelegate>("UnityEngine.ConfigurableJoint::set_linearLimitSpring_Injected");

		// Token: 0x0400029B RID: 667
		private static readonly ConfigurableJoint.get_angularXLimitSpring_InjectedDelegate get_angularXLimitSpring_InjectedDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.get_angularXLimitSpring_InjectedDelegate>("UnityEngine.ConfigurableJoint::get_angularXLimitSpring_Injected");

		// Token: 0x0400029C RID: 668
		private static readonly ConfigurableJoint.set_angularXLimitSpring_InjectedDelegate set_angularXLimitSpring_InjectedDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.set_angularXLimitSpring_InjectedDelegate>("UnityEngine.ConfigurableJoint::set_angularXLimitSpring_Injected");

		// Token: 0x0400029D RID: 669
		private static readonly ConfigurableJoint.get_angularYZLimitSpring_InjectedDelegate get_angularYZLimitSpring_InjectedDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.get_angularYZLimitSpring_InjectedDelegate>("UnityEngine.ConfigurableJoint::get_angularYZLimitSpring_Injected");

		// Token: 0x0400029E RID: 670
		private static readonly ConfigurableJoint.set_angularYZLimitSpring_InjectedDelegate set_angularYZLimitSpring_InjectedDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.set_angularYZLimitSpring_InjectedDelegate>("UnityEngine.ConfigurableJoint::set_angularYZLimitSpring_Injected");

		// Token: 0x0400029F RID: 671
		private static readonly ConfigurableJoint.get_linearLimit_InjectedDelegate get_linearLimit_InjectedDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.get_linearLimit_InjectedDelegate>("UnityEngine.ConfigurableJoint::get_linearLimit_Injected");

		// Token: 0x040002A0 RID: 672
		private static readonly ConfigurableJoint.set_linearLimit_InjectedDelegate set_linearLimit_InjectedDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.set_linearLimit_InjectedDelegate>("UnityEngine.ConfigurableJoint::set_linearLimit_Injected");

		// Token: 0x040002A1 RID: 673
		private static readonly ConfigurableJoint.get_lowAngularXLimit_InjectedDelegate get_lowAngularXLimit_InjectedDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.get_lowAngularXLimit_InjectedDelegate>("UnityEngine.ConfigurableJoint::get_lowAngularXLimit_Injected");

		// Token: 0x040002A2 RID: 674
		private static readonly ConfigurableJoint.set_lowAngularXLimit_InjectedDelegate set_lowAngularXLimit_InjectedDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.set_lowAngularXLimit_InjectedDelegate>("UnityEngine.ConfigurableJoint::set_lowAngularXLimit_Injected");

		// Token: 0x040002A3 RID: 675
		private static readonly ConfigurableJoint.get_highAngularXLimit_InjectedDelegate get_highAngularXLimit_InjectedDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.get_highAngularXLimit_InjectedDelegate>("UnityEngine.ConfigurableJoint::get_highAngularXLimit_Injected");

		// Token: 0x040002A4 RID: 676
		private static readonly ConfigurableJoint.set_highAngularXLimit_InjectedDelegate set_highAngularXLimit_InjectedDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.set_highAngularXLimit_InjectedDelegate>("UnityEngine.ConfigurableJoint::set_highAngularXLimit_Injected");

		// Token: 0x040002A5 RID: 677
		private static readonly ConfigurableJoint.get_angularYLimit_InjectedDelegate get_angularYLimit_InjectedDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.get_angularYLimit_InjectedDelegate>("UnityEngine.ConfigurableJoint::get_angularYLimit_Injected");

		// Token: 0x040002A6 RID: 678
		private static readonly ConfigurableJoint.set_angularYLimit_InjectedDelegate set_angularYLimit_InjectedDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.set_angularYLimit_InjectedDelegate>("UnityEngine.ConfigurableJoint::set_angularYLimit_Injected");

		// Token: 0x040002A7 RID: 679
		private static readonly ConfigurableJoint.get_angularZLimit_InjectedDelegate get_angularZLimit_InjectedDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.get_angularZLimit_InjectedDelegate>("UnityEngine.ConfigurableJoint::get_angularZLimit_Injected");

		// Token: 0x040002A8 RID: 680
		private static readonly ConfigurableJoint.set_angularZLimit_InjectedDelegate set_angularZLimit_InjectedDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.set_angularZLimit_InjectedDelegate>("UnityEngine.ConfigurableJoint::set_angularZLimit_Injected");

		// Token: 0x040002A9 RID: 681
		private static readonly ConfigurableJoint.get_targetPosition_InjectedDelegate get_targetPosition_InjectedDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.get_targetPosition_InjectedDelegate>("UnityEngine.ConfigurableJoint::get_targetPosition_Injected");

		// Token: 0x040002AA RID: 682
		private static readonly ConfigurableJoint.set_targetPosition_InjectedDelegate set_targetPosition_InjectedDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.set_targetPosition_InjectedDelegate>("UnityEngine.ConfigurableJoint::set_targetPosition_Injected");

		// Token: 0x040002AB RID: 683
		private static readonly ConfigurableJoint.get_targetVelocity_InjectedDelegate get_targetVelocity_InjectedDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.get_targetVelocity_InjectedDelegate>("UnityEngine.ConfigurableJoint::get_targetVelocity_Injected");

		// Token: 0x040002AC RID: 684
		private static readonly ConfigurableJoint.set_targetVelocity_InjectedDelegate set_targetVelocity_InjectedDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.set_targetVelocity_InjectedDelegate>("UnityEngine.ConfigurableJoint::set_targetVelocity_Injected");

		// Token: 0x040002AD RID: 685
		private static readonly ConfigurableJoint.get_xDrive_InjectedDelegate get_xDrive_InjectedDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.get_xDrive_InjectedDelegate>("UnityEngine.ConfigurableJoint::get_xDrive_Injected");

		// Token: 0x040002AE RID: 686
		private static readonly ConfigurableJoint.set_xDrive_InjectedDelegate set_xDrive_InjectedDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.set_xDrive_InjectedDelegate>("UnityEngine.ConfigurableJoint::set_xDrive_Injected");

		// Token: 0x040002AF RID: 687
		private static readonly ConfigurableJoint.get_yDrive_InjectedDelegate get_yDrive_InjectedDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.get_yDrive_InjectedDelegate>("UnityEngine.ConfigurableJoint::get_yDrive_Injected");

		// Token: 0x040002B0 RID: 688
		private static readonly ConfigurableJoint.set_yDrive_InjectedDelegate set_yDrive_InjectedDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.set_yDrive_InjectedDelegate>("UnityEngine.ConfigurableJoint::set_yDrive_Injected");

		// Token: 0x040002B1 RID: 689
		private static readonly ConfigurableJoint.get_zDrive_InjectedDelegate get_zDrive_InjectedDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.get_zDrive_InjectedDelegate>("UnityEngine.ConfigurableJoint::get_zDrive_Injected");

		// Token: 0x040002B2 RID: 690
		private static readonly ConfigurableJoint.set_zDrive_InjectedDelegate set_zDrive_InjectedDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.set_zDrive_InjectedDelegate>("UnityEngine.ConfigurableJoint::set_zDrive_Injected");

		// Token: 0x040002B3 RID: 691
		private static readonly ConfigurableJoint.get_targetRotation_InjectedDelegate get_targetRotation_InjectedDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.get_targetRotation_InjectedDelegate>("UnityEngine.ConfigurableJoint::get_targetRotation_Injected");

		// Token: 0x040002B4 RID: 692
		private static readonly ConfigurableJoint.set_targetRotation_InjectedDelegate set_targetRotation_InjectedDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.set_targetRotation_InjectedDelegate>("UnityEngine.ConfigurableJoint::set_targetRotation_Injected");

		// Token: 0x040002B5 RID: 693
		private static readonly ConfigurableJoint.get_targetAngularVelocity_InjectedDelegate get_targetAngularVelocity_InjectedDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.get_targetAngularVelocity_InjectedDelegate>("UnityEngine.ConfigurableJoint::get_targetAngularVelocity_Injected");

		// Token: 0x040002B6 RID: 694
		private static readonly ConfigurableJoint.set_targetAngularVelocity_InjectedDelegate set_targetAngularVelocity_InjectedDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.set_targetAngularVelocity_InjectedDelegate>("UnityEngine.ConfigurableJoint::set_targetAngularVelocity_Injected");

		// Token: 0x040002B7 RID: 695
		private static readonly ConfigurableJoint.get_angularXDrive_InjectedDelegate get_angularXDrive_InjectedDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.get_angularXDrive_InjectedDelegate>("UnityEngine.ConfigurableJoint::get_angularXDrive_Injected");

		// Token: 0x040002B8 RID: 696
		private static readonly ConfigurableJoint.set_angularXDrive_InjectedDelegate set_angularXDrive_InjectedDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.set_angularXDrive_InjectedDelegate>("UnityEngine.ConfigurableJoint::set_angularXDrive_Injected");

		// Token: 0x040002B9 RID: 697
		private static readonly ConfigurableJoint.get_angularYZDrive_InjectedDelegate get_angularYZDrive_InjectedDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.get_angularYZDrive_InjectedDelegate>("UnityEngine.ConfigurableJoint::get_angularYZDrive_Injected");

		// Token: 0x040002BA RID: 698
		private static readonly ConfigurableJoint.set_angularYZDrive_InjectedDelegate set_angularYZDrive_InjectedDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.set_angularYZDrive_InjectedDelegate>("UnityEngine.ConfigurableJoint::set_angularYZDrive_Injected");

		// Token: 0x040002BB RID: 699
		private static readonly ConfigurableJoint.get_slerpDrive_InjectedDelegate get_slerpDrive_InjectedDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.get_slerpDrive_InjectedDelegate>("UnityEngine.ConfigurableJoint::get_slerpDrive_Injected");

		// Token: 0x040002BC RID: 700
		private static readonly ConfigurableJoint.set_slerpDrive_InjectedDelegate set_slerpDrive_InjectedDelegateField = IL2CPP.ResolveICall<ConfigurableJoint.set_slerpDrive_InjectedDelegate>("UnityEngine.ConfigurableJoint::set_slerpDrive_Injected");

		// Token: 0x020001A9 RID: 425
		// (Invoke) Token: 0x06000772 RID: 1906
		private delegate ConfigurableJointMotion get_xMotionDelegate(IntPtr @this);

		// Token: 0x020001AA RID: 426
		// (Invoke) Token: 0x06000774 RID: 1908
		private delegate void set_xMotionDelegate(IntPtr @this, ConfigurableJointMotion value);

		// Token: 0x020001AB RID: 427
		// (Invoke) Token: 0x06000776 RID: 1910
		private delegate ConfigurableJointMotion get_yMotionDelegate(IntPtr @this);

		// Token: 0x020001AC RID: 428
		// (Invoke) Token: 0x06000778 RID: 1912
		private delegate void set_yMotionDelegate(IntPtr @this, ConfigurableJointMotion value);

		// Token: 0x020001AD RID: 429
		// (Invoke) Token: 0x0600077A RID: 1914
		private delegate ConfigurableJointMotion get_zMotionDelegate(IntPtr @this);

		// Token: 0x020001AE RID: 430
		// (Invoke) Token: 0x0600077C RID: 1916
		private delegate void set_zMotionDelegate(IntPtr @this, ConfigurableJointMotion value);

		// Token: 0x020001AF RID: 431
		// (Invoke) Token: 0x0600077E RID: 1918
		private delegate ConfigurableJointMotion get_angularXMotionDelegate(IntPtr @this);

		// Token: 0x020001B0 RID: 432
		// (Invoke) Token: 0x06000780 RID: 1920
		private delegate void set_angularXMotionDelegate(IntPtr @this, ConfigurableJointMotion value);

		// Token: 0x020001B1 RID: 433
		// (Invoke) Token: 0x06000782 RID: 1922
		private delegate ConfigurableJointMotion get_angularYMotionDelegate(IntPtr @this);

		// Token: 0x020001B2 RID: 434
		// (Invoke) Token: 0x06000784 RID: 1924
		private delegate void set_angularYMotionDelegate(IntPtr @this, ConfigurableJointMotion value);

		// Token: 0x020001B3 RID: 435
		// (Invoke) Token: 0x06000786 RID: 1926
		private delegate ConfigurableJointMotion get_angularZMotionDelegate(IntPtr @this);

		// Token: 0x020001B4 RID: 436
		// (Invoke) Token: 0x06000788 RID: 1928
		private delegate void set_angularZMotionDelegate(IntPtr @this, ConfigurableJointMotion value);

		// Token: 0x020001B5 RID: 437
		// (Invoke) Token: 0x0600078A RID: 1930
		private delegate RotationDriveMode get_rotationDriveModeDelegate(IntPtr @this);

		// Token: 0x020001B6 RID: 438
		// (Invoke) Token: 0x0600078C RID: 1932
		private delegate void set_rotationDriveModeDelegate(IntPtr @this, RotationDriveMode value);

		// Token: 0x020001B7 RID: 439
		// (Invoke) Token: 0x0600078E RID: 1934
		private delegate JointProjectionMode get_projectionModeDelegate(IntPtr @this);

		// Token: 0x020001B8 RID: 440
		// (Invoke) Token: 0x06000790 RID: 1936
		private delegate void set_projectionModeDelegate(IntPtr @this, JointProjectionMode value);

		// Token: 0x020001B9 RID: 441
		// (Invoke) Token: 0x06000792 RID: 1938
		private delegate float get_projectionDistanceDelegate(IntPtr @this);

		// Token: 0x020001BA RID: 442
		// (Invoke) Token: 0x06000794 RID: 1940
		private delegate void set_projectionDistanceDelegate(IntPtr @this, float value);

		// Token: 0x020001BB RID: 443
		// (Invoke) Token: 0x06000796 RID: 1942
		private delegate float get_projectionAngleDelegate(IntPtr @this);

		// Token: 0x020001BC RID: 444
		// (Invoke) Token: 0x06000798 RID: 1944
		private delegate void set_projectionAngleDelegate(IntPtr @this, float value);

		// Token: 0x020001BD RID: 445
		// (Invoke) Token: 0x0600079A RID: 1946
		private delegate bool get_configuredInWorldSpaceDelegate(IntPtr @this);

		// Token: 0x020001BE RID: 446
		// (Invoke) Token: 0x0600079C RID: 1948
		private delegate void set_configuredInWorldSpaceDelegate(IntPtr @this, bool value);

		// Token: 0x020001BF RID: 447
		// (Invoke) Token: 0x0600079E RID: 1950
		private delegate bool get_swapBodiesDelegate(IntPtr @this);

		// Token: 0x020001C0 RID: 448
		// (Invoke) Token: 0x060007A0 RID: 1952
		private delegate void set_swapBodiesDelegate(IntPtr @this, bool value);

		// Token: 0x020001C1 RID: 449
		// (Invoke) Token: 0x060007A2 RID: 1954
		private delegate void get_secondaryAxis_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020001C2 RID: 450
		// (Invoke) Token: 0x060007A4 RID: 1956
		private delegate void set_secondaryAxis_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020001C3 RID: 451
		// (Invoke) Token: 0x060007A6 RID: 1958
		private delegate void get_linearLimitSpring_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020001C4 RID: 452
		// (Invoke) Token: 0x060007A8 RID: 1960
		private delegate void set_linearLimitSpring_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020001C5 RID: 453
		// (Invoke) Token: 0x060007AA RID: 1962
		private delegate void get_angularXLimitSpring_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020001C6 RID: 454
		// (Invoke) Token: 0x060007AC RID: 1964
		private delegate void set_angularXLimitSpring_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020001C7 RID: 455
		// (Invoke) Token: 0x060007AE RID: 1966
		private delegate void get_angularYZLimitSpring_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020001C8 RID: 456
		// (Invoke) Token: 0x060007B0 RID: 1968
		private delegate void set_angularYZLimitSpring_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020001C9 RID: 457
		// (Invoke) Token: 0x060007B2 RID: 1970
		private delegate void get_linearLimit_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020001CA RID: 458
		// (Invoke) Token: 0x060007B4 RID: 1972
		private delegate void set_linearLimit_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020001CB RID: 459
		// (Invoke) Token: 0x060007B6 RID: 1974
		private delegate void get_lowAngularXLimit_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020001CC RID: 460
		// (Invoke) Token: 0x060007B8 RID: 1976
		private delegate void set_lowAngularXLimit_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020001CD RID: 461
		// (Invoke) Token: 0x060007BA RID: 1978
		private delegate void get_highAngularXLimit_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020001CE RID: 462
		// (Invoke) Token: 0x060007BC RID: 1980
		private delegate void set_highAngularXLimit_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020001CF RID: 463
		// (Invoke) Token: 0x060007BE RID: 1982
		private delegate void get_angularYLimit_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020001D0 RID: 464
		// (Invoke) Token: 0x060007C0 RID: 1984
		private delegate void set_angularYLimit_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020001D1 RID: 465
		// (Invoke) Token: 0x060007C2 RID: 1986
		private delegate void get_angularZLimit_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020001D2 RID: 466
		// (Invoke) Token: 0x060007C4 RID: 1988
		private delegate void set_angularZLimit_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020001D3 RID: 467
		// (Invoke) Token: 0x060007C6 RID: 1990
		private delegate void get_targetPosition_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020001D4 RID: 468
		// (Invoke) Token: 0x060007C8 RID: 1992
		private delegate void set_targetPosition_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020001D5 RID: 469
		// (Invoke) Token: 0x060007CA RID: 1994
		private delegate void get_targetVelocity_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020001D6 RID: 470
		// (Invoke) Token: 0x060007CC RID: 1996
		private delegate void set_targetVelocity_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020001D7 RID: 471
		// (Invoke) Token: 0x060007CE RID: 1998
		private delegate void get_xDrive_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020001D8 RID: 472
		// (Invoke) Token: 0x060007D0 RID: 2000
		private delegate void set_xDrive_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020001D9 RID: 473
		// (Invoke) Token: 0x060007D2 RID: 2002
		private delegate void get_yDrive_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020001DA RID: 474
		// (Invoke) Token: 0x060007D4 RID: 2004
		private delegate void set_yDrive_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020001DB RID: 475
		// (Invoke) Token: 0x060007D6 RID: 2006
		private delegate void get_zDrive_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020001DC RID: 476
		// (Invoke) Token: 0x060007D8 RID: 2008
		private delegate void set_zDrive_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020001DD RID: 477
		// (Invoke) Token: 0x060007DA RID: 2010
		private delegate void get_targetRotation_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020001DE RID: 478
		// (Invoke) Token: 0x060007DC RID: 2012
		private delegate void set_targetRotation_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020001DF RID: 479
		// (Invoke) Token: 0x060007DE RID: 2014
		private delegate void get_targetAngularVelocity_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020001E0 RID: 480
		// (Invoke) Token: 0x060007E0 RID: 2016
		private delegate void set_targetAngularVelocity_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020001E1 RID: 481
		// (Invoke) Token: 0x060007E2 RID: 2018
		private delegate void get_angularXDrive_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020001E2 RID: 482
		// (Invoke) Token: 0x060007E4 RID: 2020
		private delegate void set_angularXDrive_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020001E3 RID: 483
		// (Invoke) Token: 0x060007E6 RID: 2022
		private delegate void get_angularYZDrive_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020001E4 RID: 484
		// (Invoke) Token: 0x060007E8 RID: 2024
		private delegate void set_angularYZDrive_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020001E5 RID: 485
		// (Invoke) Token: 0x060007EA RID: 2026
		private delegate void get_slerpDrive_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020001E6 RID: 486
		// (Invoke) Token: 0x060007EC RID: 2028
		private delegate void set_slerpDrive_InjectedDelegate(IntPtr @this, IntPtr value);
	}
}
