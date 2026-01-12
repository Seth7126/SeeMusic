using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine
{
	// Token: 0x02000045 RID: 69
	public class Rigidbody : Component
	{
		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060001EE RID: 494 RVA: 0x00006D04 File Offset: 0x00004F04
		// (set) Token: 0x060001D7 RID: 471 RVA: 0x00006480 File Offset: 0x00004680
		public unsafe Vector3 velocity
		{
			get
			{
				Vector3 vector;
				this.get_velocity_Injected(out vector);
				return vector;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1175644, RefRangeEnd = 1175646, XrefRangeStart = 1175642, XrefRangeEnd = 1175644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Rigidbody.NativeMethodInfoPtr_set_velocity_Public_set_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060001EF RID: 495 RVA: 0x00006D1C File Offset: 0x00004F1C
		// (set) Token: 0x060001D8 RID: 472 RVA: 0x000064D4 File Offset: 0x000046D4
		public unsafe Vector3 angularVelocity
		{
			get
			{
				Vector3 vector;
				this.get_angularVelocity_Injected(out vector);
				return vector;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1175648, RefRangeEnd = 1175649, XrefRangeStart = 1175646, XrefRangeEnd = 1175648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Rigidbody.NativeMethodInfoPtr_set_angularVelocity_Public_set_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060001F7 RID: 503 RVA: 0x00006DC0 File Offset: 0x00004FC0
		// (set) Token: 0x060001D9 RID: 473 RVA: 0x00006528 File Offset: 0x00004728
		public unsafe bool useGravity
		{
			get
			{
				return Rigidbody.get_useGravityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1175651, RefRangeEnd = 1175653, XrefRangeStart = 1175649, XrefRangeEnd = 1175651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Rigidbody.NativeMethodInfoPtr_set_useGravity_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600020D RID: 525 RVA: 0x00006F5C File Offset: 0x0000515C
		// (set) Token: 0x060001DA RID: 474 RVA: 0x0000657C File Offset: 0x0000477C
		public unsafe Quaternion rotation
		{
			get
			{
				Quaternion quaternion;
				this.get_rotation_Injected(out quaternion);
				return quaternion;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1175655, RefRangeEnd = 1175656, XrefRangeStart = 1175653, XrefRangeEnd = 1175655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Rigidbody.NativeMethodInfoPtr_set_rotation_Public_set_Void_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060001DB RID: 475 RVA: 0x000065D0 File Offset: 0x000047D0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1175658, RefRangeEnd = 1175662, XrefRangeStart = 1175656, XrefRangeEnd = 1175658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddForce(Vector3 force, ForceMode mode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref force;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Rigidbody.NativeMethodInfoPtr_AddForce_Public_Void_Vector3_ForceMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001DC RID: 476 RVA: 0x00006638 File Offset: 0x00004838
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Rigidbody()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Rigidbody>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Rigidbody.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001DD RID: 477 RVA: 0x00006684 File Offset: 0x00004884
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175662, XrefRangeEnd = 1175664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void set_velocity_Injected(ref Vector3 value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Rigidbody.NativeMethodInfoPtr_set_velocity_Injected_Private_Void_byref_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001DE RID: 478 RVA: 0x000066DC File Offset: 0x000048DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175664, XrefRangeEnd = 1175666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void set_angularVelocity_Injected(ref Vector3 value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Rigidbody.NativeMethodInfoPtr_set_angularVelocity_Injected_Private_Void_byref_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00006734 File Offset: 0x00004934
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175666, XrefRangeEnd = 1175668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void set_rotation_Injected(ref Quaternion value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Rigidbody.NativeMethodInfoPtr_set_rotation_Injected_Private_Void_byref_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x0000678C File Offset: 0x0000498C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175668, XrefRangeEnd = 1175670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddForce_Injected(ref Vector3 force, ForceMode mode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &force;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Rigidbody.NativeMethodInfoPtr_AddForce_Injected_Private_Void_byref_Vector3_ForceMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x000067F4 File Offset: 0x000049F4
		// Note: this type is marked as 'beforefieldinit'.
		static Rigidbody()
		{
			Il2CppClassPointerStore<Rigidbody>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.PhysicsModule.dll", "UnityEngine", "Rigidbody");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Rigidbody>.NativeClassPtr);
			Rigidbody.NativeMethodInfoPtr_set_velocity_Public_set_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Rigidbody>.NativeClassPtr, 100663341);
			Rigidbody.NativeMethodInfoPtr_set_angularVelocity_Public_set_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Rigidbody>.NativeClassPtr, 100663342);
			Rigidbody.NativeMethodInfoPtr_set_useGravity_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Rigidbody>.NativeClassPtr, 100663343);
			Rigidbody.NativeMethodInfoPtr_set_rotation_Public_set_Void_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Rigidbody>.NativeClassPtr, 100663344);
			Rigidbody.NativeMethodInfoPtr_AddForce_Public_Void_Vector3_ForceMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Rigidbody>.NativeClassPtr, 100663345);
			Rigidbody.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Rigidbody>.NativeClassPtr, 100663346);
			Rigidbody.NativeMethodInfoPtr_set_velocity_Injected_Private_Void_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Rigidbody>.NativeClassPtr, 100663347);
			Rigidbody.NativeMethodInfoPtr_set_angularVelocity_Injected_Private_Void_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Rigidbody>.NativeClassPtr, 100663348);
			Rigidbody.NativeMethodInfoPtr_set_rotation_Injected_Private_Void_byref_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Rigidbody>.NativeClassPtr, 100663349);
			Rigidbody.NativeMethodInfoPtr_AddForce_Injected_Private_Void_byref_Vector3_ForceMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Rigidbody>.NativeClassPtr, 100663350);
			Rigidbody.get_dragDelegateField = IL2CPP.ResolveICall<Rigidbody.get_dragDelegate>("UnityEngine.Rigidbody::get_drag");
			Rigidbody.set_dragDelegateField = IL2CPP.ResolveICall<Rigidbody.set_dragDelegate>("UnityEngine.Rigidbody::set_drag");
			Rigidbody.get_angularDragDelegateField = IL2CPP.ResolveICall<Rigidbody.get_angularDragDelegate>("UnityEngine.Rigidbody::get_angularDrag");
			Rigidbody.set_angularDragDelegateField = IL2CPP.ResolveICall<Rigidbody.set_angularDragDelegate>("UnityEngine.Rigidbody::set_angularDrag");
			Rigidbody.get_massDelegateField = IL2CPP.ResolveICall<Rigidbody.get_massDelegate>("UnityEngine.Rigidbody::get_mass");
			Rigidbody.set_massDelegateField = IL2CPP.ResolveICall<Rigidbody.set_massDelegate>("UnityEngine.Rigidbody::set_mass");
			Rigidbody.SetDensityDelegateField = IL2CPP.ResolveICall<Rigidbody.SetDensityDelegate>("UnityEngine.Rigidbody::SetDensity");
			Rigidbody.get_useGravityDelegateField = IL2CPP.ResolveICall<Rigidbody.get_useGravityDelegate>("UnityEngine.Rigidbody::get_useGravity");
			Rigidbody.get_maxDepenetrationVelocityDelegateField = IL2CPP.ResolveICall<Rigidbody.get_maxDepenetrationVelocityDelegate>("UnityEngine.Rigidbody::get_maxDepenetrationVelocity");
			Rigidbody.set_maxDepenetrationVelocityDelegateField = IL2CPP.ResolveICall<Rigidbody.set_maxDepenetrationVelocityDelegate>("UnityEngine.Rigidbody::set_maxDepenetrationVelocity");
			Rigidbody.get_isKinematicDelegateField = IL2CPP.ResolveICall<Rigidbody.get_isKinematicDelegate>("UnityEngine.Rigidbody::get_isKinematic");
			Rigidbody.set_isKinematicDelegateField = IL2CPP.ResolveICall<Rigidbody.set_isKinematicDelegate>("UnityEngine.Rigidbody::set_isKinematic");
			Rigidbody.get_freezeRotationDelegateField = IL2CPP.ResolveICall<Rigidbody.get_freezeRotationDelegate>("UnityEngine.Rigidbody::get_freezeRotation");
			Rigidbody.set_freezeRotationDelegateField = IL2CPP.ResolveICall<Rigidbody.set_freezeRotationDelegate>("UnityEngine.Rigidbody::set_freezeRotation");
			Rigidbody.get_constraintsDelegateField = IL2CPP.ResolveICall<Rigidbody.get_constraintsDelegate>("UnityEngine.Rigidbody::get_constraints");
			Rigidbody.set_constraintsDelegateField = IL2CPP.ResolveICall<Rigidbody.set_constraintsDelegate>("UnityEngine.Rigidbody::set_constraints");
			Rigidbody.get_collisionDetectionModeDelegateField = IL2CPP.ResolveICall<Rigidbody.get_collisionDetectionModeDelegate>("UnityEngine.Rigidbody::get_collisionDetectionMode");
			Rigidbody.set_collisionDetectionModeDelegateField = IL2CPP.ResolveICall<Rigidbody.set_collisionDetectionModeDelegate>("UnityEngine.Rigidbody::set_collisionDetectionMode");
			Rigidbody.get_detectCollisionsDelegateField = IL2CPP.ResolveICall<Rigidbody.get_detectCollisionsDelegate>("UnityEngine.Rigidbody::get_detectCollisions");
			Rigidbody.set_detectCollisionsDelegateField = IL2CPP.ResolveICall<Rigidbody.set_detectCollisionsDelegate>("UnityEngine.Rigidbody::set_detectCollisions");
			Rigidbody.get_interpolationDelegateField = IL2CPP.ResolveICall<Rigidbody.get_interpolationDelegate>("UnityEngine.Rigidbody::get_interpolation");
			Rigidbody.set_interpolationDelegateField = IL2CPP.ResolveICall<Rigidbody.set_interpolationDelegate>("UnityEngine.Rigidbody::set_interpolation");
			Rigidbody.get_solverIterationsDelegateField = IL2CPP.ResolveICall<Rigidbody.get_solverIterationsDelegate>("UnityEngine.Rigidbody::get_solverIterations");
			Rigidbody.set_solverIterationsDelegateField = IL2CPP.ResolveICall<Rigidbody.set_solverIterationsDelegate>("UnityEngine.Rigidbody::set_solverIterations");
			Rigidbody.get_sleepThresholdDelegateField = IL2CPP.ResolveICall<Rigidbody.get_sleepThresholdDelegate>("UnityEngine.Rigidbody::get_sleepThreshold");
			Rigidbody.set_sleepThresholdDelegateField = IL2CPP.ResolveICall<Rigidbody.set_sleepThresholdDelegate>("UnityEngine.Rigidbody::set_sleepThreshold");
			Rigidbody.get_maxAngularVelocityDelegateField = IL2CPP.ResolveICall<Rigidbody.get_maxAngularVelocityDelegate>("UnityEngine.Rigidbody::get_maxAngularVelocity");
			Rigidbody.set_maxAngularVelocityDelegateField = IL2CPP.ResolveICall<Rigidbody.set_maxAngularVelocityDelegate>("UnityEngine.Rigidbody::set_maxAngularVelocity");
			Rigidbody.SleepDelegateField = IL2CPP.ResolveICall<Rigidbody.SleepDelegate>("UnityEngine.Rigidbody::Sleep");
			Rigidbody.IsSleepingDelegateField = IL2CPP.ResolveICall<Rigidbody.IsSleepingDelegate>("UnityEngine.Rigidbody::IsSleeping");
			Rigidbody.WakeUpDelegateField = IL2CPP.ResolveICall<Rigidbody.WakeUpDelegate>("UnityEngine.Rigidbody::WakeUp");
			Rigidbody.ResetCenterOfMassDelegateField = IL2CPP.ResolveICall<Rigidbody.ResetCenterOfMassDelegate>("UnityEngine.Rigidbody::ResetCenterOfMass");
			Rigidbody.ResetInertiaTensorDelegateField = IL2CPP.ResolveICall<Rigidbody.ResetInertiaTensorDelegate>("UnityEngine.Rigidbody::ResetInertiaTensor");
			Rigidbody.get_solverVelocityIterationsDelegateField = IL2CPP.ResolveICall<Rigidbody.get_solverVelocityIterationsDelegate>("UnityEngine.Rigidbody::get_solverVelocityIterations");
			Rigidbody.set_solverVelocityIterationsDelegateField = IL2CPP.ResolveICall<Rigidbody.set_solverVelocityIterationsDelegate>("UnityEngine.Rigidbody::set_solverVelocityIterations");
			Rigidbody.get_velocity_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody.get_velocity_InjectedDelegate>("UnityEngine.Rigidbody::get_velocity_Injected");
			Rigidbody.get_angularVelocity_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody.get_angularVelocity_InjectedDelegate>("UnityEngine.Rigidbody::get_angularVelocity_Injected");
			Rigidbody.get_centerOfMass_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody.get_centerOfMass_InjectedDelegate>("UnityEngine.Rigidbody::get_centerOfMass_Injected");
			Rigidbody.set_centerOfMass_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody.set_centerOfMass_InjectedDelegate>("UnityEngine.Rigidbody::set_centerOfMass_Injected");
			Rigidbody.get_worldCenterOfMass_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody.get_worldCenterOfMass_InjectedDelegate>("UnityEngine.Rigidbody::get_worldCenterOfMass_Injected");
			Rigidbody.get_inertiaTensorRotation_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody.get_inertiaTensorRotation_InjectedDelegate>("UnityEngine.Rigidbody::get_inertiaTensorRotation_Injected");
			Rigidbody.set_inertiaTensorRotation_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody.set_inertiaTensorRotation_InjectedDelegate>("UnityEngine.Rigidbody::set_inertiaTensorRotation_Injected");
			Rigidbody.get_inertiaTensor_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody.get_inertiaTensor_InjectedDelegate>("UnityEngine.Rigidbody::get_inertiaTensor_Injected");
			Rigidbody.set_inertiaTensor_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody.set_inertiaTensor_InjectedDelegate>("UnityEngine.Rigidbody::set_inertiaTensor_Injected");
			Rigidbody.get_position_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody.get_position_InjectedDelegate>("UnityEngine.Rigidbody::get_position_Injected");
			Rigidbody.set_position_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody.set_position_InjectedDelegate>("UnityEngine.Rigidbody::set_position_Injected");
			Rigidbody.get_rotation_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody.get_rotation_InjectedDelegate>("UnityEngine.Rigidbody::get_rotation_Injected");
			Rigidbody.MovePosition_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody.MovePosition_InjectedDelegate>("UnityEngine.Rigidbody::MovePosition_Injected");
			Rigidbody.MoveRotation_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody.MoveRotation_InjectedDelegate>("UnityEngine.Rigidbody::MoveRotation_Injected");
			Rigidbody.GetRelativePointVelocity_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody.GetRelativePointVelocity_InjectedDelegate>("UnityEngine.Rigidbody::GetRelativePointVelocity_Injected");
			Rigidbody.GetPointVelocity_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody.GetPointVelocity_InjectedDelegate>("UnityEngine.Rigidbody::GetPointVelocity_Injected");
			Rigidbody.AddRelativeForce_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody.AddRelativeForce_InjectedDelegate>("UnityEngine.Rigidbody::AddRelativeForce_Injected");
			Rigidbody.AddTorque_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody.AddTorque_InjectedDelegate>("UnityEngine.Rigidbody::AddTorque_Injected");
			Rigidbody.AddRelativeTorque_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody.AddRelativeTorque_InjectedDelegate>("UnityEngine.Rigidbody::AddRelativeTorque_Injected");
			Rigidbody.AddForceAtPosition_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody.AddForceAtPosition_InjectedDelegate>("UnityEngine.Rigidbody::AddForceAtPosition_Injected");
			Rigidbody.AddExplosionForce_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody.AddExplosionForce_InjectedDelegate>("UnityEngine.Rigidbody::AddExplosionForce_Injected");
			Rigidbody.Internal_ClosestPointOnBounds_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody.Internal_ClosestPointOnBounds_InjectedDelegate>("UnityEngine.Rigidbody::Internal_ClosestPointOnBounds_Injected");
			Rigidbody.SweepTest_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody.SweepTest_InjectedDelegate>("UnityEngine.Rigidbody::SweepTest_Injected");
			Rigidbody.Internal_SweepTestAll_InjectedDelegateField = IL2CPP.ResolveICall<Rigidbody.Internal_SweepTestAll_InjectedDelegate>("UnityEngine.Rigidbody::Internal_SweepTestAll_Injected");
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x00006C61 File Offset: 0x00004E61
		public Rigidbody(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060001E3 RID: 483 RVA: 0x00006C6C File Offset: 0x00004E6C
		// (set) Token: 0x060001E4 RID: 484 RVA: 0x000044A7 File Offset: 0x000026A7
		public float sleepVelocity
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060001E5 RID: 485 RVA: 0x00006C84 File Offset: 0x00004E84
		// (set) Token: 0x060001E6 RID: 486 RVA: 0x000044A7 File Offset: 0x000026A7
		public float sleepAngularVelocity
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x00006C9B File Offset: 0x00004E9B
		public void SetMaxAngularVelocity(float a)
		{
			this.maxAngularVelocity = a;
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060001E8 RID: 488 RVA: 0x00006CA8 File Offset: 0x00004EA8
		// (set) Token: 0x060001E9 RID: 489 RVA: 0x000044A7 File Offset: 0x000026A7
		public bool useConeFriction
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060001EA RID: 490 RVA: 0x00006CBC File Offset: 0x00004EBC
		// (set) Token: 0x060001EB RID: 491 RVA: 0x00006CD4 File Offset: 0x00004ED4
		public int solverIterationCount
		{
			get
			{
				return this.solverIterations;
			}
			set
			{
				this.solverIterations = value;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060001EC RID: 492 RVA: 0x00006CE0 File Offset: 0x00004EE0
		// (set) Token: 0x060001ED RID: 493 RVA: 0x00006CF8 File Offset: 0x00004EF8
		public int solverVelocityIterationCount
		{
			get
			{
				return this.solverVelocityIterations;
			}
			set
			{
				this.solverVelocityIterations = value;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060001F0 RID: 496 RVA: 0x00006D32 File Offset: 0x00004F32
		// (set) Token: 0x060001F1 RID: 497 RVA: 0x00006D44 File Offset: 0x00004F44
		public float drag
		{
			get
			{
				return Rigidbody.get_dragDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Rigidbody.set_dragDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060001F2 RID: 498 RVA: 0x00006D5A File Offset: 0x00004F5A
		// (set) Token: 0x060001F3 RID: 499 RVA: 0x00006D6C File Offset: 0x00004F6C
		public float angularDrag
		{
			get
			{
				return Rigidbody.get_angularDragDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Rigidbody.set_angularDragDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060001F4 RID: 500 RVA: 0x00006D82 File Offset: 0x00004F82
		// (set) Token: 0x060001F5 RID: 501 RVA: 0x00006D94 File Offset: 0x00004F94
		public float mass
		{
			get
			{
				return Rigidbody.get_massDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Rigidbody.set_massDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x00006DAA File Offset: 0x00004FAA
		public void SetDensity(float density)
		{
			Rigidbody.SetDensityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), density);
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060001F8 RID: 504 RVA: 0x00006DD2 File Offset: 0x00004FD2
		// (set) Token: 0x060001F9 RID: 505 RVA: 0x00006DE4 File Offset: 0x00004FE4
		public float maxDepenetrationVelocity
		{
			get
			{
				return Rigidbody.get_maxDepenetrationVelocityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Rigidbody.set_maxDepenetrationVelocityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060001FA RID: 506 RVA: 0x00006DFA File Offset: 0x00004FFA
		// (set) Token: 0x060001FB RID: 507 RVA: 0x00006E0C File Offset: 0x0000500C
		public bool isKinematic
		{
			get
			{
				return Rigidbody.get_isKinematicDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Rigidbody.set_isKinematicDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060001FC RID: 508 RVA: 0x00006E22 File Offset: 0x00005022
		// (set) Token: 0x060001FD RID: 509 RVA: 0x00006E34 File Offset: 0x00005034
		public bool freezeRotation
		{
			get
			{
				return Rigidbody.get_freezeRotationDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Rigidbody.set_freezeRotationDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060001FE RID: 510 RVA: 0x00006E4A File Offset: 0x0000504A
		// (set) Token: 0x060001FF RID: 511 RVA: 0x00006E5C File Offset: 0x0000505C
		public RigidbodyConstraints constraints
		{
			get
			{
				return Rigidbody.get_constraintsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Rigidbody.set_constraintsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000200 RID: 512 RVA: 0x00006E72 File Offset: 0x00005072
		// (set) Token: 0x06000201 RID: 513 RVA: 0x00006E84 File Offset: 0x00005084
		public CollisionDetectionMode collisionDetectionMode
		{
			get
			{
				return Rigidbody.get_collisionDetectionModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Rigidbody.set_collisionDetectionModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000202 RID: 514 RVA: 0x00006E9C File Offset: 0x0000509C
		// (set) Token: 0x06000203 RID: 515 RVA: 0x00006EB2 File Offset: 0x000050B2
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

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000204 RID: 516 RVA: 0x00006EBC File Offset: 0x000050BC
		public Vector3 worldCenterOfMass
		{
			get
			{
				Vector3 vector;
				this.get_worldCenterOfMass_Injected(out vector);
				return vector;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000205 RID: 517 RVA: 0x00006ED4 File Offset: 0x000050D4
		// (set) Token: 0x06000206 RID: 518 RVA: 0x00006EEA File Offset: 0x000050EA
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

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000207 RID: 519 RVA: 0x00006EF4 File Offset: 0x000050F4
		// (set) Token: 0x06000208 RID: 520 RVA: 0x00006F0A File Offset: 0x0000510A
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

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000209 RID: 521 RVA: 0x00006F14 File Offset: 0x00005114
		// (set) Token: 0x0600020A RID: 522 RVA: 0x00006F26 File Offset: 0x00005126
		public bool detectCollisions
		{
			get
			{
				return Rigidbody.get_detectCollisionsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Rigidbody.set_detectCollisionsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x0600020B RID: 523 RVA: 0x00006F3C File Offset: 0x0000513C
		// (set) Token: 0x0600020C RID: 524 RVA: 0x00006F52 File Offset: 0x00005152
		public Vector3 position
		{
			get
			{
				Vector3 vector;
				this.get_position_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_position_Injected(ref value);
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x0600020E RID: 526 RVA: 0x00006F72 File Offset: 0x00005172
		// (set) Token: 0x0600020F RID: 527 RVA: 0x00006F84 File Offset: 0x00005184
		public RigidbodyInterpolation interpolation
		{
			get
			{
				return Rigidbody.get_interpolationDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Rigidbody.set_interpolationDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000210 RID: 528 RVA: 0x00006F9A File Offset: 0x0000519A
		// (set) Token: 0x06000211 RID: 529 RVA: 0x00006FAC File Offset: 0x000051AC
		public int solverIterations
		{
			get
			{
				return Rigidbody.get_solverIterationsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Rigidbody.set_solverIterationsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000212 RID: 530 RVA: 0x00006FC2 File Offset: 0x000051C2
		// (set) Token: 0x06000213 RID: 531 RVA: 0x00006FD4 File Offset: 0x000051D4
		public float sleepThreshold
		{
			get
			{
				return Rigidbody.get_sleepThresholdDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Rigidbody.set_sleepThresholdDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000214 RID: 532 RVA: 0x00006FEA File Offset: 0x000051EA
		// (set) Token: 0x06000215 RID: 533 RVA: 0x00006FFC File Offset: 0x000051FC
		public float maxAngularVelocity
		{
			get
			{
				return Rigidbody.get_maxAngularVelocityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Rigidbody.set_maxAngularVelocityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x06000216 RID: 534 RVA: 0x00007012 File Offset: 0x00005212
		public void MovePosition(Vector3 position)
		{
			this.MovePosition_Injected(ref position);
		}

		// Token: 0x06000217 RID: 535 RVA: 0x0000701C File Offset: 0x0000521C
		public void MoveRotation(Quaternion rot)
		{
			this.MoveRotation_Injected(ref rot);
		}

		// Token: 0x06000218 RID: 536 RVA: 0x00007026 File Offset: 0x00005226
		public void Sleep()
		{
			Rigidbody.SleepDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000219 RID: 537 RVA: 0x00007038 File Offset: 0x00005238
		public bool IsSleeping()
		{
			return Rigidbody.IsSleepingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x0600021A RID: 538 RVA: 0x0000704A File Offset: 0x0000524A
		public void WakeUp()
		{
			Rigidbody.WakeUpDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x0600021B RID: 539 RVA: 0x0000705C File Offset: 0x0000525C
		public void ResetCenterOfMass()
		{
			Rigidbody.ResetCenterOfMassDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x0600021C RID: 540 RVA: 0x0000706E File Offset: 0x0000526E
		public void ResetInertiaTensor()
		{
			Rigidbody.ResetInertiaTensorDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x0600021D RID: 541 RVA: 0x00007080 File Offset: 0x00005280
		public Vector3 GetRelativePointVelocity(Vector3 relativePoint)
		{
			Vector3 vector;
			this.GetRelativePointVelocity_Injected(ref relativePoint, out vector);
			return vector;
		}

		// Token: 0x0600021E RID: 542 RVA: 0x00007098 File Offset: 0x00005298
		public Vector3 GetPointVelocity(Vector3 worldPoint)
		{
			Vector3 vector;
			this.GetPointVelocity_Injected(ref worldPoint, out vector);
			return vector;
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x0600021F RID: 543 RVA: 0x000070B0 File Offset: 0x000052B0
		// (set) Token: 0x06000220 RID: 544 RVA: 0x000070C2 File Offset: 0x000052C2
		public int solverVelocityIterations
		{
			get
			{
				return Rigidbody.get_solverVelocityIterationsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Rigidbody.set_solverVelocityIterationsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x06000221 RID: 545 RVA: 0x000070D8 File Offset: 0x000052D8
		public void AddForce(Vector3 force)
		{
			this.AddForce(force, ForceMode.Force);
		}

		// Token: 0x06000222 RID: 546 RVA: 0x000070E4 File Offset: 0x000052E4
		public void AddForce(float x, float y, float z, ForceMode mode)
		{
			this.AddForce(new Vector3(x, y, z), mode);
		}

		// Token: 0x06000223 RID: 547 RVA: 0x000070F8 File Offset: 0x000052F8
		public void AddForce(float x, float y, float z)
		{
			this.AddForce(new Vector3(x, y, z), ForceMode.Force);
		}

		// Token: 0x06000224 RID: 548 RVA: 0x0000710B File Offset: 0x0000530B
		public void AddRelativeForce(Vector3 force, ForceMode mode)
		{
			this.AddRelativeForce_Injected(ref force, mode);
		}

		// Token: 0x06000225 RID: 549 RVA: 0x00007116 File Offset: 0x00005316
		public void AddRelativeForce(Vector3 force)
		{
			this.AddRelativeForce(force, ForceMode.Force);
		}

		// Token: 0x06000226 RID: 550 RVA: 0x00007122 File Offset: 0x00005322
		public void AddRelativeForce(float x, float y, float z, ForceMode mode)
		{
			this.AddRelativeForce(new Vector3(x, y, z), mode);
		}

		// Token: 0x06000227 RID: 551 RVA: 0x00007136 File Offset: 0x00005336
		public void AddRelativeForce(float x, float y, float z)
		{
			this.AddRelativeForce(new Vector3(x, y, z), ForceMode.Force);
		}

		// Token: 0x06000228 RID: 552 RVA: 0x00007149 File Offset: 0x00005349
		public void AddTorque(Vector3 torque, ForceMode mode)
		{
			this.AddTorque_Injected(ref torque, mode);
		}

		// Token: 0x06000229 RID: 553 RVA: 0x00007154 File Offset: 0x00005354
		public void AddTorque(Vector3 torque)
		{
			this.AddTorque(torque, ForceMode.Force);
		}

		// Token: 0x0600022A RID: 554 RVA: 0x00007160 File Offset: 0x00005360
		public void AddTorque(float x, float y, float z, ForceMode mode)
		{
			this.AddTorque(new Vector3(x, y, z), mode);
		}

		// Token: 0x0600022B RID: 555 RVA: 0x00007174 File Offset: 0x00005374
		public void AddTorque(float x, float y, float z)
		{
			this.AddTorque(new Vector3(x, y, z), ForceMode.Force);
		}

		// Token: 0x0600022C RID: 556 RVA: 0x00007187 File Offset: 0x00005387
		public void AddRelativeTorque(Vector3 torque, ForceMode mode)
		{
			this.AddRelativeTorque_Injected(ref torque, mode);
		}

		// Token: 0x0600022D RID: 557 RVA: 0x00007192 File Offset: 0x00005392
		public void AddRelativeTorque(Vector3 torque)
		{
			this.AddRelativeTorque(torque, ForceMode.Force);
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0000719E File Offset: 0x0000539E
		public void AddRelativeTorque(float x, float y, float z, ForceMode mode)
		{
			this.AddRelativeTorque(new Vector3(x, y, z), mode);
		}

		// Token: 0x0600022F RID: 559 RVA: 0x000071B2 File Offset: 0x000053B2
		public void AddRelativeTorque(float x, float y, float z)
		{
			this.AddRelativeTorque(x, y, z, ForceMode.Force);
		}

		// Token: 0x06000230 RID: 560 RVA: 0x000071C0 File Offset: 0x000053C0
		public void AddForceAtPosition(Vector3 force, Vector3 position, ForceMode mode)
		{
			this.AddForceAtPosition_Injected(ref force, ref position, mode);
		}

		// Token: 0x06000231 RID: 561 RVA: 0x000071CD File Offset: 0x000053CD
		public void AddForceAtPosition(Vector3 force, Vector3 position)
		{
			this.AddForceAtPosition(force, position, ForceMode.Force);
		}

		// Token: 0x06000232 RID: 562 RVA: 0x000071DA File Offset: 0x000053DA
		public void AddExplosionForce(float explosionForce, Vector3 explosionPosition, float explosionRadius, float upwardsModifier, ForceMode mode)
		{
			this.AddExplosionForce_Injected(explosionForce, ref explosionPosition, explosionRadius, upwardsModifier, mode);
		}

		// Token: 0x06000233 RID: 563 RVA: 0x000071EA File Offset: 0x000053EA
		public void AddExplosionForce(float explosionForce, Vector3 explosionPosition, float explosionRadius, float upwardsModifier)
		{
			this.AddExplosionForce(explosionForce, explosionPosition, explosionRadius, upwardsModifier, ForceMode.Force);
		}

		// Token: 0x06000234 RID: 564 RVA: 0x000071FA File Offset: 0x000053FA
		public void AddExplosionForce(float explosionForce, Vector3 explosionPosition, float explosionRadius)
		{
			this.AddExplosionForce(explosionForce, explosionPosition, explosionRadius, 0f, ForceMode.Force);
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0000720D File Offset: 0x0000540D
		public void Internal_ClosestPointOnBounds(Vector3 point, ref Vector3 outPos, ref float distance)
		{
			this.Internal_ClosestPointOnBounds_Injected(ref point, ref outPos, ref distance);
		}

		// Token: 0x06000236 RID: 566 RVA: 0x0000721C File Offset: 0x0000541C
		public Vector3 ClosestPointOnBounds(Vector3 position)
		{
			float num = 0f;
			Vector3 zero = Vector3.zero;
			this.Internal_ClosestPointOnBounds(position, ref zero, ref num);
			return zero;
		}

		// Token: 0x06000237 RID: 567 RVA: 0x00007248 File Offset: 0x00005448
		public RaycastHit SweepTest(Vector3 direction, float maxDistance, QueryTriggerInteraction queryTriggerInteraction, ref bool hasHit)
		{
			RaycastHit raycastHit;
			this.SweepTest_Injected(ref direction, maxDistance, queryTriggerInteraction, ref hasHit, out raycastHit);
			return raycastHit;
		}

		// Token: 0x06000238 RID: 568 RVA: 0x00007264 File Offset: 0x00005464
		public bool SweepTest(Vector3 direction, out RaycastHit hitInfo, float maxDistance, QueryTriggerInteraction queryTriggerInteraction)
		{
			float magnitude = direction.magnitude;
			bool flag = magnitude > float.Epsilon;
			bool flag3;
			if (flag)
			{
				Vector3 vector = direction / magnitude;
				bool flag2 = false;
				hitInfo = this.SweepTest(vector, maxDistance, queryTriggerInteraction, ref flag2);
				flag3 = flag2;
			}
			else
			{
				hitInfo = default(RaycastHit);
				flag3 = false;
			}
			return flag3;
		}

		// Token: 0x06000239 RID: 569 RVA: 0x000072B8 File Offset: 0x000054B8
		public bool SweepTest(Vector3 direction, out RaycastHit hitInfo, float maxDistance)
		{
			return this.SweepTest(direction, out hitInfo, maxDistance, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x0600023A RID: 570 RVA: 0x000072D4 File Offset: 0x000054D4
		public bool SweepTest(Vector3 direction, out RaycastHit hitInfo)
		{
			return this.SweepTest(direction, out hitInfo, float.PositiveInfinity, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x0600023B RID: 571 RVA: 0x000072F4 File Offset: 0x000054F4
		public Il2CppStructArray<RaycastHit> Internal_SweepTestAll(Vector3 direction, float maxDistance, QueryTriggerInteraction queryTriggerInteraction)
		{
			return this.Internal_SweepTestAll_Injected(ref direction, maxDistance, queryTriggerInteraction);
		}

		// Token: 0x0600023C RID: 572 RVA: 0x00007300 File Offset: 0x00005500
		public Il2CppStructArray<RaycastHit> SweepTestAll(Vector3 direction, float maxDistance, QueryTriggerInteraction queryTriggerInteraction)
		{
			float magnitude = direction.magnitude;
			bool flag = magnitude > float.Epsilon;
			Il2CppStructArray<RaycastHit> il2CppStructArray;
			if (flag)
			{
				Vector3 vector = direction / magnitude;
				il2CppStructArray = this.Internal_SweepTestAll(vector, maxDistance, queryTriggerInteraction);
			}
			else
			{
				il2CppStructArray = new RaycastHit[0];
			}
			return il2CppStructArray;
		}

		// Token: 0x0600023D RID: 573 RVA: 0x00007344 File Offset: 0x00005544
		public Il2CppStructArray<RaycastHit> SweepTestAll(Vector3 direction, float maxDistance)
		{
			return this.SweepTestAll(direction, maxDistance, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x0600023E RID: 574 RVA: 0x00007360 File Offset: 0x00005560
		public Il2CppStructArray<RaycastHit> SweepTestAll(Vector3 direction)
		{
			return this.SweepTestAll(direction, float.PositiveInfinity, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0000737F File Offset: 0x0000557F
		public void get_velocity_Injected(out Vector3 ret)
		{
			Rigidbody.get_velocity_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000240 RID: 576 RVA: 0x00007395 File Offset: 0x00005595
		public void get_angularVelocity_Injected(out Vector3 ret)
		{
			Rigidbody.get_angularVelocity_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000241 RID: 577 RVA: 0x000073AB File Offset: 0x000055AB
		public void get_centerOfMass_Injected(out Vector3 ret)
		{
			Rigidbody.get_centerOfMass_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000242 RID: 578 RVA: 0x000073C1 File Offset: 0x000055C1
		public void set_centerOfMass_Injected(ref Vector3 value)
		{
			Rigidbody.set_centerOfMass_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000243 RID: 579 RVA: 0x000073D7 File Offset: 0x000055D7
		public void get_worldCenterOfMass_Injected(out Vector3 ret)
		{
			Rigidbody.get_worldCenterOfMass_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000244 RID: 580 RVA: 0x000073ED File Offset: 0x000055ED
		public void get_inertiaTensorRotation_Injected(out Quaternion ret)
		{
			Rigidbody.get_inertiaTensorRotation_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000245 RID: 581 RVA: 0x00007403 File Offset: 0x00005603
		public void set_inertiaTensorRotation_Injected(ref Quaternion value)
		{
			Rigidbody.set_inertiaTensorRotation_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000246 RID: 582 RVA: 0x00007419 File Offset: 0x00005619
		public void get_inertiaTensor_Injected(out Vector3 ret)
		{
			Rigidbody.get_inertiaTensor_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0000742F File Offset: 0x0000562F
		public void set_inertiaTensor_Injected(ref Vector3 value)
		{
			Rigidbody.set_inertiaTensor_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000248 RID: 584 RVA: 0x00007445 File Offset: 0x00005645
		public void get_position_Injected(out Vector3 ret)
		{
			Rigidbody.get_position_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000249 RID: 585 RVA: 0x0000745B File Offset: 0x0000565B
		public void set_position_Injected(ref Vector3 value)
		{
			Rigidbody.set_position_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x0600024A RID: 586 RVA: 0x00007471 File Offset: 0x00005671
		public void get_rotation_Injected(out Quaternion ret)
		{
			Rigidbody.get_rotation_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x0600024B RID: 587 RVA: 0x00007487 File Offset: 0x00005687
		public void MovePosition_Injected(ref Vector3 position)
		{
			Rigidbody.MovePosition_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref position);
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0000749D File Offset: 0x0000569D
		public void MoveRotation_Injected(ref Quaternion rot)
		{
			Rigidbody.MoveRotation_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref rot);
		}

		// Token: 0x0600024D RID: 589 RVA: 0x000074B3 File Offset: 0x000056B3
		public void GetRelativePointVelocity_Injected(ref Vector3 relativePoint, out Vector3 ret)
		{
			Rigidbody.GetRelativePointVelocity_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref relativePoint, out ret);
		}

		// Token: 0x0600024E RID: 590 RVA: 0x000074CD File Offset: 0x000056CD
		public void GetPointVelocity_Injected(ref Vector3 worldPoint, out Vector3 ret)
		{
			Rigidbody.GetPointVelocity_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref worldPoint, out ret);
		}

		// Token: 0x0600024F RID: 591 RVA: 0x000074E7 File Offset: 0x000056E7
		public void AddRelativeForce_Injected(ref Vector3 force, ForceMode mode)
		{
			Rigidbody.AddRelativeForce_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref force, mode);
		}

		// Token: 0x06000250 RID: 592 RVA: 0x00007501 File Offset: 0x00005701
		public void AddTorque_Injected(ref Vector3 torque, ForceMode mode)
		{
			Rigidbody.AddTorque_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref torque, mode);
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0000751B File Offset: 0x0000571B
		public void AddRelativeTorque_Injected(ref Vector3 torque, ForceMode mode)
		{
			Rigidbody.AddRelativeTorque_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref torque, mode);
		}

		// Token: 0x06000252 RID: 594 RVA: 0x00007535 File Offset: 0x00005735
		public void AddForceAtPosition_Injected(ref Vector3 force, ref Vector3 position, ForceMode mode)
		{
			Rigidbody.AddForceAtPosition_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref force, ref position, mode);
		}

		// Token: 0x06000253 RID: 595 RVA: 0x00007553 File Offset: 0x00005753
		public void AddExplosionForce_Injected(float explosionForce, ref Vector3 explosionPosition, float explosionRadius, float upwardsModifier, ForceMode mode)
		{
			Rigidbody.AddExplosionForce_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), explosionForce, ref explosionPosition, explosionRadius, upwardsModifier, mode);
		}

		// Token: 0x06000254 RID: 596 RVA: 0x00007579 File Offset: 0x00005779
		public void Internal_ClosestPointOnBounds_Injected(ref Vector3 point, ref Vector3 outPos, ref float distance)
		{
			Rigidbody.Internal_ClosestPointOnBounds_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref point, ref outPos, ref distance);
		}

		// Token: 0x06000255 RID: 597 RVA: 0x00007597 File Offset: 0x00005797
		public void SweepTest_Injected(ref Vector3 direction, float maxDistance, QueryTriggerInteraction queryTriggerInteraction, ref bool hasHit, out RaycastHit ret)
		{
			Rigidbody.SweepTest_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref direction, maxDistance, queryTriggerInteraction, ref hasHit, out ret);
		}

		// Token: 0x06000256 RID: 598 RVA: 0x000075C0 File Offset: 0x000057C0
		public Il2CppStructArray<RaycastHit> Internal_SweepTestAll_Injected(ref Vector3 direction, float maxDistance, QueryTriggerInteraction queryTriggerInteraction)
		{
			IntPtr intPtr = Rigidbody.Internal_SweepTestAll_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref direction, maxDistance, queryTriggerInteraction);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RaycastHit>>(intPtr2) : null;
		}

		// Token: 0x040000A9 RID: 169
		private static readonly IntPtr NativeMethodInfoPtr_set_velocity_Public_set_Void_Vector3_0;

		// Token: 0x040000AA RID: 170
		private static readonly IntPtr NativeMethodInfoPtr_set_angularVelocity_Public_set_Void_Vector3_0;

		// Token: 0x040000AB RID: 171
		private static readonly IntPtr NativeMethodInfoPtr_set_useGravity_Public_set_Void_Boolean_0;

		// Token: 0x040000AC RID: 172
		private static readonly IntPtr NativeMethodInfoPtr_set_rotation_Public_set_Void_Quaternion_0;

		// Token: 0x040000AD RID: 173
		private static readonly IntPtr NativeMethodInfoPtr_AddForce_Public_Void_Vector3_ForceMode_0;

		// Token: 0x040000AE RID: 174
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040000AF RID: 175
		private static readonly IntPtr NativeMethodInfoPtr_set_velocity_Injected_Private_Void_byref_Vector3_0;

		// Token: 0x040000B0 RID: 176
		private static readonly IntPtr NativeMethodInfoPtr_set_angularVelocity_Injected_Private_Void_byref_Vector3_0;

		// Token: 0x040000B1 RID: 177
		private static readonly IntPtr NativeMethodInfoPtr_set_rotation_Injected_Private_Void_byref_Quaternion_0;

		// Token: 0x040000B2 RID: 178
		private static readonly IntPtr NativeMethodInfoPtr_AddForce_Injected_Private_Void_byref_Vector3_ForceMode_0;

		// Token: 0x040000B3 RID: 179
		private static readonly Rigidbody.get_dragDelegate get_dragDelegateField;

		// Token: 0x040000B4 RID: 180
		private static readonly Rigidbody.set_dragDelegate set_dragDelegateField;

		// Token: 0x040000B5 RID: 181
		private static readonly Rigidbody.get_angularDragDelegate get_angularDragDelegateField;

		// Token: 0x040000B6 RID: 182
		private static readonly Rigidbody.set_angularDragDelegate set_angularDragDelegateField;

		// Token: 0x040000B7 RID: 183
		private static readonly Rigidbody.get_massDelegate get_massDelegateField;

		// Token: 0x040000B8 RID: 184
		private static readonly Rigidbody.set_massDelegate set_massDelegateField;

		// Token: 0x040000B9 RID: 185
		private static readonly Rigidbody.SetDensityDelegate SetDensityDelegateField;

		// Token: 0x040000BA RID: 186
		private static readonly Rigidbody.get_useGravityDelegate get_useGravityDelegateField;

		// Token: 0x040000BB RID: 187
		private static readonly Rigidbody.get_maxDepenetrationVelocityDelegate get_maxDepenetrationVelocityDelegateField;

		// Token: 0x040000BC RID: 188
		private static readonly Rigidbody.set_maxDepenetrationVelocityDelegate set_maxDepenetrationVelocityDelegateField;

		// Token: 0x040000BD RID: 189
		private static readonly Rigidbody.get_isKinematicDelegate get_isKinematicDelegateField;

		// Token: 0x040000BE RID: 190
		private static readonly Rigidbody.set_isKinematicDelegate set_isKinematicDelegateField;

		// Token: 0x040000BF RID: 191
		private static readonly Rigidbody.get_freezeRotationDelegate get_freezeRotationDelegateField;

		// Token: 0x040000C0 RID: 192
		private static readonly Rigidbody.set_freezeRotationDelegate set_freezeRotationDelegateField;

		// Token: 0x040000C1 RID: 193
		private static readonly Rigidbody.get_constraintsDelegate get_constraintsDelegateField;

		// Token: 0x040000C2 RID: 194
		private static readonly Rigidbody.set_constraintsDelegate set_constraintsDelegateField;

		// Token: 0x040000C3 RID: 195
		private static readonly Rigidbody.get_collisionDetectionModeDelegate get_collisionDetectionModeDelegateField;

		// Token: 0x040000C4 RID: 196
		private static readonly Rigidbody.set_collisionDetectionModeDelegate set_collisionDetectionModeDelegateField;

		// Token: 0x040000C5 RID: 197
		private static readonly Rigidbody.get_detectCollisionsDelegate get_detectCollisionsDelegateField;

		// Token: 0x040000C6 RID: 198
		private static readonly Rigidbody.set_detectCollisionsDelegate set_detectCollisionsDelegateField;

		// Token: 0x040000C7 RID: 199
		private static readonly Rigidbody.get_interpolationDelegate get_interpolationDelegateField;

		// Token: 0x040000C8 RID: 200
		private static readonly Rigidbody.set_interpolationDelegate set_interpolationDelegateField;

		// Token: 0x040000C9 RID: 201
		private static readonly Rigidbody.get_solverIterationsDelegate get_solverIterationsDelegateField;

		// Token: 0x040000CA RID: 202
		private static readonly Rigidbody.set_solverIterationsDelegate set_solverIterationsDelegateField;

		// Token: 0x040000CB RID: 203
		private static readonly Rigidbody.get_sleepThresholdDelegate get_sleepThresholdDelegateField;

		// Token: 0x040000CC RID: 204
		private static readonly Rigidbody.set_sleepThresholdDelegate set_sleepThresholdDelegateField;

		// Token: 0x040000CD RID: 205
		private static readonly Rigidbody.get_maxAngularVelocityDelegate get_maxAngularVelocityDelegateField;

		// Token: 0x040000CE RID: 206
		private static readonly Rigidbody.set_maxAngularVelocityDelegate set_maxAngularVelocityDelegateField;

		// Token: 0x040000CF RID: 207
		private static readonly Rigidbody.SleepDelegate SleepDelegateField;

		// Token: 0x040000D0 RID: 208
		private static readonly Rigidbody.IsSleepingDelegate IsSleepingDelegateField;

		// Token: 0x040000D1 RID: 209
		private static readonly Rigidbody.WakeUpDelegate WakeUpDelegateField;

		// Token: 0x040000D2 RID: 210
		private static readonly Rigidbody.ResetCenterOfMassDelegate ResetCenterOfMassDelegateField;

		// Token: 0x040000D3 RID: 211
		private static readonly Rigidbody.ResetInertiaTensorDelegate ResetInertiaTensorDelegateField;

		// Token: 0x040000D4 RID: 212
		private static readonly Rigidbody.get_solverVelocityIterationsDelegate get_solverVelocityIterationsDelegateField;

		// Token: 0x040000D5 RID: 213
		private static readonly Rigidbody.set_solverVelocityIterationsDelegate set_solverVelocityIterationsDelegateField;

		// Token: 0x040000D6 RID: 214
		private static readonly Rigidbody.get_velocity_InjectedDelegate get_velocity_InjectedDelegateField;

		// Token: 0x040000D7 RID: 215
		private static readonly Rigidbody.get_angularVelocity_InjectedDelegate get_angularVelocity_InjectedDelegateField;

		// Token: 0x040000D8 RID: 216
		private static readonly Rigidbody.get_centerOfMass_InjectedDelegate get_centerOfMass_InjectedDelegateField;

		// Token: 0x040000D9 RID: 217
		private static readonly Rigidbody.set_centerOfMass_InjectedDelegate set_centerOfMass_InjectedDelegateField;

		// Token: 0x040000DA RID: 218
		private static readonly Rigidbody.get_worldCenterOfMass_InjectedDelegate get_worldCenterOfMass_InjectedDelegateField;

		// Token: 0x040000DB RID: 219
		private static readonly Rigidbody.get_inertiaTensorRotation_InjectedDelegate get_inertiaTensorRotation_InjectedDelegateField;

		// Token: 0x040000DC RID: 220
		private static readonly Rigidbody.set_inertiaTensorRotation_InjectedDelegate set_inertiaTensorRotation_InjectedDelegateField;

		// Token: 0x040000DD RID: 221
		private static readonly Rigidbody.get_inertiaTensor_InjectedDelegate get_inertiaTensor_InjectedDelegateField;

		// Token: 0x040000DE RID: 222
		private static readonly Rigidbody.set_inertiaTensor_InjectedDelegate set_inertiaTensor_InjectedDelegateField;

		// Token: 0x040000DF RID: 223
		private static readonly Rigidbody.get_position_InjectedDelegate get_position_InjectedDelegateField;

		// Token: 0x040000E0 RID: 224
		private static readonly Rigidbody.set_position_InjectedDelegate set_position_InjectedDelegateField;

		// Token: 0x040000E1 RID: 225
		private static readonly Rigidbody.get_rotation_InjectedDelegate get_rotation_InjectedDelegateField;

		// Token: 0x040000E2 RID: 226
		private static readonly Rigidbody.MovePosition_InjectedDelegate MovePosition_InjectedDelegateField;

		// Token: 0x040000E3 RID: 227
		private static readonly Rigidbody.MoveRotation_InjectedDelegate MoveRotation_InjectedDelegateField;

		// Token: 0x040000E4 RID: 228
		private static readonly Rigidbody.GetRelativePointVelocity_InjectedDelegate GetRelativePointVelocity_InjectedDelegateField;

		// Token: 0x040000E5 RID: 229
		private static readonly Rigidbody.GetPointVelocity_InjectedDelegate GetPointVelocity_InjectedDelegateField;

		// Token: 0x040000E6 RID: 230
		private static readonly Rigidbody.AddRelativeForce_InjectedDelegate AddRelativeForce_InjectedDelegateField;

		// Token: 0x040000E7 RID: 231
		private static readonly Rigidbody.AddTorque_InjectedDelegate AddTorque_InjectedDelegateField;

		// Token: 0x040000E8 RID: 232
		private static readonly Rigidbody.AddRelativeTorque_InjectedDelegate AddRelativeTorque_InjectedDelegateField;

		// Token: 0x040000E9 RID: 233
		private static readonly Rigidbody.AddForceAtPosition_InjectedDelegate AddForceAtPosition_InjectedDelegateField;

		// Token: 0x040000EA RID: 234
		private static readonly Rigidbody.AddExplosionForce_InjectedDelegate AddExplosionForce_InjectedDelegateField;

		// Token: 0x040000EB RID: 235
		private static readonly Rigidbody.Internal_ClosestPointOnBounds_InjectedDelegate Internal_ClosestPointOnBounds_InjectedDelegateField;

		// Token: 0x040000EC RID: 236
		private static readonly Rigidbody.SweepTest_InjectedDelegate SweepTest_InjectedDelegateField;

		// Token: 0x040000ED RID: 237
		private static readonly Rigidbody.Internal_SweepTestAll_InjectedDelegate Internal_SweepTestAll_InjectedDelegateField;

		// Token: 0x02000046 RID: 70
		// (Invoke) Token: 0x06000258 RID: 600
		private delegate float get_dragDelegate(IntPtr @this);

		// Token: 0x02000047 RID: 71
		// (Invoke) Token: 0x0600025A RID: 602
		private delegate void set_dragDelegate(IntPtr @this, float value);

		// Token: 0x02000048 RID: 72
		// (Invoke) Token: 0x0600025C RID: 604
		private delegate float get_angularDragDelegate(IntPtr @this);

		// Token: 0x02000049 RID: 73
		// (Invoke) Token: 0x0600025E RID: 606
		private delegate void set_angularDragDelegate(IntPtr @this, float value);

		// Token: 0x0200004A RID: 74
		// (Invoke) Token: 0x06000260 RID: 608
		private delegate float get_massDelegate(IntPtr @this);

		// Token: 0x0200004B RID: 75
		// (Invoke) Token: 0x06000262 RID: 610
		private delegate void set_massDelegate(IntPtr @this, float value);

		// Token: 0x0200004C RID: 76
		// (Invoke) Token: 0x06000264 RID: 612
		private delegate void SetDensityDelegate(IntPtr @this, float density);

		// Token: 0x0200004D RID: 77
		// (Invoke) Token: 0x06000266 RID: 614
		private delegate bool get_useGravityDelegate(IntPtr @this);

		// Token: 0x0200004E RID: 78
		// (Invoke) Token: 0x06000268 RID: 616
		private delegate float get_maxDepenetrationVelocityDelegate(IntPtr @this);

		// Token: 0x0200004F RID: 79
		// (Invoke) Token: 0x0600026A RID: 618
		private delegate void set_maxDepenetrationVelocityDelegate(IntPtr @this, float value);

		// Token: 0x02000050 RID: 80
		// (Invoke) Token: 0x0600026C RID: 620
		private delegate bool get_isKinematicDelegate(IntPtr @this);

		// Token: 0x02000051 RID: 81
		// (Invoke) Token: 0x0600026E RID: 622
		private delegate void set_isKinematicDelegate(IntPtr @this, bool value);

		// Token: 0x02000052 RID: 82
		// (Invoke) Token: 0x06000270 RID: 624
		private delegate bool get_freezeRotationDelegate(IntPtr @this);

		// Token: 0x02000053 RID: 83
		// (Invoke) Token: 0x06000272 RID: 626
		private delegate void set_freezeRotationDelegate(IntPtr @this, bool value);

		// Token: 0x02000054 RID: 84
		// (Invoke) Token: 0x06000274 RID: 628
		private delegate RigidbodyConstraints get_constraintsDelegate(IntPtr @this);

		// Token: 0x02000055 RID: 85
		// (Invoke) Token: 0x06000276 RID: 630
		private delegate void set_constraintsDelegate(IntPtr @this, RigidbodyConstraints value);

		// Token: 0x02000056 RID: 86
		// (Invoke) Token: 0x06000278 RID: 632
		private delegate CollisionDetectionMode get_collisionDetectionModeDelegate(IntPtr @this);

		// Token: 0x02000057 RID: 87
		// (Invoke) Token: 0x0600027A RID: 634
		private delegate void set_collisionDetectionModeDelegate(IntPtr @this, CollisionDetectionMode value);

		// Token: 0x02000058 RID: 88
		// (Invoke) Token: 0x0600027C RID: 636
		private delegate bool get_detectCollisionsDelegate(IntPtr @this);

		// Token: 0x02000059 RID: 89
		// (Invoke) Token: 0x0600027E RID: 638
		private delegate void set_detectCollisionsDelegate(IntPtr @this, bool value);

		// Token: 0x0200005A RID: 90
		// (Invoke) Token: 0x06000280 RID: 640
		private delegate RigidbodyInterpolation get_interpolationDelegate(IntPtr @this);

		// Token: 0x0200005B RID: 91
		// (Invoke) Token: 0x06000282 RID: 642
		private delegate void set_interpolationDelegate(IntPtr @this, RigidbodyInterpolation value);

		// Token: 0x0200005C RID: 92
		// (Invoke) Token: 0x06000284 RID: 644
		private delegate int get_solverIterationsDelegate(IntPtr @this);

		// Token: 0x0200005D RID: 93
		// (Invoke) Token: 0x06000286 RID: 646
		private delegate void set_solverIterationsDelegate(IntPtr @this, int value);

		// Token: 0x0200005E RID: 94
		// (Invoke) Token: 0x06000288 RID: 648
		private delegate float get_sleepThresholdDelegate(IntPtr @this);

		// Token: 0x0200005F RID: 95
		// (Invoke) Token: 0x0600028A RID: 650
		private delegate void set_sleepThresholdDelegate(IntPtr @this, float value);

		// Token: 0x02000060 RID: 96
		// (Invoke) Token: 0x0600028C RID: 652
		private delegate float get_maxAngularVelocityDelegate(IntPtr @this);

		// Token: 0x02000061 RID: 97
		// (Invoke) Token: 0x0600028E RID: 654
		private delegate void set_maxAngularVelocityDelegate(IntPtr @this, float value);

		// Token: 0x02000062 RID: 98
		// (Invoke) Token: 0x06000290 RID: 656
		private delegate void SleepDelegate(IntPtr @this);

		// Token: 0x02000063 RID: 99
		// (Invoke) Token: 0x06000292 RID: 658
		private delegate bool IsSleepingDelegate(IntPtr @this);

		// Token: 0x02000064 RID: 100
		// (Invoke) Token: 0x06000294 RID: 660
		private delegate void WakeUpDelegate(IntPtr @this);

		// Token: 0x02000065 RID: 101
		// (Invoke) Token: 0x06000296 RID: 662
		private delegate void ResetCenterOfMassDelegate(IntPtr @this);

		// Token: 0x02000066 RID: 102
		// (Invoke) Token: 0x06000298 RID: 664
		private delegate void ResetInertiaTensorDelegate(IntPtr @this);

		// Token: 0x02000067 RID: 103
		// (Invoke) Token: 0x0600029A RID: 666
		private delegate int get_solverVelocityIterationsDelegate(IntPtr @this);

		// Token: 0x02000068 RID: 104
		// (Invoke) Token: 0x0600029C RID: 668
		private delegate void set_solverVelocityIterationsDelegate(IntPtr @this, int value);

		// Token: 0x02000069 RID: 105
		// (Invoke) Token: 0x0600029E RID: 670
		private delegate void get_velocity_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200006A RID: 106
		// (Invoke) Token: 0x060002A0 RID: 672
		private delegate void get_angularVelocity_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200006B RID: 107
		// (Invoke) Token: 0x060002A2 RID: 674
		private delegate void get_centerOfMass_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200006C RID: 108
		// (Invoke) Token: 0x060002A4 RID: 676
		private delegate void set_centerOfMass_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200006D RID: 109
		// (Invoke) Token: 0x060002A6 RID: 678
		private delegate void get_worldCenterOfMass_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200006E RID: 110
		// (Invoke) Token: 0x060002A8 RID: 680
		private delegate void get_inertiaTensorRotation_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200006F RID: 111
		// (Invoke) Token: 0x060002AA RID: 682
		private delegate void set_inertiaTensorRotation_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000070 RID: 112
		// (Invoke) Token: 0x060002AC RID: 684
		private delegate void get_inertiaTensor_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000071 RID: 113
		// (Invoke) Token: 0x060002AE RID: 686
		private delegate void set_inertiaTensor_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000072 RID: 114
		// (Invoke) Token: 0x060002B0 RID: 688
		private delegate void get_position_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000073 RID: 115
		// (Invoke) Token: 0x060002B2 RID: 690
		private delegate void set_position_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000074 RID: 116
		// (Invoke) Token: 0x060002B4 RID: 692
		private delegate void get_rotation_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000075 RID: 117
		// (Invoke) Token: 0x060002B6 RID: 694
		private delegate void MovePosition_InjectedDelegate(IntPtr @this, IntPtr position);

		// Token: 0x02000076 RID: 118
		// (Invoke) Token: 0x060002B8 RID: 696
		private delegate void MoveRotation_InjectedDelegate(IntPtr @this, IntPtr rot);

		// Token: 0x02000077 RID: 119
		// (Invoke) Token: 0x060002BA RID: 698
		private delegate void GetRelativePointVelocity_InjectedDelegate(IntPtr @this, IntPtr relativePoint, [Out] IntPtr ret);

		// Token: 0x02000078 RID: 120
		// (Invoke) Token: 0x060002BC RID: 700
		private delegate void GetPointVelocity_InjectedDelegate(IntPtr @this, IntPtr worldPoint, [Out] IntPtr ret);

		// Token: 0x02000079 RID: 121
		// (Invoke) Token: 0x060002BE RID: 702
		private delegate void AddRelativeForce_InjectedDelegate(IntPtr @this, IntPtr force, ForceMode mode);

		// Token: 0x0200007A RID: 122
		// (Invoke) Token: 0x060002C0 RID: 704
		private delegate void AddTorque_InjectedDelegate(IntPtr @this, IntPtr torque, ForceMode mode);

		// Token: 0x0200007B RID: 123
		// (Invoke) Token: 0x060002C2 RID: 706
		private delegate void AddRelativeTorque_InjectedDelegate(IntPtr @this, IntPtr torque, ForceMode mode);

		// Token: 0x0200007C RID: 124
		// (Invoke) Token: 0x060002C4 RID: 708
		private delegate void AddForceAtPosition_InjectedDelegate(IntPtr @this, IntPtr force, IntPtr position, ForceMode mode);

		// Token: 0x0200007D RID: 125
		// (Invoke) Token: 0x060002C6 RID: 710
		private delegate void AddExplosionForce_InjectedDelegate(IntPtr @this, float explosionForce, IntPtr explosionPosition, float explosionRadius, float upwardsModifier, ForceMode mode);

		// Token: 0x0200007E RID: 126
		// (Invoke) Token: 0x060002C8 RID: 712
		private delegate void Internal_ClosestPointOnBounds_InjectedDelegate(IntPtr @this, IntPtr point, IntPtr outPos, IntPtr distance);

		// Token: 0x0200007F RID: 127
		// (Invoke) Token: 0x060002CA RID: 714
		private delegate void SweepTest_InjectedDelegate(IntPtr @this, IntPtr direction, float maxDistance, QueryTriggerInteraction queryTriggerInteraction, IntPtr hasHit, [Out] IntPtr ret);

		// Token: 0x02000080 RID: 128
		// (Invoke) Token: 0x060002CC RID: 716
		private delegate IntPtr Internal_SweepTestAll_InjectedDelegate(IntPtr @this, IntPtr direction, float maxDistance, QueryTriggerInteraction queryTriggerInteraction);
	}
}
