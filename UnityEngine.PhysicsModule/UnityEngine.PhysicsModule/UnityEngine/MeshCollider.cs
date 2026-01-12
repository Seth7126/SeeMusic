using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine
{
	// Token: 0x020000A4 RID: 164
	public class MeshCollider : Collider
	{
		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000351 RID: 849 RVA: 0x000083B0 File Offset: 0x000065B0
		// (set) Token: 0x06000347 RID: 839 RVA: 0x0000822C File Offset: 0x0000642C
		public unsafe Mesh sharedMesh
		{
			get
			{
				IntPtr intPtr = MeshCollider.get_sharedMeshDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1175713, RefRangeEnd = 1175714, XrefRangeStart = 1175711, XrefRangeEnd = 1175713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshCollider.NativeMethodInfoPtr_set_sharedMesh_Public_set_Void_Mesh_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000352 RID: 850 RVA: 0x000083E5 File Offset: 0x000065E5
		// (set) Token: 0x06000348 RID: 840 RVA: 0x00008288 File Offset: 0x00006488
		public unsafe bool convex
		{
			get
			{
				return MeshCollider.get_convexDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1175716, RefRangeEnd = 1175717, XrefRangeStart = 1175714, XrefRangeEnd = 1175716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshCollider.NativeMethodInfoPtr_set_convex_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000349 RID: 841 RVA: 0x000082DC File Offset: 0x000064DC
		// Note: this type is marked as 'beforefieldinit'.
		static MeshCollider()
		{
			Il2CppClassPointerStore<MeshCollider>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.PhysicsModule.dll", "UnityEngine", "MeshCollider");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MeshCollider>.NativeClassPtr);
			MeshCollider.NativeMethodInfoPtr_set_sharedMesh_Public_set_Void_Mesh_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshCollider>.NativeClassPtr, 100663364);
			MeshCollider.NativeMethodInfoPtr_set_convex_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshCollider>.NativeClassPtr, 100663365);
			MeshCollider.get_sharedMeshDelegateField = IL2CPP.ResolveICall<MeshCollider.get_sharedMeshDelegate>("UnityEngine.MeshCollider::get_sharedMesh");
			MeshCollider.get_convexDelegateField = IL2CPP.ResolveICall<MeshCollider.get_convexDelegate>("UnityEngine.MeshCollider::get_convex");
			MeshCollider.get_cookingOptionsDelegateField = IL2CPP.ResolveICall<MeshCollider.get_cookingOptionsDelegate>("UnityEngine.MeshCollider::get_cookingOptions");
			MeshCollider.set_cookingOptionsDelegateField = IL2CPP.ResolveICall<MeshCollider.set_cookingOptionsDelegate>("UnityEngine.MeshCollider::set_cookingOptions");
		}

		// Token: 0x0600034A RID: 842 RVA: 0x00008022 File Offset: 0x00006222
		public MeshCollider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x0600034B RID: 843 RVA: 0x00008370 File Offset: 0x00006570
		// (set) Token: 0x0600034C RID: 844 RVA: 0x000044A7 File Offset: 0x000026A7
		public bool smoothSphereCollisions
		{
			get
			{
				return true;
			}
			set
			{
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x0600034D RID: 845 RVA: 0x00008384 File Offset: 0x00006584
		// (set) Token: 0x0600034E RID: 846 RVA: 0x000044A7 File Offset: 0x000026A7
		public float skinWidth
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x0600034F RID: 847 RVA: 0x0000839C File Offset: 0x0000659C
		// (set) Token: 0x06000350 RID: 848 RVA: 0x000044A7 File Offset: 0x000026A7
		public bool inflateMesh
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000353 RID: 851 RVA: 0x000083F7 File Offset: 0x000065F7
		// (set) Token: 0x06000354 RID: 852 RVA: 0x00008409 File Offset: 0x00006609
		public MeshColliderCookingOptions cookingOptions
		{
			get
			{
				return MeshCollider.get_cookingOptionsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				MeshCollider.set_cookingOptionsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x0400011C RID: 284
		private static readonly IntPtr NativeMethodInfoPtr_set_sharedMesh_Public_set_Void_Mesh_0;

		// Token: 0x0400011D RID: 285
		private static readonly IntPtr NativeMethodInfoPtr_set_convex_Public_set_Void_Boolean_0;

		// Token: 0x0400011E RID: 286
		private static readonly MeshCollider.get_sharedMeshDelegate get_sharedMeshDelegateField;

		// Token: 0x0400011F RID: 287
		private static readonly MeshCollider.get_convexDelegate get_convexDelegateField;

		// Token: 0x04000120 RID: 288
		private static readonly MeshCollider.get_cookingOptionsDelegate get_cookingOptionsDelegateField;

		// Token: 0x04000121 RID: 289
		private static readonly MeshCollider.set_cookingOptionsDelegate set_cookingOptionsDelegateField;

		// Token: 0x020000A5 RID: 165
		// (Invoke) Token: 0x06000356 RID: 854
		private delegate IntPtr get_sharedMeshDelegate(IntPtr @this);

		// Token: 0x020000A6 RID: 166
		// (Invoke) Token: 0x06000358 RID: 856
		private delegate bool get_convexDelegate(IntPtr @this);

		// Token: 0x020000A7 RID: 167
		// (Invoke) Token: 0x0600035A RID: 858
		private delegate MeshColliderCookingOptions get_cookingOptionsDelegate(IntPtr @this);

		// Token: 0x020000A8 RID: 168
		// (Invoke) Token: 0x0600035C RID: 860
		private delegate void set_cookingOptionsDelegate(IntPtr @this, MeshColliderCookingOptions value);
	}
}
