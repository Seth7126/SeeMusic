using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x0200001A RID: 26
public class DebugDrawPhysics2D : MonoBehaviour
{
	// Token: 0x06000178 RID: 376 RVA: 0x000081CC File Offset: 0x000063CC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115198, XrefRangeEnd = 1115282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Start()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDrawPhysics2D.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000179 RID: 377 RVA: 0x00008210 File Offset: 0x00006410
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115282, XrefRangeEnd = 1115320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnEnable()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDrawPhysics2D.NativeMethodInfoPtr_OnEnable_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600017A RID: 378 RVA: 0x00008254 File Offset: 0x00006454
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115320, XrefRangeEnd = 1115354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnDisable()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDrawPhysics2D.NativeMethodInfoPtr_OnDisable_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600017B RID: 379 RVA: 0x00008298 File Offset: 0x00006498
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115354, XrefRangeEnd = 1115355, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void endCameraRendering(ScriptableRenderContext src, Il2CppReferenceArray<Camera> c)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref src;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(c);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDrawPhysics2D.NativeMethodInfoPtr_endCameraRendering_Private_Void_ScriptableRenderContext_Il2CppReferenceArray_1_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600017C RID: 380 RVA: 0x00008304 File Offset: 0x00006504
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115355, XrefRangeEnd = 1115359, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnCameraRender(Camera c)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(c);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDrawPhysics2D.NativeMethodInfoPtr_OnCameraRender_Protected_Void_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600017D RID: 381 RVA: 0x00008360 File Offset: 0x00006560
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115359, XrefRangeEnd = 1115362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool CheckFilter(Camera c)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(c);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDrawPhysics2D.NativeMethodInfoPtr_CheckFilter_Private_Boolean_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600017E RID: 382 RVA: 0x000083C8 File Offset: 0x000065C8
	[CallerCount(21)]
	[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool CheckFilter(Il2CppReferenceArray<Camera> c)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(c);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDrawPhysics2D.NativeMethodInfoPtr_CheckFilter_Private_Boolean_Il2CppReferenceArray_1_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600017F RID: 383 RVA: 0x00008430 File Offset: 0x00006630
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115362, XrefRangeEnd = 1115398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDrawPhysics2D.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000180 RID: 384 RVA: 0x00008474 File Offset: 0x00006674
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 1115410, RefRangeEnd = 1115412, XrefRangeStart = 1115398, XrefRangeEnd = 1115410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<Vector3> GetPolygonPoints(PolygonCollider2D collider)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(collider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDrawPhysics2D.NativeMethodInfoPtr_GetPolygonPoints_Private_Il2CppStructArray_1_Vector3_PolygonCollider2D_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr3) : null;
		}
	}

	// Token: 0x06000181 RID: 385 RVA: 0x000084E4 File Offset: 0x000066E4
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 1115423, RefRangeEnd = 1115425, XrefRangeStart = 1115412, XrefRangeEnd = 1115423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<Vector3> GetEdgePoints(EdgeCollider2D collider)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(collider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDrawPhysics2D.NativeMethodInfoPtr_GetEdgePoints_Private_Il2CppStructArray_1_Vector3_EdgeCollider2D_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr3) : null;
		}
	}

	// Token: 0x06000182 RID: 386 RVA: 0x00008554 File Offset: 0x00006754
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 1115448, RefRangeEnd = 1115450, XrefRangeStart = 1115425, XrefRangeEnd = 1115448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<Vector3> GetAnchoredJointPoints(AnchoredJoint2D joint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(joint);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDrawPhysics2D.NativeMethodInfoPtr_GetAnchoredJointPoints_Private_Il2CppStructArray_1_Vector3_AnchoredJoint2D_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr3) : null;
		}
	}

	// Token: 0x06000183 RID: 387 RVA: 0x000085C4 File Offset: 0x000067C4
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 1115470, RefRangeEnd = 1115472, XrefRangeStart = 1115450, XrefRangeEnd = 1115470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<Vector3> GetBoxPoints(BoxCollider2D collider)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(collider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDrawPhysics2D.NativeMethodInfoPtr_GetBoxPoints_Private_Il2CppStructArray_1_Vector3_BoxCollider2D_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr3) : null;
		}
	}

	// Token: 0x06000184 RID: 388 RVA: 0x00008634 File Offset: 0x00006834
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115472, XrefRangeEnd = 1115478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<Vector3> GetCircle(float x, float y, float radius, int segments)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref x;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref radius;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref segments;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDrawPhysics2D.NativeMethodInfoPtr_GetCircle_Private_Il2CppStructArray_1_Vector3_Single_Single_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr3) : null;
	}

	// Token: 0x06000185 RID: 389 RVA: 0x000086D8 File Offset: 0x000068D8
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 1115500, RefRangeEnd = 1115502, XrefRangeStart = 1115478, XrefRangeEnd = 1115500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<Vector3> GetCircleColliderPoints(CircleCollider2D collider, int segments)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(collider);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref segments;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDrawPhysics2D.NativeMethodInfoPtr_GetCircleColliderPoints_Private_Il2CppStructArray_1_Vector3_CircleCollider2D_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr3) : null;
	}

	// Token: 0x06000186 RID: 390 RVA: 0x00008758 File Offset: 0x00006958
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115502, XrefRangeEnd = 1115607, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnDrawGizmos()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDrawPhysics2D.NativeMethodInfoPtr_OnDrawGizmos_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000187 RID: 391 RVA: 0x0000879C File Offset: 0x0000699C
	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 1115610, RefRangeEnd = 1115615, XrefRangeStart = 1115607, XrefRangeEnd = 1115610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DrawBox2DGizmo(Il2CppReferenceArray<Il2CppStructArray<Vector3>> colliderPoints)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(colliderPoints);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDrawPhysics2D.NativeMethodInfoPtr_DrawBox2DGizmo_Private_Void_Il2CppReferenceArray_1_Il2CppStructArray_1_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000188 RID: 392 RVA: 0x000087F8 File Offset: 0x000069F8
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 1115620, RefRangeEnd = 1115622, XrefRangeStart = 1115615, XrefRangeEnd = 1115620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void RenderColliders()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDrawPhysics2D.NativeMethodInfoPtr_RenderColliders_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000189 RID: 393 RVA: 0x0000883C File Offset: 0x00006A3C
	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 1115629, RefRangeEnd = 1115634, XrefRangeStart = 1115622, XrefRangeEnd = 1115629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void RenderColliders(Il2CppReferenceArray<Il2CppStructArray<Vector3>> colliderPoints, Color colour)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(colliderPoints);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colour;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDrawPhysics2D.NativeMethodInfoPtr_RenderColliders_Private_Void_Il2CppReferenceArray_1_Il2CppStructArray_1_Vector3_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600018A RID: 394 RVA: 0x000088A8 File Offset: 0x00006AA8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115634, XrefRangeEnd = 1115649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CreateLineMaterial()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDrawPhysics2D.NativeMethodInfoPtr_CreateLineMaterial_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600018B RID: 395 RVA: 0x000088EC File Offset: 0x00006AEC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115649, XrefRangeEnd = 1115650, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe DebugDrawPhysics2D()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugDrawPhysics2D>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDrawPhysics2D.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600018C RID: 396 RVA: 0x00008938 File Offset: 0x00006B38
	// Note: this type is marked as 'beforefieldinit'.
	static DebugDrawPhysics2D()
	{
		Il2CppClassPointerStore<DebugDrawPhysics2D>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "", "DebugDrawPhysics2D");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDrawPhysics2D>.NativeClassPtr);
		DebugDrawPhysics2D.NativeFieldInfoPtr_JOINT_CIRCLE_SEGMENTS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDrawPhysics2D>.NativeClassPtr, "JOINT_CIRCLE_SEGMENTS");
		DebugDrawPhysics2D.NativeFieldInfoPtr_CIRCLE_COLLIDER_SEGMENTS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDrawPhysics2D>.NativeClassPtr, "CIRCLE_COLLIDER_SEGMENTS");
		DebugDrawPhysics2D.NativeFieldInfoPtr_lineMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDrawPhysics2D>.NativeClassPtr, "lineMaterial");
		DebugDrawPhysics2D.NativeFieldInfoPtr_boxColliders2D = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDrawPhysics2D>.NativeClassPtr, "boxColliders2D");
		DebugDrawPhysics2D.NativeFieldInfoPtr_polygonColliders2D = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDrawPhysics2D>.NativeClassPtr, "polygonColliders2D");
		DebugDrawPhysics2D.NativeFieldInfoPtr_circleColliders2D = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDrawPhysics2D>.NativeClassPtr, "circleColliders2D");
		DebugDrawPhysics2D.NativeFieldInfoPtr_edgeColliders2D = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDrawPhysics2D>.NativeClassPtr, "edgeColliders2D");
		DebugDrawPhysics2D.NativeFieldInfoPtr_anchoredJoints2D = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDrawPhysics2D>.NativeClassPtr, "anchoredJoints2D");
		DebugDrawPhysics2D.NativeFieldInfoPtr_boxPointList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDrawPhysics2D>.NativeClassPtr, "boxPointList");
		DebugDrawPhysics2D.NativeFieldInfoPtr_circlePointList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDrawPhysics2D>.NativeClassPtr, "circlePointList");
		DebugDrawPhysics2D.NativeFieldInfoPtr_polygonPointList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDrawPhysics2D>.NativeClassPtr, "polygonPointList");
		DebugDrawPhysics2D.NativeFieldInfoPtr_edgePointList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDrawPhysics2D>.NativeClassPtr, "edgePointList");
		DebugDrawPhysics2D.NativeFieldInfoPtr_anchoredJointPointList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDrawPhysics2D>.NativeClassPtr, "anchoredJointPointList");
		DebugDrawPhysics2D.NativeFieldInfoPtr_circleColour = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDrawPhysics2D>.NativeClassPtr, "circleColour");
		DebugDrawPhysics2D.NativeFieldInfoPtr_polygonColour = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDrawPhysics2D>.NativeClassPtr, "polygonColour");
		DebugDrawPhysics2D.NativeFieldInfoPtr_boxColour = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDrawPhysics2D>.NativeClassPtr, "boxColour");
		DebugDrawPhysics2D.NativeFieldInfoPtr_edgeColour = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDrawPhysics2D>.NativeClassPtr, "edgeColour");
		DebugDrawPhysics2D.NativeFieldInfoPtr_jointColour = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDrawPhysics2D>.NativeClassPtr, "jointColour");
		DebugDrawPhysics2D.NativeFieldInfoPtr__c = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDrawPhysics2D>.NativeClassPtr, "_c");
		DebugDrawPhysics2D.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDrawPhysics2D>.NativeClassPtr, 100663443);
		DebugDrawPhysics2D.NativeMethodInfoPtr_OnEnable_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDrawPhysics2D>.NativeClassPtr, 100663444);
		DebugDrawPhysics2D.NativeMethodInfoPtr_OnDisable_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDrawPhysics2D>.NativeClassPtr, 100663445);
		DebugDrawPhysics2D.NativeMethodInfoPtr_endCameraRendering_Private_Void_ScriptableRenderContext_Il2CppReferenceArray_1_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDrawPhysics2D>.NativeClassPtr, 100663446);
		DebugDrawPhysics2D.NativeMethodInfoPtr_OnCameraRender_Protected_Void_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDrawPhysics2D>.NativeClassPtr, 100663447);
		DebugDrawPhysics2D.NativeMethodInfoPtr_CheckFilter_Private_Boolean_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDrawPhysics2D>.NativeClassPtr, 100663448);
		DebugDrawPhysics2D.NativeMethodInfoPtr_CheckFilter_Private_Boolean_Il2CppReferenceArray_1_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDrawPhysics2D>.NativeClassPtr, 100663449);
		DebugDrawPhysics2D.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDrawPhysics2D>.NativeClassPtr, 100663450);
		DebugDrawPhysics2D.NativeMethodInfoPtr_GetPolygonPoints_Private_Il2CppStructArray_1_Vector3_PolygonCollider2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDrawPhysics2D>.NativeClassPtr, 100663451);
		DebugDrawPhysics2D.NativeMethodInfoPtr_GetEdgePoints_Private_Il2CppStructArray_1_Vector3_EdgeCollider2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDrawPhysics2D>.NativeClassPtr, 100663452);
		DebugDrawPhysics2D.NativeMethodInfoPtr_GetAnchoredJointPoints_Private_Il2CppStructArray_1_Vector3_AnchoredJoint2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDrawPhysics2D>.NativeClassPtr, 100663453);
		DebugDrawPhysics2D.NativeMethodInfoPtr_GetBoxPoints_Private_Il2CppStructArray_1_Vector3_BoxCollider2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDrawPhysics2D>.NativeClassPtr, 100663454);
		DebugDrawPhysics2D.NativeMethodInfoPtr_GetCircle_Private_Il2CppStructArray_1_Vector3_Single_Single_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDrawPhysics2D>.NativeClassPtr, 100663455);
		DebugDrawPhysics2D.NativeMethodInfoPtr_GetCircleColliderPoints_Private_Il2CppStructArray_1_Vector3_CircleCollider2D_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDrawPhysics2D>.NativeClassPtr, 100663456);
		DebugDrawPhysics2D.NativeMethodInfoPtr_OnDrawGizmos_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDrawPhysics2D>.NativeClassPtr, 100663457);
		DebugDrawPhysics2D.NativeMethodInfoPtr_DrawBox2DGizmo_Private_Void_Il2CppReferenceArray_1_Il2CppStructArray_1_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDrawPhysics2D>.NativeClassPtr, 100663458);
		DebugDrawPhysics2D.NativeMethodInfoPtr_RenderColliders_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDrawPhysics2D>.NativeClassPtr, 100663459);
		DebugDrawPhysics2D.NativeMethodInfoPtr_RenderColliders_Private_Void_Il2CppReferenceArray_1_Il2CppStructArray_1_Vector3_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDrawPhysics2D>.NativeClassPtr, 100663460);
		DebugDrawPhysics2D.NativeMethodInfoPtr_CreateLineMaterial_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDrawPhysics2D>.NativeClassPtr, 100663461);
		DebugDrawPhysics2D.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDrawPhysics2D>.NativeClassPtr, 100663462);
	}

	// Token: 0x0600018D RID: 397 RVA: 0x00002C74 File Offset: 0x00000E74
	public DebugDrawPhysics2D(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x1700007C RID: 124
	// (get) Token: 0x0600018E RID: 398 RVA: 0x00008C74 File Offset: 0x00006E74
	// (set) Token: 0x0600018F RID: 399 RVA: 0x00008C92 File Offset: 0x00006E92
	public unsafe static int JOINT_CIRCLE_SEGMENTS
	{
		get
		{
			int num;
			IL2CPP.il2cpp_field_static_get_value(DebugDrawPhysics2D.NativeFieldInfoPtr_JOINT_CIRCLE_SEGMENTS, (void*)(&num));
			return num;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(DebugDrawPhysics2D.NativeFieldInfoPtr_JOINT_CIRCLE_SEGMENTS, (void*)(&value));
		}
	}

	// Token: 0x1700007D RID: 125
	// (get) Token: 0x06000190 RID: 400 RVA: 0x00008CA4 File Offset: 0x00006EA4
	// (set) Token: 0x06000191 RID: 401 RVA: 0x00008CC2 File Offset: 0x00006EC2
	public unsafe static int CIRCLE_COLLIDER_SEGMENTS
	{
		get
		{
			int num;
			IL2CPP.il2cpp_field_static_get_value(DebugDrawPhysics2D.NativeFieldInfoPtr_CIRCLE_COLLIDER_SEGMENTS, (void*)(&num));
			return num;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(DebugDrawPhysics2D.NativeFieldInfoPtr_CIRCLE_COLLIDER_SEGMENTS, (void*)(&value));
		}
	}

	// Token: 0x1700007E RID: 126
	// (get) Token: 0x06000192 RID: 402 RVA: 0x00008CD4 File Offset: 0x00006ED4
	// (set) Token: 0x06000193 RID: 403 RVA: 0x00008D08 File Offset: 0x00006F08
	public unsafe Material lineMaterial
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDrawPhysics2D.NativeFieldInfoPtr_lineMaterial);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDrawPhysics2D.NativeFieldInfoPtr_lineMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700007F RID: 127
	// (get) Token: 0x06000194 RID: 404 RVA: 0x00008D30 File Offset: 0x00006F30
	// (set) Token: 0x06000195 RID: 405 RVA: 0x00008D64 File Offset: 0x00006F64
	public unsafe Il2CppReferenceArray<BoxCollider2D> boxColliders2D
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDrawPhysics2D.NativeFieldInfoPtr_boxColliders2D);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<BoxCollider2D>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDrawPhysics2D.NativeFieldInfoPtr_boxColliders2D), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000080 RID: 128
	// (get) Token: 0x06000196 RID: 406 RVA: 0x00008D8C File Offset: 0x00006F8C
	// (set) Token: 0x06000197 RID: 407 RVA: 0x00008DC0 File Offset: 0x00006FC0
	public unsafe Il2CppReferenceArray<PolygonCollider2D> polygonColliders2D
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDrawPhysics2D.NativeFieldInfoPtr_polygonColliders2D);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<PolygonCollider2D>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDrawPhysics2D.NativeFieldInfoPtr_polygonColliders2D), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000081 RID: 129
	// (get) Token: 0x06000198 RID: 408 RVA: 0x00008DE8 File Offset: 0x00006FE8
	// (set) Token: 0x06000199 RID: 409 RVA: 0x00008E1C File Offset: 0x0000701C
	public unsafe Il2CppReferenceArray<CircleCollider2D> circleColliders2D
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDrawPhysics2D.NativeFieldInfoPtr_circleColliders2D);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CircleCollider2D>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDrawPhysics2D.NativeFieldInfoPtr_circleColliders2D), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000082 RID: 130
	// (get) Token: 0x0600019A RID: 410 RVA: 0x00008E44 File Offset: 0x00007044
	// (set) Token: 0x0600019B RID: 411 RVA: 0x00008E78 File Offset: 0x00007078
	public unsafe Il2CppReferenceArray<EdgeCollider2D> edgeColliders2D
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDrawPhysics2D.NativeFieldInfoPtr_edgeColliders2D);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<EdgeCollider2D>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDrawPhysics2D.NativeFieldInfoPtr_edgeColliders2D), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000083 RID: 131
	// (get) Token: 0x0600019C RID: 412 RVA: 0x00008EA0 File Offset: 0x000070A0
	// (set) Token: 0x0600019D RID: 413 RVA: 0x00008ED4 File Offset: 0x000070D4
	public unsafe Il2CppReferenceArray<AnchoredJoint2D> anchoredJoints2D
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDrawPhysics2D.NativeFieldInfoPtr_anchoredJoints2D);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<AnchoredJoint2D>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDrawPhysics2D.NativeFieldInfoPtr_anchoredJoints2D), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000084 RID: 132
	// (get) Token: 0x0600019E RID: 414 RVA: 0x00008EFC File Offset: 0x000070FC
	// (set) Token: 0x0600019F RID: 415 RVA: 0x00008F30 File Offset: 0x00007130
	public unsafe Il2CppReferenceArray<Il2CppStructArray<Vector3>> boxPointList
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDrawPhysics2D.NativeFieldInfoPtr_boxPointList);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<Vector3>>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDrawPhysics2D.NativeFieldInfoPtr_boxPointList), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000085 RID: 133
	// (get) Token: 0x060001A0 RID: 416 RVA: 0x00008F58 File Offset: 0x00007158
	// (set) Token: 0x060001A1 RID: 417 RVA: 0x00008F8C File Offset: 0x0000718C
	public unsafe Il2CppReferenceArray<Il2CppStructArray<Vector3>> circlePointList
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDrawPhysics2D.NativeFieldInfoPtr_circlePointList);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<Vector3>>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDrawPhysics2D.NativeFieldInfoPtr_circlePointList), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000086 RID: 134
	// (get) Token: 0x060001A2 RID: 418 RVA: 0x00008FB4 File Offset: 0x000071B4
	// (set) Token: 0x060001A3 RID: 419 RVA: 0x00008FE8 File Offset: 0x000071E8
	public unsafe Il2CppReferenceArray<Il2CppStructArray<Vector3>> polygonPointList
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDrawPhysics2D.NativeFieldInfoPtr_polygonPointList);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<Vector3>>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDrawPhysics2D.NativeFieldInfoPtr_polygonPointList), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000087 RID: 135
	// (get) Token: 0x060001A4 RID: 420 RVA: 0x00009010 File Offset: 0x00007210
	// (set) Token: 0x060001A5 RID: 421 RVA: 0x00009044 File Offset: 0x00007244
	public unsafe Il2CppReferenceArray<Il2CppStructArray<Vector3>> edgePointList
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDrawPhysics2D.NativeFieldInfoPtr_edgePointList);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<Vector3>>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDrawPhysics2D.NativeFieldInfoPtr_edgePointList), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000088 RID: 136
	// (get) Token: 0x060001A6 RID: 422 RVA: 0x0000906C File Offset: 0x0000726C
	// (set) Token: 0x060001A7 RID: 423 RVA: 0x000090A0 File Offset: 0x000072A0
	public unsafe Il2CppReferenceArray<Il2CppStructArray<Vector3>> anchoredJointPointList
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDrawPhysics2D.NativeFieldInfoPtr_anchoredJointPointList);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<Vector3>>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDrawPhysics2D.NativeFieldInfoPtr_anchoredJointPointList), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000089 RID: 137
	// (get) Token: 0x060001A8 RID: 424 RVA: 0x000090C8 File Offset: 0x000072C8
	// (set) Token: 0x060001A9 RID: 425 RVA: 0x000090F0 File Offset: 0x000072F0
	public unsafe Color circleColour
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDrawPhysics2D.NativeFieldInfoPtr_circleColour);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDrawPhysics2D.NativeFieldInfoPtr_circleColour)) = value;
		}
	}

	// Token: 0x1700008A RID: 138
	// (get) Token: 0x060001AA RID: 426 RVA: 0x00009114 File Offset: 0x00007314
	// (set) Token: 0x060001AB RID: 427 RVA: 0x0000913C File Offset: 0x0000733C
	public unsafe Color polygonColour
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDrawPhysics2D.NativeFieldInfoPtr_polygonColour);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDrawPhysics2D.NativeFieldInfoPtr_polygonColour)) = value;
		}
	}

	// Token: 0x1700008B RID: 139
	// (get) Token: 0x060001AC RID: 428 RVA: 0x00009160 File Offset: 0x00007360
	// (set) Token: 0x060001AD RID: 429 RVA: 0x00009188 File Offset: 0x00007388
	public unsafe Color boxColour
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDrawPhysics2D.NativeFieldInfoPtr_boxColour);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDrawPhysics2D.NativeFieldInfoPtr_boxColour)) = value;
		}
	}

	// Token: 0x1700008C RID: 140
	// (get) Token: 0x060001AE RID: 430 RVA: 0x000091AC File Offset: 0x000073AC
	// (set) Token: 0x060001AF RID: 431 RVA: 0x000091D4 File Offset: 0x000073D4
	public unsafe Color edgeColour
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDrawPhysics2D.NativeFieldInfoPtr_edgeColour);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDrawPhysics2D.NativeFieldInfoPtr_edgeColour)) = value;
		}
	}

	// Token: 0x1700008D RID: 141
	// (get) Token: 0x060001B0 RID: 432 RVA: 0x000091F8 File Offset: 0x000073F8
	// (set) Token: 0x060001B1 RID: 433 RVA: 0x00009220 File Offset: 0x00007420
	public unsafe Color jointColour
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDrawPhysics2D.NativeFieldInfoPtr_jointColour);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDrawPhysics2D.NativeFieldInfoPtr_jointColour)) = value;
		}
	}

	// Token: 0x1700008E RID: 142
	// (get) Token: 0x060001B2 RID: 434 RVA: 0x00009244 File Offset: 0x00007444
	// (set) Token: 0x060001B3 RID: 435 RVA: 0x00009278 File Offset: 0x00007478
	public unsafe Camera _c
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDrawPhysics2D.NativeFieldInfoPtr__c);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDrawPhysics2D.NativeFieldInfoPtr__c), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x0400010C RID: 268
	private static readonly IntPtr NativeFieldInfoPtr_JOINT_CIRCLE_SEGMENTS;

	// Token: 0x0400010D RID: 269
	private static readonly IntPtr NativeFieldInfoPtr_CIRCLE_COLLIDER_SEGMENTS;

	// Token: 0x0400010E RID: 270
	private static readonly IntPtr NativeFieldInfoPtr_lineMaterial;

	// Token: 0x0400010F RID: 271
	private static readonly IntPtr NativeFieldInfoPtr_boxColliders2D;

	// Token: 0x04000110 RID: 272
	private static readonly IntPtr NativeFieldInfoPtr_polygonColliders2D;

	// Token: 0x04000111 RID: 273
	private static readonly IntPtr NativeFieldInfoPtr_circleColliders2D;

	// Token: 0x04000112 RID: 274
	private static readonly IntPtr NativeFieldInfoPtr_edgeColliders2D;

	// Token: 0x04000113 RID: 275
	private static readonly IntPtr NativeFieldInfoPtr_anchoredJoints2D;

	// Token: 0x04000114 RID: 276
	private static readonly IntPtr NativeFieldInfoPtr_boxPointList;

	// Token: 0x04000115 RID: 277
	private static readonly IntPtr NativeFieldInfoPtr_circlePointList;

	// Token: 0x04000116 RID: 278
	private static readonly IntPtr NativeFieldInfoPtr_polygonPointList;

	// Token: 0x04000117 RID: 279
	private static readonly IntPtr NativeFieldInfoPtr_edgePointList;

	// Token: 0x04000118 RID: 280
	private static readonly IntPtr NativeFieldInfoPtr_anchoredJointPointList;

	// Token: 0x04000119 RID: 281
	private static readonly IntPtr NativeFieldInfoPtr_circleColour;

	// Token: 0x0400011A RID: 282
	private static readonly IntPtr NativeFieldInfoPtr_polygonColour;

	// Token: 0x0400011B RID: 283
	private static readonly IntPtr NativeFieldInfoPtr_boxColour;

	// Token: 0x0400011C RID: 284
	private static readonly IntPtr NativeFieldInfoPtr_edgeColour;

	// Token: 0x0400011D RID: 285
	private static readonly IntPtr NativeFieldInfoPtr_jointColour;

	// Token: 0x0400011E RID: 286
	private static readonly IntPtr NativeFieldInfoPtr__c;

	// Token: 0x0400011F RID: 287
	private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

	// Token: 0x04000120 RID: 288
	private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Protected_Void_0;

	// Token: 0x04000121 RID: 289
	private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Protected_Void_0;

	// Token: 0x04000122 RID: 290
	private static readonly IntPtr NativeMethodInfoPtr_endCameraRendering_Private_Void_ScriptableRenderContext_Il2CppReferenceArray_1_Camera_0;

	// Token: 0x04000123 RID: 291
	private static readonly IntPtr NativeMethodInfoPtr_OnCameraRender_Protected_Void_Camera_0;

	// Token: 0x04000124 RID: 292
	private static readonly IntPtr NativeMethodInfoPtr_CheckFilter_Private_Boolean_Camera_0;

	// Token: 0x04000125 RID: 293
	private static readonly IntPtr NativeMethodInfoPtr_CheckFilter_Private_Boolean_Il2CppReferenceArray_1_Camera_0;

	// Token: 0x04000126 RID: 294
	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	// Token: 0x04000127 RID: 295
	private static readonly IntPtr NativeMethodInfoPtr_GetPolygonPoints_Private_Il2CppStructArray_1_Vector3_PolygonCollider2D_0;

	// Token: 0x04000128 RID: 296
	private static readonly IntPtr NativeMethodInfoPtr_GetEdgePoints_Private_Il2CppStructArray_1_Vector3_EdgeCollider2D_0;

	// Token: 0x04000129 RID: 297
	private static readonly IntPtr NativeMethodInfoPtr_GetAnchoredJointPoints_Private_Il2CppStructArray_1_Vector3_AnchoredJoint2D_0;

	// Token: 0x0400012A RID: 298
	private static readonly IntPtr NativeMethodInfoPtr_GetBoxPoints_Private_Il2CppStructArray_1_Vector3_BoxCollider2D_0;

	// Token: 0x0400012B RID: 299
	private static readonly IntPtr NativeMethodInfoPtr_GetCircle_Private_Il2CppStructArray_1_Vector3_Single_Single_Single_Int32_0;

	// Token: 0x0400012C RID: 300
	private static readonly IntPtr NativeMethodInfoPtr_GetCircleColliderPoints_Private_Il2CppStructArray_1_Vector3_CircleCollider2D_Int32_0;

	// Token: 0x0400012D RID: 301
	private static readonly IntPtr NativeMethodInfoPtr_OnDrawGizmos_Private_Void_0;

	// Token: 0x0400012E RID: 302
	private static readonly IntPtr NativeMethodInfoPtr_DrawBox2DGizmo_Private_Void_Il2CppReferenceArray_1_Il2CppStructArray_1_Vector3_0;

	// Token: 0x0400012F RID: 303
	private static readonly IntPtr NativeMethodInfoPtr_RenderColliders_Private_Void_0;

	// Token: 0x04000130 RID: 304
	private static readonly IntPtr NativeMethodInfoPtr_RenderColliders_Private_Void_Il2CppReferenceArray_1_Il2CppStructArray_1_Vector3_Color_0;

	// Token: 0x04000131 RID: 305
	private static readonly IntPtr NativeMethodInfoPtr_CreateLineMaterial_Private_Void_0;

	// Token: 0x04000132 RID: 306
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
