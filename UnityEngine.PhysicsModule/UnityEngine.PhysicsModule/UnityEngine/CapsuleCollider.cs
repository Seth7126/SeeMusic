using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x020000A9 RID: 169
	public class CapsuleCollider : Collider
	{
		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000364 RID: 868 RVA: 0x00008588 File Offset: 0x00006788
		// (set) Token: 0x0600035D RID: 861 RVA: 0x00008420 File Offset: 0x00006620
		public unsafe float height
		{
			get
			{
				return CapsuleCollider.get_heightDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1175719, RefRangeEnd = 1175723, XrefRangeStart = 1175717, XrefRangeEnd = 1175719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CapsuleCollider.NativeMethodInfoPtr_set_height_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600035E RID: 862 RVA: 0x00008474 File Offset: 0x00006674
		// Note: this type is marked as 'beforefieldinit'.
		static CapsuleCollider()
		{
			Il2CppClassPointerStore<CapsuleCollider>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.PhysicsModule.dll", "UnityEngine", "CapsuleCollider");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CapsuleCollider>.NativeClassPtr);
			CapsuleCollider.NativeMethodInfoPtr_set_height_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CapsuleCollider>.NativeClassPtr, 100663366);
			CapsuleCollider.get_radiusDelegateField = IL2CPP.ResolveICall<CapsuleCollider.get_radiusDelegate>("UnityEngine.CapsuleCollider::get_radius");
			CapsuleCollider.set_radiusDelegateField = IL2CPP.ResolveICall<CapsuleCollider.set_radiusDelegate>("UnityEngine.CapsuleCollider::set_radius");
			CapsuleCollider.get_heightDelegateField = IL2CPP.ResolveICall<CapsuleCollider.get_heightDelegate>("UnityEngine.CapsuleCollider::get_height");
			CapsuleCollider.get_directionDelegateField = IL2CPP.ResolveICall<CapsuleCollider.get_directionDelegate>("UnityEngine.CapsuleCollider::get_direction");
			CapsuleCollider.set_directionDelegateField = IL2CPP.ResolveICall<CapsuleCollider.set_directionDelegate>("UnityEngine.CapsuleCollider::set_direction");
			CapsuleCollider.get_center_InjectedDelegateField = IL2CPP.ResolveICall<CapsuleCollider.get_center_InjectedDelegate>("UnityEngine.CapsuleCollider::get_center_Injected");
			CapsuleCollider.set_center_InjectedDelegateField = IL2CPP.ResolveICall<CapsuleCollider.set_center_InjectedDelegate>("UnityEngine.CapsuleCollider::set_center_Injected");
			CapsuleCollider.GetGlobalExtents_InjectedDelegateField = IL2CPP.ResolveICall<CapsuleCollider.GetGlobalExtents_InjectedDelegate>("UnityEngine.CapsuleCollider::GetGlobalExtents_Injected");
			CapsuleCollider.CalculateTransform_InjectedDelegateField = IL2CPP.ResolveICall<CapsuleCollider.CalculateTransform_InjectedDelegate>("UnityEngine.CapsuleCollider::CalculateTransform_Injected");
		}

		// Token: 0x0600035F RID: 863 RVA: 0x00008022 File Offset: 0x00006222
		public CapsuleCollider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000360 RID: 864 RVA: 0x00008540 File Offset: 0x00006740
		// (set) Token: 0x06000361 RID: 865 RVA: 0x00008556 File Offset: 0x00006756
		public Vector3 center
		{
			get
			{
				Vector3 vector;
				this.get_center_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_center_Injected(ref value);
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000362 RID: 866 RVA: 0x00008560 File Offset: 0x00006760
		// (set) Token: 0x06000363 RID: 867 RVA: 0x00008572 File Offset: 0x00006772
		public float radius
		{
			get
			{
				return CapsuleCollider.get_radiusDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				CapsuleCollider.set_radiusDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000365 RID: 869 RVA: 0x0000859A File Offset: 0x0000679A
		// (set) Token: 0x06000366 RID: 870 RVA: 0x000085AC File Offset: 0x000067AC
		public int direction
		{
			get
			{
				return CapsuleCollider.get_directionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				CapsuleCollider.set_directionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x06000367 RID: 871 RVA: 0x000085C4 File Offset: 0x000067C4
		public Vector2 GetGlobalExtents()
		{
			Vector2 vector;
			this.GetGlobalExtents_Injected(out vector);
			return vector;
		}

		// Token: 0x06000368 RID: 872 RVA: 0x000085DC File Offset: 0x000067DC
		public Matrix4x4 CalculateTransform()
		{
			Matrix4x4 matrix4x;
			this.CalculateTransform_Injected(out matrix4x);
			return matrix4x;
		}

		// Token: 0x06000369 RID: 873 RVA: 0x000085F2 File Offset: 0x000067F2
		public void get_center_Injected(out Vector3 ret)
		{
			CapsuleCollider.get_center_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x0600036A RID: 874 RVA: 0x00008608 File Offset: 0x00006808
		public void set_center_Injected(ref Vector3 value)
		{
			CapsuleCollider.set_center_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x0600036B RID: 875 RVA: 0x0000861E File Offset: 0x0000681E
		public void GetGlobalExtents_Injected(out Vector2 ret)
		{
			CapsuleCollider.GetGlobalExtents_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x0600036C RID: 876 RVA: 0x00008634 File Offset: 0x00006834
		public void CalculateTransform_Injected(out Matrix4x4 ret)
		{
			CapsuleCollider.CalculateTransform_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x04000122 RID: 290
		private static readonly IntPtr NativeMethodInfoPtr_set_height_Public_set_Void_Single_0;

		// Token: 0x04000123 RID: 291
		private static readonly CapsuleCollider.get_radiusDelegate get_radiusDelegateField;

		// Token: 0x04000124 RID: 292
		private static readonly CapsuleCollider.set_radiusDelegate set_radiusDelegateField;

		// Token: 0x04000125 RID: 293
		private static readonly CapsuleCollider.get_heightDelegate get_heightDelegateField;

		// Token: 0x04000126 RID: 294
		private static readonly CapsuleCollider.get_directionDelegate get_directionDelegateField;

		// Token: 0x04000127 RID: 295
		private static readonly CapsuleCollider.set_directionDelegate set_directionDelegateField;

		// Token: 0x04000128 RID: 296
		private static readonly CapsuleCollider.get_center_InjectedDelegate get_center_InjectedDelegateField;

		// Token: 0x04000129 RID: 297
		private static readonly CapsuleCollider.set_center_InjectedDelegate set_center_InjectedDelegateField;

		// Token: 0x0400012A RID: 298
		private static readonly CapsuleCollider.GetGlobalExtents_InjectedDelegate GetGlobalExtents_InjectedDelegateField;

		// Token: 0x0400012B RID: 299
		private static readonly CapsuleCollider.CalculateTransform_InjectedDelegate CalculateTransform_InjectedDelegateField;

		// Token: 0x020000AA RID: 170
		// (Invoke) Token: 0x0600036E RID: 878
		private delegate float get_radiusDelegate(IntPtr @this);

		// Token: 0x020000AB RID: 171
		// (Invoke) Token: 0x06000370 RID: 880
		private delegate void set_radiusDelegate(IntPtr @this, float value);

		// Token: 0x020000AC RID: 172
		// (Invoke) Token: 0x06000372 RID: 882
		private delegate float get_heightDelegate(IntPtr @this);

		// Token: 0x020000AD RID: 173
		// (Invoke) Token: 0x06000374 RID: 884
		private delegate int get_directionDelegate(IntPtr @this);

		// Token: 0x020000AE RID: 174
		// (Invoke) Token: 0x06000376 RID: 886
		private delegate void set_directionDelegate(IntPtr @this, int value);

		// Token: 0x020000AF RID: 175
		// (Invoke) Token: 0x06000378 RID: 888
		private delegate void get_center_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020000B0 RID: 176
		// (Invoke) Token: 0x0600037A RID: 890
		private delegate void set_center_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020000B1 RID: 177
		// (Invoke) Token: 0x0600037C RID: 892
		private delegate void GetGlobalExtents_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020000B2 RID: 178
		// (Invoke) Token: 0x0600037E RID: 894
		private delegate void CalculateTransform_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);
	}
}
