using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine
{
	// Token: 0x020000D3 RID: 211
	public class Collider2D : Behaviour
	{
		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000455 RID: 1109 RVA: 0x0000A07C File Offset: 0x0000827C
		// (set) Token: 0x06000460 RID: 1120 RVA: 0x0000A566 File Offset: 0x00008766
		public unsafe bool isTrigger
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1177795, RefRangeEnd = 1177796, XrefRangeStart = 1177793, XrefRangeEnd = 1177795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Collider2D.NativeMethodInfoPtr_get_isTrigger_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				Collider2D.set_isTriggerDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000456 RID: 1110 RVA: 0x0000A0CC File Offset: 0x000082CC
		// (set) Token: 0x06000466 RID: 1126 RVA: 0x0000A601 File Offset: 0x00008801
		public unsafe Vector2 offset
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 1177798, RefRangeEnd = 1177816, XrefRangeStart = 1177796, XrefRangeEnd = 1177798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Collider2D.NativeMethodInfoPtr_get_offset_Public_get_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.set_offset_Injected(ref value);
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000457 RID: 1111 RVA: 0x0000A11C File Offset: 0x0000831C
		public unsafe Bounds bounds
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 1177818, RefRangeEnd = 1177824, XrefRangeStart = 1177816, XrefRangeEnd = 1177818, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Collider2D.NativeMethodInfoPtr_get_bounds_Public_get_Bounds_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x0000A16C File Offset: 0x0000836C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1177826, RefRangeEnd = 1177827, XrefRangeStart = 1177824, XrefRangeEnd = 1177826, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool OverlapPoint(Vector2 point)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref point;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Collider2D.NativeMethodInfoPtr_OverlapPoint_Public_Boolean_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x0000A1D0 File Offset: 0x000083D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177827, XrefRangeEnd = 1177829, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void get_offset_Injected(out Vector2 ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Collider2D.NativeMethodInfoPtr_get_offset_Injected_Private_Void_byref_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x0000A228 File Offset: 0x00008428
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177829, XrefRangeEnd = 1177831, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void get_bounds_Injected(out Bounds ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Collider2D.NativeMethodInfoPtr_get_bounds_Injected_Private_Void_byref_Bounds_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x0000A280 File Offset: 0x00008480
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177831, XrefRangeEnd = 1177833, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool OverlapPoint_Injected(ref Vector2 point)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &point;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Collider2D.NativeMethodInfoPtr_OverlapPoint_Injected_Private_Boolean_byref_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x0000A2E4 File Offset: 0x000084E4
		// Note: this type is marked as 'beforefieldinit'.
		static Collider2D()
		{
			Il2CppClassPointerStore<Collider2D>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Physics2DModule.dll", "UnityEngine", "Collider2D");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Collider2D>.NativeClassPtr);
			Collider2D.NativeMethodInfoPtr_get_isTrigger_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Collider2D>.NativeClassPtr, 100663346);
			Collider2D.NativeMethodInfoPtr_get_offset_Public_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Collider2D>.NativeClassPtr, 100663347);
			Collider2D.NativeMethodInfoPtr_get_bounds_Public_get_Bounds_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Collider2D>.NativeClassPtr, 100663348);
			Collider2D.NativeMethodInfoPtr_OverlapPoint_Public_Boolean_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Collider2D>.NativeClassPtr, 100663349);
			Collider2D.NativeMethodInfoPtr_get_offset_Injected_Private_Void_byref_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Collider2D>.NativeClassPtr, 100663350);
			Collider2D.NativeMethodInfoPtr_get_bounds_Injected_Private_Void_byref_Bounds_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Collider2D>.NativeClassPtr, 100663351);
			Collider2D.NativeMethodInfoPtr_OverlapPoint_Injected_Private_Boolean_byref_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Collider2D>.NativeClassPtr, 100663352);
			Collider2D.get_densityDelegateField = IL2CPP.ResolveICall<Collider2D.get_densityDelegate>("UnityEngine.Collider2D::get_density");
			Collider2D.set_densityDelegateField = IL2CPP.ResolveICall<Collider2D.set_densityDelegate>("UnityEngine.Collider2D::set_density");
			Collider2D.set_isTriggerDelegateField = IL2CPP.ResolveICall<Collider2D.set_isTriggerDelegate>("UnityEngine.Collider2D::set_isTrigger");
			Collider2D.get_usedByEffectorDelegateField = IL2CPP.ResolveICall<Collider2D.get_usedByEffectorDelegate>("UnityEngine.Collider2D::get_usedByEffector");
			Collider2D.set_usedByEffectorDelegateField = IL2CPP.ResolveICall<Collider2D.set_usedByEffectorDelegate>("UnityEngine.Collider2D::set_usedByEffector");
			Collider2D.get_usedByCompositeDelegateField = IL2CPP.ResolveICall<Collider2D.get_usedByCompositeDelegate>("UnityEngine.Collider2D::get_usedByComposite");
			Collider2D.set_usedByCompositeDelegateField = IL2CPP.ResolveICall<Collider2D.set_usedByCompositeDelegate>("UnityEngine.Collider2D::set_usedByComposite");
			Collider2D.get_compositeDelegateField = IL2CPP.ResolveICall<Collider2D.get_compositeDelegate>("UnityEngine.Collider2D::get_composite");
			Collider2D.get_attachedRigidbodyDelegateField = IL2CPP.ResolveICall<Collider2D.get_attachedRigidbodyDelegate>("UnityEngine.Collider2D::get_attachedRigidbody");
			Collider2D.get_shapeCountDelegateField = IL2CPP.ResolveICall<Collider2D.get_shapeCountDelegate>("UnityEngine.Collider2D::get_shapeCount");
			Collider2D.CreateMeshDelegateField = IL2CPP.ResolveICall<Collider2D.CreateMeshDelegate>("UnityEngine.Collider2D::CreateMesh");
			Collider2D.GetShapeHashDelegateField = IL2CPP.ResolveICall<Collider2D.GetShapeHashDelegate>("UnityEngine.Collider2D::GetShapeHash");
			Collider2D.get_errorStateDelegateField = IL2CPP.ResolveICall<Collider2D.get_errorStateDelegate>("UnityEngine.Collider2D::get_errorState");
			Collider2D.get_compositeCapableDelegateField = IL2CPP.ResolveICall<Collider2D.get_compositeCapableDelegate>("UnityEngine.Collider2D::get_compositeCapable");
			Collider2D.get_sharedMaterialDelegateField = IL2CPP.ResolveICall<Collider2D.get_sharedMaterialDelegate>("UnityEngine.Collider2D::get_sharedMaterial");
			Collider2D.set_sharedMaterialDelegateField = IL2CPP.ResolveICall<Collider2D.set_sharedMaterialDelegate>("UnityEngine.Collider2D::set_sharedMaterial");
			Collider2D.get_frictionDelegateField = IL2CPP.ResolveICall<Collider2D.get_frictionDelegate>("UnityEngine.Collider2D::get_friction");
			Collider2D.get_bouncinessDelegateField = IL2CPP.ResolveICall<Collider2D.get_bouncinessDelegate>("UnityEngine.Collider2D::get_bounciness");
			Collider2D.IsTouchingDelegateField = IL2CPP.ResolveICall<Collider2D.IsTouchingDelegate>("UnityEngine.Collider2D::IsTouching");
			Collider2D.IsTouchingLayersDelegateField = IL2CPP.ResolveICall<Collider2D.IsTouchingLayersDelegate>("UnityEngine.Collider2D::IsTouchingLayers");
			Collider2D.set_offset_InjectedDelegateField = IL2CPP.ResolveICall<Collider2D.set_offset_InjectedDelegate>("UnityEngine.Collider2D::set_offset_Injected");
			Collider2D.IsTouching_OtherColliderWithFilter_InjectedDelegateField = IL2CPP.ResolveICall<Collider2D.IsTouching_OtherColliderWithFilter_InjectedDelegate>("UnityEngine.Collider2D::IsTouching_OtherColliderWithFilter_Injected");
			Collider2D.IsTouching_AnyColliderWithFilter_InjectedDelegateField = IL2CPP.ResolveICall<Collider2D.IsTouching_AnyColliderWithFilter_InjectedDelegate>("UnityEngine.Collider2D::IsTouching_AnyColliderWithFilter_Injected");
			Collider2D.CastArray_Internal_InjectedDelegateField = IL2CPP.ResolveICall<Collider2D.CastArray_Internal_InjectedDelegate>("UnityEngine.Collider2D::CastArray_Internal_Injected");
			Collider2D.CastList_Internal_InjectedDelegateField = IL2CPP.ResolveICall<Collider2D.CastList_Internal_InjectedDelegate>("UnityEngine.Collider2D::CastList_Internal_Injected");
			Collider2D.RaycastArray_Internal_InjectedDelegateField = IL2CPP.ResolveICall<Collider2D.RaycastArray_Internal_InjectedDelegate>("UnityEngine.Collider2D::RaycastArray_Internal_Injected");
			Collider2D.RaycastList_Internal_InjectedDelegateField = IL2CPP.ResolveICall<Collider2D.RaycastList_Internal_InjectedDelegate>("UnityEngine.Collider2D::RaycastList_Internal_Injected");
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x0000A535 File Offset: 0x00008735
		public Collider2D(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x0600045E RID: 1118 RVA: 0x0000A53E File Offset: 0x0000873E
		// (set) Token: 0x0600045F RID: 1119 RVA: 0x0000A550 File Offset: 0x00008750
		public float density
		{
			get
			{
				return Collider2D.get_densityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Collider2D.set_densityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000461 RID: 1121 RVA: 0x0000A57C File Offset: 0x0000877C
		// (set) Token: 0x06000462 RID: 1122 RVA: 0x0000A58E File Offset: 0x0000878E
		public bool usedByEffector
		{
			get
			{
				return Collider2D.get_usedByEffectorDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Collider2D.set_usedByEffectorDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000463 RID: 1123 RVA: 0x0000A5A4 File Offset: 0x000087A4
		// (set) Token: 0x06000464 RID: 1124 RVA: 0x0000A5B6 File Offset: 0x000087B6
		public bool usedByComposite
		{
			get
			{
				return Collider2D.get_usedByCompositeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Collider2D.set_usedByCompositeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000465 RID: 1125 RVA: 0x0000A5CC File Offset: 0x000087CC
		public CompositeCollider2D composite
		{
			get
			{
				IntPtr intPtr = Collider2D.get_compositeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CompositeCollider2D>(intPtr2) : null;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000467 RID: 1127 RVA: 0x0000A60C File Offset: 0x0000880C
		public Rigidbody2D attachedRigidbody
		{
			get
			{
				IntPtr intPtr = Collider2D.get_attachedRigidbodyDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Rigidbody2D>(intPtr2) : null;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000468 RID: 1128 RVA: 0x0000A641 File Offset: 0x00008841
		public int shapeCount
		{
			get
			{
				return Collider2D.get_shapeCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x0000A654 File Offset: 0x00008854
		public Mesh CreateMesh(bool useBodyPosition, bool useBodyRotation)
		{
			IntPtr intPtr = Collider2D.CreateMeshDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), useBodyPosition, useBodyRotation);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x0000A691 File Offset: 0x00008891
		public uint GetShapeHash()
		{
			return Collider2D.GetShapeHashDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x000078A2 File Offset: 0x00005AA2
		public int GetShapes(PhysicsShapeGroup2D physicsShapeGroup)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x000078A2 File Offset: 0x00005AA2
		public int GetShapes(PhysicsShapeGroup2D physicsShapeGroup, int shapeIndex, [Optional] int shapeCount)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x0600046D RID: 1133 RVA: 0x0000A6A3 File Offset: 0x000088A3
		public ColliderErrorState2D errorState
		{
			get
			{
				return Collider2D.get_errorStateDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x0600046E RID: 1134 RVA: 0x0000A6B5 File Offset: 0x000088B5
		public bool compositeCapable
		{
			get
			{
				return Collider2D.get_compositeCapableDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x0600046F RID: 1135 RVA: 0x0000A6C8 File Offset: 0x000088C8
		// (set) Token: 0x06000470 RID: 1136 RVA: 0x0000A6FD File Offset: 0x000088FD
		public PhysicsMaterial2D sharedMaterial
		{
			get
			{
				IntPtr intPtr = Collider2D.get_sharedMaterialDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PhysicsMaterial2D>(intPtr2) : null;
			}
			set
			{
				Collider2D.set_sharedMaterialDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000471 RID: 1137 RVA: 0x0000A718 File Offset: 0x00008918
		public float friction
		{
			get
			{
				return Collider2D.get_frictionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000472 RID: 1138 RVA: 0x0000A72A File Offset: 0x0000892A
		public float bounciness
		{
			get
			{
				return Collider2D.get_bouncinessDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x0000A73C File Offset: 0x0000893C
		public bool IsTouching(Collider2D collider)
		{
			return Collider2D.IsTouchingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(collider));
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x0000A758 File Offset: 0x00008958
		public bool IsTouching(Collider2D collider, ContactFilter2D contactFilter)
		{
			return this.IsTouching_OtherColliderWithFilter(collider, contactFilter);
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x0000A772 File Offset: 0x00008972
		public bool IsTouching_OtherColliderWithFilter(Collider2D collider, ContactFilter2D contactFilter)
		{
			return this.IsTouching_OtherColliderWithFilter_Injected(collider, ref contactFilter);
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x0000A780 File Offset: 0x00008980
		public bool IsTouching(ContactFilter2D contactFilter)
		{
			return this.IsTouching_AnyColliderWithFilter(contactFilter);
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x0000A799 File Offset: 0x00008999
		public bool IsTouching_AnyColliderWithFilter(ContactFilter2D contactFilter)
		{
			return this.IsTouching_AnyColliderWithFilter_Injected(ref contactFilter);
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x0000A7A4 File Offset: 0x000089A4
		public bool IsTouchingLayers()
		{
			return this.IsTouchingLayers(-1);
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x0000A7BD File Offset: 0x000089BD
		public bool IsTouchingLayers(int layerMask)
		{
			return Collider2D.IsTouchingLayersDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), layerMask);
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x0000A7D4 File Offset: 0x000089D4
		public ColliderDistance2D Distance(Collider2D collider)
		{
			return Physics2D.Distance(this, collider);
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x0000A7F0 File Offset: 0x000089F0
		public int OverlapCollider(ContactFilter2D contactFilter, Il2CppReferenceArray<Collider2D> results)
		{
			return PhysicsScene2D.OverlapCollider(this, contactFilter, results);
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x0000A80C File Offset: 0x00008A0C
		public int OverlapCollider(ContactFilter2D contactFilter, List<Collider2D> results)
		{
			return PhysicsScene2D.OverlapCollider(this, contactFilter, results);
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x0000A828 File Offset: 0x00008A28
		public int GetContacts(Il2CppStructArray<ContactPoint2D> contacts)
		{
			return Physics2D.GetContacts(this, default(ContactFilter2D).NoFilter(), contacts);
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x0000A850 File Offset: 0x00008A50
		public int GetContacts(List<ContactPoint2D> contacts)
		{
			return Physics2D.GetContacts(this, default(ContactFilter2D).NoFilter(), contacts);
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x0000A878 File Offset: 0x00008A78
		public int GetContacts(ContactFilter2D contactFilter, Il2CppStructArray<ContactPoint2D> contacts)
		{
			return Physics2D.GetContacts(this, contactFilter, contacts);
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x0000A894 File Offset: 0x00008A94
		public int GetContacts(ContactFilter2D contactFilter, List<ContactPoint2D> contacts)
		{
			return Physics2D.GetContacts(this, contactFilter, contacts);
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x0000A8B0 File Offset: 0x00008AB0
		public int GetContacts(Il2CppReferenceArray<Collider2D> colliders)
		{
			return Physics2D.GetContacts(this, default(ContactFilter2D).NoFilter(), colliders);
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x0000A8D8 File Offset: 0x00008AD8
		public int GetContacts(List<Collider2D> colliders)
		{
			return Physics2D.GetContacts(this, default(ContactFilter2D).NoFilter(), colliders);
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x0000A900 File Offset: 0x00008B00
		public int GetContacts(ContactFilter2D contactFilter, Il2CppReferenceArray<Collider2D> colliders)
		{
			return Physics2D.GetContacts(this, contactFilter, colliders);
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x0000A91C File Offset: 0x00008B1C
		public int GetContacts(ContactFilter2D contactFilter, List<Collider2D> colliders)
		{
			return Physics2D.GetContacts(this, contactFilter, colliders);
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x0000A938 File Offset: 0x00008B38
		public int Cast(Vector2 direction, Il2CppStructArray<RaycastHit2D> results)
		{
			ContactFilter2D contactFilter2D = default(ContactFilter2D);
			contactFilter2D.useTriggers = Physics2D.queriesHitTriggers;
			contactFilter2D.SetLayerMask(Physics2D.GetLayerCollisionMask(base.gameObject.layer));
			return this.CastArray_Internal(direction, float.PositiveInfinity, contactFilter2D, true, results);
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x0000A98C File Offset: 0x00008B8C
		public int Cast(Vector2 direction, Il2CppStructArray<RaycastHit2D> results, float distance)
		{
			ContactFilter2D contactFilter2D = default(ContactFilter2D);
			contactFilter2D.useTriggers = Physics2D.queriesHitTriggers;
			contactFilter2D.SetLayerMask(Physics2D.GetLayerCollisionMask(base.gameObject.layer));
			return this.CastArray_Internal(direction, distance, contactFilter2D, true, results);
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x0000A9DC File Offset: 0x00008BDC
		public int Cast(Vector2 direction, Il2CppStructArray<RaycastHit2D> results, float distance, bool ignoreSiblingColliders)
		{
			ContactFilter2D contactFilter2D = default(ContactFilter2D);
			contactFilter2D.useTriggers = Physics2D.queriesHitTriggers;
			contactFilter2D.SetLayerMask(Physics2D.GetLayerCollisionMask(base.gameObject.layer));
			return this.CastArray_Internal(direction, distance, contactFilter2D, ignoreSiblingColliders, results);
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x0000AA2C File Offset: 0x00008C2C
		public int Cast(Vector2 direction, ContactFilter2D contactFilter, Il2CppStructArray<RaycastHit2D> results)
		{
			return this.CastArray_Internal(direction, float.PositiveInfinity, contactFilter, true, results);
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x0000AA50 File Offset: 0x00008C50
		public int Cast(Vector2 direction, ContactFilter2D contactFilter, Il2CppStructArray<RaycastHit2D> results, float distance)
		{
			return this.CastArray_Internal(direction, distance, contactFilter, true, results);
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x0000AA70 File Offset: 0x00008C70
		public int Cast(Vector2 direction, ContactFilter2D contactFilter, Il2CppStructArray<RaycastHit2D> results, float distance, bool ignoreSiblingColliders)
		{
			return this.CastArray_Internal(direction, distance, contactFilter, ignoreSiblingColliders, results);
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x0000AA8F File Offset: 0x00008C8F
		public int CastArray_Internal(Vector2 direction, float distance, ContactFilter2D contactFilter, bool ignoreSiblingColliders, Il2CppStructArray<RaycastHit2D> results)
		{
			return this.CastArray_Internal_Injected(ref direction, distance, ref contactFilter, ignoreSiblingColliders, results);
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x0000AAA0 File Offset: 0x00008CA0
		public int Cast(Vector2 direction, ContactFilter2D contactFilter, List<RaycastHit2D> results, [Optional] float distance, [Optional] bool ignoreSiblingColliders)
		{
			return this.CastList_Internal(direction, distance, contactFilter, ignoreSiblingColliders, results);
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x0000AABF File Offset: 0x00008CBF
		public int CastList_Internal(Vector2 direction, float distance, ContactFilter2D contactFilter, bool ignoreSiblingColliders, List<RaycastHit2D> results)
		{
			return this.CastList_Internal_Injected(ref direction, distance, ref contactFilter, ignoreSiblingColliders, results);
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x0000AAD0 File Offset: 0x00008CD0
		public int Raycast(Vector2 direction, Il2CppStructArray<RaycastHit2D> results)
		{
			ContactFilter2D contactFilter2D = ContactFilter2D.CreateLegacyFilter(-1, float.NegativeInfinity, float.PositiveInfinity);
			return this.RaycastArray_Internal(direction, float.PositiveInfinity, contactFilter2D, results);
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x0000AB04 File Offset: 0x00008D04
		public int Raycast(Vector2 direction, Il2CppStructArray<RaycastHit2D> results, float distance)
		{
			ContactFilter2D contactFilter2D = ContactFilter2D.CreateLegacyFilter(-1, float.NegativeInfinity, float.PositiveInfinity);
			return this.RaycastArray_Internal(direction, distance, contactFilter2D, results);
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x0000AB34 File Offset: 0x00008D34
		public int Raycast(Vector2 direction, Il2CppStructArray<RaycastHit2D> results, float distance, int layerMask)
		{
			ContactFilter2D contactFilter2D = ContactFilter2D.CreateLegacyFilter(layerMask, float.NegativeInfinity, float.PositiveInfinity);
			return this.RaycastArray_Internal(direction, distance, contactFilter2D, results);
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x0000AB64 File Offset: 0x00008D64
		public int Raycast(Vector2 direction, Il2CppStructArray<RaycastHit2D> results, float distance, int layerMask, float minDepth)
		{
			ContactFilter2D contactFilter2D = ContactFilter2D.CreateLegacyFilter(layerMask, minDepth, float.PositiveInfinity);
			return this.RaycastArray_Internal(direction, distance, contactFilter2D, results);
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x0000AB90 File Offset: 0x00008D90
		public int Raycast(Vector2 direction, Il2CppStructArray<RaycastHit2D> results, float distance, int layerMask, float minDepth, float maxDepth)
		{
			ContactFilter2D contactFilter2D = ContactFilter2D.CreateLegacyFilter(layerMask, minDepth, maxDepth);
			return this.RaycastArray_Internal(direction, distance, contactFilter2D, results);
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x0000ABB8 File Offset: 0x00008DB8
		public int Raycast(Vector2 direction, ContactFilter2D contactFilter, Il2CppStructArray<RaycastHit2D> results)
		{
			return this.RaycastArray_Internal(direction, float.PositiveInfinity, contactFilter, results);
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x0000ABD8 File Offset: 0x00008DD8
		public int Raycast(Vector2 direction, ContactFilter2D contactFilter, Il2CppStructArray<RaycastHit2D> results, float distance)
		{
			return this.RaycastArray_Internal(direction, distance, contactFilter, results);
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x0000ABF5 File Offset: 0x00008DF5
		public int RaycastArray_Internal(Vector2 direction, float distance, ContactFilter2D contactFilter, Il2CppStructArray<RaycastHit2D> results)
		{
			return this.RaycastArray_Internal_Injected(ref direction, distance, ref contactFilter, results);
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x0000AC04 File Offset: 0x00008E04
		public int Raycast(Vector2 direction, ContactFilter2D contactFilter, List<RaycastHit2D> results, [Optional] float distance)
		{
			return this.RaycastList_Internal(direction, distance, contactFilter, results);
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x0000AC21 File Offset: 0x00008E21
		public int RaycastList_Internal(Vector2 direction, float distance, ContactFilter2D contactFilter, List<RaycastHit2D> results)
		{
			return this.RaycastList_Internal_Injected(ref direction, distance, ref contactFilter, results);
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x0000AC30 File Offset: 0x00008E30
		public Vector2 ClosestPoint(Vector2 position)
		{
			return Physics2D.ClosestPoint(position, this);
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x0000AC49 File Offset: 0x00008E49
		public void set_offset_Injected(ref Vector2 value)
		{
			Collider2D.set_offset_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x0000AC5F File Offset: 0x00008E5F
		public bool IsTouching_OtherColliderWithFilter_Injected(Collider2D collider, ref ContactFilter2D contactFilter)
		{
			return Collider2D.IsTouching_OtherColliderWithFilter_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(collider), ref contactFilter);
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x0000AC7E File Offset: 0x00008E7E
		public bool IsTouching_AnyColliderWithFilter_Injected(ref ContactFilter2D contactFilter)
		{
			return Collider2D.IsTouching_AnyColliderWithFilter_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref contactFilter);
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x0000AC94 File Offset: 0x00008E94
		public int CastArray_Internal_Injected(ref Vector2 direction, float distance, ref ContactFilter2D contactFilter, bool ignoreSiblingColliders, Il2CppStructArray<RaycastHit2D> results)
		{
			return Collider2D.CastArray_Internal_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref direction, distance, ref contactFilter, ignoreSiblingColliders, IL2CPP.Il2CppObjectBaseToPtr(results));
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x0000ACBF File Offset: 0x00008EBF
		public int CastList_Internal_Injected(ref Vector2 direction, float distance, ref ContactFilter2D contactFilter, bool ignoreSiblingColliders, List<RaycastHit2D> results)
		{
			return Collider2D.CastList_Internal_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref direction, distance, ref contactFilter, ignoreSiblingColliders, IL2CPP.Il2CppObjectBaseToPtr(results));
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x0000ACEA File Offset: 0x00008EEA
		public int RaycastArray_Internal_Injected(ref Vector2 direction, float distance, ref ContactFilter2D contactFilter, Il2CppStructArray<RaycastHit2D> results)
		{
			return Collider2D.RaycastArray_Internal_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref direction, distance, ref contactFilter, IL2CPP.Il2CppObjectBaseToPtr(results));
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x0000AD11 File Offset: 0x00008F11
		public int RaycastList_Internal_Injected(ref Vector2 direction, float distance, ref ContactFilter2D contactFilter, List<RaycastHit2D> results)
		{
			return Collider2D.RaycastList_Internal_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref direction, distance, ref contactFilter, IL2CPP.Il2CppObjectBaseToPtr(results));
		}

		// Token: 0x04000140 RID: 320
		private static readonly IntPtr NativeMethodInfoPtr_get_isTrigger_Public_get_Boolean_0;

		// Token: 0x04000141 RID: 321
		private static readonly IntPtr NativeMethodInfoPtr_get_offset_Public_get_Vector2_0;

		// Token: 0x04000142 RID: 322
		private static readonly IntPtr NativeMethodInfoPtr_get_bounds_Public_get_Bounds_0;

		// Token: 0x04000143 RID: 323
		private static readonly IntPtr NativeMethodInfoPtr_OverlapPoint_Public_Boolean_Vector2_0;

		// Token: 0x04000144 RID: 324
		private static readonly IntPtr NativeMethodInfoPtr_get_offset_Injected_Private_Void_byref_Vector2_0;

		// Token: 0x04000145 RID: 325
		private static readonly IntPtr NativeMethodInfoPtr_get_bounds_Injected_Private_Void_byref_Bounds_0;

		// Token: 0x04000146 RID: 326
		private static readonly IntPtr NativeMethodInfoPtr_OverlapPoint_Injected_Private_Boolean_byref_Vector2_0;

		// Token: 0x04000147 RID: 327
		private static readonly Collider2D.get_densityDelegate get_densityDelegateField;

		// Token: 0x04000148 RID: 328
		private static readonly Collider2D.set_densityDelegate set_densityDelegateField;

		// Token: 0x04000149 RID: 329
		private static readonly Collider2D.set_isTriggerDelegate set_isTriggerDelegateField;

		// Token: 0x0400014A RID: 330
		private static readonly Collider2D.get_usedByEffectorDelegate get_usedByEffectorDelegateField;

		// Token: 0x0400014B RID: 331
		private static readonly Collider2D.set_usedByEffectorDelegate set_usedByEffectorDelegateField;

		// Token: 0x0400014C RID: 332
		private static readonly Collider2D.get_usedByCompositeDelegate get_usedByCompositeDelegateField;

		// Token: 0x0400014D RID: 333
		private static readonly Collider2D.set_usedByCompositeDelegate set_usedByCompositeDelegateField;

		// Token: 0x0400014E RID: 334
		private static readonly Collider2D.get_compositeDelegate get_compositeDelegateField;

		// Token: 0x0400014F RID: 335
		private static readonly Collider2D.get_attachedRigidbodyDelegate get_attachedRigidbodyDelegateField;

		// Token: 0x04000150 RID: 336
		private static readonly Collider2D.get_shapeCountDelegate get_shapeCountDelegateField;

		// Token: 0x04000151 RID: 337
		private static readonly Collider2D.CreateMeshDelegate CreateMeshDelegateField;

		// Token: 0x04000152 RID: 338
		private static readonly Collider2D.GetShapeHashDelegate GetShapeHashDelegateField;

		// Token: 0x04000153 RID: 339
		private static readonly Collider2D.get_errorStateDelegate get_errorStateDelegateField;

		// Token: 0x04000154 RID: 340
		private static readonly Collider2D.get_compositeCapableDelegate get_compositeCapableDelegateField;

		// Token: 0x04000155 RID: 341
		private static readonly Collider2D.get_sharedMaterialDelegate get_sharedMaterialDelegateField;

		// Token: 0x04000156 RID: 342
		private static readonly Collider2D.set_sharedMaterialDelegate set_sharedMaterialDelegateField;

		// Token: 0x04000157 RID: 343
		private static readonly Collider2D.get_frictionDelegate get_frictionDelegateField;

		// Token: 0x04000158 RID: 344
		private static readonly Collider2D.get_bouncinessDelegate get_bouncinessDelegateField;

		// Token: 0x04000159 RID: 345
		private static readonly Collider2D.IsTouchingDelegate IsTouchingDelegateField;

		// Token: 0x0400015A RID: 346
		private static readonly Collider2D.IsTouchingLayersDelegate IsTouchingLayersDelegateField;

		// Token: 0x0400015B RID: 347
		private static readonly Collider2D.set_offset_InjectedDelegate set_offset_InjectedDelegateField;

		// Token: 0x0400015C RID: 348
		private static readonly Collider2D.IsTouching_OtherColliderWithFilter_InjectedDelegate IsTouching_OtherColliderWithFilter_InjectedDelegateField;

		// Token: 0x0400015D RID: 349
		private static readonly Collider2D.IsTouching_AnyColliderWithFilter_InjectedDelegate IsTouching_AnyColliderWithFilter_InjectedDelegateField;

		// Token: 0x0400015E RID: 350
		private static readonly Collider2D.CastArray_Internal_InjectedDelegate CastArray_Internal_InjectedDelegateField;

		// Token: 0x0400015F RID: 351
		private static readonly Collider2D.CastList_Internal_InjectedDelegate CastList_Internal_InjectedDelegateField;

		// Token: 0x04000160 RID: 352
		private static readonly Collider2D.RaycastArray_Internal_InjectedDelegate RaycastArray_Internal_InjectedDelegateField;

		// Token: 0x04000161 RID: 353
		private static readonly Collider2D.RaycastList_Internal_InjectedDelegate RaycastList_Internal_InjectedDelegateField;

		// Token: 0x020000D4 RID: 212
		// (Invoke) Token: 0x060004A1 RID: 1185
		private delegate float get_densityDelegate(IntPtr @this);

		// Token: 0x020000D5 RID: 213
		// (Invoke) Token: 0x060004A3 RID: 1187
		private delegate void set_densityDelegate(IntPtr @this, float value);

		// Token: 0x020000D6 RID: 214
		// (Invoke) Token: 0x060004A5 RID: 1189
		private delegate void set_isTriggerDelegate(IntPtr @this, bool value);

		// Token: 0x020000D7 RID: 215
		// (Invoke) Token: 0x060004A7 RID: 1191
		private delegate bool get_usedByEffectorDelegate(IntPtr @this);

		// Token: 0x020000D8 RID: 216
		// (Invoke) Token: 0x060004A9 RID: 1193
		private delegate void set_usedByEffectorDelegate(IntPtr @this, bool value);

		// Token: 0x020000D9 RID: 217
		// (Invoke) Token: 0x060004AB RID: 1195
		private delegate bool get_usedByCompositeDelegate(IntPtr @this);

		// Token: 0x020000DA RID: 218
		// (Invoke) Token: 0x060004AD RID: 1197
		private delegate void set_usedByCompositeDelegate(IntPtr @this, bool value);

		// Token: 0x020000DB RID: 219
		// (Invoke) Token: 0x060004AF RID: 1199
		private delegate IntPtr get_compositeDelegate(IntPtr @this);

		// Token: 0x020000DC RID: 220
		// (Invoke) Token: 0x060004B1 RID: 1201
		private delegate IntPtr get_attachedRigidbodyDelegate(IntPtr @this);

		// Token: 0x020000DD RID: 221
		// (Invoke) Token: 0x060004B3 RID: 1203
		private delegate int get_shapeCountDelegate(IntPtr @this);

		// Token: 0x020000DE RID: 222
		// (Invoke) Token: 0x060004B5 RID: 1205
		private delegate IntPtr CreateMeshDelegate(IntPtr @this, bool useBodyPosition, bool useBodyRotation);

		// Token: 0x020000DF RID: 223
		// (Invoke) Token: 0x060004B7 RID: 1207
		private delegate uint GetShapeHashDelegate(IntPtr @this);

		// Token: 0x020000E0 RID: 224
		// (Invoke) Token: 0x060004B9 RID: 1209
		private delegate ColliderErrorState2D get_errorStateDelegate(IntPtr @this);

		// Token: 0x020000E1 RID: 225
		// (Invoke) Token: 0x060004BB RID: 1211
		private delegate bool get_compositeCapableDelegate(IntPtr @this);

		// Token: 0x020000E2 RID: 226
		// (Invoke) Token: 0x060004BD RID: 1213
		private delegate IntPtr get_sharedMaterialDelegate(IntPtr @this);

		// Token: 0x020000E3 RID: 227
		// (Invoke) Token: 0x060004BF RID: 1215
		private delegate void set_sharedMaterialDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020000E4 RID: 228
		// (Invoke) Token: 0x060004C1 RID: 1217
		private delegate float get_frictionDelegate(IntPtr @this);

		// Token: 0x020000E5 RID: 229
		// (Invoke) Token: 0x060004C3 RID: 1219
		private delegate float get_bouncinessDelegate(IntPtr @this);

		// Token: 0x020000E6 RID: 230
		// (Invoke) Token: 0x060004C5 RID: 1221
		private delegate bool IsTouchingDelegate(IntPtr @this, IntPtr collider);

		// Token: 0x020000E7 RID: 231
		// (Invoke) Token: 0x060004C7 RID: 1223
		private delegate bool IsTouchingLayersDelegate(IntPtr @this, int layerMask);

		// Token: 0x020000E8 RID: 232
		// (Invoke) Token: 0x060004C9 RID: 1225
		private delegate void set_offset_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020000E9 RID: 233
		// (Invoke) Token: 0x060004CB RID: 1227
		private delegate bool IsTouching_OtherColliderWithFilter_InjectedDelegate(IntPtr @this, IntPtr collider, IntPtr contactFilter);

		// Token: 0x020000EA RID: 234
		// (Invoke) Token: 0x060004CD RID: 1229
		private delegate bool IsTouching_AnyColliderWithFilter_InjectedDelegate(IntPtr @this, IntPtr contactFilter);

		// Token: 0x020000EB RID: 235
		// (Invoke) Token: 0x060004CF RID: 1231
		private delegate int CastArray_Internal_InjectedDelegate(IntPtr @this, IntPtr direction, float distance, IntPtr contactFilter, bool ignoreSiblingColliders, IntPtr results);

		// Token: 0x020000EC RID: 236
		// (Invoke) Token: 0x060004D1 RID: 1233
		private delegate int CastList_Internal_InjectedDelegate(IntPtr @this, IntPtr direction, float distance, IntPtr contactFilter, bool ignoreSiblingColliders, IntPtr results);

		// Token: 0x020000ED RID: 237
		// (Invoke) Token: 0x060004D3 RID: 1235
		private delegate int RaycastArray_Internal_InjectedDelegate(IntPtr @this, IntPtr direction, float distance, IntPtr contactFilter, IntPtr results);

		// Token: 0x020000EE RID: 238
		// (Invoke) Token: 0x060004D5 RID: 1237
		private delegate int RaycastList_Internal_InjectedDelegate(IntPtr @this, IntPtr direction, float distance, IntPtr contactFilter, IntPtr results);
	}
}
