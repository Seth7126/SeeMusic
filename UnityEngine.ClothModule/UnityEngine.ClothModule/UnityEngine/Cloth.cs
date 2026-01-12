using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine
{
	// Token: 0x02000005 RID: 5
	public sealed class Cloth : Component
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public Il2CppStructArray<Vector3> vertices
		{
			get
			{
				IntPtr intPtr = Cloth.get_verticesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr2) : null;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000003 RID: 3 RVA: 0x000023B0 File Offset: 0x000005B0
		public Il2CppStructArray<Vector3> normals
		{
			get
			{
				IntPtr intPtr = Cloth.get_normalsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr2) : null;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000004 RID: 4 RVA: 0x000023E8 File Offset: 0x000005E8
		// (set) Token: 0x06000005 RID: 5 RVA: 0x0000241D File Offset: 0x0000061D
		public Il2CppStructArray<ClothSkinningCoefficient> coefficients
		{
			get
			{
				IntPtr intPtr = Cloth.get_coefficientsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<ClothSkinningCoefficient>>(intPtr2) : null;
			}
			set
			{
				Cloth.set_coefficientsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000006 RID: 6 RVA: 0x00002438 File Offset: 0x00000638
		// (set) Token: 0x06000007 RID: 7 RVA: 0x0000246D File Offset: 0x0000066D
		public Il2CppReferenceArray<CapsuleCollider> capsuleColliders
		{
			get
			{
				IntPtr intPtr = Cloth.get_capsuleCollidersDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CapsuleCollider>>(intPtr2) : null;
			}
			set
			{
				Cloth.set_capsuleCollidersDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000008 RID: 8 RVA: 0x00002488 File Offset: 0x00000688
		// (set) Token: 0x06000009 RID: 9 RVA: 0x0000249A File Offset: 0x0000069A
		public float sleepThreshold
		{
			get
			{
				return Cloth.get_sleepThresholdDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Cloth.set_sleepThresholdDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000A RID: 10 RVA: 0x000024B0 File Offset: 0x000006B0
		// (set) Token: 0x0600000B RID: 11 RVA: 0x000024C2 File Offset: 0x000006C2
		public float bendingStiffness
		{
			get
			{
				return Cloth.get_bendingStiffnessDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Cloth.set_bendingStiffnessDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600000C RID: 12 RVA: 0x000024D8 File Offset: 0x000006D8
		// (set) Token: 0x0600000D RID: 13 RVA: 0x000024EA File Offset: 0x000006EA
		public float stretchingStiffness
		{
			get
			{
				return Cloth.get_stretchingStiffnessDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Cloth.set_stretchingStiffnessDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600000E RID: 14 RVA: 0x00002500 File Offset: 0x00000700
		// (set) Token: 0x0600000F RID: 15 RVA: 0x00002512 File Offset: 0x00000712
		public float damping
		{
			get
			{
				return Cloth.get_dampingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Cloth.set_dampingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000010 RID: 16 RVA: 0x00002528 File Offset: 0x00000728
		// (set) Token: 0x06000011 RID: 17 RVA: 0x0000253E File Offset: 0x0000073E
		public Vector3 externalAcceleration
		{
			get
			{
				Vector3 vector;
				this.get_externalAcceleration_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_externalAcceleration_Injected(ref value);
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000012 RID: 18 RVA: 0x00002548 File Offset: 0x00000748
		// (set) Token: 0x06000013 RID: 19 RVA: 0x0000255E File Offset: 0x0000075E
		public Vector3 randomAcceleration
		{
			get
			{
				Vector3 vector;
				this.get_randomAcceleration_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_randomAcceleration_Injected(ref value);
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000014 RID: 20 RVA: 0x00002568 File Offset: 0x00000768
		// (set) Token: 0x06000015 RID: 21 RVA: 0x0000257A File Offset: 0x0000077A
		public bool useGravity
		{
			get
			{
				return Cloth.get_useGravityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Cloth.set_useGravityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000016 RID: 22 RVA: 0x00002590 File Offset: 0x00000790
		// (set) Token: 0x06000017 RID: 23 RVA: 0x000025A2 File Offset: 0x000007A2
		public bool enabled
		{
			get
			{
				return Cloth.get_enabledDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Cloth.set_enabledDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000018 RID: 24 RVA: 0x000025B8 File Offset: 0x000007B8
		// (set) Token: 0x06000019 RID: 25 RVA: 0x000025CA File Offset: 0x000007CA
		public float friction
		{
			get
			{
				return Cloth.get_frictionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Cloth.set_frictionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600001A RID: 26 RVA: 0x000025E0 File Offset: 0x000007E0
		// (set) Token: 0x0600001B RID: 27 RVA: 0x000025F2 File Offset: 0x000007F2
		public float collisionMassScale
		{
			get
			{
				return Cloth.get_collisionMassScaleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Cloth.set_collisionMassScaleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002608 File Offset: 0x00000808
		// (set) Token: 0x0600001D RID: 29 RVA: 0x0000261A File Offset: 0x0000081A
		public bool enableContinuousCollision
		{
			get
			{
				return Cloth.get_enableContinuousCollisionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Cloth.set_enableContinuousCollisionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600001E RID: 30 RVA: 0x00002630 File Offset: 0x00000830
		// (set) Token: 0x0600001F RID: 31 RVA: 0x00002642 File Offset: 0x00000842
		public float useVirtualParticles
		{
			get
			{
				return Cloth.get_useVirtualParticlesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Cloth.set_useVirtualParticlesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00002658 File Offset: 0x00000858
		// (set) Token: 0x06000021 RID: 33 RVA: 0x0000266A File Offset: 0x0000086A
		public float worldVelocityScale
		{
			get
			{
				return Cloth.get_worldVelocityScaleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Cloth.set_worldVelocityScaleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00002680 File Offset: 0x00000880
		// (set) Token: 0x06000023 RID: 35 RVA: 0x00002692 File Offset: 0x00000892
		public float worldAccelerationScale
		{
			get
			{
				return Cloth.get_worldAccelerationScaleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Cloth.set_worldAccelerationScaleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000024 RID: 36 RVA: 0x000026A8 File Offset: 0x000008A8
		// (set) Token: 0x06000025 RID: 37 RVA: 0x000026BA File Offset: 0x000008BA
		public float clothSolverFrequency
		{
			get
			{
				return Cloth.get_clothSolverFrequencyDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Cloth.set_clothSolverFrequencyDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000026 RID: 38 RVA: 0x000026D0 File Offset: 0x000008D0
		// (set) Token: 0x06000027 RID: 39 RVA: 0x000026EF File Offset: 0x000008EF
		public bool solverFrequency
		{
			get
			{
				return this.clothSolverFrequency > 0f;
			}
			set
			{
				this.clothSolverFrequency = (value ? 120f : 0f);
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000028 RID: 40 RVA: 0x00002708 File Offset: 0x00000908
		// (set) Token: 0x06000029 RID: 41 RVA: 0x0000271A File Offset: 0x0000091A
		public bool useTethers
		{
			get
			{
				return Cloth.get_useTethersDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Cloth.set_useTethersDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600002A RID: 42 RVA: 0x00002730 File Offset: 0x00000930
		// (set) Token: 0x0600002B RID: 43 RVA: 0x00002742 File Offset: 0x00000942
		public float stiffnessFrequency
		{
			get
			{
				return Cloth.get_stiffnessFrequencyDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Cloth.set_stiffnessFrequencyDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600002C RID: 44 RVA: 0x00002758 File Offset: 0x00000958
		// (set) Token: 0x0600002D RID: 45 RVA: 0x0000276A File Offset: 0x0000096A
		public float selfCollisionDistance
		{
			get
			{
				return Cloth.get_selfCollisionDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Cloth.set_selfCollisionDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00002780 File Offset: 0x00000980
		// (set) Token: 0x0600002F RID: 47 RVA: 0x00002792 File Offset: 0x00000992
		public float selfCollisionStiffness
		{
			get
			{
				return Cloth.get_selfCollisionStiffnessDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Cloth.set_selfCollisionStiffnessDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000027A8 File Offset: 0x000009A8
		public void ClearTransformMotion()
		{
			Cloth.ClearTransformMotionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000027BA File Offset: 0x000009BA
		public void GetSelfAndInterCollisionIndices(List<uint> indices)
		{
			Cloth.GetSelfAndInterCollisionIndicesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(indices));
		}

		// Token: 0x06000032 RID: 50 RVA: 0x000027D5 File Offset: 0x000009D5
		public void SetSelfAndInterCollisionIndices(List<uint> indices)
		{
			Cloth.SetSelfAndInterCollisionIndicesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(indices));
		}

		// Token: 0x06000033 RID: 51 RVA: 0x000027F0 File Offset: 0x000009F0
		public void GetVirtualParticleIndices(List<uint> indicesOutList)
		{
			Cloth.GetVirtualParticleIndicesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(indicesOutList));
		}

		// Token: 0x06000034 RID: 52 RVA: 0x0000280B File Offset: 0x00000A0B
		public void SetVirtualParticleIndices(List<uint> indicesIn)
		{
			Cloth.SetVirtualParticleIndicesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(indicesIn));
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002826 File Offset: 0x00000A26
		public void GetVirtualParticleWeights(List<Vector3> weightsOutList)
		{
			Cloth.GetVirtualParticleWeightsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(weightsOutList));
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002841 File Offset: 0x00000A41
		public void SetVirtualParticleWeights(List<Vector3> weights)
		{
			Cloth.SetVirtualParticleWeightsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(weights));
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000037 RID: 55 RVA: 0x0000285C File Offset: 0x00000A5C
		// (set) Token: 0x06000038 RID: 56 RVA: 0x0000285C File Offset: 0x00000A5C
		public float useContinuousCollision
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000039 RID: 57 RVA: 0x0000285C File Offset: 0x00000A5C
		public bool selfCollision
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002869 File Offset: 0x00000A69
		public void SetEnabledFading(bool enabled, float interpolationTime)
		{
			Cloth.SetEnabledFadingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), enabled, interpolationTime);
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00002883 File Offset: 0x00000A83
		public void SetEnabledFading(bool enabled)
		{
			this.SetEnabledFading(enabled, 0.5f);
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00002894 File Offset: 0x00000A94
		public RaycastHit Raycast(Ray ray, float maxDistance, ref bool hasHit)
		{
			RaycastHit raycastHit;
			this.Raycast_Injected(ref ray, maxDistance, ref hasHit, out raycastHit);
			return raycastHit;
		}

		// Token: 0x0600003D RID: 61 RVA: 0x000028AE File Offset: 0x00000AAE
		public void get_externalAcceleration_Injected(out Vector3 ret)
		{
			Cloth.get_externalAcceleration_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x0600003E RID: 62 RVA: 0x000028C4 File Offset: 0x00000AC4
		public void set_externalAcceleration_Injected(ref Vector3 value)
		{
			Cloth.set_externalAcceleration_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x0600003F RID: 63 RVA: 0x000028DA File Offset: 0x00000ADA
		public void get_randomAcceleration_Injected(out Vector3 ret)
		{
			Cloth.get_randomAcceleration_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x000028F0 File Offset: 0x00000AF0
		public void set_randomAcceleration_Injected(ref Vector3 value)
		{
			Cloth.set_randomAcceleration_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00002906 File Offset: 0x00000B06
		public void Raycast_Injected(ref Ray ray, float maxDistance, ref bool hasHit, out RaycastHit ret)
		{
			Cloth.Raycast_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref ray, maxDistance, ref hasHit, out ret);
		}

		// Token: 0x04000003 RID: 3
		private static readonly Cloth.get_verticesDelegate get_verticesDelegateField = IL2CPP.ResolveICall<Cloth.get_verticesDelegate>("UnityEngine.Cloth::get_vertices");

		// Token: 0x04000004 RID: 4
		private static readonly Cloth.get_normalsDelegate get_normalsDelegateField = IL2CPP.ResolveICall<Cloth.get_normalsDelegate>("UnityEngine.Cloth::get_normals");

		// Token: 0x04000005 RID: 5
		private static readonly Cloth.get_coefficientsDelegate get_coefficientsDelegateField = IL2CPP.ResolveICall<Cloth.get_coefficientsDelegate>("UnityEngine.Cloth::get_coefficients");

		// Token: 0x04000006 RID: 6
		private static readonly Cloth.set_coefficientsDelegate set_coefficientsDelegateField = IL2CPP.ResolveICall<Cloth.set_coefficientsDelegate>("UnityEngine.Cloth::set_coefficients");

		// Token: 0x04000007 RID: 7
		private static readonly Cloth.get_capsuleCollidersDelegate get_capsuleCollidersDelegateField = IL2CPP.ResolveICall<Cloth.get_capsuleCollidersDelegate>("UnityEngine.Cloth::get_capsuleColliders");

		// Token: 0x04000008 RID: 8
		private static readonly Cloth.set_capsuleCollidersDelegate set_capsuleCollidersDelegateField = IL2CPP.ResolveICall<Cloth.set_capsuleCollidersDelegate>("UnityEngine.Cloth::set_capsuleColliders");

		// Token: 0x04000009 RID: 9
		private static readonly Cloth.get_sleepThresholdDelegate get_sleepThresholdDelegateField = IL2CPP.ResolveICall<Cloth.get_sleepThresholdDelegate>("UnityEngine.Cloth::get_sleepThreshold");

		// Token: 0x0400000A RID: 10
		private static readonly Cloth.set_sleepThresholdDelegate set_sleepThresholdDelegateField = IL2CPP.ResolveICall<Cloth.set_sleepThresholdDelegate>("UnityEngine.Cloth::set_sleepThreshold");

		// Token: 0x0400000B RID: 11
		private static readonly Cloth.get_bendingStiffnessDelegate get_bendingStiffnessDelegateField = IL2CPP.ResolveICall<Cloth.get_bendingStiffnessDelegate>("UnityEngine.Cloth::get_bendingStiffness");

		// Token: 0x0400000C RID: 12
		private static readonly Cloth.set_bendingStiffnessDelegate set_bendingStiffnessDelegateField = IL2CPP.ResolveICall<Cloth.set_bendingStiffnessDelegate>("UnityEngine.Cloth::set_bendingStiffness");

		// Token: 0x0400000D RID: 13
		private static readonly Cloth.get_stretchingStiffnessDelegate get_stretchingStiffnessDelegateField = IL2CPP.ResolveICall<Cloth.get_stretchingStiffnessDelegate>("UnityEngine.Cloth::get_stretchingStiffness");

		// Token: 0x0400000E RID: 14
		private static readonly Cloth.set_stretchingStiffnessDelegate set_stretchingStiffnessDelegateField = IL2CPP.ResolveICall<Cloth.set_stretchingStiffnessDelegate>("UnityEngine.Cloth::set_stretchingStiffness");

		// Token: 0x0400000F RID: 15
		private static readonly Cloth.get_dampingDelegate get_dampingDelegateField = IL2CPP.ResolveICall<Cloth.get_dampingDelegate>("UnityEngine.Cloth::get_damping");

		// Token: 0x04000010 RID: 16
		private static readonly Cloth.set_dampingDelegate set_dampingDelegateField = IL2CPP.ResolveICall<Cloth.set_dampingDelegate>("UnityEngine.Cloth::set_damping");

		// Token: 0x04000011 RID: 17
		private static readonly Cloth.get_useGravityDelegate get_useGravityDelegateField = IL2CPP.ResolveICall<Cloth.get_useGravityDelegate>("UnityEngine.Cloth::get_useGravity");

		// Token: 0x04000012 RID: 18
		private static readonly Cloth.set_useGravityDelegate set_useGravityDelegateField = IL2CPP.ResolveICall<Cloth.set_useGravityDelegate>("UnityEngine.Cloth::set_useGravity");

		// Token: 0x04000013 RID: 19
		private static readonly Cloth.get_enabledDelegate get_enabledDelegateField = IL2CPP.ResolveICall<Cloth.get_enabledDelegate>("UnityEngine.Cloth::get_enabled");

		// Token: 0x04000014 RID: 20
		private static readonly Cloth.set_enabledDelegate set_enabledDelegateField = IL2CPP.ResolveICall<Cloth.set_enabledDelegate>("UnityEngine.Cloth::set_enabled");

		// Token: 0x04000015 RID: 21
		private static readonly Cloth.get_frictionDelegate get_frictionDelegateField = IL2CPP.ResolveICall<Cloth.get_frictionDelegate>("UnityEngine.Cloth::get_friction");

		// Token: 0x04000016 RID: 22
		private static readonly Cloth.set_frictionDelegate set_frictionDelegateField = IL2CPP.ResolveICall<Cloth.set_frictionDelegate>("UnityEngine.Cloth::set_friction");

		// Token: 0x04000017 RID: 23
		private static readonly Cloth.get_collisionMassScaleDelegate get_collisionMassScaleDelegateField = IL2CPP.ResolveICall<Cloth.get_collisionMassScaleDelegate>("UnityEngine.Cloth::get_collisionMassScale");

		// Token: 0x04000018 RID: 24
		private static readonly Cloth.set_collisionMassScaleDelegate set_collisionMassScaleDelegateField = IL2CPP.ResolveICall<Cloth.set_collisionMassScaleDelegate>("UnityEngine.Cloth::set_collisionMassScale");

		// Token: 0x04000019 RID: 25
		private static readonly Cloth.get_enableContinuousCollisionDelegate get_enableContinuousCollisionDelegateField = IL2CPP.ResolveICall<Cloth.get_enableContinuousCollisionDelegate>("UnityEngine.Cloth::get_enableContinuousCollision");

		// Token: 0x0400001A RID: 26
		private static readonly Cloth.set_enableContinuousCollisionDelegate set_enableContinuousCollisionDelegateField = IL2CPP.ResolveICall<Cloth.set_enableContinuousCollisionDelegate>("UnityEngine.Cloth::set_enableContinuousCollision");

		// Token: 0x0400001B RID: 27
		private static readonly Cloth.get_useVirtualParticlesDelegate get_useVirtualParticlesDelegateField = IL2CPP.ResolveICall<Cloth.get_useVirtualParticlesDelegate>("UnityEngine.Cloth::get_useVirtualParticles");

		// Token: 0x0400001C RID: 28
		private static readonly Cloth.set_useVirtualParticlesDelegate set_useVirtualParticlesDelegateField = IL2CPP.ResolveICall<Cloth.set_useVirtualParticlesDelegate>("UnityEngine.Cloth::set_useVirtualParticles");

		// Token: 0x0400001D RID: 29
		private static readonly Cloth.get_worldVelocityScaleDelegate get_worldVelocityScaleDelegateField = IL2CPP.ResolveICall<Cloth.get_worldVelocityScaleDelegate>("UnityEngine.Cloth::get_worldVelocityScale");

		// Token: 0x0400001E RID: 30
		private static readonly Cloth.set_worldVelocityScaleDelegate set_worldVelocityScaleDelegateField = IL2CPP.ResolveICall<Cloth.set_worldVelocityScaleDelegate>("UnityEngine.Cloth::set_worldVelocityScale");

		// Token: 0x0400001F RID: 31
		private static readonly Cloth.get_worldAccelerationScaleDelegate get_worldAccelerationScaleDelegateField = IL2CPP.ResolveICall<Cloth.get_worldAccelerationScaleDelegate>("UnityEngine.Cloth::get_worldAccelerationScale");

		// Token: 0x04000020 RID: 32
		private static readonly Cloth.set_worldAccelerationScaleDelegate set_worldAccelerationScaleDelegateField = IL2CPP.ResolveICall<Cloth.set_worldAccelerationScaleDelegate>("UnityEngine.Cloth::set_worldAccelerationScale");

		// Token: 0x04000021 RID: 33
		private static readonly Cloth.get_clothSolverFrequencyDelegate get_clothSolverFrequencyDelegateField = IL2CPP.ResolveICall<Cloth.get_clothSolverFrequencyDelegate>("UnityEngine.Cloth::get_clothSolverFrequency");

		// Token: 0x04000022 RID: 34
		private static readonly Cloth.set_clothSolverFrequencyDelegate set_clothSolverFrequencyDelegateField = IL2CPP.ResolveICall<Cloth.set_clothSolverFrequencyDelegate>("UnityEngine.Cloth::set_clothSolverFrequency");

		// Token: 0x04000023 RID: 35
		private static readonly Cloth.get_useTethersDelegate get_useTethersDelegateField = IL2CPP.ResolveICall<Cloth.get_useTethersDelegate>("UnityEngine.Cloth::get_useTethers");

		// Token: 0x04000024 RID: 36
		private static readonly Cloth.set_useTethersDelegate set_useTethersDelegateField = IL2CPP.ResolveICall<Cloth.set_useTethersDelegate>("UnityEngine.Cloth::set_useTethers");

		// Token: 0x04000025 RID: 37
		private static readonly Cloth.get_stiffnessFrequencyDelegate get_stiffnessFrequencyDelegateField = IL2CPP.ResolveICall<Cloth.get_stiffnessFrequencyDelegate>("UnityEngine.Cloth::get_stiffnessFrequency");

		// Token: 0x04000026 RID: 38
		private static readonly Cloth.set_stiffnessFrequencyDelegate set_stiffnessFrequencyDelegateField = IL2CPP.ResolveICall<Cloth.set_stiffnessFrequencyDelegate>("UnityEngine.Cloth::set_stiffnessFrequency");

		// Token: 0x04000027 RID: 39
		private static readonly Cloth.get_selfCollisionDistanceDelegate get_selfCollisionDistanceDelegateField = IL2CPP.ResolveICall<Cloth.get_selfCollisionDistanceDelegate>("UnityEngine.Cloth::get_selfCollisionDistance");

		// Token: 0x04000028 RID: 40
		private static readonly Cloth.set_selfCollisionDistanceDelegate set_selfCollisionDistanceDelegateField = IL2CPP.ResolveICall<Cloth.set_selfCollisionDistanceDelegate>("UnityEngine.Cloth::set_selfCollisionDistance");

		// Token: 0x04000029 RID: 41
		private static readonly Cloth.get_selfCollisionStiffnessDelegate get_selfCollisionStiffnessDelegateField = IL2CPP.ResolveICall<Cloth.get_selfCollisionStiffnessDelegate>("UnityEngine.Cloth::get_selfCollisionStiffness");

		// Token: 0x0400002A RID: 42
		private static readonly Cloth.set_selfCollisionStiffnessDelegate set_selfCollisionStiffnessDelegateField = IL2CPP.ResolveICall<Cloth.set_selfCollisionStiffnessDelegate>("UnityEngine.Cloth::set_selfCollisionStiffness");

		// Token: 0x0400002B RID: 43
		private static readonly Cloth.ClearTransformMotionDelegate ClearTransformMotionDelegateField = IL2CPP.ResolveICall<Cloth.ClearTransformMotionDelegate>("UnityEngine.Cloth::ClearTransformMotion");

		// Token: 0x0400002C RID: 44
		private static readonly Cloth.GetSelfAndInterCollisionIndicesDelegate GetSelfAndInterCollisionIndicesDelegateField = IL2CPP.ResolveICall<Cloth.GetSelfAndInterCollisionIndicesDelegate>("UnityEngine.Cloth::GetSelfAndInterCollisionIndices");

		// Token: 0x0400002D RID: 45
		private static readonly Cloth.SetSelfAndInterCollisionIndicesDelegate SetSelfAndInterCollisionIndicesDelegateField = IL2CPP.ResolveICall<Cloth.SetSelfAndInterCollisionIndicesDelegate>("UnityEngine.Cloth::SetSelfAndInterCollisionIndices");

		// Token: 0x0400002E RID: 46
		private static readonly Cloth.GetVirtualParticleIndicesDelegate GetVirtualParticleIndicesDelegateField = IL2CPP.ResolveICall<Cloth.GetVirtualParticleIndicesDelegate>("UnityEngine.Cloth::GetVirtualParticleIndices");

		// Token: 0x0400002F RID: 47
		private static readonly Cloth.SetVirtualParticleIndicesDelegate SetVirtualParticleIndicesDelegateField = IL2CPP.ResolveICall<Cloth.SetVirtualParticleIndicesDelegate>("UnityEngine.Cloth::SetVirtualParticleIndices");

		// Token: 0x04000030 RID: 48
		private static readonly Cloth.GetVirtualParticleWeightsDelegate GetVirtualParticleWeightsDelegateField = IL2CPP.ResolveICall<Cloth.GetVirtualParticleWeightsDelegate>("UnityEngine.Cloth::GetVirtualParticleWeights");

		// Token: 0x04000031 RID: 49
		private static readonly Cloth.SetVirtualParticleWeightsDelegate SetVirtualParticleWeightsDelegateField = IL2CPP.ResolveICall<Cloth.SetVirtualParticleWeightsDelegate>("UnityEngine.Cloth::SetVirtualParticleWeights");

		// Token: 0x04000032 RID: 50
		private static readonly Cloth.SetEnabledFadingDelegate SetEnabledFadingDelegateField = IL2CPP.ResolveICall<Cloth.SetEnabledFadingDelegate>("UnityEngine.Cloth::SetEnabledFading");

		// Token: 0x04000033 RID: 51
		private static readonly Cloth.get_externalAcceleration_InjectedDelegate get_externalAcceleration_InjectedDelegateField = IL2CPP.ResolveICall<Cloth.get_externalAcceleration_InjectedDelegate>("UnityEngine.Cloth::get_externalAcceleration_Injected");

		// Token: 0x04000034 RID: 52
		private static readonly Cloth.set_externalAcceleration_InjectedDelegate set_externalAcceleration_InjectedDelegateField = IL2CPP.ResolveICall<Cloth.set_externalAcceleration_InjectedDelegate>("UnityEngine.Cloth::set_externalAcceleration_Injected");

		// Token: 0x04000035 RID: 53
		private static readonly Cloth.get_randomAcceleration_InjectedDelegate get_randomAcceleration_InjectedDelegateField = IL2CPP.ResolveICall<Cloth.get_randomAcceleration_InjectedDelegate>("UnityEngine.Cloth::get_randomAcceleration_Injected");

		// Token: 0x04000036 RID: 54
		private static readonly Cloth.set_randomAcceleration_InjectedDelegate set_randomAcceleration_InjectedDelegateField = IL2CPP.ResolveICall<Cloth.set_randomAcceleration_InjectedDelegate>("UnityEngine.Cloth::set_randomAcceleration_Injected");

		// Token: 0x04000037 RID: 55
		private static readonly Cloth.Raycast_InjectedDelegate Raycast_InjectedDelegateField = IL2CPP.ResolveICall<Cloth.Raycast_InjectedDelegate>("UnityEngine.Cloth::Raycast_Injected");

		// Token: 0x02000006 RID: 6
		// (Invoke) Token: 0x06000043 RID: 67
		private delegate IntPtr get_verticesDelegate(IntPtr @this);

		// Token: 0x02000007 RID: 7
		// (Invoke) Token: 0x06000045 RID: 69
		private delegate IntPtr get_normalsDelegate(IntPtr @this);

		// Token: 0x02000008 RID: 8
		// (Invoke) Token: 0x06000047 RID: 71
		private delegate IntPtr get_coefficientsDelegate(IntPtr @this);

		// Token: 0x02000009 RID: 9
		// (Invoke) Token: 0x06000049 RID: 73
		private delegate void set_coefficientsDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200000A RID: 10
		// (Invoke) Token: 0x0600004B RID: 75
		private delegate IntPtr get_capsuleCollidersDelegate(IntPtr @this);

		// Token: 0x0200000B RID: 11
		// (Invoke) Token: 0x0600004D RID: 77
		private delegate void set_capsuleCollidersDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200000C RID: 12
		// (Invoke) Token: 0x0600004F RID: 79
		private delegate float get_sleepThresholdDelegate(IntPtr @this);

		// Token: 0x0200000D RID: 13
		// (Invoke) Token: 0x06000051 RID: 81
		private delegate void set_sleepThresholdDelegate(IntPtr @this, float value);

		// Token: 0x0200000E RID: 14
		// (Invoke) Token: 0x06000053 RID: 83
		private delegate float get_bendingStiffnessDelegate(IntPtr @this);

		// Token: 0x0200000F RID: 15
		// (Invoke) Token: 0x06000055 RID: 85
		private delegate void set_bendingStiffnessDelegate(IntPtr @this, float value);

		// Token: 0x02000010 RID: 16
		// (Invoke) Token: 0x06000057 RID: 87
		private delegate float get_stretchingStiffnessDelegate(IntPtr @this);

		// Token: 0x02000011 RID: 17
		// (Invoke) Token: 0x06000059 RID: 89
		private delegate void set_stretchingStiffnessDelegate(IntPtr @this, float value);

		// Token: 0x02000012 RID: 18
		// (Invoke) Token: 0x0600005B RID: 91
		private delegate float get_dampingDelegate(IntPtr @this);

		// Token: 0x02000013 RID: 19
		// (Invoke) Token: 0x0600005D RID: 93
		private delegate void set_dampingDelegate(IntPtr @this, float value);

		// Token: 0x02000014 RID: 20
		// (Invoke) Token: 0x0600005F RID: 95
		private delegate bool get_useGravityDelegate(IntPtr @this);

		// Token: 0x02000015 RID: 21
		// (Invoke) Token: 0x06000061 RID: 97
		private delegate void set_useGravityDelegate(IntPtr @this, bool value);

		// Token: 0x02000016 RID: 22
		// (Invoke) Token: 0x06000063 RID: 99
		private delegate bool get_enabledDelegate(IntPtr @this);

		// Token: 0x02000017 RID: 23
		// (Invoke) Token: 0x06000065 RID: 101
		private delegate void set_enabledDelegate(IntPtr @this, bool value);

		// Token: 0x02000018 RID: 24
		// (Invoke) Token: 0x06000067 RID: 103
		private delegate float get_frictionDelegate(IntPtr @this);

		// Token: 0x02000019 RID: 25
		// (Invoke) Token: 0x06000069 RID: 105
		private delegate void set_frictionDelegate(IntPtr @this, float value);

		// Token: 0x0200001A RID: 26
		// (Invoke) Token: 0x0600006B RID: 107
		private delegate float get_collisionMassScaleDelegate(IntPtr @this);

		// Token: 0x0200001B RID: 27
		// (Invoke) Token: 0x0600006D RID: 109
		private delegate void set_collisionMassScaleDelegate(IntPtr @this, float value);

		// Token: 0x0200001C RID: 28
		// (Invoke) Token: 0x0600006F RID: 111
		private delegate bool get_enableContinuousCollisionDelegate(IntPtr @this);

		// Token: 0x0200001D RID: 29
		// (Invoke) Token: 0x06000071 RID: 113
		private delegate void set_enableContinuousCollisionDelegate(IntPtr @this, bool value);

		// Token: 0x0200001E RID: 30
		// (Invoke) Token: 0x06000073 RID: 115
		private delegate float get_useVirtualParticlesDelegate(IntPtr @this);

		// Token: 0x0200001F RID: 31
		// (Invoke) Token: 0x06000075 RID: 117
		private delegate void set_useVirtualParticlesDelegate(IntPtr @this, float value);

		// Token: 0x02000020 RID: 32
		// (Invoke) Token: 0x06000077 RID: 119
		private delegate float get_worldVelocityScaleDelegate(IntPtr @this);

		// Token: 0x02000021 RID: 33
		// (Invoke) Token: 0x06000079 RID: 121
		private delegate void set_worldVelocityScaleDelegate(IntPtr @this, float value);

		// Token: 0x02000022 RID: 34
		// (Invoke) Token: 0x0600007B RID: 123
		private delegate float get_worldAccelerationScaleDelegate(IntPtr @this);

		// Token: 0x02000023 RID: 35
		// (Invoke) Token: 0x0600007D RID: 125
		private delegate void set_worldAccelerationScaleDelegate(IntPtr @this, float value);

		// Token: 0x02000024 RID: 36
		// (Invoke) Token: 0x0600007F RID: 127
		private delegate float get_clothSolverFrequencyDelegate(IntPtr @this);

		// Token: 0x02000025 RID: 37
		// (Invoke) Token: 0x06000081 RID: 129
		private delegate void set_clothSolverFrequencyDelegate(IntPtr @this, float value);

		// Token: 0x02000026 RID: 38
		// (Invoke) Token: 0x06000083 RID: 131
		private delegate bool get_useTethersDelegate(IntPtr @this);

		// Token: 0x02000027 RID: 39
		// (Invoke) Token: 0x06000085 RID: 133
		private delegate void set_useTethersDelegate(IntPtr @this, bool value);

		// Token: 0x02000028 RID: 40
		// (Invoke) Token: 0x06000087 RID: 135
		private delegate float get_stiffnessFrequencyDelegate(IntPtr @this);

		// Token: 0x02000029 RID: 41
		// (Invoke) Token: 0x06000089 RID: 137
		private delegate void set_stiffnessFrequencyDelegate(IntPtr @this, float value);

		// Token: 0x0200002A RID: 42
		// (Invoke) Token: 0x0600008B RID: 139
		private delegate float get_selfCollisionDistanceDelegate(IntPtr @this);

		// Token: 0x0200002B RID: 43
		// (Invoke) Token: 0x0600008D RID: 141
		private delegate void set_selfCollisionDistanceDelegate(IntPtr @this, float value);

		// Token: 0x0200002C RID: 44
		// (Invoke) Token: 0x0600008F RID: 143
		private delegate float get_selfCollisionStiffnessDelegate(IntPtr @this);

		// Token: 0x0200002D RID: 45
		// (Invoke) Token: 0x06000091 RID: 145
		private delegate void set_selfCollisionStiffnessDelegate(IntPtr @this, float value);

		// Token: 0x0200002E RID: 46
		// (Invoke) Token: 0x06000093 RID: 147
		private delegate void ClearTransformMotionDelegate(IntPtr @this);

		// Token: 0x0200002F RID: 47
		// (Invoke) Token: 0x06000095 RID: 149
		private delegate void GetSelfAndInterCollisionIndicesDelegate(IntPtr @this, IntPtr indices);

		// Token: 0x02000030 RID: 48
		// (Invoke) Token: 0x06000097 RID: 151
		private delegate void SetSelfAndInterCollisionIndicesDelegate(IntPtr @this, IntPtr indices);

		// Token: 0x02000031 RID: 49
		// (Invoke) Token: 0x06000099 RID: 153
		private delegate void GetVirtualParticleIndicesDelegate(IntPtr @this, IntPtr indicesOutList);

		// Token: 0x02000032 RID: 50
		// (Invoke) Token: 0x0600009B RID: 155
		private delegate void SetVirtualParticleIndicesDelegate(IntPtr @this, IntPtr indicesIn);

		// Token: 0x02000033 RID: 51
		// (Invoke) Token: 0x0600009D RID: 157
		private delegate void GetVirtualParticleWeightsDelegate(IntPtr @this, IntPtr weightsOutList);

		// Token: 0x02000034 RID: 52
		// (Invoke) Token: 0x0600009F RID: 159
		private delegate void SetVirtualParticleWeightsDelegate(IntPtr @this, IntPtr weights);

		// Token: 0x02000035 RID: 53
		// (Invoke) Token: 0x060000A1 RID: 161
		private delegate void SetEnabledFadingDelegate(IntPtr @this, bool enabled, float interpolationTime);

		// Token: 0x02000036 RID: 54
		// (Invoke) Token: 0x060000A3 RID: 163
		private delegate void get_externalAcceleration_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000037 RID: 55
		// (Invoke) Token: 0x060000A5 RID: 165
		private delegate void set_externalAcceleration_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000038 RID: 56
		// (Invoke) Token: 0x060000A7 RID: 167
		private delegate void get_randomAcceleration_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000039 RID: 57
		// (Invoke) Token: 0x060000A9 RID: 169
		private delegate void set_randomAcceleration_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200003A RID: 58
		// (Invoke) Token: 0x060000AB RID: 171
		private delegate void Raycast_InjectedDelegate(IntPtr @this, IntPtr ray, float maxDistance, IntPtr hasHit, [Out] IntPtr ret);
	}
}
