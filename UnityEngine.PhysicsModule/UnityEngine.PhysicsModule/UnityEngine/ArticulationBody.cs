using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine
{
	// Token: 0x020000D2 RID: 210
	public class ArticulationBody : Behaviour
	{
		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060003F6 RID: 1014 RVA: 0x00009D20 File Offset: 0x00007F20
		// (set) Token: 0x060003F8 RID: 1016 RVA: 0x0000A386 File Offset: 0x00008586
		public ArticulationJointType jointType
		{
			get
			{
				return ArticulationBody.get_jointTypeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ArticulationBody.set_jointTypeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060003F9 RID: 1017 RVA: 0x0000A39C File Offset: 0x0000859C
		// (set) Token: 0x060003FA RID: 1018 RVA: 0x0000A3B2 File Offset: 0x000085B2
		public Vector3 anchorPosition
		{
			get
			{
				Vector3 vector;
				this.get_anchorPosition_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_anchorPosition_Injected(ref value);
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060003FB RID: 1019 RVA: 0x0000A3BC File Offset: 0x000085BC
		// (set) Token: 0x060003FC RID: 1020 RVA: 0x0000A3D2 File Offset: 0x000085D2
		public Vector3 parentAnchorPosition
		{
			get
			{
				Vector3 vector;
				this.get_parentAnchorPosition_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_parentAnchorPosition_Injected(ref value);
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060003FD RID: 1021 RVA: 0x0000A3DC File Offset: 0x000085DC
		// (set) Token: 0x060003FE RID: 1022 RVA: 0x0000A3F2 File Offset: 0x000085F2
		public Quaternion anchorRotation
		{
			get
			{
				Quaternion quaternion;
				this.get_anchorRotation_Injected(out quaternion);
				return quaternion;
			}
			set
			{
				this.set_anchorRotation_Injected(ref value);
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060003FF RID: 1023 RVA: 0x0000A3FC File Offset: 0x000085FC
		// (set) Token: 0x06000400 RID: 1024 RVA: 0x0000A412 File Offset: 0x00008612
		public Quaternion parentAnchorRotation
		{
			get
			{
				Quaternion quaternion;
				this.get_parentAnchorRotation_Injected(out quaternion);
				return quaternion;
			}
			set
			{
				this.set_parentAnchorRotation_Injected(ref value);
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000401 RID: 1025 RVA: 0x0000A41C File Offset: 0x0000861C
		public bool isRoot
		{
			get
			{
				return ArticulationBody.get_isRootDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000402 RID: 1026 RVA: 0x0000A430 File Offset: 0x00008630
		// (set) Token: 0x06000403 RID: 1027 RVA: 0x0000A448 File Offset: 0x00008648
		public bool computeParentAnchor
		{
			get
			{
				return this.matchAnchors;
			}
			set
			{
				this.matchAnchors = value;
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000404 RID: 1028 RVA: 0x0000A453 File Offset: 0x00008653
		// (set) Token: 0x06000405 RID: 1029 RVA: 0x0000A465 File Offset: 0x00008665
		public bool matchAnchors
		{
			get
			{
				return ArticulationBody.get_matchAnchorsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ArticulationBody.set_matchAnchorsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000406 RID: 1030 RVA: 0x0000A47B File Offset: 0x0000867B
		// (set) Token: 0x06000407 RID: 1031 RVA: 0x0000A48D File Offset: 0x0000868D
		public ArticulationDofLock linearLockX
		{
			get
			{
				return ArticulationBody.get_linearLockXDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ArticulationBody.set_linearLockXDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000408 RID: 1032 RVA: 0x0000A4A3 File Offset: 0x000086A3
		// (set) Token: 0x06000409 RID: 1033 RVA: 0x0000A4B5 File Offset: 0x000086B5
		public ArticulationDofLock linearLockY
		{
			get
			{
				return ArticulationBody.get_linearLockYDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ArticulationBody.set_linearLockYDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x0600040A RID: 1034 RVA: 0x0000A4CB File Offset: 0x000086CB
		// (set) Token: 0x0600040B RID: 1035 RVA: 0x0000A4DD File Offset: 0x000086DD
		public ArticulationDofLock linearLockZ
		{
			get
			{
				return ArticulationBody.get_linearLockZDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ArticulationBody.set_linearLockZDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x0600040C RID: 1036 RVA: 0x0000A4F3 File Offset: 0x000086F3
		// (set) Token: 0x0600040D RID: 1037 RVA: 0x0000A505 File Offset: 0x00008705
		public ArticulationDofLock swingYLock
		{
			get
			{
				return ArticulationBody.get_swingYLockDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ArticulationBody.set_swingYLockDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x0600040E RID: 1038 RVA: 0x0000A51B File Offset: 0x0000871B
		// (set) Token: 0x0600040F RID: 1039 RVA: 0x0000A52D File Offset: 0x0000872D
		public ArticulationDofLock swingZLock
		{
			get
			{
				return ArticulationBody.get_swingZLockDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ArticulationBody.set_swingZLockDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000410 RID: 1040 RVA: 0x0000A543 File Offset: 0x00008743
		// (set) Token: 0x06000411 RID: 1041 RVA: 0x0000A555 File Offset: 0x00008755
		public ArticulationDofLock twistLock
		{
			get
			{
				return ArticulationBody.get_twistLockDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ArticulationBody.set_twistLockDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000412 RID: 1042 RVA: 0x0000A56C File Offset: 0x0000876C
		// (set) Token: 0x06000413 RID: 1043 RVA: 0x0000A582 File Offset: 0x00008782
		public ArticulationDrive xDrive
		{
			get
			{
				ArticulationDrive articulationDrive;
				this.get_xDrive_Injected(out articulationDrive);
				return articulationDrive;
			}
			set
			{
				this.set_xDrive_Injected(ref value);
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000414 RID: 1044 RVA: 0x0000A58C File Offset: 0x0000878C
		// (set) Token: 0x06000415 RID: 1045 RVA: 0x0000A5A2 File Offset: 0x000087A2
		public ArticulationDrive yDrive
		{
			get
			{
				ArticulationDrive articulationDrive;
				this.get_yDrive_Injected(out articulationDrive);
				return articulationDrive;
			}
			set
			{
				this.set_yDrive_Injected(ref value);
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000416 RID: 1046 RVA: 0x0000A5AC File Offset: 0x000087AC
		// (set) Token: 0x06000417 RID: 1047 RVA: 0x0000A5C2 File Offset: 0x000087C2
		public ArticulationDrive zDrive
		{
			get
			{
				ArticulationDrive articulationDrive;
				this.get_zDrive_Injected(out articulationDrive);
				return articulationDrive;
			}
			set
			{
				this.set_zDrive_Injected(ref value);
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000418 RID: 1048 RVA: 0x0000A5CC File Offset: 0x000087CC
		// (set) Token: 0x06000419 RID: 1049 RVA: 0x0000A5DE File Offset: 0x000087DE
		public bool immovable
		{
			get
			{
				return ArticulationBody.get_immovableDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ArticulationBody.set_immovableDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x0600041A RID: 1050 RVA: 0x0000A5F4 File Offset: 0x000087F4
		// (set) Token: 0x0600041B RID: 1051 RVA: 0x0000A606 File Offset: 0x00008806
		public bool useGravity
		{
			get
			{
				return ArticulationBody.get_useGravityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ArticulationBody.set_useGravityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x0600041C RID: 1052 RVA: 0x0000A61C File Offset: 0x0000881C
		// (set) Token: 0x0600041D RID: 1053 RVA: 0x0000A62E File Offset: 0x0000882E
		public float linearDamping
		{
			get
			{
				return ArticulationBody.get_linearDampingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ArticulationBody.set_linearDampingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x0600041E RID: 1054 RVA: 0x0000A644 File Offset: 0x00008844
		// (set) Token: 0x0600041F RID: 1055 RVA: 0x0000A656 File Offset: 0x00008856
		public float angularDamping
		{
			get
			{
				return ArticulationBody.get_angularDampingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ArticulationBody.set_angularDampingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000420 RID: 1056 RVA: 0x0000A66C File Offset: 0x0000886C
		// (set) Token: 0x06000421 RID: 1057 RVA: 0x0000A67E File Offset: 0x0000887E
		public float jointFriction
		{
			get
			{
				return ArticulationBody.get_jointFrictionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ArticulationBody.set_jointFrictionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x0000A694 File Offset: 0x00008894
		public void AddForce(Vector3 force, ForceMode mode)
		{
			this.AddForce_Injected(ref force, mode);
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x0000A69F File Offset: 0x0000889F
		public void AddForce(Vector3 force)
		{
			this.AddForce(force, ForceMode.Force);
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x0000A6AB File Offset: 0x000088AB
		public void AddRelativeForce(Vector3 force, ForceMode mode)
		{
			this.AddRelativeForce_Injected(ref force, mode);
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x0000A6B6 File Offset: 0x000088B6
		public void AddRelativeForce(Vector3 force)
		{
			this.AddRelativeForce(force, ForceMode.Force);
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x0000A6C2 File Offset: 0x000088C2
		public void AddTorque(Vector3 torque, ForceMode mode)
		{
			this.AddTorque_Injected(ref torque, mode);
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x0000A6CD File Offset: 0x000088CD
		public void AddTorque(Vector3 torque)
		{
			this.AddTorque(torque, ForceMode.Force);
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x0000A6D9 File Offset: 0x000088D9
		public void AddRelativeTorque(Vector3 torque, ForceMode mode)
		{
			this.AddRelativeTorque_Injected(ref torque, mode);
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x0000A6E4 File Offset: 0x000088E4
		public void AddRelativeTorque(Vector3 torque)
		{
			this.AddRelativeTorque(torque, ForceMode.Force);
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x0000A6F0 File Offset: 0x000088F0
		public void AddForceAtPosition(Vector3 force, Vector3 position, ForceMode mode)
		{
			this.AddForceAtPosition_Injected(ref force, ref position, mode);
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x0000A6FD File Offset: 0x000088FD
		public void AddForceAtPosition(Vector3 force, Vector3 position)
		{
			this.AddForceAtPosition(force, position, ForceMode.Force);
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x0600042C RID: 1068 RVA: 0x0000A70C File Offset: 0x0000890C
		// (set) Token: 0x0600042D RID: 1069 RVA: 0x0000A722 File Offset: 0x00008922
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

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x0600042E RID: 1070 RVA: 0x0000A72C File Offset: 0x0000892C
		// (set) Token: 0x0600042F RID: 1071 RVA: 0x0000A742 File Offset: 0x00008942
		public Vector3 angularVelocity
		{
			get
			{
				Vector3 vector;
				this.get_angularVelocity_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_angularVelocity_Injected(ref value);
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000430 RID: 1072 RVA: 0x0000A74C File Offset: 0x0000894C
		// (set) Token: 0x06000431 RID: 1073 RVA: 0x0000A75E File Offset: 0x0000895E
		public float mass
		{
			get
			{
				return ArticulationBody.get_massDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ArticulationBody.set_massDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000432 RID: 1074 RVA: 0x0000A774 File Offset: 0x00008974
		// (set) Token: 0x06000433 RID: 1075 RVA: 0x0000A78A File Offset: 0x0000898A
		public Vector3 centerOfMass
		{
			get
			{
				Vector3 vector;
				this.get_centerOfMass_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_centerOfMass_Injected(ref value);
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000434 RID: 1076 RVA: 0x0000A794 File Offset: 0x00008994
		public Vector3 worldCenterOfMass
		{
			get
			{
				Vector3 vector;
				this.get_worldCenterOfMass_Injected(out vector);
				return vector;
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000435 RID: 1077 RVA: 0x0000A7AC File Offset: 0x000089AC
		// (set) Token: 0x06000436 RID: 1078 RVA: 0x0000A7C2 File Offset: 0x000089C2
		public Vector3 inertiaTensor
		{
			get
			{
				Vector3 vector;
				this.get_inertiaTensor_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_inertiaTensor_Injected(ref value);
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000437 RID: 1079 RVA: 0x0000A7CC File Offset: 0x000089CC
		// (set) Token: 0x06000438 RID: 1080 RVA: 0x0000A7E2 File Offset: 0x000089E2
		public Quaternion inertiaTensorRotation
		{
			get
			{
				Quaternion quaternion;
				this.get_inertiaTensorRotation_Injected(out quaternion);
				return quaternion;
			}
			set
			{
				this.set_inertiaTensorRotation_Injected(ref value);
			}
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x0000A7EC File Offset: 0x000089EC
		public void ResetCenterOfMass()
		{
			ArticulationBody.ResetCenterOfMassDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x0000A7FE File Offset: 0x000089FE
		public void ResetInertiaTensor()
		{
			ArticulationBody.ResetInertiaTensorDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x0000A810 File Offset: 0x00008A10
		public void Sleep()
		{
			ArticulationBody.SleepDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x0000A822 File Offset: 0x00008A22
		public bool IsSleeping()
		{
			return ArticulationBody.IsSleepingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x0000A834 File Offset: 0x00008A34
		public void WakeUp()
		{
			ArticulationBody.WakeUpDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x0600043E RID: 1086 RVA: 0x0000A846 File Offset: 0x00008A46
		// (set) Token: 0x0600043F RID: 1087 RVA: 0x0000A858 File Offset: 0x00008A58
		public float sleepThreshold
		{
			get
			{
				return ArticulationBody.get_sleepThresholdDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ArticulationBody.set_sleepThresholdDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000440 RID: 1088 RVA: 0x0000A86E File Offset: 0x00008A6E
		// (set) Token: 0x06000441 RID: 1089 RVA: 0x0000A880 File Offset: 0x00008A80
		public int solverIterations
		{
			get
			{
				return ArticulationBody.get_solverIterationsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ArticulationBody.set_solverIterationsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000442 RID: 1090 RVA: 0x0000A896 File Offset: 0x00008A96
		// (set) Token: 0x06000443 RID: 1091 RVA: 0x0000A8A8 File Offset: 0x00008AA8
		public int solverVelocityIterations
		{
			get
			{
				return ArticulationBody.get_solverVelocityIterationsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ArticulationBody.set_solverVelocityIterationsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000444 RID: 1092 RVA: 0x0000A8BE File Offset: 0x00008ABE
		// (set) Token: 0x06000445 RID: 1093 RVA: 0x0000A8D0 File Offset: 0x00008AD0
		public float maxAngularVelocity
		{
			get
			{
				return ArticulationBody.get_maxAngularVelocityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ArticulationBody.set_maxAngularVelocityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000446 RID: 1094 RVA: 0x0000A8E6 File Offset: 0x00008AE6
		// (set) Token: 0x06000447 RID: 1095 RVA: 0x0000A8F8 File Offset: 0x00008AF8
		public float maxLinearVelocity
		{
			get
			{
				return ArticulationBody.get_maxLinearVelocityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ArticulationBody.set_maxLinearVelocityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000448 RID: 1096 RVA: 0x0000A90E File Offset: 0x00008B0E
		// (set) Token: 0x06000449 RID: 1097 RVA: 0x0000A920 File Offset: 0x00008B20
		public float maxJointVelocity
		{
			get
			{
				return ArticulationBody.get_maxJointVelocityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ArticulationBody.set_maxJointVelocityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x0600044A RID: 1098 RVA: 0x0000A936 File Offset: 0x00008B36
		// (set) Token: 0x0600044B RID: 1099 RVA: 0x0000A948 File Offset: 0x00008B48
		public float maxDepenetrationVelocity
		{
			get
			{
				return ArticulationBody.get_maxDepenetrationVelocityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ArticulationBody.set_maxDepenetrationVelocityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x0600044C RID: 1100 RVA: 0x0000A960 File Offset: 0x00008B60
		// (set) Token: 0x0600044D RID: 1101 RVA: 0x0000A976 File Offset: 0x00008B76
		public ArticulationReducedSpace jointPosition
		{
			get
			{
				ArticulationReducedSpace articulationReducedSpace;
				this.get_jointPosition_Injected(out articulationReducedSpace);
				return articulationReducedSpace;
			}
			set
			{
				this.set_jointPosition_Injected(ref value);
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x0600044E RID: 1102 RVA: 0x0000A980 File Offset: 0x00008B80
		// (set) Token: 0x0600044F RID: 1103 RVA: 0x0000A996 File Offset: 0x00008B96
		public ArticulationReducedSpace jointVelocity
		{
			get
			{
				ArticulationReducedSpace articulationReducedSpace;
				this.get_jointVelocity_Injected(out articulationReducedSpace);
				return articulationReducedSpace;
			}
			set
			{
				this.set_jointVelocity_Injected(ref value);
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000450 RID: 1104 RVA: 0x0000A9A0 File Offset: 0x00008BA0
		// (set) Token: 0x06000451 RID: 1105 RVA: 0x0000A9B6 File Offset: 0x00008BB6
		public ArticulationReducedSpace jointAcceleration
		{
			get
			{
				ArticulationReducedSpace articulationReducedSpace;
				this.get_jointAcceleration_Injected(out articulationReducedSpace);
				return articulationReducedSpace;
			}
			set
			{
				this.set_jointAcceleration_Injected(ref value);
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000452 RID: 1106 RVA: 0x0000A9C0 File Offset: 0x00008BC0
		// (set) Token: 0x06000453 RID: 1107 RVA: 0x0000A9D6 File Offset: 0x00008BD6
		public ArticulationReducedSpace jointForce
		{
			get
			{
				ArticulationReducedSpace articulationReducedSpace;
				this.get_jointForce_Injected(out articulationReducedSpace);
				return articulationReducedSpace;
			}
			set
			{
				this.set_jointForce_Injected(ref value);
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000454 RID: 1108 RVA: 0x0000A9E0 File Offset: 0x00008BE0
		public int dofCount
		{
			get
			{
				return ArticulationBody.get_dofCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000455 RID: 1109 RVA: 0x0000A9F2 File Offset: 0x00008BF2
		public int index
		{
			get
			{
				return ArticulationBody.get_indexDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x0000AA04 File Offset: 0x00008C04
		public void TeleportRoot(Vector3 position, Quaternion rotation)
		{
			this.TeleportRoot_Injected(ref position, ref rotation);
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x0000AA10 File Offset: 0x00008C10
		public Vector3 GetClosestPoint(Vector3 point)
		{
			Vector3 vector;
			this.GetClosestPoint_Injected(ref point, out vector);
			return vector;
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x0000AA28 File Offset: 0x00008C28
		public Vector3 GetRelativePointVelocity(Vector3 relativePoint)
		{
			Vector3 vector;
			this.GetRelativePointVelocity_Injected(ref relativePoint, out vector);
			return vector;
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x0000AA40 File Offset: 0x00008C40
		public Vector3 GetPointVelocity(Vector3 worldPoint)
		{
			Vector3 vector;
			this.GetPointVelocity_Injected(ref worldPoint, out vector);
			return vector;
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x0000AA58 File Offset: 0x00008C58
		public int GetJointPositions(List<float> positions)
		{
			return ArticulationBody.GetJointPositionsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(positions));
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x0000AA73 File Offset: 0x00008C73
		public void SetJointPositions(List<float> positions)
		{
			ArticulationBody.SetJointPositionsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(positions));
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x0000AA8E File Offset: 0x00008C8E
		public int GetJointVelocities(List<float> velocities)
		{
			return ArticulationBody.GetJointVelocitiesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(velocities));
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x0000AAA9 File Offset: 0x00008CA9
		public void SetJointVelocities(List<float> velocities)
		{
			ArticulationBody.SetJointVelocitiesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(velocities));
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x0000AAC4 File Offset: 0x00008CC4
		public int GetJointAccelerations(List<float> accelerations)
		{
			return ArticulationBody.GetJointAccelerationsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(accelerations));
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x0000AADF File Offset: 0x00008CDF
		public void SetJointAccelerations(List<float> accelerations)
		{
			ArticulationBody.SetJointAccelerationsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(accelerations));
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x0000AAFA File Offset: 0x00008CFA
		public int GetJointForces(List<float> forces)
		{
			return ArticulationBody.GetJointForcesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(forces));
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x0000AB15 File Offset: 0x00008D15
		public void SetJointForces(List<float> forces)
		{
			ArticulationBody.SetJointForcesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(forces));
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x0000AB30 File Offset: 0x00008D30
		public int GetDriveTargets(List<float> targets)
		{
			return ArticulationBody.GetDriveTargetsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(targets));
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x0000AB4B File Offset: 0x00008D4B
		public void SetDriveTargets(List<float> targets)
		{
			ArticulationBody.SetDriveTargetsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(targets));
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x0000AB66 File Offset: 0x00008D66
		public int GetDriveTargetVelocities(List<float> targetVelocities)
		{
			return ArticulationBody.GetDriveTargetVelocitiesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(targetVelocities));
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x0000AB81 File Offset: 0x00008D81
		public void SetDriveTargetVelocities(List<float> targetVelocities)
		{
			ArticulationBody.SetDriveTargetVelocitiesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(targetVelocities));
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x0000AB9C File Offset: 0x00008D9C
		public int GetDofStartIndices(List<int> dofStartIndices)
		{
			return ArticulationBody.GetDofStartIndicesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(dofStartIndices));
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000467 RID: 1127 RVA: 0x0000ABB7 File Offset: 0x00008DB7
		// (set) Token: 0x06000468 RID: 1128 RVA: 0x0000ABC9 File Offset: 0x00008DC9
		public CollisionDetectionMode collisionDetectionMode
		{
			get
			{
				return ArticulationBody.get_collisionDetectionModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ArticulationBody.set_collisionDetectionModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x00002A37 File Offset: 0x00000C37
		public void SnapAnchorToClosestContact()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x0000ABDF File Offset: 0x00008DDF
		public void get_anchorPosition_Injected(out Vector3 ret)
		{
			ArticulationBody.get_anchorPosition_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x0000ABF5 File Offset: 0x00008DF5
		public void set_anchorPosition_Injected(ref Vector3 value)
		{
			ArticulationBody.set_anchorPosition_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x0000AC0B File Offset: 0x00008E0B
		public void get_parentAnchorPosition_Injected(out Vector3 ret)
		{
			ArticulationBody.get_parentAnchorPosition_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x0000AC21 File Offset: 0x00008E21
		public void set_parentAnchorPosition_Injected(ref Vector3 value)
		{
			ArticulationBody.set_parentAnchorPosition_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x0000AC37 File Offset: 0x00008E37
		public void get_anchorRotation_Injected(out Quaternion ret)
		{
			ArticulationBody.get_anchorRotation_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x0000AC4D File Offset: 0x00008E4D
		public void set_anchorRotation_Injected(ref Quaternion value)
		{
			ArticulationBody.set_anchorRotation_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x0000AC63 File Offset: 0x00008E63
		public void get_parentAnchorRotation_Injected(out Quaternion ret)
		{
			ArticulationBody.get_parentAnchorRotation_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x0000AC79 File Offset: 0x00008E79
		public void set_parentAnchorRotation_Injected(ref Quaternion value)
		{
			ArticulationBody.set_parentAnchorRotation_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x0000AC8F File Offset: 0x00008E8F
		public void get_xDrive_Injected(out ArticulationDrive ret)
		{
			ArticulationBody.get_xDrive_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x0000ACA5 File Offset: 0x00008EA5
		public void set_xDrive_Injected(ref ArticulationDrive value)
		{
			ArticulationBody.set_xDrive_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x0000ACBB File Offset: 0x00008EBB
		public void get_yDrive_Injected(out ArticulationDrive ret)
		{
			ArticulationBody.get_yDrive_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x0000ACD1 File Offset: 0x00008ED1
		public void set_yDrive_Injected(ref ArticulationDrive value)
		{
			ArticulationBody.set_yDrive_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x0000ACE7 File Offset: 0x00008EE7
		public void get_zDrive_Injected(out ArticulationDrive ret)
		{
			ArticulationBody.get_zDrive_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x0000ACFD File Offset: 0x00008EFD
		public void set_zDrive_Injected(ref ArticulationDrive value)
		{
			ArticulationBody.set_zDrive_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x0000AD13 File Offset: 0x00008F13
		public void AddForce_Injected(ref Vector3 force, ForceMode mode)
		{
			ArticulationBody.AddForce_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref force, mode);
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x0000AD2D File Offset: 0x00008F2D
		public void AddRelativeForce_Injected(ref Vector3 force, ForceMode mode)
		{
			ArticulationBody.AddRelativeForce_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref force, mode);
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x0000AD47 File Offset: 0x00008F47
		public void AddTorque_Injected(ref Vector3 torque, ForceMode mode)
		{
			ArticulationBody.AddTorque_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref torque, mode);
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x0000AD61 File Offset: 0x00008F61
		public void AddRelativeTorque_Injected(ref Vector3 torque, ForceMode mode)
		{
			ArticulationBody.AddRelativeTorque_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref torque, mode);
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x0000AD7B File Offset: 0x00008F7B
		public void AddForceAtPosition_Injected(ref Vector3 force, ref Vector3 position, ForceMode mode)
		{
			ArticulationBody.AddForceAtPosition_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref force, ref position, mode);
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x0000AD99 File Offset: 0x00008F99
		public void get_velocity_Injected(out Vector3 ret)
		{
			ArticulationBody.get_velocity_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x0000ADAF File Offset: 0x00008FAF
		public void set_velocity_Injected(ref Vector3 value)
		{
			ArticulationBody.set_velocity_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x0000ADC5 File Offset: 0x00008FC5
		public void get_angularVelocity_Injected(out Vector3 ret)
		{
			ArticulationBody.get_angularVelocity_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x0000ADDB File Offset: 0x00008FDB
		public void set_angularVelocity_Injected(ref Vector3 value)
		{
			ArticulationBody.set_angularVelocity_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x0000ADF1 File Offset: 0x00008FF1
		public void get_centerOfMass_Injected(out Vector3 ret)
		{
			ArticulationBody.get_centerOfMass_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x0000AE07 File Offset: 0x00009007
		public void set_centerOfMass_Injected(ref Vector3 value)
		{
			ArticulationBody.set_centerOfMass_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x0000AE1D File Offset: 0x0000901D
		public void get_worldCenterOfMass_Injected(out Vector3 ret)
		{
			ArticulationBody.get_worldCenterOfMass_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x0000AE33 File Offset: 0x00009033
		public void get_inertiaTensor_Injected(out Vector3 ret)
		{
			ArticulationBody.get_inertiaTensor_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x0000AE49 File Offset: 0x00009049
		public void set_inertiaTensor_Injected(ref Vector3 value)
		{
			ArticulationBody.set_inertiaTensor_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x0000AE5F File Offset: 0x0000905F
		public void get_inertiaTensorRotation_Injected(out Quaternion ret)
		{
			ArticulationBody.get_inertiaTensorRotation_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x0000AE75 File Offset: 0x00009075
		public void set_inertiaTensorRotation_Injected(ref Quaternion value)
		{
			ArticulationBody.set_inertiaTensorRotation_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x0000AE8B File Offset: 0x0000908B
		public void get_jointPosition_Injected(out ArticulationReducedSpace ret)
		{
			ArticulationBody.get_jointPosition_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x0000AEA1 File Offset: 0x000090A1
		public void set_jointPosition_Injected(ref ArticulationReducedSpace value)
		{
			ArticulationBody.set_jointPosition_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x0000AEB7 File Offset: 0x000090B7
		public void get_jointVelocity_Injected(out ArticulationReducedSpace ret)
		{
			ArticulationBody.get_jointVelocity_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x0000AECD File Offset: 0x000090CD
		public void set_jointVelocity_Injected(ref ArticulationReducedSpace value)
		{
			ArticulationBody.set_jointVelocity_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x0000AEE3 File Offset: 0x000090E3
		public void get_jointAcceleration_Injected(out ArticulationReducedSpace ret)
		{
			ArticulationBody.get_jointAcceleration_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x0000AEF9 File Offset: 0x000090F9
		public void set_jointAcceleration_Injected(ref ArticulationReducedSpace value)
		{
			ArticulationBody.set_jointAcceleration_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x0000AF0F File Offset: 0x0000910F
		public void get_jointForce_Injected(out ArticulationReducedSpace ret)
		{
			ArticulationBody.get_jointForce_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x0000AF25 File Offset: 0x00009125
		public void set_jointForce_Injected(ref ArticulationReducedSpace value)
		{
			ArticulationBody.set_jointForce_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x0000AF3B File Offset: 0x0000913B
		public void TeleportRoot_Injected(ref Vector3 position, ref Quaternion rotation)
		{
			ArticulationBody.TeleportRoot_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref position, ref rotation);
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x0000AF55 File Offset: 0x00009155
		public void GetClosestPoint_Injected(ref Vector3 point, out Vector3 ret)
		{
			ArticulationBody.GetClosestPoint_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref point, out ret);
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x0000AF6F File Offset: 0x0000916F
		public void GetRelativePointVelocity_Injected(ref Vector3 relativePoint, out Vector3 ret)
		{
			ArticulationBody.GetRelativePointVelocity_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref relativePoint, out ret);
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x0000AF89 File Offset: 0x00009189
		public void GetPointVelocity_Injected(ref Vector3 worldPoint, out Vector3 ret)
		{
			ArticulationBody.GetPointVelocity_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref worldPoint, out ret);
		}

		// Token: 0x04000190 RID: 400
		private static readonly ArticulationBody.get_jointTypeDelegate get_jointTypeDelegateField = IL2CPP.ResolveICall<ArticulationBody.get_jointTypeDelegate>("UnityEngine.ArticulationBody::get_jointType");

		// Token: 0x04000191 RID: 401
		private static readonly ArticulationBody.set_jointTypeDelegate set_jointTypeDelegateField = IL2CPP.ResolveICall<ArticulationBody.set_jointTypeDelegate>("UnityEngine.ArticulationBody::set_jointType");

		// Token: 0x04000192 RID: 402
		private static readonly ArticulationBody.get_isRootDelegate get_isRootDelegateField = IL2CPP.ResolveICall<ArticulationBody.get_isRootDelegate>("UnityEngine.ArticulationBody::get_isRoot");

		// Token: 0x04000193 RID: 403
		private static readonly ArticulationBody.get_matchAnchorsDelegate get_matchAnchorsDelegateField = IL2CPP.ResolveICall<ArticulationBody.get_matchAnchorsDelegate>("UnityEngine.ArticulationBody::get_matchAnchors");

		// Token: 0x04000194 RID: 404
		private static readonly ArticulationBody.set_matchAnchorsDelegate set_matchAnchorsDelegateField = IL2CPP.ResolveICall<ArticulationBody.set_matchAnchorsDelegate>("UnityEngine.ArticulationBody::set_matchAnchors");

		// Token: 0x04000195 RID: 405
		private static readonly ArticulationBody.get_linearLockXDelegate get_linearLockXDelegateField = IL2CPP.ResolveICall<ArticulationBody.get_linearLockXDelegate>("UnityEngine.ArticulationBody::get_linearLockX");

		// Token: 0x04000196 RID: 406
		private static readonly ArticulationBody.set_linearLockXDelegate set_linearLockXDelegateField = IL2CPP.ResolveICall<ArticulationBody.set_linearLockXDelegate>("UnityEngine.ArticulationBody::set_linearLockX");

		// Token: 0x04000197 RID: 407
		private static readonly ArticulationBody.get_linearLockYDelegate get_linearLockYDelegateField = IL2CPP.ResolveICall<ArticulationBody.get_linearLockYDelegate>("UnityEngine.ArticulationBody::get_linearLockY");

		// Token: 0x04000198 RID: 408
		private static readonly ArticulationBody.set_linearLockYDelegate set_linearLockYDelegateField = IL2CPP.ResolveICall<ArticulationBody.set_linearLockYDelegate>("UnityEngine.ArticulationBody::set_linearLockY");

		// Token: 0x04000199 RID: 409
		private static readonly ArticulationBody.get_linearLockZDelegate get_linearLockZDelegateField = IL2CPP.ResolveICall<ArticulationBody.get_linearLockZDelegate>("UnityEngine.ArticulationBody::get_linearLockZ");

		// Token: 0x0400019A RID: 410
		private static readonly ArticulationBody.set_linearLockZDelegate set_linearLockZDelegateField = IL2CPP.ResolveICall<ArticulationBody.set_linearLockZDelegate>("UnityEngine.ArticulationBody::set_linearLockZ");

		// Token: 0x0400019B RID: 411
		private static readonly ArticulationBody.get_swingYLockDelegate get_swingYLockDelegateField = IL2CPP.ResolveICall<ArticulationBody.get_swingYLockDelegate>("UnityEngine.ArticulationBody::get_swingYLock");

		// Token: 0x0400019C RID: 412
		private static readonly ArticulationBody.set_swingYLockDelegate set_swingYLockDelegateField = IL2CPP.ResolveICall<ArticulationBody.set_swingYLockDelegate>("UnityEngine.ArticulationBody::set_swingYLock");

		// Token: 0x0400019D RID: 413
		private static readonly ArticulationBody.get_swingZLockDelegate get_swingZLockDelegateField = IL2CPP.ResolveICall<ArticulationBody.get_swingZLockDelegate>("UnityEngine.ArticulationBody::get_swingZLock");

		// Token: 0x0400019E RID: 414
		private static readonly ArticulationBody.set_swingZLockDelegate set_swingZLockDelegateField = IL2CPP.ResolveICall<ArticulationBody.set_swingZLockDelegate>("UnityEngine.ArticulationBody::set_swingZLock");

		// Token: 0x0400019F RID: 415
		private static readonly ArticulationBody.get_twistLockDelegate get_twistLockDelegateField = IL2CPP.ResolveICall<ArticulationBody.get_twistLockDelegate>("UnityEngine.ArticulationBody::get_twistLock");

		// Token: 0x040001A0 RID: 416
		private static readonly ArticulationBody.set_twistLockDelegate set_twistLockDelegateField = IL2CPP.ResolveICall<ArticulationBody.set_twistLockDelegate>("UnityEngine.ArticulationBody::set_twistLock");

		// Token: 0x040001A1 RID: 417
		private static readonly ArticulationBody.get_immovableDelegate get_immovableDelegateField = IL2CPP.ResolveICall<ArticulationBody.get_immovableDelegate>("UnityEngine.ArticulationBody::get_immovable");

		// Token: 0x040001A2 RID: 418
		private static readonly ArticulationBody.set_immovableDelegate set_immovableDelegateField = IL2CPP.ResolveICall<ArticulationBody.set_immovableDelegate>("UnityEngine.ArticulationBody::set_immovable");

		// Token: 0x040001A3 RID: 419
		private static readonly ArticulationBody.get_useGravityDelegate get_useGravityDelegateField = IL2CPP.ResolveICall<ArticulationBody.get_useGravityDelegate>("UnityEngine.ArticulationBody::get_useGravity");

		// Token: 0x040001A4 RID: 420
		private static readonly ArticulationBody.set_useGravityDelegate set_useGravityDelegateField = IL2CPP.ResolveICall<ArticulationBody.set_useGravityDelegate>("UnityEngine.ArticulationBody::set_useGravity");

		// Token: 0x040001A5 RID: 421
		private static readonly ArticulationBody.get_linearDampingDelegate get_linearDampingDelegateField = IL2CPP.ResolveICall<ArticulationBody.get_linearDampingDelegate>("UnityEngine.ArticulationBody::get_linearDamping");

		// Token: 0x040001A6 RID: 422
		private static readonly ArticulationBody.set_linearDampingDelegate set_linearDampingDelegateField = IL2CPP.ResolveICall<ArticulationBody.set_linearDampingDelegate>("UnityEngine.ArticulationBody::set_linearDamping");

		// Token: 0x040001A7 RID: 423
		private static readonly ArticulationBody.get_angularDampingDelegate get_angularDampingDelegateField = IL2CPP.ResolveICall<ArticulationBody.get_angularDampingDelegate>("UnityEngine.ArticulationBody::get_angularDamping");

		// Token: 0x040001A8 RID: 424
		private static readonly ArticulationBody.set_angularDampingDelegate set_angularDampingDelegateField = IL2CPP.ResolveICall<ArticulationBody.set_angularDampingDelegate>("UnityEngine.ArticulationBody::set_angularDamping");

		// Token: 0x040001A9 RID: 425
		private static readonly ArticulationBody.get_jointFrictionDelegate get_jointFrictionDelegateField = IL2CPP.ResolveICall<ArticulationBody.get_jointFrictionDelegate>("UnityEngine.ArticulationBody::get_jointFriction");

		// Token: 0x040001AA RID: 426
		private static readonly ArticulationBody.set_jointFrictionDelegate set_jointFrictionDelegateField = IL2CPP.ResolveICall<ArticulationBody.set_jointFrictionDelegate>("UnityEngine.ArticulationBody::set_jointFriction");

		// Token: 0x040001AB RID: 427
		private static readonly ArticulationBody.get_massDelegate get_massDelegateField = IL2CPP.ResolveICall<ArticulationBody.get_massDelegate>("UnityEngine.ArticulationBody::get_mass");

		// Token: 0x040001AC RID: 428
		private static readonly ArticulationBody.set_massDelegate set_massDelegateField = IL2CPP.ResolveICall<ArticulationBody.set_massDelegate>("UnityEngine.ArticulationBody::set_mass");

		// Token: 0x040001AD RID: 429
		private static readonly ArticulationBody.ResetCenterOfMassDelegate ResetCenterOfMassDelegateField = IL2CPP.ResolveICall<ArticulationBody.ResetCenterOfMassDelegate>("UnityEngine.ArticulationBody::ResetCenterOfMass");

		// Token: 0x040001AE RID: 430
		private static readonly ArticulationBody.ResetInertiaTensorDelegate ResetInertiaTensorDelegateField = IL2CPP.ResolveICall<ArticulationBody.ResetInertiaTensorDelegate>("UnityEngine.ArticulationBody::ResetInertiaTensor");

		// Token: 0x040001AF RID: 431
		private static readonly ArticulationBody.SleepDelegate SleepDelegateField = IL2CPP.ResolveICall<ArticulationBody.SleepDelegate>("UnityEngine.ArticulationBody::Sleep");

		// Token: 0x040001B0 RID: 432
		private static readonly ArticulationBody.IsSleepingDelegate IsSleepingDelegateField = IL2CPP.ResolveICall<ArticulationBody.IsSleepingDelegate>("UnityEngine.ArticulationBody::IsSleeping");

		// Token: 0x040001B1 RID: 433
		private static readonly ArticulationBody.WakeUpDelegate WakeUpDelegateField = IL2CPP.ResolveICall<ArticulationBody.WakeUpDelegate>("UnityEngine.ArticulationBody::WakeUp");

		// Token: 0x040001B2 RID: 434
		private static readonly ArticulationBody.get_sleepThresholdDelegate get_sleepThresholdDelegateField = IL2CPP.ResolveICall<ArticulationBody.get_sleepThresholdDelegate>("UnityEngine.ArticulationBody::get_sleepThreshold");

		// Token: 0x040001B3 RID: 435
		private static readonly ArticulationBody.set_sleepThresholdDelegate set_sleepThresholdDelegateField = IL2CPP.ResolveICall<ArticulationBody.set_sleepThresholdDelegate>("UnityEngine.ArticulationBody::set_sleepThreshold");

		// Token: 0x040001B4 RID: 436
		private static readonly ArticulationBody.get_solverIterationsDelegate get_solverIterationsDelegateField = IL2CPP.ResolveICall<ArticulationBody.get_solverIterationsDelegate>("UnityEngine.ArticulationBody::get_solverIterations");

		// Token: 0x040001B5 RID: 437
		private static readonly ArticulationBody.set_solverIterationsDelegate set_solverIterationsDelegateField = IL2CPP.ResolveICall<ArticulationBody.set_solverIterationsDelegate>("UnityEngine.ArticulationBody::set_solverIterations");

		// Token: 0x040001B6 RID: 438
		private static readonly ArticulationBody.get_solverVelocityIterationsDelegate get_solverVelocityIterationsDelegateField = IL2CPP.ResolveICall<ArticulationBody.get_solverVelocityIterationsDelegate>("UnityEngine.ArticulationBody::get_solverVelocityIterations");

		// Token: 0x040001B7 RID: 439
		private static readonly ArticulationBody.set_solverVelocityIterationsDelegate set_solverVelocityIterationsDelegateField = IL2CPP.ResolveICall<ArticulationBody.set_solverVelocityIterationsDelegate>("UnityEngine.ArticulationBody::set_solverVelocityIterations");

		// Token: 0x040001B8 RID: 440
		private static readonly ArticulationBody.get_maxAngularVelocityDelegate get_maxAngularVelocityDelegateField = IL2CPP.ResolveICall<ArticulationBody.get_maxAngularVelocityDelegate>("UnityEngine.ArticulationBody::get_maxAngularVelocity");

		// Token: 0x040001B9 RID: 441
		private static readonly ArticulationBody.set_maxAngularVelocityDelegate set_maxAngularVelocityDelegateField = IL2CPP.ResolveICall<ArticulationBody.set_maxAngularVelocityDelegate>("UnityEngine.ArticulationBody::set_maxAngularVelocity");

		// Token: 0x040001BA RID: 442
		private static readonly ArticulationBody.get_maxLinearVelocityDelegate get_maxLinearVelocityDelegateField = IL2CPP.ResolveICall<ArticulationBody.get_maxLinearVelocityDelegate>("UnityEngine.ArticulationBody::get_maxLinearVelocity");

		// Token: 0x040001BB RID: 443
		private static readonly ArticulationBody.set_maxLinearVelocityDelegate set_maxLinearVelocityDelegateField = IL2CPP.ResolveICall<ArticulationBody.set_maxLinearVelocityDelegate>("UnityEngine.ArticulationBody::set_maxLinearVelocity");

		// Token: 0x040001BC RID: 444
		private static readonly ArticulationBody.get_maxJointVelocityDelegate get_maxJointVelocityDelegateField = IL2CPP.ResolveICall<ArticulationBody.get_maxJointVelocityDelegate>("UnityEngine.ArticulationBody::get_maxJointVelocity");

		// Token: 0x040001BD RID: 445
		private static readonly ArticulationBody.set_maxJointVelocityDelegate set_maxJointVelocityDelegateField = IL2CPP.ResolveICall<ArticulationBody.set_maxJointVelocityDelegate>("UnityEngine.ArticulationBody::set_maxJointVelocity");

		// Token: 0x040001BE RID: 446
		private static readonly ArticulationBody.get_maxDepenetrationVelocityDelegate get_maxDepenetrationVelocityDelegateField = IL2CPP.ResolveICall<ArticulationBody.get_maxDepenetrationVelocityDelegate>("UnityEngine.ArticulationBody::get_maxDepenetrationVelocity");

		// Token: 0x040001BF RID: 447
		private static readonly ArticulationBody.set_maxDepenetrationVelocityDelegate set_maxDepenetrationVelocityDelegateField = IL2CPP.ResolveICall<ArticulationBody.set_maxDepenetrationVelocityDelegate>("UnityEngine.ArticulationBody::set_maxDepenetrationVelocity");

		// Token: 0x040001C0 RID: 448
		private static readonly ArticulationBody.get_dofCountDelegate get_dofCountDelegateField = IL2CPP.ResolveICall<ArticulationBody.get_dofCountDelegate>("UnityEngine.ArticulationBody::get_dofCount");

		// Token: 0x040001C1 RID: 449
		private static readonly ArticulationBody.get_indexDelegate get_indexDelegateField = IL2CPP.ResolveICall<ArticulationBody.get_indexDelegate>("UnityEngine.ArticulationBody::get_index");

		// Token: 0x040001C2 RID: 450
		private static readonly ArticulationBody.GetJointPositionsDelegate GetJointPositionsDelegateField = IL2CPP.ResolveICall<ArticulationBody.GetJointPositionsDelegate>("UnityEngine.ArticulationBody::GetJointPositions");

		// Token: 0x040001C3 RID: 451
		private static readonly ArticulationBody.SetJointPositionsDelegate SetJointPositionsDelegateField = IL2CPP.ResolveICall<ArticulationBody.SetJointPositionsDelegate>("UnityEngine.ArticulationBody::SetJointPositions");

		// Token: 0x040001C4 RID: 452
		private static readonly ArticulationBody.GetJointVelocitiesDelegate GetJointVelocitiesDelegateField = IL2CPP.ResolveICall<ArticulationBody.GetJointVelocitiesDelegate>("UnityEngine.ArticulationBody::GetJointVelocities");

		// Token: 0x040001C5 RID: 453
		private static readonly ArticulationBody.SetJointVelocitiesDelegate SetJointVelocitiesDelegateField = IL2CPP.ResolveICall<ArticulationBody.SetJointVelocitiesDelegate>("UnityEngine.ArticulationBody::SetJointVelocities");

		// Token: 0x040001C6 RID: 454
		private static readonly ArticulationBody.GetJointAccelerationsDelegate GetJointAccelerationsDelegateField = IL2CPP.ResolveICall<ArticulationBody.GetJointAccelerationsDelegate>("UnityEngine.ArticulationBody::GetJointAccelerations");

		// Token: 0x040001C7 RID: 455
		private static readonly ArticulationBody.SetJointAccelerationsDelegate SetJointAccelerationsDelegateField = IL2CPP.ResolveICall<ArticulationBody.SetJointAccelerationsDelegate>("UnityEngine.ArticulationBody::SetJointAccelerations");

		// Token: 0x040001C8 RID: 456
		private static readonly ArticulationBody.GetJointForcesDelegate GetJointForcesDelegateField = IL2CPP.ResolveICall<ArticulationBody.GetJointForcesDelegate>("UnityEngine.ArticulationBody::GetJointForces");

		// Token: 0x040001C9 RID: 457
		private static readonly ArticulationBody.SetJointForcesDelegate SetJointForcesDelegateField = IL2CPP.ResolveICall<ArticulationBody.SetJointForcesDelegate>("UnityEngine.ArticulationBody::SetJointForces");

		// Token: 0x040001CA RID: 458
		private static readonly ArticulationBody.GetDriveTargetsDelegate GetDriveTargetsDelegateField = IL2CPP.ResolveICall<ArticulationBody.GetDriveTargetsDelegate>("UnityEngine.ArticulationBody::GetDriveTargets");

		// Token: 0x040001CB RID: 459
		private static readonly ArticulationBody.SetDriveTargetsDelegate SetDriveTargetsDelegateField = IL2CPP.ResolveICall<ArticulationBody.SetDriveTargetsDelegate>("UnityEngine.ArticulationBody::SetDriveTargets");

		// Token: 0x040001CC RID: 460
		private static readonly ArticulationBody.GetDriveTargetVelocitiesDelegate GetDriveTargetVelocitiesDelegateField = IL2CPP.ResolveICall<ArticulationBody.GetDriveTargetVelocitiesDelegate>("UnityEngine.ArticulationBody::GetDriveTargetVelocities");

		// Token: 0x040001CD RID: 461
		private static readonly ArticulationBody.SetDriveTargetVelocitiesDelegate SetDriveTargetVelocitiesDelegateField = IL2CPP.ResolveICall<ArticulationBody.SetDriveTargetVelocitiesDelegate>("UnityEngine.ArticulationBody::SetDriveTargetVelocities");

		// Token: 0x040001CE RID: 462
		private static readonly ArticulationBody.GetDofStartIndicesDelegate GetDofStartIndicesDelegateField = IL2CPP.ResolveICall<ArticulationBody.GetDofStartIndicesDelegate>("UnityEngine.ArticulationBody::GetDofStartIndices");

		// Token: 0x040001CF RID: 463
		private static readonly ArticulationBody.get_collisionDetectionModeDelegate get_collisionDetectionModeDelegateField = IL2CPP.ResolveICall<ArticulationBody.get_collisionDetectionModeDelegate>("UnityEngine.ArticulationBody::get_collisionDetectionMode");

		// Token: 0x040001D0 RID: 464
		private static readonly ArticulationBody.set_collisionDetectionModeDelegate set_collisionDetectionModeDelegateField = IL2CPP.ResolveICall<ArticulationBody.set_collisionDetectionModeDelegate>("UnityEngine.ArticulationBody::set_collisionDetectionMode");

		// Token: 0x040001D1 RID: 465
		private static readonly ArticulationBody.get_anchorPosition_InjectedDelegate get_anchorPosition_InjectedDelegateField = IL2CPP.ResolveICall<ArticulationBody.get_anchorPosition_InjectedDelegate>("UnityEngine.ArticulationBody::get_anchorPosition_Injected");

		// Token: 0x040001D2 RID: 466
		private static readonly ArticulationBody.set_anchorPosition_InjectedDelegate set_anchorPosition_InjectedDelegateField = IL2CPP.ResolveICall<ArticulationBody.set_anchorPosition_InjectedDelegate>("UnityEngine.ArticulationBody::set_anchorPosition_Injected");

		// Token: 0x040001D3 RID: 467
		private static readonly ArticulationBody.get_parentAnchorPosition_InjectedDelegate get_parentAnchorPosition_InjectedDelegateField = IL2CPP.ResolveICall<ArticulationBody.get_parentAnchorPosition_InjectedDelegate>("UnityEngine.ArticulationBody::get_parentAnchorPosition_Injected");

		// Token: 0x040001D4 RID: 468
		private static readonly ArticulationBody.set_parentAnchorPosition_InjectedDelegate set_parentAnchorPosition_InjectedDelegateField = IL2CPP.ResolveICall<ArticulationBody.set_parentAnchorPosition_InjectedDelegate>("UnityEngine.ArticulationBody::set_parentAnchorPosition_Injected");

		// Token: 0x040001D5 RID: 469
		private static readonly ArticulationBody.get_anchorRotation_InjectedDelegate get_anchorRotation_InjectedDelegateField = IL2CPP.ResolveICall<ArticulationBody.get_anchorRotation_InjectedDelegate>("UnityEngine.ArticulationBody::get_anchorRotation_Injected");

		// Token: 0x040001D6 RID: 470
		private static readonly ArticulationBody.set_anchorRotation_InjectedDelegate set_anchorRotation_InjectedDelegateField = IL2CPP.ResolveICall<ArticulationBody.set_anchorRotation_InjectedDelegate>("UnityEngine.ArticulationBody::set_anchorRotation_Injected");

		// Token: 0x040001D7 RID: 471
		private static readonly ArticulationBody.get_parentAnchorRotation_InjectedDelegate get_parentAnchorRotation_InjectedDelegateField = IL2CPP.ResolveICall<ArticulationBody.get_parentAnchorRotation_InjectedDelegate>("UnityEngine.ArticulationBody::get_parentAnchorRotation_Injected");

		// Token: 0x040001D8 RID: 472
		private static readonly ArticulationBody.set_parentAnchorRotation_InjectedDelegate set_parentAnchorRotation_InjectedDelegateField = IL2CPP.ResolveICall<ArticulationBody.set_parentAnchorRotation_InjectedDelegate>("UnityEngine.ArticulationBody::set_parentAnchorRotation_Injected");

		// Token: 0x040001D9 RID: 473
		private static readonly ArticulationBody.get_xDrive_InjectedDelegate get_xDrive_InjectedDelegateField = IL2CPP.ResolveICall<ArticulationBody.get_xDrive_InjectedDelegate>("UnityEngine.ArticulationBody::get_xDrive_Injected");

		// Token: 0x040001DA RID: 474
		private static readonly ArticulationBody.set_xDrive_InjectedDelegate set_xDrive_InjectedDelegateField = IL2CPP.ResolveICall<ArticulationBody.set_xDrive_InjectedDelegate>("UnityEngine.ArticulationBody::set_xDrive_Injected");

		// Token: 0x040001DB RID: 475
		private static readonly ArticulationBody.get_yDrive_InjectedDelegate get_yDrive_InjectedDelegateField = IL2CPP.ResolveICall<ArticulationBody.get_yDrive_InjectedDelegate>("UnityEngine.ArticulationBody::get_yDrive_Injected");

		// Token: 0x040001DC RID: 476
		private static readonly ArticulationBody.set_yDrive_InjectedDelegate set_yDrive_InjectedDelegateField = IL2CPP.ResolveICall<ArticulationBody.set_yDrive_InjectedDelegate>("UnityEngine.ArticulationBody::set_yDrive_Injected");

		// Token: 0x040001DD RID: 477
		private static readonly ArticulationBody.get_zDrive_InjectedDelegate get_zDrive_InjectedDelegateField = IL2CPP.ResolveICall<ArticulationBody.get_zDrive_InjectedDelegate>("UnityEngine.ArticulationBody::get_zDrive_Injected");

		// Token: 0x040001DE RID: 478
		private static readonly ArticulationBody.set_zDrive_InjectedDelegate set_zDrive_InjectedDelegateField = IL2CPP.ResolveICall<ArticulationBody.set_zDrive_InjectedDelegate>("UnityEngine.ArticulationBody::set_zDrive_Injected");

		// Token: 0x040001DF RID: 479
		private static readonly ArticulationBody.AddForce_InjectedDelegate AddForce_InjectedDelegateField = IL2CPP.ResolveICall<ArticulationBody.AddForce_InjectedDelegate>("UnityEngine.ArticulationBody::AddForce_Injected");

		// Token: 0x040001E0 RID: 480
		private static readonly ArticulationBody.AddRelativeForce_InjectedDelegate AddRelativeForce_InjectedDelegateField = IL2CPP.ResolveICall<ArticulationBody.AddRelativeForce_InjectedDelegate>("UnityEngine.ArticulationBody::AddRelativeForce_Injected");

		// Token: 0x040001E1 RID: 481
		private static readonly ArticulationBody.AddTorque_InjectedDelegate AddTorque_InjectedDelegateField = IL2CPP.ResolveICall<ArticulationBody.AddTorque_InjectedDelegate>("UnityEngine.ArticulationBody::AddTorque_Injected");

		// Token: 0x040001E2 RID: 482
		private static readonly ArticulationBody.AddRelativeTorque_InjectedDelegate AddRelativeTorque_InjectedDelegateField = IL2CPP.ResolveICall<ArticulationBody.AddRelativeTorque_InjectedDelegate>("UnityEngine.ArticulationBody::AddRelativeTorque_Injected");

		// Token: 0x040001E3 RID: 483
		private static readonly ArticulationBody.AddForceAtPosition_InjectedDelegate AddForceAtPosition_InjectedDelegateField = IL2CPP.ResolveICall<ArticulationBody.AddForceAtPosition_InjectedDelegate>("UnityEngine.ArticulationBody::AddForceAtPosition_Injected");

		// Token: 0x040001E4 RID: 484
		private static readonly ArticulationBody.get_velocity_InjectedDelegate get_velocity_InjectedDelegateField = IL2CPP.ResolveICall<ArticulationBody.get_velocity_InjectedDelegate>("UnityEngine.ArticulationBody::get_velocity_Injected");

		// Token: 0x040001E5 RID: 485
		private static readonly ArticulationBody.set_velocity_InjectedDelegate set_velocity_InjectedDelegateField = IL2CPP.ResolveICall<ArticulationBody.set_velocity_InjectedDelegate>("UnityEngine.ArticulationBody::set_velocity_Injected");

		// Token: 0x040001E6 RID: 486
		private static readonly ArticulationBody.get_angularVelocity_InjectedDelegate get_angularVelocity_InjectedDelegateField = IL2CPP.ResolveICall<ArticulationBody.get_angularVelocity_InjectedDelegate>("UnityEngine.ArticulationBody::get_angularVelocity_Injected");

		// Token: 0x040001E7 RID: 487
		private static readonly ArticulationBody.set_angularVelocity_InjectedDelegate set_angularVelocity_InjectedDelegateField = IL2CPP.ResolveICall<ArticulationBody.set_angularVelocity_InjectedDelegate>("UnityEngine.ArticulationBody::set_angularVelocity_Injected");

		// Token: 0x040001E8 RID: 488
		private static readonly ArticulationBody.get_centerOfMass_InjectedDelegate get_centerOfMass_InjectedDelegateField = IL2CPP.ResolveICall<ArticulationBody.get_centerOfMass_InjectedDelegate>("UnityEngine.ArticulationBody::get_centerOfMass_Injected");

		// Token: 0x040001E9 RID: 489
		private static readonly ArticulationBody.set_centerOfMass_InjectedDelegate set_centerOfMass_InjectedDelegateField = IL2CPP.ResolveICall<ArticulationBody.set_centerOfMass_InjectedDelegate>("UnityEngine.ArticulationBody::set_centerOfMass_Injected");

		// Token: 0x040001EA RID: 490
		private static readonly ArticulationBody.get_worldCenterOfMass_InjectedDelegate get_worldCenterOfMass_InjectedDelegateField = IL2CPP.ResolveICall<ArticulationBody.get_worldCenterOfMass_InjectedDelegate>("UnityEngine.ArticulationBody::get_worldCenterOfMass_Injected");

		// Token: 0x040001EB RID: 491
		private static readonly ArticulationBody.get_inertiaTensor_InjectedDelegate get_inertiaTensor_InjectedDelegateField = IL2CPP.ResolveICall<ArticulationBody.get_inertiaTensor_InjectedDelegate>("UnityEngine.ArticulationBody::get_inertiaTensor_Injected");

		// Token: 0x040001EC RID: 492
		private static readonly ArticulationBody.set_inertiaTensor_InjectedDelegate set_inertiaTensor_InjectedDelegateField = IL2CPP.ResolveICall<ArticulationBody.set_inertiaTensor_InjectedDelegate>("UnityEngine.ArticulationBody::set_inertiaTensor_Injected");

		// Token: 0x040001ED RID: 493
		private static readonly ArticulationBody.get_inertiaTensorRotation_InjectedDelegate get_inertiaTensorRotation_InjectedDelegateField = IL2CPP.ResolveICall<ArticulationBody.get_inertiaTensorRotation_InjectedDelegate>("UnityEngine.ArticulationBody::get_inertiaTensorRotation_Injected");

		// Token: 0x040001EE RID: 494
		private static readonly ArticulationBody.set_inertiaTensorRotation_InjectedDelegate set_inertiaTensorRotation_InjectedDelegateField = IL2CPP.ResolveICall<ArticulationBody.set_inertiaTensorRotation_InjectedDelegate>("UnityEngine.ArticulationBody::set_inertiaTensorRotation_Injected");

		// Token: 0x040001EF RID: 495
		private static readonly ArticulationBody.get_jointPosition_InjectedDelegate get_jointPosition_InjectedDelegateField = IL2CPP.ResolveICall<ArticulationBody.get_jointPosition_InjectedDelegate>("UnityEngine.ArticulationBody::get_jointPosition_Injected");

		// Token: 0x040001F0 RID: 496
		private static readonly ArticulationBody.set_jointPosition_InjectedDelegate set_jointPosition_InjectedDelegateField = IL2CPP.ResolveICall<ArticulationBody.set_jointPosition_InjectedDelegate>("UnityEngine.ArticulationBody::set_jointPosition_Injected");

		// Token: 0x040001F1 RID: 497
		private static readonly ArticulationBody.get_jointVelocity_InjectedDelegate get_jointVelocity_InjectedDelegateField = IL2CPP.ResolveICall<ArticulationBody.get_jointVelocity_InjectedDelegate>("UnityEngine.ArticulationBody::get_jointVelocity_Injected");

		// Token: 0x040001F2 RID: 498
		private static readonly ArticulationBody.set_jointVelocity_InjectedDelegate set_jointVelocity_InjectedDelegateField = IL2CPP.ResolveICall<ArticulationBody.set_jointVelocity_InjectedDelegate>("UnityEngine.ArticulationBody::set_jointVelocity_Injected");

		// Token: 0x040001F3 RID: 499
		private static readonly ArticulationBody.get_jointAcceleration_InjectedDelegate get_jointAcceleration_InjectedDelegateField = IL2CPP.ResolveICall<ArticulationBody.get_jointAcceleration_InjectedDelegate>("UnityEngine.ArticulationBody::get_jointAcceleration_Injected");

		// Token: 0x040001F4 RID: 500
		private static readonly ArticulationBody.set_jointAcceleration_InjectedDelegate set_jointAcceleration_InjectedDelegateField = IL2CPP.ResolveICall<ArticulationBody.set_jointAcceleration_InjectedDelegate>("UnityEngine.ArticulationBody::set_jointAcceleration_Injected");

		// Token: 0x040001F5 RID: 501
		private static readonly ArticulationBody.get_jointForce_InjectedDelegate get_jointForce_InjectedDelegateField = IL2CPP.ResolveICall<ArticulationBody.get_jointForce_InjectedDelegate>("UnityEngine.ArticulationBody::get_jointForce_Injected");

		// Token: 0x040001F6 RID: 502
		private static readonly ArticulationBody.set_jointForce_InjectedDelegate set_jointForce_InjectedDelegateField = IL2CPP.ResolveICall<ArticulationBody.set_jointForce_InjectedDelegate>("UnityEngine.ArticulationBody::set_jointForce_Injected");

		// Token: 0x040001F7 RID: 503
		private static readonly ArticulationBody.TeleportRoot_InjectedDelegate TeleportRoot_InjectedDelegateField = IL2CPP.ResolveICall<ArticulationBody.TeleportRoot_InjectedDelegate>("UnityEngine.ArticulationBody::TeleportRoot_Injected");

		// Token: 0x040001F8 RID: 504
		private static readonly ArticulationBody.GetClosestPoint_InjectedDelegate GetClosestPoint_InjectedDelegateField = IL2CPP.ResolveICall<ArticulationBody.GetClosestPoint_InjectedDelegate>("UnityEngine.ArticulationBody::GetClosestPoint_Injected");

		// Token: 0x040001F9 RID: 505
		private static readonly ArticulationBody.GetRelativePointVelocity_InjectedDelegate GetRelativePointVelocity_InjectedDelegateField = IL2CPP.ResolveICall<ArticulationBody.GetRelativePointVelocity_InjectedDelegate>("UnityEngine.ArticulationBody::GetRelativePointVelocity_Injected");

		// Token: 0x040001FA RID: 506
		private static readonly ArticulationBody.GetPointVelocity_InjectedDelegate GetPointVelocity_InjectedDelegateField = IL2CPP.ResolveICall<ArticulationBody.GetPointVelocity_InjectedDelegate>("UnityEngine.ArticulationBody::GetPointVelocity_Injected");

		// Token: 0x020000D3 RID: 211
		// (Invoke) Token: 0x06000495 RID: 1173
		private delegate ArticulationJointType get_jointTypeDelegate(IntPtr @this);

		// Token: 0x020000D4 RID: 212
		// (Invoke) Token: 0x06000497 RID: 1175
		private delegate void set_jointTypeDelegate(IntPtr @this, ArticulationJointType value);

		// Token: 0x020000D5 RID: 213
		// (Invoke) Token: 0x06000499 RID: 1177
		private delegate bool get_isRootDelegate(IntPtr @this);

		// Token: 0x020000D6 RID: 214
		// (Invoke) Token: 0x0600049B RID: 1179
		private delegate bool get_matchAnchorsDelegate(IntPtr @this);

		// Token: 0x020000D7 RID: 215
		// (Invoke) Token: 0x0600049D RID: 1181
		private delegate void set_matchAnchorsDelegate(IntPtr @this, bool value);

		// Token: 0x020000D8 RID: 216
		// (Invoke) Token: 0x0600049F RID: 1183
		private delegate ArticulationDofLock get_linearLockXDelegate(IntPtr @this);

		// Token: 0x020000D9 RID: 217
		// (Invoke) Token: 0x060004A1 RID: 1185
		private delegate void set_linearLockXDelegate(IntPtr @this, ArticulationDofLock value);

		// Token: 0x020000DA RID: 218
		// (Invoke) Token: 0x060004A3 RID: 1187
		private delegate ArticulationDofLock get_linearLockYDelegate(IntPtr @this);

		// Token: 0x020000DB RID: 219
		// (Invoke) Token: 0x060004A5 RID: 1189
		private delegate void set_linearLockYDelegate(IntPtr @this, ArticulationDofLock value);

		// Token: 0x020000DC RID: 220
		// (Invoke) Token: 0x060004A7 RID: 1191
		private delegate ArticulationDofLock get_linearLockZDelegate(IntPtr @this);

		// Token: 0x020000DD RID: 221
		// (Invoke) Token: 0x060004A9 RID: 1193
		private delegate void set_linearLockZDelegate(IntPtr @this, ArticulationDofLock value);

		// Token: 0x020000DE RID: 222
		// (Invoke) Token: 0x060004AB RID: 1195
		private delegate ArticulationDofLock get_swingYLockDelegate(IntPtr @this);

		// Token: 0x020000DF RID: 223
		// (Invoke) Token: 0x060004AD RID: 1197
		private delegate void set_swingYLockDelegate(IntPtr @this, ArticulationDofLock value);

		// Token: 0x020000E0 RID: 224
		// (Invoke) Token: 0x060004AF RID: 1199
		private delegate ArticulationDofLock get_swingZLockDelegate(IntPtr @this);

		// Token: 0x020000E1 RID: 225
		// (Invoke) Token: 0x060004B1 RID: 1201
		private delegate void set_swingZLockDelegate(IntPtr @this, ArticulationDofLock value);

		// Token: 0x020000E2 RID: 226
		// (Invoke) Token: 0x060004B3 RID: 1203
		private delegate ArticulationDofLock get_twistLockDelegate(IntPtr @this);

		// Token: 0x020000E3 RID: 227
		// (Invoke) Token: 0x060004B5 RID: 1205
		private delegate void set_twistLockDelegate(IntPtr @this, ArticulationDofLock value);

		// Token: 0x020000E4 RID: 228
		// (Invoke) Token: 0x060004B7 RID: 1207
		private delegate bool get_immovableDelegate(IntPtr @this);

		// Token: 0x020000E5 RID: 229
		// (Invoke) Token: 0x060004B9 RID: 1209
		private delegate void set_immovableDelegate(IntPtr @this, bool value);

		// Token: 0x020000E6 RID: 230
		// (Invoke) Token: 0x060004BB RID: 1211
		private delegate bool get_useGravityDelegate(IntPtr @this);

		// Token: 0x020000E7 RID: 231
		// (Invoke) Token: 0x060004BD RID: 1213
		private delegate void set_useGravityDelegate(IntPtr @this, bool value);

		// Token: 0x020000E8 RID: 232
		// (Invoke) Token: 0x060004BF RID: 1215
		private delegate float get_linearDampingDelegate(IntPtr @this);

		// Token: 0x020000E9 RID: 233
		// (Invoke) Token: 0x060004C1 RID: 1217
		private delegate void set_linearDampingDelegate(IntPtr @this, float value);

		// Token: 0x020000EA RID: 234
		// (Invoke) Token: 0x060004C3 RID: 1219
		private delegate float get_angularDampingDelegate(IntPtr @this);

		// Token: 0x020000EB RID: 235
		// (Invoke) Token: 0x060004C5 RID: 1221
		private delegate void set_angularDampingDelegate(IntPtr @this, float value);

		// Token: 0x020000EC RID: 236
		// (Invoke) Token: 0x060004C7 RID: 1223
		private delegate float get_jointFrictionDelegate(IntPtr @this);

		// Token: 0x020000ED RID: 237
		// (Invoke) Token: 0x060004C9 RID: 1225
		private delegate void set_jointFrictionDelegate(IntPtr @this, float value);

		// Token: 0x020000EE RID: 238
		// (Invoke) Token: 0x060004CB RID: 1227
		private delegate float get_massDelegate(IntPtr @this);

		// Token: 0x020000EF RID: 239
		// (Invoke) Token: 0x060004CD RID: 1229
		private delegate void set_massDelegate(IntPtr @this, float value);

		// Token: 0x020000F0 RID: 240
		// (Invoke) Token: 0x060004CF RID: 1231
		private delegate void ResetCenterOfMassDelegate(IntPtr @this);

		// Token: 0x020000F1 RID: 241
		// (Invoke) Token: 0x060004D1 RID: 1233
		private delegate void ResetInertiaTensorDelegate(IntPtr @this);

		// Token: 0x020000F2 RID: 242
		// (Invoke) Token: 0x060004D3 RID: 1235
		private delegate void SleepDelegate(IntPtr @this);

		// Token: 0x020000F3 RID: 243
		// (Invoke) Token: 0x060004D5 RID: 1237
		private delegate bool IsSleepingDelegate(IntPtr @this);

		// Token: 0x020000F4 RID: 244
		// (Invoke) Token: 0x060004D7 RID: 1239
		private delegate void WakeUpDelegate(IntPtr @this);

		// Token: 0x020000F5 RID: 245
		// (Invoke) Token: 0x060004D9 RID: 1241
		private delegate float get_sleepThresholdDelegate(IntPtr @this);

		// Token: 0x020000F6 RID: 246
		// (Invoke) Token: 0x060004DB RID: 1243
		private delegate void set_sleepThresholdDelegate(IntPtr @this, float value);

		// Token: 0x020000F7 RID: 247
		// (Invoke) Token: 0x060004DD RID: 1245
		private delegate int get_solverIterationsDelegate(IntPtr @this);

		// Token: 0x020000F8 RID: 248
		// (Invoke) Token: 0x060004DF RID: 1247
		private delegate void set_solverIterationsDelegate(IntPtr @this, int value);

		// Token: 0x020000F9 RID: 249
		// (Invoke) Token: 0x060004E1 RID: 1249
		private delegate int get_solverVelocityIterationsDelegate(IntPtr @this);

		// Token: 0x020000FA RID: 250
		// (Invoke) Token: 0x060004E3 RID: 1251
		private delegate void set_solverVelocityIterationsDelegate(IntPtr @this, int value);

		// Token: 0x020000FB RID: 251
		// (Invoke) Token: 0x060004E5 RID: 1253
		private delegate float get_maxAngularVelocityDelegate(IntPtr @this);

		// Token: 0x020000FC RID: 252
		// (Invoke) Token: 0x060004E7 RID: 1255
		private delegate void set_maxAngularVelocityDelegate(IntPtr @this, float value);

		// Token: 0x020000FD RID: 253
		// (Invoke) Token: 0x060004E9 RID: 1257
		private delegate float get_maxLinearVelocityDelegate(IntPtr @this);

		// Token: 0x020000FE RID: 254
		// (Invoke) Token: 0x060004EB RID: 1259
		private delegate void set_maxLinearVelocityDelegate(IntPtr @this, float value);

		// Token: 0x020000FF RID: 255
		// (Invoke) Token: 0x060004ED RID: 1261
		private delegate float get_maxJointVelocityDelegate(IntPtr @this);

		// Token: 0x02000100 RID: 256
		// (Invoke) Token: 0x060004EF RID: 1263
		private delegate void set_maxJointVelocityDelegate(IntPtr @this, float value);

		// Token: 0x02000101 RID: 257
		// (Invoke) Token: 0x060004F1 RID: 1265
		private delegate float get_maxDepenetrationVelocityDelegate(IntPtr @this);

		// Token: 0x02000102 RID: 258
		// (Invoke) Token: 0x060004F3 RID: 1267
		private delegate void set_maxDepenetrationVelocityDelegate(IntPtr @this, float value);

		// Token: 0x02000103 RID: 259
		// (Invoke) Token: 0x060004F5 RID: 1269
		private delegate int get_dofCountDelegate(IntPtr @this);

		// Token: 0x02000104 RID: 260
		// (Invoke) Token: 0x060004F7 RID: 1271
		private delegate int get_indexDelegate(IntPtr @this);

		// Token: 0x02000105 RID: 261
		// (Invoke) Token: 0x060004F9 RID: 1273
		private delegate int GetJointPositionsDelegate(IntPtr @this, IntPtr positions);

		// Token: 0x02000106 RID: 262
		// (Invoke) Token: 0x060004FB RID: 1275
		private delegate void SetJointPositionsDelegate(IntPtr @this, IntPtr positions);

		// Token: 0x02000107 RID: 263
		// (Invoke) Token: 0x060004FD RID: 1277
		private delegate int GetJointVelocitiesDelegate(IntPtr @this, IntPtr velocities);

		// Token: 0x02000108 RID: 264
		// (Invoke) Token: 0x060004FF RID: 1279
		private delegate void SetJointVelocitiesDelegate(IntPtr @this, IntPtr velocities);

		// Token: 0x02000109 RID: 265
		// (Invoke) Token: 0x06000501 RID: 1281
		private delegate int GetJointAccelerationsDelegate(IntPtr @this, IntPtr accelerations);

		// Token: 0x0200010A RID: 266
		// (Invoke) Token: 0x06000503 RID: 1283
		private delegate void SetJointAccelerationsDelegate(IntPtr @this, IntPtr accelerations);

		// Token: 0x0200010B RID: 267
		// (Invoke) Token: 0x06000505 RID: 1285
		private delegate int GetJointForcesDelegate(IntPtr @this, IntPtr forces);

		// Token: 0x0200010C RID: 268
		// (Invoke) Token: 0x06000507 RID: 1287
		private delegate void SetJointForcesDelegate(IntPtr @this, IntPtr forces);

		// Token: 0x0200010D RID: 269
		// (Invoke) Token: 0x06000509 RID: 1289
		private delegate int GetDriveTargetsDelegate(IntPtr @this, IntPtr targets);

		// Token: 0x0200010E RID: 270
		// (Invoke) Token: 0x0600050B RID: 1291
		private delegate void SetDriveTargetsDelegate(IntPtr @this, IntPtr targets);

		// Token: 0x0200010F RID: 271
		// (Invoke) Token: 0x0600050D RID: 1293
		private delegate int GetDriveTargetVelocitiesDelegate(IntPtr @this, IntPtr targetVelocities);

		// Token: 0x02000110 RID: 272
		// (Invoke) Token: 0x0600050F RID: 1295
		private delegate void SetDriveTargetVelocitiesDelegate(IntPtr @this, IntPtr targetVelocities);

		// Token: 0x02000111 RID: 273
		// (Invoke) Token: 0x06000511 RID: 1297
		private delegate int GetDofStartIndicesDelegate(IntPtr @this, IntPtr dofStartIndices);

		// Token: 0x02000112 RID: 274
		// (Invoke) Token: 0x06000513 RID: 1299
		private delegate CollisionDetectionMode get_collisionDetectionModeDelegate(IntPtr @this);

		// Token: 0x02000113 RID: 275
		// (Invoke) Token: 0x06000515 RID: 1301
		private delegate void set_collisionDetectionModeDelegate(IntPtr @this, CollisionDetectionMode value);

		// Token: 0x02000114 RID: 276
		// (Invoke) Token: 0x06000517 RID: 1303
		private delegate void get_anchorPosition_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000115 RID: 277
		// (Invoke) Token: 0x06000519 RID: 1305
		private delegate void set_anchorPosition_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000116 RID: 278
		// (Invoke) Token: 0x0600051B RID: 1307
		private delegate void get_parentAnchorPosition_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000117 RID: 279
		// (Invoke) Token: 0x0600051D RID: 1309
		private delegate void set_parentAnchorPosition_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000118 RID: 280
		// (Invoke) Token: 0x0600051F RID: 1311
		private delegate void get_anchorRotation_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000119 RID: 281
		// (Invoke) Token: 0x06000521 RID: 1313
		private delegate void set_anchorRotation_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200011A RID: 282
		// (Invoke) Token: 0x06000523 RID: 1315
		private delegate void get_parentAnchorRotation_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200011B RID: 283
		// (Invoke) Token: 0x06000525 RID: 1317
		private delegate void set_parentAnchorRotation_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200011C RID: 284
		// (Invoke) Token: 0x06000527 RID: 1319
		private delegate void get_xDrive_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200011D RID: 285
		// (Invoke) Token: 0x06000529 RID: 1321
		private delegate void set_xDrive_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200011E RID: 286
		// (Invoke) Token: 0x0600052B RID: 1323
		private delegate void get_yDrive_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200011F RID: 287
		// (Invoke) Token: 0x0600052D RID: 1325
		private delegate void set_yDrive_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000120 RID: 288
		// (Invoke) Token: 0x0600052F RID: 1327
		private delegate void get_zDrive_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000121 RID: 289
		// (Invoke) Token: 0x06000531 RID: 1329
		private delegate void set_zDrive_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000122 RID: 290
		// (Invoke) Token: 0x06000533 RID: 1331
		private delegate void AddForce_InjectedDelegate(IntPtr @this, IntPtr force, ForceMode mode);

		// Token: 0x02000123 RID: 291
		// (Invoke) Token: 0x06000535 RID: 1333
		private delegate void AddRelativeForce_InjectedDelegate(IntPtr @this, IntPtr force, ForceMode mode);

		// Token: 0x02000124 RID: 292
		// (Invoke) Token: 0x06000537 RID: 1335
		private delegate void AddTorque_InjectedDelegate(IntPtr @this, IntPtr torque, ForceMode mode);

		// Token: 0x02000125 RID: 293
		// (Invoke) Token: 0x06000539 RID: 1337
		private delegate void AddRelativeTorque_InjectedDelegate(IntPtr @this, IntPtr torque, ForceMode mode);

		// Token: 0x02000126 RID: 294
		// (Invoke) Token: 0x0600053B RID: 1339
		private delegate void AddForceAtPosition_InjectedDelegate(IntPtr @this, IntPtr force, IntPtr position, ForceMode mode);

		// Token: 0x02000127 RID: 295
		// (Invoke) Token: 0x0600053D RID: 1341
		private delegate void get_velocity_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000128 RID: 296
		// (Invoke) Token: 0x0600053F RID: 1343
		private delegate void set_velocity_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000129 RID: 297
		// (Invoke) Token: 0x06000541 RID: 1345
		private delegate void get_angularVelocity_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200012A RID: 298
		// (Invoke) Token: 0x06000543 RID: 1347
		private delegate void set_angularVelocity_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200012B RID: 299
		// (Invoke) Token: 0x06000545 RID: 1349
		private delegate void get_centerOfMass_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200012C RID: 300
		// (Invoke) Token: 0x06000547 RID: 1351
		private delegate void set_centerOfMass_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200012D RID: 301
		// (Invoke) Token: 0x06000549 RID: 1353
		private delegate void get_worldCenterOfMass_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200012E RID: 302
		// (Invoke) Token: 0x0600054B RID: 1355
		private delegate void get_inertiaTensor_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200012F RID: 303
		// (Invoke) Token: 0x0600054D RID: 1357
		private delegate void set_inertiaTensor_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000130 RID: 304
		// (Invoke) Token: 0x0600054F RID: 1359
		private delegate void get_inertiaTensorRotation_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000131 RID: 305
		// (Invoke) Token: 0x06000551 RID: 1361
		private delegate void set_inertiaTensorRotation_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000132 RID: 306
		// (Invoke) Token: 0x06000553 RID: 1363
		private delegate void get_jointPosition_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000133 RID: 307
		// (Invoke) Token: 0x06000555 RID: 1365
		private delegate void set_jointPosition_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000134 RID: 308
		// (Invoke) Token: 0x06000557 RID: 1367
		private delegate void get_jointVelocity_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000135 RID: 309
		// (Invoke) Token: 0x06000559 RID: 1369
		private delegate void set_jointVelocity_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000136 RID: 310
		// (Invoke) Token: 0x0600055B RID: 1371
		private delegate void get_jointAcceleration_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000137 RID: 311
		// (Invoke) Token: 0x0600055D RID: 1373
		private delegate void set_jointAcceleration_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000138 RID: 312
		// (Invoke) Token: 0x0600055F RID: 1375
		private delegate void get_jointForce_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000139 RID: 313
		// (Invoke) Token: 0x06000561 RID: 1377
		private delegate void set_jointForce_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200013A RID: 314
		// (Invoke) Token: 0x06000563 RID: 1379
		private delegate void TeleportRoot_InjectedDelegate(IntPtr @this, IntPtr position, IntPtr rotation);

		// Token: 0x0200013B RID: 315
		// (Invoke) Token: 0x06000565 RID: 1381
		private delegate void GetClosestPoint_InjectedDelegate(IntPtr @this, IntPtr point, [Out] IntPtr ret);

		// Token: 0x0200013C RID: 316
		// (Invoke) Token: 0x06000567 RID: 1383
		private delegate void GetRelativePointVelocity_InjectedDelegate(IntPtr @this, IntPtr relativePoint, [Out] IntPtr ret);

		// Token: 0x0200013D RID: 317
		// (Invoke) Token: 0x06000569 RID: 1385
		private delegate void GetPointVelocity_InjectedDelegate(IntPtr @this, IntPtr worldPoint, [Out] IntPtr ret);
	}
}
