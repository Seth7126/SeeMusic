using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.AI
{
	// Token: 0x0200006D RID: 109
	public sealed class NavMeshAgent : Behaviour
	{
		// Token: 0x06000173 RID: 371 RVA: 0x00003734 File Offset: 0x00001934
		public bool SetDestination(Vector3 target)
		{
			return this.SetDestination_Injected(ref target);
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000174 RID: 372 RVA: 0x00003740 File Offset: 0x00001940
		// (set) Token: 0x06000175 RID: 373 RVA: 0x00003756 File Offset: 0x00001956
		public Vector3 destination
		{
			get
			{
				Vector3 vector;
				this.get_destination_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_destination_Injected(ref value);
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000176 RID: 374 RVA: 0x00003760 File Offset: 0x00001960
		// (set) Token: 0x06000178 RID: 376 RVA: 0x00003BC8 File Offset: 0x00001DC8
		public float stoppingDistance
		{
			get
			{
				return NavMeshAgent.get_stoppingDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				NavMeshAgent.set_stoppingDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000179 RID: 377 RVA: 0x00003BE0 File Offset: 0x00001DE0
		// (set) Token: 0x0600017A RID: 378 RVA: 0x00003BF6 File Offset: 0x00001DF6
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

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600017B RID: 379 RVA: 0x00003C00 File Offset: 0x00001E00
		// (set) Token: 0x0600017C RID: 380 RVA: 0x00003C16 File Offset: 0x00001E16
		public Vector3 nextPosition
		{
			get
			{
				Vector3 vector;
				this.get_nextPosition_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_nextPosition_Injected(ref value);
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600017D RID: 381 RVA: 0x00003C20 File Offset: 0x00001E20
		public Vector3 steeringTarget
		{
			get
			{
				Vector3 vector;
				this.get_steeringTarget_Injected(out vector);
				return vector;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x0600017E RID: 382 RVA: 0x00003C38 File Offset: 0x00001E38
		public Vector3 desiredVelocity
		{
			get
			{
				Vector3 vector;
				this.get_desiredVelocity_Injected(out vector);
				return vector;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600017F RID: 383 RVA: 0x00003C4E File Offset: 0x00001E4E
		public float remainingDistance
		{
			get
			{
				return NavMeshAgent.get_remainingDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000180 RID: 384 RVA: 0x00003C60 File Offset: 0x00001E60
		// (set) Token: 0x06000181 RID: 385 RVA: 0x00003C72 File Offset: 0x00001E72
		public float baseOffset
		{
			get
			{
				return NavMeshAgent.get_baseOffsetDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				NavMeshAgent.set_baseOffsetDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000182 RID: 386 RVA: 0x00003C88 File Offset: 0x00001E88
		public bool isOnOffMeshLink
		{
			get
			{
				return NavMeshAgent.get_isOnOffMeshLinkDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00003C9A File Offset: 0x00001E9A
		public void ActivateCurrentOffMeshLink(bool activated)
		{
			NavMeshAgent.ActivateCurrentOffMeshLinkDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), activated);
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000184 RID: 388 RVA: 0x00003CB0 File Offset: 0x00001EB0
		public OffMeshLinkData currentOffMeshLinkData
		{
			get
			{
				return this.GetCurrentOffMeshLinkDataInternal();
			}
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00003CB8 File Offset: 0x00001EB8
		public OffMeshLinkData GetCurrentOffMeshLinkDataInternal()
		{
			OffMeshLinkData offMeshLinkData;
			this.GetCurrentOffMeshLinkDataInternal_Injected(out offMeshLinkData);
			return offMeshLinkData;
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000186 RID: 390 RVA: 0x00003CCE File Offset: 0x00001ECE
		public OffMeshLinkData nextOffMeshLinkData
		{
			get
			{
				return this.GetNextOffMeshLinkDataInternal();
			}
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00003CD8 File Offset: 0x00001ED8
		public OffMeshLinkData GetNextOffMeshLinkDataInternal()
		{
			OffMeshLinkData offMeshLinkData;
			this.GetNextOffMeshLinkDataInternal_Injected(out offMeshLinkData);
			return offMeshLinkData;
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00003CEE File Offset: 0x00001EEE
		public void CompleteOffMeshLink()
		{
			NavMeshAgent.CompleteOffMeshLinkDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000189 RID: 393 RVA: 0x00003D00 File Offset: 0x00001F00
		// (set) Token: 0x0600018A RID: 394 RVA: 0x00003D12 File Offset: 0x00001F12
		public bool autoTraverseOffMeshLink
		{
			get
			{
				return NavMeshAgent.get_autoTraverseOffMeshLinkDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				NavMeshAgent.set_autoTraverseOffMeshLinkDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600018B RID: 395 RVA: 0x00003D28 File Offset: 0x00001F28
		// (set) Token: 0x0600018C RID: 396 RVA: 0x00003D3A File Offset: 0x00001F3A
		public bool autoBraking
		{
			get
			{
				return NavMeshAgent.get_autoBrakingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				NavMeshAgent.set_autoBrakingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600018D RID: 397 RVA: 0x00003D50 File Offset: 0x00001F50
		// (set) Token: 0x0600018E RID: 398 RVA: 0x00003D62 File Offset: 0x00001F62
		public bool autoRepath
		{
			get
			{
				return NavMeshAgent.get_autoRepathDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				NavMeshAgent.set_autoRepathDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600018F RID: 399 RVA: 0x00003D78 File Offset: 0x00001F78
		public bool hasPath
		{
			get
			{
				return NavMeshAgent.get_hasPathDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000190 RID: 400 RVA: 0x00003D8A File Offset: 0x00001F8A
		public bool pathPending
		{
			get
			{
				return NavMeshAgent.get_pathPendingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000191 RID: 401 RVA: 0x00003D9C File Offset: 0x00001F9C
		public bool isPathStale
		{
			get
			{
				return NavMeshAgent.get_isPathStaleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000192 RID: 402 RVA: 0x00003DAE File Offset: 0x00001FAE
		public NavMeshPathStatus pathStatus
		{
			get
			{
				return NavMeshAgent.get_pathStatusDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000193 RID: 403 RVA: 0x00003DC0 File Offset: 0x00001FC0
		public Vector3 pathEndPosition
		{
			get
			{
				Vector3 vector;
				this.get_pathEndPosition_Injected(out vector);
				return vector;
			}
		}

		// Token: 0x06000194 RID: 404 RVA: 0x00003DD6 File Offset: 0x00001FD6
		public bool Warp(Vector3 newPosition)
		{
			return this.Warp_Injected(ref newPosition);
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00003DE0 File Offset: 0x00001FE0
		public void Move(Vector3 offset)
		{
			this.Move_Injected(ref offset);
		}

		// Token: 0x06000196 RID: 406 RVA: 0x00003DEA File Offset: 0x00001FEA
		public void Stop()
		{
			NavMeshAgent.StopDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00003DFC File Offset: 0x00001FFC
		public void Stop(bool stopUpdates)
		{
			this.Stop();
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00003E06 File Offset: 0x00002006
		public void Resume()
		{
			NavMeshAgent.ResumeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000199 RID: 409 RVA: 0x00003E18 File Offset: 0x00002018
		// (set) Token: 0x0600019A RID: 410 RVA: 0x00003E2A File Offset: 0x0000202A
		public bool isStopped
		{
			get
			{
				return NavMeshAgent.get_isStoppedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				NavMeshAgent.set_isStoppedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x0600019B RID: 411 RVA: 0x00003E40 File Offset: 0x00002040
		public void ResetPath()
		{
			NavMeshAgent.ResetPathDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x0600019C RID: 412 RVA: 0x00003E52 File Offset: 0x00002052
		public bool SetPath(NavMeshPath path)
		{
			return NavMeshAgent.SetPathDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(path));
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600019D RID: 413 RVA: 0x00003E70 File Offset: 0x00002070
		// (set) Token: 0x0600019E RID: 414 RVA: 0x00003E94 File Offset: 0x00002094
		public NavMeshPath path
		{
			get
			{
				NavMeshPath navMeshPath = new NavMeshPath();
				this.CopyPathTo(navMeshPath);
				return navMeshPath;
			}
			set
			{
				bool flag = value == null;
				if (flag)
				{
					throw new NullReferenceException();
				}
				this.SetPath(value);
			}
		}

		// Token: 0x0600019F RID: 415 RVA: 0x00003EB8 File Offset: 0x000020B8
		public void CopyPathTo(NavMeshPath path)
		{
			NavMeshAgent.CopyPathToDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(path));
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x00003ED3 File Offset: 0x000020D3
		public bool FindClosestEdge(out NavMeshHit hit)
		{
			return NavMeshAgent.FindClosestEdgeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out hit);
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x00003EE9 File Offset: 0x000020E9
		public bool Raycast(Vector3 targetPosition, out NavMeshHit hit)
		{
			return this.Raycast_Injected(ref targetPosition, out hit);
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x00003EF4 File Offset: 0x000020F4
		public bool CalculatePath(Vector3 targetPosition, NavMeshPath path)
		{
			path.ClearCorners();
			return this.CalculatePathInternal(targetPosition, path);
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x00003F15 File Offset: 0x00002115
		public bool CalculatePathInternal(Vector3 targetPosition, NavMeshPath path)
		{
			return this.CalculatePathInternal_Injected(ref targetPosition, path);
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x00003F20 File Offset: 0x00002120
		public bool SamplePathPosition(int areaMask, float maxDistance, out NavMeshHit hit)
		{
			return NavMeshAgent.SamplePathPositionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), areaMask, maxDistance, out hit);
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00003F3E File Offset: 0x0000213E
		public void SetLayerCost(int layer, float cost)
		{
			NavMeshAgent.SetLayerCostDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), layer, cost);
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x00003F58 File Offset: 0x00002158
		public float GetLayerCost(int layer)
		{
			return NavMeshAgent.GetLayerCostDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), layer);
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x00003F6E File Offset: 0x0000216E
		public void SetAreaCost(int areaIndex, float areaCost)
		{
			NavMeshAgent.SetAreaCostDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), areaIndex, areaCost);
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x00003F88 File Offset: 0x00002188
		public float GetAreaCost(int areaIndex)
		{
			return NavMeshAgent.GetAreaCostDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), areaIndex);
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x00003F9E File Offset: 0x0000219E
		public Object navMeshOwner
		{
			get
			{
				return this.GetOwnerInternal();
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060001AA RID: 426 RVA: 0x00003FA6 File Offset: 0x000021A6
		// (set) Token: 0x060001AB RID: 427 RVA: 0x00003FB8 File Offset: 0x000021B8
		public int agentTypeID
		{
			get
			{
				return NavMeshAgent.get_agentTypeIDDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				NavMeshAgent.set_agentTypeIDDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x060001AC RID: 428 RVA: 0x00003FD0 File Offset: 0x000021D0
		public Object GetOwnerInternal()
		{
			IntPtr intPtr = NavMeshAgent.GetOwnerInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060001AD RID: 429 RVA: 0x00004008 File Offset: 0x00002208
		// (set) Token: 0x060001AE RID: 430 RVA: 0x00004020 File Offset: 0x00002220
		public int walkableMask
		{
			get
			{
				return this.areaMask;
			}
			set
			{
				this.areaMask = value;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060001AF RID: 431 RVA: 0x0000402B File Offset: 0x0000222B
		// (set) Token: 0x060001B0 RID: 432 RVA: 0x0000403D File Offset: 0x0000223D
		public int areaMask
		{
			get
			{
				return NavMeshAgent.get_areaMaskDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				NavMeshAgent.set_areaMaskDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060001B1 RID: 433 RVA: 0x00004053 File Offset: 0x00002253
		// (set) Token: 0x060001B2 RID: 434 RVA: 0x00004065 File Offset: 0x00002265
		public float speed
		{
			get
			{
				return NavMeshAgent.get_speedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				NavMeshAgent.set_speedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060001B3 RID: 435 RVA: 0x0000407B File Offset: 0x0000227B
		// (set) Token: 0x060001B4 RID: 436 RVA: 0x0000408D File Offset: 0x0000228D
		public float angularSpeed
		{
			get
			{
				return NavMeshAgent.get_angularSpeedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				NavMeshAgent.set_angularSpeedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060001B5 RID: 437 RVA: 0x000040A3 File Offset: 0x000022A3
		// (set) Token: 0x060001B6 RID: 438 RVA: 0x000040B5 File Offset: 0x000022B5
		public float acceleration
		{
			get
			{
				return NavMeshAgent.get_accelerationDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				NavMeshAgent.set_accelerationDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060001B7 RID: 439 RVA: 0x000040CB File Offset: 0x000022CB
		// (set) Token: 0x060001B8 RID: 440 RVA: 0x000040DD File Offset: 0x000022DD
		public bool updatePosition
		{
			get
			{
				return NavMeshAgent.get_updatePositionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				NavMeshAgent.set_updatePositionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x000040F3 File Offset: 0x000022F3
		// (set) Token: 0x060001BA RID: 442 RVA: 0x00004105 File Offset: 0x00002305
		public bool updateRotation
		{
			get
			{
				return NavMeshAgent.get_updateRotationDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				NavMeshAgent.set_updateRotationDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060001BB RID: 443 RVA: 0x0000411B File Offset: 0x0000231B
		// (set) Token: 0x060001BC RID: 444 RVA: 0x0000412D File Offset: 0x0000232D
		public bool updateUpAxis
		{
			get
			{
				return NavMeshAgent.get_updateUpAxisDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				NavMeshAgent.set_updateUpAxisDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060001BD RID: 445 RVA: 0x00004143 File Offset: 0x00002343
		// (set) Token: 0x060001BE RID: 446 RVA: 0x00004155 File Offset: 0x00002355
		public float radius
		{
			get
			{
				return NavMeshAgent.get_radiusDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				NavMeshAgent.set_radiusDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060001BF RID: 447 RVA: 0x0000416B File Offset: 0x0000236B
		// (set) Token: 0x060001C0 RID: 448 RVA: 0x0000417D File Offset: 0x0000237D
		public float height
		{
			get
			{
				return NavMeshAgent.get_heightDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				NavMeshAgent.set_heightDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060001C1 RID: 449 RVA: 0x00004193 File Offset: 0x00002393
		// (set) Token: 0x060001C2 RID: 450 RVA: 0x000041A5 File Offset: 0x000023A5
		public ObstacleAvoidanceType obstacleAvoidanceType
		{
			get
			{
				return NavMeshAgent.get_obstacleAvoidanceTypeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				NavMeshAgent.set_obstacleAvoidanceTypeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060001C3 RID: 451 RVA: 0x000041BB File Offset: 0x000023BB
		// (set) Token: 0x060001C4 RID: 452 RVA: 0x000041CD File Offset: 0x000023CD
		public int avoidancePriority
		{
			get
			{
				return NavMeshAgent.get_avoidancePriorityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				NavMeshAgent.set_avoidancePriorityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060001C5 RID: 453 RVA: 0x000041E3 File Offset: 0x000023E3
		public bool isOnNavMesh
		{
			get
			{
				return NavMeshAgent.get_isOnNavMeshDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x000041F5 File Offset: 0x000023F5
		public bool SetDestination_Injected(ref Vector3 target)
		{
			return NavMeshAgent.SetDestination_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref target);
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x0000420B File Offset: 0x0000240B
		public void get_destination_Injected(out Vector3 ret)
		{
			NavMeshAgent.get_destination_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x00004221 File Offset: 0x00002421
		public void set_destination_Injected(ref Vector3 value)
		{
			NavMeshAgent.set_destination_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x00004237 File Offset: 0x00002437
		public void get_velocity_Injected(out Vector3 ret)
		{
			NavMeshAgent.get_velocity_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060001CA RID: 458 RVA: 0x0000424D File Offset: 0x0000244D
		public void set_velocity_Injected(ref Vector3 value)
		{
			NavMeshAgent.set_velocity_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x060001CB RID: 459 RVA: 0x00004263 File Offset: 0x00002463
		public void get_nextPosition_Injected(out Vector3 ret)
		{
			NavMeshAgent.get_nextPosition_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060001CC RID: 460 RVA: 0x00004279 File Offset: 0x00002479
		public void set_nextPosition_Injected(ref Vector3 value)
		{
			NavMeshAgent.set_nextPosition_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x060001CD RID: 461 RVA: 0x0000428F File Offset: 0x0000248F
		public void get_steeringTarget_Injected(out Vector3 ret)
		{
			NavMeshAgent.get_steeringTarget_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060001CE RID: 462 RVA: 0x000042A5 File Offset: 0x000024A5
		public void get_desiredVelocity_Injected(out Vector3 ret)
		{
			NavMeshAgent.get_desiredVelocity_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060001CF RID: 463 RVA: 0x000042BB File Offset: 0x000024BB
		public void GetCurrentOffMeshLinkDataInternal_Injected(out OffMeshLinkData ret)
		{
			NavMeshAgent.GetCurrentOffMeshLinkDataInternal_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x000042D1 File Offset: 0x000024D1
		public void GetNextOffMeshLinkDataInternal_Injected(out OffMeshLinkData ret)
		{
			NavMeshAgent.GetNextOffMeshLinkDataInternal_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x000042E7 File Offset: 0x000024E7
		public void get_pathEndPosition_Injected(out Vector3 ret)
		{
			NavMeshAgent.get_pathEndPosition_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x000042FD File Offset: 0x000024FD
		public bool Warp_Injected(ref Vector3 newPosition)
		{
			return NavMeshAgent.Warp_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref newPosition);
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x00004313 File Offset: 0x00002513
		public void Move_Injected(ref Vector3 offset)
		{
			NavMeshAgent.Move_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref offset);
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x00004329 File Offset: 0x00002529
		public bool Raycast_Injected(ref Vector3 targetPosition, out NavMeshHit hit)
		{
			return NavMeshAgent.Raycast_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref targetPosition, out hit);
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x00004343 File Offset: 0x00002543
		public bool CalculatePathInternal_Injected(ref Vector3 targetPosition, NavMeshPath path)
		{
			return NavMeshAgent.CalculatePathInternal_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref targetPosition, IL2CPP.Il2CppObjectBaseToPtr(path));
		}

		// Token: 0x040000B1 RID: 177
		private static readonly NavMeshAgent.get_stoppingDistanceDelegate get_stoppingDistanceDelegateField = IL2CPP.ResolveICall<NavMeshAgent.get_stoppingDistanceDelegate>("UnityEngine.AI.NavMeshAgent::get_stoppingDistance");

		// Token: 0x040000B2 RID: 178
		private static readonly NavMeshAgent.set_stoppingDistanceDelegate set_stoppingDistanceDelegateField = IL2CPP.ResolveICall<NavMeshAgent.set_stoppingDistanceDelegate>("UnityEngine.AI.NavMeshAgent::set_stoppingDistance");

		// Token: 0x040000B3 RID: 179
		private static readonly NavMeshAgent.get_remainingDistanceDelegate get_remainingDistanceDelegateField = IL2CPP.ResolveICall<NavMeshAgent.get_remainingDistanceDelegate>("UnityEngine.AI.NavMeshAgent::get_remainingDistance");

		// Token: 0x040000B4 RID: 180
		private static readonly NavMeshAgent.get_baseOffsetDelegate get_baseOffsetDelegateField = IL2CPP.ResolveICall<NavMeshAgent.get_baseOffsetDelegate>("UnityEngine.AI.NavMeshAgent::get_baseOffset");

		// Token: 0x040000B5 RID: 181
		private static readonly NavMeshAgent.set_baseOffsetDelegate set_baseOffsetDelegateField = IL2CPP.ResolveICall<NavMeshAgent.set_baseOffsetDelegate>("UnityEngine.AI.NavMeshAgent::set_baseOffset");

		// Token: 0x040000B6 RID: 182
		private static readonly NavMeshAgent.get_isOnOffMeshLinkDelegate get_isOnOffMeshLinkDelegateField = IL2CPP.ResolveICall<NavMeshAgent.get_isOnOffMeshLinkDelegate>("UnityEngine.AI.NavMeshAgent::get_isOnOffMeshLink");

		// Token: 0x040000B7 RID: 183
		private static readonly NavMeshAgent.ActivateCurrentOffMeshLinkDelegate ActivateCurrentOffMeshLinkDelegateField = IL2CPP.ResolveICall<NavMeshAgent.ActivateCurrentOffMeshLinkDelegate>("UnityEngine.AI.NavMeshAgent::ActivateCurrentOffMeshLink");

		// Token: 0x040000B8 RID: 184
		private static readonly NavMeshAgent.CompleteOffMeshLinkDelegate CompleteOffMeshLinkDelegateField = IL2CPP.ResolveICall<NavMeshAgent.CompleteOffMeshLinkDelegate>("UnityEngine.AI.NavMeshAgent::CompleteOffMeshLink");

		// Token: 0x040000B9 RID: 185
		private static readonly NavMeshAgent.get_autoTraverseOffMeshLinkDelegate get_autoTraverseOffMeshLinkDelegateField = IL2CPP.ResolveICall<NavMeshAgent.get_autoTraverseOffMeshLinkDelegate>("UnityEngine.AI.NavMeshAgent::get_autoTraverseOffMeshLink");

		// Token: 0x040000BA RID: 186
		private static readonly NavMeshAgent.set_autoTraverseOffMeshLinkDelegate set_autoTraverseOffMeshLinkDelegateField = IL2CPP.ResolveICall<NavMeshAgent.set_autoTraverseOffMeshLinkDelegate>("UnityEngine.AI.NavMeshAgent::set_autoTraverseOffMeshLink");

		// Token: 0x040000BB RID: 187
		private static readonly NavMeshAgent.get_autoBrakingDelegate get_autoBrakingDelegateField = IL2CPP.ResolveICall<NavMeshAgent.get_autoBrakingDelegate>("UnityEngine.AI.NavMeshAgent::get_autoBraking");

		// Token: 0x040000BC RID: 188
		private static readonly NavMeshAgent.set_autoBrakingDelegate set_autoBrakingDelegateField = IL2CPP.ResolveICall<NavMeshAgent.set_autoBrakingDelegate>("UnityEngine.AI.NavMeshAgent::set_autoBraking");

		// Token: 0x040000BD RID: 189
		private static readonly NavMeshAgent.get_autoRepathDelegate get_autoRepathDelegateField = IL2CPP.ResolveICall<NavMeshAgent.get_autoRepathDelegate>("UnityEngine.AI.NavMeshAgent::get_autoRepath");

		// Token: 0x040000BE RID: 190
		private static readonly NavMeshAgent.set_autoRepathDelegate set_autoRepathDelegateField = IL2CPP.ResolveICall<NavMeshAgent.set_autoRepathDelegate>("UnityEngine.AI.NavMeshAgent::set_autoRepath");

		// Token: 0x040000BF RID: 191
		private static readonly NavMeshAgent.get_hasPathDelegate get_hasPathDelegateField = IL2CPP.ResolveICall<NavMeshAgent.get_hasPathDelegate>("UnityEngine.AI.NavMeshAgent::get_hasPath");

		// Token: 0x040000C0 RID: 192
		private static readonly NavMeshAgent.get_pathPendingDelegate get_pathPendingDelegateField = IL2CPP.ResolveICall<NavMeshAgent.get_pathPendingDelegate>("UnityEngine.AI.NavMeshAgent::get_pathPending");

		// Token: 0x040000C1 RID: 193
		private static readonly NavMeshAgent.get_isPathStaleDelegate get_isPathStaleDelegateField = IL2CPP.ResolveICall<NavMeshAgent.get_isPathStaleDelegate>("UnityEngine.AI.NavMeshAgent::get_isPathStale");

		// Token: 0x040000C2 RID: 194
		private static readonly NavMeshAgent.get_pathStatusDelegate get_pathStatusDelegateField = IL2CPP.ResolveICall<NavMeshAgent.get_pathStatusDelegate>("UnityEngine.AI.NavMeshAgent::get_pathStatus");

		// Token: 0x040000C3 RID: 195
		private static readonly NavMeshAgent.StopDelegate StopDelegateField = IL2CPP.ResolveICall<NavMeshAgent.StopDelegate>("UnityEngine.AI.NavMeshAgent::Stop");

		// Token: 0x040000C4 RID: 196
		private static readonly NavMeshAgent.ResumeDelegate ResumeDelegateField = IL2CPP.ResolveICall<NavMeshAgent.ResumeDelegate>("UnityEngine.AI.NavMeshAgent::Resume");

		// Token: 0x040000C5 RID: 197
		private static readonly NavMeshAgent.get_isStoppedDelegate get_isStoppedDelegateField = IL2CPP.ResolveICall<NavMeshAgent.get_isStoppedDelegate>("UnityEngine.AI.NavMeshAgent::get_isStopped");

		// Token: 0x040000C6 RID: 198
		private static readonly NavMeshAgent.set_isStoppedDelegate set_isStoppedDelegateField = IL2CPP.ResolveICall<NavMeshAgent.set_isStoppedDelegate>("UnityEngine.AI.NavMeshAgent::set_isStopped");

		// Token: 0x040000C7 RID: 199
		private static readonly NavMeshAgent.ResetPathDelegate ResetPathDelegateField = IL2CPP.ResolveICall<NavMeshAgent.ResetPathDelegate>("UnityEngine.AI.NavMeshAgent::ResetPath");

		// Token: 0x040000C8 RID: 200
		private static readonly NavMeshAgent.SetPathDelegate SetPathDelegateField = IL2CPP.ResolveICall<NavMeshAgent.SetPathDelegate>("UnityEngine.AI.NavMeshAgent::SetPath");

		// Token: 0x040000C9 RID: 201
		private static readonly NavMeshAgent.CopyPathToDelegate CopyPathToDelegateField = IL2CPP.ResolveICall<NavMeshAgent.CopyPathToDelegate>("UnityEngine.AI.NavMeshAgent::CopyPathTo");

		// Token: 0x040000CA RID: 202
		private static readonly NavMeshAgent.FindClosestEdgeDelegate FindClosestEdgeDelegateField = IL2CPP.ResolveICall<NavMeshAgent.FindClosestEdgeDelegate>("UnityEngine.AI.NavMeshAgent::FindClosestEdge");

		// Token: 0x040000CB RID: 203
		private static readonly NavMeshAgent.SamplePathPositionDelegate SamplePathPositionDelegateField = IL2CPP.ResolveICall<NavMeshAgent.SamplePathPositionDelegate>("UnityEngine.AI.NavMeshAgent::SamplePathPosition");

		// Token: 0x040000CC RID: 204
		private static readonly NavMeshAgent.SetLayerCostDelegate SetLayerCostDelegateField = IL2CPP.ResolveICall<NavMeshAgent.SetLayerCostDelegate>("UnityEngine.AI.NavMeshAgent::SetLayerCost");

		// Token: 0x040000CD RID: 205
		private static readonly NavMeshAgent.GetLayerCostDelegate GetLayerCostDelegateField = IL2CPP.ResolveICall<NavMeshAgent.GetLayerCostDelegate>("UnityEngine.AI.NavMeshAgent::GetLayerCost");

		// Token: 0x040000CE RID: 206
		private static readonly NavMeshAgent.SetAreaCostDelegate SetAreaCostDelegateField = IL2CPP.ResolveICall<NavMeshAgent.SetAreaCostDelegate>("UnityEngine.AI.NavMeshAgent::SetAreaCost");

		// Token: 0x040000CF RID: 207
		private static readonly NavMeshAgent.GetAreaCostDelegate GetAreaCostDelegateField = IL2CPP.ResolveICall<NavMeshAgent.GetAreaCostDelegate>("UnityEngine.AI.NavMeshAgent::GetAreaCost");

		// Token: 0x040000D0 RID: 208
		private static readonly NavMeshAgent.get_agentTypeIDDelegate get_agentTypeIDDelegateField = IL2CPP.ResolveICall<NavMeshAgent.get_agentTypeIDDelegate>("UnityEngine.AI.NavMeshAgent::get_agentTypeID");

		// Token: 0x040000D1 RID: 209
		private static readonly NavMeshAgent.set_agentTypeIDDelegate set_agentTypeIDDelegateField = IL2CPP.ResolveICall<NavMeshAgent.set_agentTypeIDDelegate>("UnityEngine.AI.NavMeshAgent::set_agentTypeID");

		// Token: 0x040000D2 RID: 210
		private static readonly NavMeshAgent.GetOwnerInternalDelegate GetOwnerInternalDelegateField = IL2CPP.ResolveICall<NavMeshAgent.GetOwnerInternalDelegate>("UnityEngine.AI.NavMeshAgent::GetOwnerInternal");

		// Token: 0x040000D3 RID: 211
		private static readonly NavMeshAgent.get_areaMaskDelegate get_areaMaskDelegateField = IL2CPP.ResolveICall<NavMeshAgent.get_areaMaskDelegate>("UnityEngine.AI.NavMeshAgent::get_areaMask");

		// Token: 0x040000D4 RID: 212
		private static readonly NavMeshAgent.set_areaMaskDelegate set_areaMaskDelegateField = IL2CPP.ResolveICall<NavMeshAgent.set_areaMaskDelegate>("UnityEngine.AI.NavMeshAgent::set_areaMask");

		// Token: 0x040000D5 RID: 213
		private static readonly NavMeshAgent.get_speedDelegate get_speedDelegateField = IL2CPP.ResolveICall<NavMeshAgent.get_speedDelegate>("UnityEngine.AI.NavMeshAgent::get_speed");

		// Token: 0x040000D6 RID: 214
		private static readonly NavMeshAgent.set_speedDelegate set_speedDelegateField = IL2CPP.ResolveICall<NavMeshAgent.set_speedDelegate>("UnityEngine.AI.NavMeshAgent::set_speed");

		// Token: 0x040000D7 RID: 215
		private static readonly NavMeshAgent.get_angularSpeedDelegate get_angularSpeedDelegateField = IL2CPP.ResolveICall<NavMeshAgent.get_angularSpeedDelegate>("UnityEngine.AI.NavMeshAgent::get_angularSpeed");

		// Token: 0x040000D8 RID: 216
		private static readonly NavMeshAgent.set_angularSpeedDelegate set_angularSpeedDelegateField = IL2CPP.ResolveICall<NavMeshAgent.set_angularSpeedDelegate>("UnityEngine.AI.NavMeshAgent::set_angularSpeed");

		// Token: 0x040000D9 RID: 217
		private static readonly NavMeshAgent.get_accelerationDelegate get_accelerationDelegateField = IL2CPP.ResolveICall<NavMeshAgent.get_accelerationDelegate>("UnityEngine.AI.NavMeshAgent::get_acceleration");

		// Token: 0x040000DA RID: 218
		private static readonly NavMeshAgent.set_accelerationDelegate set_accelerationDelegateField = IL2CPP.ResolveICall<NavMeshAgent.set_accelerationDelegate>("UnityEngine.AI.NavMeshAgent::set_acceleration");

		// Token: 0x040000DB RID: 219
		private static readonly NavMeshAgent.get_updatePositionDelegate get_updatePositionDelegateField = IL2CPP.ResolveICall<NavMeshAgent.get_updatePositionDelegate>("UnityEngine.AI.NavMeshAgent::get_updatePosition");

		// Token: 0x040000DC RID: 220
		private static readonly NavMeshAgent.set_updatePositionDelegate set_updatePositionDelegateField = IL2CPP.ResolveICall<NavMeshAgent.set_updatePositionDelegate>("UnityEngine.AI.NavMeshAgent::set_updatePosition");

		// Token: 0x040000DD RID: 221
		private static readonly NavMeshAgent.get_updateRotationDelegate get_updateRotationDelegateField = IL2CPP.ResolveICall<NavMeshAgent.get_updateRotationDelegate>("UnityEngine.AI.NavMeshAgent::get_updateRotation");

		// Token: 0x040000DE RID: 222
		private static readonly NavMeshAgent.set_updateRotationDelegate set_updateRotationDelegateField = IL2CPP.ResolveICall<NavMeshAgent.set_updateRotationDelegate>("UnityEngine.AI.NavMeshAgent::set_updateRotation");

		// Token: 0x040000DF RID: 223
		private static readonly NavMeshAgent.get_updateUpAxisDelegate get_updateUpAxisDelegateField = IL2CPP.ResolveICall<NavMeshAgent.get_updateUpAxisDelegate>("UnityEngine.AI.NavMeshAgent::get_updateUpAxis");

		// Token: 0x040000E0 RID: 224
		private static readonly NavMeshAgent.set_updateUpAxisDelegate set_updateUpAxisDelegateField = IL2CPP.ResolveICall<NavMeshAgent.set_updateUpAxisDelegate>("UnityEngine.AI.NavMeshAgent::set_updateUpAxis");

		// Token: 0x040000E1 RID: 225
		private static readonly NavMeshAgent.get_radiusDelegate get_radiusDelegateField = IL2CPP.ResolveICall<NavMeshAgent.get_radiusDelegate>("UnityEngine.AI.NavMeshAgent::get_radius");

		// Token: 0x040000E2 RID: 226
		private static readonly NavMeshAgent.set_radiusDelegate set_radiusDelegateField = IL2CPP.ResolveICall<NavMeshAgent.set_radiusDelegate>("UnityEngine.AI.NavMeshAgent::set_radius");

		// Token: 0x040000E3 RID: 227
		private static readonly NavMeshAgent.get_heightDelegate get_heightDelegateField = IL2CPP.ResolveICall<NavMeshAgent.get_heightDelegate>("UnityEngine.AI.NavMeshAgent::get_height");

		// Token: 0x040000E4 RID: 228
		private static readonly NavMeshAgent.set_heightDelegate set_heightDelegateField = IL2CPP.ResolveICall<NavMeshAgent.set_heightDelegate>("UnityEngine.AI.NavMeshAgent::set_height");

		// Token: 0x040000E5 RID: 229
		private static readonly NavMeshAgent.get_obstacleAvoidanceTypeDelegate get_obstacleAvoidanceTypeDelegateField = IL2CPP.ResolveICall<NavMeshAgent.get_obstacleAvoidanceTypeDelegate>("UnityEngine.AI.NavMeshAgent::get_obstacleAvoidanceType");

		// Token: 0x040000E6 RID: 230
		private static readonly NavMeshAgent.set_obstacleAvoidanceTypeDelegate set_obstacleAvoidanceTypeDelegateField = IL2CPP.ResolveICall<NavMeshAgent.set_obstacleAvoidanceTypeDelegate>("UnityEngine.AI.NavMeshAgent::set_obstacleAvoidanceType");

		// Token: 0x040000E7 RID: 231
		private static readonly NavMeshAgent.get_avoidancePriorityDelegate get_avoidancePriorityDelegateField = IL2CPP.ResolveICall<NavMeshAgent.get_avoidancePriorityDelegate>("UnityEngine.AI.NavMeshAgent::get_avoidancePriority");

		// Token: 0x040000E8 RID: 232
		private static readonly NavMeshAgent.set_avoidancePriorityDelegate set_avoidancePriorityDelegateField = IL2CPP.ResolveICall<NavMeshAgent.set_avoidancePriorityDelegate>("UnityEngine.AI.NavMeshAgent::set_avoidancePriority");

		// Token: 0x040000E9 RID: 233
		private static readonly NavMeshAgent.get_isOnNavMeshDelegate get_isOnNavMeshDelegateField = IL2CPP.ResolveICall<NavMeshAgent.get_isOnNavMeshDelegate>("UnityEngine.AI.NavMeshAgent::get_isOnNavMesh");

		// Token: 0x040000EA RID: 234
		private static readonly NavMeshAgent.SetDestination_InjectedDelegate SetDestination_InjectedDelegateField = IL2CPP.ResolveICall<NavMeshAgent.SetDestination_InjectedDelegate>("UnityEngine.AI.NavMeshAgent::SetDestination_Injected");

		// Token: 0x040000EB RID: 235
		private static readonly NavMeshAgent.get_destination_InjectedDelegate get_destination_InjectedDelegateField = IL2CPP.ResolveICall<NavMeshAgent.get_destination_InjectedDelegate>("UnityEngine.AI.NavMeshAgent::get_destination_Injected");

		// Token: 0x040000EC RID: 236
		private static readonly NavMeshAgent.set_destination_InjectedDelegate set_destination_InjectedDelegateField = IL2CPP.ResolveICall<NavMeshAgent.set_destination_InjectedDelegate>("UnityEngine.AI.NavMeshAgent::set_destination_Injected");

		// Token: 0x040000ED RID: 237
		private static readonly NavMeshAgent.get_velocity_InjectedDelegate get_velocity_InjectedDelegateField = IL2CPP.ResolveICall<NavMeshAgent.get_velocity_InjectedDelegate>("UnityEngine.AI.NavMeshAgent::get_velocity_Injected");

		// Token: 0x040000EE RID: 238
		private static readonly NavMeshAgent.set_velocity_InjectedDelegate set_velocity_InjectedDelegateField = IL2CPP.ResolveICall<NavMeshAgent.set_velocity_InjectedDelegate>("UnityEngine.AI.NavMeshAgent::set_velocity_Injected");

		// Token: 0x040000EF RID: 239
		private static readonly NavMeshAgent.get_nextPosition_InjectedDelegate get_nextPosition_InjectedDelegateField = IL2CPP.ResolveICall<NavMeshAgent.get_nextPosition_InjectedDelegate>("UnityEngine.AI.NavMeshAgent::get_nextPosition_Injected");

		// Token: 0x040000F0 RID: 240
		private static readonly NavMeshAgent.set_nextPosition_InjectedDelegate set_nextPosition_InjectedDelegateField = IL2CPP.ResolveICall<NavMeshAgent.set_nextPosition_InjectedDelegate>("UnityEngine.AI.NavMeshAgent::set_nextPosition_Injected");

		// Token: 0x040000F1 RID: 241
		private static readonly NavMeshAgent.get_steeringTarget_InjectedDelegate get_steeringTarget_InjectedDelegateField = IL2CPP.ResolveICall<NavMeshAgent.get_steeringTarget_InjectedDelegate>("UnityEngine.AI.NavMeshAgent::get_steeringTarget_Injected");

		// Token: 0x040000F2 RID: 242
		private static readonly NavMeshAgent.get_desiredVelocity_InjectedDelegate get_desiredVelocity_InjectedDelegateField = IL2CPP.ResolveICall<NavMeshAgent.get_desiredVelocity_InjectedDelegate>("UnityEngine.AI.NavMeshAgent::get_desiredVelocity_Injected");

		// Token: 0x040000F3 RID: 243
		private static readonly NavMeshAgent.GetCurrentOffMeshLinkDataInternal_InjectedDelegate GetCurrentOffMeshLinkDataInternal_InjectedDelegateField = IL2CPP.ResolveICall<NavMeshAgent.GetCurrentOffMeshLinkDataInternal_InjectedDelegate>("UnityEngine.AI.NavMeshAgent::GetCurrentOffMeshLinkDataInternal_Injected");

		// Token: 0x040000F4 RID: 244
		private static readonly NavMeshAgent.GetNextOffMeshLinkDataInternal_InjectedDelegate GetNextOffMeshLinkDataInternal_InjectedDelegateField = IL2CPP.ResolveICall<NavMeshAgent.GetNextOffMeshLinkDataInternal_InjectedDelegate>("UnityEngine.AI.NavMeshAgent::GetNextOffMeshLinkDataInternal_Injected");

		// Token: 0x040000F5 RID: 245
		private static readonly NavMeshAgent.get_pathEndPosition_InjectedDelegate get_pathEndPosition_InjectedDelegateField = IL2CPP.ResolveICall<NavMeshAgent.get_pathEndPosition_InjectedDelegate>("UnityEngine.AI.NavMeshAgent::get_pathEndPosition_Injected");

		// Token: 0x040000F6 RID: 246
		private static readonly NavMeshAgent.Warp_InjectedDelegate Warp_InjectedDelegateField = IL2CPP.ResolveICall<NavMeshAgent.Warp_InjectedDelegate>("UnityEngine.AI.NavMeshAgent::Warp_Injected");

		// Token: 0x040000F7 RID: 247
		private static readonly NavMeshAgent.Move_InjectedDelegate Move_InjectedDelegateField = IL2CPP.ResolveICall<NavMeshAgent.Move_InjectedDelegate>("UnityEngine.AI.NavMeshAgent::Move_Injected");

		// Token: 0x040000F8 RID: 248
		private static readonly NavMeshAgent.Raycast_InjectedDelegate Raycast_InjectedDelegateField = IL2CPP.ResolveICall<NavMeshAgent.Raycast_InjectedDelegate>("UnityEngine.AI.NavMeshAgent::Raycast_Injected");

		// Token: 0x040000F9 RID: 249
		private static readonly NavMeshAgent.CalculatePathInternal_InjectedDelegate CalculatePathInternal_InjectedDelegateField = IL2CPP.ResolveICall<NavMeshAgent.CalculatePathInternal_InjectedDelegate>("UnityEngine.AI.NavMeshAgent::CalculatePathInternal_Injected");

		// Token: 0x0200006E RID: 110
		// (Invoke) Token: 0x060001D7 RID: 471
		private delegate float get_stoppingDistanceDelegate(IntPtr @this);

		// Token: 0x0200006F RID: 111
		// (Invoke) Token: 0x060001D9 RID: 473
		private delegate void set_stoppingDistanceDelegate(IntPtr @this, float value);

		// Token: 0x02000070 RID: 112
		// (Invoke) Token: 0x060001DB RID: 475
		private delegate float get_remainingDistanceDelegate(IntPtr @this);

		// Token: 0x02000071 RID: 113
		// (Invoke) Token: 0x060001DD RID: 477
		private delegate float get_baseOffsetDelegate(IntPtr @this);

		// Token: 0x02000072 RID: 114
		// (Invoke) Token: 0x060001DF RID: 479
		private delegate void set_baseOffsetDelegate(IntPtr @this, float value);

		// Token: 0x02000073 RID: 115
		// (Invoke) Token: 0x060001E1 RID: 481
		private delegate bool get_isOnOffMeshLinkDelegate(IntPtr @this);

		// Token: 0x02000074 RID: 116
		// (Invoke) Token: 0x060001E3 RID: 483
		private delegate void ActivateCurrentOffMeshLinkDelegate(IntPtr @this, bool activated);

		// Token: 0x02000075 RID: 117
		// (Invoke) Token: 0x060001E5 RID: 485
		private delegate void CompleteOffMeshLinkDelegate(IntPtr @this);

		// Token: 0x02000076 RID: 118
		// (Invoke) Token: 0x060001E7 RID: 487
		private delegate bool get_autoTraverseOffMeshLinkDelegate(IntPtr @this);

		// Token: 0x02000077 RID: 119
		// (Invoke) Token: 0x060001E9 RID: 489
		private delegate void set_autoTraverseOffMeshLinkDelegate(IntPtr @this, bool value);

		// Token: 0x02000078 RID: 120
		// (Invoke) Token: 0x060001EB RID: 491
		private delegate bool get_autoBrakingDelegate(IntPtr @this);

		// Token: 0x02000079 RID: 121
		// (Invoke) Token: 0x060001ED RID: 493
		private delegate void set_autoBrakingDelegate(IntPtr @this, bool value);

		// Token: 0x0200007A RID: 122
		// (Invoke) Token: 0x060001EF RID: 495
		private delegate bool get_autoRepathDelegate(IntPtr @this);

		// Token: 0x0200007B RID: 123
		// (Invoke) Token: 0x060001F1 RID: 497
		private delegate void set_autoRepathDelegate(IntPtr @this, bool value);

		// Token: 0x0200007C RID: 124
		// (Invoke) Token: 0x060001F3 RID: 499
		private delegate bool get_hasPathDelegate(IntPtr @this);

		// Token: 0x0200007D RID: 125
		// (Invoke) Token: 0x060001F5 RID: 501
		private delegate bool get_pathPendingDelegate(IntPtr @this);

		// Token: 0x0200007E RID: 126
		// (Invoke) Token: 0x060001F7 RID: 503
		private delegate bool get_isPathStaleDelegate(IntPtr @this);

		// Token: 0x0200007F RID: 127
		// (Invoke) Token: 0x060001F9 RID: 505
		private delegate NavMeshPathStatus get_pathStatusDelegate(IntPtr @this);

		// Token: 0x02000080 RID: 128
		// (Invoke) Token: 0x060001FB RID: 507
		private delegate void StopDelegate(IntPtr @this);

		// Token: 0x02000081 RID: 129
		// (Invoke) Token: 0x060001FD RID: 509
		private delegate void ResumeDelegate(IntPtr @this);

		// Token: 0x02000082 RID: 130
		// (Invoke) Token: 0x060001FF RID: 511
		private delegate bool get_isStoppedDelegate(IntPtr @this);

		// Token: 0x02000083 RID: 131
		// (Invoke) Token: 0x06000201 RID: 513
		private delegate void set_isStoppedDelegate(IntPtr @this, bool value);

		// Token: 0x02000084 RID: 132
		// (Invoke) Token: 0x06000203 RID: 515
		private delegate void ResetPathDelegate(IntPtr @this);

		// Token: 0x02000085 RID: 133
		// (Invoke) Token: 0x06000205 RID: 517
		private delegate bool SetPathDelegate(IntPtr @this, IntPtr path);

		// Token: 0x02000086 RID: 134
		// (Invoke) Token: 0x06000207 RID: 519
		private delegate void CopyPathToDelegate(IntPtr @this, IntPtr path);

		// Token: 0x02000087 RID: 135
		// (Invoke) Token: 0x06000209 RID: 521
		private delegate bool FindClosestEdgeDelegate(IntPtr @this, [Out] IntPtr hit);

		// Token: 0x02000088 RID: 136
		// (Invoke) Token: 0x0600020B RID: 523
		private delegate bool SamplePathPositionDelegate(IntPtr @this, int areaMask, float maxDistance, [Out] IntPtr hit);

		// Token: 0x02000089 RID: 137
		// (Invoke) Token: 0x0600020D RID: 525
		private delegate void SetLayerCostDelegate(IntPtr @this, int layer, float cost);

		// Token: 0x0200008A RID: 138
		// (Invoke) Token: 0x0600020F RID: 527
		private delegate float GetLayerCostDelegate(IntPtr @this, int layer);

		// Token: 0x0200008B RID: 139
		// (Invoke) Token: 0x06000211 RID: 529
		private delegate void SetAreaCostDelegate(IntPtr @this, int areaIndex, float areaCost);

		// Token: 0x0200008C RID: 140
		// (Invoke) Token: 0x06000213 RID: 531
		private delegate float GetAreaCostDelegate(IntPtr @this, int areaIndex);

		// Token: 0x0200008D RID: 141
		// (Invoke) Token: 0x06000215 RID: 533
		private delegate int get_agentTypeIDDelegate(IntPtr @this);

		// Token: 0x0200008E RID: 142
		// (Invoke) Token: 0x06000217 RID: 535
		private delegate void set_agentTypeIDDelegate(IntPtr @this, int value);

		// Token: 0x0200008F RID: 143
		// (Invoke) Token: 0x06000219 RID: 537
		private delegate IntPtr GetOwnerInternalDelegate(IntPtr @this);

		// Token: 0x02000090 RID: 144
		// (Invoke) Token: 0x0600021B RID: 539
		private delegate int get_areaMaskDelegate(IntPtr @this);

		// Token: 0x02000091 RID: 145
		// (Invoke) Token: 0x0600021D RID: 541
		private delegate void set_areaMaskDelegate(IntPtr @this, int value);

		// Token: 0x02000092 RID: 146
		// (Invoke) Token: 0x0600021F RID: 543
		private delegate float get_speedDelegate(IntPtr @this);

		// Token: 0x02000093 RID: 147
		// (Invoke) Token: 0x06000221 RID: 545
		private delegate void set_speedDelegate(IntPtr @this, float value);

		// Token: 0x02000094 RID: 148
		// (Invoke) Token: 0x06000223 RID: 547
		private delegate float get_angularSpeedDelegate(IntPtr @this);

		// Token: 0x02000095 RID: 149
		// (Invoke) Token: 0x06000225 RID: 549
		private delegate void set_angularSpeedDelegate(IntPtr @this, float value);

		// Token: 0x02000096 RID: 150
		// (Invoke) Token: 0x06000227 RID: 551
		private delegate float get_accelerationDelegate(IntPtr @this);

		// Token: 0x02000097 RID: 151
		// (Invoke) Token: 0x06000229 RID: 553
		private delegate void set_accelerationDelegate(IntPtr @this, float value);

		// Token: 0x02000098 RID: 152
		// (Invoke) Token: 0x0600022B RID: 555
		private delegate bool get_updatePositionDelegate(IntPtr @this);

		// Token: 0x02000099 RID: 153
		// (Invoke) Token: 0x0600022D RID: 557
		private delegate void set_updatePositionDelegate(IntPtr @this, bool value);

		// Token: 0x0200009A RID: 154
		// (Invoke) Token: 0x0600022F RID: 559
		private delegate bool get_updateRotationDelegate(IntPtr @this);

		// Token: 0x0200009B RID: 155
		// (Invoke) Token: 0x06000231 RID: 561
		private delegate void set_updateRotationDelegate(IntPtr @this, bool value);

		// Token: 0x0200009C RID: 156
		// (Invoke) Token: 0x06000233 RID: 563
		private delegate bool get_updateUpAxisDelegate(IntPtr @this);

		// Token: 0x0200009D RID: 157
		// (Invoke) Token: 0x06000235 RID: 565
		private delegate void set_updateUpAxisDelegate(IntPtr @this, bool value);

		// Token: 0x0200009E RID: 158
		// (Invoke) Token: 0x06000237 RID: 567
		private delegate float get_radiusDelegate(IntPtr @this);

		// Token: 0x0200009F RID: 159
		// (Invoke) Token: 0x06000239 RID: 569
		private delegate void set_radiusDelegate(IntPtr @this, float value);

		// Token: 0x020000A0 RID: 160
		// (Invoke) Token: 0x0600023B RID: 571
		private delegate float get_heightDelegate(IntPtr @this);

		// Token: 0x020000A1 RID: 161
		// (Invoke) Token: 0x0600023D RID: 573
		private delegate void set_heightDelegate(IntPtr @this, float value);

		// Token: 0x020000A2 RID: 162
		// (Invoke) Token: 0x0600023F RID: 575
		private delegate ObstacleAvoidanceType get_obstacleAvoidanceTypeDelegate(IntPtr @this);

		// Token: 0x020000A3 RID: 163
		// (Invoke) Token: 0x06000241 RID: 577
		private delegate void set_obstacleAvoidanceTypeDelegate(IntPtr @this, ObstacleAvoidanceType value);

		// Token: 0x020000A4 RID: 164
		// (Invoke) Token: 0x06000243 RID: 579
		private delegate int get_avoidancePriorityDelegate(IntPtr @this);

		// Token: 0x020000A5 RID: 165
		// (Invoke) Token: 0x06000245 RID: 581
		private delegate void set_avoidancePriorityDelegate(IntPtr @this, int value);

		// Token: 0x020000A6 RID: 166
		// (Invoke) Token: 0x06000247 RID: 583
		private delegate bool get_isOnNavMeshDelegate(IntPtr @this);

		// Token: 0x020000A7 RID: 167
		// (Invoke) Token: 0x06000249 RID: 585
		private delegate bool SetDestination_InjectedDelegate(IntPtr @this, IntPtr target);

		// Token: 0x020000A8 RID: 168
		// (Invoke) Token: 0x0600024B RID: 587
		private delegate void get_destination_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020000A9 RID: 169
		// (Invoke) Token: 0x0600024D RID: 589
		private delegate void set_destination_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020000AA RID: 170
		// (Invoke) Token: 0x0600024F RID: 591
		private delegate void get_velocity_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020000AB RID: 171
		// (Invoke) Token: 0x06000251 RID: 593
		private delegate void set_velocity_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020000AC RID: 172
		// (Invoke) Token: 0x06000253 RID: 595
		private delegate void get_nextPosition_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020000AD RID: 173
		// (Invoke) Token: 0x06000255 RID: 597
		private delegate void set_nextPosition_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020000AE RID: 174
		// (Invoke) Token: 0x06000257 RID: 599
		private delegate void get_steeringTarget_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020000AF RID: 175
		// (Invoke) Token: 0x06000259 RID: 601
		private delegate void get_desiredVelocity_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020000B0 RID: 176
		// (Invoke) Token: 0x0600025B RID: 603
		private delegate void GetCurrentOffMeshLinkDataInternal_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020000B1 RID: 177
		// (Invoke) Token: 0x0600025D RID: 605
		private delegate void GetNextOffMeshLinkDataInternal_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020000B2 RID: 178
		// (Invoke) Token: 0x0600025F RID: 607
		private delegate void get_pathEndPosition_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020000B3 RID: 179
		// (Invoke) Token: 0x06000261 RID: 609
		private delegate bool Warp_InjectedDelegate(IntPtr @this, IntPtr newPosition);

		// Token: 0x020000B4 RID: 180
		// (Invoke) Token: 0x06000263 RID: 611
		private delegate void Move_InjectedDelegate(IntPtr @this, IntPtr offset);

		// Token: 0x020000B5 RID: 181
		// (Invoke) Token: 0x06000265 RID: 613
		private delegate bool Raycast_InjectedDelegate(IntPtr @this, IntPtr targetPosition, [Out] IntPtr hit);

		// Token: 0x020000B6 RID: 182
		// (Invoke) Token: 0x06000267 RID: 615
		private delegate bool CalculatePathInternal_InjectedDelegate(IntPtr @this, IntPtr targetPosition, IntPtr path);
	}
}
