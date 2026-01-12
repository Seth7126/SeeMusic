using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x020000EF RID: 239
	public sealed class CircleCollider2D : Collider2D
	{
		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060004D6 RID: 1238 RVA: 0x0000AD38 File Offset: 0x00008F38
		// (set) Token: 0x060004D9 RID: 1241 RVA: 0x0000ADE4 File Offset: 0x00008FE4
		public unsafe float radius
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1177835, RefRangeEnd = 1177836, XrefRangeStart = 1177833, XrefRangeEnd = 1177835, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CircleCollider2D.NativeMethodInfoPtr_get_radius_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				CircleCollider2D.set_radiusDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x0000AD88 File Offset: 0x00008F88
		// Note: this type is marked as 'beforefieldinit'.
		static CircleCollider2D()
		{
			Il2CppClassPointerStore<CircleCollider2D>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Physics2DModule.dll", "UnityEngine", "CircleCollider2D");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CircleCollider2D>.NativeClassPtr);
			CircleCollider2D.NativeMethodInfoPtr_get_radius_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CircleCollider2D>.NativeClassPtr, 100663353);
			CircleCollider2D.set_radiusDelegateField = IL2CPP.ResolveICall<CircleCollider2D.set_radiusDelegate>("UnityEngine.CircleCollider2D::set_radius");
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x0000ADDB File Offset: 0x00008FDB
		public CircleCollider2D(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000162 RID: 354
		private static readonly IntPtr NativeMethodInfoPtr_get_radius_Public_get_Single_0;

		// Token: 0x04000163 RID: 355
		private static readonly CircleCollider2D.set_radiusDelegate set_radiusDelegateField;

		// Token: 0x020000F0 RID: 240
		// (Invoke) Token: 0x060004DB RID: 1243
		private delegate void set_radiusDelegate(IntPtr @this, float value);
	}
}
