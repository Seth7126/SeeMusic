using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x02000102 RID: 258
	public sealed class BoxCollider2D : Collider2D
	{
		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000513 RID: 1299 RVA: 0x0000B120 File Offset: 0x00009320
		// (set) Token: 0x06000517 RID: 1303 RVA: 0x0000B26B File Offset: 0x0000946B
		public unsafe Vector2 size
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1177843, RefRangeEnd = 1177844, XrefRangeStart = 1177841, XrefRangeEnd = 1177843, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BoxCollider2D.NativeMethodInfoPtr_get_size_Public_get_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.set_size_Injected(ref value);
			}
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x0000B170 File Offset: 0x00009370
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177844, XrefRangeEnd = 1177846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void get_size_Injected(out Vector2 ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BoxCollider2D.NativeMethodInfoPtr_get_size_Injected_Private_Void_byref_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x0000B1C8 File Offset: 0x000093C8
		// Note: this type is marked as 'beforefieldinit'.
		static BoxCollider2D()
		{
			Il2CppClassPointerStore<BoxCollider2D>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Physics2DModule.dll", "UnityEngine", "BoxCollider2D");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BoxCollider2D>.NativeClassPtr);
			BoxCollider2D.NativeMethodInfoPtr_get_size_Public_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BoxCollider2D>.NativeClassPtr, 100663355);
			BoxCollider2D.NativeMethodInfoPtr_get_size_Injected_Private_Void_byref_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BoxCollider2D>.NativeClassPtr, 100663356);
			BoxCollider2D.get_edgeRadiusDelegateField = IL2CPP.ResolveICall<BoxCollider2D.get_edgeRadiusDelegate>("UnityEngine.BoxCollider2D::get_edgeRadius");
			BoxCollider2D.set_edgeRadiusDelegateField = IL2CPP.ResolveICall<BoxCollider2D.set_edgeRadiusDelegate>("UnityEngine.BoxCollider2D::set_edgeRadius");
			BoxCollider2D.get_autoTilingDelegateField = IL2CPP.ResolveICall<BoxCollider2D.get_autoTilingDelegate>("UnityEngine.BoxCollider2D::get_autoTiling");
			BoxCollider2D.set_autoTilingDelegateField = IL2CPP.ResolveICall<BoxCollider2D.set_autoTilingDelegate>("UnityEngine.BoxCollider2D::set_autoTiling");
			BoxCollider2D.set_size_InjectedDelegateField = IL2CPP.ResolveICall<BoxCollider2D.set_size_InjectedDelegate>("UnityEngine.BoxCollider2D::set_size_Injected");
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x0000ADDB File Offset: 0x00008FDB
		public BoxCollider2D(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000518 RID: 1304 RVA: 0x0000B275 File Offset: 0x00009475
		// (set) Token: 0x06000519 RID: 1305 RVA: 0x0000B287 File Offset: 0x00009487
		public float edgeRadius
		{
			get
			{
				return BoxCollider2D.get_edgeRadiusDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				BoxCollider2D.set_edgeRadiusDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x0600051A RID: 1306 RVA: 0x0000B29D File Offset: 0x0000949D
		// (set) Token: 0x0600051B RID: 1307 RVA: 0x0000B2AF File Offset: 0x000094AF
		public bool autoTiling
		{
			get
			{
				return BoxCollider2D.get_autoTilingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				BoxCollider2D.set_autoTilingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x0000B2C5 File Offset: 0x000094C5
		public void set_size_Injected(ref Vector2 value)
		{
			BoxCollider2D.set_size_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x04000175 RID: 373
		private static readonly IntPtr NativeMethodInfoPtr_get_size_Public_get_Vector2_0;

		// Token: 0x04000176 RID: 374
		private static readonly IntPtr NativeMethodInfoPtr_get_size_Injected_Private_Void_byref_Vector2_0;

		// Token: 0x04000177 RID: 375
		private static readonly BoxCollider2D.get_edgeRadiusDelegate get_edgeRadiusDelegateField;

		// Token: 0x04000178 RID: 376
		private static readonly BoxCollider2D.set_edgeRadiusDelegate set_edgeRadiusDelegateField;

		// Token: 0x04000179 RID: 377
		private static readonly BoxCollider2D.get_autoTilingDelegate get_autoTilingDelegateField;

		// Token: 0x0400017A RID: 378
		private static readonly BoxCollider2D.set_autoTilingDelegate set_autoTilingDelegateField;

		// Token: 0x0400017B RID: 379
		private static readonly BoxCollider2D.set_size_InjectedDelegate set_size_InjectedDelegateField;

		// Token: 0x02000103 RID: 259
		// (Invoke) Token: 0x0600051E RID: 1310
		private delegate float get_edgeRadiusDelegate(IntPtr @this);

		// Token: 0x02000104 RID: 260
		// (Invoke) Token: 0x06000520 RID: 1312
		private delegate void set_edgeRadiusDelegate(IntPtr @this, float value);

		// Token: 0x02000105 RID: 261
		// (Invoke) Token: 0x06000522 RID: 1314
		private delegate bool get_autoTilingDelegate(IntPtr @this);

		// Token: 0x02000106 RID: 262
		// (Invoke) Token: 0x06000524 RID: 1316
		private delegate void set_autoTilingDelegate(IntPtr @this, bool value);

		// Token: 0x02000107 RID: 263
		// (Invoke) Token: 0x06000526 RID: 1318
		private delegate void set_size_InjectedDelegate(IntPtr @this, IntPtr value);
	}
}
