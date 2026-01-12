using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine
{
	// Token: 0x02000108 RID: 264
	public sealed class PolygonCollider2D : Collider2D
	{
		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000527 RID: 1319 RVA: 0x0000B2DC File Offset: 0x000094DC
		// (set) Token: 0x0600052D RID: 1325 RVA: 0x0000B457 File Offset: 0x00009657
		public unsafe Il2CppStructArray<Vector2> points
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1177848, RefRangeEnd = 1177852, XrefRangeStart = 1177846, XrefRangeEnd = 1177848, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PolygonCollider2D.NativeMethodInfoPtr_get_points_Public_get_Il2CppStructArray_1_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr3) : null;
			}
			set
			{
				PolygonCollider2D.set_pointsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x0000B334 File Offset: 0x00009534
		// Note: this type is marked as 'beforefieldinit'.
		static PolygonCollider2D()
		{
			Il2CppClassPointerStore<PolygonCollider2D>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Physics2DModule.dll", "UnityEngine", "PolygonCollider2D");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PolygonCollider2D>.NativeClassPtr);
			PolygonCollider2D.NativeMethodInfoPtr_get_points_Public_get_Il2CppStructArray_1_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PolygonCollider2D>.NativeClassPtr, 100663357);
			PolygonCollider2D.get_autoTilingDelegateField = IL2CPP.ResolveICall<PolygonCollider2D.get_autoTilingDelegate>("UnityEngine.PolygonCollider2D::get_autoTiling");
			PolygonCollider2D.set_autoTilingDelegateField = IL2CPP.ResolveICall<PolygonCollider2D.set_autoTilingDelegate>("UnityEngine.PolygonCollider2D::set_autoTiling");
			PolygonCollider2D.GetTotalPointCountDelegateField = IL2CPP.ResolveICall<PolygonCollider2D.GetTotalPointCountDelegate>("UnityEngine.PolygonCollider2D::GetTotalPointCount");
			PolygonCollider2D.set_pointsDelegateField = IL2CPP.ResolveICall<PolygonCollider2D.set_pointsDelegate>("UnityEngine.PolygonCollider2D::set_points");
			PolygonCollider2D.get_pathCountDelegateField = IL2CPP.ResolveICall<PolygonCollider2D.get_pathCountDelegate>("UnityEngine.PolygonCollider2D::get_pathCount");
			PolygonCollider2D.set_pathCountDelegateField = IL2CPP.ResolveICall<PolygonCollider2D.set_pathCountDelegate>("UnityEngine.PolygonCollider2D::set_pathCount");
			PolygonCollider2D.GetPath_InternalDelegateField = IL2CPP.ResolveICall<PolygonCollider2D.GetPath_InternalDelegate>("UnityEngine.PolygonCollider2D::GetPath_Internal");
			PolygonCollider2D.SetPath_InternalDelegateField = IL2CPP.ResolveICall<PolygonCollider2D.SetPath_InternalDelegate>("UnityEngine.PolygonCollider2D::SetPath_Internal");
			PolygonCollider2D.GetPathList_InternalDelegateField = IL2CPP.ResolveICall<PolygonCollider2D.GetPathList_InternalDelegate>("UnityEngine.PolygonCollider2D::GetPathList_Internal");
			PolygonCollider2D.SetPathList_InternalDelegateField = IL2CPP.ResolveICall<PolygonCollider2D.SetPathList_InternalDelegate>("UnityEngine.PolygonCollider2D::SetPathList_Internal");
			PolygonCollider2D.CreatePrimitive_Internal_InjectedDelegateField = IL2CPP.ResolveICall<PolygonCollider2D.CreatePrimitive_Internal_InjectedDelegate>("UnityEngine.PolygonCollider2D::CreatePrimitive_Internal_Injected");
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x0000ADDB File Offset: 0x00008FDB
		public PolygonCollider2D(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x0600052A RID: 1322 RVA: 0x0000B41D File Offset: 0x0000961D
		// (set) Token: 0x0600052B RID: 1323 RVA: 0x0000B42F File Offset: 0x0000962F
		public bool autoTiling
		{
			get
			{
				return PolygonCollider2D.get_autoTilingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				PolygonCollider2D.set_autoTilingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x0000B445 File Offset: 0x00009645
		public int GetTotalPointCount()
		{
			return PolygonCollider2D.GetTotalPointCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x0600052E RID: 1326 RVA: 0x0000B472 File Offset: 0x00009672
		// (set) Token: 0x0600052F RID: 1327 RVA: 0x0000B484 File Offset: 0x00009684
		public int pathCount
		{
			get
			{
				return PolygonCollider2D.get_pathCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				PolygonCollider2D.set_pathCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x0000B49C File Offset: 0x0000969C
		public Il2CppStructArray<Vector2> GetPath(int index)
		{
			bool flag = index >= this.pathCount;
			if (flag)
			{
				throw new ArgumentOutOfRangeException(string.Format("Path {0} does not exist.", index));
			}
			bool flag2 = index < 0;
			if (flag2)
			{
				throw new ArgumentOutOfRangeException(string.Format("Path {0} does not exist; negative path index is invalid.", index));
			}
			return this.GetPath_Internal(index);
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x0000B4FC File Offset: 0x000096FC
		public Il2CppStructArray<Vector2> GetPath_Internal(int index)
		{
			IntPtr intPtr = PolygonCollider2D.GetPath_InternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr2) : null;
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x0000B538 File Offset: 0x00009738
		public void SetPath(int index, Il2CppStructArray<Vector2> points)
		{
			bool flag = index < 0;
			if (flag)
			{
				throw new ArgumentOutOfRangeException(string.Format("Negative path index {0} is invalid.", index));
			}
			this.SetPath_Internal(index, points);
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x0000B56D File Offset: 0x0000976D
		public void SetPath_Internal(int index, Il2CppStructArray<Vector2> points)
		{
			PolygonCollider2D.SetPath_InternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index, IL2CPP.Il2CppObjectBaseToPtr(points));
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x0000B58C File Offset: 0x0000978C
		public int GetPath(int index, List<Vector2> points)
		{
			bool flag = index < 0 || index >= this.pathCount;
			if (flag)
			{
				throw new ArgumentOutOfRangeException("index", string.Format("Path index {0} must be in the range of 0 to {1}.", index, this.pathCount - 1));
			}
			bool flag2 = points == null;
			if (flag2)
			{
				throw new ArgumentNullException("points");
			}
			return this.GetPathList_Internal(index, points);
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x0000B5F8 File Offset: 0x000097F8
		public int GetPathList_Internal(int index, List<Vector2> points)
		{
			return PolygonCollider2D.GetPathList_InternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index, IL2CPP.Il2CppObjectBaseToPtr(points));
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x0000B618 File Offset: 0x00009818
		public void SetPath(int index, List<Vector2> points)
		{
			bool flag = index < 0;
			if (flag)
			{
				throw new ArgumentOutOfRangeException(string.Format("Negative path index {0} is invalid.", index));
			}
			this.SetPathList_Internal(index, points);
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x0000B64D File Offset: 0x0000984D
		public void SetPathList_Internal(int index, List<Vector2> points)
		{
			PolygonCollider2D.SetPathList_InternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index, IL2CPP.Il2CppObjectBaseToPtr(points));
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x0000B66C File Offset: 0x0000986C
		public void CreatePrimitive(int sides)
		{
			this.CreatePrimitive(sides, Vector2.one, Vector2.zero);
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x0000B681 File Offset: 0x00009881
		public void CreatePrimitive(int sides, Vector2 scale)
		{
			this.CreatePrimitive(sides, scale, Vector2.zero);
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x0000B694 File Offset: 0x00009894
		public void CreatePrimitive(int sides, Vector2 scale, Vector2 offset)
		{
			bool flag = sides < 3;
			if (flag)
			{
				Debug.LogWarning("Cannot create a 2D polygon primitive collider with less than two sides.", this);
			}
			else
			{
				bool flag2 = scale.x <= 0f || scale.y <= 0f;
				if (flag2)
				{
					Debug.LogWarning("Cannot create a 2D polygon primitive collider with an axis scale less than or equal to zero.", this);
				}
				else
				{
					this.CreatePrimitive_Internal(sides, scale, offset, true);
				}
			}
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x0000B6F7 File Offset: 0x000098F7
		public void CreatePrimitive_Internal(int sides, Vector2 scale, Vector2 offset, bool autoRefresh)
		{
			this.CreatePrimitive_Internal_Injected(sides, ref scale, ref offset, autoRefresh);
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x0000B706 File Offset: 0x00009906
		public void CreatePrimitive_Internal_Injected(int sides, ref Vector2 scale, ref Vector2 offset, bool autoRefresh)
		{
			PolygonCollider2D.CreatePrimitive_Internal_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), sides, ref scale, ref offset, autoRefresh);
		}

		// Token: 0x0400017C RID: 380
		private static readonly IntPtr NativeMethodInfoPtr_get_points_Public_get_Il2CppStructArray_1_Vector2_0;

		// Token: 0x0400017D RID: 381
		private static readonly PolygonCollider2D.get_autoTilingDelegate get_autoTilingDelegateField;

		// Token: 0x0400017E RID: 382
		private static readonly PolygonCollider2D.set_autoTilingDelegate set_autoTilingDelegateField;

		// Token: 0x0400017F RID: 383
		private static readonly PolygonCollider2D.GetTotalPointCountDelegate GetTotalPointCountDelegateField;

		// Token: 0x04000180 RID: 384
		private static readonly PolygonCollider2D.set_pointsDelegate set_pointsDelegateField;

		// Token: 0x04000181 RID: 385
		private static readonly PolygonCollider2D.get_pathCountDelegate get_pathCountDelegateField;

		// Token: 0x04000182 RID: 386
		private static readonly PolygonCollider2D.set_pathCountDelegate set_pathCountDelegateField;

		// Token: 0x04000183 RID: 387
		private static readonly PolygonCollider2D.GetPath_InternalDelegate GetPath_InternalDelegateField;

		// Token: 0x04000184 RID: 388
		private static readonly PolygonCollider2D.SetPath_InternalDelegate SetPath_InternalDelegateField;

		// Token: 0x04000185 RID: 389
		private static readonly PolygonCollider2D.GetPathList_InternalDelegate GetPathList_InternalDelegateField;

		// Token: 0x04000186 RID: 390
		private static readonly PolygonCollider2D.SetPathList_InternalDelegate SetPathList_InternalDelegateField;

		// Token: 0x04000187 RID: 391
		private static readonly PolygonCollider2D.CreatePrimitive_Internal_InjectedDelegate CreatePrimitive_Internal_InjectedDelegateField;

		// Token: 0x02000109 RID: 265
		// (Invoke) Token: 0x0600053E RID: 1342
		private delegate bool get_autoTilingDelegate(IntPtr @this);

		// Token: 0x0200010A RID: 266
		// (Invoke) Token: 0x06000540 RID: 1344
		private delegate void set_autoTilingDelegate(IntPtr @this, bool value);

		// Token: 0x0200010B RID: 267
		// (Invoke) Token: 0x06000542 RID: 1346
		private delegate int GetTotalPointCountDelegate(IntPtr @this);

		// Token: 0x0200010C RID: 268
		// (Invoke) Token: 0x06000544 RID: 1348
		private delegate void set_pointsDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200010D RID: 269
		// (Invoke) Token: 0x06000546 RID: 1350
		private delegate int get_pathCountDelegate(IntPtr @this);

		// Token: 0x0200010E RID: 270
		// (Invoke) Token: 0x06000548 RID: 1352
		private delegate void set_pathCountDelegate(IntPtr @this, int value);

		// Token: 0x0200010F RID: 271
		// (Invoke) Token: 0x0600054A RID: 1354
		private delegate IntPtr GetPath_InternalDelegate(IntPtr @this, int index);

		// Token: 0x02000110 RID: 272
		// (Invoke) Token: 0x0600054C RID: 1356
		private delegate void SetPath_InternalDelegate(IntPtr @this, int index, IntPtr points);

		// Token: 0x02000111 RID: 273
		// (Invoke) Token: 0x0600054E RID: 1358
		private delegate int GetPathList_InternalDelegate(IntPtr @this, int index, IntPtr points);

		// Token: 0x02000112 RID: 274
		// (Invoke) Token: 0x06000550 RID: 1360
		private delegate void SetPathList_InternalDelegate(IntPtr @this, int index, IntPtr points);

		// Token: 0x02000113 RID: 275
		// (Invoke) Token: 0x06000552 RID: 1362
		private delegate void CreatePrimitive_Internal_InjectedDelegate(IntPtr @this, int sides, IntPtr scale, IntPtr offset, bool autoRefresh);
	}
}
