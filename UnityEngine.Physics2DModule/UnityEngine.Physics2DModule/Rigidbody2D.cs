using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine
{
	// Token: 0x02000084 RID: 132
	public sealed class Rigidbody2D : Component
	{
		// Token: 0x06000329 RID: 809 RVA: 0x00008EF4 File Offset: 0x000070F4
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Rigidbody2D()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Rigidbody2D>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Rigidbody2D.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600032A RID: 810 RVA: 0x00008F40 File Offset: 0x00007140
		// Note: this type is marked as 'beforefieldinit'.
		static Rigidbody2D()
		{
			Il2CppClassPointerStore<Rigidbody2D>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Physics2DModule.dll", "UnityEngine", "Rigidbody2D");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Rigidbody2D>.NativeClassPtr);
			Rigidbody2D.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Rigidbody2D>.NativeClassPtr, 100663345);
			Rigidbody2D.get_rotationDelegateField = IL2CPP.ResolveICall<Rigidbody2D.get_rotationDelegate>("UnityEngine.Rigidbody2D::get_rotation");
			Rigidbody2D.set_rotationDelegateField = IL2CPP.ResolveICall<Rigidbody2D.set_rotationDelegate>("UnityEngine.Rigidbody2D::set_rotation");
			Rigidbody2D.SetRotation_AngleDelegateField = IL2CPP.ResolveICall<Rigidbody2D.SetRotation_AngleDelegate>("UnityEngine.Rigidbody2D::SetRotation_Angle");
			Rigidbody2D.MoveRotation_AngleDelegateField = IL2CPP.ResolveICall<Rigidbody2D.MoveRotation_AngleDelegate>("UnityEngine.Rigidbody2D::MoveRotation_Angle");
			Rigidbody2D.get_angularVelocityDelegateField = IL2CPP.ResolveICall<Rigidbody2D.get_angularVelocityDelegate>("UnityEngine.Rigidbody2D::get_angularVelocity");
			Rigidbody2D.set_angularVelocityDelegateField = IL2CPP.ResolveICall<Rigidbody2D.set_angularVelocityDelegate>("UnityEngine.Rigidbody2D::set_angularVelocity");
			Rigidbody2D.get_useAutoMassDelegateField = IL2CPP.ResolveICall<Rigidbody2D.get_useAutoMassDelegate>("UnityEngine.Rigidbody2D::get_useAutoMass");
			Rigidbody2D.set_useAutoMassDelegateField = IL2CPP.ResolveICall<Rigidbody2D.set_useAutoMassDelegate>("UnityEngine.Rigidbody2D::set_useAutoMass");
			Rigidbody2D.get_massDelegateField = IL2CPP.ResolveICall<Rigidbody2D.get_massDelegate>("UnityEngine.Rigidbody2D::get_mass");
			Rigidbody2D.set_massDelegateField = IL2CPP.ResolveICall<Rigidbody2D.set_massDelegate>("UnityEngine.Rigidbody2D::set_mass");
			Rigidbody2D.get_sharedMaterialDelegateField = IL2CPP.ResolveICall<Rigidbody2D.get_sharedMaterialDelegate>("UnityEngine.Rigidbody2D::get_sharedMaterial");
			Rigidbody2D.set_sharedMaterialDelegateField = IL2CPP.ResolveICall<Rigidbody2D.set_sharedMaterialDelegate>("UnityEngine.Rigidbody2D::set_sharedMaterial");
			Rigidbody2D.get_inertiaDelegateField = IL2CPP.ResolveICall<Rigidbody2D.get_inertiaDelegate>("UnityEngine.Rigidbody2D::get_inertia");
			Rigidbody2D.set_inertiaDelegateField = IL2CPP.ResolveICall<Rigidbody2D.set_inertiaDelegate>("UnityEngine.Rigidbody2D::set_inertia");
			Rigidbody2D.get_dragDelegateField = IL2CPP.ResolveICall<Rigidbody2D.get_dragDelegate>("UnityEngine.Rigidbody2D::get_drag");
			Rigidbody2D.set_dragDelegateField = IL2CPP.ResolveICall<Rigidbody2D.set_dragDelegate>("UnityEngine.Rigidbody2D::set_drag");
			Rigidbody2D.get_angularDragDelegateField = IL2CPP.ResolveICall<Rigidbody2D.get_angularDragDelegate>("UnityEngine.Rigidbody2D::get_angularDrag");
			Rigidbody2D.set_angularDragDelegateField = IL2CPP.ResolveICall<Rigidbody2D.set_angularDragDelegate>("UnityEngine.Rigidbody2D::set_angularDrag");
			Rigidbody2D.get_gravityScaleDelegateField = IL2CPP.ResolveICall<Rigidbody2D.get_gravityScaleDelegate>("UnityEngine.Rigidbody2D::get_gravityScale");
			Rigidbody2D.set_gravityScaleDelegateField = IL2CPP.ResolveICall<Rigidbody2D.set_gravityScaleDelegate>("UnityEngine.Rigidbody2D::set_gravityScale");
			Rigidbody2D.get_bodyTypeDelegateField = IL2CPP.ResolveICall<Rigidbody2D.get_bodyTypeDelegate>("UnityEngine.Rigidbody2D::get_bodyType");
			Rigidbody2D.set_bodyTypeDelegateField = IL2CPP.ResolveICall<Rigidbody2D.set_bodyTypeDelegate>("UnityEngine.Rigidbody2D::set_bodyType");
			Rigidbody2D.SetDragBehaviourDelegateField = IL2CPP.ResolveICall<Rigidbody2D.SetDragBehaviourDelegate>("UnityEngine.Rigidbody2D::SetDragBehaviour");
			Rigidbody2D.get_useFullKinematicContactsDelegateField = IL2CPP.ResolveICall<Rigidbody2D.get_useFullKinematicContactsDelegate>("UnityEngine.Rigidbody2D::get_useFullKinematicContacts");
			Rigidbody2D.set_useFullKinematicContactsDelegateField = IL2CPP.ResolveICall<Rigidbody2D.set_useFullKinematicContactsDelegate>("UnityEngine.Rigidbody2D::set_useFullKinematicContacts");
			Rigidbody2D.get_fixedAngleDelegateField = IL2CPP.ResolveICall<Rigidbody2D.get_fixedAngleDelegate>("UnityEngine.Rigidbody2D::get_fixedAngle");
			Rigidbody2D.set_fixedAngleDelegateField = IL2CPP.ResolveICall<Rigidbody2D.set_fixedAngleDelegate>("UnityEngine.Rigidbody2D::set_fixedAngle");
			Rigidbody2D.get_freezeRotationDelegateField = IL2CPP.ResolveICall<Rigidbody2D.get_freezeRotationDelegate>("UnityEngine.Rigidbody2D::get_freezeRotation");
			Rigidbody2D.set_freezeRotationDelegateField = IL2CPP.ResolveICall<Rigidbody2D.set_freezeRotationDelegate>("UnityEngine.Rigidbody2D::set_freezeRotation");
			Rigidbody2D.get_constraintsDelegateField = IL2CPP.ResolveICall<Rigidbody2D.get_constraintsDelegate>("UnityEngine.Rigidbody2D::get_constraints");
			Rigidbody2D.set_constraintsDelegateField = IL2CPP.ResolveICall<Rigidbody2D.set_constraintsDelegate>("UnityEngine.Rigidbody2D::set_constraints");
			Rigidbody2D.IsSleepingDelegateField = IL2CPP.ResolveICall<Rigidbody2D.IsSleepingDelegate>("UnityEngine.Rigidbody2D::IsSleeping");
			Rigidbody2D.IsAwakeDelegateField = IL2CPP.ResolveICall<Rigidbody2D.IsAwakeDelegate>("UnityEngine.Rigidbody2D::IsAwake");
			Rigidbody2D.SleepDelegateField = IL2CPP.ResolveICall<Rigidbody2D.SleepDelegate>("UnityEngine.Rigidbody2D::Sleep");
			Rigidbody2D.WakeUpDelegateField = IL2CPP.ResolveICall<Rigidbody2D.WakeUpDelegate>("UnityEngine.Rigidbody2D::WakeUp");
			Rigidbody2D.get_simulatedDelegateField = IL2CPP.ResolveICall<Rigidbody2D.get_simulatedDelegate>("UnityEngine.Rigidbody2D::get_simulated");
			Rigidbody2D.set_simulatedDelegateField = IL2CPP.ResolveICall<Rigidbody2D.set_simulatedDelegate>("UnityEngine.Rigidbody2D::set_simulated");
			Rigidbody2D.get_interpolationDelegateField = IL2CPP.ResolveICall<Rigidbody2D.get_interpolationDelegate>("UnityEngine.Rigidbody2D::get_interpolation");
			Rigidbody2D.set_interpolationDelegateField = IL2CPP.ResolveICall<Rigidbody2D.set_interpolationDelegate>("UnityEngine.Rigidbody2D::set_interpolation");
			Rigidbody2D.get_sleepModeDelegateField = IL2CPP.ResolveICall<Rigidbody2D.get_sleepModeDelegate>("UnityEngine.Rigidbody2D::get_sleepMode");
			Rigidbody2D.set_sleepModeDelegateField = IL2CPP.ResolveICall<Rigidbody2D.set_sleepModeDelegate>("UnityEngine.Rigidbody2D::set_sleepMode");
			Rigidbody2D.get_collisionDetectionModeDelegateField = IL2CPP.ResolveICall<Rigidbody2D.get_collisionDetectionModeDelegate>("UnityEngine.Rigidbody2D::get_collisionDetectionMode");
			Rigidbody2D.set_collisionDetectionModeDelegateField = IL2CPP.ResolveICall<Rigidbody2D.set_collisionDetectionModeDelegate>("UnityEngine.Rigidbody2D::set_collisionDetectionMode");
			Rigidbody2D.get_attachedColliderCountDelegateField = IL2CPP.ResolveICall<Rigidbody2D.get_attachedColliderCountDelegate>("UnityEngine.Rigidbody2D::get_attachedColliderCount");
			Rigidbody2D.IsTouchingDelegateField = IL2CPP.ResolveICall<Rigidbody2D.IsTouchingDelegate>("UnityEngine.Rigidbody2D::IsTouching");
			Rigidbody2D.IsTouchingLayersDelegateField = IL2CPP.ResolveICall<Rigidbody2D.IsTouchingLayersDelegate>("UnityEngine.Rigidbody2D::IsTouchingLayers");
			Rigidbody2D.AddTorqueDelegateField = IL2CPP.ResolveICall<Rigidbody2D.AddTorqueDelegate>("UnityEngine.Rigidbody2D::AddTorque");
			Rigidbody2D.GetAttachedCollidersArray_InternalDelegateField = IL2CPP.ResolveICall<Rigidbody2D.GetAttachedCollidersArray_InternalDelegate>("UnityEngine.Rigidbody2D::GetAttachedCollidersArray_Internal");
			Rigidbody2D.GetAttachedCollidersList_InternalDelegateField = IL2CPP.ResolveICall<Rigidbody2D.GetAttachedCollidersList_InternalDelegate>("UnityEngine.Rigidbody2D::GetAttachedCollidersList_Internal");
			Rigidbody2D.get_position_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody2D.get_position_InjectedDelegate>("UnityEngine.Rigidbody2D::get_position_Injected");
			Rigidbody2D.set_position_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody2D.set_position_InjectedDelegate>("UnityEngine.Rigidbody2D::set_position_Injected");
			Rigidbody2D.SetRotation_Quaternion_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody2D.SetRotation_Quaternion_InjectedDelegate>("UnityEngine.Rigidbody2D::SetRotation_Quaternion_Injected");
			Rigidbody2D.MovePosition_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody2D.MovePosition_InjectedDelegate>("UnityEngine.Rigidbody2D::MovePosition_Injected");
			Rigidbody2D.MoveRotation_Quaternion_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody2D.MoveRotation_Quaternion_InjectedDelegate>("UnityEngine.Rigidbody2D::MoveRotation_Quaternion_Injected");
			Rigidbody2D.get_velocity_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody2D.get_velocity_InjectedDelegate>("UnityEngine.Rigidbody2D::get_velocity_Injected");
			Rigidbody2D.set_velocity_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody2D.set_velocity_InjectedDelegate>("UnityEngine.Rigidbody2D::set_velocity_Injected");
			Rigidbody2D.get_centerOfMass_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody2D.get_centerOfMass_InjectedDelegate>("UnityEngine.Rigidbody2D::get_centerOfMass_Injected");
			Rigidbody2D.set_centerOfMass_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody2D.set_centerOfMass_InjectedDelegate>("UnityEngine.Rigidbody2D::set_centerOfMass_Injected");
			Rigidbody2D.get_worldCenterOfMass_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody2D.get_worldCenterOfMass_InjectedDelegate>("UnityEngine.Rigidbody2D::get_worldCenterOfMass_Injected");
			Rigidbody2D.IsTouching_OtherColliderWithFilter_Internal_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody2D.IsTouching_OtherColliderWithFilter_Internal_InjectedDelegate>("UnityEngine.Rigidbody2D::IsTouching_OtherColliderWithFilter_Internal_Injected");
			Rigidbody2D.IsTouching_AnyColliderWithFilter_Internal_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody2D.IsTouching_AnyColliderWithFilter_Internal_InjectedDelegate>("UnityEngine.Rigidbody2D::IsTouching_AnyColliderWithFilter_Internal_Injected");
			Rigidbody2D.OverlapPoint_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody2D.OverlapPoint_InjectedDelegate>("UnityEngine.Rigidbody2D::OverlapPoint_Injected");
			Rigidbody2D.Distance_Internal_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody2D.Distance_Internal_InjectedDelegate>("UnityEngine.Rigidbody2D::Distance_Internal_Injected");
			Rigidbody2D.AddForce_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody2D.AddForce_InjectedDelegate>("UnityEngine.Rigidbody2D::AddForce_Injected");
			Rigidbody2D.AddRelativeForce_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody2D.AddRelativeForce_InjectedDelegate>("UnityEngine.Rigidbody2D::AddRelativeForce_Injected");
			Rigidbody2D.AddForceAtPosition_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody2D.AddForceAtPosition_InjectedDelegate>("UnityEngine.Rigidbody2D::AddForceAtPosition_Injected");
			Rigidbody2D.GetPoint_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody2D.GetPoint_InjectedDelegate>("UnityEngine.Rigidbody2D::GetPoint_Injected");
			Rigidbody2D.GetRelativePoint_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody2D.GetRelativePoint_InjectedDelegate>("UnityEngine.Rigidbody2D::GetRelativePoint_Injected");
			Rigidbody2D.GetVector_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody2D.GetVector_InjectedDelegate>("UnityEngine.Rigidbody2D::GetVector_Injected");
			Rigidbody2D.GetRelativeVector_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody2D.GetRelativeVector_InjectedDelegate>("UnityEngine.Rigidbody2D::GetRelativeVector_Injected");
			Rigidbody2D.GetPointVelocity_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody2D.GetPointVelocity_InjectedDelegate>("UnityEngine.Rigidbody2D::GetPointVelocity_Injected");
			Rigidbody2D.GetRelativePointVelocity_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody2D.GetRelativePointVelocity_InjectedDelegate>("UnityEngine.Rigidbody2D::GetRelativePointVelocity_Injected");
			Rigidbody2D.OverlapColliderArray_Internal_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody2D.OverlapColliderArray_Internal_InjectedDelegate>("UnityEngine.Rigidbody2D::OverlapColliderArray_Internal_Injected");
			Rigidbody2D.OverlapColliderList_Internal_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody2D.OverlapColliderList_Internal_InjectedDelegate>("UnityEngine.Rigidbody2D::OverlapColliderList_Internal_Injected");
			Rigidbody2D.CastArray_Internal_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody2D.CastArray_Internal_InjectedDelegate>("UnityEngine.Rigidbody2D::CastArray_Internal_Injected");
			Rigidbody2D.CastList_Internal_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody2D.CastList_Internal_InjectedDelegate>("UnityEngine.Rigidbody2D::CastList_Internal_Injected");
			Rigidbody2D.CastFilteredArray_Internal_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody2D.CastFilteredArray_Internal_InjectedDelegate>("UnityEngine.Rigidbody2D::CastFilteredArray_Internal_Injected");
			Rigidbody2D.CastFilteredList_Internal_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody2D.CastFilteredList_Internal_InjectedDelegate>("UnityEngine.Rigidbody2D::CastFilteredList_Internal_Injected");
		}

		// Token: 0x0600032B RID: 811 RVA: 0x00009416 File Offset: 0x00007616
		public Rigidbody2D(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x0600032C RID: 812 RVA: 0x00009420 File Offset: 0x00007620
		// (set) Token: 0x0600032D RID: 813 RVA: 0x00009436 File Offset: 0x00007636
		public Vector2 position
		{
			get
			{
				Vector2 vector;
				this.get_position_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_position_Injected(ref value);
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600032E RID: 814 RVA: 0x00009440 File Offset: 0x00007640
		// (set) Token: 0x0600032F RID: 815 RVA: 0x00009452 File Offset: 0x00007652
		public float rotation
		{
			get
			{
				return Rigidbody2D.get_rotationDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Rigidbody2D.set_rotationDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x06000330 RID: 816 RVA: 0x00009468 File Offset: 0x00007668
		public void SetRotation(float angle)
		{
			this.SetRotation_Angle(angle);
		}

		// Token: 0x06000331 RID: 817 RVA: 0x00009473 File Offset: 0x00007673
		public void SetRotation_Angle(float angle)
		{
			Rigidbody2D.SetRotation_AngleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), angle);
		}

		// Token: 0x06000332 RID: 818 RVA: 0x00009489 File Offset: 0x00007689
		public void SetRotation(Quaternion rotation)
		{
			this.SetRotation_Quaternion(rotation);
		}

		// Token: 0x06000333 RID: 819 RVA: 0x00009494 File Offset: 0x00007694
		public void SetRotation_Quaternion(Quaternion rotation)
		{
			this.SetRotation_Quaternion_Injected(ref rotation);
		}

		// Token: 0x06000334 RID: 820 RVA: 0x0000949E File Offset: 0x0000769E
		public void MovePosition(Vector2 position)
		{
			this.MovePosition_Injected(ref position);
		}

		// Token: 0x06000335 RID: 821 RVA: 0x000094A8 File Offset: 0x000076A8
		public void MoveRotation(float angle)
		{
			this.MoveRotation_Angle(angle);
		}

		// Token: 0x06000336 RID: 822 RVA: 0x000094B3 File Offset: 0x000076B3
		public void MoveRotation_Angle(float angle)
		{
			Rigidbody2D.MoveRotation_AngleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), angle);
		}

		// Token: 0x06000337 RID: 823 RVA: 0x000094C9 File Offset: 0x000076C9
		public void MoveRotation(Quaternion rotation)
		{
			this.MoveRotation_Quaternion(rotation);
		}

		// Token: 0x06000338 RID: 824 RVA: 0x000094D4 File Offset: 0x000076D4
		public void MoveRotation_Quaternion(Quaternion rotation)
		{
			this.MoveRotation_Quaternion_Injected(ref rotation);
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000339 RID: 825 RVA: 0x000094E0 File Offset: 0x000076E0
		// (set) Token: 0x0600033A RID: 826 RVA: 0x000094F6 File Offset: 0x000076F6
		public Vector2 velocity
		{
			get
			{
				Vector2 vector;
				this.get_velocity_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_velocity_Injected(ref value);
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600033B RID: 827 RVA: 0x00009500 File Offset: 0x00007700
		// (set) Token: 0x0600033C RID: 828 RVA: 0x00009512 File Offset: 0x00007712
		public float angularVelocity
		{
			get
			{
				return Rigidbody2D.get_angularVelocityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Rigidbody2D.set_angularVelocityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600033D RID: 829 RVA: 0x00009528 File Offset: 0x00007728
		// (set) Token: 0x0600033E RID: 830 RVA: 0x0000953A File Offset: 0x0000773A
		public bool useAutoMass
		{
			get
			{
				return Rigidbody2D.get_useAutoMassDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Rigidbody2D.set_useAutoMassDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600033F RID: 831 RVA: 0x00009550 File Offset: 0x00007750
		// (set) Token: 0x06000340 RID: 832 RVA: 0x00009562 File Offset: 0x00007762
		public float mass
		{
			get
			{
				return Rigidbody2D.get_massDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Rigidbody2D.set_massDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000341 RID: 833 RVA: 0x00009578 File Offset: 0x00007778
		// (set) Token: 0x06000342 RID: 834 RVA: 0x000095AD File Offset: 0x000077AD
		public PhysicsMaterial2D sharedMaterial
		{
			get
			{
				IntPtr intPtr = Rigidbody2D.get_sharedMaterialDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PhysicsMaterial2D>(intPtr2) : null;
			}
			set
			{
				Rigidbody2D.set_sharedMaterialDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000343 RID: 835 RVA: 0x000095C8 File Offset: 0x000077C8
		// (set) Token: 0x06000344 RID: 836 RVA: 0x000095DE File Offset: 0x000077DE
		public Vector2 centerOfMass
		{
			get
			{
				Vector2 vector;
				this.get_centerOfMass_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_centerOfMass_Injected(ref value);
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000345 RID: 837 RVA: 0x000095E8 File Offset: 0x000077E8
		public Vector2 worldCenterOfMass
		{
			get
			{
				Vector2 vector;
				this.get_worldCenterOfMass_Injected(out vector);
				return vector;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000346 RID: 838 RVA: 0x000095FE File Offset: 0x000077FE
		// (set) Token: 0x06000347 RID: 839 RVA: 0x00009610 File Offset: 0x00007810
		public float inertia
		{
			get
			{
				return Rigidbody2D.get_inertiaDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Rigidbody2D.set_inertiaDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000348 RID: 840 RVA: 0x00009626 File Offset: 0x00007826
		// (set) Token: 0x06000349 RID: 841 RVA: 0x00009638 File Offset: 0x00007838
		public float drag
		{
			get
			{
				return Rigidbody2D.get_dragDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Rigidbody2D.set_dragDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600034A RID: 842 RVA: 0x0000964E File Offset: 0x0000784E
		// (set) Token: 0x0600034B RID: 843 RVA: 0x00009660 File Offset: 0x00007860
		public float angularDrag
		{
			get
			{
				return Rigidbody2D.get_angularDragDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Rigidbody2D.set_angularDragDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x0600034C RID: 844 RVA: 0x00009676 File Offset: 0x00007876
		// (set) Token: 0x0600034D RID: 845 RVA: 0x00009688 File Offset: 0x00007888
		public float gravityScale
		{
			get
			{
				return Rigidbody2D.get_gravityScaleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Rigidbody2D.set_gravityScaleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600034E RID: 846 RVA: 0x0000969E File Offset: 0x0000789E
		// (set) Token: 0x0600034F RID: 847 RVA: 0x000096B0 File Offset: 0x000078B0
		public RigidbodyType2D bodyType
		{
			get
			{
				return Rigidbody2D.get_bodyTypeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Rigidbody2D.set_bodyTypeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x06000350 RID: 848 RVA: 0x000096C6 File Offset: 0x000078C6
		public void SetDragBehaviour(bool dragged)
		{
			Rigidbody2D.SetDragBehaviourDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), dragged);
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000351 RID: 849 RVA: 0x000096DC File Offset: 0x000078DC
		// (set) Token: 0x06000352 RID: 850 RVA: 0x000096EE File Offset: 0x000078EE
		public bool useFullKinematicContacts
		{
			get
			{
				return Rigidbody2D.get_useFullKinematicContactsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Rigidbody2D.set_useFullKinematicContactsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000353 RID: 851 RVA: 0x00009704 File Offset: 0x00007904
		// (set) Token: 0x06000354 RID: 852 RVA: 0x0000971F File Offset: 0x0000791F
		public bool isKinematic
		{
			get
			{
				return this.bodyType == RigidbodyType2D.Kinematic;
			}
			set
			{
				this.bodyType = (value ? RigidbodyType2D.Kinematic : RigidbodyType2D.Dynamic);
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000355 RID: 853 RVA: 0x00009730 File Offset: 0x00007930
		// (set) Token: 0x06000356 RID: 854 RVA: 0x00009742 File Offset: 0x00007942
		public bool fixedAngle
		{
			get
			{
				return Rigidbody2D.get_fixedAngleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Rigidbody2D.set_fixedAngleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000357 RID: 855 RVA: 0x00009758 File Offset: 0x00007958
		// (set) Token: 0x06000358 RID: 856 RVA: 0x0000976A File Offset: 0x0000796A
		public bool freezeRotation
		{
			get
			{
				return Rigidbody2D.get_freezeRotationDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Rigidbody2D.set_freezeRotationDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000359 RID: 857 RVA: 0x00009780 File Offset: 0x00007980
		// (set) Token: 0x0600035A RID: 858 RVA: 0x00009792 File Offset: 0x00007992
		public RigidbodyConstraints2D constraints
		{
			get
			{
				return Rigidbody2D.get_constraintsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Rigidbody2D.set_constraintsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x0600035B RID: 859 RVA: 0x000097A8 File Offset: 0x000079A8
		public bool IsSleeping()
		{
			return Rigidbody2D.IsSleepingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x0600035C RID: 860 RVA: 0x000097BA File Offset: 0x000079BA
		public bool IsAwake()
		{
			return Rigidbody2D.IsAwakeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x0600035D RID: 861 RVA: 0x000097CC File Offset: 0x000079CC
		public void Sleep()
		{
			Rigidbody2D.SleepDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x0600035E RID: 862 RVA: 0x000097DE File Offset: 0x000079DE
		public void WakeUp()
		{
			Rigidbody2D.WakeUpDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600035F RID: 863 RVA: 0x000097F0 File Offset: 0x000079F0
		// (set) Token: 0x06000360 RID: 864 RVA: 0x00009802 File Offset: 0x00007A02
		public bool simulated
		{
			get
			{
				return Rigidbody2D.get_simulatedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Rigidbody2D.set_simulatedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000361 RID: 865 RVA: 0x00009818 File Offset: 0x00007A18
		// (set) Token: 0x06000362 RID: 866 RVA: 0x0000982A File Offset: 0x00007A2A
		public RigidbodyInterpolation2D interpolation
		{
			get
			{
				return Rigidbody2D.get_interpolationDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Rigidbody2D.set_interpolationDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000363 RID: 867 RVA: 0x00009840 File Offset: 0x00007A40
		// (set) Token: 0x06000364 RID: 868 RVA: 0x00009852 File Offset: 0x00007A52
		public RigidbodySleepMode2D sleepMode
		{
			get
			{
				return Rigidbody2D.get_sleepModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Rigidbody2D.set_sleepModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000365 RID: 869 RVA: 0x00009868 File Offset: 0x00007A68
		// (set) Token: 0x06000366 RID: 870 RVA: 0x0000987A File Offset: 0x00007A7A
		public CollisionDetectionMode2D collisionDetectionMode
		{
			get
			{
				return Rigidbody2D.get_collisionDetectionModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Rigidbody2D.set_collisionDetectionModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000367 RID: 871 RVA: 0x00009890 File Offset: 0x00007A90
		public int attachedColliderCount
		{
			get
			{
				return Rigidbody2D.get_attachedColliderCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x06000368 RID: 872 RVA: 0x000098A2 File Offset: 0x00007AA2
		public bool IsTouching(Collider2D collider)
		{
			return Rigidbody2D.IsTouchingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(collider));
		}

		// Token: 0x06000369 RID: 873 RVA: 0x000098C0 File Offset: 0x00007AC0
		public bool IsTouching(Collider2D collider, ContactFilter2D contactFilter)
		{
			return this.IsTouching_OtherColliderWithFilter_Internal(collider, contactFilter);
		}

		// Token: 0x0600036A RID: 874 RVA: 0x000098DA File Offset: 0x00007ADA
		public bool IsTouching_OtherColliderWithFilter_Internal(Collider2D collider, ContactFilter2D contactFilter)
		{
			return this.IsTouching_OtherColliderWithFilter_Internal_Injected(collider, ref contactFilter);
		}

		// Token: 0x0600036B RID: 875 RVA: 0x000098E8 File Offset: 0x00007AE8
		public bool IsTouching(ContactFilter2D contactFilter)
		{
			return this.IsTouching_AnyColliderWithFilter_Internal(contactFilter);
		}

		// Token: 0x0600036C RID: 876 RVA: 0x00009901 File Offset: 0x00007B01
		public bool IsTouching_AnyColliderWithFilter_Internal(ContactFilter2D contactFilter)
		{
			return this.IsTouching_AnyColliderWithFilter_Internal_Injected(ref contactFilter);
		}

		// Token: 0x0600036D RID: 877 RVA: 0x0000990C File Offset: 0x00007B0C
		public bool IsTouchingLayers()
		{
			return this.IsTouchingLayers(-1);
		}

		// Token: 0x0600036E RID: 878 RVA: 0x00009925 File Offset: 0x00007B25
		public bool IsTouchingLayers(int layerMask)
		{
			return Rigidbody2D.IsTouchingLayersDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), layerMask);
		}

		// Token: 0x0600036F RID: 879 RVA: 0x0000993B File Offset: 0x00007B3B
		public bool OverlapPoint(Vector2 point)
		{
			return this.OverlapPoint_Injected(ref point);
		}

		// Token: 0x06000370 RID: 880 RVA: 0x00009948 File Offset: 0x00007B48
		public ColliderDistance2D Distance(Collider2D collider)
		{
			bool flag = collider == null;
			if (flag)
			{
				throw new ArgumentNullException("Collider cannot be null.");
			}
			bool flag2 = collider.attachedRigidbody == this;
			if (flag2)
			{
				throw new ArgumentException("The collider cannot be attached to the Rigidbody2D being searched.");
			}
			return this.Distance_Internal(collider);
		}

		// Token: 0x06000371 RID: 881 RVA: 0x00009994 File Offset: 0x00007B94
		public ColliderDistance2D Distance_Internal(Collider2D collider)
		{
			ColliderDistance2D colliderDistance2D;
			this.Distance_Internal_Injected(collider, out colliderDistance2D);
			return colliderDistance2D;
		}

		// Token: 0x06000372 RID: 882 RVA: 0x000099AC File Offset: 0x00007BAC
		public Vector2 ClosestPoint(Vector2 position)
		{
			return Physics2D.ClosestPoint(position, this);
		}

		// Token: 0x06000373 RID: 883 RVA: 0x000099C5 File Offset: 0x00007BC5
		public void AddForce(Vector2 force)
		{
			this.AddForce(force, ForceMode2D.Force);
		}

		// Token: 0x06000374 RID: 884 RVA: 0x000099D1 File Offset: 0x00007BD1
		public void AddForce(Vector2 force, ForceMode2D mode)
		{
			this.AddForce_Injected(ref force, mode);
		}

		// Token: 0x06000375 RID: 885 RVA: 0x000099DC File Offset: 0x00007BDC
		public void AddRelativeForce(Vector2 relativeForce)
		{
			this.AddRelativeForce(relativeForce, ForceMode2D.Force);
		}

		// Token: 0x06000376 RID: 886 RVA: 0x000099E8 File Offset: 0x00007BE8
		public void AddRelativeForce(Vector2 relativeForce, ForceMode2D mode)
		{
			this.AddRelativeForce_Injected(ref relativeForce, mode);
		}

		// Token: 0x06000377 RID: 887 RVA: 0x000099F3 File Offset: 0x00007BF3
		public void AddForceAtPosition(Vector2 force, Vector2 position)
		{
			this.AddForceAtPosition(force, position, ForceMode2D.Force);
		}

		// Token: 0x06000378 RID: 888 RVA: 0x00009A00 File Offset: 0x00007C00
		public void AddForceAtPosition(Vector2 force, Vector2 position, ForceMode2D mode)
		{
			this.AddForceAtPosition_Injected(ref force, ref position, mode);
		}

		// Token: 0x06000379 RID: 889 RVA: 0x00009A0D File Offset: 0x00007C0D
		public void AddTorque(float torque)
		{
			this.AddTorque(torque, ForceMode2D.Force);
		}

		// Token: 0x0600037A RID: 890 RVA: 0x00009A19 File Offset: 0x00007C19
		public void AddTorque(float torque, ForceMode2D mode)
		{
			Rigidbody2D.AddTorqueDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), torque, mode);
		}

		// Token: 0x0600037B RID: 891 RVA: 0x00009A34 File Offset: 0x00007C34
		public Vector2 GetPoint(Vector2 point)
		{
			Vector2 vector;
			this.GetPoint_Injected(ref point, out vector);
			return vector;
		}

		// Token: 0x0600037C RID: 892 RVA: 0x00009A4C File Offset: 0x00007C4C
		public Vector2 GetRelativePoint(Vector2 relativePoint)
		{
			Vector2 vector;
			this.GetRelativePoint_Injected(ref relativePoint, out vector);
			return vector;
		}

		// Token: 0x0600037D RID: 893 RVA: 0x00009A64 File Offset: 0x00007C64
		public Vector2 GetVector(Vector2 vector)
		{
			Vector2 vector2;
			this.GetVector_Injected(ref vector, out vector2);
			return vector2;
		}

		// Token: 0x0600037E RID: 894 RVA: 0x00009A7C File Offset: 0x00007C7C
		public Vector2 GetRelativeVector(Vector2 relativeVector)
		{
			Vector2 vector;
			this.GetRelativeVector_Injected(ref relativeVector, out vector);
			return vector;
		}

		// Token: 0x0600037F RID: 895 RVA: 0x00009A94 File Offset: 0x00007C94
		public Vector2 GetPointVelocity(Vector2 point)
		{
			Vector2 vector;
			this.GetPointVelocity_Injected(ref point, out vector);
			return vector;
		}

		// Token: 0x06000380 RID: 896 RVA: 0x00009AAC File Offset: 0x00007CAC
		public Vector2 GetRelativePointVelocity(Vector2 relativePoint)
		{
			Vector2 vector;
			this.GetRelativePointVelocity_Injected(ref relativePoint, out vector);
			return vector;
		}

		// Token: 0x06000381 RID: 897 RVA: 0x00009AC4 File Offset: 0x00007CC4
		public int OverlapCollider(ContactFilter2D contactFilter, [Out] Il2CppReferenceArray<Collider2D> results)
		{
			return this.OverlapColliderArray_Internal(contactFilter, results);
		}

		// Token: 0x06000382 RID: 898 RVA: 0x00009ADE File Offset: 0x00007CDE
		public int OverlapColliderArray_Internal(ContactFilter2D contactFilter, Il2CppReferenceArray<Collider2D> results)
		{
			return this.OverlapColliderArray_Internal_Injected(ref contactFilter, results);
		}

		// Token: 0x06000383 RID: 899 RVA: 0x00009AEC File Offset: 0x00007CEC
		public int OverlapCollider(ContactFilter2D contactFilter, List<Collider2D> results)
		{
			return this.OverlapColliderList_Internal(contactFilter, results);
		}

		// Token: 0x06000384 RID: 900 RVA: 0x00009B06 File Offset: 0x00007D06
		public int OverlapColliderList_Internal(ContactFilter2D contactFilter, List<Collider2D> results)
		{
			return this.OverlapColliderList_Internal_Injected(ref contactFilter, results);
		}

		// Token: 0x06000385 RID: 901 RVA: 0x00009B14 File Offset: 0x00007D14
		public int GetContacts(Il2CppStructArray<ContactPoint2D> contacts)
		{
			return Physics2D.GetContacts(this, default(ContactFilter2D).NoFilter(), contacts);
		}

		// Token: 0x06000386 RID: 902 RVA: 0x00009B3C File Offset: 0x00007D3C
		public int GetContacts(List<ContactPoint2D> contacts)
		{
			return Physics2D.GetContacts(this, default(ContactFilter2D).NoFilter(), contacts);
		}

		// Token: 0x06000387 RID: 903 RVA: 0x00009B64 File Offset: 0x00007D64
		public int GetContacts(ContactFilter2D contactFilter, Il2CppStructArray<ContactPoint2D> contacts)
		{
			return Physics2D.GetContacts(this, contactFilter, contacts);
		}

		// Token: 0x06000388 RID: 904 RVA: 0x00009B80 File Offset: 0x00007D80
		public int GetContacts(ContactFilter2D contactFilter, List<ContactPoint2D> contacts)
		{
			return Physics2D.GetContacts(this, contactFilter, contacts);
		}

		// Token: 0x06000389 RID: 905 RVA: 0x00009B9C File Offset: 0x00007D9C
		public int GetContacts(Il2CppReferenceArray<Collider2D> colliders)
		{
			return Physics2D.GetContacts(this, default(ContactFilter2D).NoFilter(), colliders);
		}

		// Token: 0x0600038A RID: 906 RVA: 0x00009BC4 File Offset: 0x00007DC4
		public int GetContacts(List<Collider2D> colliders)
		{
			return Physics2D.GetContacts(this, default(ContactFilter2D).NoFilter(), colliders);
		}

		// Token: 0x0600038B RID: 907 RVA: 0x00009BEC File Offset: 0x00007DEC
		public int GetContacts(ContactFilter2D contactFilter, Il2CppReferenceArray<Collider2D> colliders)
		{
			return Physics2D.GetContacts(this, contactFilter, colliders);
		}

		// Token: 0x0600038C RID: 908 RVA: 0x00009C08 File Offset: 0x00007E08
		public int GetContacts(ContactFilter2D contactFilter, List<Collider2D> colliders)
		{
			return Physics2D.GetContacts(this, contactFilter, colliders);
		}

		// Token: 0x0600038D RID: 909 RVA: 0x00009C24 File Offset: 0x00007E24
		public int GetAttachedColliders([Out] Il2CppReferenceArray<Collider2D> results)
		{
			return this.GetAttachedCollidersArray_Internal(results);
		}

		// Token: 0x0600038E RID: 910 RVA: 0x00009C3D File Offset: 0x00007E3D
		public int GetAttachedCollidersArray_Internal(Il2CppReferenceArray<Collider2D> results)
		{
			return Rigidbody2D.GetAttachedCollidersArray_InternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(results));
		}

		// Token: 0x0600038F RID: 911 RVA: 0x00009C58 File Offset: 0x00007E58
		public int GetAttachedColliders(List<Collider2D> results)
		{
			return this.GetAttachedCollidersList_Internal(results);
		}

		// Token: 0x06000390 RID: 912 RVA: 0x00009C71 File Offset: 0x00007E71
		public int GetAttachedCollidersList_Internal(List<Collider2D> results)
		{
			return Rigidbody2D.GetAttachedCollidersList_InternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(results));
		}

		// Token: 0x06000391 RID: 913 RVA: 0x00009C8C File Offset: 0x00007E8C
		public int Cast(Vector2 direction, Il2CppStructArray<RaycastHit2D> results)
		{
			return this.CastArray_Internal(direction, float.PositiveInfinity, results);
		}

		// Token: 0x06000392 RID: 914 RVA: 0x00009CAC File Offset: 0x00007EAC
		public int Cast(Vector2 direction, Il2CppStructArray<RaycastHit2D> results, float distance)
		{
			return this.CastArray_Internal(direction, distance, results);
		}

		// Token: 0x06000393 RID: 915 RVA: 0x00009CC7 File Offset: 0x00007EC7
		public int CastArray_Internal(Vector2 direction, float distance, Il2CppStructArray<RaycastHit2D> results)
		{
			return this.CastArray_Internal_Injected(ref direction, distance, results);
		}

		// Token: 0x06000394 RID: 916 RVA: 0x00009CD4 File Offset: 0x00007ED4
		public int Cast(Vector2 direction, List<RaycastHit2D> results, [Optional] float distance)
		{
			return this.CastList_Internal(direction, distance, results);
		}

		// Token: 0x06000395 RID: 917 RVA: 0x00009CEF File Offset: 0x00007EEF
		public int CastList_Internal(Vector2 direction, float distance, List<RaycastHit2D> results)
		{
			return this.CastList_Internal_Injected(ref direction, distance, results);
		}

		// Token: 0x06000396 RID: 918 RVA: 0x00009CFC File Offset: 0x00007EFC
		public int Cast(Vector2 direction, ContactFilter2D contactFilter, Il2CppStructArray<RaycastHit2D> results)
		{
			return this.CastFilteredArray_Internal(direction, float.PositiveInfinity, contactFilter, results);
		}

		// Token: 0x06000397 RID: 919 RVA: 0x00009D1C File Offset: 0x00007F1C
		public int Cast(Vector2 direction, ContactFilter2D contactFilter, Il2CppStructArray<RaycastHit2D> results, float distance)
		{
			return this.CastFilteredArray_Internal(direction, distance, contactFilter, results);
		}

		// Token: 0x06000398 RID: 920 RVA: 0x00009D39 File Offset: 0x00007F39
		public int CastFilteredArray_Internal(Vector2 direction, float distance, ContactFilter2D contactFilter, Il2CppStructArray<RaycastHit2D> results)
		{
			return this.CastFilteredArray_Internal_Injected(ref direction, distance, ref contactFilter, results);
		}

		// Token: 0x06000399 RID: 921 RVA: 0x00009D48 File Offset: 0x00007F48
		public int Cast(Vector2 direction, ContactFilter2D contactFilter, List<RaycastHit2D> results, float distance)
		{
			return this.CastFilteredList_Internal(direction, distance, contactFilter, results);
		}

		// Token: 0x0600039A RID: 922 RVA: 0x00009D65 File Offset: 0x00007F65
		public int CastFilteredList_Internal(Vector2 direction, float distance, ContactFilter2D contactFilter, List<RaycastHit2D> results)
		{
			return this.CastFilteredList_Internal_Injected(ref direction, distance, ref contactFilter, results);
		}

		// Token: 0x0600039B RID: 923 RVA: 0x000078A2 File Offset: 0x00005AA2
		public int GetShapes(PhysicsShapeGroup2D physicsShapeGroup)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600039C RID: 924 RVA: 0x00009D74 File Offset: 0x00007F74
		public void get_position_Injected(out Vector2 ret)
		{
			Rigidbody2D.get_position_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x0600039D RID: 925 RVA: 0x00009D8A File Offset: 0x00007F8A
		public void set_position_Injected(ref Vector2 value)
		{
			Rigidbody2D.set_position_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x0600039E RID: 926 RVA: 0x00009DA0 File Offset: 0x00007FA0
		public void SetRotation_Quaternion_Injected(ref Quaternion rotation)
		{
			Rigidbody2D.SetRotation_Quaternion_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref rotation);
		}

		// Token: 0x0600039F RID: 927 RVA: 0x00009DB6 File Offset: 0x00007FB6
		public void MovePosition_Injected(ref Vector2 position)
		{
			Rigidbody2D.MovePosition_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref position);
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x00009DCC File Offset: 0x00007FCC
		public void MoveRotation_Quaternion_Injected(ref Quaternion rotation)
		{
			Rigidbody2D.MoveRotation_Quaternion_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref rotation);
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x00009DE2 File Offset: 0x00007FE2
		public void get_velocity_Injected(out Vector2 ret)
		{
			Rigidbody2D.get_velocity_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x00009DF8 File Offset: 0x00007FF8
		public void set_velocity_Injected(ref Vector2 value)
		{
			Rigidbody2D.set_velocity_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x00009E0E File Offset: 0x0000800E
		public void get_centerOfMass_Injected(out Vector2 ret)
		{
			Rigidbody2D.get_centerOfMass_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x00009E24 File Offset: 0x00008024
		public void set_centerOfMass_Injected(ref Vector2 value)
		{
			Rigidbody2D.set_centerOfMass_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x00009E3A File Offset: 0x0000803A
		public void get_worldCenterOfMass_Injected(out Vector2 ret)
		{
			Rigidbody2D.get_worldCenterOfMass_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x00009E50 File Offset: 0x00008050
		public bool IsTouching_OtherColliderWithFilter_Internal_Injected(Collider2D collider, ref ContactFilter2D contactFilter)
		{
			return Rigidbody2D.IsTouching_OtherColliderWithFilter_Internal_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(collider), ref contactFilter);
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x00009E6F File Offset: 0x0000806F
		public bool IsTouching_AnyColliderWithFilter_Internal_Injected(ref ContactFilter2D contactFilter)
		{
			return Rigidbody2D.IsTouching_AnyColliderWithFilter_Internal_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref contactFilter);
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x00009E85 File Offset: 0x00008085
		public bool OverlapPoint_Injected(ref Vector2 point)
		{
			return Rigidbody2D.OverlapPoint_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref point);
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x00009E9B File Offset: 0x0000809B
		public void Distance_Internal_Injected(Collider2D collider, out ColliderDistance2D ret)
		{
			Rigidbody2D.Distance_Internal_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(collider), out ret);
		}

		// Token: 0x060003AA RID: 938 RVA: 0x00009EBA File Offset: 0x000080BA
		public void AddForce_Injected(ref Vector2 force, ForceMode2D mode)
		{
			Rigidbody2D.AddForce_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref force, mode);
		}

		// Token: 0x060003AB RID: 939 RVA: 0x00009ED4 File Offset: 0x000080D4
		public void AddRelativeForce_Injected(ref Vector2 relativeForce, ForceMode2D mode)
		{
			Rigidbody2D.AddRelativeForce_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref relativeForce, mode);
		}

		// Token: 0x060003AC RID: 940 RVA: 0x00009EEE File Offset: 0x000080EE
		public void AddForceAtPosition_Injected(ref Vector2 force, ref Vector2 position, ForceMode2D mode)
		{
			Rigidbody2D.AddForceAtPosition_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref force, ref position, mode);
		}

		// Token: 0x060003AD RID: 941 RVA: 0x00009F0C File Offset: 0x0000810C
		public void GetPoint_Injected(ref Vector2 point, out Vector2 ret)
		{
			Rigidbody2D.GetPoint_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref point, out ret);
		}

		// Token: 0x060003AE RID: 942 RVA: 0x00009F26 File Offset: 0x00008126
		public void GetRelativePoint_Injected(ref Vector2 relativePoint, out Vector2 ret)
		{
			Rigidbody2D.GetRelativePoint_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref relativePoint, out ret);
		}

		// Token: 0x060003AF RID: 943 RVA: 0x00009F40 File Offset: 0x00008140
		public void GetVector_Injected(ref Vector2 vector, out Vector2 ret)
		{
			Rigidbody2D.GetVector_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref vector, out ret);
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x00009F5A File Offset: 0x0000815A
		public void GetRelativeVector_Injected(ref Vector2 relativeVector, out Vector2 ret)
		{
			Rigidbody2D.GetRelativeVector_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref relativeVector, out ret);
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x00009F74 File Offset: 0x00008174
		public void GetPointVelocity_Injected(ref Vector2 point, out Vector2 ret)
		{
			Rigidbody2D.GetPointVelocity_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref point, out ret);
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x00009F8E File Offset: 0x0000818E
		public void GetRelativePointVelocity_Injected(ref Vector2 relativePoint, out Vector2 ret)
		{
			Rigidbody2D.GetRelativePointVelocity_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref relativePoint, out ret);
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x00009FA8 File Offset: 0x000081A8
		public int OverlapColliderArray_Internal_Injected(ref ContactFilter2D contactFilter, Il2CppReferenceArray<Collider2D> results)
		{
			return Rigidbody2D.OverlapColliderArray_Internal_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref contactFilter, IL2CPP.Il2CppObjectBaseToPtr(results));
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x00009FC7 File Offset: 0x000081C7
		public int OverlapColliderList_Internal_Injected(ref ContactFilter2D contactFilter, List<Collider2D> results)
		{
			return Rigidbody2D.OverlapColliderList_Internal_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref contactFilter, IL2CPP.Il2CppObjectBaseToPtr(results));
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x00009FE6 File Offset: 0x000081E6
		public int CastArray_Internal_Injected(ref Vector2 direction, float distance, Il2CppStructArray<RaycastHit2D> results)
		{
			return Rigidbody2D.CastArray_Internal_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref direction, distance, IL2CPP.Il2CppObjectBaseToPtr(results));
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x0000A009 File Offset: 0x00008209
		public int CastList_Internal_Injected(ref Vector2 direction, float distance, List<RaycastHit2D> results)
		{
			return Rigidbody2D.CastList_Internal_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref direction, distance, IL2CPP.Il2CppObjectBaseToPtr(results));
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x0000A02C File Offset: 0x0000822C
		public int CastFilteredArray_Internal_Injected(ref Vector2 direction, float distance, ref ContactFilter2D contactFilter, Il2CppStructArray<RaycastHit2D> results)
		{
			return Rigidbody2D.CastFilteredArray_Internal_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref direction, distance, ref contactFilter, IL2CPP.Il2CppObjectBaseToPtr(results));
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x0000A053 File Offset: 0x00008253
		public int CastFilteredList_Internal_Injected(ref Vector2 direction, float distance, ref ContactFilter2D contactFilter, List<RaycastHit2D> results)
		{
			return Rigidbody2D.CastFilteredList_Internal_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref direction, distance, ref contactFilter, IL2CPP.Il2CppObjectBaseToPtr(results));
		}

		// Token: 0x040000F1 RID: 241
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040000F2 RID: 242
		private static readonly Rigidbody2D.get_rotationDelegate get_rotationDelegateField;

		// Token: 0x040000F3 RID: 243
		private static readonly Rigidbody2D.set_rotationDelegate set_rotationDelegateField;

		// Token: 0x040000F4 RID: 244
		private static readonly Rigidbody2D.SetRotation_AngleDelegate SetRotation_AngleDelegateField;

		// Token: 0x040000F5 RID: 245
		private static readonly Rigidbody2D.MoveRotation_AngleDelegate MoveRotation_AngleDelegateField;

		// Token: 0x040000F6 RID: 246
		private static readonly Rigidbody2D.get_angularVelocityDelegate get_angularVelocityDelegateField;

		// Token: 0x040000F7 RID: 247
		private static readonly Rigidbody2D.set_angularVelocityDelegate set_angularVelocityDelegateField;

		// Token: 0x040000F8 RID: 248
		private static readonly Rigidbody2D.get_useAutoMassDelegate get_useAutoMassDelegateField;

		// Token: 0x040000F9 RID: 249
		private static readonly Rigidbody2D.set_useAutoMassDelegate set_useAutoMassDelegateField;

		// Token: 0x040000FA RID: 250
		private static readonly Rigidbody2D.get_massDelegate get_massDelegateField;

		// Token: 0x040000FB RID: 251
		private static readonly Rigidbody2D.set_massDelegate set_massDelegateField;

		// Token: 0x040000FC RID: 252
		private static readonly Rigidbody2D.get_sharedMaterialDelegate get_sharedMaterialDelegateField;

		// Token: 0x040000FD RID: 253
		private static readonly Rigidbody2D.set_sharedMaterialDelegate set_sharedMaterialDelegateField;

		// Token: 0x040000FE RID: 254
		private static readonly Rigidbody2D.get_inertiaDelegate get_inertiaDelegateField;

		// Token: 0x040000FF RID: 255
		private static readonly Rigidbody2D.set_inertiaDelegate set_inertiaDelegateField;

		// Token: 0x04000100 RID: 256
		private static readonly Rigidbody2D.get_dragDelegate get_dragDelegateField;

		// Token: 0x04000101 RID: 257
		private static readonly Rigidbody2D.set_dragDelegate set_dragDelegateField;

		// Token: 0x04000102 RID: 258
		private static readonly Rigidbody2D.get_angularDragDelegate get_angularDragDelegateField;

		// Token: 0x04000103 RID: 259
		private static readonly Rigidbody2D.set_angularDragDelegate set_angularDragDelegateField;

		// Token: 0x04000104 RID: 260
		private static readonly Rigidbody2D.get_gravityScaleDelegate get_gravityScaleDelegateField;

		// Token: 0x04000105 RID: 261
		private static readonly Rigidbody2D.set_gravityScaleDelegate set_gravityScaleDelegateField;

		// Token: 0x04000106 RID: 262
		private static readonly Rigidbody2D.get_bodyTypeDelegate get_bodyTypeDelegateField;

		// Token: 0x04000107 RID: 263
		private static readonly Rigidbody2D.set_bodyTypeDelegate set_bodyTypeDelegateField;

		// Token: 0x04000108 RID: 264
		private static readonly Rigidbody2D.SetDragBehaviourDelegate SetDragBehaviourDelegateField;

		// Token: 0x04000109 RID: 265
		private static readonly Rigidbody2D.get_useFullKinematicContactsDelegate get_useFullKinematicContactsDelegateField;

		// Token: 0x0400010A RID: 266
		private static readonly Rigidbody2D.set_useFullKinematicContactsDelegate set_useFullKinematicContactsDelegateField;

		// Token: 0x0400010B RID: 267
		private static readonly Rigidbody2D.get_fixedAngleDelegate get_fixedAngleDelegateField;

		// Token: 0x0400010C RID: 268
		private static readonly Rigidbody2D.set_fixedAngleDelegate set_fixedAngleDelegateField;

		// Token: 0x0400010D RID: 269
		private static readonly Rigidbody2D.get_freezeRotationDelegate get_freezeRotationDelegateField;

		// Token: 0x0400010E RID: 270
		private static readonly Rigidbody2D.set_freezeRotationDelegate set_freezeRotationDelegateField;

		// Token: 0x0400010F RID: 271
		private static readonly Rigidbody2D.get_constraintsDelegate get_constraintsDelegateField;

		// Token: 0x04000110 RID: 272
		private static readonly Rigidbody2D.set_constraintsDelegate set_constraintsDelegateField;

		// Token: 0x04000111 RID: 273
		private static readonly Rigidbody2D.IsSleepingDelegate IsSleepingDelegateField;

		// Token: 0x04000112 RID: 274
		private static readonly Rigidbody2D.IsAwakeDelegate IsAwakeDelegateField;

		// Token: 0x04000113 RID: 275
		private static readonly Rigidbody2D.SleepDelegate SleepDelegateField;

		// Token: 0x04000114 RID: 276
		private static readonly Rigidbody2D.WakeUpDelegate WakeUpDelegateField;

		// Token: 0x04000115 RID: 277
		private static readonly Rigidbody2D.get_simulatedDelegate get_simulatedDelegateField;

		// Token: 0x04000116 RID: 278
		private static readonly Rigidbody2D.set_simulatedDelegate set_simulatedDelegateField;

		// Token: 0x04000117 RID: 279
		private static readonly Rigidbody2D.get_interpolationDelegate get_interpolationDelegateField;

		// Token: 0x04000118 RID: 280
		private static readonly Rigidbody2D.set_interpolationDelegate set_interpolationDelegateField;

		// Token: 0x04000119 RID: 281
		private static readonly Rigidbody2D.get_sleepModeDelegate get_sleepModeDelegateField;

		// Token: 0x0400011A RID: 282
		private static readonly Rigidbody2D.set_sleepModeDelegate set_sleepModeDelegateField;

		// Token: 0x0400011B RID: 283
		private static readonly Rigidbody2D.get_collisionDetectionModeDelegate get_collisionDetectionModeDelegateField;

		// Token: 0x0400011C RID: 284
		private static readonly Rigidbody2D.set_collisionDetectionModeDelegate set_collisionDetectionModeDelegateField;

		// Token: 0x0400011D RID: 285
		private static readonly Rigidbody2D.get_attachedColliderCountDelegate get_attachedColliderCountDelegateField;

		// Token: 0x0400011E RID: 286
		private static readonly Rigidbody2D.IsTouchingDelegate IsTouchingDelegateField;

		// Token: 0x0400011F RID: 287
		private static readonly Rigidbody2D.IsTouchingLayersDelegate IsTouchingLayersDelegateField;

		// Token: 0x04000120 RID: 288
		private static readonly Rigidbody2D.AddTorqueDelegate AddTorqueDelegateField;

		// Token: 0x04000121 RID: 289
		private static readonly Rigidbody2D.GetAttachedCollidersArray_InternalDelegate GetAttachedCollidersArray_InternalDelegateField;

		// Token: 0x04000122 RID: 290
		private static readonly Rigidbody2D.GetAttachedCollidersList_InternalDelegate GetAttachedCollidersList_InternalDelegateField;

		// Token: 0x04000123 RID: 291
		private static readonly Rigidbody2D.get_position_InjectedDelegate get_position_InjectedDelegateField;

		// Token: 0x04000124 RID: 292
		private static readonly Rigidbody2D.set_position_InjectedDelegate set_position_InjectedDelegateField;

		// Token: 0x04000125 RID: 293
		private static readonly Rigidbody2D.SetRotation_Quaternion_InjectedDelegate SetRotation_Quaternion_InjectedDelegateField;

		// Token: 0x04000126 RID: 294
		private static readonly Rigidbody2D.MovePosition_InjectedDelegate MovePosition_InjectedDelegateField;

		// Token: 0x04000127 RID: 295
		private static readonly Rigidbody2D.MoveRotation_Quaternion_InjectedDelegate MoveRotation_Quaternion_InjectedDelegateField;

		// Token: 0x04000128 RID: 296
		private static readonly Rigidbody2D.get_velocity_InjectedDelegate get_velocity_InjectedDelegateField;

		// Token: 0x04000129 RID: 297
		private static readonly Rigidbody2D.set_velocity_InjectedDelegate set_velocity_InjectedDelegateField;

		// Token: 0x0400012A RID: 298
		private static readonly Rigidbody2D.get_centerOfMass_InjectedDelegate get_centerOfMass_InjectedDelegateField;

		// Token: 0x0400012B RID: 299
		private static readonly Rigidbody2D.set_centerOfMass_InjectedDelegate set_centerOfMass_InjectedDelegateField;

		// Token: 0x0400012C RID: 300
		private static readonly Rigidbody2D.get_worldCenterOfMass_InjectedDelegate get_worldCenterOfMass_InjectedDelegateField;

		// Token: 0x0400012D RID: 301
		private static readonly Rigidbody2D.IsTouching_OtherColliderWithFilter_Internal_InjectedDelegate IsTouching_OtherColliderWithFilter_Internal_InjectedDelegateField;

		// Token: 0x0400012E RID: 302
		private static readonly Rigidbody2D.IsTouching_AnyColliderWithFilter_Internal_InjectedDelegate IsTouching_AnyColliderWithFilter_Internal_InjectedDelegateField;

		// Token: 0x0400012F RID: 303
		private static readonly Rigidbody2D.OverlapPoint_InjectedDelegate OverlapPoint_InjectedDelegateField;

		// Token: 0x04000130 RID: 304
		private static readonly Rigidbody2D.Distance_Internal_InjectedDelegate Distance_Internal_InjectedDelegateField;

		// Token: 0x04000131 RID: 305
		private static readonly Rigidbody2D.AddForce_InjectedDelegate AddForce_InjectedDelegateField;

		// Token: 0x04000132 RID: 306
		private static readonly Rigidbody2D.AddRelativeForce_InjectedDelegate AddRelativeForce_InjectedDelegateField;

		// Token: 0x04000133 RID: 307
		private static readonly Rigidbody2D.AddForceAtPosition_InjectedDelegate AddForceAtPosition_InjectedDelegateField;

		// Token: 0x04000134 RID: 308
		private static readonly Rigidbody2D.GetPoint_InjectedDelegate GetPoint_InjectedDelegateField;

		// Token: 0x04000135 RID: 309
		private static readonly Rigidbody2D.GetRelativePoint_InjectedDelegate GetRelativePoint_InjectedDelegateField;

		// Token: 0x04000136 RID: 310
		private static readonly Rigidbody2D.GetVector_InjectedDelegate GetVector_InjectedDelegateField;

		// Token: 0x04000137 RID: 311
		private static readonly Rigidbody2D.GetRelativeVector_InjectedDelegate GetRelativeVector_InjectedDelegateField;

		// Token: 0x04000138 RID: 312
		private static readonly Rigidbody2D.GetPointVelocity_InjectedDelegate GetPointVelocity_InjectedDelegateField;

		// Token: 0x04000139 RID: 313
		private static readonly Rigidbody2D.GetRelativePointVelocity_InjectedDelegate GetRelativePointVelocity_InjectedDelegateField;

		// Token: 0x0400013A RID: 314
		private static readonly Rigidbody2D.OverlapColliderArray_Internal_InjectedDelegate OverlapColliderArray_Internal_InjectedDelegateField;

		// Token: 0x0400013B RID: 315
		private static readonly Rigidbody2D.OverlapColliderList_Internal_InjectedDelegate OverlapColliderList_Internal_InjectedDelegateField;

		// Token: 0x0400013C RID: 316
		private static readonly Rigidbody2D.CastArray_Internal_InjectedDelegate CastArray_Internal_InjectedDelegateField;

		// Token: 0x0400013D RID: 317
		private static readonly Rigidbody2D.CastList_Internal_InjectedDelegate CastList_Internal_InjectedDelegateField;

		// Token: 0x0400013E RID: 318
		private static readonly Rigidbody2D.CastFilteredArray_Internal_InjectedDelegate CastFilteredArray_Internal_InjectedDelegateField;

		// Token: 0x0400013F RID: 319
		private static readonly Rigidbody2D.CastFilteredList_Internal_InjectedDelegate CastFilteredList_Internal_InjectedDelegateField;

		// Token: 0x02000085 RID: 133
		// (Invoke) Token: 0x060003BA RID: 954
		private delegate float get_rotationDelegate(IntPtr @this);

		// Token: 0x02000086 RID: 134
		// (Invoke) Token: 0x060003BC RID: 956
		private delegate void set_rotationDelegate(IntPtr @this, float value);

		// Token: 0x02000087 RID: 135
		// (Invoke) Token: 0x060003BE RID: 958
		private delegate void SetRotation_AngleDelegate(IntPtr @this, float angle);

		// Token: 0x02000088 RID: 136
		// (Invoke) Token: 0x060003C0 RID: 960
		private delegate void MoveRotation_AngleDelegate(IntPtr @this, float angle);

		// Token: 0x02000089 RID: 137
		// (Invoke) Token: 0x060003C2 RID: 962
		private delegate float get_angularVelocityDelegate(IntPtr @this);

		// Token: 0x0200008A RID: 138
		// (Invoke) Token: 0x060003C4 RID: 964
		private delegate void set_angularVelocityDelegate(IntPtr @this, float value);

		// Token: 0x0200008B RID: 139
		// (Invoke) Token: 0x060003C6 RID: 966
		private delegate bool get_useAutoMassDelegate(IntPtr @this);

		// Token: 0x0200008C RID: 140
		// (Invoke) Token: 0x060003C8 RID: 968
		private delegate void set_useAutoMassDelegate(IntPtr @this, bool value);

		// Token: 0x0200008D RID: 141
		// (Invoke) Token: 0x060003CA RID: 970
		private delegate float get_massDelegate(IntPtr @this);

		// Token: 0x0200008E RID: 142
		// (Invoke) Token: 0x060003CC RID: 972
		private delegate void set_massDelegate(IntPtr @this, float value);

		// Token: 0x0200008F RID: 143
		// (Invoke) Token: 0x060003CE RID: 974
		private delegate IntPtr get_sharedMaterialDelegate(IntPtr @this);

		// Token: 0x02000090 RID: 144
		// (Invoke) Token: 0x060003D0 RID: 976
		private delegate void set_sharedMaterialDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000091 RID: 145
		// (Invoke) Token: 0x060003D2 RID: 978
		private delegate float get_inertiaDelegate(IntPtr @this);

		// Token: 0x02000092 RID: 146
		// (Invoke) Token: 0x060003D4 RID: 980
		private delegate void set_inertiaDelegate(IntPtr @this, float value);

		// Token: 0x02000093 RID: 147
		// (Invoke) Token: 0x060003D6 RID: 982
		private delegate float get_dragDelegate(IntPtr @this);

		// Token: 0x02000094 RID: 148
		// (Invoke) Token: 0x060003D8 RID: 984
		private delegate void set_dragDelegate(IntPtr @this, float value);

		// Token: 0x02000095 RID: 149
		// (Invoke) Token: 0x060003DA RID: 986
		private delegate float get_angularDragDelegate(IntPtr @this);

		// Token: 0x02000096 RID: 150
		// (Invoke) Token: 0x060003DC RID: 988
		private delegate void set_angularDragDelegate(IntPtr @this, float value);

		// Token: 0x02000097 RID: 151
		// (Invoke) Token: 0x060003DE RID: 990
		private delegate float get_gravityScaleDelegate(IntPtr @this);

		// Token: 0x02000098 RID: 152
		// (Invoke) Token: 0x060003E0 RID: 992
		private delegate void set_gravityScaleDelegate(IntPtr @this, float value);

		// Token: 0x02000099 RID: 153
		// (Invoke) Token: 0x060003E2 RID: 994
		private delegate RigidbodyType2D get_bodyTypeDelegate(IntPtr @this);

		// Token: 0x0200009A RID: 154
		// (Invoke) Token: 0x060003E4 RID: 996
		private delegate void set_bodyTypeDelegate(IntPtr @this, RigidbodyType2D value);

		// Token: 0x0200009B RID: 155
		// (Invoke) Token: 0x060003E6 RID: 998
		private delegate void SetDragBehaviourDelegate(IntPtr @this, bool dragged);

		// Token: 0x0200009C RID: 156
		// (Invoke) Token: 0x060003E8 RID: 1000
		private delegate bool get_useFullKinematicContactsDelegate(IntPtr @this);

		// Token: 0x0200009D RID: 157
		// (Invoke) Token: 0x060003EA RID: 1002
		private delegate void set_useFullKinematicContactsDelegate(IntPtr @this, bool value);

		// Token: 0x0200009E RID: 158
		// (Invoke) Token: 0x060003EC RID: 1004
		private delegate bool get_fixedAngleDelegate(IntPtr @this);

		// Token: 0x0200009F RID: 159
		// (Invoke) Token: 0x060003EE RID: 1006
		private delegate void set_fixedAngleDelegate(IntPtr @this, bool value);

		// Token: 0x020000A0 RID: 160
		// (Invoke) Token: 0x060003F0 RID: 1008
		private delegate bool get_freezeRotationDelegate(IntPtr @this);

		// Token: 0x020000A1 RID: 161
		// (Invoke) Token: 0x060003F2 RID: 1010
		private delegate void set_freezeRotationDelegate(IntPtr @this, bool value);

		// Token: 0x020000A2 RID: 162
		// (Invoke) Token: 0x060003F4 RID: 1012
		private delegate RigidbodyConstraints2D get_constraintsDelegate(IntPtr @this);

		// Token: 0x020000A3 RID: 163
		// (Invoke) Token: 0x060003F6 RID: 1014
		private delegate void set_constraintsDelegate(IntPtr @this, RigidbodyConstraints2D value);

		// Token: 0x020000A4 RID: 164
		// (Invoke) Token: 0x060003F8 RID: 1016
		private delegate bool IsSleepingDelegate(IntPtr @this);

		// Token: 0x020000A5 RID: 165
		// (Invoke) Token: 0x060003FA RID: 1018
		private delegate bool IsAwakeDelegate(IntPtr @this);

		// Token: 0x020000A6 RID: 166
		// (Invoke) Token: 0x060003FC RID: 1020
		private delegate void SleepDelegate(IntPtr @this);

		// Token: 0x020000A7 RID: 167
		// (Invoke) Token: 0x060003FE RID: 1022
		private delegate void WakeUpDelegate(IntPtr @this);

		// Token: 0x020000A8 RID: 168
		// (Invoke) Token: 0x06000400 RID: 1024
		private delegate bool get_simulatedDelegate(IntPtr @this);

		// Token: 0x020000A9 RID: 169
		// (Invoke) Token: 0x06000402 RID: 1026
		private delegate void set_simulatedDelegate(IntPtr @this, bool value);

		// Token: 0x020000AA RID: 170
		// (Invoke) Token: 0x06000404 RID: 1028
		private delegate RigidbodyInterpolation2D get_interpolationDelegate(IntPtr @this);

		// Token: 0x020000AB RID: 171
		// (Invoke) Token: 0x06000406 RID: 1030
		private delegate void set_interpolationDelegate(IntPtr @this, RigidbodyInterpolation2D value);

		// Token: 0x020000AC RID: 172
		// (Invoke) Token: 0x06000408 RID: 1032
		private delegate RigidbodySleepMode2D get_sleepModeDelegate(IntPtr @this);

		// Token: 0x020000AD RID: 173
		// (Invoke) Token: 0x0600040A RID: 1034
		private delegate void set_sleepModeDelegate(IntPtr @this, RigidbodySleepMode2D value);

		// Token: 0x020000AE RID: 174
		// (Invoke) Token: 0x0600040C RID: 1036
		private delegate CollisionDetectionMode2D get_collisionDetectionModeDelegate(IntPtr @this);

		// Token: 0x020000AF RID: 175
		// (Invoke) Token: 0x0600040E RID: 1038
		private delegate void set_collisionDetectionModeDelegate(IntPtr @this, CollisionDetectionMode2D value);

		// Token: 0x020000B0 RID: 176
		// (Invoke) Token: 0x06000410 RID: 1040
		private delegate int get_attachedColliderCountDelegate(IntPtr @this);

		// Token: 0x020000B1 RID: 177
		// (Invoke) Token: 0x06000412 RID: 1042
		private delegate bool IsTouchingDelegate(IntPtr @this, IntPtr collider);

		// Token: 0x020000B2 RID: 178
		// (Invoke) Token: 0x06000414 RID: 1044
		private delegate bool IsTouchingLayersDelegate(IntPtr @this, int layerMask);

		// Token: 0x020000B3 RID: 179
		// (Invoke) Token: 0x06000416 RID: 1046
		private delegate void AddTorqueDelegate(IntPtr @this, float torque, ForceMode2D mode);

		// Token: 0x020000B4 RID: 180
		// (Invoke) Token: 0x06000418 RID: 1048
		private delegate int GetAttachedCollidersArray_InternalDelegate(IntPtr @this, IntPtr results);

		// Token: 0x020000B5 RID: 181
		// (Invoke) Token: 0x0600041A RID: 1050
		private delegate int GetAttachedCollidersList_InternalDelegate(IntPtr @this, IntPtr results);

		// Token: 0x020000B6 RID: 182
		// (Invoke) Token: 0x0600041C RID: 1052
		private delegate void get_position_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020000B7 RID: 183
		// (Invoke) Token: 0x0600041E RID: 1054
		private delegate void set_position_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020000B8 RID: 184
		// (Invoke) Token: 0x06000420 RID: 1056
		private delegate void SetRotation_Quaternion_InjectedDelegate(IntPtr @this, IntPtr rotation);

		// Token: 0x020000B9 RID: 185
		// (Invoke) Token: 0x06000422 RID: 1058
		private delegate void MovePosition_InjectedDelegate(IntPtr @this, IntPtr position);

		// Token: 0x020000BA RID: 186
		// (Invoke) Token: 0x06000424 RID: 1060
		private delegate void MoveRotation_Quaternion_InjectedDelegate(IntPtr @this, IntPtr rotation);

		// Token: 0x020000BB RID: 187
		// (Invoke) Token: 0x06000426 RID: 1062
		private delegate void get_velocity_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020000BC RID: 188
		// (Invoke) Token: 0x06000428 RID: 1064
		private delegate void set_velocity_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020000BD RID: 189
		// (Invoke) Token: 0x0600042A RID: 1066
		private delegate void get_centerOfMass_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020000BE RID: 190
		// (Invoke) Token: 0x0600042C RID: 1068
		private delegate void set_centerOfMass_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020000BF RID: 191
		// (Invoke) Token: 0x0600042E RID: 1070
		private delegate void get_worldCenterOfMass_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020000C0 RID: 192
		// (Invoke) Token: 0x06000430 RID: 1072
		private delegate bool IsTouching_OtherColliderWithFilter_Internal_InjectedDelegate(IntPtr @this, IntPtr collider, IntPtr contactFilter);

		// Token: 0x020000C1 RID: 193
		// (Invoke) Token: 0x06000432 RID: 1074
		private delegate bool IsTouching_AnyColliderWithFilter_Internal_InjectedDelegate(IntPtr @this, IntPtr contactFilter);

		// Token: 0x020000C2 RID: 194
		// (Invoke) Token: 0x06000434 RID: 1076
		private delegate bool OverlapPoint_InjectedDelegate(IntPtr @this, IntPtr point);

		// Token: 0x020000C3 RID: 195
		// (Invoke) Token: 0x06000436 RID: 1078
		private delegate void Distance_Internal_InjectedDelegate(IntPtr @this, IntPtr collider, [Out] IntPtr ret);

		// Token: 0x020000C4 RID: 196
		// (Invoke) Token: 0x06000438 RID: 1080
		private delegate void AddForce_InjectedDelegate(IntPtr @this, IntPtr force, ForceMode2D mode);

		// Token: 0x020000C5 RID: 197
		// (Invoke) Token: 0x0600043A RID: 1082
		private delegate void AddRelativeForce_InjectedDelegate(IntPtr @this, IntPtr relativeForce, ForceMode2D mode);

		// Token: 0x020000C6 RID: 198
		// (Invoke) Token: 0x0600043C RID: 1084
		private delegate void AddForceAtPosition_InjectedDelegate(IntPtr @this, IntPtr force, IntPtr position, ForceMode2D mode);

		// Token: 0x020000C7 RID: 199
		// (Invoke) Token: 0x0600043E RID: 1086
		private delegate void GetPoint_InjectedDelegate(IntPtr @this, IntPtr point, [Out] IntPtr ret);

		// Token: 0x020000C8 RID: 200
		// (Invoke) Token: 0x06000440 RID: 1088
		private delegate void GetRelativePoint_InjectedDelegate(IntPtr @this, IntPtr relativePoint, [Out] IntPtr ret);

		// Token: 0x020000C9 RID: 201
		// (Invoke) Token: 0x06000442 RID: 1090
		private delegate void GetVector_InjectedDelegate(IntPtr @this, IntPtr vector, [Out] IntPtr ret);

		// Token: 0x020000CA RID: 202
		// (Invoke) Token: 0x06000444 RID: 1092
		private delegate void GetRelativeVector_InjectedDelegate(IntPtr @this, IntPtr relativeVector, [Out] IntPtr ret);

		// Token: 0x020000CB RID: 203
		// (Invoke) Token: 0x06000446 RID: 1094
		private delegate void GetPointVelocity_InjectedDelegate(IntPtr @this, IntPtr point, [Out] IntPtr ret);

		// Token: 0x020000CC RID: 204
		// (Invoke) Token: 0x06000448 RID: 1096
		private delegate void GetRelativePointVelocity_InjectedDelegate(IntPtr @this, IntPtr relativePoint, [Out] IntPtr ret);

		// Token: 0x020000CD RID: 205
		// (Invoke) Token: 0x0600044A RID: 1098
		private delegate int OverlapColliderArray_Internal_InjectedDelegate(IntPtr @this, IntPtr contactFilter, IntPtr results);

		// Token: 0x020000CE RID: 206
		// (Invoke) Token: 0x0600044C RID: 1100
		private delegate int OverlapColliderList_Internal_InjectedDelegate(IntPtr @this, IntPtr contactFilter, IntPtr results);

		// Token: 0x020000CF RID: 207
		// (Invoke) Token: 0x0600044E RID: 1102
		private delegate int CastArray_Internal_InjectedDelegate(IntPtr @this, IntPtr direction, float distance, IntPtr results);

		// Token: 0x020000D0 RID: 208
		// (Invoke) Token: 0x06000450 RID: 1104
		private delegate int CastList_Internal_InjectedDelegate(IntPtr @this, IntPtr direction, float distance, IntPtr results);

		// Token: 0x020000D1 RID: 209
		// (Invoke) Token: 0x06000452 RID: 1106
		private delegate int CastFilteredArray_Internal_InjectedDelegate(IntPtr @this, IntPtr direction, float distance, IntPtr contactFilter, IntPtr results);

		// Token: 0x020000D2 RID: 210
		// (Invoke) Token: 0x06000454 RID: 1108
		private delegate int CastFilteredList_Internal_InjectedDelegate(IntPtr @this, IntPtr direction, float distance, IntPtr contactFilter, IntPtr results);
	}
}
