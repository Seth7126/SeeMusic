using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine
{
	// Token: 0x020000F1 RID: 241
	public sealed class EdgeCollider2D : Collider2D
	{
		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060004DC RID: 1244 RVA: 0x0000ADFC File Offset: 0x00008FFC
		// (set) Token: 0x060004E4 RID: 1252 RVA: 0x0000AFE6 File Offset: 0x000091E6
		public unsafe Il2CppStructArray<Vector2> points
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1177838, RefRangeEnd = 1177841, XrefRangeStart = 1177836, XrefRangeEnd = 1177838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EdgeCollider2D.NativeMethodInfoPtr_get_points_Public_get_Il2CppStructArray_1_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr3) : null;
			}
			set
			{
				EdgeCollider2D.set_pointsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x0000AE54 File Offset: 0x00009054
		// Note: this type is marked as 'beforefieldinit'.
		static EdgeCollider2D()
		{
			Il2CppClassPointerStore<EdgeCollider2D>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Physics2DModule.dll", "UnityEngine", "EdgeCollider2D");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EdgeCollider2D>.NativeClassPtr);
			EdgeCollider2D.NativeMethodInfoPtr_get_points_Public_get_Il2CppStructArray_1_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EdgeCollider2D>.NativeClassPtr, 100663354);
			EdgeCollider2D.ResetDelegateField = IL2CPP.ResolveICall<EdgeCollider2D.ResetDelegate>("UnityEngine.EdgeCollider2D::Reset");
			EdgeCollider2D.get_edgeRadiusDelegateField = IL2CPP.ResolveICall<EdgeCollider2D.get_edgeRadiusDelegate>("UnityEngine.EdgeCollider2D::get_edgeRadius");
			EdgeCollider2D.set_edgeRadiusDelegateField = IL2CPP.ResolveICall<EdgeCollider2D.set_edgeRadiusDelegate>("UnityEngine.EdgeCollider2D::set_edgeRadius");
			EdgeCollider2D.get_edgeCountDelegateField = IL2CPP.ResolveICall<EdgeCollider2D.get_edgeCountDelegate>("UnityEngine.EdgeCollider2D::get_edgeCount");
			EdgeCollider2D.get_pointCountDelegateField = IL2CPP.ResolveICall<EdgeCollider2D.get_pointCountDelegate>("UnityEngine.EdgeCollider2D::get_pointCount");
			EdgeCollider2D.set_pointsDelegateField = IL2CPP.ResolveICall<EdgeCollider2D.set_pointsDelegate>("UnityEngine.EdgeCollider2D::set_points");
			EdgeCollider2D.GetPointsDelegateField = IL2CPP.ResolveICall<EdgeCollider2D.GetPointsDelegate>("UnityEngine.EdgeCollider2D::GetPoints");
			EdgeCollider2D.SetPointsDelegateField = IL2CPP.ResolveICall<EdgeCollider2D.SetPointsDelegate>("UnityEngine.EdgeCollider2D::SetPoints");
			EdgeCollider2D.get_useAdjacentStartPointDelegateField = IL2CPP.ResolveICall<EdgeCollider2D.get_useAdjacentStartPointDelegate>("UnityEngine.EdgeCollider2D::get_useAdjacentStartPoint");
			EdgeCollider2D.set_useAdjacentStartPointDelegateField = IL2CPP.ResolveICall<EdgeCollider2D.set_useAdjacentStartPointDelegate>("UnityEngine.EdgeCollider2D::set_useAdjacentStartPoint");
			EdgeCollider2D.get_useAdjacentEndPointDelegateField = IL2CPP.ResolveICall<EdgeCollider2D.get_useAdjacentEndPointDelegate>("UnityEngine.EdgeCollider2D::get_useAdjacentEndPoint");
			EdgeCollider2D.set_useAdjacentEndPointDelegateField = IL2CPP.ResolveICall<EdgeCollider2D.set_useAdjacentEndPointDelegate>("UnityEngine.EdgeCollider2D::set_useAdjacentEndPoint");
			EdgeCollider2D.get_adjacentStartPoint_InjectedDelegateField = IL2CPP.ResolveICall<EdgeCollider2D.get_adjacentStartPoint_InjectedDelegate>("UnityEngine.EdgeCollider2D::get_adjacentStartPoint_Injected");
			EdgeCollider2D.set_adjacentStartPoint_InjectedDelegateField = IL2CPP.ResolveICall<EdgeCollider2D.set_adjacentStartPoint_InjectedDelegate>("UnityEngine.EdgeCollider2D::set_adjacentStartPoint_Injected");
			EdgeCollider2D.get_adjacentEndPoint_InjectedDelegateField = IL2CPP.ResolveICall<EdgeCollider2D.get_adjacentEndPoint_InjectedDelegate>("UnityEngine.EdgeCollider2D::get_adjacentEndPoint_Injected");
			EdgeCollider2D.set_adjacentEndPoint_InjectedDelegateField = IL2CPP.ResolveICall<EdgeCollider2D.set_adjacentEndPoint_InjectedDelegate>("UnityEngine.EdgeCollider2D::set_adjacentEndPoint_Injected");
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x0000ADDB File Offset: 0x00008FDB
		public EdgeCollider2D(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x0000AF88 File Offset: 0x00009188
		public void Reset()
		{
			EdgeCollider2D.ResetDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060004E0 RID: 1248 RVA: 0x0000AF9A File Offset: 0x0000919A
		// (set) Token: 0x060004E1 RID: 1249 RVA: 0x0000AFAC File Offset: 0x000091AC
		public float edgeRadius
		{
			get
			{
				return EdgeCollider2D.get_edgeRadiusDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				EdgeCollider2D.set_edgeRadiusDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060004E2 RID: 1250 RVA: 0x0000AFC2 File Offset: 0x000091C2
		public int edgeCount
		{
			get
			{
				return EdgeCollider2D.get_edgeCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060004E3 RID: 1251 RVA: 0x0000AFD4 File Offset: 0x000091D4
		public int pointCount
		{
			get
			{
				return EdgeCollider2D.get_pointCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x0000B001 File Offset: 0x00009201
		public int GetPoints(List<Vector2> points)
		{
			return EdgeCollider2D.GetPointsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(points));
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x0000B01C File Offset: 0x0000921C
		public bool SetPoints(List<Vector2> points)
		{
			return EdgeCollider2D.SetPointsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(points));
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060004E7 RID: 1255 RVA: 0x0000B037 File Offset: 0x00009237
		// (set) Token: 0x060004E8 RID: 1256 RVA: 0x0000B049 File Offset: 0x00009249
		public bool useAdjacentStartPoint
		{
			get
			{
				return EdgeCollider2D.get_useAdjacentStartPointDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				EdgeCollider2D.set_useAdjacentStartPointDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060004E9 RID: 1257 RVA: 0x0000B05F File Offset: 0x0000925F
		// (set) Token: 0x060004EA RID: 1258 RVA: 0x0000B071 File Offset: 0x00009271
		public bool useAdjacentEndPoint
		{
			get
			{
				return EdgeCollider2D.get_useAdjacentEndPointDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				EdgeCollider2D.set_useAdjacentEndPointDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060004EB RID: 1259 RVA: 0x0000B088 File Offset: 0x00009288
		// (set) Token: 0x060004EC RID: 1260 RVA: 0x0000B09E File Offset: 0x0000929E
		public Vector2 adjacentStartPoint
		{
			get
			{
				Vector2 vector;
				this.get_adjacentStartPoint_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_adjacentStartPoint_Injected(ref value);
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060004ED RID: 1261 RVA: 0x0000B0A8 File Offset: 0x000092A8
		// (set) Token: 0x060004EE RID: 1262 RVA: 0x0000B0BE File Offset: 0x000092BE
		public Vector2 adjacentEndPoint
		{
			get
			{
				Vector2 vector;
				this.get_adjacentEndPoint_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_adjacentEndPoint_Injected(ref value);
			}
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x0000B0C8 File Offset: 0x000092C8
		public void get_adjacentStartPoint_Injected(out Vector2 ret)
		{
			EdgeCollider2D.get_adjacentStartPoint_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x0000B0DE File Offset: 0x000092DE
		public void set_adjacentStartPoint_Injected(ref Vector2 value)
		{
			EdgeCollider2D.set_adjacentStartPoint_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x0000B0F4 File Offset: 0x000092F4
		public void get_adjacentEndPoint_Injected(out Vector2 ret)
		{
			EdgeCollider2D.get_adjacentEndPoint_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x0000B10A File Offset: 0x0000930A
		public void set_adjacentEndPoint_Injected(ref Vector2 value)
		{
			EdgeCollider2D.set_adjacentEndPoint_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x04000164 RID: 356
		private static readonly IntPtr NativeMethodInfoPtr_get_points_Public_get_Il2CppStructArray_1_Vector2_0;

		// Token: 0x04000165 RID: 357
		private static readonly EdgeCollider2D.ResetDelegate ResetDelegateField;

		// Token: 0x04000166 RID: 358
		private static readonly EdgeCollider2D.get_edgeRadiusDelegate get_edgeRadiusDelegateField;

		// Token: 0x04000167 RID: 359
		private static readonly EdgeCollider2D.set_edgeRadiusDelegate set_edgeRadiusDelegateField;

		// Token: 0x04000168 RID: 360
		private static readonly EdgeCollider2D.get_edgeCountDelegate get_edgeCountDelegateField;

		// Token: 0x04000169 RID: 361
		private static readonly EdgeCollider2D.get_pointCountDelegate get_pointCountDelegateField;

		// Token: 0x0400016A RID: 362
		private static readonly EdgeCollider2D.set_pointsDelegate set_pointsDelegateField;

		// Token: 0x0400016B RID: 363
		private static readonly EdgeCollider2D.GetPointsDelegate GetPointsDelegateField;

		// Token: 0x0400016C RID: 364
		private static readonly EdgeCollider2D.SetPointsDelegate SetPointsDelegateField;

		// Token: 0x0400016D RID: 365
		private static readonly EdgeCollider2D.get_useAdjacentStartPointDelegate get_useAdjacentStartPointDelegateField;

		// Token: 0x0400016E RID: 366
		private static readonly EdgeCollider2D.set_useAdjacentStartPointDelegate set_useAdjacentStartPointDelegateField;

		// Token: 0x0400016F RID: 367
		private static readonly EdgeCollider2D.get_useAdjacentEndPointDelegate get_useAdjacentEndPointDelegateField;

		// Token: 0x04000170 RID: 368
		private static readonly EdgeCollider2D.set_useAdjacentEndPointDelegate set_useAdjacentEndPointDelegateField;

		// Token: 0x04000171 RID: 369
		private static readonly EdgeCollider2D.get_adjacentStartPoint_InjectedDelegate get_adjacentStartPoint_InjectedDelegateField;

		// Token: 0x04000172 RID: 370
		private static readonly EdgeCollider2D.set_adjacentStartPoint_InjectedDelegate set_adjacentStartPoint_InjectedDelegateField;

		// Token: 0x04000173 RID: 371
		private static readonly EdgeCollider2D.get_adjacentEndPoint_InjectedDelegate get_adjacentEndPoint_InjectedDelegateField;

		// Token: 0x04000174 RID: 372
		private static readonly EdgeCollider2D.set_adjacentEndPoint_InjectedDelegate set_adjacentEndPoint_InjectedDelegateField;

		// Token: 0x020000F2 RID: 242
		// (Invoke) Token: 0x060004F4 RID: 1268
		private delegate void ResetDelegate(IntPtr @this);

		// Token: 0x020000F3 RID: 243
		// (Invoke) Token: 0x060004F6 RID: 1270
		private delegate float get_edgeRadiusDelegate(IntPtr @this);

		// Token: 0x020000F4 RID: 244
		// (Invoke) Token: 0x060004F8 RID: 1272
		private delegate void set_edgeRadiusDelegate(IntPtr @this, float value);

		// Token: 0x020000F5 RID: 245
		// (Invoke) Token: 0x060004FA RID: 1274
		private delegate int get_edgeCountDelegate(IntPtr @this);

		// Token: 0x020000F6 RID: 246
		// (Invoke) Token: 0x060004FC RID: 1276
		private delegate int get_pointCountDelegate(IntPtr @this);

		// Token: 0x020000F7 RID: 247
		// (Invoke) Token: 0x060004FE RID: 1278
		private delegate void set_pointsDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020000F8 RID: 248
		// (Invoke) Token: 0x06000500 RID: 1280
		private delegate int GetPointsDelegate(IntPtr @this, IntPtr points);

		// Token: 0x020000F9 RID: 249
		// (Invoke) Token: 0x06000502 RID: 1282
		private delegate bool SetPointsDelegate(IntPtr @this, IntPtr points);

		// Token: 0x020000FA RID: 250
		// (Invoke) Token: 0x06000504 RID: 1284
		private delegate bool get_useAdjacentStartPointDelegate(IntPtr @this);

		// Token: 0x020000FB RID: 251
		// (Invoke) Token: 0x06000506 RID: 1286
		private delegate void set_useAdjacentStartPointDelegate(IntPtr @this, bool value);

		// Token: 0x020000FC RID: 252
		// (Invoke) Token: 0x06000508 RID: 1288
		private delegate bool get_useAdjacentEndPointDelegate(IntPtr @this);

		// Token: 0x020000FD RID: 253
		// (Invoke) Token: 0x0600050A RID: 1290
		private delegate void set_useAdjacentEndPointDelegate(IntPtr @this, bool value);

		// Token: 0x020000FE RID: 254
		// (Invoke) Token: 0x0600050C RID: 1292
		private delegate void get_adjacentStartPoint_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020000FF RID: 255
		// (Invoke) Token: 0x0600050E RID: 1294
		private delegate void set_adjacentStartPoint_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000100 RID: 256
		// (Invoke) Token: 0x06000510 RID: 1296
		private delegate void get_adjacentEndPoint_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000101 RID: 257
		// (Invoke) Token: 0x06000512 RID: 1298
		private delegate void set_adjacentEndPoint_InjectedDelegate(IntPtr @this, IntPtr value);
	}
}
