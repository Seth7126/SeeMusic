using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine
{
	// Token: 0x02000081 RID: 129
	public class Collider : Component
	{
		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060002CD RID: 717 RVA: 0x00007604 File Offset: 0x00005804
		// (set) Token: 0x060002CE RID: 718 RVA: 0x00007654 File Offset: 0x00005854
		public unsafe bool enabled
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1175672, RefRangeEnd = 1175673, XrefRangeStart = 1175670, XrefRangeEnd = 1175672, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Collider.NativeMethodInfoPtr_get_enabled_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1175675, RefRangeEnd = 1175678, XrefRangeStart = 1175673, XrefRangeEnd = 1175675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Collider.NativeMethodInfoPtr_set_enabled_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060002CF RID: 719 RVA: 0x000076A8 File Offset: 0x000058A8
		public unsafe Rigidbody attachedRigidbody
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175678, XrefRangeEnd = 1175680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Collider.NativeMethodInfoPtr_get_attachedRigidbody_Public_get_Rigidbody_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Rigidbody>(intPtr3) : null;
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060002DB RID: 731 RVA: 0x00007C5D File Offset: 0x00005E5D
		// (set) Token: 0x060002D0 RID: 720 RVA: 0x00007700 File Offset: 0x00005900
		public unsafe bool isTrigger
		{
			get
			{
				return Collider.get_isTriggerDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1175682, RefRangeEnd = 1175683, XrefRangeStart = 1175680, XrefRangeEnd = 1175682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Collider.NativeMethodInfoPtr_set_isTrigger_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x00007754 File Offset: 0x00005954
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1175685, RefRangeEnd = 1175686, XrefRangeStart = 1175683, XrefRangeEnd = 1175685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector3 ClosestPoint(Vector3 position)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Collider.NativeMethodInfoPtr_ClosestPoint_Public_Vector3_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060002D2 RID: 722 RVA: 0x000077B8 File Offset: 0x000059B8
		public unsafe Bounds bounds
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 1175688, RefRangeEnd = 1175695, XrefRangeStart = 1175686, XrefRangeEnd = 1175688, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Collider.NativeMethodInfoPtr_get_bounds_Public_get_Bounds_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x00007808 File Offset: 0x00005A08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175695, XrefRangeEnd = 1175697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RaycastHit Raycast(Ray ray, float maxDistance, ref bool hasHit)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ray;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxDistance;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &hasHit;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Collider.NativeMethodInfoPtr_Raycast_Private_RaycastHit_Ray_Single_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x00007894 File Offset: 0x00005A94
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1175699, RefRangeEnd = 1175700, XrefRangeStart = 1175697, XrefRangeEnd = 1175699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Raycast(Ray ray, out RaycastHit hitInfo, float maxDistance)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ray;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &hitInfo;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxDistance;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Collider.NativeMethodInfoPtr_Raycast_Public_Boolean_Ray_byref_RaycastHit_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x00007920 File Offset: 0x00005B20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175700, XrefRangeEnd = 1175702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClosestPoint_Injected(ref Vector3 position, out Vector3 ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Collider.NativeMethodInfoPtr_ClosestPoint_Injected_Private_Void_byref_Vector3_byref_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x0000798C File Offset: 0x00005B8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175702, XrefRangeEnd = 1175704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void get_bounds_Injected(out Bounds ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Collider.NativeMethodInfoPtr_get_bounds_Injected_Private_Void_byref_Bounds_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x000079E4 File Offset: 0x00005BE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175704, XrefRangeEnd = 1175706, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Raycast_Injected(ref Ray ray, float maxDistance, ref bool hasHit, out RaycastHit ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ray;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxDistance;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &hasHit;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Collider.NativeMethodInfoPtr_Raycast_Injected_Private_Void_byref_Ray_Single_byref_Boolean_byref_RaycastHit_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x00007A74 File Offset: 0x00005C74
		// Note: this type is marked as 'beforefieldinit'.
		static Collider()
		{
			Il2CppClassPointerStore<Collider>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.PhysicsModule.dll", "UnityEngine", "Collider");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Collider>.NativeClassPtr);
			Collider.NativeMethodInfoPtr_get_enabled_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Collider>.NativeClassPtr, 100663351);
			Collider.NativeMethodInfoPtr_set_enabled_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Collider>.NativeClassPtr, 100663352);
			Collider.NativeMethodInfoPtr_get_attachedRigidbody_Public_get_Rigidbody_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Collider>.NativeClassPtr, 100663353);
			Collider.NativeMethodInfoPtr_set_isTrigger_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Collider>.NativeClassPtr, 100663354);
			Collider.NativeMethodInfoPtr_ClosestPoint_Public_Vector3_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Collider>.NativeClassPtr, 100663355);
			Collider.NativeMethodInfoPtr_get_bounds_Public_get_Bounds_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Collider>.NativeClassPtr, 100663356);
			Collider.NativeMethodInfoPtr_Raycast_Private_RaycastHit_Ray_Single_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Collider>.NativeClassPtr, 100663357);
			Collider.NativeMethodInfoPtr_Raycast_Public_Boolean_Ray_byref_RaycastHit_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Collider>.NativeClassPtr, 100663358);
			Collider.NativeMethodInfoPtr_ClosestPoint_Injected_Private_Void_byref_Vector3_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Collider>.NativeClassPtr, 100663359);
			Collider.NativeMethodInfoPtr_get_bounds_Injected_Private_Void_byref_Bounds_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Collider>.NativeClassPtr, 100663360);
			Collider.NativeMethodInfoPtr_Raycast_Injected_Private_Void_byref_Ray_Single_byref_Boolean_byref_RaycastHit_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Collider>.NativeClassPtr, 100663361);
			Collider.get_attachedArticulationBodyDelegateField = IL2CPP.ResolveICall<Collider.get_attachedArticulationBodyDelegate>("UnityEngine.Collider::get_attachedArticulationBody");
			Collider.get_isTriggerDelegateField = IL2CPP.ResolveICall<Collider.get_isTriggerDelegate>("UnityEngine.Collider::get_isTrigger");
			Collider.get_contactOffsetDelegateField = IL2CPP.ResolveICall<Collider.get_contactOffsetDelegate>("UnityEngine.Collider::get_contactOffset");
			Collider.set_contactOffsetDelegateField = IL2CPP.ResolveICall<Collider.set_contactOffsetDelegate>("UnityEngine.Collider::set_contactOffset");
			Collider.get_hasModifiableContactsDelegateField = IL2CPP.ResolveICall<Collider.get_hasModifiableContactsDelegate>("UnityEngine.Collider::get_hasModifiableContacts");
			Collider.set_hasModifiableContactsDelegateField = IL2CPP.ResolveICall<Collider.set_hasModifiableContactsDelegate>("UnityEngine.Collider::set_hasModifiableContacts");
			Collider.get_sharedMaterialDelegateField = IL2CPP.ResolveICall<Collider.get_sharedMaterialDelegate>("UnityEngine.Collider::get_sharedMaterial");
			Collider.set_sharedMaterialDelegateField = IL2CPP.ResolveICall<Collider.set_sharedMaterialDelegate>("UnityEngine.Collider::set_sharedMaterial");
			Collider.get_materialDelegateField = IL2CPP.ResolveICall<Collider.get_materialDelegate>("UnityEngine.Collider::get_material");
			Collider.set_materialDelegateField = IL2CPP.ResolveICall<Collider.set_materialDelegate>("UnityEngine.Collider::set_material");
			Collider.Internal_ClosestPointOnBounds_InjectedDelegateField = IL2CPP.ResolveICall<Collider.Internal_ClosestPointOnBounds_InjectedDelegate>("UnityEngine.Collider::Internal_ClosestPointOnBounds_Injected");
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x00006C61 File Offset: 0x00004E61
		public Collider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060002DA RID: 730 RVA: 0x00007C28 File Offset: 0x00005E28
		public ArticulationBody attachedArticulationBody
		{
			get
			{
				IntPtr intPtr = Collider.get_attachedArticulationBodyDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArticulationBody>(intPtr2) : null;
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060002DC RID: 732 RVA: 0x00007C6F File Offset: 0x00005E6F
		// (set) Token: 0x060002DD RID: 733 RVA: 0x00007C81 File Offset: 0x00005E81
		public float contactOffset
		{
			get
			{
				return Collider.get_contactOffsetDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Collider.set_contactOffsetDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060002DE RID: 734 RVA: 0x00007C97 File Offset: 0x00005E97
		// (set) Token: 0x060002DF RID: 735 RVA: 0x00007CA9 File Offset: 0x00005EA9
		public bool hasModifiableContacts
		{
			get
			{
				return Collider.get_hasModifiableContactsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Collider.set_hasModifiableContactsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060002E0 RID: 736 RVA: 0x00007CC0 File Offset: 0x00005EC0
		// (set) Token: 0x060002E1 RID: 737 RVA: 0x00007CF5 File Offset: 0x00005EF5
		public PhysicMaterial sharedMaterial
		{
			get
			{
				IntPtr intPtr = Collider.get_sharedMaterialDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PhysicMaterial>(intPtr2) : null;
			}
			set
			{
				Collider.set_sharedMaterialDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060002E2 RID: 738 RVA: 0x00007D10 File Offset: 0x00005F10
		// (set) Token: 0x060002E3 RID: 739 RVA: 0x00007D45 File Offset: 0x00005F45
		public PhysicMaterial material
		{
			get
			{
				IntPtr intPtr = Collider.get_materialDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PhysicMaterial>(intPtr2) : null;
			}
			set
			{
				Collider.set_materialDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x00007D60 File Offset: 0x00005F60
		public void Internal_ClosestPointOnBounds(Vector3 point, ref Vector3 outPos, ref float distance)
		{
			this.Internal_ClosestPointOnBounds_Injected(ref point, ref outPos, ref distance);
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x00007D6C File Offset: 0x00005F6C
		public Vector3 ClosestPointOnBounds(Vector3 position)
		{
			float num = 0f;
			Vector3 zero = Vector3.zero;
			this.Internal_ClosestPointOnBounds(position, ref zero, ref num);
			return zero;
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x00007D97 File Offset: 0x00005F97
		public void Internal_ClosestPointOnBounds_Injected(ref Vector3 point, ref Vector3 outPos, ref float distance)
		{
			Collider.Internal_ClosestPointOnBounds_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref point, ref outPos, ref distance);
		}

		// Token: 0x040000EE RID: 238
		private static readonly IntPtr NativeMethodInfoPtr_get_enabled_Public_get_Boolean_0;

		// Token: 0x040000EF RID: 239
		private static readonly IntPtr NativeMethodInfoPtr_set_enabled_Public_set_Void_Boolean_0;

		// Token: 0x040000F0 RID: 240
		private static readonly IntPtr NativeMethodInfoPtr_get_attachedRigidbody_Public_get_Rigidbody_0;

		// Token: 0x040000F1 RID: 241
		private static readonly IntPtr NativeMethodInfoPtr_set_isTrigger_Public_set_Void_Boolean_0;

		// Token: 0x040000F2 RID: 242
		private static readonly IntPtr NativeMethodInfoPtr_ClosestPoint_Public_Vector3_Vector3_0;

		// Token: 0x040000F3 RID: 243
		private static readonly IntPtr NativeMethodInfoPtr_get_bounds_Public_get_Bounds_0;

		// Token: 0x040000F4 RID: 244
		private static readonly IntPtr NativeMethodInfoPtr_Raycast_Private_RaycastHit_Ray_Single_byref_Boolean_0;

		// Token: 0x040000F5 RID: 245
		private static readonly IntPtr NativeMethodInfoPtr_Raycast_Public_Boolean_Ray_byref_RaycastHit_Single_0;

		// Token: 0x040000F6 RID: 246
		private static readonly IntPtr NativeMethodInfoPtr_ClosestPoint_Injected_Private_Void_byref_Vector3_byref_Vector3_0;

		// Token: 0x040000F7 RID: 247
		private static readonly IntPtr NativeMethodInfoPtr_get_bounds_Injected_Private_Void_byref_Bounds_0;

		// Token: 0x040000F8 RID: 248
		private static readonly IntPtr NativeMethodInfoPtr_Raycast_Injected_Private_Void_byref_Ray_Single_byref_Boolean_byref_RaycastHit_0;

		// Token: 0x040000F9 RID: 249
		private static readonly Collider.get_attachedArticulationBodyDelegate get_attachedArticulationBodyDelegateField;

		// Token: 0x040000FA RID: 250
		private static readonly Collider.get_isTriggerDelegate get_isTriggerDelegateField;

		// Token: 0x040000FB RID: 251
		private static readonly Collider.get_contactOffsetDelegate get_contactOffsetDelegateField;

		// Token: 0x040000FC RID: 252
		private static readonly Collider.set_contactOffsetDelegate set_contactOffsetDelegateField;

		// Token: 0x040000FD RID: 253
		private static readonly Collider.get_hasModifiableContactsDelegate get_hasModifiableContactsDelegateField;

		// Token: 0x040000FE RID: 254
		private static readonly Collider.set_hasModifiableContactsDelegate set_hasModifiableContactsDelegateField;

		// Token: 0x040000FF RID: 255
		private static readonly Collider.get_sharedMaterialDelegate get_sharedMaterialDelegateField;

		// Token: 0x04000100 RID: 256
		private static readonly Collider.set_sharedMaterialDelegate set_sharedMaterialDelegateField;

		// Token: 0x04000101 RID: 257
		private static readonly Collider.get_materialDelegate get_materialDelegateField;

		// Token: 0x04000102 RID: 258
		private static readonly Collider.set_materialDelegate set_materialDelegateField;

		// Token: 0x04000103 RID: 259
		private static readonly Collider.Internal_ClosestPointOnBounds_InjectedDelegate Internal_ClosestPointOnBounds_InjectedDelegateField;

		// Token: 0x02000082 RID: 130
		// (Invoke) Token: 0x060002E8 RID: 744
		private delegate IntPtr get_attachedArticulationBodyDelegate(IntPtr @this);

		// Token: 0x02000083 RID: 131
		// (Invoke) Token: 0x060002EA RID: 746
		private delegate bool get_isTriggerDelegate(IntPtr @this);

		// Token: 0x02000084 RID: 132
		// (Invoke) Token: 0x060002EC RID: 748
		private delegate float get_contactOffsetDelegate(IntPtr @this);

		// Token: 0x02000085 RID: 133
		// (Invoke) Token: 0x060002EE RID: 750
		private delegate void set_contactOffsetDelegate(IntPtr @this, float value);

		// Token: 0x02000086 RID: 134
		// (Invoke) Token: 0x060002F0 RID: 752
		private delegate bool get_hasModifiableContactsDelegate(IntPtr @this);

		// Token: 0x02000087 RID: 135
		// (Invoke) Token: 0x060002F2 RID: 754
		private delegate void set_hasModifiableContactsDelegate(IntPtr @this, bool value);

		// Token: 0x02000088 RID: 136
		// (Invoke) Token: 0x060002F4 RID: 756
		private delegate IntPtr get_sharedMaterialDelegate(IntPtr @this);

		// Token: 0x02000089 RID: 137
		// (Invoke) Token: 0x060002F6 RID: 758
		private delegate void set_sharedMaterialDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200008A RID: 138
		// (Invoke) Token: 0x060002F8 RID: 760
		private delegate IntPtr get_materialDelegate(IntPtr @this);

		// Token: 0x0200008B RID: 139
		// (Invoke) Token: 0x060002FA RID: 762
		private delegate void set_materialDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200008C RID: 140
		// (Invoke) Token: 0x060002FC RID: 764
		private delegate void Internal_ClosestPointOnBounds_InjectedDelegate(IntPtr @this, IntPtr point, IntPtr outPos, IntPtr distance);
	}
}
