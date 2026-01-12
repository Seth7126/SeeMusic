using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x020000B6 RID: 182
	public class SphereCollider : Collider
	{
		// Token: 0x17000095 RID: 149
		// (get) Token: 0x0600038F RID: 911 RVA: 0x000088D8 File Offset: 0x00006AD8
		// (set) Token: 0x06000394 RID: 916 RVA: 0x00008A5A File Offset: 0x00006C5A
		public unsafe Vector3 center
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1175743, RefRangeEnd = 1175744, XrefRangeStart = 1175741, XrefRangeEnd = 1175743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SphereCollider.NativeMethodInfoPtr_get_center_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.set_center_Injected(ref value);
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000390 RID: 912 RVA: 0x00008928 File Offset: 0x00006B28
		// (set) Token: 0x06000395 RID: 917 RVA: 0x00008A64 File Offset: 0x00006C64
		public unsafe float radius
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1175746, RefRangeEnd = 1175747, XrefRangeStart = 1175744, XrefRangeEnd = 1175746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SphereCollider.NativeMethodInfoPtr_get_radius_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				SphereCollider.set_radiusDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x06000391 RID: 913 RVA: 0x00008978 File Offset: 0x00006B78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175747, XrefRangeEnd = 1175749, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void get_center_Injected(out Vector3 ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SphereCollider.NativeMethodInfoPtr_get_center_Injected_Private_Void_byref_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000392 RID: 914 RVA: 0x000089D0 File Offset: 0x00006BD0
		// Note: this type is marked as 'beforefieldinit'.
		static SphereCollider()
		{
			Il2CppClassPointerStore<SphereCollider>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.PhysicsModule.dll", "UnityEngine", "SphereCollider");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SphereCollider>.NativeClassPtr);
			SphereCollider.NativeMethodInfoPtr_get_center_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SphereCollider>.NativeClassPtr, 100663371);
			SphereCollider.NativeMethodInfoPtr_get_radius_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SphereCollider>.NativeClassPtr, 100663372);
			SphereCollider.NativeMethodInfoPtr_get_center_Injected_Private_Void_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SphereCollider>.NativeClassPtr, 100663373);
			SphereCollider.set_radiusDelegateField = IL2CPP.ResolveICall<SphereCollider.set_radiusDelegate>("UnityEngine.SphereCollider::set_radius");
			SphereCollider.set_center_InjectedDelegateField = IL2CPP.ResolveICall<SphereCollider.set_center_InjectedDelegate>("UnityEngine.SphereCollider::set_center_Injected");
		}

		// Token: 0x06000393 RID: 915 RVA: 0x00008022 File Offset: 0x00006222
		public SphereCollider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000396 RID: 918 RVA: 0x00008A7A File Offset: 0x00006C7A
		public void set_center_Injected(ref Vector3 value)
		{
			SphereCollider.set_center_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x04000132 RID: 306
		private static readonly IntPtr NativeMethodInfoPtr_get_center_Public_get_Vector3_0;

		// Token: 0x04000133 RID: 307
		private static readonly IntPtr NativeMethodInfoPtr_get_radius_Public_get_Single_0;

		// Token: 0x04000134 RID: 308
		private static readonly IntPtr NativeMethodInfoPtr_get_center_Injected_Private_Void_byref_Vector3_0;

		// Token: 0x04000135 RID: 309
		private static readonly SphereCollider.set_radiusDelegate set_radiusDelegateField;

		// Token: 0x04000136 RID: 310
		private static readonly SphereCollider.set_center_InjectedDelegate set_center_InjectedDelegateField;

		// Token: 0x020000B7 RID: 183
		// (Invoke) Token: 0x06000398 RID: 920
		private delegate void set_radiusDelegate(IntPtr @this, float value);

		// Token: 0x020000B8 RID: 184
		// (Invoke) Token: 0x0600039A RID: 922
		private delegate void set_center_InjectedDelegate(IntPtr @this, IntPtr value);
	}
}
